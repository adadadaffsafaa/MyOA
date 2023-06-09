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

namespace JC.Core.Services.AppServices
{
    public class SelectEntryService : ISelectEntryService
    {
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Infrastructure.Utilities.Constants.Log4net.RepositoryName, Infrastructure.Utilities.Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public SelectEntryService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<SelectEntryDto>> SearchAsync(SelectEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<SelectEntryDto>(1, 0);

            var query_InstallPayment = _context.InstallPayment.Where(x => !x.IsDeleted);

            var query_ServiceFeeRecords = _context.ServiceFeeRecords.Where(x => !x.IsDeleted);

            if (filters.CarNum.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.CarNum.Contains(filters.CarNum));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => filters.CarNumArray.Contains(x.CarNum));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => filters.TerminalIDArray.ToArray().Contains(x.TerminalID));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.TerminalIDArray.ToArray().Contains(x.TerminalID));
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.DepartmentId.Contains(filters.DepartmentId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.DepartmentId.Contains(filters.DepartmentId));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.BusinessId.Contains(filters.BusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.BusinessId.Contains(filters.BusinessId));
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryBusinessId.Contains(filters.EntryBusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryBusinessId.Contains(filters.EntryBusinessId));
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query_InstallPayment = query_InstallPayment.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }

            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();

            var commissionList = await _context.Commission.Where(x => !x.IsDeleted).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x=>x.ForeignKeysId).Select(g => g.First());

            var query_A = from i in query_InstallPaymentList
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
                              PreferentialAmount = i.PreferentialAmount,
                              PreferentialMonths = i.PreferentialMonths,
                          };

            var query_B = from s in query_ServiceFeeRecordsList
                          join c in commission on s.Id equals c.ForeignKeysId into gj
                          from x in gj.DefaultIfEmpty()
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
                              ReceivablesTime = x?.ReceivablesTime,
                              CollectionDate = x?.CollectionDate,
                              CommissionAmount = x?.CommissionAmount,
                              DeductionAmount = x?.DeductionAmount,
                              DepartmentFee = x?.DepartmentFee,
                              CommissionPoint = x?.CommissionPoint,
                              SurplusCommissionAmount = x?.SurplusCommissionAmount,
                              PreferentialAmount = s.PreferentialAmount,
                              PreferentialMonths = s.PreferentialMonths,
                          };
            
            var oneStopDate =await GetOneStopDate(filters);

            //将数据整合到一起(服务费+安装费+一站式费用)
            var query = query_A.Concat(query_B);
            query = query.Concat(oneStopDate);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            IEnumerable<SelectEntryDto> queryList = null;

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = query.OrderByDescending(x => x.EntryDate);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    queryList = query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }

            var querySkipList = queryList.Select(x => new SelectEntryDto
            {
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
                BatchId = x.BatchId,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryDate = x.EntryDate,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                InstallFee = x.InstallFee,
                ReceivableAmount = x.ReceivableAmount,
                Remarks = x.Remarks,
                MarketFee = x.MarketFee,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                CostType = x.CostType,
                NextTimePayDate = x.NextTimePayDate,
                EntryAmount = x.EntryAmount,
                EntryType = x.EntryType,
                CheckStatus = x.CheckStatus,
                ReceivablesTime = x.ReceivablesTime,
                CollectionDate = x.CollectionDate,
                CommissionAmount = x.CommissionAmount,
                DeductionAmount = x.DeductionAmount,
                DepartmentFee = x.DepartmentFee,
                CommissionPoint = x.CommissionPoint,
                SurplusCommissionAmount = x.SurplusCommissionAmount,
                PreferentialAmount=x.PreferentialAmount,
                PreferentialMonths=x.PreferentialMonths,

            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<SelectEntryDto>
            {
                rows = querySkipList.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 返回一站式入账的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<SelectEntryDto>> GetOneStopDate(SelectEntryFilters filters)
        {
            //一站式入账
            var query_OneStopAnnualAudit = _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopAnnualDetection = _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopBusinessLicense = _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopInSurance = _context.OneStopInSurance.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopQualification = _context.OneStopQualification.Where(x => !x.IsDeleted && x.RecordedState == "已审核");
            var query_OneStopTransfer = _context.OneStopTransfer.Where(x => !x.IsDeleted && x.RecordedState == "已审核");

            if (filters.CarNum.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.CarNum.Contains(filters.CarNum));
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.TerminalID.Contains(filters.TerminalID));
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.DepartmentId.IsNotBlank() || filters.BusinessId.IsNotBlank())
            {
                query_OneStopAnnualAudit = query_OneStopAnnualAudit.Where(x => x.Id == "0");
                query_OneStopAnnualDetection = query_OneStopAnnualDetection.Where(x => x.Id == "0");
                query_OneStopBusinessLicense = query_OneStopBusinessLicense.Where(x => x.Id == "0");
                query_OneStopInSurance = query_OneStopInSurance.Where(x => x.Id == "0");
                query_OneStopQualification = query_OneStopQualification.Where(x => x.Id == "0");
                query_OneStopTransfer = query_OneStopTransfer.Where(x => x.Id == "0");
            }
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

            var query_OneStopAnnualAuditList = await query_OneStopAnnualAudit.ToListAsync();
            var query_OneStopAnnualDetectionList = await query_OneStopAnnualDetection.ToListAsync();
            var query_OneStopBusinessLicenseList = await query_OneStopBusinessLicense.ToListAsync();
            var query_OneStopInSuranceList = await query_OneStopInSurance.ToListAsync();
            var query_OneStopQualificationList = await query_OneStopQualification.ToListAsync();
            var query_OneStopTransferList = await query_OneStopTransfer.ToListAsync();

            var convertOneStopDate = GetConvertOneStopDate(query_OneStopAnnualAuditList, query_OneStopAnnualDetectionList, query_OneStopBusinessLicenseList, query_OneStopInSuranceList, query_OneStopQualificationList, query_OneStopTransferList);

            if (filters.CostomerUnit.IsNotBlank())
            {
                convertOneStopDate = convertOneStopDate.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit)).ToList();
            }

            return convertOneStopDate;
        }

        /// <summary>
        /// 转化一站式数据
        /// </summary>
        /// <param name="oneStopAnnualAuditList">一站式年审数据集合</param>
        /// <param name="oneStopAnnualDetectionList">一站式年检数据集合</param>
        /// <param name="oneStopBusinessLicenseList">一站式工商营业执照数据集合</param>
        /// <param name="oneStopInSuranceList">一站式保险数据集合</param>
        /// <param name="pneStopQualificationList">一站式从业资格证数据集合</param>
        /// <param name="oneStopTransferList">一站式过户数据集合</param>
        /// <returns></returns>
        public List<SelectEntryDto> GetConvertOneStopDate(List<OneStopAnnualAuditEntity> oneStopAnnualAuditList, List<OneStopAnnualDetectionEntity> oneStopAnnualDetectionList, List<OneStopBusinessLicenseEntity> oneStopBusinessLicenseList, List<OneStopInSuranceEntity> oneStopInSuranceList, List<OneStopQualificationEntity> oneStopQualificationList, List<OneStopTransferEntity> oneStopTransferList)
        {
            var queryOneStopAnnualAuditList = (from i in oneStopAnnualAuditList
                                               select new SelectEntryDto()
                                               {
                                                   CostomerUnit = "一站式年审",
                                                   CarNum = i.CarNum,
                                                   TerminalID = i.TerminalID,
                                                   EntryBusinessId = i.BelongsPersonId,
                                                   EntryBusiness = i.BelongsPerson,
                                                   Remarks = i.Remarks,
                                                   EntryDate = i.PurchaseDate,
                                                   Id = i.Id,
                                                   EntryAmount = i.AnnualAuditFees,
                                                   EntryType = i.EntryType,
                                                   CostType = "年审",
                                                   CheckStatus = "已审核",
                                               }).ToList();
            var queryOneStopAnnualDetectionList = (from i in oneStopAnnualDetectionList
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
                                                   }).ToList();
            var queryOneStopBusinessLicenseList = (from i in oneStopBusinessLicenseList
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
                                                   }).ToList();
            var queryOneStopInSuranceList = (from i in oneStopInSuranceList
                                             select new SelectEntryDto()
                                             {
                                                 CostomerUnit = "一站式保险",
                                                 CarNum = i.CarNum,
                                                 TerminalID = i.TerminalID,
                                                 EntryBusinessId = i.BelongsPersonId,
                                                 EntryBusiness = i.BelongsPerson,
                                                 Remarks = i.Remarks,
                                                 EntryDate = i.PurchaseDate,
                                                 Id = i.Id,
                                                 EntryAmount = i.CommissionOne - i.CommissionTwo,
                                                 EntryType = i.EntryType,
                                                 CostType = "保险",
                                                 CheckStatus = "已审核",
                                             }).ToList();
            var queryOneStopQualificationList = (from i in oneStopQualificationList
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
                                                 }).ToList();
            var queryOneStopTransferList = (from i in oneStopTransferList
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
                                            }).ToList();
            //将俩变数据整合到一起
            var query = queryOneStopAnnualAuditList.Concat(queryOneStopAnnualDetectionList);
            query = query.Concat(queryOneStopBusinessLicenseList);
            query = query.Concat(queryOneStopInSuranceList);
            query = query.Concat(queryOneStopQualificationList);
            query = query.Concat(queryOneStopTransferList);

            return query.ToList();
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
                var query_InstallPayment = _context.InstallPayment.Where(x => !x.IsDeleted);

                var query_ServiceFeeRecords = _context.ServiceFeeRecords.Where(x => !x.IsDeleted);

                if (filters.CarNum.IsNotBlank())
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
                }
                if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.CarNum != null && filters.CarNumArray.Contains(x.CarNum));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CarNum != null && filters.CarNumArray.Contains(x.CarNum));
                }
                if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
                }
                if (filters.DepartmentId.IsNotBlank())
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.DepartmentId.Contains(filters.DepartmentId));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.DepartmentId.Contains(filters.DepartmentId));
                }
                if (filters.BusinessId.IsNotBlank())
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.BusinessId.Contains(filters.BusinessId));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.BusinessId.Contains(filters.BusinessId));
                }
                if (filters.EntryBusinessId.IsNotBlank())
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.EntryBusinessId.Contains(filters.EntryBusinessId));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryBusinessId.Contains(filters.EntryBusinessId));
                }
                if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
                {
                    query_InstallPayment = query_InstallPayment.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                }
                if (filters.CostomerUnit.IsNotBlank())
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                }
                if (filters.StartEntryDate != null)
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                }
                if (filters.EndEntryDate != null)
                {
                    query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                    query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                }

                var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
                var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();

                var commissionList = await _context.Commission.Where(x => !x.IsDeleted).ToListAsync();
                //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
                var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

                var BasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted).ToListAsync();

                var query_A = from i in query_InstallPaymentList
                              join c in commission on i.Id equals c.ForeignKeysId into gj
                              from x in gj.DefaultIfEmpty()
                              join b in BasicInformationList on i.BasicInformationId equals b.Id into bi
                              from y in bi.DefaultIfEmpty()
                              select new SelectEntryDto()
                              {
                                  BasicInformationId = i.BasicInformationId,
                                  InstallId = i.InstallId,
                                  BatchId = i.BatchId,
                                  CostomerUnit = i.CostomerUnit,
                                  MotorCade = i.MotorCade,
                                  CarType = y?.CarType,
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
                                  SurplusCommissionAmount = x?.SurplusCommissionAmount
                              };

                var query_B = from s in query_ServiceFeeRecordsList
                              join c in commission on s.Id equals c.ForeignKeysId into gj
                              from x in gj.DefaultIfEmpty()
                              join b in BasicInformationList on s.BasicInformationId equals b.Id into bi
                              from y in bi.DefaultIfEmpty()
                              select new SelectEntryDto()
                              {
                                  BasicInformationId = s.BasicInformationId,
                                  InstallId = s.InstallId,
                                  BatchId = s.BatchId,
                                  CostomerUnit = s.CostomerUnit,
                                  MotorCade = s.MotorCade,
                                  CarType = y?.CarType,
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
                                  ReceivablesTime = x?.ReceivablesTime,
                                  CollectionDate = x?.CollectionDate,
                                  CommissionAmount = x?.CommissionAmount,
                                  DeductionAmount = x?.DeductionAmount,
                                  DepartmentFee = x?.DepartmentFee,
                                  CommissionPoint = x?.CommissionPoint,
                                  SurplusCommissionAmount = x?.SurplusCommissionAmount
                              };

                var oneStopDate = await GetOneStopDate(filters);

                //将数据整合到一起(服务费+安装费+一站式费用)
                var query = query_A.Concat(query_B);
                query = query.Concat(oneStopDate);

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