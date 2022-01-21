using AutoMapper;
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
using Jcts.Core.Infrastructure.Utilities;
using log4net;
using JC.Core.Infrastructure.Utilities;
using System.Collections.Generic;
using JC.Core.Data.Entity;

namespace JC.Core.Services.AppServices
{
    public class SelectEntryService : ISelectEntryService
    {
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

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

            var query_InstallPayment = from i in _context.InstallPayment
                                       join b in _context.InstallAccount on i.InstallAccountId equals b.Id
                                       where !i.IsDeleted && !b.IsDeleted
                                       select i;

            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select s;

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

            var query_InstallPaymentList = query_InstallPayment.ToList();
            var query_ServiceFeeRecordsList = query_ServiceFeeRecords.ToList();

            var commissionList = _context.Commission.Where(x => !x.IsDeleted).ToList();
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
                              ReceivablesTime = x == null ? null : x.ReceivablesTime,
                              CollectionDate = x == null ? null : x.CollectionDate,
                              CommissionAmount = x == null ? null : x.CommissionAmount,
                              DeductionAmount = x == null ? null : x.DeductionAmount,
                              DepartmentFee = x == null ? null : x.DepartmentFee,
                              CommissionPoint = x == null ? null : x.CommissionPoint,
                              SurplusCommissionAmount = x == null ? null : x.SurplusCommissionAmount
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
                              ReceivablesTime = x == null ? null : x.ReceivablesTime,
                              CollectionDate = x == null ? null : x.CollectionDate,
                              CommissionAmount = x == null ? null : x.CommissionAmount,
                              DeductionAmount = x == null ? null : x.DeductionAmount,
                              DepartmentFee = x == null ? null : x.DepartmentFee,
                              CommissionPoint = x == null ? null : x.CommissionPoint,
                              SurplusCommissionAmount = x == null ? null : x.SurplusCommissionAmount
                          };

            //将俩变数据整合到一起
            var query = query_A.Concat(query_B);

            var skip = 0;
            var queryList = query;
            skip = Math.Max((filters.page - 1) * filters.rows, 0);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = query.OrderByDescending(x => x.CreateDateTime);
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

            queryList = query.Select(x => new SelectEntryDto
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

            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<SelectEntryDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <param name="name">操作人</param>
        public async Task<bool> ImportExcel(SelectEntryFilters filters, string name)
        {
            int count = 0;
            try
            {
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();

                var query_InstallPayment = from i in _context.InstallPayment
                                           join b in _context.InstallAccount on i.InstallAccountId equals b.Id
                                           where !i.IsDeleted && !b.IsDeleted
                                           select i;

                var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                              join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                              where !s.IsDeleted && !b.IsDeleted
                                              select s;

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

                var query_InstallPaymentList = query_InstallPayment.ToList();
                var query_ServiceFeeRecordsList = query_ServiceFeeRecords.ToList();

                var commissionList = _context.Commission.Where(x => !x.IsDeleted).ToList();
                //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
                var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());
                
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
                                  ReceivablesTime = x == null ? null : x.ReceivablesTime,
                                  CollectionDate = x == null ? null : x.CollectionDate,
                                  CommissionAmount = x == null ? null : x.CommissionAmount,
                                  DeductionAmount = x == null ? null : x.DeductionAmount,
                                  DepartmentFee = x == null ? null : x.DepartmentFee,
                                  CommissionPoint = x == null ? null : x.CommissionPoint,
                                  SurplusCommissionAmount = x == null ? null : x.SurplusCommissionAmount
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
                                  ReceivablesTime = x == null ? null : x.ReceivablesTime,
                                  CollectionDate = x == null ? null : x.CollectionDate,
                                  CommissionAmount = x == null ? null : x.CommissionAmount,
                                  DeductionAmount = x == null ? null : x.DeductionAmount,
                                  DepartmentFee = x == null ? null : x.DepartmentFee,
                                  CommissionPoint = x == null ? null : x.CommissionPoint,
                                  SurplusCommissionAmount = x == null ? null : x.SurplusCommissionAmount
                              };

                //将俩变数据整合到一起
                //var query = query_A.Concat(query_B);

                //添加Excel列头
                DataTable dt = new DataTable();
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

                var basicEntity = _context.BasicInformation.Where(x => !x.IsDeleted);
                var carType = "";
                foreach (SelectEntryDto ve in query_A)
                {
                    if (ve.BasicInformationId.IsNotBlank())
                        carType = basicEntity.FirstOrDefault(x => x.Id == ve.BasicInformationId).CarType;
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
                    row["车类型"] = carType;
                    row["审核状态"] = string.IsNullOrEmpty(ve.CheckStatus) ? "未审核" : ve.CheckStatus;
                    dt.Rows.Add(row);
                }

                foreach (SelectEntryDto ve in query_B)
                {
                    if (ve.BasicInformationId.IsNotBlank())
                        carType = basicEntity.FirstOrDefault(x => x.Id == ve.BasicInformationId).CarType;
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
                    row["车类型"] = carType;
                    row["审核状态"] = string.IsNullOrEmpty(ve.CheckStatus) ? "未审核" : ve.CheckStatus;
                    dt.Rows.Add(row);
                }

                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务入账查询资料.xls";
                //引用样式
                ExcelHelper eh = new ExcelHelper(path);
                var sheetname = "财务入账查询资料";
                count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

                sw.Stop();
                TimeSpan ts = sw.Elapsed;
                log.Info("【入账查询导出】操作人：" + name + "，操作时间：" + DateTime.Now + "，导出" + (count - 2) + "条数据，执行时间（秒数）：" + ts.ToString());
                //Thread.Sleep(120000); 模拟延迟
            }
            catch (Exception ex)
            {
                log.Error("【入账查询导出】" + ex.ToString());
            }

            if (count == 0 || count == -1)
                return false;
            else
                return true;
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