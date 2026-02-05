using AutoMapper;
using JC.Core.Models.YjCar;
using JC.Core.Models.Filters.YjCar;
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
using JC.Core.Interfaces.YJData;
using JC.Core.Data.Entity.XJData;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Data;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Models.Enum;
using Microsoft.Extensions.DependencyInjection;
using JC.Core.Models.ReverseGeocoding;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Interfaces.Notifications;

namespace JC.Core.Services.AppServices.YJData
{
    public class OilAbnormalService : IOilAbnormalService
    {
        private readonly MySQLContext _context;
        private readonly ISysService _sysService;
        private readonly IMapper _mapper;
        private readonly IReverseGeocodingService _reverseGeocodingService;
        private readonly ICoordinateConvertService _coordinateConvertService;
        private readonly IAbnormalPoolService _abnormalPoolService;
        private readonly INotificationConfigService _notificationConfigService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public OilAbnormalService(MySQLContext context, IMapper mapper, ISysService sysService, IReverseGeocodingService reverseGeocodingService, ICoordinateConvertService coordinateConvertService, IAbnormalPoolService abnormalPoolService, INotificationConfigService notificationConfigService)
        {
            _mapper = mapper;
            _context = context;
            _sysService = sysService;
            _reverseGeocodingService = reverseGeocodingService;
            _coordinateConvertService = coordinateConvertService;
            _abnormalPoolService = abnormalPoolService;
            _notificationConfigService = notificationConfigService;
        }

        /// <summary>
        /// 根据经纬度获取位置信息（通过坐标转换和逆地理编码）
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        /// <param name="sourceType">源坐标系类型，默认为百度坐标系</param>
        /// <returns>位置信息</returns>
        private async Task<string> GetPositionByCoordinatesAsync(decimal longitude, decimal latitude, CoordinateSystemType sourceType = CoordinateSystemType.Baidu)
        {
            try
            {
                // 先将坐标转换为WGS84坐标系
                var coordinateRequest = new CoordinateConvertRequestDto
                {
                    Longitude = (double)longitude,
                    Latitude = (double)latitude,
                    SourceType = sourceType,
                    TargetType = CoordinateSystemType.WGS84
                };

                var coordinateResult = await _coordinateConvertService.ConvertCoordinateAsync(coordinateRequest);
                
                if (coordinateResult.Success && coordinateResult.Longitude.HasValue && coordinateResult.Latitude.HasValue)
                {
                    // 使用转换后的WGS84坐标进行逆地理编码
                    var reverseGeocodingRequest = new ReverseGeocodingRequestDto
                    {
                        Lon = coordinateResult.Longitude.Value,
                        Lat = coordinateResult.Latitude.Value,
                        Radius = "60"
                    };

                    var reverseGeocodingResult = await _reverseGeocodingService.GetAddressByCoordinatesAsync(reverseGeocodingRequest);
                    
                    if (reverseGeocodingResult != null && !string.IsNullOrEmpty(reverseGeocodingResult.Address))
                    {
                        return reverseGeocodingResult.Address;
                    }
                }
                
                // 如果转换失败或逆地理编码失败，返回原始坐标
                return $"{longitude},{latitude}";
            }
            catch (Exception ex)
            {
                // 异常情况下返回原始坐标
                return $"{longitude},{latitude}";
            }
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="YjCar"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(YjCarAddDto yjcar)
        {
            var entity = _mapper.Map<YjCarAddDto, YjCarEntity>(yjcar);
            entity.Init();
            _context.YjCar.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<string> AddHistory(OilAbnormalDto dto, string userid)
        {
            var userentity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            var entity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(dto);
            entity.Init();
            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.SimId == dto.SimId);
            if (yjcarentity != null)
            {
                entity.OwnNo = yjcarentity.SelfMadeNumber;
                entity.Region = yjcarentity.Region;
                var xjuserentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == yjcarentity.UserId);
                if (xjuserentity != null)
                {
                    entity.UserLogin = xjuserentity.CBLAccount;
                    entity.Bossphone = xjuserentity.BossTel;
                    entity.CostomerLevel = xjuserentity.CostomerTypeName;
                    entity.CostomerType = xjuserentity.UserType;
                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == yjcarentity.CBL_MotorcadeId && x.XJUserId == xjuserentity.Id);
                    if (motoentity != null)
                    {
                        entity.MtorCadeInfo_ID = motoentity.Id;
                    }
                }
            }
            
            entity.Reply = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.Reply + "|" + userentity.RealName;
            entity.HandleType = 2;
            entity.Type = "3";
            _context.OilAbnormal.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 添加油针坏车辆信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        public async Task<string> AddOilNeedleBrokenCar(OilAbnormalDto dto, string userid)
        {
            var userentity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            var entity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(dto);
            entity.Init();
            entity.Creator = userentity.LoginName;
            entity.CreateDateTime = DateTime.Now;

            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(x => !x.IsDeleted && x.SimId == dto.SimId);
            if (yjcarentity != null)
            {
                var xjuserentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == yjcarentity.UserId);
                if (xjuserentity != null)
                {
                    entity.UserLogin = xjuserentity.CBLAccount;
                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == yjcarentity.CBL_MotorcadeId && x.XJUserId == xjuserentity.Id);
                    if (motoentity != null)
                    {
                        entity.MtorCadeInfo_ID = motoentity.Id;
                    }
                }
            }

