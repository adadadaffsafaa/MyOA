using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.Install;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.install;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.Install;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.install
{
    public class InstallAbnormalRecordService:IInstallAbnormalRecordService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallAbnormalRecordService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<PagedResult<InstallAbnormalRecordDto>> SearchAsync(InstallAbnormalRecordFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallAbnormalRecordDto>(1, 0);

            var query = _context.InstallAbnormalRecord.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallAbnormalRecordDto
            {
                CKSimInfoID = x.CKSimInfoID,
                CarNum = x.CarNum,
                AbnormalType = x.AbnormalType,
                AbnormalSituation = x.AbnormalSituation,
                NexTimeOfAppointment = x.NexTimeOfAppointment,
                TechnicalProposal = x.TechnicalProposal,
                GPSAddress = x.GPSAddress,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                ImgUrl = x.ImgUrl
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

            var queryCKSimInfoIDArray = querySelect.Select(x => x.CKSimInfoID).ToArray(); //查找出分页后的sim卡表id用于查询符合条件的车辆数据，避免查出全部车辆数据影响加载速度
            var cksiminfoList = await _context.CKSIMInfo.Where(item => !item.IsDeleted && queryCKSimInfoIDArray.Contains(item.Id)).ToListAsync();

            var queryInstallIDArray = cksiminfoList.Select(x => x.InstallID).ToArray();//查找出车辆数据中的安装表id用于查询符合条件的安装单数据，避免查出全部安装单数据影响加载速度
            var installList = await _context.Install.Where(item => !item.IsDeleted && queryInstallIDArray.Contains(item.Id)).ToListAsync();

            foreach (var item in querySelect)
            {
                var cksiminfo = cksiminfoList.FirstOrDefault(x => x.Id == item.CKSimInfoID);
                if(cksiminfo != null) //避免查询不到数据报错
                {
                    var install = installList.FirstOrDefault(x => x.Id == cksiminfo.InstallID);

                    if (install != null)//避免查询不到数据报错
                    {
                        item.Costomerunit = install.Costomerunit;
                        item.Bussiness = install.Bussiness;
                    }
                }
            }

            return new PagedResult<InstallAbnormalRecordDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 安装异常车辆列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public async Task<PagedResult<CKSIMInfoDto>> CarList_SearchAsync(CKSIMInfoFilters filters, string id)
        {
            if (filters == null)
                return new PagedResult<CKSIMInfoDto>(1, 0);
            var query = from c in _context.CKSIMInfo
                     join i in _context.InstallAbnormalRecord on c.Id equals i.CKSimInfoID
                     where !c.IsDeleted && !i.IsDeleted
                     select c;
            if (id != null)
            { query = query.Where(item => item.InstallID == id); }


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

                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
        /// <summary>
        /// 查看异常记录
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallAbnormalRecordDto> FindAsync_AbnormalRecord(string id)
        {
            var entity = await _context.InstallAbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.CKSimInfoID == id);
            var dto = _mapper.Map<InstallAbnormalRecordEntity, InstallAbnormalRecordDto>(entity);
            return dto;
        }
    }
}
