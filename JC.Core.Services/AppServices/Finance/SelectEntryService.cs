using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Models.Finance;
using System.Data;
using System.IO;
using log4net;
using JC.Core.Infrastructure.Utilities;
using System.Collections.Generic;
using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.CKSIMInfo;
using Microsoft.VisualBasic;
using JC.Core.Data.Entity.Finance;
using JC.Core.Data.Entity.OneStop;
using Microsoft.Extensions.Caching.Memory;

namespace JC.Core.Services.AppServices
{
    public class SelectEntryService : ISelectEntryService
    {
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;
        private ILog log = LogManager.GetLogger(Infrastructure.Utilities.Constants.Log4net.RepositoryName, Infrastructure.Utilities.Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public SelectEntryService(MySQLContext context, IDataCacheService dataCacheService)
        {
            _context = context;
            _dataCacheService = dataCacheService;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<SelectEntryDto>> SearchAsync(SelectEntryFilters filters)
        {
            if (filters == null || (filters.CarNum.IsBlank() && filters.TerminalID.IsBlank() && filters.CarNumArray == null && filters.TerminalIDArray == null && filters.CostomerUnit.IsBlank() && filters.DepartmentId.IsBlank() && filters.BusinessId.IsBlank() && filters.EntryBusinessId.IsBlank() && filters.StartEntryDate == null && filters.EndEntryDate == null))
            {
                return new PagedResult<SelectEntryDto>
                {
                    rows = null,
                    records = 0,
                    page = filters.page,
                    pagesize = filters.rows
                };
            }

            var gpsData =await GetGPSEntryDataList(filters); //查询Gps费用数据
            var oneStopData =await GetOneStopData(filters); //查询一站式费用数据

            //将数据整合到一起(Gps费用+一站式费用)
            var query = gpsData.Concat(oneStopData);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(x => x.EntryDate);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..]));
                }
                else
                {
                    query = query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..]));
                }
            }

            var querySkipList = query.Skip(skip).Take(filters.rows).ToList();

            var queryIdArray = querySkipList.Where(x=>x.CostType == "安装费" || x.CostType == "服务费").Select(x => x.Id).ToArray();
            var commissionList = await _context.Commission.Where(x => !x.IsDeleted && queryIdArray.Contains(x.ForeignKeysId)).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First()).ToList();
            foreach(var item in querySkipList)
            {
                if (item.CostType == "安装费" || item.CostType == "服务费") {
                    var queryCommission = commission.FirstOrDefault(x => x.ForeignKeysId == item.Id);
                    if (queryCommission != null)
                    {
                        item.ReceivablesTime = queryCommission.ReceivablesTime;
                        item.CollectionDate = queryCommission.CollectionDate;
                        item.CommissionAmount = queryCommission.CommissionAmount;
                        item.DeductionAmount = queryCommission.DeductionAmount;
                        item.DepartmentFee = queryCommission.DepartmentFee;
                        item.CommissionPoint = queryCommission.CommissionPoint;
                        item.SurplusCommissionAmount = queryCommission.SurplusCommissionAmount;
                    }
                }
            }

            return new PagedResult<SelectEntryDto>
            {
                rows = querySkipList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 返回Gps入账数据集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<SelectEntryDto>> GetGPSEntryDataList(SelectEntryFilters filters)
        {
            var query_InstallPayment = from i in _context.InstallPayment
                                       join b in _context.BasicInformation
                                       on i.BasicInformationId equals b.Id
                                       where !i.IsDeleted && !b.IsDeleted
                                       select new
                                       {
                                           i,
                                           b.CarType
                                       };
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation
                                          on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select new
                                          {
                                              s,
                                              b.CarType
                                          };

            if (filters.CarNum.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.CarNum.Contains(filters.CarNum));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.TerminalID.Contains(filters.TerminalID));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.CostomerUnit.Contains(filters.CostomerUnit));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => filters.CarNumArray.Contains(x.i.CarNum));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.CarNumArray.Contains(x.s.CarNum));
                await CacheNoExistCarNum(filters, query_InstallPayment.Select(x=>x.i), query_ServiceFeeRecords.Select(x => x.s));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => filters.TerminalIDArray.ToArray().Contains(x.i.TerminalID));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.TerminalIDArray.ToArray().Contains(x.s.TerminalID));
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.DepartmentId.Contains(filters.DepartmentId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.DepartmentId.Contains(filters.DepartmentId));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.BusinessId.Contains(filters.BusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.BusinessId.Contains(filters.BusinessId));
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.EntryBusinessId.Contains(filters.EntryBusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.EntryBusinessId.Contains(filters.EntryBusinessId));
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => (filters.IsPrivateCarFlag && x.CarType == "个人车辆") || filters.BusinessIdArray.Contains(x.i.EntryBusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => (filters.IsPrivateCarFlag && x.CarType == "个人车辆") || filters.BusinessIdArray.Contains(x.s.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.EntryDate.Value >= filters.StartEntryDate);
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.i.EntryDate.Value <= filters.EndEntryDate);
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.s.EntryDate.Value <= filters.EndEntryDate);
            }

            //获取安装费回款，服务费回款转化后的数据方便将集合数据进行合并
            var queryInstallPaymentData = await GetInstallPaymentList(query_InstallPayment.Select(x=>x.i));
            var queryServiceFeeRecordsData = await GetServiceFeeRecordsList(query_ServiceFeeRecords.Select(x=>x.s));

            //将数据整合到一起(服务费+安装费)
            var query = queryInstallPaymentData.Concat(queryServiceFeeRecordsData);

            return query.ToList();
        }

        /// <summary>
        /// 返回一站式入账的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<SelectEntryDto>> GetOneStopData(SelectEntryFilters filters)
        {
            if (filters.DepartmentId.IsNotBlank() || filters.BusinessId.IsNotBlank())
            {
                List<SelectEntryDto> selectEntryDtoList = new();
                return selectEntryDtoList;
            }

            //一站式入账
            var query_OneStopAnnualAudit = _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopAnnualDetection = _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopBusinessLicense = _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopQualification = _context.OneStopQualification.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopTransfer = _context.OneStopTransfer.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopInSurance = _context.OneStopInSurance.Where(x => !x.IsDeleted && x.RecordedState == "已审核");

            if (filters.EntryBusinessId.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
                query_OneStopQualification = query_OneStopQualification.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.BelongsPersonId == filters.EntryBusinessId);
            }
            if (filters.StartEntryDate != null)
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.PurchaseDate >= filters.StartEntryDate);
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.PurchaseDate >= filters.StartEntryDate);
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.PurchaseDate >= filters.StartEntryDate);
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.PurchaseDate >= filters.StartEntryDate);
                query_OneStopQualification = query_OneStopQualification.Where(x => x.PurchaseDate >= filters.StartEntryDate);
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.PurchaseDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.PurchaseDate <= filters.EndEntryDate);
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.PurchaseDate <= filters.EndEntryDate);
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.PurchaseDate <= filters.EndEntryDate);
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.PurchaseDate <= filters.EndEntryDate);
                query_OneStopQualification = query_OneStopQualification.Where(x => x.PurchaseDate <= filters.EndEntryDate);
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.PurchaseDate <= filters.EndEntryDate);
            }

            var queryOneStopInSuranceList = await GetOneStopInSurance(query_OneStopInSurance);

            if (filters.CarNum.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.CarNum.Contains(filters.CarNum));
                queryOneStopInSuranceList = queryOneStopInSuranceList.Where(x => x.CarNum.Contains(filters.CarNum)).ToList();
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.TerminalID.Contains(filters.TerminalID));
                queryOneStopInSuranceList = queryOneStopInSuranceList.Where(x => x.TerminalID.Contains(filters.TerminalID)).ToList();
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CarNumArray != null)
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => filters.CarNumArray.Contains(x.CarNum));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => filters.CarNumArray.Contains(x.CarNum));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => filters.CarNumArray.Contains(x.CarNum));
                queryOneStopInSuranceList = queryOneStopInSuranceList.Where(x => filters.CarNumArray.Contains(x.CarNum)).ToList();
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (filters.TerminalIDArray != null)
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                queryOneStopInSuranceList = queryOneStopInSuranceList.Where(x => filters.TerminalIDArray.Contains(x.TerminalID)).ToList();
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
            }

            var queryOneStopAnnualAuditList = await GetOneStopAnnualAudit(query_OneStopAnnualAudit);
            var queryOneStopAnnualDetectionList = await GetOneStopAnnualDetection(query_OneStopAnnualDetection);
            var queryOneStopBusinessLicenseList = await GetOneStopBusinessLicense(query_OneStopBusinessLicense);
            var queryOneStopQualificationList = await GetOneStopQualification(query_OneStopQualification);
            var queryOneStopTransferList = await GetOneStopTransfer(query_OneStopTransfer);


            //将俩变数据整合到一起
            var query = queryOneStopAnnualAuditList.Concat(queryOneStopAnnualDetectionList);
            query = query.Concat(queryOneStopBusinessLicenseList);
            query = query.Concat(queryOneStopInSuranceList);
            query = query.Concat(queryOneStopQualificationList);
            query = query.Concat(queryOneStopTransferList);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }

            return query.ToList();
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="queryList"></param>
        private async Task CacheNoExistCarNum(SelectEntryFilters filters, IQueryable<InstallPaymentEntity> queryInstallPayment, IQueryable<ServiceFeeRecordsEntity> queryServiceFeeRecords)
        {
            string[] queryInstallCarNumArray;
            string[] queryServiceCarNumArray;

            queryInstallCarNumArray = await queryInstallPayment.Select(a => a.CarNum.Trim()).ToArrayAsync();
            queryServiceCarNumArray = await queryServiceFeeRecords.Select(a => a.CarNum.Trim()).ToArrayAsync();
            var carNumArray = queryInstallCarNumArray.Union(queryServiceCarNumArray).ToArray<string>(); //剔除重复项

            string[] differenceCarNumArray = filters.CarNumArray.Except(carNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceCarNumArrayString, options);
        }


        /// <summary>
        /// 将安装费回款的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="query_InstallPayment">安装费回款数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetInstallPaymentList(IQueryable<InstallPaymentEntity> query_InstallPayment)
        {
            var queryInstallPaymentList = await (from s in query_InstallPayment
                                                    select new SelectEntryDto()
                                                    {
                                                        BasicInformationId = s.BasicInformationId,
                                                        InstallId = s.InstallId,
                                                        BatchId = s.BatchId,
                                                        CostomerUnit = s.CostomerUnit,
                                                        MotorCade = s.MotorCade,
                                                        CarNum = s.CarNum,
                                                        SelfMadeNumber = s.SelfMadeNumber,
                                                        TerminalID = s.TerminalID,
                                                        EquipmentName = s.EquipmentName,
                                                        DepartmentId = s.DepartmentId,
                                                        DepartmentName = s.DepartmentName,
                                                        BusinessId = s.BusinessId,
                                                        Business = s.Business,
                                                        EntryDate = s.EntryDate,
                                                        EntryBusinessId = s.EntryBusinessId,
                                                        EntryBusiness = s.EntryBusiness,
                                                        FirstSignerId = s.FirstSignerId,
                                                        FirstSigner = s.FirstSigner,
                                                        FirstSigningTime = s.FirstSigningTime,
                                                        InstallDate = s.InstallDate,
                                                        Remarks = s.Remarks,
                                                        MarketFee = s.MarketFee,
                                                        Id = s.Id,
                                                        CreateDateTime = s.CreateDateTime,
                                                        Creator = s.Creator,
                                                        Updater = s.Updater,
                                                        UpdateTime = s.UpdateTime,
                                                        IsDeleted = s.IsDeleted,
                                                        NextTimePayDate = s.NextTimePayDate,
                                                        EntryAmount = s.EntryAmount,
                                                        EntryType = s.EntryType,
                                                        CostType = s.CostType,
                                                        CheckStatus = s.CheckStatus,
                                                        PreferentialMonths = s.PreferentialMonths,
                                                    }).ToListAsync();

            return queryInstallPaymentList;
        }

        /// <summary>
        /// 将服务费回款的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="query_ServiceFeeRecords">服务费回款数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetServiceFeeRecordsList(IQueryable<ServiceFeeRecordsEntity> query_ServiceFeeRecords)
        {
            var queryServiceFeeRecordsList = await (from s in query_ServiceFeeRecords
                                 select new SelectEntryDto()
                                 {
                                     BasicInformationId = s.BasicInformationId,
                                     InstallId = s.InstallId,
                                     BatchId = s.BatchId,
                                     CostomerUnit = s.CostomerUnit,
                                     MotorCade = s.MotorCade,
                                     CarNum = s.CarNum,
                                     SelfMadeNumber = s.SelfMadeNumber,
                                     TerminalID = s.TerminalID,
                                     EquipmentName = s.EquipmentName,
                                     DepartmentId = s.DepartmentId,
                                     DepartmentName = s.DepartmentName,
                                     BusinessId = s.BusinessId,
                                     Business = s.Business,
                                     EntryDate = s.EntryDate,
                                     EntryBusinessId = s.EntryBusinessId,
                                     EntryBusiness = s.EntryBusiness,
                                     FirstSignerId = s.FirstSignerId,
                                     FirstSigner = s.FirstSigner,
                                     FirstSigningTime = s.FirstSigningTime,
                                     InstallDate = s.InstallDate,
                                     Remarks = s.Remarks,
                                     MarketFee = s.MarketFee,
                                     Id = s.Id,
                                     CreateDateTime = s.CreateDateTime,
                                     Creator = s.Creator,
                                     Updater = s.Updater,
                                     UpdateTime = s.UpdateTime,
                                     IsDeleted = s.IsDeleted,
                                     NextTimePayDate = s.NextTimePayDate,
                                     EntryAmount = s.EntryAmount,
                                     EntryType = s.EntryType,
                                     CostType = s.CostType,
                                     CheckStatus = s.CheckStatus,
                                     PreferentialMonths = s.PreferentialMonths,
                                 }).ToListAsync();

            return queryServiceFeeRecordsList;
        }

        /// <summary>
        /// 将一站式年审的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopAnnualAudit">年审数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetOneStopAnnualAudit(IQueryable<OneStopAnnualAuditEntity> oneStopAnnualAudit)
        {
            var oneStopAnnualAuditList = await oneStopAnnualAudit.ToListAsync();
            var oneStopAnnualAuditGroupByList = oneStopAnnualAuditList.GroupBy(x => x.BatchRecordedId).Select(x => x.FirstOrDefault()).ToList();

            var queryOneStopAnnualAuditList = (from i in oneStopAnnualAuditGroupByList
                                               select new SelectEntryDto()
                                               {
                                                   CostomerUnit = "一站式年审",
                                                   EntryBusinessId = i.BelongsPersonId,
                                                   EntryBusiness = i.BelongsPerson,
                                                   Remarks = i.Remarks,
                                                   EntryDate = i.PurchaseDate,
                                                   Id = i.Id,
                                                   EntryType = i.EntryType,
                                                   CostType = "年审",
                                                   CheckStatus = "已审核",
                                                   BatchId = i.BatchRecordedId,
                                                   TerminalID =""
                                                   
                                               }).ToList();

            foreach(var item in queryOneStopAnnualAuditList)
            {
                var queryList = oneStopAnnualAuditList.Where(x => x.BatchRecordedId == item.BatchId).ToList();
                item.CarNum = queryList.Select(x => x.CarNum)?.Join(",");
                item.EntryAmount = queryList.Sum(x => x.AnnualAuditFees);
            }

            return queryOneStopAnnualAuditList;
        }

        /// <summary>
        /// 将一站式年检的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopAnnualDetection">年检数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetOneStopAnnualDetection(IQueryable<OneStopAnnualDetectionEntity> oneStopAnnualDetection)
        {
            var queryOneStopAnnualDetectionList =await (from i in oneStopAnnualDetection
                                                   select new SelectEntryDto()
                                                   {
                                                       CostomerUnit = "一站式年检",
                                                       CarNum = i.CarNum,
                                                       TerminalID = i.TerminalID,
                                                       EntryBusinessId = i.BelongsPersonId,
                                                       EntryBusiness = i.BelongsPerson,
                                                       Remarks = i.Remarks,
                                                       EntryDate = i.PurchaseDate,
                                                       Id = i.Id,
                                                       EntryAmount = i.DetectionFees,
                                                       EntryType = i.EntryType,
                                                       CostType = "年检",
                                                       CheckStatus = "已审核",
                                                   }).ToListAsync();

            return queryOneStopAnnualDetectionList;
        }

        /// <summary>
        /// 将一站式一站式工商营业执照的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopBusinessLicense">工商营业执照数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetOneStopBusinessLicense(IQueryable<OneStopBusinessLicenseEntity> oneStopBusinessLicense)
        {
            var queryOneStopBusinessLicenseList =await (from i in oneStopBusinessLicense
                                                   select new SelectEntryDto()
                                                   {
                                                       CostomerUnit = "一站式工商营业执照",
                                                       CarNum = i.CarNum,
                                                       TerminalID = i.TerminalID,
                                                       EntryBusinessId = i.BelongsPersonId,
                                                       EntryBusiness = i.BelongsPerson,
                                                       Remarks = i.Remarks,
                                                       EntryDate = i.PurchaseDate,
                                                       Id = i.Id,
                                                       EntryAmount = i.BusinessLicenseFees,
                                                       EntryType = i.EntryType,
                                                       CostType = "工商营业执照",
                                                       CheckStatus = "已审核",
                                                   }).ToListAsync();

            return queryOneStopBusinessLicenseList;
        }

        /// <summary>
        /// 将一站式从业资格证的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopQualification">从业资格证数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetOneStopQualification(IQueryable<OneStopQualificationEntity> oneStopQualification)
        {

            var queryOneStopQualificationList =await (from i in oneStopQualification
                                                 select new SelectEntryDto()
                                                 {
                                                     CostomerUnit = "一站式从业资格证",
                                                     CarNum = i.Name,
                                                     EntryBusinessId = i.BelongsPersonId,
                                                     EntryBusiness = i.BelongsPerson,
                                                     Remarks = i.Remarks,
                                                     EntryDate = i.PurchaseDate,
                                                     Id = i.Id,
                                                     EntryAmount = i.Amount,
                                                     EntryType = i.EntryType,
                                                     CostType = "从业资格证",
                                                     CheckStatus = "已审核",
                                                 }).ToListAsync();

            return queryOneStopQualificationList;
        }

        /// <summary>
        /// 将一站式过户的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopTransfer">过户数据</param>
        /// <returns></returns>
        private static async Task<List<SelectEntryDto>> GetOneStopTransfer(IQueryable<OneStopTransferEntity> oneStopTransfer)
        {
            var queryOneStopTransferList =await (from i in oneStopTransfer
                                            select new SelectEntryDto()
                                            {
                                                CostomerUnit = "一站式过户",
                                                CarNum = i.CarNum,
                                                TerminalID = i.TerminalID,
                                                EntryBusinessId = i.BelongsPersonId,
                                                EntryBusiness = i.BelongsPerson,
                                                Remarks = i.Remarks,
                                                EntryDate = i.PurchaseDate,
                                                Id = i.Id,
                                                EntryAmount = i.TransferFees,
                                                EntryType = i.EntryType,
                                                CostType = "过户",
                                                CheckStatus = "已审核",
                                            }).ToListAsync();

            return queryOneStopTransferList;
        }

        /// <summary>
        /// 将一站式保险的数据转化为新装回款表Dto
        /// </summary>
        /// <param name="oneStopInSuranceList">保险数据</param>
        /// <param name="oneStopinSurancePurchaseTypes">保险类型数据</param>
        /// <returns></returns>
        private async Task<List<SelectEntryDto>> GetOneStopInSurance(IQueryable<OneStopInSuranceEntity> oneStopInSuranceList)
        {

            var queryOneStopInSuranceList = await (from i in oneStopInSuranceList
                                                  select new SelectEntryDto()
                                                  {
                                                      CostomerUnit = "一站式保险",
                                                      EntryBusinessId = i.BelongsPersonId,
                                                      EntryBusiness = i.BelongsPerson,
                                                      Remarks = i.Remarks,
                                                      EntryDate = i.PurchaseDate,
                                                      Id = i.Id,
                                                      EntryType = i.EntryType,
                                                      CostType = "保险",
                                                      CheckStatus = "已审核",
                                                      TerminalID = ""
                                                  }).ToListAsync();

            var qeuryIdArray = oneStopInSuranceList.Select(x => x.Id).ToArray();
            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && qeuryIdArray.Contains(x.OneStopinSuranceId)).ToListAsync();

            foreach (var item in queryOneStopInSuranceList)
            {
                var typeList = queryOneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.Id).ToList();
                var typeGroupByList = typeList.GroupBy(x => x.CarNum).Select(x => x.FirstOrDefault()).ToList();

                item.CarNum = typeGroupByList.Select(x => x.CarNum)?.Join(",");
                item.EntryAmount = typeList.Sum(x=>x.CommissionOneMoney);
            }

            return queryOneStopInSuranceList;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<SelectEntryDto>> SearchEntryDataAsync(SelectEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<SelectEntryDto>(1, 0);

            IQueryable<CollectionEntity> queryCollection = QueryFilters(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryCollectionList = await queryCollection.Skip(skip).Take(filters.rows).ToListAsync();

            var collectionIds = queryCollectionList.Select(x=>x.Id).ToList();

            var commissionList = await _context.Commission.Where(x => !x.IsDeleted && collectionIds.Contains(x.ForeignKeysId)).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

            var queryList = from i in queryCollectionList
                            join c in commission on i.Id equals c.ForeignKeysId into gj
                            from x in gj.DefaultIfEmpty()
                            select new SelectEntryDto()
                            {
                                BasicInformationId = i.BasicInformationId,
                                InstallId = i.InstallId,
                                BatchId = i.BatchId,
                                CostomerUnit = i.CostomerUnit,
                                MotorCade = i.MotorCade,
                                CarNum = i.CarNum,
                                SelfMadeNumber = i.SelfMadeNumber,
                                TerminalID = i.TerminalID,
                                EquipmentName = i.EquipmentName,
                                DepartmentId = i.DepartmentId,
                                DepartmentName = i.DepartmentName,
                                BusinessId = i.BusinessId,
                                Business = i.Business,
                                EntryBusinessId = i.EntryBusinessId,
                                EntryBusiness = i.EntryBusiness,
                                FirstSignerId = i.FirstSignerId,
                                FirstSigner = i.FirstSigner,
                                FirstSigningTime = i.FirstSigningTime,
                                InstallDate = i.InstallDate,
                                InstallFee = i.InstallFee,
                                Remarks = i.Remarks,
                                EntryDate = i.EntryDate,
                                MarketFee = i.MarketFee,
                                Id = i.Id,
                                CreateDateTime = i.CreateDateTime,
                                Creator = i.Creator,
                                Updater = i.Updater,
                                UpdateTime = i.UpdateTime,
                                IsDeleted = i.IsDeleted,
                                NextTimePayDate = i.NextTimePayDate,
                                EntryAmount = i.EntryAmount,
                                EntryType = i.EntryType,
                                CostType = i.CostType,
                                CheckStatus = i.CheckStatus,
                                ReceivablesTime = x?.ReceivablesTime,
                                CollectionDate = x?.CollectionDate,
                                CommissionAmount = x?.CommissionAmount,
                                DeductionAmount = x?.DeductionAmount,
                                DepartmentFee = x?.DepartmentFee,
                                CommissionPoint = x?.CommissionPoint,
                                SurplusCommissionAmount = x?.SurplusCommissionAmount,
                            };

            return new PagedResult<SelectEntryDto>
            {
                rows = queryList.ToList(),
                records = await queryCollection.CountAsync(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <param name="fileName">文件名称</param>
        /// <param name="name">操作人</param>
        public async Task<bool> ImportExcel(SelectEntryFilters filters, string fileName, string name)
        {
            bool flag = false;
            try
            {
                if (filters == null || (filters.CarNum.IsBlank() && filters.TerminalID.IsBlank() && filters.CarNumArray == null && filters.TerminalIDArray == null && filters.CostomerUnit.IsBlank() && filters.DepartmentId.IsBlank() && filters.BusinessId.IsBlank() && filters.EntryBusinessId.IsBlank() && filters.StartEntryDate == null && filters.EndEntryDate == null))
                {
                    return false;
                }
                var gpsData = await GetGPSEntryDataList(filters);
                var oneStopData = await GetOneStopData(filters);

                //将数据整合到一起(Gps费用+一站式费用)
                var query = gpsData.Concat(oneStopData);

                var querySkipList = query.ToList();

                var queryIdArray = querySkipList.Where(x => x.CostType == "安装费" || x.CostType == "服务费").Select(x => x.Id).ToArray();
                var queryBasicInformationIdArray = querySkipList.Where(x => x.CostType == "安装费" || x.CostType == "服务费").Select(x => x.BasicInformationId).ToArray();
                var commissionList = await _context.Commission.Where(x => !x.IsDeleted && queryIdArray.Contains(x.ForeignKeysId)).ToListAsync();
                var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
                var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First()).ToList();
                foreach (var item in querySkipList)
                {
                    if (item.CostType == "安装费" || item.CostType == "服务费")
                    {
                        var queryCommission = commission.FirstOrDefault(x => x.ForeignKeysId == item.Id);
                        if (queryCommission != null)
                        {
                            item.ReceivablesTime = queryCommission.ReceivablesTime;
                            item.CollectionDate = queryCommission.CollectionDate;
                            item.CommissionAmount = queryCommission.CommissionAmount;
                            item.DeductionAmount = queryCommission.DeductionAmount;
                            item.DepartmentFee = queryCommission.DepartmentFee;
                            item.CommissionPoint = queryCommission.CommissionPoint;
                            item.SurplusCommissionAmount = queryCommission.SurplusCommissionAmount;
                        }

                        var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                        if (basicInformation != null)
                        {
                            item.CarType = basicInformation.CarType;
                        }
                    }
                }

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("费用类型", typeof(string));
                dt.Columns.Add("部门", typeof(string));
                dt.Columns.Add("单位名称", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("安装业务员", typeof(string));
                dt.Columns.Add("入账业务员", typeof(string));
                dt.Columns.Add("第一签约人", typeof(string));
                dt.Columns.Add("第一签约时间", typeof(string));
                dt.Columns.Add("安装日期", typeof(string));
                dt.Columns.Add("应回款时间", typeof(string));
                dt.Columns.Add("入账时间", typeof(string));
                dt.Columns.Add("入账方式", typeof(string));
                dt.Columns.Add("入账金额", typeof(string));
                dt.Columns.Add("下次缴费时间", typeof(string));
                dt.Columns.Add("提成金额", typeof(string));
                dt.Columns.Add("扣款金额", typeof(string));
                dt.Columns.Add("部门经费", typeof(string));
                dt.Columns.Add("剩余提成金额", typeof(string));
                dt.Columns.Add("提成点数", typeof(string));
                dt.Columns.Add("市场费", typeof(string));
                dt.Columns.Add("车类型", typeof(string));
                dt.Columns.Add("审核状态", typeof(string));

                foreach (SelectEntryDto ve in query)
                {
                    DataRow row = dt.NewRow();
                    row["费用类型"] = ve.CostType;
                    row["部门"] = ve.DepartmentName;
                    row["单位名称"] = ve.CostomerUnit;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["安装业务员"] = ve.Business;
                    row["入账业务员"] = ve.EntryBusiness;
                    row["第一签约人"] = ve.FirstSigner;
                    row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                    row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                    row["应回款时间"] = ve.ReceivablesTime == null ? "" : Convert.ToDateTime(ve.ReceivablesTime).ToString("yyyy-MM-dd");
                    row["入账时间"] = ve.EntryDate == null ? "" : Convert.ToDateTime(ve.EntryDate).ToString("yyyy-MM-dd");
                    row["入账方式"] = ve.EntryType;
                    row["入账金额"] = String.Format("{0:N2}", ve.EntryAmount);
                    row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                    row["提成金额"] = String.Format("{0:N2}", ve.CommissionAmount);
                    row["扣款金额"] = String.Format("{0:N2}", ve.DeductionAmount);
                    row["部门经费"] = String.Format("{0:N2}", ve.DepartmentFee);
                    row["剩余提成金额"] = String.Format("{0:N2}", ve.SurplusCommissionAmount);
                    row["提成点数"] = ve.CommissionPoint;
                    row["市场费"] = String.Format("{0:N2}", ve.MarketFee);
                    row["车类型"] = ve.CarType;
                    row["审核状态"] = string.IsNullOrEmpty(ve.CheckStatus) ? "未审核" : ve.CheckStatus;
                    dt.Rows.Add(row);
                }

                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;
             
                var sheetName = "财务入账查询资料";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【入账查询导出】" + ex.ToString());
            }

            return flag;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <param name="fileName">文件名称</param>
        /// <param name="name">操作人</param>
        public async Task<bool> ExportExcel(SelectEntryFilters filters, string fileName, string name)
        {
            bool flag = false;
            try
            {
                IQueryable<CollectionEntity> queryCollection = QueryFilters(filters);

                var queryCollectionList = await queryCollection.ToListAsync();

                var collectionIds = queryCollectionList.Select(x => x.Id).ToList();

                var commissionList = await _context.Commission.Where(x => !x.IsDeleted && collectionIds.Contains(x.ForeignKeysId)).ToListAsync();

                //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
                var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

                var queryList = from i in queryCollectionList
                                join c in commission on i.Id equals c.ForeignKeysId into gj
                                from x in gj.DefaultIfEmpty()
                                select new SelectEntryDto()
                                {
                                    BasicInformationId = i.BasicInformationId,
                                    InstallId = i.InstallId,
                                    BatchId = i.BatchId,
                                    CostomerUnit = i.CostomerUnit,
                                    MotorCade = i.MotorCade,
                                    CarNum = i.CarNum,
                                    SelfMadeNumber = i.SelfMadeNumber,
                                    TerminalID = i.TerminalID,
                                    EquipmentName = i.EquipmentName,
                                    DepartmentId = i.DepartmentId,
                                    DepartmentName = i.DepartmentName,
                                    BusinessId = i.BusinessId,
                                    Business = i.Business,
                                    EntryBusinessId = i.EntryBusinessId,
                                    EntryBusiness = i.EntryBusiness,
                                    FirstSignerId = i.FirstSignerId,
                                    FirstSigner = i.FirstSigner,
                                    FirstSigningTime = i.FirstSigningTime,
                                    InstallDate = i.InstallDate,
                                    InstallFee = i.InstallFee,
                                    Remarks = i.Remarks,
                                    EntryDate = i.EntryDate,
                                    MarketFee = i.MarketFee,
                                    Id = i.Id,
                                    CreateDateTime = i.CreateDateTime,
                                    Creator = i.Creator,
                                    Updater = i.Updater,
                                    UpdateTime = i.UpdateTime,
                                    IsDeleted = i.IsDeleted,
                                    NextTimePayDate = i.NextTimePayDate,
                                    EntryAmount = i.EntryAmount,
                                    EntryType = i.EntryType,
                                    CostType = i.CostType,
                                    CheckStatus = i.CheckStatus,
                                    ReceivablesTime = x?.ReceivablesTime,
                                    CollectionDate = x?.CollectionDate,
                                    CommissionAmount = x?.CommissionAmount,
                                    DeductionAmount = x?.DeductionAmount,
                                    DepartmentFee = x?.DepartmentFee,
                                    CommissionPoint = x?.CommissionPoint,
                                    SurplusCommissionAmount = x?.SurplusCommissionAmount,
                                };

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("费用类型", typeof(string));
                dt.Columns.Add("部门", typeof(string));
                dt.Columns.Add("单位名称", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("安装业务员", typeof(string));
                dt.Columns.Add("入账业务员", typeof(string));
                dt.Columns.Add("第一签约人", typeof(string));
                dt.Columns.Add("第一签约时间", typeof(string));
                dt.Columns.Add("安装日期", typeof(string));
                dt.Columns.Add("应回款时间", typeof(string));
                dt.Columns.Add("入账时间", typeof(string));
                dt.Columns.Add("入账方式", typeof(string));
                dt.Columns.Add("入账金额", typeof(string));
                dt.Columns.Add("下次缴费时间", typeof(string));
                dt.Columns.Add("提成金额", typeof(string));
                dt.Columns.Add("扣款金额", typeof(string));
                dt.Columns.Add("部门经费", typeof(string));
                dt.Columns.Add("剩余提成金额", typeof(string));
                dt.Columns.Add("提成点数", typeof(string));
                dt.Columns.Add("市场费", typeof(string));
                dt.Columns.Add("车类型", typeof(string));
                dt.Columns.Add("审核状态", typeof(string));

                foreach (SelectEntryDto ve in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["费用类型"] = ve.CostType;
                    row["部门"] = ve.DepartmentName;
                    row["单位名称"] = ve.CostomerUnit;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["安装业务员"] = ve.Business;
                    row["入账业务员"] = ve.EntryBusiness;
                    row["第一签约人"] = ve.FirstSigner;
                    row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                    row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                    row["应回款时间"] = ve.ReceivablesTime == null ? "" : Convert.ToDateTime(ve.ReceivablesTime).ToString("yyyy-MM-dd");
                    row["入账时间"] = ve.EntryDate == null ? "" : Convert.ToDateTime(ve.EntryDate).ToString("yyyy-MM-dd");
                    row["入账方式"] = ve.EntryType;
                    row["入账金额"] = String.Format("{0:N2}", ve.EntryAmount);
                    row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                    row["提成金额"] = String.Format("{0:N2}", ve.CommissionAmount);
                    row["扣款金额"] = String.Format("{0:N2}", ve.DeductionAmount);
                    row["部门经费"] = String.Format("{0:N2}", ve.DepartmentFee);
                    row["剩余提成金额"] = String.Format("{0:N2}", ve.SurplusCommissionAmount);
                    row["提成点数"] = ve.CommissionPoint;
                    row["市场费"] = String.Format("{0:N2}", ve.MarketFee);
                    row["车类型"] = ve.CarType;
                    row["审核状态"] = string.IsNullOrEmpty(ve.CheckStatus) ? "未审核" : ve.CheckStatus;
                    dt.Rows.Add(row);
                }

                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;

                var sheetName = "财务入账查询资料";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【入账查询导出】" + ex.ToString());
            }

            return flag;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private IQueryable<CollectionEntity> QueryFilters(SelectEntryFilters filters)
        {
            var queryCollection = _context.Collection.Where(x => !x.IsDeleted);

            if (filters.CarNum.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryCollection = queryCollection.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryCollection = queryCollection.Where(x => filters.TerminalIDArray.ToArray().Contains(x.TerminalID));
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.DepartmentId.Contains(filters.DepartmentId));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.BusinessId.Contains(filters.BusinessId));
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.EntryBusinessId.Contains(filters.EntryBusinessId));
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryCollection = queryCollection.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryCollection = queryCollection.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryCollection = queryCollection.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    queryCollection = queryCollection.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }

            return queryCollection;
        }

        public static void Delay(int milliSecond)
        {
            int start = Environment.TickCount;
            while (Math.Abs(Environment.TickCount - start) < milliSecond)//毫秒
            {
                continue;
            }
        }

        /// <summary>
        /// 返回时间字段的值
        /// </summary>
        /// <param name="commissionList">提成列表</param>
        /// <param name="id">实体ID</param>
        /// <param name="field">字段</param>
        /// <returns></returns>
        public DateTime? GetCommissionDateTimeFieldValue(List<CommissionEntity> commissionList, string id, string field)
        {
            DateTime? fieldValue = null;
            CommissionEntity entity = commissionList.Where(x => x.ForeignKeysId == id).FirstOrDefault();
            if (null != entity)
            {
                if (field == "ReceivablesTime")
                    fieldValue = entity.ReceivablesTime;
                else if (field == "CollectionDate")
                    fieldValue = entity.CollectionDate;
            }
            return fieldValue;
        }

        /// <summary>
        /// 返回数字字段的值
        /// </summary>
        /// <param name="commissionList">提成列表</param>
        /// <param name="id">实体ID</param>
        /// <param name="field">字段</param>
        /// <returns></returns>
        public Decimal? GetCommissionDecimalFieldValue(List<CommissionEntity> commissionList, string id, string field)
        {
            Decimal? fieldValue = null;
            CommissionEntity entity = commissionList.Where(x => x.ForeignKeysId == id).FirstOrDefault();
            if (null != entity)
            {
                if (field == "CommissionAmount")
                    fieldValue = entity.CommissionAmount;
                else if (field == "DeductionAmount")
                    fieldValue = entity.DeductionAmount;
                else if (field == "DepartmentFee")
                    fieldValue = entity.DepartmentFee;
                else if (field == "CommissionPoint")
                    fieldValue = entity.CommissionPoint;
                else if (field == "SurplusCommissionAmount")
                    fieldValue = entity.SurplusCommissionAmount;
            }
            return fieldValue;
        }
    }
}