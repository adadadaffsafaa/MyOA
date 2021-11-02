using AutoMapper;
using JC.Core.Interfaces.Install;
using JC.Core.Models.Install;
using JC.Core.Models.Filters.Install;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;

namespace JC.Core.Services.AppServices.Install
{
    public class PlatformService : IPlatformService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IpartsService _partsService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public PlatformService(MySQLContext context, IMapper mapper, IpartsService partsSvc)
        {
            _mapper = mapper;
            _context = context;
            _partsService = partsSvc;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallUpdateDto dto)
        {
            var entity = _context.Install.FirstOrDefault(u => u.Id == dto.Id);

            entity.PTRemarks = dto.PTRemarks;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallDto> FindAsync(string id)
        {
            var entity = await _context.Install.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallEntity, InstallDto>(entity);
            if (dto != null)
            {
                dto.PlannedInstallationTimeString = entity.PlannedInstallationTime != null ? Convert.ToDateTime(entity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";
            }

            return dto;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CKSIMInfoUpdateDto> CKFindAsync(string id)
        {
            var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CKSIMInfoEntity, CKSIMInfoUpdateDto>(entity);


            return dto;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> CKUpdateAsync(CKSIMInfoUpdateDto dto)
        {
            var entity = _context.CKSIMInfo.FirstOrDefault(u => u.Id == dto.Id);
            entity.CarNum = dto.CarNum;
            entity.EquipmentID = dto.EquipmentID;
            entity.SimNumber = dto.SimNumber;
            entity.FrameNumber = dto.FrameNumber;
            entity.SelfNumbering = dto.SelfNumbering;
            entity.SecondCarNum = dto.SecondCarNum;
            entity.YNPlatform = dto.YNPlatform;
            entity.PtOperator = dto.PtOperator;
            entity.PtCompleteTime = DateTime.Now;
            entity.UpperPlatform = DateTime.Now;
            if (dto.CKPTRemarks != null)
            {
                entity.CKPTRemarks = dto.CKPTRemarks + DateTime.Now + "\r\n";

            }

            var installentity = _context.Install.FirstOrDefault(u => u.Id == entity.InstallID);
            if (installentity.PtStartTime == null)
            {
                installentity.PtStartTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.Install.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallDto>> SearchAsync(InstallFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallDto>(1, 0);

            var query = _context.Install.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.equipment.IsNotBlank())
            {
                query = query.Where(x => x.Equipment.Contains(filters.equipment));
            }
            if (filters.onThePlatform.IsNotBlank())
            {
                query = query.Where(x => x.OnThePlatform.Contains(filters.onThePlatform));
            }
            if (filters.newAndOldCostomer.IsNotBlank())
            {
                query = query.Where(x => x.NewAndOldCostomer.Contains(filters.newAndOldCostomer));
            }
            if (filters.account.IsNotBlank())
            {
                query = query.Where(x => x.NewAccount.Contains(filters.account) || x.JoinAccount.Contains(filters.account));
            }

            if (filters.ptStartTime != null)
            {
                query = query.Where(x => x.PtStartTime >= filters.ptStartTime);

            }
            if (filters.ptStartTime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.ptStartTime_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                query = query.Where(x => x.PtStartTime <= end);
            }
            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new InstallDto
                {
                    Bussiness = x.Bussiness,
                    CostomerName = x.CostomerName,
                    ContactTel = x.ContactTel,
                    Costomerunit = x.Costomerunit,
                    InstallArea = x.InstallArea,
                    InstallAddress = x.InstallAddress,
                    CostomerType = x.CostomerType,
                    Equipment = x.Equipment,
                    RegularAccessories = x.RegularAccessories,
                    CameraAccessories = x.CameraAccessories,
                    StorageAccessories = x.StorageAccessories,
                    InstallationMode = x.InstallationMode,
                    InstallationStandard = x.InstallationStandard,
                    SiteRequirements = x.SiteRequirements,
                    CustomerPayment = x.CustomerPayment,
                    PlannedInstallationTime = x.PlannedInstallationTime,
                    PlannedInstallationTimeString = Convert.ToDateTime(x.PlannedInstallationTime).ToString("yyyy-MM-dd"),//计划安装时间string
                    InstalledQuantity = x.InstalledQuantity,
                    Attention = x.Attention,
                    XZRemarks = x.XZRemarks,
                    XZISTH = x.XZISTH,
                    EquipmentNumber = x.EquipmentNumber,
                    RegularAccessoriesNumber = x.RegularAccessoriesNumber,
                    CameraAccessoriesNumber = x.CameraAccessoriesNumber,
                    StorageAccessoriesNumber = x.StorageAccessoriesNumber,
                    PlannedCSTime = x.PlannedCSTime,
                    CompleteStock = x.CompleteStock,
                    ExpectedArrivalTime = x.ExpectedArrivalTime,
                    CKRemarks = x.CKRemarks,
                    CKISTH = x.CKISTH,
                    NewAndOldCostomer = x.NewAndOldCostomer,
                    NewAccount = x.NewAccount,
                    JoinAccount = x.NewAndOldCostomer == "老客户" ? x.JoinAccount : x.NewAccount,
                    JoinPlatform = x.JoinPlatform,
                    SubjectionMotorcade = x.SubjectionMotorcade,
                    FrameNumber = x.FrameNumber,
                    PlanInstalledQuantity = x.PlanInstalledQuantity,
                    StartInstallationTime = x.StartInstallationTime,
                    StartInstallationTimestring = x.StartInstallationTimestring,
                    Ordertime = x.Ordertime,
                    Ordertimestring = Convert.ToDateTime(x.Ordertime).ToString("yyyy-MM-dd"),//下单时间string
                    followup = x.followup,
                    Historicalfollowup = x.Historicalfollowup,
                    IsStock = x.IsStock,
                    PlatformRequirement = x.PlatformRequirement,
                    ShStartTimestring = x.ShStartTime != null ? Convert.ToDateTime(x.ShStartTime).ToString("yyyy-MM-dd") : "",
                    PtStartTimestring = x.PtStartTime != null ? Convert.ToDateTime(x.PtStartTime).ToString("yyyy-MM-dd") : "",
                    IsdistributeLeaflets = x.IsdistributeLeaflets,
                    OnThePlatform = x.OnThePlatform,
                    PTRemarks = x.PTRemarks,
                    PTISTH = x.PTISTH,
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
                    .Select(x => new InstallDto
                    {
                        Bussiness = x.Bussiness,
                        CostomerName = x.CostomerName,
                        ContactTel = x.ContactTel,
                        Costomerunit = x.Costomerunit,
                        InstallArea = x.InstallArea,
                        InstallAddress = x.InstallAddress,
                        CostomerType = x.CostomerType,
                        Equipment = x.Equipment,
                        RegularAccessories = x.RegularAccessories,
                        CameraAccessories = x.CameraAccessories,
                        StorageAccessories = x.StorageAccessories,
                        InstallationMode = x.InstallationMode,
                        InstallationStandard = x.InstallationStandard,
                        SiteRequirements = x.SiteRequirements,
                        CustomerPayment = x.CustomerPayment,
                        PlannedInstallationTime = x.PlannedInstallationTime,
                        PlannedInstallationTimeString = Convert.ToDateTime(x.PlannedInstallationTime).ToString("yyyy-MM-dd"),//计划安装时间string
                        InstalledQuantity = x.InstalledQuantity,
                        Attention = x.Attention,
                        XZRemarks = x.XZRemarks,
                        XZISTH = x.XZISTH,
                        EquipmentNumber = x.EquipmentNumber,
                        RegularAccessoriesNumber = x.RegularAccessoriesNumber,
                        CameraAccessoriesNumber = x.CameraAccessoriesNumber,
                        StorageAccessoriesNumber = x.StorageAccessoriesNumber,
                        PlannedCSTime = x.PlannedCSTime,
                        CompleteStock = x.CompleteStock,
                        ExpectedArrivalTime = x.ExpectedArrivalTime,
                        CKRemarks = x.CKRemarks,
                        CKISTH = x.CKISTH,
                        NewAndOldCostomer = x.NewAndOldCostomer,
                        NewAccount = x.NewAccount,
                        JoinAccount = x.NewAndOldCostomer == "老客户" ? x.JoinAccount : x.NewAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTimestring,
                        Ordertime = x.Ordertime,
                        Ordertimestring = Convert.ToDateTime(x.Ordertime).ToString("yyyy-MM-dd"),//下单时间string
                        followup = x.followup,
                        Historicalfollowup = x.Historicalfollowup,
                        IsStock = x.IsStock,
                        IsdistributeLeaflets = x.IsdistributeLeaflets,
                        OnThePlatform = x.OnThePlatform,
                        PlatformRequirement = x.PlatformRequirement,
                        ShStartTimestring = x.ShStartTime != null ? Convert.ToDateTime(x.ShStartTime).ToString("yyyy-MM-dd") : "",
                        PtStartTimestring = x.PtStartTime != null ? Convert.ToDateTime(x.PtStartTime).ToString("yyyy-MM-dd") : "",
                        PTRemarks = x.PTRemarks,
                        PTISTH = x.PTISTH,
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
                    .Select(x => new InstallDto
                    {
                        Bussiness = x.Bussiness,
                        CostomerName = x.CostomerName,
                        ContactTel = x.ContactTel,
                        Costomerunit = x.Costomerunit,
                        InstallArea = x.InstallArea,
                        InstallAddress = x.InstallAddress,
                        CostomerType = x.CostomerType,
                        Equipment = x.Equipment,
                        RegularAccessories = x.RegularAccessories,
                        CameraAccessories = x.CameraAccessories,
                        StorageAccessories = x.StorageAccessories,
                        InstallationMode = x.InstallationMode,
                        InstallationStandard = x.InstallationStandard,
                        SiteRequirements = x.SiteRequirements,
                        CustomerPayment = x.CustomerPayment,
                        PlannedInstallationTime = x.PlannedInstallationTime,
                        PlannedInstallationTimeString = Convert.ToDateTime(x.PlannedInstallationTime).ToString("yyyy-MM-dd"),//计划安装时间string
                        InstalledQuantity = x.InstalledQuantity,
                        Attention = x.Attention,
                        XZRemarks = x.XZRemarks,
                        XZISTH = x.XZISTH,
                        EquipmentNumber = x.EquipmentNumber,
                        RegularAccessoriesNumber = x.RegularAccessoriesNumber,
                        CameraAccessoriesNumber = x.CameraAccessoriesNumber,
                        StorageAccessoriesNumber = x.StorageAccessoriesNumber,
                        PlannedCSTime = x.PlannedCSTime,
                        CompleteStock = x.CompleteStock,
                        ExpectedArrivalTime = x.ExpectedArrivalTime,
                        CKRemarks = x.CKRemarks,
                        CKISTH = x.CKISTH,
                        NewAndOldCostomer = x.NewAndOldCostomer,
                        NewAccount = x.NewAccount,
                        JoinAccount = x.NewAndOldCostomer == "老客户" ? x.JoinAccount : x.NewAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTimestring,
                        Ordertime = x.Ordertime,
                        Ordertimestring = Convert.ToDateTime(x.Ordertime).ToString("yyyy-MM-dd"),//下单时间string
                        followup = x.followup,
                        Historicalfollowup = x.Historicalfollowup,
                        IsStock = x.IsStock,
                        IsdistributeLeaflets = x.IsdistributeLeaflets,
                        OnThePlatform = x.OnThePlatform,
                        PTRemarks = x.PTRemarks,
                        PlatformRequirement = x.PlatformRequirement,
                        ShStartTimestring = x.ShStartTime != null ? Convert.ToDateTime(x.ShStartTime).ToString("yyyy-MM-dd") : "",
                        PtStartTimestring = x.PtStartTime != null ? Convert.ToDateTime(x.PtStartTime).ToString("yyyy-MM-dd") : "",
                        PTISTH = x.PTISTH,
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
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CKSIMInfoDto>> ProcessSearchAsync(CKSIMInfoFilters filters, string id)
        {
            if (filters == null)
                return new PagedResult<CKSIMInfoDto>(1, 0);
            var query = _context.CKSIMInfo.Where(item => !item.IsDeleted);
            if (id != null)
            { 
                query = _context.CKSIMInfo.Where(item => item.InstallID == id && !item.IsDeleted); 
            }
            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.ynPlatform.IsNotBlank())
            {
                query = query.Where(x => x.YNPlatform.Contains(filters.ynPlatform));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            if (filters.upperPlatform != null)
            {
                query = query.Where(x => x.UpdateTime >= filters.upperPlatform);
            }
            if (filters.upperPlatform_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.upperPlatform_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                query = query.Where(x => x.UpdateTime <= end);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new CKSIMInfoDto
                {
                    InstallID = x.InstallID,
                    CarNum = x.CarNum,
                    EquipmentID = x.EquipmentID,
                    SimNumber = x.SimNumber,
                    ContractNo = x.ContractNo,
                    CertificateNo = x.CertificateNo,
                    SecondCarNum = x.SecondCarNum,
                    SelfNumbering = x.SelfNumbering,
                    OilNeedle = x.OilNeedle,
                    JFRemarks = x.JFRemarks,
                    XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                    JSYNComplete = x.JSYNComplete,
                    XTYNExamine = x.XTYNExamine,
                    XMPerson = x.XMPerson,
                    TechnicalService = x.TechnicalService,
                    XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                    XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                    JFCompleteTime = x.JFCompleteTime,
                    YNPlatform = x.YNPlatform,
                    FrameNumber = x.FrameNumber,
                    ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                    UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                    PtCompleteTimestring = x.PtCompleteTime != null ? Convert.ToDateTime(x.PtCompleteTime).ToString("yyyy-MM-dd") : "",
                    XTReviewTime = x.XTReviewTime,
                    UpperPlatform = x.UpperPlatform,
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
                    .Select(x => new CKSIMInfoDto
                    {
                        InstallID = x.InstallID,
                        CarNum = x.CarNum,
                        EquipmentID = x.EquipmentID,
                        SimNumber = x.SimNumber,
                        ContractNo = x.ContractNo,
                        CertificateNo = x.CertificateNo,
                        SecondCarNum = x.SecondCarNum,
                        SelfNumbering = x.SelfNumbering,
                        OilNeedle = x.OilNeedle,
                        JFRemarks = x.JFRemarks,
                        XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                        JSYNComplete = x.JSYNComplete,
                        XTYNExamine = x.XTYNExamine,
                        XMPerson = x.XMPerson,
                        TechnicalService = x.TechnicalService,
                        XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                        XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                        JFCompleteTime = x.JFCompleteTime,
                        ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                        UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                        PtCompleteTimestring = x.PtCompleteTime != null ? Convert.ToDateTime(x.PtCompleteTime).ToString("yyyy-MM-dd") : "",
                        YNPlatform = x.YNPlatform,
                        FrameNumber = x.FrameNumber,
                        XTReviewTime = x.XTReviewTime,
                        UpperPlatform = x.UpperPlatform,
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
                    .Select(x => new CKSIMInfoDto
                    {
                        InstallID = x.InstallID,
                        CarNum = x.CarNum,
                        EquipmentID = x.EquipmentID,
                        SimNumber = x.SimNumber,
                        ContractNo = x.ContractNo,
                        CertificateNo = x.CertificateNo,
                        SecondCarNum = x.SecondCarNum,
                        SelfNumbering = x.SelfNumbering,
                        OilNeedle = x.OilNeedle,
                        JFRemarks = x.JFRemarks,
                        XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                        JSYNComplete = x.JSYNComplete,
                        XTYNExamine = x.XTYNExamine,
                        XMPerson = x.XMPerson,
                        TechnicalService = x.TechnicalService,
                        XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                        XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                        JFCompleteTime = x.JFCompleteTime,
                        ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                        UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                        PtCompleteTimestring = x.PtCompleteTime != null ? Convert.ToDateTime(x.PtCompleteTime).ToString("yyyy-MM-dd") : "",
                        YNPlatform = x.YNPlatform,
                        FrameNumber = x.FrameNumber,
                        XTReviewTime = x.XTReviewTime,
                        UpperPlatform = x.UpperPlatform,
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
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallCKSIMInfoDto>> SearchAsync_car(CKSIMInfoFilters filters)
        {
            //List<InstallCKSIMInfoDto> queryProcessed = null; //获取已处理数据

            IEnumerable<InstallCKSIMInfoDto> queryProcessed = null; //获取已处理数据

            var installList = await _context.Install.Where(x => !x.IsDeleted && x.OnThePlatform == "是").ToListAsync();
            var cksimnfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.XTYNExamine == "已审核" && x.CarInfoISComplete == true).ToListAsync();

            var query = from i in installList
                        join c in cksimnfoList on i.Id equals c.InstallID
                        select new InstallCKSIMInfoDto
                        {
                            Id = c.Id,
                            YNPlatform = c.YNPlatform,
                            CarNum = c.CarNum,
                            SimNumber = c.SimNumber,
                            EquipmentID = c.EquipmentID,
                            FrameNumber = c.FrameNumber,
                            Bussiness = i.Bussiness,
                            Costomerunit = i.Costomerunit,
                            NewAndOldCostomer = i.NewAndOldCostomer,
                            JoinAccount = i.NewAndOldCostomer == "老客户" ? i.JoinAccount : i.NewAccount,
                            PlatformName = i.PlatformName == null ? "" : i.PlatformName.Replace(",", "\r\n"),
                            PlatformRequirement = i.PlatformRequirement,
                            CKPTRemarks = c.CKPTRemarks,
                            PtCompleteTime = c.PtCompleteTime,
                            ShCompleteTime = c.ShCompleteTime,
                            PtCompleteTimestring = c.PtCompleteTime != null ? Convert.ToDateTime(c.PtCompleteTime).ToString("yyyy-MM-dd") : "",
                            ShCompleteTimestring = c.ShCompleteTime != null ? Convert.ToDateTime(c.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                            InstallID = c.InstallID,
                            YNPlatformNameHY = c.YNPlatformNameHY, //是否上货运
                            ZLSFBQ = c.ZLSFBQ
                        };

            if (string.IsNullOrEmpty(filters.Treatment)) //如果为空，默认显示未处理数据
                filters.Treatment = "未处理";

            if (filters.Treatment == "已处理" || filters.Treatment == "未处理")
            {
                queryProcessed = query.Where(x => x.YNPlatformNameHY == true && x.YNPlatform == "是" && x.PlatformName.Contains("货运平台"));

                if (filters.Treatment == "已处理")
                    query = queryProcessed;
                else if (filters.Treatment == "未处理")
                {
                    query = query.Except(queryProcessed, new InstallCKSIMInfoDtoComparer()); //获取queryAll和queryProcessed的差集，即queryAll中存在，queryProcessed中不存在
                }
            }

            var queryList = query.ToList();

            if (filters.equipmentID.IsNotBlank())
            {
                queryList = queryList.Where(x => x.EquipmentID != null && x.EquipmentID.Contains(filters.equipmentID)).ToList();
            }
            if (filters.frameNumber.IsNotBlank())
            {
                queryList = queryList.Where(x => x.FrameNumber != null && x.FrameNumber.Contains(filters.frameNumber)).ToList();
            }
            if (filters.carNum.IsNotBlank())
            {
                queryList = queryList.Where(x => x.CarNum != null && x.CarNum.Contains(filters.carNum)).ToList();
            }
            if (filters.ynPlatform.IsNotBlank())
            {
                queryList = queryList.Where(x => x.YNPlatform == filters.ynPlatform).ToList();
            }
            if (filters.YNPlatformNameHYText.IsNotBlank())
            {
                if (filters.YNPlatformNameHYText == "0")
                    queryList = queryList.Where(x => !x.YNPlatformNameHY).ToList();
                else
                    queryList = queryList.Where(x => x.YNPlatformNameHY).ToList();
            }
            if (filters.shCompleteTime != null)
            {
                queryList = queryList.Where(x => x.ShCompleteTime >= filters.shCompleteTime).ToList();
            }
            if (filters.shCompleteTime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.shCompleteTime_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                queryList = queryList.Where(x => x.ShCompleteTime <= end).ToList();
            }
            if (filters.ptCompleteTime != null)
            {
                queryList = queryList.Where(x => x.PtCompleteTime >= filters.ptCompleteTime).ToList();
            }
            if (filters.ptCompleteTime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.ptCompleteTime_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                queryList = queryList.Where(x => x.PtCompleteTime <= end).ToList();
            }

            if (filters.bussiness.IsNotBlank())
            {
                queryList = queryList.Where(x => x.Bussiness.Contains(filters.bussiness)).ToList();
            }

            if (filters.costomerunit.IsNotBlank())
            {
                queryList = queryList.Where(x => x.Costomerunit.Contains(filters.costomerunit)).ToList();
            }

            if (filters.platform.IsNotBlank())
            {
                queryList = queryList.Where(x => x.PlatformName.Contains(filters.platform)).ToList();
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = queryList.OrderByDescending(x => x.CreateDateTime).ToList();
            }
            else
            {
                if (filters.sidx == "ynPlatform")
                    filters.sidx = "yNPlatform";
                else if (filters.sidx == "ynPlatformNameHY")
                    filters.sidx = "yNPlatformNameHY";
                else if (filters.sidx == "ckptRemarks")
                    filters.sidx = "cKPTRemarks";

                if (filters.sord.Equals("asc"))
                {
                    queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }

            return new PagedResult<InstallCKSIMInfoDto>
            {
                rows = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallCKSIMInfoDto>> SearchAsyncKB(CKSIMInfoFilters filters)
        {
            var query = await _context.CKSIMInfo.Where(item => !item.IsDeleted).ToListAsync();

            if (filters.YNPlatformNameHYText == "未上货运")
            {
                query = query.Where(x => x.YNPlatformNameHY == false).ToList();
            }

            if (filters.equipmentID.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentID.Contains(filters.equipmentID)).ToList();
            }
            if (filters.frameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.frameNumber)).ToList();
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum)).ToList();
            }
            if (filters.ynPlatform.IsNotBlank())
            {
                query = query.Where(x => x.YNPlatform.Contains(filters.ynPlatform)).ToList();
            }

            if (filters.shCompleteTime != null)
            {
                query = query.Where(x => x.ShCompleteTime >= filters.shCompleteTime).ToList();
            }
            if (filters.shCompleteTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.shCompleteTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.ShCompleteTime <= aa).ToList();
            }
            if (filters.ptCompleteTime != null)
            {
                query = query.Where(x => x.PtCompleteTime >= filters.ptCompleteTime).ToList();
            }
            if (filters.ptCompleteTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ptCompleteTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.PtCompleteTime <= aa).ToList();
            }
            var queryArr = query.Select(x => x.InstallID).ToArray();
            List<InstallEntity> installList = null;
            if (null != queryArr && !queryArr.Any(x => string.IsNullOrEmpty(x)))
                installList = await _context.Install.Where(item => !item.IsDeleted && queryArr.Contains(item.Id) && item.OnThePlatform == "是").ToListAsync();

            List<InstallCKSIMInfoDto> list = new List<InstallCKSIMInfoDto>();
            foreach (var plannameentity in query)
            {
                if (null != installList && installList.Count > 0)
                {
                    if (filters.bussiness.IsNotBlank())
                    {
                        if (filters.costomerunit.IsNotBlank())
                        {
                            if (filters.platform.IsNotBlank())
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();
                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Bussiness.Contains(filters.bussiness) && item.Costomerunit.Contains(filters.costomerunit) && item.PlatformName.Contains(filters.platform)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }

                                    //d.PlatformName = entiy.PlatformName;
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}
                                    d.ZLSFBQ = plannameentity.ZLSFBQ;

                                    list.Add(d);
                                }
                            }
                            else
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Bussiness.Contains(filters.bussiness) && item.Costomerunit.Contains(filters.costomerunit)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}
                                    d.ZLSFBQ = plannameentity.ZLSFBQ;
                                    list.Add(d);
                                }

                            }
                        }
                        else
                        {
                            if (filters.platform.IsNotBlank())
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Bussiness.Contains(filters.bussiness) && item.PlatformName.Contains(filters.platform)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                    d.ZLSFBQ = plannameentity.ZLSFBQ;
                                    //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                    //{
                                    //    d.ZLSFBQ = true;
                                    //}
                                    //else
                                    //{
                                    //    d.ZLSFBQ = false;
                                    //}

                                    list.Add(d);
                                }
                            }
                            else
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Bussiness.Contains(filters.bussiness)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}

                                    d.ZLSFBQ = plannameentity.ZLSFBQ;

                                    list.Add(d);
                                }

                            }
                        }

                    }
                    else
                    {
                        if (filters.costomerunit.IsNotBlank())
                        {
                            if (filters.platform.IsNotBlank())
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Costomerunit.Contains(filters.costomerunit) && item.PlatformName.Contains(filters.platform)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}
                                    d.ZLSFBQ = plannameentity.ZLSFBQ;

                                    list.Add(d);
                                }
                            }
                            else
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.Costomerunit.Contains(filters.costomerunit)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}

                                    d.ZLSFBQ = plannameentity.ZLSFBQ;

                                    list.Add(d);
                                }

                            }

                        }
                        else
                        {
                            if (filters.platform.IsNotBlank())
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID && item.PlatformName.Contains(filters.platform)).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}


                                    d.ZLSFBQ = plannameentity.ZLSFBQ;
                                    list.Add(d);
                                }
                            }
                            else
                            {
                                InstallCKSIMInfoDto d = new InstallCKSIMInfoDto();

                                var entiy = installList.Where(item => item.Id == plannameentity.InstallID).FirstOrDefault();
                                if (entiy != null)
                                {
                                    d.Id = plannameentity.Id;
                                    d.YNPlatform = plannameentity.YNPlatform;
                                    d.CarNum = plannameentity.CarNum;
                                    d.SimNumber = plannameentity.SimNumber;
                                    d.EquipmentID = plannameentity.EquipmentID;
                                    d.FrameNumber = plannameentity.FrameNumber;
                                    d.Bussiness = entiy.Bussiness;
                                    d.Costomerunit = entiy.Costomerunit;
                                    d.NewAndOldCostomer = entiy.NewAndOldCostomer;
                                    d.JoinAccount = entiy.NewAndOldCostomer == "老客户" ? entiy.JoinAccount : entiy.NewAccount;
                                    if (entiy.PlatformName != null)
                                    {
                                        var platformName = "";
                                        string[] strArr = entiy.PlatformName.Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            platformName = strArr[i];


                                            d.PlatformName = d.PlatformName + platformName + "\r\n";
                                        }

                                    }
                                    d.PlatformRequirement = entiy.PlatformRequirement;
                                    d.CKPTRemarks = plannameentity.CKPTRemarks;
                                    d.PtCompleteTimestring = plannameentity.PtCompleteTime != null ? Convert.ToDateTime(plannameentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.ShCompleteTimestring = plannameentity.ShCompleteTime != null ? Convert.ToDateTime(plannameentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
                                    d.InstallID = plannameentity.InstallID;
                                    d.YNPlatformNameHY = Convert.ToBoolean(plannameentity.YNPlatformNameHY);//是否上货运
                                                                                                            //货运资料是否齐全
                                                                                                            //if (entiy.OnThePlatform == "是" && plannameentity.CarInfoISComplete == true)
                                                                                                            //{
                                                                                                            //    d.ZLSFBQ = true;
                                                                                                            //}
                                                                                                            //else {
                                                                                                            //    d.ZLSFBQ = false;
                                                                                                            //}

                                    d.ZLSFBQ = plannameentity.ZLSFBQ;

                                    list.Add(d);
                                }

                            }

                        }
                    }
                }
            }

            PagedResult<InstallCKSIMInfoDto> pList = new PagedResult<InstallCKSIMInfoDto>();
            pList.rows = list.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = list.Count;
            return pList;
        }


        /// <summary>
        /// 更新车辆形式
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsynccar(InstallCKSIMInfoDto dto)
        {
            var result = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.CKSIMInfo.FirstOrDefault(u => u.Id == dto.Id);
                entity.CarNum = dto.CarNum;
                entity.EquipmentID = dto.EquipmentID;
                entity.SimNumber = dto.SimNumber;
                entity.FrameNumber = dto.FrameNumber;
                entity.SelfNumbering = dto.SelfNumbering;
                entity.SecondCarNum = dto.SecondCarNum;
                entity.YNPlatform = dto.YNPlatform;//是否上平台
                entity.PtOperator = dto.PtOperator;
                entity.PtCompleteTime = DateTime.Now;
                entity.UpperPlatform = DateTime.Now;
                entity.YNPlatformNameHY = dto.YNPlatformNameHY;//是否上货运
                entity.OwnerPhone = dto.OwnerPhone;
                entity.Enclosure = dto.Enclosure;
                if (dto.CKPTRemarks != null)
                {
                    if (entity.CKPTRemarks != null)
                    {
                        entity.CKPTRemarks = entity.CKPTRemarks + dto.CKPTRemarks + DateTime.Now + "\r\n";
                    }
                    else
                    {
                        entity.CKPTRemarks = dto.CKPTRemarks + DateTime.Now + "\r\n";
                    }

                }
                var installentity = _context.Install.FirstOrDefault(u => u.Id == entity.InstallID);
                if (installentity != null)
                {

                    //if (dto.PTRemarks != null)
                    //{
                    //    if (installentity.PTRemarks != null)
                    //    {
                    //        installentity.PTRemarks = installentity.PTRemarks + "\r\n" + dto.PTRemarks + "-" + dto.PtOperator + "-" + DateTime.Now;
                    //    }
                    //    else
                    //    {
                    //        installentity.PTRemarks = dto.PTRemarks + "-" + dto.PtOperator + "-" + DateTime.Now;
                    //    }
                    //}

                    if (installentity.PtStartTime == null)
                    {
                        installentity.PtStartTime = DateTime.Now;
                    }
                    //var entitys = _context.CKSIMInfo.Where(u => u.InstallID == installentity.Id);
                    //int i = 0;
                    //foreach (var cksiminfo in entitys)
                    //{
                    //    if (cksiminfo.YNPlatform != "否")
                    //    {
                    //        i++;
                    //    }

                    //}
                    //if (i == 0)
                    //{
                    //    installentity.OnThePlatform = "未处理";
                    //}
                    //else if (i > 0 && i < entitys.Count())
                    //{
                    //    installentity.OnThePlatform = "处理部分";
                    //}
                    //else
                    //{
                    //    installentity.OnThePlatform = "已处理";
                    //}


                }

                //同步更新基础资料数据
                var basicInformationEntity = await _context.BasicInformation.FirstOrDefaultAsync(u => !u.IsDeleted && u.CKSIMInfoId == dto.Id);
                if (basicInformationEntity != null)
                {
                    basicInformationEntity.CarNum = dto.CarNum;
                    basicInformationEntity.TerminalID = dto.EquipmentID;
                    basicInformationEntity.SimID = dto.SimNumber;
                    basicInformationEntity.FrameNumber = dto.FrameNumber;
                    basicInformationEntity.SecondCarNum = dto.SecondCarNum;
                    basicInformationEntity.SelfMadeNumber = dto.SelfNumbering;
                }

                result = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return result;
        }

        /// <summary>
        /// 根据主键查询模型更新车辆形式
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallCKSIMInfoDto> FindAsynccar(string id)
        {
            var entity = _context.CKSIMInfo.FirstOrDefault(u => u.Id == id);
            InstallCKSIMInfoDto dto = new InstallCKSIMInfoDto();
            dto.CarNum = entity.CarNum;
            dto.EquipmentID = entity.EquipmentID;
            dto.SimNumber = entity.SimNumber;
            dto.FrameNumber = entity.FrameNumber;
            dto.SelfNumbering = entity.SelfNumbering;
            dto.SecondCarNum = entity.SecondCarNum;
            dto.YNPlatform = entity.YNPlatform;
            dto.PtOperator = entity.PtOperator;
            dto.PtCompleteTime = entity.PtCompleteTime;
            dto.UpperPlatform = entity.UpperPlatform;
            dto.Enclosure = entity.Enclosure;
            dto.OwnerPhone = entity.OwnerPhone;
            dto.EquipmentModel = entity.EquipmentModel;
            //dto.CKPTRemarks = entity.CKPTRemarks;
            dto.YNPlatformNameHY = Convert.ToBoolean(entity.YNPlatformNameHY);//是否上货运平台
            dto.CarInfoISComplete = Convert.ToBoolean(entity.CarInfoISComplete);//是否上货运平台
            var installentity = _context.Install.FirstOrDefault(u => u.Id == entity.InstallID);
            if (installentity != null)
            {
                dto.Bussiness = installentity.Bussiness;
                dto.Costomerunit = installentity.Costomerunit;
                dto.CostomerName = installentity.CostomerName;
                dto.ContactTel = installentity.ContactTel;
                dto.VehicleOwnerTel = installentity.VehicleOwnerTel;
                dto.InstallArea = installentity.InstallArea;
                dto.NewAndOldCostomer = installentity.NewAndOldCostomer;
                dto.NewAccount = installentity.NewAccount;
                dto.JoinAccount = installentity.JoinAccount;
                dto.SubjectionMotorcade = installentity.SubjectionMotorcade;
                dto.VehicleContact = installentity.VehicleContact;
                dto.PlatformName = installentity.PlatformName;
                dto.PlatformRequirement = installentity.PlatformRequirement;
                //dto.YNPlatformNameHY = Convert.ToBoolean(installentity.YNPlatformNameHY);//是否上货运平台

            }

            return dto;
        }
    }
}
