using AutoMapper;
using JC.Core.Interfaces.FinanceOtherTask;
using JC.Core.Models.FinanceOtherTask;
using JC.Core.Models.Filters.FinanceOtherTask;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Models.Entity;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using System.Data;

namespace JC.Core.Services.AppServices
{
    public class FinanceOtherTaskService : IFinanceOtherTaskService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public FinanceOtherTaskService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="FinanceOtherTask"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(FinanceOtherTaskAddDto financeothertask)
        {
            var entity = _mapper.Map<FinanceOtherTaskAddDto, FinanceOtherTaskEntity>(financeothertask);
            entity.Init();
            _context.FinanceOtherTask.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(FinanceOtherTaskUpdateDto dto)
        {
            var entity = _context.FinanceOtherTask.FirstOrDefault(u => u.Id == dto.Id);
            entity.InstallId = dto.InstallId;
            entity.CKSIMInfoId = dto.CKSIMInfoId;
            entity.InstallationMode = dto.InstallationMode;
            entity.CarNum = dto.CarNum;
            entity.SecondCarNum = dto.SecondCarNum;
            entity.SelfMadeNumber = dto.SelfMadeNumber;
            entity.CostomerUnit = dto.CostomerUnit;
            entity.CostomerType = dto.CostomerType;
            entity.SimID = dto.SimID;
            entity.TerminalID = dto.TerminalID;
            entity.FrameNumber = dto.FrameNumber;
            entity.MotorCade = dto.MotorCade;
            entity.EquipmentName = dto.EquipmentName;
            entity.InstallDate = dto.InstallDate;
            entity.DepartmentId = dto.DepartmentId;
            entity.DepartmentName = dto.DepartmentName;
            entity.BusinessId = dto.BusinessId;
            entity.Business = dto.Business;
            entity.EntryBusinessId = dto.EntryBusinessId;
            entity.EntryBusiness = dto.EntryBusiness;
            entity.FirstSignerId = dto.FirstSignerId;
            entity.FirstSigner = dto.FirstSigner;
            entity.FirstSigningTime = dto.FirstSigningTime;
            entity.PlatformType = dto.PlatformType;
            entity.ServiceFee = dto.ServiceFee;
            entity.ServiceFeeUnit = dto.ServiceFeeUnit;
            entity.PaymentMode = dto.PaymentMode;
            entity.InstallFee = dto.InstallFee;
            entity.ThisTimePayDate = dto.ThisTimePayDate;
            entity.NextTimePayDate = dto.NextTimePayDate;
            entity.LastPayDate = dto.LastPayDate;
            entity.UseState = dto.UseState;
            entity.UseStateDate = dto.UseStateDate;
            entity.ContactMode = dto.ContactMode;
            entity.MarketFee = dto.MarketFee;
            entity.IsOnAccount = dto.IsOnAccount;
            entity.IsRead = dto.IsRead;
            entity.Remarks = dto.Remarks;
            entity.ModifiedContents = dto.ModifiedContents;
            entity.HandleStatus = dto.HandleStatus;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<FinanceOtherTaskDto> FindAsync(string id)
        {
            var entity = await _context.FinanceOtherTask.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<FinanceOtherTaskEntity, FinanceOtherTaskDto>(entity);
            return dto;
        }

        /// <summary>
        /// 根据车牌号查询模型
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<FinanceOtherTaskDto> FindByCarNumAsync(string carNum)
        {
            var entity = await _context.FinanceOtherTask.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == carNum);
            var dto = _mapper.Map<FinanceOtherTaskEntity, FinanceOtherTaskDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.FinanceOtherTask.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> HandleAsync(string id, string updater)
        {
            var entity = await _context.FinanceOtherTask.FirstOrDefaultAsync(u => u.Id == id);
            entity.HandleStatus = "已处理";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 取消处理
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CancelHandleAsync(string id, string updater)
        {
            var entity = await _context.FinanceOtherTask.FirstOrDefaultAsync(u => u.Id == id);
            entity.HandleStatus = "未处理";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<FinanceOtherTaskDto>> SearchAsync(FinanceOtherTaskFilters filters)
        {
            if (filters == null)
                return new PagedResult<FinanceOtherTaskDto>(1, 1);

            var query = _context.FinanceOtherTask.Where(item => !item.IsDeleted);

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
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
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
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.InstallationMode.IsNotBlank())
            {
                query = query.Where(x => x.InstallationMode == filters.InstallationMode);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.HandleStatus.IsNotBlank())
            {
                if (filters.HandleStatus == "未处理")
                    query = query.Where(x => (x.HandleStatus == null || x.HandleStatus == filters.HandleStatus));
                else
                    query = query.Where(x => x.HandleStatus == filters.HandleStatus);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new FinanceOtherTaskDto
                {
                    InstallId = x.InstallId,
                    CKSIMInfoId = x.CKSIMInfoId,
                    InstallationMode = x.InstallationMode,
                    CarNum = x.CarNum,
                    SecondCarNum = x.SecondCarNum,
                    SelfMadeNumber = x.SelfMadeNumber,
                    CostomerUnit = x.CostomerUnit,
                    CostomerType = x.CostomerType,
                    SimID = x.SimID,
                    TerminalID = x.TerminalID,
                    FrameNumber = x.FrameNumber,
                    MotorCade = x.MotorCade,
                    EquipmentName = x.EquipmentName,
                    InstallDate = x.InstallDate,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.DepartmentName,
                    BusinessId = x.BusinessId,
                    Business = x.Business,
                    EntryBusinessId = x.EntryBusinessId,
                    EntryBusiness = x.EntryBusiness,
                    FirstSignerId = x.FirstSignerId,
                    FirstSigner = x.FirstSigner,
                    FirstSigningTime = x.FirstSigningTime,
                    PlatformType = x.PlatformType,
                    ServiceFee = x.ServiceFee,
                    ServiceFeeUnit = x.ServiceFeeUnit,
                    PaymentMode = x.PaymentMode,
                    InstallFee = x.InstallFee,
                    ThisTimePayDate = x.ThisTimePayDate,
                    NextTimePayDate = x.NextTimePayDate,
                    LastPayDate = x.LastPayDate,
                    UseState = x.UseState,
                    UseStateDate = x.UseStateDate,
                    ContactMode = x.ContactMode,
                    MarketFee = x.MarketFee,
                    IsOnAccount = x.IsOnAccount,
                    IsRead = x.IsRead,
                    Remarks = x.Remarks,
                    ModifiedContents = x.ModifiedContents,
                    HandleStatus = x.HandleStatus,
                    CarType = x.CarType,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new FinanceOtherTaskDto
                    {
                        InstallId = x.InstallId,
                        CKSIMInfoId = x.CKSIMInfoId,
                        InstallationMode = x.InstallationMode,
                        CarNum = x.CarNum,
                        SecondCarNum = x.SecondCarNum,
                        SelfMadeNumber = x.SelfMadeNumber,
                        CostomerUnit = x.CostomerUnit,
                        CostomerType = x.CostomerType,
                        SimID = x.SimID,
                        TerminalID = x.TerminalID,
                        FrameNumber = x.FrameNumber,
                        MotorCade = x.MotorCade,
                        EquipmentName = x.EquipmentName,
                        InstallDate = x.InstallDate,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.DepartmentName,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        FirstSignerId = x.FirstSignerId,
                        FirstSigner = x.FirstSigner,
                        FirstSigningTime = x.FirstSigningTime,
                        PlatformType = x.PlatformType,
                        ServiceFee = x.ServiceFee,
                        ServiceFeeUnit = x.ServiceFeeUnit,
                        PaymentMode = x.PaymentMode,
                        InstallFee = x.InstallFee,
                        ThisTimePayDate = x.ThisTimePayDate,
                        NextTimePayDate = x.NextTimePayDate,
                        LastPayDate = x.LastPayDate,
                        UseState = x.UseState,
                        UseStateDate = x.UseStateDate,
                        ContactMode = x.ContactMode,
                        MarketFee = x.MarketFee,
                        IsOnAccount = x.IsOnAccount,
                        IsRead = x.IsRead,
                        Remarks = x.Remarks,
                        ModifiedContents = x.ModifiedContents,
                        HandleStatus = x.HandleStatus,
                        CarType = x.CarType,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new FinanceOtherTaskDto
                    {
                        InstallId = x.InstallId,
                        CKSIMInfoId = x.CKSIMInfoId,
                        InstallationMode = x.InstallationMode,
                        CarNum = x.CarNum,
                        SecondCarNum = x.SecondCarNum,
                        SelfMadeNumber = x.SelfMadeNumber,
                        CostomerUnit = x.CostomerUnit,
                        CostomerType = x.CostomerType,
                        SimID = x.SimID,
                        TerminalID = x.TerminalID,
                        FrameNumber = x.FrameNumber,
                        MotorCade = x.MotorCade,
                        EquipmentName = x.EquipmentName,
                        InstallDate = x.InstallDate,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.DepartmentName,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        FirstSignerId = x.FirstSignerId,
                        FirstSigner = x.FirstSigner,
                        FirstSigningTime = x.FirstSigningTime,
                        PlatformType = x.PlatformType,
                        ServiceFee = x.ServiceFee,
                        ServiceFeeUnit = x.ServiceFeeUnit,
                        PaymentMode = x.PaymentMode,
                        InstallFee = x.InstallFee,
                        ThisTimePayDate = x.ThisTimePayDate,
                        NextTimePayDate = x.NextTimePayDate,
                        LastPayDate = x.LastPayDate,
                        UseState = x.UseState,
                        UseStateDate = x.UseStateDate,
                        ContactMode = x.ContactMode,
                        MarketFee = x.MarketFee,
                        IsOnAccount = x.IsOnAccount,
                        IsRead = x.IsRead,
                        Remarks = x.Remarks,
                        ModifiedContents = x.ModifiedContents,
                        HandleStatus = x.HandleStatus,
                        CarType = x.CarType,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
            }
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(FinanceOtherTaskFilters filters)
        {

            var query = _context.FinanceOtherTask.Where(item => !item.IsDeleted);
            query = query.OrderBy(x => x.CreateDateTime);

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
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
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
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.InstallationMode.IsNotBlank())
            {
                query = query.Where(x => x.InstallationMode == filters.InstallationMode);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("安装模式", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("第二车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("客户单位名称", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("SIM卡号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("车架号", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("部门名称", typeof(string));
            dt.Columns.Add("安装业务员", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("平台名称", typeof(string));
            dt.Columns.Add("服务费", typeof(string));
            dt.Columns.Add("服务费单位", typeof(string));
            dt.Columns.Add("缴费方式", typeof(string));
            dt.Columns.Add("安装费", typeof(string));
            dt.Columns.Add("上次缴费时间", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("最后入账时间", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));
            dt.Columns.Add("退网/暂停时间", typeof(string));
            dt.Columns.Add("车主联系方式", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("是否已挂账", typeof(string));
            dt.Columns.Add("是否已阅读", typeof(string));
            dt.Columns.Add("备注", typeof(string));
            dt.Columns.Add("变更内容", typeof(string));

            foreach (FinanceOtherTaskEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();

                row["安装模式"] = ve.InstallationMode;
                row["车牌号"] = ve.CarNum;
                row["第二车牌号"] = ve.SecondCarNum;
                row["自编号"] = ve.SelfMadeNumber;
                row["客户单位名称"] = ve.CostomerUnit;
                row["客户类型"] = ve.CostomerType;
                row["SIM卡号"] = ve.SimID;
                row["车载号"] = ve.TerminalID;
                row["车架号"] = ve.FrameNumber;
                row["隶属车队"] = ve.MotorCade;
                row["设备名称"] = ve.EquipmentName;

                if (ve.InstallDate != null)
                    row["安装日期"] = Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                else
                    row["安装日期"] = "";

                row["部门名称"] = ve.DepartmentName;
                row["安装业务员"] = ve.Business;
                row["入账业务员"] = ve.EntryBusiness;
                row["第一签约人"] = ve.FirstSigner;

                if (ve.FirstSigningTime != null)
                    row["第一签约时间"] = Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                else
                    row["第一签约时间"] = "";

                row["平台名称"] = ve.PlatformType;
                row["服务费"] = ve.ServiceFee;
                row["服务费单位"] = ve.ServiceFeeUnit;
                row["缴费方式"] = ve.PaymentMode;
                row["安装费"] = ve.InstallFee;

                if (ve.ThisTimePayDate != null)
                    row["上次缴费时间"] = Convert.ToDateTime(ve.ThisTimePayDate).ToString("yyyy-MM-dd");
                else
                    row["上次缴费时间"] = "";

                if (ve.NextTimePayDate != null)
                    row["下次缴费时间"] = Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                else
                    row["下次缴费时间"] = "";

                if (ve.LastPayDate != null)
                    row["最后入账时间"] = Convert.ToDateTime(ve.LastPayDate).ToString("yyyy-MM-dd");
                else
                    row["最后入账时间"] = "";

                row["使用状态"] = ve.UseState;

                if (ve.UseStateDate != null)
                    row["退网/暂停时间"] = Convert.ToDateTime(ve.UseStateDate).ToString("yyyy-MM-dd");
                else
                    row["退网/暂停时间"] = "";

                row["车主联系方式"] = ve.ContactMode;
                row["市场费"] = ve.MarketFee;

                if (ve.IsOnAccount == true)

                    row["是否已挂账"] = "是";
                else
                    row["是否已挂账"] = "否";

                if (ve.IsRead == true)

                    row["是否已阅读"] = "已阅";
                else
                    row["是否已阅读"] = "未阅";

                row["备注"] = ve.Remarks;
                row["变更内容"] = ve.ModifiedContents;



                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "其他任务资料.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "其他任务资料";//title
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
