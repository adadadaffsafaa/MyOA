using AutoMapper;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using Microsoft.AspNetCore.Http;
using System.Data;
using Jcts.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.Enums;

namespace JC.Core.Services.AppServices.CKSIMInfo
{
    public class CKSIMInfoService : ICKSIMInfoService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CKSIMInfoService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="CKSIMInfo"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(CKSIMInfoAddDto cksiminfo)
        {
            cksiminfo.CarNum = cksiminfo.CarNum?.Trim();
            cksiminfo.EquipmentID = cksiminfo.EquipmentID?.Trim();

            var entity = _mapper.Map<CKSIMInfoAddDto, CKSIMInfoEntity>(cksiminfo);
            entity.Init();
            entity.JSYNComplete = "未结单";
            entity.JFSFWCAZ = "未完成";
            entity.XTYNDistributeLeaflets = "否";
            entity.YNPlatform = "否";
            entity.XTYNExamine = "未审核";
            entity.CkCompleteTime = DateTime.Now;
            //数据来源：PC端
            entity.DataSource = DataSourceType.PC;
            _context.CKSIMInfo.Add(entity);
            var count = await _context.SaveChangesAsync();


            if (count > 0)
            {
                var parts_entity = _context.parts.Where(u => !u.IsDeleted && u.InstallID == entity.InstallID && u.PartsType == "设备");
                var installentity = _context.Install.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.InstallID);
                var cksimnfoentity = _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == entity.InstallID);
                int parts_partsnum = 0;
                if (parts_entity.Count() > 0)
                {
                    foreach (var entitys in parts_entity)
                    {
                        parts_partsnum += Convert.ToInt32(entitys.PartsNum);
                    }
                    if (parts_partsnum > 0 && parts_partsnum > cksimnfoentity.Count())
                    {
                        installentity.IsStock = "未备齐";
                        _context.SaveChangesAsync();
                    }
                    else if (parts_partsnum < cksimnfoentity.Count() || parts_partsnum == cksimnfoentity.Count())
                    {
                        installentity.IsStock = "已备齐";
                        _context.SaveChangesAsync();
                    }

                }

            }

            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //判断数量是否为异常
            var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == entity.InstallID);//查出主表计划数量
            //算出设备数量
            if (InstallData.EquipmentNumber != null)
            {
                if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                }
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();
            if (CKSimCarCount > InstallSBNumber)
            {
                InstallData.NumberYNAbnormal = "数量异常";
            }
            else
            {
                InstallData.NumberYNAbnormal = "数量正常";
            }
            #endregion



            return count > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CKSIMInfoUpdateDto dto)
        {
            var entity = _context.CKSIMInfo.FirstOrDefault(u => u.Id == dto.Id);

            entity.InstallID = dto.InstallID;
            entity.CarNum = dto.CarNum?.Trim();
            entity.EquipmentID = dto.EquipmentID?.Trim();
            entity.SimNumber = dto.SimNumber;
            entity.ContractNo = dto.ContractNo;
            entity.CertificateNo = dto.CertificateNo;
            //entity.SecondCarNum = dto.SecondCarNum;
            //entity.SelfNumbering = dto.SelfNumbering;
            //entity.OilNeedle = dto.OilNeedle;
            //entity.JFRemarks = dto.JFRemarks;
            //entity.XTYNDistributeLeaflets = dto.XTYNDistributeLeaflets;
            //entity.JSYNComplete = dto.JSYNComplete;
            //entity.XTYNExamine = dto.XTYNExamine;
            //entity.XMPerson = dto.XMPerson;
            //entity.TechnicalService = dto.TechnicalService;
            //entity.XTDistributeLeafletsTime = dto.XTDistributeLeafletsTime;
            //entity.JFCompleteTime = dto.JFCompleteTime;
            //entity.YNPlatform = dto.YNPlatform;
            //entity.FrameNumber = dto.FrameNumber;
            //entity.XTReviewTime = dto.XTReviewTime;
            //entity.UpperPlatform = dto.UpperPlatform;
            //entity.CreateDateTime = dto.CreateDateTime;
            //entity.Creator = dto.Creator;
            //entity.Updater = dto.Updater;
            //entity.UpdateTime = dto.UpdateTime;
            //entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CKSIMInfoDto> FindAsync(string id)
        {
            var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CKSIMInfoEntity, CKSIMInfoDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var count = 0;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.CKSIMInfo.Where(item => ids.Contains(item.Id));
                entities.ForEach(item => item.IsDeleted = true);

                if (entities.Count() > 0)
                {
                    var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.InstallId == entities.FirstOrDefault().InstallID && ids.Contains(x.CKSIMInfoId)).ToListAsync();
                    basicInformationList.ForEach(item => item.IsDeleted = true);
                    if (basicInformationList.Count > 0)
                    {
                        var basicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();
                        var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();
                        installAccountList.ForEach(item => item.IsDeleted = true);
                    }

                    var parts_entity = _context.parts.Where(u => !u.IsDeleted && u.InstallID == entities.FirstOrDefault().InstallID && u.PartsType == "设备");
                    var cksimnfoentity = _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == entities.FirstOrDefault().InstallID);
                    var installentity = _context.Install.FirstOrDefault(u => !u.IsDeleted && u.Id == entities.FirstOrDefault().InstallID);
                    int parts_partsnum = 0;
                    if (parts_entity.Count() > 0)
                    {
                        foreach (var entity in parts_entity)
                        {
                            parts_partsnum += Convert.ToInt32(entity.PartsNum);
                        }
                        if (parts_partsnum > 0 && parts_partsnum > cksimnfoentity.Count())
                        {
                            installentity.IsStock = "未备齐";
                        }
                        else if (parts_partsnum < cksimnfoentity.Count() || parts_partsnum == cksimnfoentity.Count())
                        {
                            installentity.IsStock = "已备齐";
                        }

                    }

                }
                count = await _context.SaveChangesAsync();
                transaction.Commit();
            }
            return count > 0;
        }



        /// <summary>
        /// 更新：(批量处理)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> DistributeLeaflets(CKSIMInfoUpdateDto dto)
        {
            //获取当前操作人（当前登录用户）
            //var UserID = dto.UserID;
            //var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);

            //根据逗号分隔字符串,判断是更新单个还是多个
            if (dto.Id.IndexOf(',') != -1)
            {
                //根据逗号分隔字符串
                List<String> strArr = dto.Id.Split(',').ToList();
                //循环遍历根据id查询                                           
                foreach (var item in strArr)
                {
                    var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == item);
                    var entity_Install = await _context.Install.FirstOrDefaultAsync(u => u.Id == entity.InstallID);
                    entity.XMPerson = dto.XMPerson;
                    entity.TechnicalServiceID = dto.TechnicalServiceID;//技服id
                    entity.TechnicalService = dto.TechnicalService;//技服名称
                    entity.installLevelRegion = dto.installLevelRegion;
                    entity.installLevel = dto.installLevel;
                    entity.InstallAddress = dto.InstallAddress;
                    entity.installTime = dto.installTime;
                    entity.VehicleUserPhone = dto.VehicleUserPhone;
                    entity.XTDistributeLeafletsTime = DateTime.Now;
                    entity.JFSFWCAZ = "未完成";
                    entity.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;
                    if (entity.XMPerson != null)
                        entity.PdCoordinate = dto.PdCoordinate;
                    if (entity.XMPerson != null)
                    {
                        entity.XTYNDistributeLeaflets = "是";
                    }
                    else
                    {
                        entity.XTYNDistributeLeaflets = "否";
                    }

                    if (entity_Install != null)
                    {
                        if (entity_Install.StartInstallationTime == null)
                        {
                            entity_Install.StartInstallationTime = DateTime.Now;
                        }
                        else
                        {
                            if (entity_Install.StartInstallationTime > dto.installTime)
                            {
                                entity_Install.StartInstallationTime = dto.installTime;
                            }
                        }

                        entity_Install.IsdistributeLeaflets = "是";

                    }




                }
            }
            else
            {
                var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == dto.Id);
                var entity_Install = await _context.Install.FirstOrDefaultAsync(u => u.Id == entity.InstallID);
                entity.XMPerson = dto.XMPerson;
                entity.TechnicalServiceID = dto.TechnicalServiceID;
                entity.TechnicalService = dto.TechnicalService;//技服名称
                entity.installLevelRegion = dto.installLevelRegion;
                entity.installLevel = dto.installLevel;
                entity.InstallAddress = dto.InstallAddress;
                entity.installTime = dto.installTime;
                entity.VehicleUserPhone = dto.VehicleUserPhone;
                entity.XTDistributeLeafletsTime = DateTime.Now;
                entity.PdCoordinate = dto.PdCoordinate;
                entity.JFSFWCAZ = "未完成";
                entity.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;
                if (entity.XMPerson != null)
                {
                    entity.XTYNDistributeLeaflets = "是";
                }
                else
                {
                    entity.XTYNDistributeLeaflets = "否";
                }
                if (entity_Install != null)
                {
                    if (entity_Install.StartInstallationTime == null)
                    {
                        entity_Install.StartInstallationTime = DateTime.Now;
                    }
                    else
                    {
                        if (entity_Install.StartInstallationTime > dto.installTime)
                        {
                            entity_Install.StartInstallationTime = dto.installTime;
                        }
                    }
                    entity_Install.IsdistributeLeaflets = "是";
                }
            }

            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CKSIMInfoDto>> SearchAsync(CKSIMInfoFilters filters, string id)
        {
            if (filters == null)
                return new PagedResult<CKSIMInfoDto>(1, 0);
            var query = _context.CKSIMInfo.Where(item => !item.IsDeleted);
            if (id != null)
            { 
                query = _context.CKSIMInfo.Where(item => item.InstallID == id && !item.IsDeleted); 
            }
            if (filters.vehicleOwnerTel.IsNotBlank())
            {
                query = query.Where(x => x.VehicleUserPhone.Contains(filters.vehicleOwnerTel));
            }
            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.xtynDistributeLeaflets.IsNotBlank())
            {
                query = query.Where(x => x.XTYNDistributeLeaflets.Contains(filters.xtynDistributeLeaflets));
            }
            if (filters.jsynComplete.IsNotBlank())
            {
                query = query.Where(x => x.JSYNComplete.Contains(filters.jsynComplete));
            }
            if (filters.xtynExamine.IsNotBlank())
            {
                query = query.Where(x => x.XTYNExamine.Contains(filters.xtynExamine));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentID.Contains(filters.equipmentID));
            }
            if (filters.workMan.IsNotBlank())
            {
                var type_Users = await _context.Users.FirstOrDefaultAsync(m => m.Id == filters.workMan);
                query = query.Where(x => x.XMPerson.Contains(type_Users.RealName) || x.TechnicalService.Contains(type_Users.RealName) || x.InstallersPeople.Contains(type_Users.RealName));
            }
            if (filters.installTime != null)
            {

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) >= filters.startInstallationTime);
                query = query.Where(x => x.installTime >= filters.installTime);
            }
            if (filters.installTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.installTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) <= aa);
                query = query.Where(x => x.installTime <= aa);
            }
            if (filters.jfCompleteTime != null)
            {
                query = query.Where(x => x.JFCompleteTime >= filters.jfCompleteTime);
            }
            if (filters.jfCompleteTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.jfCompleteTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.JFCompleteTime <= aa);
            }
            if (filters.shCompleteTime != null)
            {

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) >= filters.startInstallationTime);
                query = query.Where(x => x.ShCompleteTime >= filters.shCompleteTime);
            }
            if (filters.shCompleteTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.shCompleteTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) <= aa);
                query = query.Where(x => x.ShCompleteTime <= aa);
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
                    installLevel = x.installLevel,
                    InstallersPeople = x.InstallersPeople,
                    XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                    JSYNComplete = x.JSYNComplete,
                    XTYNExamine = x.XTYNExamine,
                    XMPerson = x.XMPerson,
                    TechnicalService = x.TechnicalService,
                    XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                    XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                    JFCompleteTime = x.JFCompleteTime,
                    JFCompleteTimestring = x.JFCompleteTime != null ? Convert.ToDateTime(x.JFCompleteTime).ToString("yyyy-MM-dd") : "",
                    YNPlatform = x.YNPlatform,//是否上平台
                    FrameNumber = x.FrameNumber,
                    AbnormalRegister = x.AbnormalRegister,
                    XTReviewTime = x.XTReviewTime,
                    UpperPlatform = x.UpperPlatform,
                    JFSFWCAZ = x.JFSFWCAZ,
                    XTReviewTimestring = x.XTReviewTime != null ? Convert.ToDateTime(x.XTReviewTime).ToString("yyyy-MM-dd") : "",
                    UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                    ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                    installTimestring = x.installTime != null ? Convert.ToDateTime(x.installTime).ToString("yyyy-MM-dd") : "",
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted,
                    Enclosure = x.Enclosure,//附件
                    ZLSFBQ = x.ZLSFBQ,//货运资料是否备齐
                    CarInfoISComplete = x.CarInfoISComplete,//车辆资料是否齐全
                    YNPlatformNameHY = x.YNPlatformNameHY,//是否上货运
                    YNPlatformNameHYText = x.YNPlatformNameHY,//是否上货运文本
                    UsedCar = x.UsedCar,//旧车牌
                    OwnerPhone = x.OwnerPhone,//车主实名认证电话
                    vehicleUserPhone = x.VehicleUserPhone,//安装联系电话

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
                        AbnormalRegister = x.AbnormalRegister,
                        installLevel = x.installLevel,
                        InstallersPeople = x.InstallersPeople,
                        XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                        JSYNComplete = x.JSYNComplete,
                        JFCompleteTimestring = x.JFCompleteTime != null ? Convert.ToDateTime(x.JFCompleteTime).ToString("yyyy-MM-dd") : "",
                        XTYNExamine = x.XTYNExamine,
                        XMPerson = x.XMPerson,
                        TechnicalService = x.TechnicalService,
                        XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                        XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                        JFCompleteTime = x.JFCompleteTime,
                        YNPlatform = x.YNPlatform,//是否上平台
                        FrameNumber = x.FrameNumber,
                        XTReviewTime = x.XTReviewTime,
                        UpperPlatform = x.UpperPlatform,
                        JFSFWCAZ = x.JFSFWCAZ,
                        ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                        XTReviewTimestring = x.XTReviewTime != null ? Convert.ToDateTime(x.XTReviewTime).ToString("yyyy-MM-dd") : "",
                        UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                        installTimestring = x.installTime != null ? Convert.ToDateTime(x.installTime).ToString("yyyy-MM-dd") : "",
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted,
                        Enclosure = x.Enclosure,//附件
                        ZLSFBQ = x.ZLSFBQ,//货运资料是否备齐
                        CarInfoISComplete = x.CarInfoISComplete,//车辆资料是否齐全
                        YNPlatformNameHY = x.YNPlatformNameHY,//是否上货运
                        YNPlatformNameHYText = x.YNPlatformNameHY,//是否上货运文本
                        UsedCar = x.UsedCar,//旧车牌
                        OwnerPhone = x.OwnerPhone,//车主实名认证电话
                        vehicleUserPhone = x.VehicleUserPhone,//安装联系电话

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
                        installLevel = x.installLevel,
                        InstallersPeople = x.InstallersPeople,
                        JFRemarks = x.JFRemarks,
                        AbnormalRegister = x.AbnormalRegister,
                        XTYNDistributeLeaflets = x.XTYNDistributeLeaflets,
                        JSYNComplete = x.JSYNComplete,
                        JFCompleteTimestring = x.JFCompleteTime != null ? Convert.ToDateTime(x.JFCompleteTime).ToString("yyyy-MM-dd") : "",
                        XTYNExamine = x.XTYNExamine,
                        XMPerson = x.XMPerson,
                        TechnicalService = x.TechnicalService,
                        XTDistributeLeafletsTime = x.XTDistributeLeafletsTime,
                        XTDistributeLeafletsTimestring = x.XTDistributeLeafletsTime != null ? Convert.ToDateTime(x.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "",
                        JFCompleteTime = x.JFCompleteTime,
                        YNPlatform = x.YNPlatform,//是否上平台
                        FrameNumber = x.FrameNumber,
                        XTReviewTime = x.XTReviewTime,
                        UpperPlatform = x.UpperPlatform,
                        JFSFWCAZ = x.JFSFWCAZ,
                        ShCompleteTimestring = x.ShCompleteTime != null ? Convert.ToDateTime(x.ShCompleteTime).ToString("yyyy-MM-dd") : "",
                        XTReviewTimestring = x.XTReviewTime != null ? Convert.ToDateTime(x.XTReviewTime).ToString("yyyy-MM-dd") : "",
                        UpperPlatformstring = x.UpperPlatform != null ? Convert.ToDateTime(x.UpperPlatform).ToString("yyyy-MM-dd") : "",
                        installTimestring = x.installTime != null ? Convert.ToDateTime(x.installTime).ToString("yyyy-MM-dd") : "",
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted,
                        Enclosure = x.Enclosure,//附件
                        ZLSFBQ = x.ZLSFBQ,//货运资料是否备齐
                        CarInfoISComplete = x.CarInfoISComplete,//车辆资料是否齐全
                        YNPlatformNameHY = x.YNPlatformNameHY,//是否上货运
                        YNPlatformNameHYText = x.YNPlatformNameHY,//是否上货运文本
                        UsedCar = x.UsedCar,//旧车牌
                        OwnerPhone = x.OwnerPhone,//车主实名认证电话
                        vehicleUserPhone = x.VehicleUserPhone,//安装联系电话

                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


        /// <summary>
        /// 校验导入的ID是否已存在于basicinformation的TerminalID，以及Excel表格本身是否有重复的ID
        /// </summary>
        /// <param name="files"></param>
        /// <returns>返回校验结果</returns>
        public async Task<CheckUploadFilesResult> CheckUploadFiles(IFormFile files)
        {
            var result = new CheckUploadFilesResult();
            try
            {
                var formFile = files;
                if (formFile.Length > 0)
                {
                    string column = "车牌/佳创号(必填),ID(必填),SIM,合同号,证明编号";
                    DataTable data = ExcelHelper.ExcelToDataTable(formFile.FileName, "ID-SIM等资料表", true, formFile.OpenReadStream());
                    
                    // 验证列表字段
                    bool flag = ExcelHelper.ContainAllColumns(data, column);
                    if (!flag)
                    {
                        result.Success = false;
                        result.ErrorMessage = "列表字段不符合，请核对ID-SIM等资料表列表字段";
                        return result;
                    }

                    // 收集所有ID
                    List<string> ids = new List<string>();
                    int sum = 0;
                    foreach (DataRow rows in data.Rows)
                    {
                        if (sum == 0)
                        {
                            sum++;
                            continue;
                        }
                        sum++;

                        string equipmentId = rows["ID(必填)"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(equipmentId))
                        {
                            ids.Add(equipmentId);
                        }
                    }

                    // 检查Excel表格本身是否有重复的ID
                    var duplicateIds = ids.GroupBy(x => x)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateIds.Any())
                    {
                        result.Success = false;
                        result.ErrorMessage = "导入失败，以下ID重复：" + string.Join("、", duplicateIds);
                        result.DuplicateIds = duplicateIds;
                        return result;
                    }

                    // 查询basicinformation表中已存在的TerminalID
                    if (ids.Any())
                    {
                        result.ExistingIds = await _context.BasicInformation
                                             .Where(x => !x.IsDeleted
                                                 && x.TerminalID.Length >= 12
                                                 && ids.Contains(x.TerminalID))
                                             .Select(x => x.TerminalID)
                                             .Distinct()
                                             .ToListAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = "文件校验错误：" + ex.Message;
                throw;
            }

            return result;
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <param name="id"></param>
        /// <param name="username"></param>
        /// <param name="importAll">是否导入全部（包含已存在的ID），true=导入全部，false=仅导入未存在的ID</param>
        /// <returns></returns>
        public async Task<string> UploadFiles(IFormFile files, string id, string username, bool importAll = false)
        {
            //导入数据总数
            int sum = 0;
            DataRow dr;
            long size = files.Length;
            //验证车辆信息表列表字段  间隔符用英文，
            string column = "车牌/佳创号(必填),ID(必填),SIM,合同号,证明编号";
            try
            {

                var formFile = files;
                if (formFile.Length > 0)
                {

                    List<CKSIMInfoEntity> CKSIMInfoEntitys = new List<CKSIMInfoEntity>();



                    DataTable data = ExcelHelper.ExcelToDataTable(formFile.FileName, "ID-SIM等资料表", true, formFile.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ContainAllColumns(data, column);
                    //列表字段不符合直接返回
                    if (!flag) return "列表字段不符合，请核对ID-SIM等资料表列表字段";

                    // 先收集所有ID，检查Excel表格本身是否有重复的ID
                    List<string> allIds = new List<string>();
                    int tempSum = 0;
                    foreach (DataRow tempRow in data.Rows)
                    {
                        if (tempSum == 0)
                        {
                            tempSum++;
                            continue;
                        }
                        tempSum++;
                        string equipmentId = tempRow["ID(必填)"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(equipmentId))
                        {
                            allIds.Add(equipmentId);
                        }
                    }

                    // 检查Excel表格本身是否有重复的ID
                    var duplicateIds = allIds.GroupBy(x => x)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateIds.Any())
                    {
                        return "导入失败，以下ID重复：" + string.Join("、", duplicateIds);
                    }

                    // 如果importAll为false，需要先校验并获取已存在的ID列表
                    List<string> existingIds = new List<string>();
                    if (!importAll)
                    {
                        // 查询basicinformation表中已存在的TerminalID
                        if (allIds.Any())
                        {
                            existingIds = await _context.BasicInformation
                                 .Where(x => !x.IsDeleted
                                            && x.TerminalID.Length >= 12
                                            && allIds.Contains(x.TerminalID))
                                .Select(x => x.TerminalID)
                                .Distinct()
                                .ToListAsync();
                        }
                    }

                    foreach (DataRow rows in data.Rows)
                    {
                        if (sum == 0)
                        {
                            sum++;
                            continue;
                        }
                        dr = rows;
                        sum++;

                        string equipmentId = rows["ID(必填)"]?.ToString()?.Trim();
                        
                        // 如果importAll为false，且当前ID已存在，则跳过
                        if (!importAll && !string.IsNullOrEmpty(equipmentId) && existingIds.Contains(equipmentId))
                        {
                            continue;
                        }

                        CKSIMInfoEntity sptCKSIMInfo = new CKSIMInfoEntity();


                        if (rows["车牌/佳创号(必填)"].ToString() == null || rows["车牌/佳创号(必填)"].ToString() == "")
                        {

                            return "车牌 / 佳创号为必填";
                        }
                        else
                        {
                            sptCKSIMInfo.CarNum = rows["车牌/佳创号(必填)"].ToString();
                        }
                        if (string.IsNullOrEmpty(equipmentId))
                        {

                            return "ID为必填";
                        }
                        else
                        {
                            sptCKSIMInfo.EquipmentID = equipmentId;
                        }
                        //if (rows["SIM(必填)"].ToString() != null|| rows["SIM(必填)"].ToString() != "")
                        //{
                        //    sptCKSIMInfo.SimNumber = rows["SIM(必填)"].ToString();
                        //}
                        //else
                        //{
                        //    return "SIM为必填";
                        //}
                        sptCKSIMInfo.SimNumber = rows["SIM"].ToString();
                        sptCKSIMInfo.ContractNo = rows["合同号"].ToString();
                        sptCKSIMInfo.CertificateNo = rows["证明编号"].ToString();

                        sptCKSIMInfo.JSYNComplete = "未结单";
                        sptCKSIMInfo.JFSFWCAZ = "未完成";
                        sptCKSIMInfo.XTYNDistributeLeaflets = "否";
                        sptCKSIMInfo.YNPlatform = "否";
                        sptCKSIMInfo.InstallID = id;
                        sptCKSIMInfo.XTYNExamine = "未审核";
                        sptCKSIMInfo.CkOperator = username;
                        sptCKSIMInfo.CkCompleteTime = DateTime.Now;
                        sptCKSIMInfo.Init();
                        //数据来源：PC端
                        sptCKSIMInfo.DataSource = DataSourceType.PC;
                        CKSIMInfoEntitys.Add(sptCKSIMInfo);


                    }

                    #region 计算安装数量是否异常
                    //导入的条数
                    var ExcelNum = CKSIMInfoEntitys.Count();
                    var InstallSBNumber = 0;//主表设备数量
                    //判断数量是否为异常
                    var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);//查出主表计划数量
                    //算出设备数量
                    if (InstallData.EquipmentNumber != null)
                    {
                        if (InstallData.EquipmentNumber.IndexOf(',') != -1)
                        {//多个
                            string[] strArr_SBNum = InstallData.EquipmentNumber.Split(",");//配件数量
                            foreach (var item in strArr_SBNum)
                            {
                                InstallSBNumber += Convert.ToInt32(item);
                            }
                        }
                        else
                        {
                            //单个
                            InstallSBNumber = Convert.ToInt32(InstallData.EquipmentNumber);
                        }
                    }
                    var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallData.Id).Count();

                    //原数量+后加条数
                    if (CKSimCarCount + ExcelNum > InstallSBNumber)
                    {
                        InstallData.NumberYNAbnormal = "数量异常";
                    }
                    else
                    {
                        InstallData.NumberYNAbnormal = "数量正常";
                    }
                    #endregion

                    _context.CKSIMInfo.AddRange(CKSIMInfoEntitys);




                    var count = await _context.SaveChangesAsync();

                    if (count > 0)
                    {
                        var parts_entity = _context.parts.Where(u => !u.IsDeleted && u.InstallID == CKSIMInfoEntitys.FirstOrDefault().InstallID && u.PartsType == "设备");
                        var cksimnfoentity = _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == CKSIMInfoEntitys.FirstOrDefault().InstallID);
                        var installentity = _context.Install.FirstOrDefault(u => !u.IsDeleted && u.Id == CKSIMInfoEntitys.FirstOrDefault().InstallID);
                        int parts_partsnum = 0;
                        if (parts_entity.Count() > 0)
                        {
                            foreach (var entity in parts_entity)
                            {
                                parts_partsnum += Convert.ToInt32(entity.PartsNum);
                            }
                            if (parts_partsnum > 0 && parts_partsnum > cksimnfoentity.Count())
                            {
                                installentity.IsStock = "未备齐";
                                _context.SaveChangesAsync();
                            }
                            else if (parts_partsnum < cksimnfoentity.Count() || parts_partsnum == cksimnfoentity.Count())
                            {
                                installentity.IsStock = "已备齐";
                                _context.SaveChangesAsync();
                            }

                        }

                    }


                    if (count > 0)
                    {
                        return "导入成功 " + "导入：" + ExcelNum + "条数据 -";
                    }
                    else
                    {
                        return "导入失败";
                    }



                }

                else
                {
                    return "文件为空，请选择文件";
                }


            }
            catch (Exception ex)
            {


                var msg = ex.Message;
                throw;
            }
        }

    }
}
