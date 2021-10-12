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
            entity.Init();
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
            var query = _context.InstallAccount.Where(item => !item.IsDeleted);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (filters.SelfMadeNumber.IsNotBlank())
            {
                query = query.Where(x => x.SelfMadeNumber.Contains(filters.SelfMadeNumber));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.EntryBusinessId == filters.EntryBusinessId);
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
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.ReceivableAmount > 0)
            {
                query = query.Where(x => x.ReceivableAmount == filters.ReceivableAmount);
            }
            if (filters.ServiceFee > 0)
            {
                query = query.Where(x => x.ServiceFee == filters.ServiceFee);
            }
            if (filters.NotReceivedAmount > 0)
            {
                query = query.Where(x => x.NotReceivedAmount == filters.NotReceivedAmount);
            }
            if (filters.PaymentState.IsNotBlank())
            {
                query = query.Where(x => x.PaymentState == filters.PaymentState);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            var result = await query.ToListAsync();
            if (null != result && result.Count > 0)
            {
                resultStr += "  安装费合计：" + String.Format("{0:N2}", result.Select(x => x.InstallFee).Sum()) + "元；";
                resultStr += "  应收金额合计：" + String.Format("{0:N2}", result.Select(x => x.ReceivableAmount).Sum()) + "元；";
                resultStr += "  未收金额合计：" + String.Format("{0:N2}", result.Select(x => x.NotReceivedAmount).Sum()) + "元；";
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

            var query = _context.InstallAccount.Where(item => !item.IsDeleted);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.SelfMadeNumber.IsNotBlank())
            {
                query = query.Where(x => x.SelfMadeNumber.Contains(filters.SelfMadeNumber));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.EntryBusinessId == filters.EntryBusinessId);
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
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.ReceivableAmount > 0)
            {
                query = query.Where(x => x.ReceivableAmount == filters.ReceivableAmount);
            }
            if (filters.ServiceFee > 0)
            {
                query = query.Where(x => x.ServiceFee == filters.ServiceFee);
            }
            if (filters.NotReceivedAmount > 0)
            {
                query = query.Where(x => x.NotReceivedAmount == filters.NotReceivedAmount);
            }
            if (filters.PaymentState.IsNotBlank())
            {
                query = query.Where(x => x.PaymentState == filters.PaymentState);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallAccountDto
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
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                PaymentMode = x.PaymentMode,
                InstallFee = x.InstallFee,
                ServiceFee = x.ServiceFee,
                ReceivableAmount = x.ReceivableAmount,
                ReceivedAmount = x.ReceivedAmount,
                NotReceivedAmount = x.NotReceivedAmount,
                PaymentState = x.PaymentState,
                PaymentStateText = x.PaymentState,
                Remarks = x.Remarks,
                MarketFee = x.MarketFee,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,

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

            querySelect = querySelect.Skip(skip).Take(filters.rows).ToList();
            return new PagedResult<InstallAccountDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(InstallAccountFilters filters)
        {

            var query = _context.InstallAccount.Where(item => !item.IsDeleted);
            query = query.OrderBy(x => x.CreateDateTime);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.SelfMadeNumber.IsNotBlank())
            {
                query = query.Where(x => x.SelfMadeNumber.Contains(filters.SelfMadeNumber));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.EntryBusinessId == filters.EntryBusinessId);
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
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.ReceivableAmount > 0)
            {
                query = query.Where(x => x.ReceivableAmount == filters.ReceivableAmount);
            }
            if (filters.ServiceFee > 0)
            {
                query = query.Where(x => x.ServiceFee == filters.ServiceFee);
            }
            if (filters.NotReceivedAmount > 0)
            {
                query = query.Where(x => x.NotReceivedAmount == filters.NotReceivedAmount);
            }
            if (filters.PaymentState.IsNotBlank())
            {
                query = query.Where(x => x.PaymentState == filters.PaymentState);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("回款状态", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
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

            foreach (InstallAccountEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();

                row["回款状态"] = ve.PaymentState;
                row["单位名称"] = ve.CostomerUnit;
                row["隶属车队"] = ve.MotorCade;
                row["车牌号"] = ve.CarNum;
                row["自编号"] = ve.SelfMadeNumber;
                row["车载号"] = ve.TerminalID;
                row["设备名称"] = ve.EquipmentName;
                row["业务员"] = ve.Business;
                row["第一签约人"] = ve.FirstSigner;

                if (ve.FirstSigningTime != null)
                    row["第一签约时间"] = Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                else
                    row["第一签约时间"] = "";

                if (ve.InstallDate != null)
                    row["安装日期"] = Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                else
                    row["安装日期"] = "";

                row["缴费方式"] = ve.PaymentMode;
                row["市场费"] = ve.MarketFee;
                row["安装费"] = ve.InstallFee;
                row["服务费"] = ve.ServiceFee;
                row["应收金额"] = ve.ReceivableAmount;
                row["已收金额"] = ve.ReceivedAmount;
                row["未收金额"] = ve.NotReceivedAmount;



                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务新装入账资料.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "财务新装入账资料";//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            int count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

            if (count == 0 || count == -1)
            {
                return false;
            }
            else
            {
                return true;

            }
        }

    }
}
