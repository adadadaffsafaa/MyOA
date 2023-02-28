using AutoMapper;
using JC.Core.Data.Entity;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using System.Text.RegularExpressions;
using JC.Core.Data.Entity.Finance;
using JC.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices
{
    public class CommissionService : ICommissionService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CommissionService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="Commission"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(CommissionAddDto commission)
        {
            var entity = _mapper.Map<CommissionAddDto, CommissionEntity>(commission);

            //去掉客户名称中的空格、回车、tab以及空行
            commission.CostomerUnit = commission.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");

            _context.Commission.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CommissionUpdateDto dto)
        {
            var entity = await _context.Commission.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);
            var str = "";
            if (null != entity)
            {
                if (entity.CommissionAmount != dto.CommissionAmount)
                    str += "提成金额由" + entity.CommissionAmount + "变更为" + dto.CommissionAmount + "；";
                if (entity.DeductionAmount != dto.DeductionAmount)
                    str += "扣款金额由" + entity.DeductionAmount + "变更为" + dto.DeductionAmount + "；";
                if (entity.DepartmentFee != dto.DepartmentFee)
                    str += "部门经费由" + entity.DepartmentFee + "变更为" + dto.DepartmentFee + "；";
                if (entity.CommissionPoint != dto.CommissionPoint)
                    str += "提成点数由" + entity.CommissionPoint + "变更为" + dto.CommissionPoint + "；";
                if (entity.SurplusCommissionAmount != dto.SurplusCommissionAmount)
                    str += "剩余提成金额由" + entity.SurplusCommissionAmount + "变更为" + dto.SurplusCommissionAmount + "；";
                entity.CommissionAmount = dto.CommissionAmount;
                entity.DeductionAmount = dto.DeductionAmount;
                entity.DepartmentFee = dto.DepartmentFee;
                entity.CommissionPoint = dto.CommissionPoint;
                entity.SurplusCommissionAmount = dto.SurplusCommissionAmount;
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;
                entity.IsAbnormal = true;
                if (str != "")
                    entity.Remarks += "【操作人:" + dto.Updater + "，操作时间:" + dto.UpdateTime + "，" + str + "】";
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CommissionDto> FindAsync(string id)
        {
            var entity = await _context.Commission.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CommissionEntity, CommissionDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.Commission.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 设置提成状态为已提成
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> SetCommissionAsync(IEnumerable<string> ids)
        {
            var entities = _context.Commission.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsCommission = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 设置提成状态为未提成
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> SetNoCommissionAsync(IEnumerable<string> ids)
        {
            var entities = _context.Commission.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsCommission = false);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 导出提成
        /// </summary>
        /// <param name="filter">查询条件</param>
        public bool Export(CommissionFilters filters)
        {
            bool flag = false;
            #region 使用回款表后，需要删掉的
            var query_A = from c in _context.Commission.Where(x => !x.IsDeleted && x.CostType == "安装费").OrderBy(x => x.CostomerUnit)
                          from i in _context.InstallPayment.Where(x => x.Id == c.ForeignKeysId && !x.IsDeleted).DefaultIfEmpty()
                          select new { c, i.TerminalID, i.EntryBusiness };

            var query_B = from c in _context.Commission.Where(x => !x.IsDeleted && x.CostType == "服务费").OrderBy(x => x.CostomerUnit)
                          from s in _context.ServiceFeeRecords.Where(x => x.Id == c.ForeignKeysId && !x.IsDeleted).DefaultIfEmpty()
                          select new { c, s.TerminalID, s.EntryBusiness };
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var query_A = from c in _context.Commission.Where(x => !x.IsDeleted && x.CostType == "安装费").OrderBy(x => x.CostomerUnit)
            //              from i in _context.Collection.Where(x => !x.IsDeleted && x.CostType == "安装费" && x.Id == c.ForeignKeysId).DefaultIfEmpty()
            //              select new { c, i.TerminalID, i.EntryBusiness };

            //var query_B = from c in _context.Commission.Where(x => !x.IsDeleted && x.CostType == "服务费").OrderBy(x => x.CostomerUnit)
            //              from s in _context.Collection.Where(x => !x.IsDeleted && x.CostType == "服务费" && x.Id == c.ForeignKeysId).DefaultIfEmpty()
            //              select new { c, s.TerminalID, s.EntryBusiness };
            #endregion

            var query = query_A.Concat(query_B);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.c.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.c.CarNum.Contains(filters.CarNum));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.c.CarNum));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.c.BusinessId == filters.BusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.c.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.c.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.c.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.FirstSigningTime != null)
            {
                query = query.Where(x => x.c.FirstSigningTime.Value == filters.FirstSigningTime);
            }
            if (filters.ReceivablesTime != null)
            {
                query = query.Where(x => x.c.ReceivablesTime.Value == filters.ReceivablesTime);
            }
            if (filters.StartCollectionDate != null)
            {
                query = query.Where(x => x.c.CollectionDate.Value >= filters.StartCollectionDate);
            }
            if (filters.EndCollectionDate != null)
            {
                query = query.Where(x => x.c.CollectionDate.Value <= filters.EndCollectionDate);
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.c.DepartmentId == filters.DepartmentId);
            }
            if (filters.CostType.IsNotBlank())
            {
                query = query.Where(x => x.c.CostType == filters.CostType);
            }
            if (filters.IsCommission.IsNotBlank())
            {
                query = query.Where(x => filters.IsCommission == "1" ? x.c.IsCommission : !x.c.IsCommission);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.c.EntryBusinessId));
            }

            DataTable dt = new();
            dt.Columns.Add("费用类型", typeof(string));
            dt.Columns.Add("部门", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("安装业务员", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("应回款时间", typeof(string));
            dt.Columns.Add("收款时间", typeof(string));
            dt.Columns.Add("入账金额", typeof(string));
            dt.Columns.Add("提成金额", typeof(string));
            dt.Columns.Add("扣款金额", typeof(string));
            dt.Columns.Add("剩余提成金额", typeof(string));
            dt.Columns.Add("部门经费", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("提成点数", typeof(string));
            dt.Columns.Add("扣款原因", typeof(string));

            foreach (var item in query)
            {
                DataRow row = dt.NewRow();
                row["费用类型"] = item.c.CostType;
                row["部门"] = item.c.DepartmentName;
                row["单位名称"] = item.c.CostomerUnit;
                row["车牌号"] = item.c.CarNum;
                row["车载号"] = item.TerminalID;
                row["安装业务员"] = item.c.Business;
                row["入账业务员"] = item.EntryBusiness;
                row["第一签约人"] = item.c.FirstSigner;
                row["安装日期"] = item.c.InstallDate == null ? "" : item.c.InstallDate.Value.ToString("yyyy-MM-dd");
                row["第一签约时间"] = item.c.FirstSigningTime == null ? "" : item.c.FirstSigningTime.Value.ToString("yyyy-MM-dd");
                row["应回款时间"] = item.c.ReceivablesTime == null ? "" : item.c.ReceivablesTime.Value.ToString("yyyy-MM-dd");
                row["收款时间"] = item.c.CollectionDate == null ? "" : item.c.CollectionDate.Value.ToString("yyyy-MM-dd");
                row["入账金额"] = item.c.EntryAmount.ToString();
                row["提成金额"] = item.c.CommissionAmount.ToString();
                row["扣款金额"] = item.c.DeductionAmount.ToString();
                row["剩余提成金额"] = item.c.SurplusCommissionAmount.ToString();
                row["部门经费"] = item.c.DepartmentFee.ToString();
                row["市场费"] = item.c.MarketFee.ToString();
                row["提成点数"] = item.c.CommissionPoint.ToString();
                row["扣款原因"] = item.c.DeductionReason;
                dt.Rows.Add(row);
            }
            var startCollectionDate = filters.StartCollectionDate == null ? "" : filters.StartCollectionDate.Value.ToString("yyyy-MM-dd");
            var endCollectionDate = filters.EndCollectionDate == null ? "" : filters.EndCollectionDate.Value.ToString("yyyy-MM-dd");
            var fileName = startCollectionDate + "至" + endCollectionDate + "提成";
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + ".xls";
            var sheetName = fileName;

            FileInfo file = new(path);
            if (file.Exists)
            {
                file.Delete();
                file = new FileInfo(path);
            }

            flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

            return flag;
        }

        /// <summary>
        /// 更新提成金额
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> UpdateCommissionAmount(CommissionUpdateDto dto, string updater)
        {
            decimal? departmentFee = 1000 * dto.CommissionAmount / 10000; //部门经费=提成金额*10%
            decimal? deductionAmount = 0; //扣款金额
            var deductionReason = ""; //扣款原因
            var commissionEntity = await _context.Commission.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);
            if (null != commissionEntity)
            {
                if (commissionEntity.CommissionAmount != dto.CommissionAmount)
                {
                    commissionEntity.IsAbnormal = true;
                    commissionEntity.Remarks += "【原来提成金额是" + commissionEntity.CommissionAmount + ",现更改为" + dto.CommissionAmount + "，更改人:" + updater + "，更改时间:" + DateTime.Now + "】";
                    commissionEntity.CommissionAmount = dto.CommissionAmount;
                    commissionEntity.DepartmentFee = departmentFee;
                    if (commissionEntity.CostType == "安装费")
                    {
                        deductionAmount = CalculateDeductionAmountOnInstallAccount(dto.CommissionAmount, commissionEntity.CollectionDate, commissionEntity.InstallDate);
                        deductionReason = GetDeductionReasonOnInstallAccount(commissionEntity.CollectionDate, commissionEntity.InstallDate); //扣款原因
                    }
                    else if (commissionEntity.CostType == "服务费")
                    {
                        #region 使用回款表后，需要删掉的
                        var serviceFeeRecordsEntity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == commissionEntity.ForeignKeysId);
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        //var serviceFeeRecordsEntity = await _context.Collection.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == commissionEntity.ForeignKeysId);
                        #endregion
                        if (null != serviceFeeRecordsEntity)
                        {
                            if (null == serviceFeeRecordsEntity.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                            {
                                var serviceFeeBatchPayment = _context.ServiceFeeBatchPayment.FirstOrDefault(u => u.Id == serviceFeeRecordsEntity.BatchId);
                                #region 使用回款表，经测试使用无Bug问题后，再删除
                                //UpdateServiceFeeRecordsThisTimePayDate(serviceFeeBatchPayment, serviceFeeRecordsEntity);
                                #endregion
                                if (null != serviceFeeBatchPayment)
                                    serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeBatchPayment.LastTimePayDate;
                                else
                                    serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeRecordsEntity.NextTimePayDate;
                            }
                            deductionAmount = CalculateDeductionAmountOnServiceFeeRecords(dto.CommissionAmount, serviceFeeRecordsEntity.EntryDate, serviceFeeRecordsEntity.FirstSigningTime, serviceFeeRecordsEntity.ThisTimePayDate);
                            deductionReason = GetDeductionReasonOnServiceFeeRecords(serviceFeeRecordsEntity.EntryDate, serviceFeeRecordsEntity.FirstSigningTime, serviceFeeRecordsEntity.ThisTimePayDate); //扣款原因
                        }
                    }
                    commissionEntity.DeductionAmount = deductionAmount;
                    commissionEntity.DeductionReason = deductionReason;
                    commissionEntity.SurplusCommissionAmount = dto.CommissionAmount - deductionAmount - departmentFee; // 剩余提成金额=提成金额-扣款金额-部门经费
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新服务费回款记录表字段本次应缴费时间
        /// </summary>
        /// <param name="serviceFeeBatchPaymentEntity">服务费批量收款记录表</param>
        /// <param name="collectionEntity">回款表</param>
        public void UpdateServiceFeeRecordsThisTimePayDate(ServiceFeeBatchPaymentEntity serviceFeeBatchPaymentEntity, CollectionEntity collectionEntity)
        {
            if (!string.IsNullOrWhiteSpace(collectionEntity.OldId))
            {
                var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(u => !u.IsDeleted && u.Id == collectionEntity.OldId);
                if (null != serviceFeeRecordsEntity)
                {
                    if (null == serviceFeeRecordsEntity.ThisTimePayDate)
                    {
                        if (null != serviceFeeBatchPaymentEntity)
                            serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeBatchPaymentEntity.LastTimePayDate;
                        else
                            serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeRecordsEntity.NextTimePayDate;
                    }
                }
            }
        }

        /// <summary>
        /// 计算扣款金额
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<decimal?> CalculateDeductionAmount(CommissionFilters filters)
        {
            decimal? deductionAmount = 0;
            if (filters.CostType == "安装费")
            {
                var commissionEntity = await _context.Commission.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == filters.Id);
                if (null != commissionEntity)
                    deductionAmount = CalculateDeductionAmountOnInstallAccount(filters.CommissionAmount, commissionEntity.CollectionDate, commissionEntity.InstallDate);
            }
            else if (filters.CostType == "服务费")
            {
                #region 使用回款表后，需要删掉的
                var serviceFeeRecordsEntity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == filters.ForeignKeysId);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var serviceFeeRecordsEntity = await _context.Collection.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == filters.ForeignKeysId);
                #endregion
                if (null != serviceFeeRecordsEntity)
                {
                    if (null == serviceFeeRecordsEntity.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                    {
                        var serviceFeeBatchPayment = _context.ServiceFeeBatchPayment.FirstOrDefault(u => u.Id == serviceFeeRecordsEntity.BatchId);
                        #region 使用回款表，经测试使用无Bug问题后，再删除
                        //UpdateServiceFeeRecordsThisTimePayDate(serviceFeeBatchPayment, serviceFeeRecordsEntity);
                        #endregion
                        if (null != serviceFeeBatchPayment)
                            serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeBatchPayment.LastTimePayDate;
                        else
                            serviceFeeRecordsEntity.ThisTimePayDate = serviceFeeRecordsEntity.NextTimePayDate;
                    }
                    deductionAmount = CalculateDeductionAmountOnServiceFeeRecords(filters.CommissionAmount, serviceFeeRecordsEntity.EntryDate, serviceFeeRecordsEntity.FirstSigningTime, serviceFeeRecordsEntity.ThisTimePayDate);
                }
            }

            return deductionAmount;
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(CommissionFilters filters)
        {
            var resultStr = "";

            IQueryable<CommissionEntity> query = QueryFilterData(filters);

            if (null != query && query.Count() > 0)
            {
                resultStr += "  入账金额合计：" + String.Format("{0:N2}", await query.Select(x => x.EntryAmount).SumAsync()) + "元；";
                resultStr += "  提成金额合计：" + String.Format("{0:N2}", await query.Select(x => x.CommissionAmount).SumAsync()) + "元；";
                resultStr += "  扣款金额合计：" + String.Format("{0:N2}", await query.Select(x => x.DeductionAmount).SumAsync()) + "元；";
                resultStr += "  剩余提成金额合计：" + String.Format("{0:N2}", await query.Select(x => x.SurplusCommissionAmount).SumAsync()) + "元；";
            }
            return resultStr;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CommissionDto>> SearchAsync(CommissionFilters filters)
        {
            if (filters == null)
                return new PagedResult<CommissionDto>(1, 1);

            IQueryable<CommissionEntity> query = QueryFilterData(filters);

            var querySelect = query.Select(x => new CommissionDto
            {
                ForeignKeysId = x.ForeignKeysId,
                CostType = x.CostType,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                InstallDate = x.InstallDate,
                FirstSigningTime = x.FirstSigningTime,
                ReceivablesTime = x.ReceivablesTime,
                CollectionDate = x.CollectionDate,
                EntryAmount = x.EntryAmount,
                CommissionAmount = x.CommissionAmount,
                DeductionAmount = x.DeductionAmount,
                DeductionReason = x.DeductionReason,
                SurplusCommissionAmount = x.SurplusCommissionAmount,
                IsCommission = x.IsCommission,
                CheckStatus = x.CheckStatus,
                Remarks = x.Remarks,
                DepartmentFee = x.DepartmentFee,
                MarketFee = x.MarketFee,
                CommissionPoint = x.CommissionPoint,
                CommissionModel = x.CommissionModel,
                IsAbnormal = x.IsAbnormal,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                querySelect = querySelect.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    querySelect = querySelect.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    querySelect = querySelect.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }

            querySelect = querySelect.Skip(skip).Take(filters.rows);
            return new PagedResult<CommissionDto>
            {
                rows = await querySelect.ToListAsync(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 获取过滤后的基础资料数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<CommissionEntity> QueryFilterData(CommissionFilters filters)
        {
            var query = _context.Commission.Where(item => !item.IsDeleted);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.FirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value == filters.FirstSigningTime);
            }
            if (filters.ReceivablesTime != null)
            {
                query = query.Where(x => x.ReceivablesTime.Value == filters.ReceivablesTime);
            }
            if (filters.StartCollectionDate != null)
            {
                query = query.Where(x => x.CollectionDate.Value >= filters.StartCollectionDate);
            }
            if (filters.EndCollectionDate != null)
            {
                query = query.Where(x => x.CollectionDate.Value <= filters.EndCollectionDate);
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.CostType.IsNotBlank())
            {
                query = query.Where(x => x.CostType == filters.CostType);
            }
            if (filters.IsCommission.IsNotBlank())
            {
                query = query.Where(x => filters.IsCommission == "1" ? x.IsCommission : !x.IsCommission);
            }
            if (filters.CheckStatus.IsNotBlank())
            {
                query = query.Where(x => x.CheckStatus == filters.CheckStatus);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.EntryBusinessId != null && filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }

            return query;
        }

        /// <summary>
        /// 新装回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        public async Task AddCommissionOnInstallPayment(InstallPaymentEntity entity)
        {
            var commissionModel = "回款就算提成";
            bool isAddCommission = false; //是否需要生成提成,默认不生成提成
            string foreignKeysId = ""; //提成表外键Id 如果是“回款完成才算提成”的话是挂账表Id,否则是新装回款表Id

            var commissionModelEntity = _context.CommissionModel.FirstOrDefault(u => !u.IsDeleted);
            if (null != commissionModelEntity)
                commissionModel = commissionModelEntity.Model;

            if (commissionModel == "回款完成才算提成")
            {
                var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.InstallAccountId);
                if (null != installAccountEntity)
                {
                    foreignKeysId = entity.InstallAccountId;
                    if (installAccountEntity.PaymentState == "已回款")
                        isAddCommission = true;
                }
            }
            else
            {
                foreignKeysId = entity.Id;
                isAddCommission = true;
            }

            if (isAddCommission) //生成提成
            {
                await DelCommissionOnInstallPayment(entity); //如果之前存在提成数据，则先删掉

                decimal? commissionPoint = CalculateCommissionPointOnInstallAccount(entity.FirstSigningTime, entity.InstallDate); //提成点数
                if (commissionPoint > 0) //提成点数大于0
                {
                    decimal? calculateCommissionAmount = entity.EntryAmount - entity.MarketFee; //用于计算提成金额 =入账金额-市场费
                    calculateCommissionAmount = calculateCommissionAmount < 0 ? 0 : calculateCommissionAmount; //用于计算提成金额
                    decimal? commissionAmount = 100 * calculateCommissionAmount * commissionPoint / 10000;  //提成金额
                    decimal? departmentFee = 1000 * commissionAmount / 10000; // 部门经费=提成金额*10%
                    decimal? deductionAmount = CalculateDeductionAmountOnInstallAccount(commissionAmount, entity.EntryDate, entity.InstallDate); //扣款金额
                    var deductionReason = GetDeductionReasonOnInstallAccount(entity.EntryDate, entity.InstallDate); //扣款原因
                    decimal? surplusCommissionAmount = commissionAmount - deductionAmount - departmentFee;  // 剩余提成金额=提成金额-扣款金额-部门经费

                    await _context.Commission.AddAsync(new CommissionEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = entity.Updater,
                        IsDeleted = false,
                        ForeignKeysId = foreignKeysId,
                        CostType = "安装费",
                        DepartmentId = entity.DepartmentId,
                        DepartmentName = entity.DepartmentName,
                        //去掉客户名称中的空格、回车、tab以及空行
                        CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                        CarNum = entity.CarNum,
                        CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                        BusinessId = entity.BusinessId,
                        Business = entity.Business,
                        EntryBusinessId = entity.EntryBusinessId,
                        EntryBusiness = entity.EntryBusiness,
                        FirstSignerId = entity.FirstSignerId,
                        FirstSigner = entity.FirstSigner,
                        FirstSigningTime = entity.FirstSigningTime,
                        InstallDate = entity.InstallDate,
                        ReceivablesTime = entity.NextTimePayDate,
                        CollectionDate = entity.EntryDate,
                        EntryAmount = entity.EntryAmount,
                        MarketFee = entity.MarketFee,
                        CommissionModel = commissionModel,
                        CommissionPoint = commissionPoint,
                        CommissionAmount = commissionAmount,
                        DepartmentFee = departmentFee,
                        DeductionAmount = deductionAmount,
                        DeductionReason = deductionReason,
                        SurplusCommissionAmount = surplusCommissionAmount,
                        Remarks = entity.Remarks
                    });
                }
            }
        }

        /// <summary>
        /// 新装回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        public async Task AddInstallCollectionCommission(CollectionEntity entity)
        {
            var commissionModel = "回款就算提成";
            bool isAddCommission = false; //是否需要生成提成,默认不生成提成
            string foreignKeysId = ""; //提成表外键Id 如果是“回款完成才算提成”的话是挂账表Id,否则是新装回款表Id

            var commissionModelEntity = _context.CommissionModel.FirstOrDefault(u => !u.IsDeleted);
            if (null != commissionModelEntity)
                commissionModel = commissionModelEntity.Model;

            if (commissionModel == "回款完成才算提成")
            {
                var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.InstallAccountId);
                if (null != installAccountEntity)
                {
                    foreignKeysId = entity.InstallAccountId;
                    if (installAccountEntity.PaymentState == "已回款")
                        isAddCommission = true;
                }
            }
            else
            {
                foreignKeysId = entity.Id;
                isAddCommission = true;
            }

            if (isAddCommission) //生成提成
            {
                await DelInstallCollectionCommission(entity); //如果之前存在提成数据，则先删掉

                decimal? commissionPoint = CalculateCommissionPointOnInstallAccount(entity.FirstSigningTime, entity.InstallDate); //提成点数
                if (commissionPoint > 0) //提成点数大于0
                {
                    decimal? calculateCommissionAmount = entity.EntryAmount - entity.MarketFee; //用于计算提成金额 =入账金额-市场费
                    calculateCommissionAmount = calculateCommissionAmount < 0 ? 0 : calculateCommissionAmount; //用于计算提成金额
                    decimal? commissionAmount = 100 * calculateCommissionAmount * commissionPoint / 10000;  //提成金额
                    decimal? departmentFee = 1000 * commissionAmount / 10000; // 部门经费=提成金额*10%
                    decimal? deductionAmount = CalculateDeductionAmountOnInstallAccount(commissionAmount, entity.EntryDate, entity.InstallDate); //扣款金额
                    var deductionReason = GetDeductionReasonOnInstallAccount(entity.EntryDate, entity.InstallDate); //扣款原因
                    decimal? surplusCommissionAmount = commissionAmount - deductionAmount - departmentFee;  // 剩余提成金额=提成金额-扣款金额-部门经费

                    await _context.Commission.AddAsync(new CommissionEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = entity.Updater,
                        IsDeleted = false,
                        ForeignKeysId = foreignKeysId,
                        CostType = "安装费",
                        DepartmentId = entity.DepartmentId,
                        DepartmentName = entity.DepartmentName,
                        //去掉客户名称中的空格、回车、tab以及空行
                        CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                        CarNum = entity.CarNum,
                        CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                        BusinessId = entity.BusinessId,
                        Business = entity.Business,
                        EntryBusinessId = entity.EntryBusinessId,
                        EntryBusiness = entity.EntryBusiness,
                        FirstSignerId = entity.FirstSignerId,
                        FirstSigner = entity.FirstSigner,
                        FirstSigningTime = entity.FirstSigningTime,
                        InstallDate = entity.InstallDate,
                        ReceivablesTime = entity.NextTimePayDate,
                        CollectionDate = entity.EntryDate,
                        EntryAmount = entity.EntryAmount,
                        MarketFee = entity.MarketFee,
                        CommissionModel = commissionModel,
                        CommissionPoint = commissionPoint,
                        CommissionAmount = commissionAmount,
                        DepartmentFee = departmentFee,
                        DeductionAmount = deductionAmount,
                        DeductionReason = deductionReason,
                        SurplusCommissionAmount = surplusCommissionAmount,
                        Remarks = entity.Remarks
                    });
                }
            }
        }

        /// <summary>
        /// 新装回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        /// <returns></returns>
        public async Task DelCommissionOnInstallPayment(InstallPaymentEntity entity)
        {
            var commissionList = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.InstallAccountId).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
            if (null != commissionList && commissionList.Count > 0) //说明该笔挂账是回完款才会生成提成
            {
                foreach (var item in commissionList)
                {
                    item.IsDeleted = true;
                    item.Updater = entity.Updater;
                    item.UpdateTime = DateTime.Now;
                }
            }
            else //回款就有提成,我们只需要逻辑删除该笔回款的提成就可以了
            {
                var commissionEntitys = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.Id).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
                if (null != commissionEntitys && commissionEntitys.Count > 0)
                {
                    foreach (var item in commissionEntitys)
                    {
                        item.IsDeleted = true;
                        item.Updater = entity.Updater;
                        item.UpdateTime = DateTime.Now;
                    }
                }
            }
        }

        /// <summary>
        /// 新装回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        /// <returns></returns>
        public async Task DelInstallCollectionCommission(CollectionEntity entity)
        {
            var commissionList = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.InstallAccountId).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
            if (null != commissionList && commissionList.Count > 0) //说明该笔挂账是回完款才会生成提成
            {
                foreach (var item in commissionList)
                {
                    item.IsDeleted = true;
                    item.Updater = entity.Updater;
                    item.UpdateTime = DateTime.Now;
                }
            }
            else //回款就有提成,我们只需要逻辑删除该笔回款的提成就可以了
            {
                var commissionEntitys = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.Id).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
                if (null != commissionEntitys && commissionEntitys.Count > 0)
                {
                    foreach (var item in commissionEntitys)
                    {
                        item.IsDeleted = true;
                        item.Updater = entity.Updater;
                        item.UpdateTime = DateTime.Now;
                    }
                }
            }
        }

        /// <summary>
        /// 根据费用类型和回款表数据，逻辑删除提成表数据
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="entity">回款表实体</param>
        /// <returns></returns>
        public async Task DelCommissionByCostTypeAndCollection(string costType, CollectionEntity entity)
        {
            List<CommissionEntity> commissionList = null;
            if (costType == "安装费")
                commissionList = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.InstallAccountId).ToListAsync(); //使用list是为了删掉脏数据（如果存在）

            //回款就有提成,我们只需要逻辑删除该笔回款的提成就可以了
            if (null == commissionList || commissionList.Count == 0)
            {
                var commissionEntitys = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.Id).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
                if (null != commissionEntitys && commissionEntitys.Count > 0)
                {
                    foreach (var item in commissionEntitys)
                    {
                        item.IsDeleted = true;
                        item.Updater = entity.Updater;
                        item.UpdateTime = DateTime.Now;
                    }
                }
            }
            else if (null != commissionList && commissionList.Count > 0) //说明该笔挂账是回完款才会生成提成
            {
                foreach (var item in commissionList)
                {
                    item.IsDeleted = true;
                    item.Updater = entity.Updater;
                    item.UpdateTime = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// 服务费回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        public async Task AddCommissionOnServiceFeeRecords(ServiceFeeRecordsEntity entity)
        {
            decimal? commissionPoint = CalculateCommissionPointOnServiceFeeRecords(entity.FirstSigningTime, entity.ThisTimePayDate);//提成点数
            decimal? calculateCommissionAmount = entity.EntryAmount - entity.MarketFee; //用于计算提成金额 =入账金额-市场费
            calculateCommissionAmount = calculateCommissionAmount < 0 ? 0 : calculateCommissionAmount; //用于计算提成金额
            decimal? commissionAmount = 0; //提成金额
            if (commissionPoint > 0)
                commissionAmount = 100 * calculateCommissionAmount * commissionPoint / 10000; //提成金额

            decimal? departmentFee = 1000 * commissionAmount / 10000; // 部门经费=提成金额*10%
            var deductionAmount = CalculateDeductionAmountOnServiceFeeRecords(commissionAmount, entity.EntryDate, entity.FirstSigningTime, entity.ThisTimePayDate); //扣款金额
            var deductionReason = GetDeductionReasonOnServiceFeeRecords(entity.EntryDate, entity.FirstSigningTime, entity.ThisTimePayDate); //扣款原因
            decimal? surplusCommissionAmount = commissionAmount - deductionAmount - departmentFee;  // 剩余提成金额=提成金额-扣款金额-部门经费

            await DelCommissionOnServiceFeeRecords(entity); //如果之前存在提成数据，则先删掉

            await _context.Commission.AddAsync(new CommissionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = entity.Updater,
                IsDeleted = false,
                ForeignKeysId = entity.Id,
                CostType = "服务费",
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.DepartmentName,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                CarNum = entity.CarNum,
                CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                TerminalID = entity.TerminalID,
                BusinessId = entity.BusinessId,
                Business = entity.Business,
                EntryBusinessId = entity.EntryBusinessId,
                EntryBusiness = entity.EntryBusiness,
                FirstSignerId = entity.FirstSignerId,
                FirstSigner = entity.FirstSigner,
                FirstSigningTime = entity.FirstSigningTime,
                InstallDate = entity.InstallDate,
                ReceivablesTime = Convert.ToDateTime(entity.FirstSigningTime).Year == Convert.ToDateTime(entity.ThisTimePayDate).Year ? entity.FirstSigningTime : entity.ThisTimePayDate,
                CollectionDate = entity.EntryDate,
                EntryAmount = entity.EntryAmount,
                MarketFee = entity.MarketFee,
                CommissionPoint = commissionPoint,
                CommissionAmount = commissionAmount,
                DeductionAmount = deductionAmount,
                DeductionReason = deductionReason,
                DepartmentFee = departmentFee,
                SurplusCommissionAmount = surplusCommissionAmount,
                CommissionModel = "",
                Remarks = entity.Remarks
            });
        }

        /// <summary>
        /// 服务费回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        public async Task AddServiceFeeCollectionCommission(CollectionEntity entity)
        {
            decimal? commissionPoint = CalculateCommissionPointOnServiceFeeRecords(entity.FirstSigningTime, entity.ThisTimePayDate);//提成点数
            decimal? calculateCommissionAmount = entity.EntryAmount - entity.MarketFee; //用于计算提成金额 =入账金额-市场费
            calculateCommissionAmount = calculateCommissionAmount < 0 ? 0 : calculateCommissionAmount; //用于计算提成金额
            decimal? commissionAmount = 0; //提成金额
            if (commissionPoint > 0)
                commissionAmount = 100 * calculateCommissionAmount * commissionPoint / 10000; //提成金额

            decimal? departmentFee = 1000 * commissionAmount / 10000; // 部门经费=提成金额*10%
            var deductionAmount = CalculateDeductionAmountOnServiceFeeRecords(commissionAmount, entity.EntryDate, entity.FirstSigningTime, entity.ThisTimePayDate); //扣款金额
            var deductionReason = GetDeductionReasonOnServiceFeeRecords(entity.EntryDate, entity.FirstSigningTime, entity.ThisTimePayDate); //扣款原因
            decimal? surplusCommissionAmount = commissionAmount - deductionAmount - departmentFee;  // 剩余提成金额=提成金额-扣款金额-部门经费

            await DelCollectionCommission(entity); //如果之前存在提成数据，则先删掉

            await _context.Commission.AddAsync(new CommissionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = entity.Updater,
                IsDeleted = false,
                ForeignKeysId = entity.Id,
                CostType = "服务费",
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.DepartmentName,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                CarNum = entity.CarNum,
                CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                TerminalID = entity.TerminalID,
                BusinessId = entity.BusinessId,
                Business = entity.Business,
                EntryBusinessId = entity.EntryBusinessId,
                EntryBusiness = entity.EntryBusiness,
                FirstSignerId = entity.FirstSignerId,
                FirstSigner = entity.FirstSigner,
                FirstSigningTime = entity.FirstSigningTime,
                InstallDate = entity.InstallDate,
                ReceivablesTime = Convert.ToDateTime(entity.FirstSigningTime).Year == Convert.ToDateTime(entity.ThisTimePayDate).Year ? entity.FirstSigningTime : entity.ThisTimePayDate,
                CollectionDate = entity.EntryDate,
                EntryAmount = entity.EntryAmount,
                MarketFee = entity.MarketFee,
                CommissionPoint = commissionPoint,
                CommissionAmount = commissionAmount,
                DeductionAmount = deductionAmount,
                DeductionReason = deductionReason,
                DepartmentFee = departmentFee,
                SurplusCommissionAmount = surplusCommissionAmount,
                CommissionModel = "",
                Remarks = entity.Remarks
            });
        }

        /// <summary>
        /// 服务费回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        /// <returns></returns>
        public async Task DelCommissionOnServiceFeeRecords(ServiceFeeRecordsEntity entity)
        {
            var commissionEntitys = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.Id).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
            if (null != commissionEntitys && commissionEntitys.Count > 0)
            {
                foreach (var item in commissionEntitys)
                {
                    item.IsDeleted = true;
                    item.Updater = entity.Updater;
                    item.UpdateTime = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// 回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">回款数据实体</param>
        /// <returns></returns>
        public async Task DelCollectionCommission(CollectionEntity entity)
        {
            var commissionEntitys = await _context.Commission.Where(item => !item.IsDeleted && item.ForeignKeysId == entity.Id).ToListAsync(); //使用list是为了删掉脏数据（如果存在）
            if (null != commissionEntitys && commissionEntitys.Count > 0)
            {
                foreach (var item in commissionEntitys)
                {
                    item.IsDeleted = true;
                    item.Updater = entity.Updater;
                    item.UpdateTime = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// 新装入账计算提成点数
        /// </summary>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        public decimal? CalculateCommissionPointOnInstallAccount(DateTime? firstSigningTime, DateTime? installDate)
        {
            var commissionPoint = 0;
            var firstSigningTimeYear = 0;
            var thisTimePayDateYear = 0;
            TypeGroupEntity typeGroup = null;
            List<TypeEntity> typeEntitys = null;
            if (firstSigningTime != null && installDate != null)
            {
                typeGroup = _context.TypeGroup.FirstOrDefault(item => !item.IsDeleted && item.TypeGroupName == "提成比例");
                if (null != typeGroup)
                {
                    typeEntitys = _context.Type.Where(item => !item.IsDeleted && item.TypeGroupId == typeGroup.Id).ToList();
                }
                firstSigningTimeYear = Convert.ToDateTime(firstSigningTime).Year;
                thisTimePayDateYear = Convert.ToDateTime(installDate).Year;
                if (null != typeEntitys && typeEntitys.Count > 0)
                {
                    if (firstSigningTimeYear == thisTimePayDateYear) //新客户提成点数
                        commissionPoint = Convert.ToInt32(typeEntitys.Where(a => a.TypeName == "设备费第一年").FirstOrDefault().TypeCode);
                    else if (firstSigningTimeYear != thisTimePayDateYear) //老客户提成点数
                        commissionPoint = Convert.ToInt32(typeEntitys.Where(a => a.TypeName == "设备费第二年").FirstOrDefault().TypeCode);
                }
            }
            return commissionPoint;
        }

        /// <summary>
        /// 新装入账计算扣款
        /// 应回款时间为安装日期后三个月；每超一个月扣提成10%，直到扣完为止
        /// 即从第四个月开始扣款
        /// </summary>
        /// <param name="commissionAmount">提成金额</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        public decimal? CalculateDeductionAmountOnInstallAccount(decimal? commissionAmount, DateTime? entryDate, DateTime? installDate)
        {
            decimal? deductionAmount = 0;
            if (null != entryDate && null != installDate)
            {
                DateTime ed = Convert.ToDateTime(entryDate);
                DateTime rd3 = Convert.ToDateTime(installDate).AddMonths(3);
                DateTime rd4 = Convert.ToDateTime(installDate).AddMonths(4);
                DateTime rd5 = Convert.ToDateTime(installDate).AddMonths(5);
                DateTime rd6 = Convert.ToDateTime(installDate).AddMonths(6);
                DateTime rd7 = Convert.ToDateTime(installDate).AddMonths(7);
                DateTime rd8 = Convert.ToDateTime(installDate).AddMonths(8);
                DateTime rd9 = Convert.ToDateTime(installDate).AddMonths(9);
                DateTime rd10 = Convert.ToDateTime(installDate).AddMonths(10);
                DateTime rd11 = Convert.ToDateTime(installDate).AddMonths(11);
                DateTime rd12 = Convert.ToDateTime(installDate).AddYears(1);
                if (rd3 < ed && ed <= rd4) //第四个月
                    deductionAmount = 100 * commissionAmount * 10 / 10000;
                else if (rd4 < ed && ed <= rd5) //第五个月
                    deductionAmount = 100 * commissionAmount * 20 / 10000;
                else if (rd5 < ed && ed <= rd6) //第六个月
                    deductionAmount = 100 * commissionAmount * 30 / 10000;
                else if (rd6 < ed && ed <= rd7) //第七个月
                    deductionAmount = 100 * commissionAmount * 40 / 10000;
                else if (rd7 < ed && ed <= rd8) //第八个月
                    deductionAmount = 100 * commissionAmount * 50 / 10000;
                else if (rd8 < ed && ed <= rd9) //第九个月
                    deductionAmount = 100 * commissionAmount * 60 / 10000;
                else if (rd9 < ed && ed <= rd10) //第十个月
                    deductionAmount = 100 * commissionAmount * 70 / 10000;
                else if (rd10 < ed && ed <= rd11) //第十一个月
                    deductionAmount = 100 * commissionAmount * 80 / 10000;
                else if (rd11 < ed && ed <= rd12) //第十二个月
                    deductionAmount = 100 * commissionAmount * 90 / 10000;
                else if (ed > rd12)
                    deductionAmount = commissionAmount;
            }
            return deductionAmount;
        }

        /// <summary>
        /// 新装入账
        /// 根据扣款规则，返回扣款原因
        /// </summary>
        /// <param name="entryDate">入账时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        public string GetDeductionReasonOnInstallAccount(DateTime? entryDate, DateTime? installDate)
        {
            string deductionReason = "";
            if (null != entryDate && null != installDate)
            {
                DateTime ed = Convert.ToDateTime(entryDate);
                DateTime rd3 = Convert.ToDateTime(installDate).AddMonths(3);
                DateTime rd4 = Convert.ToDateTime(installDate).AddMonths(4);
                DateTime rd5 = Convert.ToDateTime(installDate).AddMonths(5);
                DateTime rd6 = Convert.ToDateTime(installDate).AddMonths(6);
                DateTime rd7 = Convert.ToDateTime(installDate).AddMonths(7);
                DateTime rd8 = Convert.ToDateTime(installDate).AddMonths(8);
                DateTime rd9 = Convert.ToDateTime(installDate).AddMonths(9);
                DateTime rd10 = Convert.ToDateTime(installDate).AddMonths(10);
                DateTime rd11 = Convert.ToDateTime(installDate).AddMonths(11);
                DateTime rd12 = Convert.ToDateTime(installDate).AddYears(1);
                if (rd3 < ed && ed <= rd4) //第四个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第四个月才回的款";
                else if (rd4 < ed && ed <= rd5) //第五个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第五个月才回的款";
                else if (rd5 < ed && ed <= rd6) //第六个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第六个月才回的款";
                else if (rd6 < ed && ed <= rd7) //第七个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第七个月才回的款";
                else if (rd7 < ed && ed <= rd8) //第八个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第八个月才回的款";
                else if (rd8 < ed && ed <= rd9) //第九个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第九个月才回的款";
                else if (rd9 < ed && ed <= rd10) //第十个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第十个月才回的款";
                else if (rd10 < ed && ed <= rd11) //第十一个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第十一个月才回的款";
                else if (rd11 < ed && ed <= rd12) //第十二个月
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装后，第十二个月才回的款";
                else if (ed > rd12)
                    deductionReason = "该笔回款的安装时间是" + Convert.ToDateTime(installDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是安装后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在安装一年后才回的款";
            }
            return deductionReason;
        }

        /// <summary>
        /// 服务费计算提成点数
        /// </summary>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次缴费时间</param>
        /// <returns></returns>
        public decimal? CalculateCommissionPointOnServiceFeeRecords(DateTime? firstSigningTime, DateTime? thisTimePayDate)
        {
            var commissionPoint = 0;
            var firstSigningTimeYear = 0;
            var thisTimePayDateYear = 0;
            var firstSigningTimeMonth = 0;
            var thisTimePayDateMonth = 0;
            TypeGroupEntity typeGroup = null;
            List<TypeEntity> typeEntitys = null;
            if (firstSigningTime != null && thisTimePayDate != null)
            {
                typeGroup = _context.TypeGroup.FirstOrDefault(item => !item.IsDeleted && item.TypeGroupName == "提成比例");
                if (null != typeGroup)
                {
                    typeEntitys = _context.Type.Where(item => !item.IsDeleted && item.TypeGroupId == typeGroup.Id).ToList();
                }
                firstSigningTimeYear = Convert.ToDateTime(firstSigningTime).Year;
                thisTimePayDateYear = Convert.ToDateTime(thisTimePayDate).Year;
                firstSigningTimeMonth = Convert.ToDateTime(firstSigningTime).Month;
                thisTimePayDateMonth = Convert.ToDateTime(thisTimePayDate).Month;
                int month = (thisTimePayDateYear - firstSigningTimeYear) * 12 + (thisTimePayDateMonth - firstSigningTimeMonth);
                if (null != typeEntitys && typeEntitys.Count > 0)
                {
                    if (month < 12)
                        commissionPoint = Convert.ToInt32(typeEntitys.Where(a => a.TypeName == "服务费第一年").FirstOrDefault().TypeCode);
                    else if (month >= 12 && month < 24)
                        commissionPoint = Convert.ToInt32(typeEntitys.Where(a => a.TypeName == "服务费第二年").FirstOrDefault().TypeCode);
                    else if (month >= 24)
                        commissionPoint = Convert.ToInt32(typeEntitys.Where(a => a.TypeName == "服务费第三年").FirstOrDefault().TypeCode);
                }
            }
            return commissionPoint;
        }

        /// <summary>
        /// 计算服务费的扣款金额
        /// 如果是第一年(第一签约时间年份和本次应缴费时间年份是同一年),本次应缴费时间为第一签约时间
        /// 本次应缴费时间延三个月后；每超一个月扣提成10%，直到扣完为止
        /// </summary>
        /// <param name="commissionAmount">提成金额</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <returns></returns>
        public decimal? CalculateDeductionAmountOnServiceFeeRecords(decimal? commissionAmount, DateTime? entryDate, DateTime? firstSigningTime, DateTime? thisTimePayDate)
        {
            DateTime? receivableDate = null;
            decimal? deductionAmount = 0;
            if (null != entryDate && null != firstSigningTime && null != thisTimePayDate)
            {
                if (Convert.ToDateTime(firstSigningTime).Year == Convert.ToDateTime(thisTimePayDate).Year)
                    receivableDate = firstSigningTime;
                else
                    receivableDate = thisTimePayDate;

                DateTime ed = Convert.ToDateTime(entryDate);
                DateTime rd3 = Convert.ToDateTime(receivableDate).AddMonths(3);
                DateTime rd4 = Convert.ToDateTime(receivableDate).AddMonths(4);
                DateTime rd5 = Convert.ToDateTime(receivableDate).AddMonths(5);
                DateTime rd6 = Convert.ToDateTime(receivableDate).AddMonths(6);
                DateTime rd7 = Convert.ToDateTime(receivableDate).AddMonths(7);
                DateTime rd8 = Convert.ToDateTime(receivableDate).AddMonths(8);
                DateTime rd9 = Convert.ToDateTime(receivableDate).AddMonths(9);
                DateTime rd10 = Convert.ToDateTime(receivableDate).AddMonths(10);
                DateTime rd11 = Convert.ToDateTime(receivableDate).AddMonths(11);
                DateTime rd12 = Convert.ToDateTime(receivableDate).AddYears(1);
                if (rd3 < ed && ed <= rd4) //第四个月
                    deductionAmount = 100 * commissionAmount * 10 / 10000;
                else if (rd4 < ed && ed <= rd5) //第五个月
                    deductionAmount = 100 * commissionAmount * 20 / 10000;
                else if (rd5 < ed && ed <= rd6) //第六个月
                    deductionAmount = 100 * commissionAmount * 30 / 10000;
                else if (rd6 < ed && ed <= rd7) //第七个月
                    deductionAmount = 100 * commissionAmount * 40 / 10000;
                else if (rd7 < ed && ed <= rd8) //第八个月
                    deductionAmount = 100 * commissionAmount * 50 / 10000;
                else if (rd8 < ed && ed <= rd9) //第九个月
                    deductionAmount = 100 * commissionAmount * 60 / 10000;
                else if (rd9 < ed && ed <= rd10) //第十个月
                    deductionAmount = 100 * commissionAmount * 70 / 10000;
                else if (rd10 < ed && ed <= rd11) //第十一个月
                    deductionAmount = 100 * commissionAmount * 80 / 10000;
                else if (rd11 < ed && ed <= rd12) //第十二个月
                    deductionAmount = 100 * commissionAmount * 90 / 10000;
                else if (ed > rd12)
                    deductionAmount = commissionAmount;
            }
            return deductionAmount;
        }

        /// <summary>
        /// 根据扣款规则，返回服务费扣款原因
        /// 如果是第一年(第一签约时间年份和本次应缴费时间年份是同一年),本次应缴费时间为第一签约时间
        /// </summary>
        /// <param name="entryDate">入账时间</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <returns></returns>
        public string GetDeductionReasonOnServiceFeeRecords(DateTime? entryDate, DateTime? firstSigningTime, DateTime? thisTimePayDate)
        {
            DateTime? receivableDate;
            string deductionReason = "";
            if (null != entryDate && null != firstSigningTime && null != thisTimePayDate)
            {
                if (Convert.ToDateTime(firstSigningTime).Year == Convert.ToDateTime(thisTimePayDate).Year)
                    receivableDate = firstSigningTime;
                else
                    receivableDate = thisTimePayDate;

                DateTime ed = Convert.ToDateTime(entryDate);
                DateTime rd3 = Convert.ToDateTime(receivableDate).AddMonths(3);
                DateTime rd4 = Convert.ToDateTime(receivableDate).AddMonths(4);
                DateTime rd5 = Convert.ToDateTime(receivableDate).AddMonths(5);
                DateTime rd6 = Convert.ToDateTime(receivableDate).AddMonths(6);
                DateTime rd7 = Convert.ToDateTime(receivableDate).AddMonths(7);
                DateTime rd8 = Convert.ToDateTime(receivableDate).AddMonths(8);
                DateTime rd9 = Convert.ToDateTime(receivableDate).AddMonths(9);
                DateTime rd10 = Convert.ToDateTime(receivableDate).AddMonths(10);
                DateTime rd11 = Convert.ToDateTime(receivableDate).AddMonths(11);
                DateTime rd12 = Convert.ToDateTime(receivableDate).AddYears(1);
                if (rd3 < ed && ed <= rd4) //第四个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第四个月才回的款";
                else if (rd4 < ed && ed <= rd5) //第五个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第五个月才回的款";
                else if (rd5 < ed && ed <= rd6) //第六个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第六个月才回的款";
                else if (rd6 < ed && ed <= rd7) //第七个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第七个月才回的款";
                else if (rd7 < ed && ed <= rd8) //第八个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第八个月才回的款";
                else if (rd8 < ed && ed <= rd9) //第九个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第九个月才回的款";
                else if (rd9 < ed && ed <= rd10) //第十个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第十个月才回的款";
                else if (rd10 < ed && ed <= rd11) //第十一个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第十一个月才回的款";
                else if (rd11 < ed && ed <= rd12) //第十二个月
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间后，第十二个月才回的款";
                else if (ed > rd12)
                    deductionReason = "该笔服务费的应缴费时间是" + Convert.ToDateTime(receivableDate).ToString("yyyy-MM-dd") + ",最迟应回款时间是应缴费时间后3个月时间" + rd3.ToString("yyyy-MM-dd") + ",入账时间" + Convert.ToDateTime(entryDate).ToString("yyyy-MM-dd") + "是在应缴费时间一年后才回的款";
            }
            return deductionReason;
        }
    }
}
