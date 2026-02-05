using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.CoreInterfaces;
using JC.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Data.Entity.AbnormalDaily;
using Newtonsoft.Json.Linq;
using JctsSafe.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;

namespace JC.Core.Services.AppServices.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆-Service
    /// </summary>
    public class CarAbnormalService : ICarAbnormalService
    {
        private readonly IUserService _userService;
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISysService _SysService;//车百路接口调用
        private readonly IAbnormalPoolService _abnormalPoolService;
        private readonly INotificationConfigService _notificationConfigService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public CarAbnormalService(IUserService userSvc,
            MySQLContext context,
            ISysService SysService,
            IMapper mapper,
            IAbnormalPoolService abnormalPoolService,
            INotificationConfigService notificationConfigService)
        {
            _userService = userSvc;
            _mapper = mapper;
            _context = context;
            _SysService = SysService;
            _abnormalPoolService = abnormalPoolService;
            _notificationConfigService = notificationConfigService;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarAbnormalDto>> SearchAsync(string id, CarAbnormalFilters filters)
        {
            if (filters == null)
                return new PagedResult<CarAbnormalDto>(1, 0);

            //查出CarAbnormal表数据
            var query = _context.CarAbnormal.Where(item => !item.IsDeleted && item.XJDataID == id);

            //车牌号
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            //是否异常
            if (filters.abnormalFLg.IsNotBlank())
            {
                query = query.Where(x => x.YNAbnormal.Contains(filters.abnormalFLg));
            }
            //异常类型
            if (filters.abnormalType.IsNotBlank())
            {
                query = query.Where(x => x.AbnormalType.Contains(filters.abnormalType));
            }

            var queryList = await query.OrderByDescending(x => x.AbnormalDuration)
                .Select(x => new CarAbnormalDto
                {
                    //前台显示的数据
                    Id = x.Id,
                    CarNum = x.CarNum,
                    DriverTel = x.DriverTel,
                    YNAbnormal = x.YNAbnormal,
                    AbnormalType = x.AbnormalType,
                    AbnormalDate = x.AbnormalDate,
                    AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                    AbnormalDuration = x.AbnormalDuration,//异常时长
                    TimeUnit = x.TimeUnit,
                    FollowUp = x.FollowUp,
                    QThreemaintain = x.QThreemaintain,
                    Remarks = x.Remarks,
                    CarNumber = x.CarNumber,
                    csNum = x.csNum,
                    plNum=x.plNum,
                }).ToListAsync();

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = queryList.OrderByDescending(x => x.AbnormalDuration).ToList();
            }
            else
            {
                if (filters.sidx == "ynAbnormal")
                    filters.sidx = "yNAbnormal";

                if (filters.sord.Equals("asc"))
                {
                    queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }

            var carNumList = queryList.Select(x => x.CarNum).ToList();
            var basicInformationList = await _context.BasicInformation.Where(x => carNumList.Contains(x.CarNum)).ToListAsync();
            //检索下次缴费时间
            foreach (var car in queryList) {
                var basicCar = basicInformationList.FirstOrDefault(x => x.CarNum.Equals(car.CarNum));
                if (basicCar != null)
                {
                    car.NextTimePayDate = basicCar.NextTimePayDate;
                }
            }

            return new PagedResult<CarAbnormalDto>
            {
                rows = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 分页搜索-查询车队下的异常车辆
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarAbnormalDto>> SearchAsync_CarAbnormal(string id, CarAbnormalFilters filters)
        {
            if (filters == null)
                return new PagedResult<CarAbnormalDto>(1, 0);

            //查出admCar表数据
            var query = _context.CarAbnormal.Where(item => !item.IsDeleted && item.XJDataID == id && item.YNAbnormal == "是");

            //车牌号
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            //是否异常
            if (filters.abnormalFLg.IsNotBlank())
            {
                query = query.Where(x => x.YNAbnormal.Contains(filters.abnormalFLg));
            }
            //异常类型
            if (filters.abnormalType.IsNotBlank())
            {
                query = query.Where(x => x.AbnormalType.Contains(filters.abnormalType));
            }

            //var sdadasd = (DateTime.Now.Subtract(query.FirstOrDefault().AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(query.FirstOrDefault().AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(query.FirstOrDefault().AbnormalDate.Value).Minutes.ToString() + "分钟").ToString();

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.AbnormalDuration).OrderBy(x => x.MotorCadeInfoId)
                .Select(x => new CarAbnormalDto
                {
                    //前台显示的数据
                    Id = x.Id,
                    CarNum = x.CarNum,
                    DriverTel = x.DriverTel,
                    YNAbnormal = x.YNAbnormal,
                    AbnormalType = x.AbnormalType,
                    AbnormalDate = x.AbnormalDate,
                    AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                    AbnormalDuration = x.AbnormalDuration,//异常时长
                    MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                    //AbnormalDurationString = (x.AbnormalDuration == 0) ? "" : DateTime.Now.Subtract(x.AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(x.AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(x.AbnormalDate.Value).Minutes.ToString() + "分钟",
                    TimeUnit = x.TimeUnit,
                    FollowUp = x.FollowUp,
                    QThreemaintain = x.QThreemaintain,
                    Remarks = x.Remarks,
                    CarNumber = x.CarNumber
                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                //
                if (filters.sord.Equals("asc"))
                {
                    //ynAbnormal比较特殊单独写排序asc
                    if (filters.sidx == "ynAbnormal")
                    {
                        return await query.OrderBy(x => x.YNAbnormal)
                    .Select(x => new CarAbnormalDto
                    {
                        //前台显示的数据
                        Id = x.Id,
                        CarNum = x.CarNum,
                        DriverTel = x.DriverTel,
                        YNAbnormal = x.YNAbnormal,
                        AbnormalType = x.AbnormalType,
                        AbnormalDate = x.AbnormalDate,
                        AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                        AbnormalDuration = x.AbnormalDuration,//异常时长
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        //AbnormalDurationString = (x.AbnormalDuration == 0) ? "" : DateTime.Now.Subtract(x.AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(x.AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(x.AbnormalDate.Value).Minutes.ToString() + "分钟",
                        TimeUnit = x.TimeUnit,
                        FollowUp = x.FollowUp,
                        QThreemaintain = x.QThreemaintain,
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber
                    }).PagingAsync(filters.page, filters.rows);
                    }
                    else
                    {
                        return await query.OrderBy(x => HttpUitls.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new CarAbnormalDto
                    {
                        //前台显示的数据
                        Id = x.Id,
                        CarNum = x.CarNum,
                        DriverTel = x.DriverTel,
                        YNAbnormal = x.YNAbnormal,
                        AbnormalType = x.AbnormalType,
                        AbnormalDate = x.AbnormalDate,
                        AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                        AbnormalDuration = x.AbnormalDuration,//异常时长
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        //AbnormalDurationString = (x.AbnormalDuration == 0) ? "" : DateTime.Now.Subtract(x.AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(x.AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(x.AbnormalDate.Value).Minutes.ToString() + "分钟",
                        TimeUnit = x.TimeUnit,
                        FollowUp = x.FollowUp,
                        QThreemaintain = x.QThreemaintain,
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber
                    }).PagingAsync(filters.page, filters.rows);
                    }
                }
                else
                {
                    //ynAbnormal比较特殊单独写排序desc
                    if (filters.sidx == "ynAbnormal")
                    {
                        return await query.OrderByDescending(x => x.YNAbnormal)
                    .Select(x => new CarAbnormalDto
                    {
                        //前台显示的数据
                        Id = x.Id,
                        CarNum = x.CarNum,
                        DriverTel = x.DriverTel,
                        YNAbnormal = x.YNAbnormal,
                        AbnormalType = x.AbnormalType,
                        AbnormalDate = x.AbnormalDate,
                        AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                        AbnormalDuration = x.AbnormalDuration,//异常时长
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        //AbnormalDurationString = (x.AbnormalDuration == 0) ? "" : DateTime.Now.Subtract(x.AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(x.AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(x.AbnormalDate.Value).Minutes.ToString() + "分钟",
                        TimeUnit = x.TimeUnit,
                        FollowUp = x.FollowUp,
                        QThreemaintain = x.QThreemaintain,
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber
                    }).PagingAsync(filters.page, filters.rows);
                    }
                    else
                    {
                        //
                        return await query.OrderByDescending(x => HttpUitls.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                        .Select(x => new CarAbnormalDto
                        {
                            //前台显示的数据
                            Id = x.Id,
                            CarNum = x.CarNum,
                            DriverTel = x.DriverTel,
                            YNAbnormal = x.YNAbnormal,
                            AbnormalType = x.AbnormalType,
                            AbnormalDate = x.AbnormalDate,
                            AbnormalDateString = Convert.ToDateTime(x.AbnormalDate).ToString("yyyy-MM-dd H:mm"),
                            AbnormalDuration = x.AbnormalDuration,//异常时长
                            MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                            //AbnormalDurationString = (x.AbnormalDuration == 0) ? "" : DateTime.Now.Subtract(x.AbnormalDate.Value).Days.ToString() + "天" + DateTime.Now.Subtract(x.AbnormalDate.Value).Hours.ToString() + "小时" + DateTime.Now.Subtract(x.AbnormalDate.Value).Minutes.ToString() + "分钟",
                            TimeUnit = x.TimeUnit,
                            FollowUp = x.FollowUp,
                            QThreemaintain = x.QThreemaintain,
                            Remarks = x.Remarks,
                            CarNumber = x.CarNumber
                        }).PagingAsync(filters.page, filters.rows);
                    }

                }
            }

        }

       

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">添加账号下车队的异常车辆模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CarAbnormalAddDto dto)
        {
            var entity = _mapper.Map<CarAbnormalAddDto, CarAbnormalEntity>(dto);

            //初始化实体
            entity.Init();

            //DbSet:添加到实体
            _context.CarAbnormal.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CarAbnormalDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            CarAbnormalDto dtocx = new CarAbnormalDto();
            var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == id);
            CarAbnormalDto dto = new CarAbnormalDto();
            if (entity != null)
            {
                dto = _mapper.Map<CarAbnormalEntity, CarAbnormalDto>(entity);
                dto.IscarAbnormal = 1;
            }
            else
            {
                dto = dtocx;
            }

            var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);

            //车队表
            if (entity != null)
            {
                var dbSet = _context.HistoryXJData;
                var historyXJDataEntity = dbSet.FirstOrDefault(item => !item.IsDeleted && item.CarAbnormal_ID == entity.Id);
                if(null != historyXJDataEntity)
                {
                    string mess = historyXJDataEntity.connectMess;
                    string[] messArrary = mess.TrimEnd().Split("\r\n");
                    int len = messArrary.Length;
                    List<string> list = new();
                    //取历史异常巡检数据“沟通情况”后3条
                    string followUp = "";
                    if (len > 3)
                    {
                        int i = len - 3;
                        do
                        {
                            list.Add(messArrary[i]);
                            i++;
                        } while (i < len);
                        followUp = list.Join("\r\n");
                    }
                    else
                    {
                        followUp = historyXJDataEntity.connectMess;
                    }
                    dto.FollowUp = followUp;
                }
                
                var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId);
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);
                var entity_XJdata = await _context.XJData.FirstOrDefaultAsync(u => u.Id == entity.XJDataID);
                var entity_HistoryMainTainData = await _context.HistoryMaintainData.Where(u => !u.IsDeleted && u.CarNum == entity.CarNum).OrderByDescending(u => u.CreateDateTime).ToListAsync();
                var QThreemaintain = "";
                if (entity_HistoryMainTainData.Count != 0)
                {
                    if (entity_HistoryMainTainData.Count >= 3)
                    {
                        for (int i = 2; i >= 0; i--)
                        {
                            QThreemaintain += entity_HistoryMainTainData[i].ProcessMess;
                        }
                    }
                    else
                    {
                        for (int i = entity_HistoryMainTainData.Count - 1; i >= 0; i--)
                        {
                            QThreemaintain += entity_HistoryMainTainData[i].ProcessMess;
                        }
                    }
                }
                dto.QThreemaintain = QThreemaintain;
                if (entity.MotorCadeInfo.XJUser.Business != null)
                {
                    dto.Business = entity.MotorCadeInfo.XJUser.Business;
                }
                else
                {
                    if (entity_XJdata != null)
                    { dto.Business = entity_XJdata.Business; }
                }

                dto.MotorCadeName = entity.MotorCadeInfo.MotorCadeName;
                dto.MotorCadeTel = entity.MotorCadeInfo.MotorCadeTel;
                dto.BossTel = entity.MotorCadeInfo.XJUser.BossTel;
            }
            if (entity_CarInfo != null)
            {
                dto.DriverTel = entity_CarInfo.DriverTel;
            }

            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CarAbnormalUpdateDto dto)
        {
            //获取当前操作人（当前登录用户）
            var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);

            //根据id查出相应的数据
            var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == dto.Id);
            var AbnormalTime = entity.AbnormalDate.ToString();//异常时间【用来拼接跟进的情况】

            if (dto.IscarAbnormal == 1)
            {

                entity.Remarks = dto.Remarks;//备注        

                //本次跟进情况，内容累加
                if (string.IsNullOrEmpty(AbnormalTime))
                {
                    //此次 = 上次 + 拼好的这次
                    entity.FollowUp = entity.FollowUp + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                }
                else
                {
                    //此次 = 上次 + 拼好的这次
                    entity.FollowUp = entity.FollowUp + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                }

                //判断故障描述表中是否已经存在相对应的描述
                //以下代码于2022/4/1注释，故障描述不弄成下拉框选择了，所以不需要存库！！! lxw注
                /*var entity_FaultDescription = await _context.FaultDescription.FirstOrDefaultAsync(u => u.FaultDescription == dto.FaultDescription);
                if (entity_FaultDescription == null)
                {//如果表中不存在此描述，则新增
                    FaultDescriptionAddDto FaultDescriptionAdd = new FaultDescriptionAddDto()
                    {
                        FaultDescription = dto.FaultDescription
                    };
                    var ETFaultDescription = _mapper.Map<FaultDescriptionAddDto, FaultDescriptionEntity>(FaultDescriptionAdd);
                    ETFaultDescription.Init();
                    var CommitFaultDescription = _context.FaultDescription.Add(ETFaultDescription);
                }*/
                entity.FaultDescription = dto.FaultDescription;//故障描述



                entity.ThisContact = dto.ThisContact;//本次联系人
                entity.thisDriverTel = dto.thisDriverTel;//联系人电话
                entity.CommunicationSituation = dto.CommunicationSituation;//沟通情况
                entity.XJStopDays = dto.XJStopDays;//巡检停止天数
                entity.IsFollow = dto.IsFollow;//是否需要维护
                if (dto.IsFollow == "否")
                {
                    dto.IsMaintain = null;
                }
                entity.IsMaintain = dto.IsMaintain;//是否安排维护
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
                var entity_XJData = await _context.XJData.FirstOrDefaultAsync(u => u.Id == entity.XJDataID);
                entity_XJData.Gttime = DateTime.Now;
                entity_XJData.OverdueState = "未超期";

                entity.Gttime = DateTime.Now;
                // 查出巡检用户下具体车队的数据
                var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId);
                //查出巡检用户数据
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCdeInfo.XJUserId);
                //此异常数据是否需要维护
                if (dto.IsFollow == "是")
                {
                    //判断维护跟进中是否已经存在此车，不存在就添加，存在则更新此条数据
                    //var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum && u.CarAbnormal_ID == entity.Id);
                    var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum && u.CarAbnormal_ID == entity.Id);
                    if (entity_MaintainData == null)
                    {
                        // 需要维护保存到“维护跟进”
                        MaintainDataAddDto MaintainDataDto = new MaintainDataAddDto()
                        {
                            IsMaintain = dto.IsMaintain,  //是否安排维护
                            Area = dto.Area,//维护区域
                            Maintainlevel = dto.Maintainlevel,//维护级别
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类别
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate,//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            AbnormalType = dto.AbnormalType,//异常类型
                            troubleMess = entity.FaultDescription,//故障描述
                            //maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName,//维护跟进情况
                            maintainMess = entity.FollowUp,//维护跟进情况
                            Remarks = entity.Remarks,//备注
                            DutyMan = dto.PersonLiable,//责任人
                            WorkMan = dto.JFOne,//技服
                            WorkMan1 = dto.JFTwo,//技服1
                            MaintainDate = dto.MaintainDate,//维护时间
                            CarAbnormal_ID = entity.Id,//异常表ID

                            IsOver = "未完成",//未完成

                            MaintainMatter = dto.MaintainCarefulMatter,//维护注意事项

                            BossTel = dto.BossTel,//老板电话
                            MotorCadeTel = dto.MotorCadeTel,//车队电话
                            DriverTel = dto.DriverTel,//司机电话
                            ThisContact = dto.ThisContact,//本次联系人
                            thisDriverTel = dto.thisDriverTel,//联系人电话
                        };
                        var entity_MaintainDataDto = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(MaintainDataDto);
                        entity_MaintainDataDto.Init();
                        if (entity_User != null)
                        {
                            entity_MaintainDataDto.Creator = entity_User.RealName;
                            entity_MaintainDataDto.Recorder = entity_User.RealName;
                        }
                        _context.MaintainData.Add(entity_MaintainDataDto);
                    }
                    else
                    {
                        //存在则更新此条数据
                        //----维护跟进-----
                        entity_MaintainData.IsMaintain = dto.IsMaintain;  //是否安排维护
                        entity_MaintainData.Area = dto.Area;//维护区域
                        entity_MaintainData.Maintainlevel = dto.Maintainlevel;//维护级别
                        entity_MaintainData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_MaintainData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_MaintainData.CostomerType = entity_XJUser.UserType;//客户类别
                        entity_MaintainData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_MaintainData.CarNum = entity.CarNum;//车牌号
                        entity_MaintainData.CarNumber = entity.CarNumber;//自编号
                        entity_MaintainData.AbnormalTime = entity.AbnormalDate;//异常时间
                        entity_MaintainData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_MaintainData.AbnormalType = dto.AbnormalType;//异常类型
                        entity_MaintainData.troubleMess = entity.FaultDescription;//故障描述
                        //entity_MaintainData.maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName;//维护跟进情况
                        entity_MaintainData.maintainMess = entity.FollowUp;//维护跟进情况
                        entity_MaintainData.Remarks = entity.Remarks;//备注
                        entity_MaintainData.UpdateTime = DateTime.Now;//更新的时间
                        entity_MaintainData.DutyMan = dto.PersonLiable;//责任人
                        entity_MaintainData.WorkMan = dto.JFOne;//技服
                        entity_MaintainData.WorkMan1 = dto.JFTwo;//技服1
                        entity_MaintainData.MaintainDate = dto.MaintainDate;//维护日期
                        entity_MaintainData.CarAbnormal_ID = entity.Id;//异常表ID
                        entity_MaintainData.MaintainMatter = dto.MaintainCarefulMatter;//维护注意事项
                        entity_MaintainData.IsOver = "未完成";//技术是否完成
                        entity_MaintainData.BossTel = dto.BossTel;//老板电话
                        entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//车队电话
                        entity_MaintainData.DriverTel = dto.DriverTel;//司机电话
                        entity_MaintainData.ThisContact = dto.ThisContact;//本次联系人
                        entity_MaintainData.thisDriverTel = dto.thisDriverTel;//联系人电话
                    }

                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = dto.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = entity_XJData.XJDate,//巡检时间
                            troubleMess = entity.FaultDescription,//故障描述
                            //connectMess = entity.CommunicationSituation,//维护跟进情况
                            //connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n",//首次加不拼上次
                            ContactMan = entity.ThisContact,//联系人
                            ContactTel = entity.thisDriverTel,//联系人电话
                            XJAreaName = entity_User.JFArea,//所属巡检区域
                            XJMan = entity_User.RealName,//巡检员
                            Remarks = entity.Remarks,//备注
                            CarAbnormal_ID = entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = entity_XJData.Id,//巡检表ID
                        };

                        //当车辆没有异常时间时
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  "  + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = dto.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述
                                                                                   //entity_HistoryXJData.connectMess = entity.CommunicationSituation;//维护跟进情况
                                                                                   //entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n";//再次就拼上次的一起
                        entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity_User.JFArea;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity_User.RealName;//巡检员
                        entity_HistoryXJData.Remarks = entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID

                        //当车辆没有异常时间时
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            //再次就拼接加上一次
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            //再次就拼接加上一次
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
                else
                {
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum && u.CarAbnormal_ID == entity.Id);
                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = dto.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = entity_XJData.XJDate,//巡检时间
                            troubleMess = entity.FaultDescription,//故障描述
                                                                  //connectMess = entity.CommunicationSituation,//维护跟进情况

                            //connectMess = /*entity_HistoryXJData.connectMess +*/  DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n",
                            ContactMan = entity.ThisContact,//联系人
                            ContactTel = entity.thisDriverTel,//联系人电话
                            XJAreaName = entity_User.JFArea,//所属巡检区域
                            XJMan = entity_User.RealName,//巡检员
                            Remarks = entity.Remarks,//备注
                            CarAbnormal_ID = entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = entity_XJData.Id,//巡检表ID
                        };

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = dto.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述
                                                                                   //entity_HistoryXJData.connectMess = entity.CommunicationSituation;//维护跟进情况
                                                                                   //entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n";
                        entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity_User.JFArea;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity_User.RealName;//巡检员
                        entity_HistoryXJData.Remarks = entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
            }
            else
            {

                String result4 = await _SysService.GetCustomer(dto.CUSTOMER_ID);
                JObject json4 = (JObject)JsonConvert.DeserializeObject(result4);
                //获取最新名称
                var CostomerName = json4["data"][0]["CUSTOMER_NAME"].ToString();
                //此异常数据是否需要维护
                if (dto.IsFollow == "是")
                {
                    //判断维护进中是否已经存在此车，不存在就添加，存在则更新此条数据
                    var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                    if (entity_MaintainData == null)
                    {
                        // 需要维护保存到“维护跟进”
                        MaintainDataAddDto MaintainDataDto = new MaintainDataAddDto()
                        {
                            IsMaintain = dto.IsMaintain,  //是否安排维护
                            Maintainlevel = dto.Maintainlevel,//维护级别
                            Area = dto.Area,//维护区域
                            CostomerName = CostomerName,//客户名称
                            CostomerLevel = "",//客户级别
                            CostomerType = "",//客户类别
                            MotorCadeName = dto.MotorCadeName,//车队名称
                            CarNum = dto.CarNum,//车牌号
                            CarNumber = dto.CarNumber,//自编号
                            AbnormalTime = dto.AbnormalDate,//异常时间
                            AbnormalDate = dto.AbnormalDuration.ToString(),//异常时长
                            AbnormalType = dto.AbnormalType,//异常类型
                            troubleMess = dto.FaultDescription,//故障描述
                            //maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName,//维护跟进情况
                            maintainMess = dto.FollowUp,//维护跟进情况
                            Remarks = dto.Remarks,//备注
                            DutyMan = dto.PersonLiable,//责任人
                            WorkMan = dto.JFOne,//技服
                            WorkMan1 = dto.JFTwo,//技服1
                            MaintainDate = dto.MaintainDate,//维护时间
                            CarAbnormal_ID = "",//异常表ID

                            IsOver = "未完成",

                            MaintainMatter = dto.MaintainCarefulMatter,//维护注意事项

                            BossTel = dto.BossTel,//老板电话
                            MotorCadeTel = dto.MotorCadeTel,//车队电话
                            DriverTel = dto.DriverTel,//司机电话
                            ThisContact = dto.ThisContact,//本次联系人
                            thisDriverTel = dto.thisDriverTel,//联系人电话
                        };
                        var entity_MaintainDataDto = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(MaintainDataDto);
                        entity_MaintainDataDto.Init();
                        if (entity_User != null)
                        {
                            entity_MaintainDataDto.Creator = entity_User.RealName;
                            entity_MaintainDataDto.Recorder = entity_User.RealName;
                        }
                        _context.MaintainData.Add(entity_MaintainDataDto);
                    }
                    else
                    {
                        //存在则更新此条数据
                        //----维护跟进-----
                        entity_MaintainData.IsMaintain = dto.IsMaintain;  //是否安排维护
                        entity_MaintainData.Area = dto.Area;//维护区域
                        entity_MaintainData.Maintainlevel = dto.Maintainlevel;//维护级别
                        entity_MaintainData.CostomerName = CostomerName;//客户名称
                        entity_MaintainData.CostomerLevel = "";//客户级别
                        entity_MaintainData.CostomerType = "";//客户类别
                        entity_MaintainData.MotorCadeName = dto.MotorCadeName;//车队名称
                        entity_MaintainData.CarNum = dto.CarNum;//车牌号
                        entity_MaintainData.CarNumber = dto.CarNumber;//自编号
                        entity_MaintainData.AbnormalTime = dto.AbnormalDate;//异常时间
                        entity_MaintainData.AbnormalDate = dto.AbnormalDuration.ToString();//异常时长
                        entity_MaintainData.AbnormalType = dto.AbnormalType;//异常类型
                        entity_MaintainData.troubleMess = dto.FaultDescription;//故障描述
                        //entity_MaintainData.maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName;//维护跟进情况
                        entity_MaintainData.maintainMess = dto.FollowUp;//维护跟进情况
                        entity_MaintainData.Remarks = dto.Remarks;//备注
                        entity_MaintainData.UpdateTime = DateTime.Now;//更新的时间
                        entity_MaintainData.DutyMan = dto.PersonLiable;//责任人
                        entity_MaintainData.WorkMan = dto.JFOne;//技服
                        entity_MaintainData.WorkMan1 = dto.JFTwo;//技服1
                        entity_MaintainData.MaintainDate = dto.MaintainDate;//维护日期
                        entity_MaintainData.CarAbnormal_ID = "";//异常表ID
                        entity_MaintainData.MaintainMatter = dto.MaintainCarefulMatter;//维护注意事项
                        entity_MaintainData.IsOver = "未完成";//技术是否完成
                        entity_MaintainData.BossTel = dto.BossTel;//老板电话
                        entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//车队电话
                        entity_MaintainData.DriverTel = dto.DriverTel;//司机电话
                        entity_MaintainData.ThisContact = dto.ThisContact;//本次联系人
                        entity_MaintainData.thisDriverTel = dto.thisDriverTel;//联系人电话
                    }

                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = dto.AbnormalType,//异常类型
                            CostomerName = CostomerName,//客户名称
                            CostomerLevel = "",//客户级别
                            CostomerType = "",//客户类型
                            MotorCadeName = dto.MotorCadeName,//车队名称
                            CarNum = dto.CarNum,//车牌号
                            CarNumber = dto.CarNumber,//自编号
                            AbnormalTime = dto.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = dto.AbnormalDuration.ToString(),//异常时长
                            XJDate = DateTime.Now.ToString("yyyy-MM-dd"),//巡检时间
                            troubleMess = dto.FaultDescription,//故障描述
                            //connectMess = entity.CommunicationSituation,//维护跟进情况
                            //connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n",
                            ContactMan = dto.ThisContact,//联系人
                            ContactTel = dto.thisDriverTel,//联系人电话
                            XJAreaName = entity_User.JFArea,//所属巡检区域
                            XJMan = entity_User.RealName,//巡检员
                            Remarks = dto.Remarks,//备注
                            CarAbnormal_ID = "",//异常表ID
                            MtorCadeInfo_ID = "",//车队表ID
                            XJData_ID = "",//巡检表ID
                        };

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = dto.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = "";//客户级别
                        entity_HistoryXJData.CostomerType = "";//客户类型
                        entity_HistoryXJData.MotorCadeName = dto.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = dto.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = dto.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = dto.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = dto.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = DateTime.Now.ToString("yyyy-MM-dd");//巡检时间
                        entity_HistoryXJData.troubleMess = dto.FaultDescription;//故障描述
                        //entity_HistoryXJData.connectMess = entity.CommunicationSituation;//维护跟进情况
                        //entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n";
                        entity_HistoryXJData.ContactMan = dto.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = dto.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity_User.JFArea;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity_User.RealName;//巡检员
                        entity_HistoryXJData.Remarks = dto.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = "";//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = "";//车队表ID
                        entity_HistoryXJData.XJData_ID = "";//巡检表ID

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
                else
                {
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = dto.AbnormalType,//异常类型
                            CostomerName = CostomerName,//客户名称
                            CostomerLevel = "",//客户级别
                            CostomerType = "",//客户类型
                            MotorCadeName = dto.MotorCadeName,//车队名称
                            CarNum = dto.CarNum,//车牌号
                            CarNumber = dto.CarNumber,//自编号
                            AbnormalTime = dto.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = dto.AbnormalDuration.ToString(),//异常时长
                            XJDate = DateTime.Now.ToString("yyyy-MM-dd"),//巡检时间
                            troubleMess = dto.FaultDescription,//故障描述
                            //connectMess = entity.CommunicationSituation,//维护跟进情况
                            //以下注释由lxw于2022/4/1注释,重复赋值，下面有
                            //connectMess = /*entity_HistoryXJData.connectMess +*/  DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n",
                            ContactMan = dto.ThisContact,//联系人
                            ContactTel = dto.thisDriverTel,//联系人电话
                            XJAreaName = entity_User.JFArea,//所属巡检区域
                            XJMan = entity_User.RealName,//巡检员
                            Remarks = dto.Remarks,//备注
                            CarAbnormal_ID = "",//异常表ID
                            MtorCadeInfo_ID = "",//车队表ID
                            XJData_ID = "",//巡检表ID
                        };

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = dto.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = "";//客户级别
                        entity_HistoryXJData.CostomerType = "";//客户类型
                        entity_HistoryXJData.MotorCadeName = dto.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = dto.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = "";//自编号
                        entity_HistoryXJData.AbnormalTime = dto.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = dto.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = DateTime.Now.ToString("yyyy-MM-dd");//巡检时间
                        entity_HistoryXJData.troubleMess = dto.FaultDescription;//故障描述
                        //entity_HistoryXJData.connectMess = entity.CommunicationSituation;//维护跟进情况
                        //以下注释由lxw于2022/4/1注释,重复赋值，下面有
                        //entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n";
                        entity_HistoryXJData.ContactMan = dto.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = dto.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity_User.JFArea;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity_User.RealName;//巡检员
                        entity_HistoryXJData.Remarks = dto.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = "";//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = "";//车队表ID
                        entity_HistoryXJData.XJData_ID = "";//巡检表ID

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
            }

            //大于0返回true，否则返回false
            var addedMaintainData = _context.ChangeTracker.Entries<MaintainDataEntity>()
                .Where(e => e.State == Microsoft.EntityFrameworkCore.EntityState.Added)
                .Select(e => e.Entity)
                .ToList();

            var saveSuccess = await _context.SaveChangesAsync() > 0;

            if (saveSuccess && addedMaintainData.Any())
            {
                // 扫描维护单异常（收集所有新添加的维护单）
                try
                {
                    if (addedMaintainData.Count == 1)
                    {
                        var addedMaintainDataFirst = addedMaintainData.First();
                        await _abnormalPoolService.ScanMaintainNewAbnormalAsync(addedMaintainDataFirst);

                        if (dto.IsMaintain != "已安排")
                        {
                            string notificationType = "MaintainAdd";
                            var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                            if (config != null && config.Users != null && config.Users.Any())
                            {
                                string xJAreaName = null;
                                if (!string.IsNullOrWhiteSpace(addedMaintainDataFirst.Area))
                                {
                                    var distArea = await _context.DistributionArea
                                        .FirstOrDefaultAsync(x => !x.IsDeleted && addedMaintainDataFirst.Area.Contains(x.AreaName));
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
                                            .Replace("{Bussiness}", addedMaintainDataFirst.Bussiness ?? "")
                                            .Replace("{Costomerunit}", addedMaintainDataFirst.CostomerName ?? "")
                                            .Replace("{Area}", addedMaintainDataFirst.Area ?? "");
                                await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                            }
                        }
                    }
                    else
                    {
                        await _abnormalPoolService.BatchScanMaintainNewAbnormalAsync(addedMaintainData);
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响主流程
                }
            }

            return saveSuccess;
        }

        /// 根据多个id主键查询模型（批量处理）
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CarAbnormalDto> FindAsyncAll(string id)
        {
            CarAbnormalDto reurundto = new CarAbnormalDto();
            //实例化实体
            CarAbnormalEntity CarAbnormalET = new CarAbnormalEntity();

            //多个id
            if (id.IndexOf(',') != -1)
            {
                string[] strArr = id.Split(',');//根据逗号分隔字符串                                       
                var queryList = await _context.CarAbnormal.Where(x => !x.IsDeleted && x.CarNum != null && strArr.Contains(x.Id)).ToListAsync();//数组 Contains 包含
                                                                                    //循环拼接
                var ids = "";//id
                var CarNum = "";//车牌号

                var Business = "";//业务负责人
                var MotorCadeName = "";//车队名称
                var MotorCadeTel = "";
                var BossTel = "";
                var DriverTel = "";
                var MotorCadeInfoId = "";
                foreach (var item in queryList)
                {
                    ids += item.Id + ",";
                    CarNum += item.CarNum + ",";

                    //var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == item.Id);
                    var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == item.MotorCadeInfoId);
                    var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);
                    var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == item.CarNum);

                    Business = entity_XJUser.Business;
                    MotorCadeName = entity_MotorCadeInfo.MotorCadeName;
                    MotorCadeTel = item.MotorCadeInfo.MotorCadeTel;
                    BossTel = item.MotorCadeInfo.XJUser.BossTel;
                    if (entity_CarInfo != null)
                    {
                        DriverTel = entity_CarInfo.DriverTel;
                    }
                    MotorCadeInfoId = item.MotorCadeInfoId;
                }
                CarAbnormalET.Id = ids;
                CarAbnormalET.CarNum = CarNum;
                var dto = _mapper.Map<CarAbnormalEntity, CarAbnormalDto>(CarAbnormalET);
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
                var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == id);
                var dto = _mapper.Map<CarAbnormalEntity, CarAbnormalDto>(entity);

                var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId);
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);
                //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => u.TerminalID == entity.TerminalID);
                var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == entity.CarNum);

                //车队表
                dto.Business = entity.MotorCadeInfo.XJUser.Business;
                dto.MotorCadeName = entity.MotorCadeInfo.MotorCadeName;
                dto.MotorCadeTel = entity.MotorCadeInfo.MotorCadeTel;
                dto.BossTel = entity.MotorCadeInfo.XJUser.BossTel;
                if (entity_CarInfo != null)
                {
                    dto.DriverTel = entity_CarInfo.DriverTel;
                }
                reurundto = dto;
            }



            return reurundto;
        }

        /// <summary>
        /// 更新：(批量处理)
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsyncAll(CarAbnormalUpdateDto dto)
        {
            //获取当前操作人（当前登录用户）
            var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);

            //根据逗号分隔字符串,判断是更新单个还是多个
            if (dto.Id.IndexOf(',') != -1)
            {
                List<String> strArr = dto.Id.Split(',').ToList();//根据逗号分隔字符串
                                                                 //根据id查出相应的数据
                foreach (var item in strArr)
                {
                    var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == item);
                    var AbnormalTime = entity.AbnormalDate.ToString();//异常时间【用来拼接跟进的情况】

                    entity.Remarks = dto.Remarks;//备注

                    //本次跟进情况，内容累加
                    if (string.IsNullOrEmpty(AbnormalTime))
                    {
                        //此次 = 上次 + 拼好的这次
                        entity.FollowUp = entity.FollowUp + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }
                    else
                    {
                        //此次 = 上次 + 拼好的这次
                        entity.FollowUp = entity.FollowUp + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }

                    //判断故障描述表中是否已经存在相对应的描述
                    //以下代码于2022/4/1注释，故障描述不弄成下拉框选择了，所以不需要存库！！! lxw注
                    /*var entity_FaultDescription = await _context.FaultDescription.FirstOrDefaultAsync(u => u.FaultDescription == dto.FaultDescription);
                    if (entity_FaultDescription == null)
                    {//如果表中不存在此描述，则新增
                        FaultDescriptionAddDto FaultDescriptionAdd = new FaultDescriptionAddDto()
                        {
                            FaultDescription = dto.FaultDescription
                        };
                        var ETFaultDescription = _mapper.Map<FaultDescriptionAddDto, FaultDescriptionEntity>(FaultDescriptionAdd);
                        ETFaultDescription.Init();
                        var CommitFaultDescription = _context.FaultDescription.Add(ETFaultDescription);
                    }*/

                    entity.FaultDescription = dto.FaultDescription;//故障描述
                    entity.ThisContact = dto.ThisContact;//本次联系人
                    entity.thisDriverTel = dto.thisDriverTel;//联系人电话
                    entity.CommunicationSituation = dto.CommunicationSituation;//沟通情况
                    entity.XJStopDays = dto.XJStopDays;//巡检停止天数
                    entity.IsFollow = dto.IsFollow;//是否需要维护
                    entity.IsMaintain = dto.IsMaintain;//是否安排维护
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
                    var entity_XJData = await _context.XJData.FirstOrDefaultAsync(u => u.Id == entity.XJDataID);
                    entity_XJData.Gttime = DateTime.Now;
                    entity_XJData.OverdueState = "未超期";
                    entity.Gttime = DateTime.Now;
                    // 查出巡检用户下具体车队的数据
                    var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId);
                    //查出巡检用户数据
                    var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCdeInfo.XJUserId);
                    //此异常数据是否需要维护
                    if (dto.IsFollow == "是")
                    {
                        //判断维护进中是否已经存在此车，不存在就添加，存在则更新此条数据
                        var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                        var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                        if (entity_MaintainData == null)
                        {
                            // 需要维护保存到“维护跟进”跟“历史巡检数据”
                            MaintainDataAddDto MaintainDataDto = new MaintainDataAddDto()
                            {
                                IsMaintain = dto.IsMaintain,  //是否安排维护
                                Maintainlevel = dto.Maintainlevel,//维护等级
                                Area = dto.Area,//维护区域
                                CostomerName = entity_XJUser.CostomerName,//客户名称
                                CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                                CostomerType = entity_XJUser.UserType,//客户类型
                                MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                                CarNum = entity.CarNum,//车牌号
                                CarNumber = entity.CarNumber,//自编号
                                AbnormalTime = entity.AbnormalDate,//异常时间
                                AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                                AbnormalType = entity.AbnormalType,//异常类型
                                troubleMess = entity.FaultDescription,//故障描述
                                                                      //maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName,//维护跟进情况
                                maintainMess = entity.FollowUp,//维护跟进情况
                                Remarks = entity.Remarks,//备注
                                DutyMan = dto.PersonLiable,//责任人
                                WorkMan = dto.JFOne,//技服
                                WorkMan1 = dto.JFTwo,//技服1
                                MaintainDate = dto.MaintainDate,//维护时间
                                CarAbnormal_ID = entity.Id,//异常表ID

                                IsOver = "未完成",
                                BossTel = dto.BossTel,//老板电话
                                MotorCadeTel = dto.MotorCadeTel,//车队电话
                                DriverTel = dto.DriverTel,//司机电话
                                ThisContact = dto.ThisContact,//本次联系人
                                thisDriverTel = dto.thisDriverTel,//联系人电话
                            };
                            var entity_MaintainDataDto = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(MaintainDataDto);
                            entity_MaintainDataDto.Init();
                            if(entity_User != null)
                            {
                                entity_MaintainDataDto.Creator = entity_User.RealName;
                                entity_MaintainDataDto.Recorder = entity_User.RealName;
                            } 
                            _context.MaintainData.Add(entity_MaintainDataDto);

                        }
                        else
                        {
                            //存在则更新此条数据
                            //----维护跟进-----
                            entity_MaintainData.IsMaintain = dto.IsMaintain;  //是否安排维护
                            entity_MaintainData.Maintainlevel = dto.Maintainlevel;//维护等级
                            entity_MaintainData.Area = dto.Area;//维护区域
                            entity_MaintainData.CostomerName = entity_XJUser.CostomerName;//客户名称
                            entity_MaintainData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                            entity_MaintainData.CostomerType = entity_XJUser.UserType;//客户类型
                            entity_MaintainData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                            entity_MaintainData.CarNum = entity.CarNum;//车牌号
                            entity_MaintainData.CarNumber = entity.CarNumber;//自编号
                            entity_MaintainData.AbnormalTime = entity.AbnormalDate;//异常时间
                            entity_MaintainData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                            entity_MaintainData.AbnormalType = entity.AbnormalType;//异常类型
                            entity_MaintainData.troubleMess = entity.FaultDescription;//故障描述
                                                                                      //entity_MaintainData.maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName;//维护跟进情况
                            entity_MaintainData.maintainMess = entity.FollowUp;//维护跟进情况
                            entity_MaintainData.Remarks = entity.Remarks;//备注
                            entity_MaintainData.UpdateTime = DateTime.Now;//更新的时间
                            entity_MaintainData.DutyMan = dto.PersonLiable;//责任人
                            entity_MaintainData.WorkMan = dto.JFOne;//技服
                            entity_MaintainData.WorkMan1 = dto.JFTwo;//技服1
                            entity_MaintainData.MaintainDate = dto.MaintainDate;//维护日期
                            entity_MaintainData.CarAbnormal_ID = entity.Id;//异常表ID

                            entity_MaintainData.BossTel = dto.BossTel;//老板电话
                            entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//车队电话
                            entity_MaintainData.DriverTel = dto.DriverTel;//司机电话
                            entity_MaintainData.ThisContact = dto.ThisContact;//本次联系人
                            entity_MaintainData.thisDriverTel = dto.thisDriverTel;//联系人电话
                            entity_MaintainData.IsOver = "未完成";//技术是否完成
                        }

                        if (entity_HistoryXJData == null)
                        {
                            HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                            {
                                abnormalType = entity.AbnormalType,//异常类型
                                CostomerName = entity_XJUser.CostomerName,//客户名称
                                CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                                CostomerType = entity_XJUser.UserType,//客户类型
                                MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                                CarNum = entity.CarNum,//车牌号
                                CarNumber = entity.CarNumber,//自编号
                                AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                                AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                                XJDate = entity_XJData.XJDate,//巡检时间
                                troubleMess = entity.FaultDescription,//故障描述

                                //connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n",

                                //connectMess = entity.CommunicationSituation,//维护跟进情况
                                ContactMan = entity.ThisContact,//联系人
                                ContactTel = entity.thisDriverTel,//联系人电话
                                XJAreaName = entity.Area,//所属巡检区域
                                XJMan = entity.PersonLiable,//巡检员
                                Remarks = entity.Remarks,//备注
                                CarAbnormal_ID = entity.Id,//异常表ID
                                MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                                XJData_ID = entity_XJData.Id,//巡检表ID
                            };

                            //当车辆没有异常时间时
                            if (string.IsNullOrEmpty(AbnormalTime))
                            {
                                //首次加不拼上次
                                HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }
                            else
                            {
                                //首次加不拼上次
                                HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }

                            var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                            entity_HistoryXJDataDto.Init();
                            _context.HistoryXJData.Add(entity_HistoryXJDataDto);

                        }
                        else
                        {

                            //---历史巡检数据---
                            entity_HistoryXJData.abnormalType = entity.AbnormalType;//异常类型
                            entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                            entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                            entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                            entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                            entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                            entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                            entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                            entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                            entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                            entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述                                                 
                            //entity_HistoryXJData.connectMess = entity.CommunicationSituation;//维护跟进情况
                            //以下注释由lxw于2022/4/1注释，以下才是正确的修改（异常时间/当前处理时间 + 故障描述 + 沟通情况 + 处理人 + 当前时间）
                            //entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "\r\n";
                            entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                            entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                            entity_HistoryXJData.XJAreaName = entity.Area;//所属巡检区域
                            entity_HistoryXJData.XJMan = entity.PersonLiable;//巡检员
                            entity_HistoryXJData.Remarks = entity.Remarks;//备注
                            entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                            entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                            entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID

                            if (string.IsNullOrEmpty(AbnormalTime))
                            {
                                entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }
                            else
                            {
                                entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }
                        }
                    }
                    else
                    {
                        var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                        if (entity_HistoryXJData == null)
                        {
                            HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                            {
                                abnormalType = entity.AbnormalType,//异常类型
                                CostomerName = entity_XJUser.CostomerName,//客户名称
                                CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                                CostomerType = entity_XJUser.UserType,//客户类型
                                MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                                CarNum = entity.CarNum,//车牌号
                                CarNumber = entity.CarNumber,//自编号
                                AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                                AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                                XJDate = entity_XJData.XJDate,//巡检时间
                                troubleMess = entity.FaultDescription,//故障描述
                                ContactMan = entity.ThisContact,//联系人
                                ContactTel = entity.thisDriverTel,//联系人电话
                                XJAreaName = entity.Area,//所属巡检区域
                                XJMan = entity.PersonLiable,//巡检员
                                Remarks = entity.Remarks,//备注
                                CarAbnormal_ID = entity.Id,//异常表ID
                                MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                                XJData_ID = entity_XJData.Id,//巡检表ID
                            };

                            //当车辆没有异常时间时
                            if (AbnormalTime == null || AbnormalTime == "")
                            {
                                //首次加不拼上次
                                HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }
                            else
                            {
                                //首次加不拼上次
                                HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }

                            var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                            entity_HistoryXJDataDto.Init();
                            _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                        }
                        else
                        {
                            //---历史巡检数据---
                            entity_HistoryXJData.abnormalType = entity.AbnormalType;//异常类型
                            entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                            entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                            entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                            entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                            entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                            entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                            entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                            entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                            entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                            entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述
                            entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                            entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                            entity_HistoryXJData.XJAreaName = entity.Area;//所属巡检区域
                            entity_HistoryXJData.XJMan = entity.PersonLiable;//巡检员
                            entity_HistoryXJData.Remarks = entity.Remarks;//备注
                            entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                            entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                            entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID

                            //判断异常时间是否为空
                            if (AbnormalTime == null || AbnormalTime == "")
                            {
                                entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }
                            else
                            {
                                entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                            }

                        }
                    }
                }
            }
            else
            {//单个时
             //根据id查出相应的数据
                var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == dto.Id);
                var AbnormalTime = entity.AbnormalDate.ToString();//异常时间【用来拼接跟进的情况】

                entity.Remarks = dto.Remarks;//备注

                //本次跟进情况，内容累加
                if (string.IsNullOrEmpty(AbnormalTime))
                {
                    //此次 = 上次 + 拼好的这次
                    entity.FollowUp = entity.FollowUp + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                }
                else
                {
                    //此次 = 上次 + 拼好的这次
                    entity.FollowUp = entity.FollowUp + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                }
                entity.FaultDescription = dto.FaultDescription;//故障描述
                entity.ThisContact = dto.ThisContact;//本次联系人
                entity.thisDriverTel = dto.thisDriverTel;//联系人电话
                entity.CommunicationSituation = dto.CommunicationSituation;//沟通情况
                entity.XJStopDays = dto.XJStopDays;//巡检停止天数
                entity.IsFollow = dto.IsFollow;//是否需要维护
                entity.IsMaintain = dto.IsMaintain;//是否安排维护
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
                var entity_XJData = await _context.XJData.FirstOrDefaultAsync(u => u.Id == entity.XJDataID);
                entity_XJData.Gttime = DateTime.Now;
                entity_XJData.OverdueState = "未超期";

                entity.Gttime = DateTime.Now;
                // 查出巡检用户下具体车队的数据
                var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId);
                //查出巡检用户数据
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCdeInfo.XJUserId);

                //此异常数据是否需要维护
                if (dto.IsFollow == "是")
                {
                    //判断维护进中是否已经存在此车，不存在就添加，存在则更新此条数据
                    var entity_MaintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                    if (entity_MaintainData == null)
                    {
                        // 需要维护保存到“维护跟进”跟“历史巡检数据”
                        MaintainDataAddDto MaintainDataDto = new MaintainDataAddDto()
                        {
                            IsMaintain = dto.IsMaintain,  //是否安排维护
                            Maintainlevel = dto.Maintainlevel,//维护等级
                            Area = dto.Area,//维护区域
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型 
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate,//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            AbnormalType = entity.AbnormalType,//异常类型
                            troubleMess = entity.FaultDescription,//故障描述
                                                                  //maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName,//维护跟进情况
                            maintainMess = entity.FollowUp,//维护跟进情况
                            Remarks = entity.Remarks,//备注
                            DutyMan = dto.PersonLiable,//责任人
                            WorkMan = dto.JFOne,//技服
                            WorkMan1 = dto.JFTwo,//技服1
                            MaintainDate = dto.MaintainDate,//维护时间
                            CarAbnormal_ID = entity.Id,//异常表ID
                            IsOver = "未完成",
                            BossTel = dto.BossTel,//老板电话
                            MotorCadeTel = dto.MotorCadeTel,//车队电话
                            DriverTel = dto.DriverTel,//司机电话
                            ThisContact = dto.ThisContact,//本次联系人
                            thisDriverTel = dto.thisDriverTel,//联系人电话
                        };
                        var entity_MaintainDataDto = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(MaintainDataDto);
                        entity_MaintainDataDto.Init();
                        if (entity_User != null)
                        {
                            entity_MaintainDataDto.Creator = entity_User.RealName;
                            entity_MaintainDataDto.Recorder = entity_User.RealName;
                        }
                        _context.MaintainData.Add(entity_MaintainDataDto);
                    }
                    else
                    {
                        //存在则更新此条数据
                        //----维护跟进-----
                        entity_MaintainData.IsMaintain = dto.IsMaintain;  //是否安排维护
                        entity_MaintainData.Maintainlevel = dto.Maintainlevel;//维护等级
                        entity_MaintainData.Area = dto.Area;//维护区域
                        entity_MaintainData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_MaintainData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_MaintainData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_MaintainData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_MaintainData.CarNum = entity.CarNum;//车牌号
                        entity_MaintainData.CarNumber = entity.CarNumber;//自编号
                        entity_MaintainData.AbnormalTime = entity.AbnormalDate;//异常时间
                        entity_MaintainData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_MaintainData.AbnormalType = entity.AbnormalType;//异常类型
                        entity_MaintainData.troubleMess = entity.FaultDescription;//故障描述
                                                                                  //entity_MaintainData.maintainMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + entity.CommunicationSituation + "|" + entity_User.RealName;//维护跟进情况
                        entity_MaintainData.maintainMess = entity.FollowUp;//维护跟进情况
                        entity_MaintainData.Remarks = entity.Remarks;//备注
                        entity_MaintainData.UpdateTime = DateTime.Now;//更新的时间
                        entity_MaintainData.DutyMan = dto.PersonLiable;//责任人
                        entity_MaintainData.WorkMan = dto.JFOne;//技服
                        entity_MaintainData.WorkMan1 = dto.JFTwo;//技服1
                        entity_MaintainData.MaintainDate = dto.MaintainDate;//维护日期
                        entity_MaintainData.CarAbnormal_ID = entity.Id;//异常表ID

                        entity_MaintainData.BossTel = dto.BossTel;//老板电话
                        entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//车队电话
                        entity_MaintainData.DriverTel = dto.DriverTel;//司机电话
                        entity_MaintainData.ThisContact = dto.ThisContact;//本次联系人
                        entity_MaintainData.thisDriverTel = dto.thisDriverTel;//联系人电话
                        entity_MaintainData.IsOver = "未完成";//技术是否完成
                    }

                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = entity.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = entity_XJData.XJDate,//巡检时间
                            troubleMess = entity.FaultDescription,//故障描述                       
                            ContactMan = entity.ThisContact,//联系人
                            ContactTel = entity.thisDriverTel,//联系人电话
                            XJAreaName = entity.Area,//所属巡检区域
                            XJMan = entity.PersonLiable,//巡检员
                            Remarks = entity.Remarks,//备注
                            CarAbnormal_ID = entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = entity_XJData.Id,//巡检表ID
                        };

                        //当车辆没有异常时间时
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = entity.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述
                        entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity.Area;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity.PersonLiable;//巡检员
                        entity_HistoryXJData.Remarks = entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID

                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
                else
                {
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == entity.Id);
                    if (entity_HistoryXJData == null)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = entity.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = entity.CarNum,//车牌号
                            CarNumber = entity.CarNumber,//自编号
                            AbnormalTime = entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = entity_XJData.XJDate,//巡检时间
                            troubleMess = entity.FaultDescription,//故障描述
                            ContactMan = entity.ThisContact,//联系人
                            ContactTel = entity.thisDriverTel,//联系人电话
                            XJAreaName = entity.Area,//所属巡检区域
                            XJMan = entity.PersonLiable,//巡检员
                            Remarks = entity.Remarks,//备注
                            CarAbnormal_ID = entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = entity_XJData.Id,//巡检表ID
                        };

                        //当车辆没有异常时间时
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  "  + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            //首次加不拼上次
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }

                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = entity.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = entity_XJData.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = entity.FaultDescription;//故障描述
                        entity_HistoryXJData.ContactMan = entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = entity.Area;//所属巡检区域
                        entity_HistoryXJData.XJMan = entity.PersonLiable;//巡检员
                        entity_HistoryXJData.Remarks = entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = entity_XJData.Id;//巡检表ID
                        //判断异常时间是否为空
                        if (AbnormalTime == null || AbnormalTime == "")
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.FaultDescription + "  |  " + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + dto.FaultDescription + "  |  "  + dto.CommunicationSituation + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }
                }
            }
            //大于0返回true，否则返回false
            var addedMaintainData3 = _context.ChangeTracker.Entries<MaintainDataEntity>()
                .Where(e => e.State == Microsoft.EntityFrameworkCore.EntityState.Added)
                .Select(e => e.Entity)
                .ToList();

            var saveSuccess3 = await _context.SaveChangesAsync() > 0;

            if (saveSuccess3 && addedMaintainData3.Any())
            {
                // 扫描维护单异常（收集所有新添加的维护单）
                try
                {
                    if (addedMaintainData3.Count == 1)
                    {
                        var addedMaintainDataFirst = addedMaintainData3.First();
                        await _abnormalPoolService.ScanMaintainNewAbnormalAsync(addedMaintainDataFirst);

                        if (dto.IsMaintain != "已安排")
                        {
                            string notificationType = "MaintainAdd";
                            var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                            if (config != null && config.Users != null && config.Users.Any())
                            {
                                string xJAreaName = null;
                                if (!string.IsNullOrWhiteSpace(addedMaintainDataFirst.Area))
                                {
                                    var distArea = await _context.DistributionArea
                                        .FirstOrDefaultAsync(x => !x.IsDeleted && addedMaintainDataFirst.Area.Contains(x.AreaName));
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
                                            .Replace("{Bussiness}", addedMaintainDataFirst.Bussiness ?? "")
                                            .Replace("{Costomerunit}", addedMaintainDataFirst.CostomerName ?? "")
                                            .Replace("{Area}", addedMaintainDataFirst.Area ?? "");
                                await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                            }
                        }
                    }
                    else
                    {
                        await _abnormalPoolService.BatchScanMaintainNewAbnormalAsync(addedMaintainData3);
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响主流程
                }
            }

            return saveSuccess3;
        }

        /// <summary>
        /// 登记历史巡检正常车辆
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        public async Task<bool> AddToHistoryXJNormal(string id, string userid)
        {
            var xjdataEntity = _context.XJData.FirstOrDefault(x => !x.IsDeleted && x.Id == id);
            var dbSet = _context.HistoryXJNormal;
            var entity_User = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.Id == userid);
            HistoryXJNormalEntity entity = new HistoryXJNormalEntity();
            var carsCount = _context.CarAbnormal.Where(item => !item.IsDeleted && item.XJDataID == id).Count();
            var now = DateTime.Now;
            bool flag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (null != xjdataEntity)
                {
                    entity.Id = Guid.NewGuid().ToString("N");
                    entity.Creator = entity_User.LoginName;
                    entity.CreateDateTime = now;
                    entity.XJDateTime = now;
                    entity.XJPerson = entity_User.LoginName;
                    entity.CostomerName = xjdataEntity.CostomerName;
                    entity.CostomerLevel = xjdataEntity.CostomerLevel;
                    entity.CostomerType = xjdataEntity.CostomerType;
                    entity.MotorCadeInfoName = xjdataEntity.MotorCadeName;
                    entity.Account = xjdataEntity.LoginName;
                    entity.CarsCount = carsCount;
                    entity.XJSituation = "所有车辆正常";
                    entity.XJAreaName = xjdataEntity.XJAreaName;
                    xjdataEntity.Gttime = now;
                }
                dbSet.Add(entity);

                #region-----以下代码于2022/3/31由lxw补充-----------
                var query = _context.CarAbnormal.Where(item => !item.IsDeleted && item.XJDataID == id);
                List<string> ids = query.Select(c => c.Id).ToList();
                foreach (var item in ids)
                {
                    var carAbnormal_entity = await _context.CarAbnormal.FirstOrDefaultAsync(x => x.Id == item);
                    var AbnormalTime = carAbnormal_entity.AbnormalDate.ToString();//异常时间【用来拼接跟进的情况】

                    //本次跟进情况，内容累加
                    if (string.IsNullOrEmpty(AbnormalTime))
                    {
                        //此次 = 上次 + 拼好的这次
                        carAbnormal_entity.FollowUp = carAbnormal_entity.FollowUp + DateTime.Now.ToString("yyyy-MM-dd") +  "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }
                    else
                    {
                        //此次 = 上次 + 拼好的这次
                        carAbnormal_entity.FollowUp = carAbnormal_entity.FollowUp + AbnormalTime + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }

                    // 查出巡检用户下具体车队的数据
                    var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == carAbnormal_entity.MotorCadeInfoId);
                    //查出巡检用户数据
                    var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCdeInfo.XJUserId);
                    //查出历史巡检数据
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == carAbnormal_entity.Id);

                    if (null == entity_HistoryXJData)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = carAbnormal_entity.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = carAbnormal_entity.CarNum,//车牌号
                            CarNumber = carAbnormal_entity.CarNumber,//自编号
                            AbnormalTime = carAbnormal_entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = carAbnormal_entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = xjdataEntity.XJDate,//巡检时间
                            troubleMess = "正常在线",//故障描述
                            ContactMan = carAbnormal_entity.ThisContact,//联系人
                            ContactTel = carAbnormal_entity.thisDriverTel,//联系人电话
                            XJAreaName = carAbnormal_entity.Area,//所属巡检区域
                            XJMan = carAbnormal_entity.PersonLiable,//巡检员
                            Remarks = carAbnormal_entity.Remarks,//备注
                            CarAbnormal_ID = carAbnormal_entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = xjdataEntity.Id,//巡检表ID
                        };

                        if (string.IsNullOrEmpty(AbnormalTime))
                        {
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " +  "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = carAbnormal_entity.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = carAbnormal_entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = carAbnormal_entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = carAbnormal_entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = carAbnormal_entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = xjdataEntity.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = "正常在线";//故障描述                                                 
                        entity_HistoryXJData.ContactMan = carAbnormal_entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = carAbnormal_entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = carAbnormal_entity.Area;//所属巡检区域
                        entity_HistoryXJData.XJMan = carAbnormal_entity.PersonLiable;//巡检员
                        entity_HistoryXJData.Remarks = carAbnormal_entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = carAbnormal_entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = xjdataEntity.Id;//巡检表ID  

                        if (string.IsNullOrEmpty(AbnormalTime))
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }

                }
                #endregion
                flag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return flag;
        }

        /// <summary>
        /// 账号下登记历史巡检正常车辆
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        public async Task<bool> AddToHistoryXJNormal_Account(string id, string userid)
        {
            //查询巡检数据
            var xjUserdbSet = _context.XJUser;
            var query = xjUserdbSet.Where(item => !item.IsDeleted && item.XJModel == "账号").ToList();
            var dbset_motorcade = _context.MotorCadeInfo;
            var query_motorcade = dbset_motorcade.Where(x => !x.IsDeleted && query.Contains(xjUserdbSet.FirstOrDefault(z => z.Id == x.XJUserId)));

            var dbSet_XJData = _context.XJData;
            var query_XJData = dbSet_XJData.Where(item => !item.IsDeleted && query_motorcade.Contains(dbset_motorcade.FirstOrDefault(x => x.Id == item.MotorCadeid)));

            var xjdataEntity = query_XJData.FirstOrDefault(x => x.Id == id);
            var CostomerName = xjdataEntity.CostomerName;
            var XJDataCostomerName = _context.XJData.Where(item => !item.IsDeleted && item.CostomerName == CostomerName);
            List<string> XJdataID = new List<string>();
            string[] ids;
            foreach (var item in XJDataCostomerName)
            {
                XJdataID.Add(item.Id);

            }
            ids = XJdataID.ToArray();
            var dbSet = _context.HistoryXJNormal;
            var entity_User = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.Id == userid);
            HistoryXJNormalEntity entity = new HistoryXJNormalEntity();
            var carsCount = _context.CarAbnormal.Where(item => !item.IsDeleted && ids.Contains(item.XJDataID)).Count();
            var now = DateTime.Now;
            bool flag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (null != xjdataEntity)
                {
                    entity.Id = Guid.NewGuid().ToString("N");
                    entity.Creator = entity_User.LoginName;
                    entity.CreateDateTime = now;
                    entity.XJDateTime = now;
                    entity.XJPerson = entity_User.LoginName;
                    entity.CostomerName = xjdataEntity.CostomerName;
                    entity.CostomerLevel = xjdataEntity.CostomerLevel;
                    entity.CostomerType = xjdataEntity.CostomerType;
                    entity.MotorCadeInfoName = xjdataEntity.MotorCadeName;
                    entity.Account = xjdataEntity.LoginName;
                    entity.CarsCount = carsCount;
                    entity.XJSituation = "所有车辆正常";
                    entity.XJAreaName = xjdataEntity.XJAreaName;
                    xjdataEntity.Gttime = now;
                }
                dbSet.Add(entity);

                #region-----以下代码于2022/4/1由lxw补充-----------
                var query_carAbnormal = _context.CarAbnormal.Where(item => !item.IsDeleted && ids.Contains(item.XJDataID));
                List<string> carAbnormal_ids = query_carAbnormal.Select(c => c.Id).ToList();
                foreach (var item in carAbnormal_ids)
                {
                    var carAbnormal_entity = await _context.CarAbnormal.FirstOrDefaultAsync(x => x.Id == item);
                    var AbnormalTime = carAbnormal_entity.AbnormalDate.ToString();//异常时间【用来拼接跟进的情况】

                    //本次跟进情况，内容累加
                    if (string.IsNullOrEmpty(AbnormalTime))
                    {
                        //此次 = 上次 + 拼好的这次
                        carAbnormal_entity.FollowUp = carAbnormal_entity.FollowUp + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }
                    else
                    {
                        //此次 = 上次 + 拼好的这次
                        carAbnormal_entity.FollowUp = carAbnormal_entity.FollowUp + AbnormalTime + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                    }

                    // 查出巡检用户下具体车队的数据
                    var entity_MotorCdeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == carAbnormal_entity.MotorCadeInfoId);
                    //查出巡检用户数据
                    var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCdeInfo.XJUserId);
                    //查出历史巡检数据
                    var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == carAbnormal_entity.Id);

                    if (null == entity_HistoryXJData)
                    {
                        HistoryXJDataAddDto HistoryXJDataDto = new HistoryXJDataAddDto()
                        {
                            abnormalType = carAbnormal_entity.AbnormalType,//异常类型
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = entity_MotorCdeInfo.MotorCadeName,//车队名称
                            CarNum = carAbnormal_entity.CarNum,//车牌号
                            CarNumber = carAbnormal_entity.CarNumber,//自编号
                            AbnormalTime = carAbnormal_entity.AbnormalDate.ToString(),//异常时间
                            AbnormalDate = carAbnormal_entity.AbnormalDuration.ToString(),//异常时长
                            XJDate = xjdataEntity.XJDate,//巡检时间
                            troubleMess = "正常在线",//故障描述
                            ContactMan = carAbnormal_entity.ThisContact,//联系人
                            ContactTel = carAbnormal_entity.thisDriverTel,//联系人电话
                            XJAreaName = carAbnormal_entity.Area,//所属巡检区域
                            XJMan = carAbnormal_entity.PersonLiable,//巡检员
                            Remarks = carAbnormal_entity.Remarks,//备注
                            CarAbnormal_ID = carAbnormal_entity.Id,//异常表ID
                            MtorCadeInfo_ID = entity_MotorCdeInfo.Id,//车队表ID
                            XJData_ID = xjdataEntity.Id,//巡检表ID
                        };

                        if (string.IsNullOrEmpty(AbnormalTime))
                        {
                            HistoryXJDataDto.connectMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            HistoryXJDataDto.connectMess = AbnormalTime + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        var entity_HistoryXJDataDto = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(HistoryXJDataDto);
                        entity_HistoryXJDataDto.Init();
                        _context.HistoryXJData.Add(entity_HistoryXJDataDto);
                    }
                    else
                    {
                        //---历史巡检数据---
                        entity_HistoryXJData.abnormalType = carAbnormal_entity.AbnormalType;//异常类型
                        entity_HistoryXJData.CostomerName = entity_XJUser.CostomerName;//客户名称
                        entity_HistoryXJData.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                        entity_HistoryXJData.CostomerType = entity_XJUser.UserType;//客户类型
                        entity_HistoryXJData.MotorCadeName = entity_MotorCdeInfo.MotorCadeName;//车队名称
                        entity_HistoryXJData.CarNum = carAbnormal_entity.CarNum;//车牌号
                        entity_HistoryXJData.CarNumber = carAbnormal_entity.CarNumber;//自编号
                        entity_HistoryXJData.AbnormalTime = carAbnormal_entity.AbnormalDate.ToString();//异常时间
                        entity_HistoryXJData.AbnormalDate = carAbnormal_entity.AbnormalDuration.ToString();//异常时长
                        entity_HistoryXJData.XJDate = xjdataEntity.XJDate;//巡检时间
                        entity_HistoryXJData.troubleMess = "正常在线";//故障描述                                                 
                        entity_HistoryXJData.ContactMan = carAbnormal_entity.ThisContact;//联系人
                        entity_HistoryXJData.ContactTel = carAbnormal_entity.thisDriverTel;//联系人电话
                        entity_HistoryXJData.XJAreaName = carAbnormal_entity.Area;//所属巡检区域
                        entity_HistoryXJData.XJMan = carAbnormal_entity.PersonLiable;//巡检员
                        entity_HistoryXJData.Remarks = carAbnormal_entity.Remarks;//备注
                        entity_HistoryXJData.CarAbnormal_ID = carAbnormal_entity.Id;//异常表ID
                        entity_HistoryXJData.MtorCadeInfo_ID = entity_MotorCdeInfo.Id;//车队表ID
                        entity_HistoryXJData.XJData_ID = xjdataEntity.Id;//巡检表ID  

                        if (string.IsNullOrEmpty(AbnormalTime))
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                        else
                        {
                            entity_HistoryXJData.connectMess = entity_HistoryXJData.connectMess + AbnormalTime + "  |  " + "正常在线" + "  |  " + "本次巡检数据正常" + "  |  " + entity_User.RealName + "  |  " + DateTime.Now.ToString("yyyy-MM-dd") + "\r\n";
                        }
                    }

                }
                #endregion

                flag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return flag;
        }
    }
}
