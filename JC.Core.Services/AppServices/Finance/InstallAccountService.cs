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
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Utilities;
using System.Linq.Expressions;

namespace JC.Core.Services.AppServices
{
    public class InstallAccountService : IInstallAccountService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ICommissionService _commissionService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallAccountService(MySQLContext context, IMapper mapper, ICommissionService commissionService)
        {
            _mapper = mapper;
            _context = context;
            _commissionService = commissionService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="InstallAccount"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallAccountAddDto installaccount)
        {
            var entity = _mapper.Map<InstallAccountAddDto, InstallAccountEntity>(installaccount);
            entity.DataSource = DataSourceType.PC;//数据来源：PC端
            _context.InstallAccount.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallAccountUpdateDto dto)
        {
            var entity = _context.InstallAccount.FirstOrDefault(u => u.Id == dto.Id);
            entity.BasicInformationId = dto.BasicInformationId;
            entity.InstallId = dto.InstallId;
            entity.BatchId = dto.BatchId;
            entity.CostomerUnit = dto.CostomerUnit;
            entity.MotorCade = dto.MotorCade;
            entity.CarNum = dto.CarNum;
            entity.CarNum_query = dto.CarNum_query;
            entity.SelfMadeNumber = dto.SelfMadeNumber;
            entity.TerminalID = dto.TerminalID;
            entity.EquipmentName = dto.EquipmentName;
            entity.DepartmentId = dto.DepartmentId;
            entity.DepartmentName = dto.DepartmentName;
            entity.BusinessId = dto.BusinessId;
            entity.Business = dto.Business;
            entity.EntryBusinessId = dto.EntryBusinessId;
            entity.EntryBusiness = dto.EntryBusiness;
            entity.FirstSignerId = dto.FirstSignerId;
            entity.FirstSigner = dto.FirstSigner;
            entity.FirstSigningTime = dto.FirstSigningTime;
            entity.InstallDate = dto.InstallDate;
            entity.PaymentMode = dto.PaymentMode;
            entity.InstallFee = dto.InstallFee;
            entity.ServiceFee = dto.ServiceFee;
            entity.ReceivableAmount = dto.ReceivableAmount;
            entity.ReceivedAmount = dto.ReceivedAmount;
            entity.NotReceivedAmount = dto.NotReceivedAmount;
            entity.PaymentState = dto.PaymentState;
            entity.Remarks = dto.Remarks;
            entity.MarketFee = dto.MarketFee;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;

            //修改将【安装费】更新同步到基础资料
            //var BasicInformationEntity = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.BasicInformationId);
            //if (null != BasicInformationEntity)
            //    BasicInformationEntity.InstallFee = dto.InstallFee;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新“市场费”后,同步更新提成表相应的字段数据
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateMarketFeeAsync(InstallAccountUpdateDto dto)
        {
            var installAccountEntity = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            var basicInformationEntities = await _context.BasicInformation.FirstOrDefaultAsync(item => !item.IsDeleted && item.Id == dto.BasicInformationId);
            if (null != installAccountEntity)
                installAccountEntity.MarketFee = dto.MarketFee;

            if (null != basicInformationEntities)
                basicInformationEntities.MarketFee = dto.MarketFee;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallAccountDto> FindAsync(string id)
        {
            var entity = await _context.InstallAccount.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallAccountEntity, InstallAccountDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.InstallAccount.Where(item => ids.Contains(item.Id));
                var entityesList = entities.Select(b => b.BasicInformationId).ToArray();
                entities.ForEach(item => item.IsDeleted = true);
                boolFlag = await _context.SaveChangesAsync() > 0;
                if (boolFlag && entityesList.Length > 0)
                {
                    var bifEntities = _context.BasicInformation.Where(item => entityesList.Contains(item.Id));
                    bifEntities.ToList().ForEach(item =>
                    {
                        item.IsOnAccount = false;
                        item.Remarks += "由于删除了新装挂账数据，所以这条数据恢复为未挂账状态；";
                    });
                }
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 是否存在已回款数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> IsHasPaymentedAsync(IEnumerable<string> ids)
        {
            var query = _context.InstallAccount.Where(u => !u.IsDeleted && ids.Contains(u.Id) && u.PaymentState == "已回款");
            return await query.AnyAsync();
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(InstallAccountFilters filters)
        {
            var resultStr = "";
            IQueryable<InstallAccountDto> queryData = QueryFilterData(filters);
            var queryList = await queryData.Select(x => new { x.ReceivableAmount, x.ReceivedAmount, x.NotReceivedAmount }).ToListAsync();

            if (null != queryList && queryList.Count > 0)
            {
                resultStr += "  应收金额合计：" + String.Format("{0:N2}",  queryList.Select(x => x.ReceivableAmount).Sum()) + "元；";
                resultStr += "  已收金额合计：" + String.Format("{0:N2}", queryList.Select(x => x.ReceivedAmount).Sum()) + "元；";
                resultStr += "  未收金额合计：" + String.Format("{0:N2}",  queryList.Select(x => x.NotReceivedAmount).Sum()) + "元；";
            }
            return resultStr;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallAccountDto>> SearchAsync(InstallAccountFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallAccountDto>(1, 0);

            IQueryable<InstallAccountDto> queryData = QueryFilterData(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryData = queryData.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryData = QueryableExtensions.ApplySorting(queryData, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    queryData = QueryableExtensions.ApplySorting(queryData, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var sum =await queryData.Select(x => x.Id).ToListAsync();

            var querySelect = queryData.Skip(skip).Take(filters.rows);

            return new PagedResult<InstallAccountDto>
            {
                rows = await querySelect.ToListAsync(),
                records = sum.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<string> ImportExcel(InstallAccountFilters filters)
        {
            IQueryable<InstallAccountDto> query = QueryFilterData(filters);

            var queryData = await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new
                {
                    x.NotReceivedAmount,
                    x.ReceivedAmount,
                    x.ReceivableAmount,
                    x.ServiceFee,
                    x.InstallFee,
                    x.MarketFee,
                    x.PaymentMode,
                    x.InstallDate,
                    x.FirstSigningTime,
                    x.FirstSigner,
                    x.BelongingBusiness,
                    x.Business,
                    x.EquipmentName,
                    x.TerminalID,
                    x.SelfMadeNumber,
                    x.CarNum,
                    x.MotorCade,
                    x.CostomerUnit,
                    x.PaymentState,
                    x.UseState
                }).ToListAsync();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("回款状态", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
            dt.Columns.Add("所属业务员", typeof(string));
            dt.Columns.Add("业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("缴费方式", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("安装费", typeof(string));
            dt.Columns.Add("服务费", typeof(string));
            dt.Columns.Add("应收金额", typeof(string));
            dt.Columns.Add("已收金额", typeof(string));
            dt.Columns.Add("未收金额", typeof(string));

            foreach (var ve in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["回款状态"] = ve.PaymentState;
                row["使用状态"] = ve.UseState;
                row["单位名称"] = ve.CostomerUnit;
                row["隶属车队"] = ve.MotorCade;
                row["车牌号"] = ve.CarNum;
                row["自编号"] = ve.SelfMadeNumber;
                row["车载号"] = ve.TerminalID;
                row["设备名称"] = ve.EquipmentName;
                row["所属业务员"] = ve.BelongingBusiness;
                row["业务员"] = ve.Business;
                row["第一签约人"] = ve.FirstSigner;
                row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                row["缴费方式"] = ve.PaymentMode;
                row["市场费"] = ve.MarketFee;
                row["安装费"] = ve.InstallFee;
                row["服务费"] = ve.ServiceFee;
                row["应收金额"] = ve.ReceivableAmount;
                row["已收金额"] = ve.ReceivedAmount;
                row["未收金额"] = ve.NotReceivedAmount;

                dt.Rows.Add(row);
            }

            var fileName = "财务新装未回款资料";

            var guid = Guid.NewGuid().ToString("N");
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
            var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

            var sheetName = fileName;

            FileInfo file = new(path);
            if (file.Exists)
            {
                file.Delete();
                file = new FileInfo(path);
            }

            var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

            if (flag)
            {
                return "导出成功" + getpath;
            }
            else
            {
                return "导出失败";
            }
        }

        /// <summary>
        /// 获取过滤后的新装挂账数据
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <returns></returns>
        private IQueryable<InstallAccountDto> QueryFilterData(InstallAccountFilters filters)
        {

            var query = from i in _context.InstallAccount
                        join b in _context.BasicInformation
                        on i.BasicInformationId equals b.Id
                        where !i.IsDeleted && !b.IsDeleted
                        select new {i,b.CarType,b.UseState };

            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState != null && x.UseState.Contains(filters.UseState));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.i.CostomerUnit != null && x.i.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.i.MotorCade != null && x.i.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.i.CarNum != null && x.i.CarNum.Contains(filters.CarNum));
            }
            if (filters.SelfMadeNumber.IsNotBlank())
            {
                query = query.Where(x => x.i.SelfMadeNumber != null && x.i.SelfMadeNumber.Contains(filters.SelfMadeNumber));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.i.TerminalID != null && x.i.TerminalID.Contains(filters.TerminalID));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.i.CarNum_query) || (x.i.CarNum != null && filters.CarNumArray.Contains(x.i.CarNum)));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.i.TerminalID != null && filters.TerminalIDArray.Contains(x.i.TerminalID));
            }
            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.i.EquipmentName != null && x.i.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.i.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.i.BusinessId == filters.BusinessId);
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.i.EntryBusinessId == filters.EntryBusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.i.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.i.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.i.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.i.PaymentMode == filters.PaymentMode);
            }
            if (filters.ReceivableAmount > 0)
            {
                query = query.Where(x => x.i.ReceivableAmount == filters.ReceivableAmount);
            }
            if (filters.ServiceFee > 0)
            {
                query = query.Where(x => x.i.ServiceFee == filters.ServiceFee);
            }
            if (filters.NotReceivedAmount > 0)
            {
                query = query.Where(x => x.i.NotReceivedAmount == filters.NotReceivedAmount);
            }
            if (filters.PaymentState.IsNotBlank())
            {
                query = query.Where(x => x.i.PaymentState == filters.PaymentState);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                //拥有查看个人车辆所有的角色就放出所有个人车辆数据
                query = query.Where(x =>(filters.IsPrivateCarFlag && x.CarType == "个人车辆") || (x.i.BelongingBusinessId != null && filters.BusinessIdArray.Contains(x.i.BelongingBusinessId)));
            }

            var querySelect = query.Select(x => new InstallAccountDto
            {
                BasicInformationId = x.i.BasicInformationId,
                InstallId = x.i.InstallId,
                BatchId = x.i.BatchId,
                CostomerUnit = x.i.CostomerUnit,
                MotorCade = x.i.MotorCade,
                CarNum = x.i.CarNum,
                SelfMadeNumber = x.i.SelfMadeNumber,
                TerminalID = x.i.TerminalID,
                EquipmentName = x.i.EquipmentName,
                DepartmentId = x.i.DepartmentId,
                DepartmentName = x.i.DepartmentName,
                BusinessId = x.i.BusinessId,
                Business = x.i.Business,
                BelongingBusiness = x.i.BelongingBusiness,
                BelongingBusinessId = x.i.BelongingBusinessId,
                EntryBusinessId = x.i.EntryBusinessId,
                EntryBusiness = x.i.EntryBusiness,
                FirstSignerId = x.i.FirstSignerId,
                FirstSigner = x.i.FirstSigner,
                FirstSigningTime = x.i.FirstSigningTime,
                InstallDate = x.i.InstallDate,
                PaymentMode = x.i.PaymentMode,
                InstallFee = x.i.InstallFee,
                ServiceFee = x.i.ServiceFee,
                ReceivableAmount = x.i.ReceivableAmount,
                ReceivedAmount = x.i.ReceivedAmount,
                NotReceivedAmount = x.i.NotReceivedAmount,
                PaymentState = x.i.PaymentState,
                PaymentStateText = x.i.PaymentState,
                Remarks = x.i.Remarks,
                MarketFee = x.i.MarketFee,
                Id = x.i.Id,
                CreateDateTime = x.i.CreateDateTime,
                Creator = x.i.Creator,
                Updater = x.i.Updater,
                UpdateTime = x.i.UpdateTime,
                IsDeleted = x.i.IsDeleted,
                UseState = x.UseState
            });

            return querySelect;
        }

        /// <summary>
        /// 取消挂账
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userName">用户名称</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        public async Task<bool> RemoveAccountAsync(string ids , string userName, string remarks)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var idArray = ids.Split(",");
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

                var basicInformationIdArray = queryInstallAccountList.Select(x => x.BasicInformationId).ToArray();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();

                foreach(var item in queryInstallAccountList)
                {
                    item.Updater = userName;
                    item.UpdateTime = DateTime.Now;
                    item.IsDeleted = true;
                    item.Remarks += "\n"+ userName +"在"+ DateTime.Now+"操作了取消挂账";
                    if (remarks.IsNotBlank())
                    {
                        item.Remarks += "并备注：" + remarks;
                    }
                }

                foreach (var item in queryBasicInformationList)
                {
                    item.Updater = userName;
                    item.UpdateTime = DateTime.Now;
                    item.IsOnAccount = false;
                    item.IsManualCancelAccount = true;
                    item.Remarks += "\n" + userName + "在" + DateTime.Now + "操作了取消挂账";
                    if (remarks.IsNotBlank())
                    {
                        item.Remarks += "并备注：" + remarks;
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 检测是否存在已回款数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        public async Task<bool> IsAbsentStopCollectionDataAsync(string[] ids)
        {
            var isBool = true;

            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            var query = queryInstallAccountList.FirstOrDefault(x => x.PaymentState == "已回款");

            if(query != null)
            {
                isBool = false;
            }

            return isBool;
        }

        /// <summary>
        /// 返回车辆信息
        /// </summary>
        /// <param name="ids">主键id数组字符串</param>
        /// <returns></returns>
        public async Task<InstallAccountUpdateDto> GetCarMessageAsync(string ids)
        {
            InstallAccountUpdateDto installAccountUpdateDto = new();
            var idArray = ids.Split(",");

            var query = await _context.InstallAccount.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            installAccountUpdateDto.CarNumStr = query.Select(x => x.CarNum).ToArray().Join(",");
            installAccountUpdateDto.Ids = ids;

            return installAccountUpdateDto;
        }
    }
}