            entity.Reply = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.Reply + "|" + userentity.RealName;
            entity.HandleType = 3;
            if(dto.Typestring == "OΩ")
            {
                entity.Type = "1";
            }
            else if(dto.Typestring == "车跑直线")
            {
                entity.Type = "2";
            }
            _context.OilAbnormal.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> HandleAsync(OilAbnormalDto dto,string userid)
        {
            var userentity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            var entity = _context.OilAbnormal.FirstOrDefault(u => u.Id == dto.Id);
            var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(u => u.SimId == entity.SimId);
            string rs_ZDXX = await _sysService.GetDataFrom(yjcarentity.TerminalId);  //0304     ID=578不返回数据
            JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
            entity.OwnNo = json3["data"][0]["SELF_MADE_NUMBER"] == null ? "" : json3["data"][0]["SELF_MADE_NUMBER"].ToString();
            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == yjcarentity.Account);
            if (motoentity != null)
            {
                var yjuserentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
                if (yjuserentity != null)
                {
                    entity.CostomerName = yjuserentity.CostomerName;
                    entity.CostomerLevel = yjuserentity.CostomerTypeName;
                    entity.CostomerType = yjuserentity.UserType;
                    entity.Business = yjuserentity.Business;
                }
            }
            //entity.Reply = dto.Reply;
            if (dto.HandleTypestring == "等待回复")
            {
                if (entity.Reply == "")
                {
                    entity.Reply = DateTime.Now.ToString("yyyy-MM-dd") + " | " + dto.Reply + " | " + userentity.RealName + "\r\n";
                }
                else
                {
                    entity.Reply = entity.Reply + DateTime.Now.ToString("yyyy-MM-dd") + " | " + dto.Reply + " | " + userentity.RealName + "\r\n";
                }
                entity.HandleType = 1;
            }
            else if (dto.HandleTypestring == "已处理") 
            {
                entity.HandleType = 2;
                if (entity.Reply == "")
                {
                    entity.Reply = DateTime.Now.ToString("yyyy-MM-dd") + " | " + dto.Reply + " | " + userentity.RealName + "\r\n";
                }
                else 
                {
                    entity.Reply = entity.Reply + DateTime.Now.ToString("yyyy-MM-dd") + " | " + dto.Reply + " | " + userentity.RealName + "\r\n";
                }
            }
            else if (dto.HandleTypestring == "系统误报")
            {
                entity.HandleType = 3;
                entity.Reply = DateTime.Now.ToString("yyyy-MM-dd") +" | "+ dto.Reply +" | "+ userentity.RealName + "\r\n";
            }
            entity.ThisContact = dto.ThisContact;
            entity.thisDriverTel = dto.thisDriverTel;
            entity.Remarks = dto.Remarks;
            entity.UpdateTime = DateTime.Now;
            entity.Updater = userentity.RealName;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 油针故障更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> NeedleHandleAsync(OilAbnormalDto dto)
        {
            //获取当前操作人（当前登录用户）
            var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);
            DateTime Dqsj = DateTime.Now;
            MaintainDataEntity newMaintainDataEntity = null;
            if (dto.IscarAbnormal == 1)
            {
                //根据id查出相应的数据
                var entity = await _context.OilAbnormal.FirstOrDefaultAsync(u => u.Id == dto.Id);
                var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(u => !u.IsDeleted && u.SimId == entity.SimId);
                if (yjcarentity.TerminalId != null)
                {
                    string rs_ZDXX = await _sysService.GetDataFrom(yjcarentity.TerminalId);  //0304     ID=578不返回数据
                    JObject json3 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                    entity.OwnNo = json3["data"][0]["SELF_MADE_NUMBER"] == null ? "" : json3["data"][0]["SELF_MADE_NUMBER"].ToString();
                }
                
                var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == yjcarentity.Account);
                if (motoentity != null)
                {
                    var yjuserentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
                    if (yjuserentity != null)
                    {
                        entity.CostomerName = yjuserentity.CostomerName;
                        entity.CostomerLevel = yjuserentity.CostomerTypeName;
                        entity.CostomerType = yjuserentity.UserType;
                        entity.Business = yjuserentity.Business;
                    }
                }
                entity.Remarks = dto.Remarks;//备注        
                entity.Updater = entity_User.RealName;
                entity.UpdateTime = Dqsj;
                //本次跟进情况，内容累加
                if (entity.FollowUp == null || entity.FollowUp == "")
                {
                    //累加上一次信息               
                    entity.FollowUp = Dqsj.ToString("yyyy-MM-dd") + "  |  " + dto.Reply + "  |  " + entity_User.RealName + "\r\n";
                    entity.Reply = Dqsj.ToString("yyyy-MM-dd") + "  |  " + dto.Reply + "  |  " + entity_User.RealName + "\r\n";//沟通情况
                }
                else
                {
                    entity.FollowUp = entity.FollowUp + Dqsj.ToString("yyyy-MM-dd") + "  |  " + dto.Reply + "  |  " + entity_User.RealName + "\r\n";
                    entity.Reply = entity.Reply + Dqsj.ToString("yyyy-MM-dd") + "  |  " + dto.Reply + "  |  " + entity_User.RealName + "\r\n"; ;//沟通情况
                }
                entity.ThisContact = dto.ThisContact;//本次联系人
                entity.thisDriverTel = dto.thisDriverTel;//联系人电话
                
                //entity.XJStopDays = dto.XJStopDays;//巡检停止天数
                entity.IsFollow = dto.IsFollow;//是否需要维护
                entity.IsMaintain = dto.IsMaintain;//是否安排维护
                if (dto.FaultType == "油针坏")
                {
                    entity.FollowUp = entity.FollowUp + Dqsj.ToString("yyyy-MM-dd") + "  |  " + "油针坏" + "  |  " + entity_User.RealName + "\r\n";
                   
                    entity.IsMaintain = "否";
                    yjcarentity.IsNeedle = false;
                    entity.HandleType = 3;
                }
                else 
                {
                    
                        if (dto.IsMaintain == "已安排")
                        {
                            entity.MaintainDate = dto.MaintainDate;//维护日期
                            entity.Area = dto.Area;//维护区域
                            entity.Maintainlevel = dto.Maintainlevel;//维护级别
                            entity.MaintainCarefulMatter = dto.MaintainCarefulMatter;//维护注意事项
                            entity.PersonLiable = dto.PersonLiable;//责任人
                            entity.JFOne = dto.JFOne;//技服1
                            entity.JFTwo = dto.JFTwo;//技服2
                        }
                        else
                        {
                            entity.IsMaintain = "未安排";
                            entity.MaintainDate = null;//维护日期
                            entity.Area = null;//维护区域
                            entity.Maintainlevel = null;//维护级别
                            entity.MaintainCarefulMatter = null;//维护注意事项
                            entity.PersonLiable = null;//责任人
                            entity.JFOne = null;//技服1
                            entity.JFTwo = null;//技服2
                        }

                        // 查出巡检数据
                        //var entity_XJData = await _context.XJData.FirstOrDefaultAsync(u => u.Id == entity.XJDataID);
                        //entity_XJData.Gttime = Dqsj;
                        //entity_XJData.OverdueState = "未超期";

                        entity.Gttime = Dqsj;
                        // 查出巡检用户下具体车队的数据
                        var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == yjcarentity.Account);
                        //查出巡检用户数据
                        var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == (entity_MotorCdeInfo != null ? entity_MotorCdeInfo.XJUserId : ""));
                        if (entity_XJUser == null)
                        {
                            entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == yjcarentity.UserId);
                        }
                        //此异常数据是否需要维护
                        if (dto.IsFollow == "是")
                        {
                            entity.HandleType = 1;
                            //判断维护进中是否已经存在此车，不存在就添加，存在则更新此条数据
                            var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum && u.CarAbnormal_ID == entity.Id);
                            var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum && u.CarAbnormal_ID == entity.Id);
                            if (entity_MaintainData == null)
                            {

                                // 需要维护保存到"维护跟进"
                                MaintainDataAddDto MaintainDataDto = new MaintainDataAddDto()
                                {
                                    IsMaintain = dto.IsMaintain,  //是否安排维护
                                    Area = dto.Area,//维护区域
                                    CostomerName = (entity_XJUser != null ? entity_XJUser.CostomerName : ""),//客户名称
                                    CostomerLevel = (entity_XJUser != null ? entity_XJUser.CostomerTypeName : ""),//客户级别
                                    CostomerType = (entity_XJUser != null ? entity_XJUser.UserType : ""),//客户类别
                                    MotorCadeName = entity.MotorCadeName,//(entity_MotorCdeInfo != null ? entity_MotorCdeInfo.MotorCadeName:""),//车队名称
                                    CarNum = entity.CarNum,//车牌号
                                    CarNumber = entity.OwnNo,//自编号
                                    AbnormalTime = entity.StartTime,//异常时间
                                    AbnormalDate = dto.AbnormalDuration.ToString(),//异常时长
                                    AbnormalType = entity.Type == "1" ? "OΩ" : entity.Type == "2" ? "车跑直线" : entity.Type == "5" ? "曲线凌乱" : "",//异常类型
                                    troubleMess = entity.Type == "1" ? "OΩ" : entity.Type == "2" ? "车跑直线" : entity.Type == "5" ? "曲线凌乱" : "",//故障描述
                                                                                                                                             //maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName,//维护跟进情况
                                    maintainMess = entity.FollowUp,//维护跟进情况
                                    Remarks = entity.Remarks,//备注
                                    DutyMan = dto.PersonLiable,//责任人
                                    WorkMan = dto.JFOne,//技服
                                    WorkMan1 = dto.JFTwo,//技服1
                                    MaintainDate = dto.MaintainDate,//维护时间
                                    CarAbnormal_ID = entity.Id,//异常表ID
                                    Maintainlevel = dto.Maintainlevel,
                                    IsOver = "未完成",

                                    BossTel = dto.BossTel,//老板电话
                                    MotorCadeTel = dto.MotorCadeTel,//车队电话
                                    DriverTel = dto.DriverTel,//司机电话
                                    ThisContact = dto.ThisContact,//本次联系人
                                    thisDriverTel = dto.thisDriverTel,//联系人电话
                                    Bussiness = entity.Business,
                                };
                                newMaintainDataEntity = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(MaintainDataDto);
                                newMaintainDataEntity.Init();
                                if (entity_User != null)
                                {
                                    newMaintainDataEntity.Creator = entity_User.RealName;
                                    newMaintainDataEntity.Recorder = entity_User.RealName;
                                }
                            _context.MaintainData.Add(newMaintainDataEntity);
                            }
                            else
                            {
                                //存在则更新此条数据
                                //----维护跟进-----
                                entity_MaintainData.IsMaintain = dto.IsMaintain;  //是否安排维护
                                entity_MaintainData.Area = dto.Area;//维护区域
                                entity_MaintainData.CostomerName = (entity_XJUser != null ? entity_XJUser.CostomerName : "");//客户名称
                                entity_MaintainData.CostomerLevel = (entity_XJUser != null ? entity_XJUser.CostomerTypeName : "");//客户级别
                                entity_MaintainData.CostomerType = (entity_XJUser != null ? entity_XJUser.UserType : "");//客户类别
                                entity_MaintainData.MotorCadeName = entity.MotorCadeName;//车队名称
                                entity_MaintainData.CarNum = entity.CarNum;//车牌号
                                entity_MaintainData.CarNumber = entity.OwnNo;//自编号
                                entity_MaintainData.AbnormalTime = entity.StartTime;//异常时间
                                entity_MaintainData.AbnormalDate = dto.AbnormalDuration.ToString();//异常时长
                                entity_MaintainData.AbnormalType = entity.Type == "1" ? "OΩ" : entity.Type == "2" ? "车跑直线" : "";//异常类型
                                entity_MaintainData.troubleMess = entity.Type == "1" ? "OΩ" : entity.Type == "2" ? "车跑直线" : "";//故障描述
                                                                                                                               //entity_MaintainData.maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName;//维护跟进情况
                                entity_MaintainData.maintainMess = entity.FollowUp;//维护跟进情况
                                entity_MaintainData.Remarks = entity.Remarks;//备注
                                entity_MaintainData.UpdateTime = Dqsj;//更新的时间
                                entity_MaintainData.DutyMan = dto.PersonLiable;//责任人
                                entity_MaintainData.WorkMan = dto.JFOne;//技服
                                entity_MaintainData.WorkMan1 = dto.JFTwo;//技服1
                                entity_MaintainData.MaintainDate = dto.MaintainDate;//维护日期
                                entity_MaintainData.CarAbnormal_ID = entity.Id;//异常表ID
                                entity_MaintainData.Maintainlevel = dto.Maintainlevel;

                                entity_MaintainData.BossTel = dto.BossTel;//老板电话
                                entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//车队电话
                                entity_MaintainData.DriverTel = dto.DriverTel;//司机电话
                                entity_MaintainData.ThisContact = dto.ThisContact;//本次联系人
                                entity_MaintainData.thisDriverTel = dto.thisDriverTel;//联系人电话
                                entity_MaintainData.Bussiness = entity.Business;

                                entity_MaintainData.IsOver = "未完成";//技术是否完成

                            }                            
                        }
                        else
                        {
                            if (dto.IsFollow == "系统误报")
                            {
                                entity.HandleType = 4;
                                entity.Reply = Dqsj.ToString("yyyy-MM-dd") + "  |  " + "系统误报" + "  |  " + entity_User.RealName + "\r\n"; ;//沟通情况
                            }
                            else 
                            {
                                entity.HandleType = 2;
                            }
                        }
                    if (dto.IsHandlestring == "否")
                    {
                        yjcarentity.IsNeedle = false;
                    }
                    else 
                    {
                        yjcarentity.IsNeedle = true;
                    }
                        

                }
            }
            


            //大于0返回true，否则返回false
            var saveSuccess = await _context.SaveChangesAsync() > 0;

            if (saveSuccess && newMaintainDataEntity != null)
            {
                // 扫描维护单异常
                try
                {
                    await _abnormalPoolService.ScanMaintainNewAbnormalAsync(newMaintainDataEntity);
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响主流程
                }

                if (newMaintainDataEntity.IsMaintain != "已安排")
                {
                    string notificationType = "MaintainAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(newMaintainDataEntity.Area))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && newMaintainDataEntity.Area.Contains(x.AreaName));
                            xJAreaName = distArea?.XJAreaName;
                        }

                        if (!string.IsNullOrWhiteSpace(xJAreaName))
                        {
                            var userIds = config.Users.Select(u => u.UserId).ToArray();
                            var users = await _context.Users
                                .Where(u => !u.IsDeleted && userIds.Contains(u.Id))
                                .ToListAsync();

                            var matchedUserIds = users
                                .Where(u => !string.IsNullOrWhiteSpace(u.NotificationArea) && u.NotificationArea.Contains(xJAreaName))
                                .Select(u => u.Id)
                                .ToHashSet();

                            config.Users = config.Users
                                .Where(u => matchedUserIds.Contains(u.UserId))
                                .ToList();
                        }
                    }

                    if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                    {
                        await _notificationConfigService.SendNotificationError(config, notificationType);
                    }
                    else
                    {
                        var message = config.MessageTemplate?
                                    .Replace("{Bussiness}", newMaintainDataEntity.Bussiness ?? "")
                                    .Replace("{Costomerunit}", newMaintainDataEntity.CostomerName ?? "")
                                    .Replace("{Area}", newMaintainDataEntity.Area ?? "");
                        await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                    }
                }
            }

            return saveSuccess;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<OilAbnormalDto> FindAsync(string id)
        {
            var entity = await _context.OilAbnormal.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<OilAbnormalEntity, OilAbnormalDto>(entity);
            var carentity = await _context.YjCar.FirstOrDefaultAsync(u => u.SimId == entity.SimId);
            if (carentity != null)
            {
                var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == carentity.Account);
                if (motoentity != null)
                {
                    dto.MotorCadeContacts = motoentity.MotorCadeTel;
                    var userentity = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == motoentity.XJUserId);
                    if (userentity != null)
                    {
                        dto.Customername = userentity.CostomerName;
                        dto.Business = userentity.Business;
                    }
                }
            }

            dto.Position = await GetPositionByCoordinatesAsync(dto.Longitude, dto.Latitude);

            if (dto.Type=="3")
            {
                dto.Typestring = "油量异常下降";
            }
            if (dto.HandleType == 0)
            {
                dto.HandleTypestring = "等待处理";
            } else if (dto.HandleType == 1)
            {
                dto.HandleTypestring = "已处理";
            }
            var query = _context.OilAbnormal.Where(x => !x.IsDeleted && x.Type == "3" && x.HandleType == 2 && x.SimId == entity.SimId).OrderByDescending(x => x.CreateDateTime);
            int i = 0;
            var maintain = "";
            foreach (var oaentity in query)
            {
                var Reply = "";
                if (oaentity.Reply != null)
                {
                    string[] arrreply = oaentity.Reply.Split("|");
                    if (arrreply.Length > 2)
                    {
                        Reply = arrreply[arrreply.Length - 2];
                    }
                    else
                    {
                        Reply = oaentity.Reply;
                    }
                }
                else 
                {
                    Reply = oaentity.Reply;
                }
                var uptime = oaentity.UpdateTime == null ? "" : Convert.ToDateTime(oaentity.UpdateTime).ToString("yyyy-MM-dd");
                if (i < 3)
                {
                    if (maintain != "")
                    {
                        maintain = maintain + oaentity.StartTime.ToString("yyyy-MM-dd HH:mm:ss") + " | " + Reply + " | " + oaentity.Updater + " | " + uptime + "\r\n";
                    }
                    else
                    {
                        maintain = oaentity.StartTime.ToString("yyyy-MM-dd HH:mm:ss") + " | "+ Reply +" | "+ oaentity.Updater +" | "+ uptime + "\r\n";
                    }
                    i++;
                }
                else
                {
                    break;
                }
            }
            dto.QThreemaintain = maintain;
            return dto;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<YjCarDto> Getcarinfo(string id)
        {
            var entity = await _context.YjCar.FirstOrDefaultAsync(u => u.SimId == id || u.CarNum == id);
            var yjuserentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == entity.UserId);
            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId && x.XJUserId == yjuserentity.Id);
            
            var dto = _mapper.Map<YjCarEntity, YjCarDto>(entity);
            if(null != yjuserentity)
            {
                dto.Business = yjuserentity.Business;
                dto.BoosPhoneNum = yjuserentity.BossTel;
                dto.CustomerName = yjuserentity.CostomerName;
                dto.CustomerType = yjuserentity.UserType;
            }
            if (null != motoentity)
            {
                dto.MotorcadeTel = motoentity.MotorCadeTel;
            }
            
            return dto;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<OilAbnormalDto> FindHistoryAsync(string id)
        {
            var entity = await _context.OilAbnormal.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<OilAbnormalEntity, OilAbnormalDto>(entity);
            dto.StartTimestring = entity.StartTime.ToString("yyyy-MM-dd HH:mm");
            dto.EndTimestring = entity.EndTime.ToString("yyyy-MM-dd HH:mm");
            return dto;
        }


        /// 根据多个id主键查询模型（批量处理）
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<OilAbnormalDto> FindAsyncAll(string id)
        {
            OilAbnormalDto reurundto = new OilAbnormalDto();
            //实例化实体
            OilAbnormalEntity CarAbnormalET = new OilAbnormalEntity();

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted);
            //多个id
            if (id.IndexOf(',') != -1)
            {
                string[] strArr = id.Split(',');//根据逗号分隔字符串                                       
                query = query.Where(x => x.CarNum != null && strArr.Contains(x.Id));//数组 Contains 包含
                                                                                    //循环拼接
                var ids = "";//id
                var CarNum = "";//车牌号

                var Business = "";//业务负责人
                var MotorCadeName = "";//车队名称
                var MotorCadeTel = "";
                var BossTel = "";
                var DriverTel = "";
                var MotorCadeInfoId = "";
                foreach (var item in query)
                {
                    ids += item.Id + ",";
                    CarNum += item.CarNum + ",";

                    var entity = await _context.OilAbnormal.FirstOrDefaultAsync(u => u.Id == item.Id);
                    var yjcarentity = await _context.YjCar.FirstOrDefaultAsync(u => u.SimId == entity.SimId);
                    var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == yjcarentity.Account);
                    var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == (entity_MotorCadeInfo != null ? entity_MotorCadeInfo.XJUserId : ""));
                    //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == entity.CarNum);

                    Business = (entity_XJUser != null? entity_XJUser.Business:"");
                    MotorCadeName = (entity_MotorCadeInfo != null ? entity_MotorCadeInfo.MotorCadeName : "");
                    MotorCadeTel = (entity_MotorCadeInfo != null ? entity_MotorCadeInfo.MotorCadeTel : ""); 
                    BossTel = (entity_XJUser != null ? entity_XJUser.BossTel : "");
                    if (yjcarentity != null)
                    {
                        DriverTel = yjcarentity.DrivePhoneNum;
                    }
                    MotorCadeInfoId = (entity_MotorCadeInfo != null ? entity_MotorCadeInfo.Id : "");
                }
                CarAbnormalET.Id = ids;
                CarAbnormalET.CarNum = CarNum;
                var dto = _mapper.Map<OilAbnormalEntity, OilAbnormalDto>(CarAbnormalET);
                dto.Business = Business;
                dto.MotorCadeName = MotorCadeName;
                dto.MotorCadeTel = MotorCadeTel;
                dto.BossTel = BossTel;
                dto.DriverTel = DriverTel;
                dto.MotorCadeInfoId = MotorCadeInfoId;
                reurundto = dto;
            }
            else
            {
                //单个id
                //根据id查出需要修改的数据
                var oilAbnormalEntity = await _context.OilAbnormal.FirstOrDefaultAsync(u => u.Id == id);
                if(null != oilAbnormalEntity)
                {
                    var yjcarEntity = await _context.YjCar.OrderByDescending(x=>x.CreateDateTime).FirstOrDefaultAsync(u => u.IsNeedle && u.SimId == oilAbnormalEntity.SimId);

                    var dto = _mapper.Map<OilAbnormalEntity, OilAbnormalDto>(oilAbnormalEntity);
                    XJUserEntity xjUserEntity = null;
                    if (null != yjcarEntity)
                    {
                        var motorCadeInfoEntity = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == yjcarEntity.Account);
                        if(null != motorCadeInfoEntity)
                        {
                            xjUserEntity = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == motorCadeInfoEntity.XJUserId);
                        }
                        if (xjUserEntity == null)
                        {
                            xjUserEntity = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == yjcarEntity.UserId);
                        }
                        if (xjUserEntity != null)
                        {
                            dto.Business = xjUserEntity.Business;//(entity_XJUser != null ? entity_XJUser.Business:"") ;
                            dto.BossTel = xjUserEntity.BossTel;//(entity_XJUser != null ? entity_XJUser.BossTel : "");
                        }

                        //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => u.TerminalID == entity.TerminalID);
                        //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == entity.CarNum);

                        //车队表
                        dto.MotorCadeName = yjcarEntity.MotorcadeName;// (entity_MotorCadeInfo != null ? entity_MotorCadeInfo.MotorCadeName : "");
                        dto.MotorCadeTel = yjcarEntity.MotorcadeContacts;//(entity_MotorCadeInfo != null ? entity_MotorCadeInfo.MotorCadeTel : "") ;
                        dto.TerminalID = yjcarEntity.TerminalId;
                        if (yjcarEntity != null)
                        {
                            dto.DriverTel = yjcarEntity.DrivePhoneNum;
                        }
                    }

                    dto.Typestring = dto.Type == "1" ? "OΩ" : dto.Type == "2" ? "车跑直线" : dto.Type == "5" ? "曲线凌乱" : "";
                    dto.StartTimestring = dto.StartTime.ToString("yyyy-MM-dd HH:mm");
                    dto.EndTimestring = dto.EndTime.ToString("yyyy-MM-dd HH:mm");
                    dto.AbnormalDuration = (dto.EndTime - dto.StartTime).Days.ToString() + "天"
                        + (dto.EndTime - dto.StartTime).Hours.ToString() + "小时"
                        + (dto.EndTime - dto.StartTime).Minutes.ToString() + "分钟";
                    if (oilAbnormalEntity.MaintainDate < Convert.ToDateTime("2000-01-01 00:00:00"))
                    {
                        dto.MaintainDate = null;
                    }
                    else
                    {
                        dto.MaintainDate = oilAbnormalEntity.MaintainDate;
                    }

                    reurundto = dto;
                }

            }

            return reurundto;
        }


        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.YjCar.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        
        public async Task<string> GetOilcarnum()
        {
            var entities =  await _context.YjCar.Where(item => !item.IsDeleted && item.IsNeedle).ToListAsync();
            var qy = entities.Count;
            var ycentity = await _context.OilAbnormal.Where(x => !x.IsDeleted && !x.IsHandle && x.Type == "3" && (x.HandleType == 0 || x.HandleType == 1)).ToListAsync();
            var ylyc = ycentity.Count;
            var gzentity = await _context.OilAbnormal.Where(x => !x.IsDeleted && !x.IsHandle  && (x.Type == "1" || x.Type == "2" || x.Type == "5") && (x.HandleType == 0 || x.HandleType == 1)).ToListAsync();
            var yzgz = gzentity.Count;

            return qy.ToString() +"|"+(qy-yzgz-ylyc).ToString()+"|"+ ylyc.ToString() +"|"+ yzgz.ToString();
        }

        public async Task<string> FindAddoilsjsj()
        {
            var entities = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type=="4");
            var min = "";
            var max = "";
            var date = DateTime.Now;
            foreach (var entity in entities)
            {                
                if (min == "")
                {
                    min = entity.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    max = entity.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    if (date < entity.StartTime)
                    {
                        max = entity.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        min = entity.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
                date = entity.StartTime;
            }

            return min.ToString() + "至" + max.ToString() + "|" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public PagedResult<OilAbnormalDto> SelectList(YjCarFilters filters, IEnumerable<OilAbnormalDto> querySelect, List<OilAbnormalEntity> queryList)
        {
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
            return new PagedResult<OilAbnormalDto>
            {
                rows = querySelect.ToList(),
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
        public async Task<PagedResult<OilAbnormalDto>> SearchAsync(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type == "3" && item.HandleType != 2 && item.HandleType != 3 && item.EndTime < DateTime.Now.AddHours(-1));

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }
            if (filters.areaName.IsNotBlank())
            {
                var type = await _context.Type.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.areaName);
                if (type != null)
                {
                    query = query.Where(x => x.Region == type.TypeName);
                }

            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                Region = x.Region,
                UpdateTimestring = x.UpdateTime == null ? "" : Convert.ToDateTime(x.UpdateTime).ToString("yyyy-MM-dd"),
                Updater = x.Updater
            });

            return SelectList(filters, querySelect, queryList);
            
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询条件</param>
        public async Task<string> oilAbnoemalImportExcel(YjCarFilters filters)
        {
            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type == "4" && item.EndTime < DateTime.Now.AddHours(-2.5));

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }
            if (filters.starTime != null)
            {
                query = query.Where(x => x.StartTime >= filters.starTime);
            }
            if (filters.endTime != null)
            {
                DateTime endOfDay = filters.endTime.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                query = query.Where(x => x.StartTime <= endOfDay);
            }

            var queryList = await query.OrderByDescending(x => x.CreateDateTime)
               .Select(x => new OilAbnormalDto
               {
                   Id = x.Id,
                   SimId = x.SimId,
                   CarNum = x.CarNum,
                   MotorCadeName = x.MotorCadeName,
                   OilUnusual = x.OilUnusual,
                   StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                   EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                   HandleType = x.HandleType,
                   IsHandle = x.IsHandle,
                   Remarks = x.Remarks,
                   UserLogin = x.UserLogin,
                   CostomerName = x.CostomerName,
                   CostomerLevel = x.CostomerLevel,
                   CostomerType = x.CostomerType,
                   Reply = x.Reply,
                   OwnNo = x.OwnNo,
                   Week = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(x.StartTime.DayOfWeek)
               }).ToListAsync();

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("加油日期", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("加油量", typeof(string));

            foreach (OilAbnormalDto ve in queryList)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["加油日期"] = ve.StartTimestring;
                row["车队名称"] = ve.MotorCadeName;
                row["车牌号"] = ve.CarNum;
                row["加油量"] = ve.OilUnusual;

                dt.Rows.Add(row);
            }

            var fileName = "加油记录报表";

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
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OilAbnormalDto>> SearchHistoryAsync(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type == "3" && item.HandleType != 0);

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                CostomerName = x.CostomerName,
                CostomerLevel = x.CostomerLevel,
                CostomerType = x.CostomerType,
                Reply = x.Reply,
                OwnNo = x.OwnNo,
                Region = x.Region,
                ThisContact = x.ThisContact,
                thisDriverTel = x.thisDriverTel
            });

            return SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OilAbnormalDto>> SearchAddOilAsync(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type == "4" && item.EndTime < DateTime.Now.AddHours(-2.5));

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }
            if (filters.starTime != null)
            {
                query = query.Where(x => x.StartTime >= filters.starTime);
            }
            if (filters.endTime != null)
            {
                DateTime endOfDay = filters.endTime.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                query = query.Where(x => x.StartTime <= endOfDay);
            }


            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new OilAbnormalDto
                {
                    Id = x.Id,
                    SimId = x.SimId,
                    CarNum = x.CarNum,
                    MotorCadeName = x.MotorCadeName,
                    OilUnusual = x.OilUnusual,
                    StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    HandleType = x.HandleType,
                    IsHandle = x.IsHandle,
                    Remarks = x.Remarks,
                    UserLogin = x.UserLogin,
                    CostomerName = x.CostomerName,
                    CostomerLevel = x.CostomerLevel,
                    CostomerType = x.CostomerType,
                    Reply = x.Reply,
                    OwnNo = x.OwnNo,
                    Week = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(x.StartTime.DayOfWeek)
            }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new OilAbnormalDto
                    {
                        Id = x.Id,
                        SimId = x.SimId,
                        CarNum = x.CarNum,
                        MotorCadeName = x.MotorCadeName,
                        OilUnusual = x.OilUnusual,
                        StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        HandleType = x.HandleType,
                        IsHandle = x.IsHandle,
                        Remarks = x.Remarks,
                        UserLogin = x.UserLogin,
                        CostomerName = x.CostomerName,
                        CostomerLevel = x.CostomerLevel,
                        CostomerType = x.CostomerType,
                        Reply = x.Reply,
                        OwnNo = x.OwnNo,
                        Week = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(x.StartTime.DayOfWeek)

                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new OilAbnormalDto
                    {
                        Id = x.Id,
                        SimId = x.SimId,
                        CarNum = x.CarNum,
                        MotorCadeName = x.MotorCadeName,
                        OilUnusual = x.OilUnusual,
                        StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        HandleType = x.HandleType,
                        IsHandle = x.IsHandle,
                        Remarks = x.Remarks,
                        UserLogin = x.UserLogin,
                        CostomerName = x.CostomerName,
                        CostomerLevel = x.CostomerLevel,
                        CostomerType = x.CostomerType,
                        Reply = x.Reply,
                        OwnNo = x.OwnNo,
                        Week = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(x.StartTime.DayOfWeek)
                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OilAbnormalDto>> SearchAsyncneedle(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type != "3" && item.Type != "4" && item.HandleType != 2 && item.HandleType != 3 && item.HandleType != 4);

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            if (filters.abnormaltype.IsNotBlank())
            {
                if (filters.abnormaltype == "0Ω")
                {
                    query = query.Where(x => x.Type == "1");
                }
                if (filters.abnormaltype == "车跑直线")
                {
                    query = query.Where(x => x.Type == "2");
                }
                if (filters.abnormaltype == "曲线凌乱")
                {
                    query = query.Where(x => x.Type == "5");
                }
            }
            if (filters.handletype.IsNotBlank())
            {
                if (filters.handletype == "未处理")
                {
                    query = query.Where(x => x.HandleType == 0);
                }
                if (filters.handletype == "正在维护")
                {
                    query = query.Where(x => x.HandleType == 1);
                }                
            }
            if (filters.ismaintain.IsNotBlank())
            {
                if (filters.ismaintain == "未安排")
                {
                    query = query.Where(x => x.IsMaintain != "已安排");
                }
                if (filters.ismaintain == "已安排")
                {
                    query = query.Where(x => x.IsMaintain == "已安排");
                }
            }
            if (filters.areaName.IsNotBlank())
            {
                var type = await _context.Type.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.areaName);
                if (type != null)
                {
                    query = query.Where(x => x.Region == type.TypeName);
                }
                
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                Type = x.Type,
                Region = x.Region,
                IsMaintain = x.IsMaintain == "已安排" ? "已安排" : "未安排",
                UpdateTimestring = x.UpdateTime == null ? "" : Convert.ToDateTime(x.UpdateTime).ToString("yyyy-MM-dd"),
                Updater = x.Updater,
                MaintainDatestring = x.MaintainDate == null ? "" : Convert.ToDateTime(x.MaintainDate).ToString("yyyy-MM-dd")
            });

            return SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportAsync(YjCarFilters filters)
        {
            StatusDto dto = new();

            if (filters == null)
            {
                dto.Success = false;
                dto.Message = "查询条件为空，请输入查询条件再进行导出";

                return dto;
            }

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type != "3" && item.Type != "4" && item.HandleType != 2 && item.HandleType != 3 && item.HandleType != 4);

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            if (filters.abnormaltype.IsNotBlank())
            {
                if (filters.abnormaltype == "0Ω")
                {
                    query = query.Where(x => x.Type == "1");
                }
                if (filters.abnormaltype == "车跑直线")
                {
                    query = query.Where(x => x.Type == "2");
                }
                if (filters.abnormaltype == "曲线凌乱")
                {
                    query = query.Where(x => x.Type == "5");
                }
            }
            if (filters.handletype.IsNotBlank())
            {
                if (filters.handletype == "未处理")
                {
                    query = query.Where(x => x.HandleType == 0);
                }
                if (filters.handletype == "正在维护")
                {
                    query = query.Where(x => x.HandleType == 1);
                }
            }
            if (filters.ismaintain.IsNotBlank())
            {
                if (filters.ismaintain == "未安排")
                {
                    query = query.Where(x => x.IsMaintain != "已安排");
                }
                if (filters.ismaintain == "已安排")
                {
                    query = query.Where(x => x.IsMaintain == "已安排");
                }
            }
            if (filters.areaName.IsNotBlank())
            {
                var type = await _context.Type.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.areaName);
                if (type != null)
                {
                    query = query.Where(x => x.Region == type.TypeName);
                }

            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                Type = x.Type,
                Region = x.Region,
                IsMaintain = x.IsMaintain == "已安排" ? "已安排" : "未安排",
                UpdateTimestring = x.UpdateTime == null ? "" : Convert.ToDateTime(x.UpdateTime).ToString("yyyy-MM-dd"),
                Updater = x.Updater,
                MaintainDatestring = x.MaintainDate == null ? "" : Convert.ToDateTime(x.MaintainDate).ToString("yyyy-MM-dd")
            }).ToList();

            var abnormalTypeMap = new Dictionary<string, string>
                                  {
                                      { "0", "0Ω" },
                                      { "1", "车跑直线" },
                                      { "2", "曲线凌乱" }
                                  };

            var handleTypeMap = new Dictionary<int, string>
                                  {
                                      { 0, "未处理" },
                                      { 1, "正在维护" },
                                      { 2, "已处理" }
                                  };

            if (querySelect.Count > 0)
            {
                DataTable dt = new();
                dt.Columns.Add("所属区域", typeof(string));
                dt.Columns.Add("终端ID", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车队名称", typeof(string));
                dt.Columns.Add("开始时间", typeof(string));
                dt.Columns.Add("结束时间", typeof(string));
                dt.Columns.Add("异常类型", typeof(string));
                dt.Columns.Add("登录名", typeof(string));
                dt.Columns.Add("处理状态", typeof(string));
                dt.Columns.Add("处理时间", typeof(string));
                dt.Columns.Add("处理人", typeof(string));
                dt.Columns.Add("是否安排维护", typeof(string));
                dt.Columns.Add("维护日期", typeof(string));
                dt.Columns.Add("备注", typeof(string));

                foreach (var item in querySelect)
                {
                    DataRow row = dt.NewRow();
                    row["所属区域"] = item.Region;
                    row["终端ID"] = item.SimId;
                    row["车牌号"] = item.CarNum;
                    row["车队名称"] = item.MotorCadeName;
                    row["开始时间"] = item.StartTimestring;
                    row["结束时间"] = item.EndTimestring;
                    row["异常类型"] = abnormalTypeMap.TryGetValue(item.Type, out var type) ? type : "";
                    row["登录名"] = item.UserLogin;
                    row["处理状态"] = handleTypeMap.TryGetValue(item.HandleType, out var handleType) ? handleType : ""; 
                    row["处理时间"] = item.UpdateTimestring;
                    row["处理人"] = item.Updater;
                    row["是否安排维护"] = item.IsMaintain;
                    row["维护日期"] = item.MaintainDatestring;
                    row["备注"] = item.Remarks;
                    dt.Rows.Add(row);
                }

                var fileName = "油针故障";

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
                    dto.Success = true;
                    dto.Url = getpath;
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "导出失败";
                }
            }
            else
            {
                dto.Success = false;
                dto.Message = "要导的数据为空";
            }

            return dto;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OilAbnormalDto>> SearchHistoryAsyncneedle(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type != "3" && item.Type != "4" && (item.HandleType == 2 || item.HandleType == 3 || item.HandleType == 4));

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            if (filters.abnormaltype.IsNotBlank())
            {
                if (filters.abnormaltype == "0Ω")
                {
                    query = query.Where(x => x.Type == "1");
                }
                if (filters.abnormaltype == "车跑直线")
                {
                    query = query.Where(x => x.Type == "2");
                }
                if (filters.abnormaltype == "曲线凌乱")
                {
                    query = query.Where(x => x.Type == "5");
                }
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                Type = x.Type,
                CostomerName = x.CostomerName,
                CostomerLevel = x.CostomerLevel,
                CostomerType = x.CostomerType,
                Reply = x.Reply,
                OwnNo = x.OwnNo,
                Region = x.Region,
                thisDriverTel = x.thisDriverTel,
                ThisContact = x.ThisContact
            });

            return SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OilAbnormalDto>> SearchBrokenAsyncneedle(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<OilAbnormalDto>(1, 0);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type != "3" && item.Type != "4" && item.Type != "5" && (item.HandleType == 3 || item.HandleType == 5));

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            if (filters.abnormaltype.IsNotBlank())
            {
                if (filters.abnormaltype == "0Ω")
                {
                    query = query.Where(x => x.Type == "1");
                }
                if (filters.abnormaltype == "车跑直线")
                {
                    query = query.Where(x => x.Type == "2");
                }
                if (filters.abnormaltype == "曲线凌乱")
                {
                    query = query.Where(x => x.Type == "5");
                }
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new OilAbnormalDto
            {
                Id = x.Id,
                SimId = x.SimId,
                CarNum = x.CarNum,
                MotorCadeName = x.MotorCadeName,
                OilUnusual = x.OilUnusual,
                StartTimestring = x.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTimestring = x.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                HandleType = x.HandleType,
                IsHandle = x.IsHandle,
                Remarks = x.Remarks,
                UserLogin = x.UserLogin,
                Type = x.Type,
                CostomerName = x.CostomerName,
                CostomerLevel = x.CostomerLevel,
                CostomerType = x.CostomerType,
                Reply = x.Reply,
                OwnNo = x.OwnNo,
                Region = x.Region,
                ThisContact = x.ThisContact,
                thisDriverTel = x.thisDriverTel,
                Business = x.Business
            });

            return SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 查询油量熟读
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<DataTable> Findoilvel(string q)
        {
            string[] strArray = q.Split(',');
            var dqdate = DateTime.Now.ToString("yyyy-MM-dd");
            var satrtime = strArray[0]==""? dqdate +" 00:00:00": Convert.ToDateTime(strArray[0]).ToString("yyyy-MM-dd HH:mm:ss") ;
            var endtime = strArray[1] == ""?dqdate + " 23:59:59": Convert.ToDateTime(strArray[1]).ToString("yyyy-MM-dd HH:mm:ss");
            //satrtime = DateTime.Now.AddHours(-12).ToString("yyyy-MM-dd HH:mm:ss");
            //endtime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var simid = strArray[2];
            //simid = "013917072406";
            var model = await _sysService.GetTerminalsOilLinearAnalysis(simid,satrtime, endtime);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(model);
            
            DataTable dt = new DataTable();
            dt.Columns.Add("GVelocity", typeof(string));
            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("Oil", typeof(int));
            for (int i = 0; i < json1["data"].Count(); i++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = json1["data"][i]["SPEED_SATELLITE"];
                dr[1] = Convert.ToDateTime(json1["data"][i]["LOCATION_TIME"]).ToString("yyyy-MM-dd HH:mm:ss");
                dr[2] = json1["data"][i]["OIL"];
                dt.Rows.Add(dr);
            }
            return dt;
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> oilImportExcel(YjCarFilters filters)
        {

          
            //query = query.OrderBy(x => x.MaintainDate);

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type == "3" && item.HandleType == 2);

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("登录名", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("终端ID", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("开始时间", typeof(string));
            dt.Columns.Add("结束时间", typeof(string));
            dt.Columns.Add("异常油量(升)", typeof(string));
            dt.Columns.Add("沟通情况", typeof(string));
          
            dt.Columns.Add("备注", typeof(string));



            foreach (OilAbnormalEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["登录名"] = ve.UserLogin;
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CostomerType;
                row["自编号"] = ve.OwnNo;
                row["终端ID"] = ve.SimId;
                row["车牌号"] = ve.CarNum;
                row["车队名称"] = ve.MotorCadeName;
                row["开始时间"] = ve.StartTime.ToString("yyyy-MM-ss");
                row["结束时间"] = ve.EndTime.ToString("yyyy-MM-ss");
                row["异常油量(升)"] = ve.OilUnusual;
               
             
                row["沟通情况"] = ve.Reply;
              
                row["备注"] = ve.Remarks;


                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "油量异常历史.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "油量异常历史";//title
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


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> oilneedleImportExcel(YjCarFilters filters)
        {

            var query = _context.OilAbnormal.Where(item => !item.IsDeleted && item.Type != "3" && item.HandleType == 2);

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.customername.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.customername));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorcadename));
            }

            if (filters.abnormaltype.IsNotBlank())
            {
                if (filters.abnormaltype == "0Ω")
                {
                    query = query.Where(x => x.Type == "1");
                }
                if (filters.abnormaltype == "车跑直线")
                {
                    query = query.Where(x => x.Type == "2");
                }
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("登录名", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("终端ID", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("开始时间", typeof(string));
            dt.Columns.Add("结束时间", typeof(string));
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("沟通情况", typeof(string));

            dt.Columns.Add("备注", typeof(string));




            foreach (OilAbnormalEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["登录名"] = ve.UserLogin;
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CostomerType;
                row["自编号"] = ve.OwnNo;
                row["终端ID"] = ve.SimId;
                row["车牌号"] = ve.CarNum;
                row["车队名称"] = ve.MotorCadeName;
                row["开始时间"] = ve.StartTime.ToString("yyyy-MM-ss");
                row["结束时间"] = ve.EndTime.ToString("yyyy-MM-ss");
                //row["异常类型"] = ve.Type;
                if (ve.Type == "1")
                {
                    row["异常类型"] = "0Ω";
                }
                else if (ve.Type == "2")
                {
                    row["异常类型"] = "车跑直线";
                }
              
                row["沟通情况"] = ve.Reply;

                row["备注"] = ve.Remarks;



                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "油针故障历史.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "油针故障历史";//title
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
