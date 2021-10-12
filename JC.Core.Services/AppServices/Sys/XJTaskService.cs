using AutoMapper;
using Hangfire;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using JC.Core.Models.YjCar;
using JC.CoreInterfaces;
using log4net;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 巡检数据
    /// </summary>
    public class XJTaskService : IXJTaskService
    {
        private readonly ISysService _Sys;
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        //private readonly ICarAbnormalService _CarAbnormalService;
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public XJTaskService(ISysService SysService, MySQLContext context,
      IMapper mapper)
        {
            _Sys = SysService;
            _mapper = mapper;
            //_CarAbnormalService = CarAbnormalService;
            _context = context;
        }
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<XJDataDto>> SearchAsync(XJDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<XJDataDto>();
            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted);
            //查询巡检数据
            var dbSet_XJData = _context.XJData;
            var query_XJData = dbSet_XJData.Where(item => !item.IsDeleted);
            if (filters.loginName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.LoginName.Contains(filters.loginName));
            }
            if (filters.motorCadeName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerLevel.IsNotBlank())
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.costomerLevel);
                query_XJData = query_XJData.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }
            if (filters.costomerType != null)
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query_XJData = query_XJData.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.areaName.IsNotBlank())
            {
                //var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.areaName);
                var type_areaName = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.areaName);
                query_XJData = query_XJData.Where(x => x.Area.Contains(type_areaName.TypeName));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.XJAreaName == filters.xJAreaName);
            }
            if (filters.overdueState.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.OverdueState == filters.overdueState);
            }
            return await query_XJData.OrderByDescending(item => item.CreateDateTime)
              .Select(item => new XJDataDto
              {
                  Id = item.Id,
                  XJDate = item.XJDate,//上次巡检时间
                  Gttime = item.Gttime,//上次沟通时间
                  Gttimestring = item.Gttime != null ? Convert.ToDateTime(item.Gttime).ToString("yyyy-MM-dd HH:mm") : "",
                  Area = item.Area,//区域
                  CostomerName = item.CostomerName,//客户名称
                  CostomerLevel = item.CostomerLevel,//客户级别
                  CostomerType = item.CostomerType,//客户类型
                  MotorCadeName = item.MotorCadeName,//车队名称
                  LoginName = item.LoginName,//账号名称
                  SumNum = long.Parse(item.SumNum),//总车辆数
                  NormalNum = long.Parse(item.NormalNum),//正常车辆数
                  AbnormalNum = long.Parse(item.AbnormalNum),//异常车辆数
                  ProcessNum = long.Parse(item.ProcessNum),//未处理车辆数
                  CarNum = item.CarNum,//需要维护车辆数
                  NomaintainNum = long.Parse(item.NomaintainNum),//未安排维护车辆数
                  Business = item.Business,//业务负责人
                  XJAreaName = item.XJAreaName,//巡检区域
                  JFAreaName = item.JFAreaName,//技服区域
                  Remarks = item.Remarks,//备注
                  OverdueState = item.OverdueState//是否超期
              }).PagingAsync(filters.page, filters.rows);
        }
        /// <summary>
        /// 显示以账号名称为主的列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<XJDataDto>> SearchAsync_GrounpBy(XJDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<XJDataDto>();
            //查询巡检数据
            var dbSet_XJData = _context.XJData;
            var query_XJData = dbSet_XJData.Where(item => !item.IsDeleted);
            if (filters.loginName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.LoginName.Contains(filters.loginName));
            }
            if (filters.motorCadeName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerLevel.IsNotBlank())
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.costomerLevel);
                query_XJData = query_XJData.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }
            if (filters.costomerType != null)
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query_XJData = query_XJData.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.areaName.IsNotBlank())
            {
                //var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.areaName);
                //query_XJData = query_XJData.Where(x => x.Area.Contains(type_areaName.AreaName));
                var type_areaName = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.areaName);
                query_XJData = query_XJData.Where(x => x.Area.Contains(type_areaName.TypeName));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.XJAreaName == filters.xJAreaName);
            }
            if (filters.overdueState.IsNotBlank())
            {
                query_XJData = query_XJData.Where(x => x.OverdueState == filters.overdueState);
            }
            return await query_XJData.OrderByDescending(item => item.CreateDateTime).GroupBy(w => new { w.LoginName })
              .Select(item => new XJDataDto
              {
                  Id = item.FirstOrDefault().Id,
                  CostomerName = item.FirstOrDefault().CostomerName,//客户名称
                  CostomerLevel = item.FirstOrDefault().CostomerLevel,//客户级别
                  CostomerType = item.FirstOrDefault().CostomerType,//客户类型
                  LoginName = item.FirstOrDefault().LoginName,
                  SumNum = item.Sum(su => long.Parse(su.SumNum)),//车队总数和
                  NormalNum = item.Sum(su => long.Parse(su.NormalNum)),//正常车辆数和
                  AbnormalNum = item.Sum(su => long.Parse(su.AbnormalNum)),//异常车辆数和
                  ProcessNum = item.Sum(su => long.Parse(su.ProcessNum)),//未处理车辆数和
                  CarNum = item.Sum(su => su.CarNum),//需要维护车辆数和
                  NomaintainNum = item.Sum(su => long.Parse(su.NomaintainNum)),//未安排维护车辆数和
                  Business = item.FirstOrDefault().Business,//业务负责人
              }).PagingAsync(filters.page, filters.rows);
        }
        /// <summary>
        /// 从巡检列表点击查看进入账号下车队列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarAbnormalDto>> SearchAsync_GrounpByData(CarAbnormalFilters filters, string[] id)
        {
            if (filters == null)
                return new PagedResult<CarAbnormalDto>(1, 0);
            //查出admCar表数据
            var query = _context.CarAbnormal.Where(item => !item.IsDeleted && id.Contains(item.XJDataID));
            //query = query.Where(x => id.Contains(x.XJDataID));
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
            ////是否处理
            //if (filters.processFlg.IsNotBlank())
            //{
            //    query = query.Where(x => x.AbnormalType.Contains(filters.processFlg));
            //}
            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.AbnormalDuration)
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
                                                          //AbnormalDurationString = x.AbnormalDuration.ToString() + x.TimeUnit,
                    TimeUnit = x.TimeUnit,
                    FollowUp = x.FollowUp,
                    QThreemaintain = x.QThreemaintain,
                    Remarks = x.Remarks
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
                                                                //AbnormalDurationString = x.AbnormalDuration.ToString() + x.TimeUnit,
                          TimeUnit = x.TimeUnit,
                          FollowUp = x.FollowUp,
                          QThreemaintain = x.QThreemaintain,
                          Remarks = x.Remarks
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
                                                                //AbnormalDurationString = x.AbnormalDuration.ToString() + x.TimeUnit,
                          TimeUnit = x.TimeUnit,
                          FollowUp = x.FollowUp,
                          QThreemaintain = x.QThreemaintain,
                          Remarks = x.Remarks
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
                                                                //AbnormalDurationString = x.AbnormalDuration.ToString() + x.TimeUnit,
                          TimeUnit = x.TimeUnit,
                          FollowUp = x.FollowUp,
                          QThreemaintain = x.QThreemaintain,
                          Remarks = x.Remarks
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
                                                      //AbnormalDurationString = x.AbnormalDuration.ToString() + x.TimeUnit,
                TimeUnit = x.TimeUnit,
                FollowUp = x.FollowUp,
                QThreemaintain = x.QThreemaintain,
                Remarks = x.Remarks
            }).PagingAsync(filters.page, filters.rows);
                    }
                }
            }
        }
        /// <summary>
        /// 添加巡检数据
        /// </summary>
        /// <param name="dto">巡检数据模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(XJDataAddDto dto)
        {
            var entity = _mapper.Map<XJDataAddDto, XJDataEntity>(dto);
            //初始化实体生成基类字段
            entity.Init();
            //DbSet:添加到实体
            _context.XJData.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }
        /// <summary>
        /// 更新巡检数据
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(XJDataUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.XJData.FirstOrDefaultAsync(u => u.Id == dto.Id);
            if (dto.XJDate != null)
                entity.XJDate = dto.XJDate;//上次沟通时间
            entity.Area = dto.Area;//区域
            if (dto.CBLId != null)
                entity.CBLId = dto.CBLId;//车百路平台车队ID
            entity.CostomerName = dto.CostomerName;//客户名称
            entity.CostomerLevel = dto.CostomerLevel;//客户级别
            entity.CostomerType = dto.CostomerType;//客户类型
            entity.MotorCadeName = dto.MotorCadeName;//车队名称
            if (dto.LoginName != null)
                entity.LoginName = dto.LoginName;//账号名称
            if (dto.SumNum != null)
                entity.SumNum = dto.SumNum;//总车辆数
            if (dto.NormalNum != null)
                entity.NormalNum = dto.NormalNum;//正常车辆数
            if (dto.AbnormalNum != null)
                entity.AbnormalNum = dto.AbnormalNum;//异常车辆数
            if (dto.ProcessNum != null)
                entity.ProcessNum = dto.ProcessNum;//未处理车辆数
            if (dto.SumNum != null)
                entity.CarNum = dto.CarNum;//需要维护车辆数
            if (dto.NomaintainNum != null)
                entity.NomaintainNum = dto.NomaintainNum;//未维护车辆数
            entity.Business = dto.Business;//业务负责人
            if (dto.Area.IsNotBlank())
            {
                var type_xJAreaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.AreaName == dto.Area);
                entity.XJAreaName = type_xJAreaName.XJAreaName;//巡检区域
                entity.JFAreaName = type_xJAreaName.JFAreaName;//巡检区域
            }
            //entity.XJAreaName = dto.XJAreaName;//巡检区域
            //entity.JFAreaName = dto.JFAreaName;//技服区域
            entity.Remarks = dto.Remarks;//备注
            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> Oilcheck()
        {
            var query = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle).GroupBy(x => x.MotorcadeName).ToListAsync();
            var querya = _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle).GroupBy(x => x.MotorcadeName);
            var times = query.Count;
            Task[] tasks = new Task[times];
            int i = 0;
            foreach (var entity in query)
            {
                //tasks[i] = Task.Factory.StartNew(() => OilUpdateAsync_XJData(entity.Key));
                i++;
            }
            Task.WaitAll(tasks);
            return true;
        }

        public async Task<bool> Variance()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        [DisableConcurrentExecution(timeoutInSeconds: 30 * 60)]
        [AutomaticRetry(Attempts = 0)]
        public async Task<bool> OilUpdateAsync_XJData()
        {
            bool flag = true;
            var taskName = "XJData";
            try
            {
                var query = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId != null && x.UserId != "").OrderBy(x => x.CreateDateTime).Skip(0).Take(400).ToListAsync();
                if (query.Count > 0)
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "Yjconfiguration"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();
                    //车辆停止速度阈值
                    var sdyz = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车辆停止速度阈值").FirstOrDefault().TypeCode);
                    //欧姆值为0时常阈值（小时）
                    var omzwl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "欧姆值为0时常阈值（小时）").FirstOrDefault().TypeCode);
                    //车跑直线时常阈值（小时）
                    var cpzx = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车跑直线时常阈值（小时）").FirstOrDefault().TypeCode);
                    //油量异常下降阈值
                    var ylycxj = Convert.ToDecimal(typeList.Where(a => a.TypeName == "油量异常下降阈值").FirstOrDefault().TypeCode);
                    //加油量阈值
                    var jyl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "加油量阈值").FirstOrDefault().TypeCode);
                    //曲线波动量阈值
                    var qxbdl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线波动量阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱波动次数阈值
                    var qxllbdcs = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱波动次数阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱时常阈值（小时）
                    var qxllbdsc = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱时常阈值（小时）").FirstOrDefault().TypeCode);

                    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted); //车辆巡检设置异常时间数据
                    var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToListAsync(); //读取全部车队数据（大概1200条数据）
                    var XJUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1).ToListAsync(); //读取全部油检用户数据（大概100条数据）
                    //var oilAbnormalList = await _context.OilAbnormal.Where(x => !x.IsDeleted).ToListAsync(); //读取全部油检异常数据
                    var num = 0;
                    var startime = DateTime.Now.AddMinutes(-10);
                    var endtime = DateTime.Now;
                    foreach (var entity in query)
                    {
                        num++;
                        if (entity.Isfirst)
                        {
                            endtime = startime.AddMinutes(3);
                        }
                        else
                        {
                            startime = entity.Lasttime;
                            #region 如果只是在这个基础上加3分钟，如果上次结束时间是几天前的，那就巡检不到最新的数据了
                            //endtime = startime.AddMinutes(3);
                            endtime = DateTime.Now.AddMinutes(-7);
                            #endregion
                        }
                        if (startime < Convert.ToDateTime("2000-01-01 00:00:00"))
                        {
                            startime = DateTime.Now.AddMinutes(-10);
                            endtime = startime.AddMinutes(3);
                        }

                        // var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
                        CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间
                        var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
                        JObject jObject = (JObject)JsonConvert.DeserializeObject(model);
                        //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
                        //var CarList = json1.ToList();
                        //获取两分钟时间段内油量最大值
                        decimal lom = 0;
                        DateTime lomdate = DateTime.Now;
                        int j = 0;
                        int Averagrvelocity = 0;
                        int Sumvelocity = 0;
                        int Averagrsensor = 0;
                        int Sumsensor = 0;
                        bool sfcdjksh = false;
                        decimal Longitude = 0;
                        decimal Latitude = 0;
                        var dataCount = Convert.ToInt32(jObject["dataCount"]);
                        if (dataCount > 0)
                        {
                            if (entity.Isfirst)
                            {
                                entity.Isfirst = false;
                                sfcdjksh = false;
                            }
                            else
                            {
                                sfcdjksh = true;
                            }

                            for (int i = 0; i < dataCount; i++)
                            {
                                Sumvelocity = Sumvelocity + Convert.ToInt32(jObject["data"][i]["SPEED_SATELLITE"]);
                                Sumsensor = Sumsensor + Convert.ToInt32(jObject["data"][i]["SPEED_SENSOR"]);
                                if (Convert.ToDecimal(jObject["data"][i]["OIL"]) > lom)
                                {
                                    lom = Convert.ToDecimal(jObject["data"][i]["OIL"]);
                                    lomdate = Convert.ToDateTime(jObject["data"][i]["LOCATION_TIME"]);
                                    Longitude = Convert.ToDecimal(jObject["data"][i]["LONGITUDE"]);
                                    Latitude = Convert.ToDecimal(jObject["data"][i]["LATITUDE"]);
                                    j = i;
                                }
                                //i++;
                            }
                            if (dataCount > 0)
                            {
                                Averagrvelocity = Sumvelocity / dataCount;
                                Averagrsensor = Sumsensor / dataCount;
                                if (Averagrvelocity < Averagrsensor)
                                {
                                    Averagrvelocity = Averagrsensor;
                                }
                            }
                        }
                       
                        entity.Lasttime = endtime;
                        if (sfcdjksh)
                        {
                            //判断油量值是否为0
                            if (lom == 0)
                            {
                                //油针故障-欧姆值为0
                                await ZeroOhmic(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, omzwl);
                                continue;
                            }
                            else
                            {
                                if (Averagrvelocity > sdyz)
                                {
                                    //油针故障-车跑直线
                                    await CarStraightline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, cpzx);
                                    continue;
                                }
                                else
                                {
                                    //油量下降
                                    if ((lom - entity.Lastoilmax) < 0)
                                    {
                                        await OilDecline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, ylycxj);
                                        continue;
                                    }
                                    //油量上升
                                    else if ((entity.Lastoilmax - lom) < 0)
                                    {
                                        await OilRise(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, jyl);
                                        continue;
                                    }
                                    //判断油量曲线凌乱
                                    await CurveMessy(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, qxbdl, qxllbdcs, qxllbdsc);
                                    continue;
                                }
                            }
                        }
                        if (lom > 0)
                        {
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Oilstate = 0;
                        }
                        Thread.Sleep(1);
                    }
                    flag = await _context.SaveChangesAsync() > 0;
                }
                return flag;
            }
            catch (Exception ex)
            {
                log.Error(taskName + "异常信息：" + ex.Message);
                log.Error(taskName + "异常对象：" + ex.Source);
                log.Error(taskName + "调用堆栈：" + ex.StackTrace.Trim());
                log.Error(taskName + "触发方法：" + ex.TargetSite + "\n");
                return false;
            }
        }

        //油针故障-欧姆值0
        public async Task ZeroOhmic(YjCarEntity entity, List<MotorCadeInfoEntity> motorCadeInfoList, List<XJUserEntity> XJUserList, DateTime lomdate, decimal Longitude, decimal Latitude, DateTime endtime, decimal lom, decimal omzwl)
        {
            try
            {
                var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "1" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
                //var motorquery = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
                //var oilabnormal = oilAbnormalList.Where(x => !x.IsHandle && x.Type == "1" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime).FirstOrDefault();
                var motorquery = motorCadeInfoList.Where(x => x.CBLId == entity.CBL_MotorcadeId).ToList();
                XJUserEntity userentity = new XJUserEntity();
                MotorCadeInfoEntity motoentity = new MotorCadeInfoEntity();
                foreach (var motoentitys in motorquery)
                {
                    //userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentitys.XJUserId && x.Typenum == 1);
                    userentity = XJUserList.Where(x => x.Id == motoentitys.XJUserId).FirstOrDefault();
                    if (userentity != null)
                    {
                        motoentity = motoentitys;
                        break;
                    }
                }
               
                if (motoentity != null)
                {
                    if (entity.Oilstate == 1)
                    {
                        if (oilabnormal != null)
                        {
                            oilabnormal.EndTime = lomdate;
                            oilabnormal.Longitude = Longitude;//经度
                            oilabnormal.Latitude = Latitude;//纬度
                        }
                        else
                        {
                            if (Convert.ToDecimal((lomdate.Subtract(entity.Unstartime).TotalHours)) > omzwl && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
                            {
                                var oilabentity = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsDeleted && (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5"));
                                //var oilabentity = oilAbnormalList.Where(x => (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5")).FirstOrDefault();
                                if (oilabentity == null)
                                {
                                    OilAbnormalDto CarAbnormal = new OilAbnormalDto();
                                    CarAbnormal.CostomerName = userentity.CostomerName;
                                    CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
                                    CarAbnormal.CostomerType = userentity.UserType;
                                    CarAbnormal.Business = userentity.Business;
                                    CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
                                    CarAbnormal.SimId = entity.SimId;
                                    CarAbnormal.CarNum = entity.CarNum;//车牌号
                                    CarAbnormal.OilUnusual = 0;//车牌号
                                    CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
                                    CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
                                    CarAbnormal.EndTime = lomdate;//异常结束时间                                     
                                    CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
                                    CarAbnormal.Longitude = Longitude;//经度
                                    CarAbnormal.Latitude = Latitude;//纬度
                                    CarAbnormal.Type = "1";
                                    CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;
                                    CarAbnormal.Region = entity.Region;
                                    CarAbnormal.OwnNo = entity.SelfMadeNumber;
                                    var oilabnormalentity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(CarAbnormal);
                                    oilabnormalentity.Init();
                                    _context.OilAbnormal.Add(oilabnormalentity);
                                }
                                else
                                {
                                    oilabentity.OwnNo = entity.SelfMadeNumber;
                                    oilabentity.StartTime = entity.Unstartime;
                                    oilabentity.EndTime = lomdate;
                                    oilabentity.Longitude = Longitude;//经度
                                    oilabentity.Latitude = Latitude;//纬度
                                }
                            }
                        }
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Oilstate = 1;
                    }
                    else
                    {
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Unstartime = lomdate;
                        entity.Oilstate = 1;
                    }
                }
                //await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error("欧姆值为0-异常信息：" + ex.Message);
                log.Error("欧姆值为0-异常对象：" + ex.Source);
                log.Error("欧姆值为0-调用堆栈：" + ex.StackTrace.Trim());
                log.Error("欧姆值为0-触发方法：" + ex.TargetSite + "\n");
            }
        }

        //油针故障-车跑直线
        public async Task CarStraightline(YjCarEntity entity, List<MotorCadeInfoEntity> motorCadeInfoList, List<XJUserEntity> XJUserList, DateTime lomdate, decimal Longitude, decimal Latitude, DateTime endtime, decimal lom, decimal cpzx)
        {
            try
            {
                if (entity.Lastoilmax == lom)
                {
                    var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "2" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
                    //var motorquery = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
                    //var oilabnormal = oilAbnormalList.Where(x => !x.IsHandle && x.Type == "2" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime).FirstOrDefault();
                    var motorquery = motorCadeInfoList.Where(x => x.CBLId == entity.CBL_MotorcadeId).ToList();
                    XJUserEntity userentity = new XJUserEntity();
                    MotorCadeInfoEntity motoentity = new MotorCadeInfoEntity();
                    foreach (var motoentitys in motorquery)
                    {
                        //userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentitys.XJUserId && x.Typenum == 1);
                        userentity = XJUserList.Where(x => x.Id == motoentitys.XJUserId).FirstOrDefault();
                        if (userentity != null)
                        {
                            motoentity = motoentitys;
                            break;
                        }
                    }
                    
                    if (null != motoentity)
                    {
                        if (entity.Oilstate == 2)
                        {
                            if (oilabnormal != null)
                            {
                                oilabnormal.EndTime = lomdate;
                                oilabnormal.Longitude = Longitude;//经度
                                oilabnormal.Latitude = Latitude;//纬度
                            }
                            else
                            {
                                if (Convert.ToDecimal((lomdate.Subtract(entity.Unstartime).TotalHours)) > cpzx && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
                                {
                                    var oilabentity = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsDeleted && (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5"));
                                    //var oilabentity = oilAbnormalList.Where(x => (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5")).FirstOrDefault();
                                    if (oilabentity == null)
                                    {
                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
                                        CarAbnormal.CostomerName = userentity.CostomerName;
                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
                                        CarAbnormal.CostomerType = userentity.UserType;
                                        CarAbnormal.Business = userentity.Business;
                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
                                        CarAbnormal.SimId = entity.SimId;
                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
                                        CarAbnormal.OilUnusual = 0;//车牌号
                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
                                        CarAbnormal.Longitude = Longitude;//经度
                                        CarAbnormal.Latitude = Latitude;//纬度
                                        CarAbnormal.Type = "2";
                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;
                                        CarAbnormal.Region = entity.Region;
                                        CarAbnormal.OwnNo = entity.SelfMadeNumber;
                                        CarAbnormal.Init();
                                        _context.OilAbnormal.Add(CarAbnormal);
                                    }
                                    else
                                    {
                                        oilabentity.OwnNo = entity.SelfMadeNumber;
                                        oilabentity.StartTime = entity.Unstartime; //异常开始时间
                                        oilabentity.EndTime = lomdate;
                                        oilabentity.Longitude = Longitude;//经度
                                        oilabentity.Latitude = Latitude;//纬度
                                    }
                                }
                            }
                            entity.Lasttime = endtime;
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Oilstate = 2;
                        }
                        else
                        {
                            entity.Lasttime = endtime;
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Unstartime = lomdate;
                            entity.Oilstate = 2;
                        }
                    }
                }
                else
                {
                    if (entity.Oilstate == 2)
                    {
                        entity.Oilstate = 0;
                    }
                }
                //await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error("车跑直线-异常信息：" + ex.Message);
                log.Error("车跑直线-异常对象：" + ex.Source);
                log.Error("车跑直线-调用堆栈：" + ex.StackTrace.Trim());
                log.Error("车跑直线-触发方法：" + ex.TargetSite + "\n");
            }
        }

        //油量下降
        public async Task OilDecline(YjCarEntity entity, List<MotorCadeInfoEntity> motorCadeInfoList, List<XJUserEntity> XJUserList, DateTime lomdate, decimal Longitude, decimal Latitude, DateTime endtime, decimal lom, decimal ylycxj)
        {
            try
            {
                entity.DeclineOil = entity.DeclineOil + entity.Lastoilmax - lom;
                if (entity.DeclineTime == null || entity.DeclineTime == "")
                {
                    entity.DeclineTime = lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                    if (entity.RiseTime == null || entity.RiseTime == "")
                    {
                        entity.WaveTime = lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
                else
                {
                    var arrdecline = entity.DeclineTime.Split("|");
                    entity.DeclineTime = arrdecline[0] + "|" + lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                }

                var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "3" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
                //var motorquery = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
                //var oilabnormal = oilAbnormalList.Where(x => !x.IsHandle && x.Type == "3" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime).FirstOrDefault();
                var motorquery = motorCadeInfoList.Where(x => x.CBLId == entity.CBL_MotorcadeId).ToList();
                XJUserEntity userentity = new XJUserEntity();
                MotorCadeInfoEntity motoentity = new MotorCadeInfoEntity();
                foreach (var motoentitys in motorquery)
                {
                    //userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentitys.XJUserId && x.Typenum == 1);
                    userentity = XJUserList.Where(x => x.Id == motoentitys.XJUserId).FirstOrDefault();
                    if (userentity != null)
                    {
                        motoentity = motoentitys;
                        break;
                    }
                }
               
                if (null != motoentity)
                {
                    entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
                    if (entity.Oilstate == 3)
                    {
                        if (oilabnormal != null)
                        {
                            oilabnormal.EndTime = lomdate;
                            oilabnormal.OilUnusual = entity.Unoilnum;
                            oilabnormal.Longitude = Longitude;//经度
                            oilabnormal.Latitude = Latitude;//纬度
                            if (entity.Unoilnum < ylycxj)
                            {
                                if (oilabnormal.HandleType == 0)
                                {
                                    oilabnormal.IsDeleted = true;
                                    //_context.OilAbnormal.Update(oilabnormal);
                                    //_context.OilAbnormal.Remove(oilabnormal);
                                    //_context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            if (entity.Unoilnum >= ylycxj && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
                            {
                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
                                OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
                                CarAbnormal.CostomerName = userentity.CostomerName;
                                CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
                                CarAbnormal.CostomerType = userentity.UserType;
                                CarAbnormal.Business = userentity.Business;
                                CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
                                CarAbnormal.SimId = entity.SimId;
                                CarAbnormal.CarNum = entity.CarNum;//车牌号
                                CarAbnormal.OilUnusual = entity.Unoilnum;//异常油量值
                                CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
                                CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
                                CarAbnormal.EndTime = lomdate;//异常结束时间
                                CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
                                CarAbnormal.Longitude = Longitude;//经度
                                CarAbnormal.Latitude = Latitude;//纬度
                                CarAbnormal.Type = "3";
                                CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;
                                CarAbnormal.Region = entity.Region;
                                CarAbnormal.OwnNo = entity.SelfMadeNumber;
                                entity.Unoilnum = 0;
                                CarAbnormal.Init();
                                _context.OilAbnormal.Add(CarAbnormal);
                            }
                        }
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Oilstate = 3;
                    }
                    else
                    {
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Unstartime = lomdate;
                        entity.Oilstate = 3;
                        if (entity.Unoilnum >= ylycxj && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
                        {
                            if (oilabnormal != null)
                            {
                                oilabnormal.EndTime = lomdate;
                                oilabnormal.OilUnusual = entity.Unoilnum;
                                oilabnormal.Longitude = Longitude;//经度
                                oilabnormal.Latitude = Latitude;//纬度
                            }
                            else
                            {
                                OilAbnormalEntity CarAbnormal = new OilAbnormalEntity
                                {
                                    CostomerName = userentity.CostomerName,
                                    CostomerLevel = userentity.CostomerTypeName,
                                    CostomerType = userentity.UserType,
                                    Business = userentity.Business,
                                    MtorCadeInfo_ID = motoentity.Id,
                                    SimId = entity.SimId,
                                    CarNum = entity.CarNum,//车牌号
                                    OilUnusual = entity.Unoilnum,//异常油量值
                                    MotorCadeName = entity.MotorcadeName,//车队名称
                                    StartTime = entity.Unstartime, //异常开始时间
                                    EndTime = lomdate,//异常结束时间
                                    UserLogin = userentity == null ? "" : userentity.CBLAccount,//登录名
                                    Longitude = Longitude,//经度
                                    Latitude = Latitude,//纬度
                                    Type = "3",
                                    Bossphone = userentity == null ? "" : userentity.BossTel,
                                    Region = entity.Region,
                                    OwnNo = entity.SelfMadeNumber
                                };
                                entity.Unoilnum = 0;
                                CarAbnormal.Init();
                                _context.OilAbnormal.Add(CarAbnormal);
                            }
                        }
                    }
                }
                //await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error("油量下降-异常信息：" + ex.Message);
                log.Error("油量下降-异常对象：" + ex.Source);
                log.Error("油量下降-调用堆栈：" + ex.StackTrace.Trim());
                log.Error("油量下降-触发方法：" + ex.TargetSite + "\n");
            }
        }

        //油量上升
        public async Task OilRise(YjCarEntity entity, List<MotorCadeInfoEntity> motorCadeInfoList, List<XJUserEntity> XJUserList, DateTime lomdate, decimal Longitude, decimal Latitude, DateTime endtime, decimal lom, decimal jyl)
        {
            try
            {
                entity.RiseOil = entity.RiseOil + lom - entity.Lastoilmax;
                if (entity.RiseTime == null || entity.RiseTime == "")
                {
                    entity.RiseTime = lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                    if (entity.DeclineTime == null || entity.DeclineTime == "")
                    {
                        entity.WaveTime = lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }
                else
                {
                    var arrrise = entity.RiseTime.Split("|");
                    entity.RiseTime = arrrise[0] + "|" + lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                }
                var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
                //var motorquery = _context.MotorCadeInfo.Where(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
                //var oilabnormal = oilAbnormalList.Where(x => !x.IsHandle && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime).FirstOrDefault();
                var motorquery = motorCadeInfoList.Where(x => x.CBLId == entity.CBL_MotorcadeId).ToList();
                XJUserEntity userentity = new XJUserEntity();
                MotorCadeInfoEntity motoentity = new MotorCadeInfoEntity();
                foreach (var motoentitys in motorquery)
                {
                    //userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentitys.XJUserId && x.Typenum == 1);
                    userentity = XJUserList.Where(x => x.Id == motoentitys.XJUserId).FirstOrDefault();
                    if (userentity != null)
                    {
                        motoentity = motoentitys;
                        break;
                    }
                }
                
                if (null != motoentity)
                {
                    entity.Unoilnum = entity.Unoilnum + lom - entity.Lastoilmax;
                    if (entity.Oilstate == 4)
                    {
                        if (oilabnormal != null)
                        {
                            oilabnormal.EndTime = lomdate;
                            oilabnormal.OilUnusual = oilabnormal.OilUnusual + entity.Unoilnum;
                            oilabnormal.Longitude = Longitude;//经度
                            oilabnormal.Latitude = Latitude;//纬度
                            if (entity.Unoilnum < jyl)
                            {
                                if (oilabnormal.HandleType == 0)
                                {
                                    oilabnormal.IsDeleted = true;
                                    //_context.OilAbnormal.Update(oilabnormal);
                                    //_context.OilAbnormal.Remove(oilabnormal);
                                    //_context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            if (entity.Unoilnum > jyl && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
                            {
                                OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
                                CarAbnormal.CostomerName = userentity.CostomerName;
                                CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
                                CarAbnormal.CostomerType = userentity.UserType;
                                CarAbnormal.Business = userentity.Business;
                                CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
                                CarAbnormal.SimId = entity.SimId;
                                CarAbnormal.CarNum = entity.CarNum;//车牌号
                                CarAbnormal.OilUnusual = entity.Unoilnum;//异常油量值
                                CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
                                CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
                                CarAbnormal.EndTime = lomdate;//异常结束时间                                     
                                CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
                                CarAbnormal.Longitude = Longitude;//经度
                                CarAbnormal.Latitude = Latitude;//纬度
                                CarAbnormal.Type = "4";
                                CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;
                                CarAbnormal.Region = entity.Region;
                                CarAbnormal.OwnNo = entity.SelfMadeNumber;
                                entity.Unoilnum = 0;
                                CarAbnormal.Init();
                                _context.OilAbnormal.Add(CarAbnormal);
                            }
                        }
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Oilstate = 4;
                    }
                    else
                    {
                        entity.Lasttime = endtime;
                        entity.Lastoilmax = lom;
                        entity.Lastoilmaxdate = lomdate;
                        entity.Unstartime = lomdate;
                        entity.Oilstate = 4;
                    }
                }
                //await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error("油量上升-异常信息：" + ex.Message);
                log.Error("油量上升-异常对象：" + ex.Source);
                log.Error("油量上升-调用堆栈：" + ex.StackTrace.Trim());
                log.Error("油量上升-触发方法：" + ex.TargetSite + "\n");
            }
        }

        //曲线凌乱
        public async Task CurveMessy(YjCarEntity entity, List<MotorCadeInfoEntity> motorCadeInfoList, List<XJUserEntity> XJUserList, DateTime lomdate, decimal Longitude, decimal Latitude, DateTime endtime, decimal lom, decimal qxbdl, decimal qxllbdcs, decimal qxllbdsc)
        {
            try
            {
                if (entity.RiseTime != null && entity.RiseTime != "" && entity.DeclineTime != null && entity.DeclineTime != "")
                {
                    var arra = entity.RiseTime.Split("|");
                    if (arra.Length > 1)
                    {
                        var sstime = Convert.ToDateTime(arra[1]);
                        var arrb = entity.DeclineTime.Split("|");
                        var xjtime = Convert.ToDateTime(arrb[0]);
                        TimeSpan shc = new TimeSpan();
                        if (xjtime > sstime)
                        {
                            shc = xjtime - sstime;
                        }
                        else
                        {
                            shc = sstime - xjtime;
                        }
                        if (shc.Minutes < 10 && entity.DeclineOil > qxbdl && entity.RiseOil > qxbdl)
                        {
                            entity.Frequency++;
                            if (sstime > xjtime)
                            {
                                var oilycquery = await _context.OilAbnormal.Where(x => !x.IsDeleted && x.StartTime > sstime && x.StartTime < xjtime).ToListAsync();
                                //var oilycquery = oilAbnormalList.Where(x => x.StartTime > sstime && x.StartTime < xjtime).ToList();
                                foreach (var oilycentity in oilycquery)
                                {
                                    oilycentity.IsDeleted = true;
                                    //_context.Remove(oilycentity);
                                    //_context.OilAbnormal.Remove(oilycentity);
                                    //_context.SaveChanges();
                                }
                            }
                            if (sstime < xjtime)
                            {
                                var oilycquery = await _context.OilAbnormal.Where(x => !x.IsDeleted && x.StartTime > xjtime && x.StartTime < sstime).ToListAsync();
                                //var oilycquery = oilAbnormalList.Where(x => x.StartTime > xjtime && x.StartTime < sstime).ToList();
                                foreach (var oilycentity in oilycquery)
                                {
                                    oilycentity.IsDeleted = true;
                                    //_context.Remove(oilycentity);
                                    //_context.OilAbnormal.Remove(oilycentity);
                                    //_context.SaveChanges();
                                }
                            }
                        }
                        if (sstime > xjtime)
                        {
                            entity.DeclineOil = 0;
                            entity.DeclineTime = null;
                        }
                        else
                        {
                            entity.RiseOil = 0;
                            entity.RiseTime = null;
                        }
                    }
                    if (entity.WaveTime != null && entity.WaveTime != "")
                    {
                        TimeSpan sjc = lomdate - Convert.ToDateTime(entity.WaveTime);
                        if (entity.Frequency >= 10 && (sjc.Hours + sjc.Minutes / 60) <= qxllbdsc)
                        {
                            //var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
                            //var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
                            //var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
                            var motoentity = motorCadeInfoList.Where(x => x.CBLId == entity.CBL_MotorcadeId).FirstOrDefault();
                            var userentity = XJUserList.Where(x => x.Id == motoentity.XJUserId).FirstOrDefault();
                            //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
                            var oilentity = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsDeleted && (x.StartTime == Convert.ToDateTime(entity.WaveTime) || (lomdate - x.StartTime).Days >= 1) && x.Type == "5");
                            //var oilentity = oilAbnormalList.Where(x => (x.StartTime == Convert.ToDateTime(entity.WaveTime) || (lomdate - x.StartTime).Days >= 1) && x.Type == "5").FirstOrDefault();
                            if (oilentity == null)
                            {
                                var oilabentity = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsDeleted && (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5"));
                                //var oilabentity = oilAbnormalList.Where(x => (x.HandleType == 0 || x.HandleType == 1) && x.SimId == entity.SimId && (x.Type == "1" || x.Type == "2" || x.Type == "5")).FirstOrDefault();
                                if (oilabentity == null)
                                {
                                    OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
                                    CarAbnormal.CostomerName = userentity == null ? null : userentity.CostomerName;
                                    CarAbnormal.CostomerLevel = userentity == null ? null : userentity.CostomerTypeName;
                                    CarAbnormal.CostomerType = userentity == null ? null : userentity.UserType;
                                    CarAbnormal.Business = userentity == null ? null : userentity.Business;
                                    CarAbnormal.MtorCadeInfo_ID = motoentity == null ? null : motoentity.Id;
                                    CarAbnormal.SimId = entity.SimId;
                                    CarAbnormal.CarNum = entity.CarNum;//车牌号
                                    CarAbnormal.OilUnusual = entity.Unoilnum;//异常油量值
                                    CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
                                    CarAbnormal.StartTime = Convert.ToDateTime(entity.WaveTime); //异常开始时间
                                    CarAbnormal.EndTime = lomdate;//异常结束时间                                     
                                    CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
                                    CarAbnormal.Longitude = Longitude;//经度
                                    CarAbnormal.Latitude = Latitude;//纬度
                                    CarAbnormal.Region = entity.Region;
                                    CarAbnormal.Type = "5";
                                    CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;
                                    CarAbnormal.OwnNo = entity.SelfMadeNumber;
                                    CarAbnormal.Init();
                                    _context.OilAbnormal.Add(CarAbnormal);
                                }
                                else
                                {
                                    oilabentity.OwnNo = entity.SelfMadeNumber;
                                    oilabentity.StartTime = Convert.ToDateTime(entity.WaveTime); //异常开始时间
                                    oilabentity.EndTime = lomdate;//异常结束时间                       
                                }
                            }
                            else
                            {
                                oilentity.EndTime = lomdate;
                            }
                            var oilabnormalquery = await _context.OilAbnormal.Where(x => !x.IsDeleted && x.StartTime > Convert.ToDateTime(entity.WaveTime) && x.EndTime < lomdate && (x.Type == "3" || x.Type == "4")).ToListAsync();
                            //var oilabnormalquery = oilAbnormalList.Where(x => !x.IsDeleted && x.StartTime > Convert.ToDateTime(entity.WaveTime) && x.EndTime < lomdate && (x.Type == "3" || x.Type == "4"));
                            foreach (var oilabnebtity in oilabnormalquery)
                            {
                                if (oilabnebtity.HandleType == 0)
                                {
                                    oilabnebtity.IsDeleted = true;
                                    //_context.OilAbnormal.Remove(oilabnebtity);
                                    //_context.SaveChanges();
                                }
                            }
                        }
                        else if (entity.Frequency >= qxllbdcs && (sjc.Hours + sjc.Minutes / 60) > 2)
                        {
                            entity.Frequency = 0;
                            entity.WaveTime = lomdate.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                    }
                }
                entity.Oilstate = 0;
                entity.Unoilnum = 0;
                entity.Unstartime = DateTime.Now.AddYears(-1000);
                //await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error("曲线凌乱-异常信息：" + ex.Message);
                log.Error("曲线凌乱-异常对象：" + ex.Source);
                log.Error("曲线凌乱-调用堆栈：" + ex.StackTrace.Trim());
                log.Error("曲线凌乱-触发方法：" + ex.TargetSite + "\n");
            }
        }

        [DisableConcurrentExecution(timeoutInSeconds: 30 * 60)]
        [AutomaticRetry(Attempts = 0)]
        public async Task<bool> OilUpdateAsync_XJDatab()
        {
            bool flag = true;
            var taskName = "XJDatab";
            try
            {
                var query = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId != null && x.UserId != "").OrderBy(x => x.CreateDateTime).Skip(400).Take(400).ToListAsync();
                if (query.Count > 0)
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "Yjconfiguration"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();
                    //车辆停止速度阈值
                    var sdyz = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车辆停止速度阈值").FirstOrDefault().TypeCode);
                    //欧姆值为0时常阈值（小时）
                    var omzwl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "欧姆值为0时常阈值（小时）").FirstOrDefault().TypeCode);
                    //车跑直线时常阈值（小时）
                    var cpzx = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车跑直线时常阈值（小时）").FirstOrDefault().TypeCode);
                    //油量异常下降阈值
                    var ylycxj = Convert.ToDecimal(typeList.Where(a => a.TypeName == "油量异常下降阈值").FirstOrDefault().TypeCode);
                    //加油量阈值
                    var jyl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "加油量阈值").FirstOrDefault().TypeCode);
                    //曲线波动量阈值
                    var qxbdl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线波动量阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱波动次数阈值
                    var qxllbdcs = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱波动次数阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱时常阈值（小时）
                    var qxllbdsc = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱时常阈值（小时）").FirstOrDefault().TypeCode);

                    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted); //车辆巡检设置异常时间数据
                    var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToListAsync(); //读取全部车队数据（大概1200条数据）
                    var XJUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1).ToListAsync(); //读取全部油检用户数据（大概100条数据）
                    // oilAbnormalList = await _context.OilAbnormal.Where(x => !x.IsDeleted).ToListAsync(); //读取全部油检异常数据
                    var num = 0;
                    var startime = DateTime.Now.AddMinutes(-10);
                    var endtime = DateTime.Now;
                    foreach (var entity in query)
                    {
                        num++;
                        if (entity.Isfirst)
                        {
                            endtime = startime.AddMinutes(3);
                        }
                        else
                        {
                            startime = entity.Lasttime;
                            #region 如果只是在这个基础上加3分钟，如果上次结束时间是几天前的，那就巡检不到最新的数据了
                            //endtime = startime.AddMinutes(3);
                            endtime = DateTime.Now.AddMinutes(-7);
                            #endregion
                        }
                        if (startime < Convert.ToDateTime("2000-01-01 00:00:00"))
                        {
                            startime = DateTime.Now.AddMinutes(-10);
                            endtime = startime.AddMinutes(3);
                        }

                        // var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
                        CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间
                        var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
                        JObject jObject = (JObject)JsonConvert.DeserializeObject(model);
                        //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
                        //var CarList = json1.ToList();
                        //获取两分钟时间段内油量最大值
                        decimal lom = 0;
                        DateTime lomdate = DateTime.Now;
                        //int i = 0;
                        int j = 0;
                        int Averagrvelocity = 0;
                        int Sumvelocity = 0;
                        int Averagrsensor = 0;
                        int Sumsensor = 0;
                        bool sfcdjksh = false;
                        decimal Longitude = 0;
                        decimal Latitude = 0;
                        var dataCount = Convert.ToInt32(jObject["dataCount"]);
                        if (dataCount > 0)
                        {
                            if (entity.Isfirst)
                            {
                                entity.Isfirst = false;
                                sfcdjksh = false;
                            }
                            else
                            {
                                sfcdjksh = true;
                            }

                            for (int i = 0; i < dataCount; i++)
                            {
                                Sumvelocity = Sumvelocity + Convert.ToInt32(jObject["data"][i]["SPEED_SATELLITE"]);
                                Sumsensor = Sumsensor + Convert.ToInt32(jObject["data"][i]["SPEED_SENSOR"]);
                                if (Convert.ToDecimal(jObject["data"][i]["OIL"]) > lom)
                                {
                                    lom = Convert.ToDecimal(jObject["data"][i]["OIL"]);
                                    lomdate = Convert.ToDateTime(jObject["data"][i]["LOCATION_TIME"]);
                                    Longitude = Convert.ToDecimal(jObject["data"][i]["LONGITUDE"]);
                                    Latitude = Convert.ToDecimal(jObject["data"][i]["LATITUDE"]);
                                    j = i;
                                }
                                //i++;
                            }
                            if (dataCount > 0)
                            {
                                Averagrvelocity = Sumvelocity / dataCount;
                                Averagrsensor = Sumsensor / dataCount;
                                if (Averagrvelocity < Averagrsensor)
                                {
                                    Averagrvelocity = Averagrsensor;
                                }
                            }
                        }
                        //entity.Lastoilmax = lom;
                        //entity.Lastoilmaxdate = lomdate;
                        entity.Lasttime = endtime;
                        if (sfcdjksh)
                        {
                            //判断油量值是否为0
                            if (lom == 0)
                            {
                                //油针故障-欧姆值为0
                                await ZeroOhmic(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, omzwl);
                                continue;
                            }
                            else
                            {
                                //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
                                if (Averagrvelocity > sdyz)
                                {
                                    //油针故障-车跑直线
                                    await CarStraightline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, cpzx);
                                    continue;
                                }
                                else
                                {
                                    //油量下降
                                    if ((lom - entity.Lastoilmax) < 0)
                                    {
                                        await OilDecline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, ylycxj);
                                        continue;
                                    }
                                    //油量上升
                                    else if ((entity.Lastoilmax - lom) < 0)
                                    {
                                        await OilRise(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, jyl);
                                        continue;
                                    }
                                    //判断油量曲线凌乱
                                    await CurveMessy(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, qxbdl, qxllbdcs, qxllbdsc);
                                    continue;
                                }
                            }
                        }
                        if (lom > 0)
                        {
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Oilstate = 0;
                        }
                        Thread.Sleep(1);
                    }
                    flag = await _context.SaveChangesAsync() > 0;
                }
                return flag;
            }
            catch (Exception ex)
            {
                log.Error(taskName + "异常信息：" + ex.Message);
                log.Error(taskName + "异常对象：" + ex.Source);
                log.Error(taskName + "调用堆栈：" + ex.StackTrace.Trim());
                log.Error(taskName + "触发方法：" + ex.TargetSite + "\n");
                return false;
            }
        }

        [DisableConcurrentExecution(timeoutInSeconds: 30 * 60)]
        [AutomaticRetry(Attempts = 0)]
        public async Task<bool> OilUpdateAsync_XJDatac()
        {
            bool flag = true;
            var taskName = "XJDatac";
            try
            {
                var query = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId != null && x.UserId != "").OrderBy(x => x.CreateDateTime).Skip(800).Take(400).ToListAsync();
                if (query.Count > 0)
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "Yjconfiguration"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();
                    //车辆停止速度阈值
                    var sdyz = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车辆停止速度阈值").FirstOrDefault().TypeCode);
                    //欧姆值为0时常阈值（小时）
                    var omzwl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "欧姆值为0时常阈值（小时）").FirstOrDefault().TypeCode);
                    //车跑直线时常阈值（小时）
                    var cpzx = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车跑直线时常阈值（小时）").FirstOrDefault().TypeCode);
                    //油量异常下降阈值
                    var ylycxj = Convert.ToDecimal(typeList.Where(a => a.TypeName == "油量异常下降阈值").FirstOrDefault().TypeCode);
                    //加油量阈值
                    var jyl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "加油量阈值").FirstOrDefault().TypeCode);
                    //曲线波动量阈值
                    var qxbdl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线波动量阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱波动次数阈值
                    var qxllbdcs = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱波动次数阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱时常阈值（小时）
                    var qxllbdsc = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱时常阈值（小时）").FirstOrDefault().TypeCode);

                    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted); //车辆巡检设置异常时间数据
                    var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToListAsync(); //读取全部车队数据（大概1200条数据）
                    var XJUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1).ToListAsync(); //读取全部油检用户数据（大概100条数据）
                    //var oilAbnormalList = await _context.OilAbnormal.Where(x => !x.IsDeleted).ToListAsync(); //读取全部油检异常数据
                    var num = 0;
                    var startime = DateTime.Now.AddMinutes(-10);
                    var endtime = DateTime.Now;
                    foreach (var entity in query)
                    {
                        num++;
                        if (entity.Isfirst)
                        {
                            endtime = startime.AddMinutes(3);
                        }
                        else
                        {
                            startime = entity.Lasttime;
                            #region 如果只是在这个基础上加3分钟，如果上次结束时间是几天前的，那就巡检不到最新的数据了
                            //endtime = startime.AddMinutes(3);
                            endtime = DateTime.Now.AddMinutes(-7);
                            #endregion
                        }
                        if (startime < Convert.ToDateTime("2000-01-01 00:00:00"))
                        {
                            startime = DateTime.Now.AddMinutes(-10);
                            endtime = startime.AddMinutes(3);
                        }

                        //if (entity.CarNum == "XRY05E（琼E06113）")
                        //{
                        //    startime = Convert.ToDateTime("2021-05-09 07:03:00");
                        //    endtime = Convert.ToDateTime("2021-05-09 07:06:00");
                        //}

                        // var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
                        CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间
                        var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
                        JObject jObject = (JObject)JsonConvert.DeserializeObject(model);
                        //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
                        //var CarList = json1.ToList();
                        //获取两分钟时间段内油量最大值
                        decimal lom = 0;
                        DateTime lomdate = DateTime.Now;
                        //int i = 0;
                        int j = 0;
                        int Averagrvelocity = 0;
                        int Sumvelocity = 0;
                        int Averagrsensor = 0;
                        int Sumsensor = 0;
                        bool sfcdjksh = false;
                        decimal Longitude = 0;
                        decimal Latitude = 0;
                        var dataCount = Convert.ToInt32(jObject["dataCount"]);
                        if (dataCount > 0)
                        {
                            if (entity.Isfirst)
                            {
                                entity.Isfirst = false;
                                sfcdjksh = false;
                            }
                            else
                            {
                                sfcdjksh = true;
                            }

                            for (int i = 0; i < dataCount; i++)
                            {
                                Sumvelocity = Sumvelocity + Convert.ToInt32(jObject["data"][i]["SPEED_SATELLITE"]);
                                Sumsensor = Sumsensor + Convert.ToInt32(jObject["data"][i]["SPEED_SENSOR"]);
                                if (Convert.ToDecimal(jObject["data"][i]["OIL"]) > lom)
                                {
                                    lom = Convert.ToDecimal(jObject["data"][i]["OIL"]);
                                    lomdate = Convert.ToDateTime(jObject["data"][i]["LOCATION_TIME"]);
                                    Longitude = Convert.ToDecimal(jObject["data"][i]["LONGITUDE"]);
                                    Latitude = Convert.ToDecimal(jObject["data"][i]["LATITUDE"]);
                                    j = i;
                                }
                                //i++;
                            }
                            if (dataCount > 0)
                            {
                                Averagrvelocity = Sumvelocity / dataCount;
                                Averagrsensor = Sumsensor / dataCount;
                                if (Averagrvelocity < Averagrsensor)
                                {
                                    Averagrvelocity = Averagrsensor;
                                }
                            }
                        }
                        //entity.Lastoilmax = lom;
                        //entity.Lastoilmaxdate = lomdate;
                        entity.Lasttime = endtime;
                        if (sfcdjksh)
                        {
                            //判断油量值是否为0
                            if (lom == 0)
                            {
                                //油针故障-欧姆值为0
                                await ZeroOhmic(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, omzwl);
                                continue;
                            }
                            else
                            {
                                //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
                                if (Averagrvelocity > sdyz)
                                {
                                    //油针故障-车跑直线
                                    await CarStraightline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, cpzx);
                                    continue;
                                }
                                else
                                {
                                    //油量下降
                                    if ((lom - entity.Lastoilmax) < 0)
                                    {
                                        await OilDecline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, ylycxj);
                                        continue;
                                    }
                                    //油量上升
                                    else if ((entity.Lastoilmax - lom) < 0)
                                    {
                                        await OilRise(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, jyl);
                                        continue;
                                    }
                                    //判断油量曲线凌乱
                                    await CurveMessy(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, qxbdl, qxllbdcs, qxllbdsc);
                                    continue;
                                }
                            }
                        }
                        if (lom > 0)
                        {
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Oilstate = 0;
                        }
                        Thread.Sleep(1);
                    }
                    flag = await _context.SaveChangesAsync() > 0;
                }
                return flag;
            }
            catch (Exception ex)
            {
                log.Error(taskName + "异常信息：" + ex.Message);
                log.Error(taskName + "异常对象：" + ex.Source);
                log.Error(taskName + "调用堆栈：" + ex.StackTrace.Trim());
                log.Error(taskName + "触发方法：" + ex.TargetSite + "\n");
                return false;
            }
        }

        [DisableConcurrentExecution(timeoutInSeconds: 30 * 60)]
        [AutomaticRetry(Attempts = 0)]
        public async Task<bool> OilUpdateAsync_XJDatad()
        {
            bool flag = true;
            var taskName = "XJDatad";
            try
            {
                var query = await _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle && x.UserId != null && x.UserId != "").OrderBy(x => x.CreateDateTime).Skip(1200).Take(400).ToListAsync();
                if (query.Count > 0)
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "Yjconfiguration"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();
                    //车辆停止速度阈值
                    var sdyz = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车辆停止速度阈值").FirstOrDefault().TypeCode);
                    //欧姆值为0时常阈值（小时）
                    var omzwl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "欧姆值为0时常阈值（小时）").FirstOrDefault().TypeCode);
                    //车跑直线时常阈值（小时）
                    var cpzx = Convert.ToDecimal(typeList.Where(a => a.TypeName == "车跑直线时常阈值（小时）").FirstOrDefault().TypeCode);
                    //油量异常下降阈值
                    var ylycxj = Convert.ToDecimal(typeList.Where(a => a.TypeName == "油量异常下降阈值").FirstOrDefault().TypeCode);
                    //加油量阈值
                    var jyl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "加油量阈值").FirstOrDefault().TypeCode);
                    //曲线波动量阈值
                    var qxbdl = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线波动量阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱波动次数阈值
                    var qxllbdcs = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱波动次数阈值").FirstOrDefault().TypeCode);
                    //曲线凌乱时常阈值（小时）
                    var qxllbdsc = Convert.ToDecimal(typeList.Where(a => a.TypeName == "曲线凌乱时常阈值（小时）").FirstOrDefault().TypeCode);

                    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted); //车辆巡检设置异常时间数据
                    var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToListAsync(); //读取全部车队数据（大概1200条数据）
                    var XJUserList = await _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1).ToListAsync(); //读取全部油检用户数据（大概100条数据）
                    //var oilAbnormalList = await _context.OilAbnormal.Where(x => !x.IsDeleted).ToListAsync(); //读取全部油检异常数据
                    var num = 0;
                    var startime = DateTime.Now.AddMinutes(-10);
                    var endtime = DateTime.Now;
                    foreach (var entity in query)
                    {
                        num++;
                        if (entity.Isfirst)
                        {
                            endtime = startime.AddMinutes(3);
                        }
                        else
                        {
                            startime = entity.Lasttime;
                            #region 如果只是在这个基础上加3分钟，如果上次结束时间是几天前的，那就巡检不到最新的数据了
                            //endtime = startime.AddMinutes(3);
                            endtime = DateTime.Now.AddMinutes(-7);
                            #endregion
                        }
                        if (startime < Convert.ToDateTime("2000-01-01 00:00:00"))
                        {
                            startime = DateTime.Now.AddMinutes(-10);
                            endtime = startime.AddMinutes(3);
                        }
                        // var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
                        CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间
                        var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
                        JObject jObject = (JObject)JsonConvert.DeserializeObject(model);
                        //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
                        //var CarList = json1.ToList();
                        //获取两分钟时间段内油量最大值
                        decimal lom = 0;
                        DateTime lomdate = DateTime.Now;
                        //int i = 0;
                        int j = 0;
                        int Averagrvelocity = 0;
                        int Sumvelocity = 0;
                        int Averagrsensor = 0;
                        int Sumsensor = 0;
                        bool sfcdjksh = false;
                        decimal Longitude = 0;
                        decimal Latitude = 0;
                        var dataCount = Convert.ToInt32(jObject["dataCount"]);
                        if (dataCount > 0)
                        {
                            if (entity.Isfirst)
                            {
                                entity.Isfirst = false;
                                sfcdjksh = false;
                            }
                            else
                            {
                                sfcdjksh = true;
                            }

                            for (int i = 0; i < dataCount; i++)
                            {
                                Sumvelocity = Sumvelocity + Convert.ToInt32(jObject["data"][i]["SPEED_SATELLITE"]);
                                Sumsensor = Sumsensor + Convert.ToInt32(jObject["data"][i]["SPEED_SENSOR"]);
                                if (Convert.ToDecimal(jObject["data"][i]["OIL"]) > lom)
                                {
                                    lom = Convert.ToDecimal(jObject["data"][i]["OIL"]);
                                    lomdate = Convert.ToDateTime(jObject["data"][i]["LOCATION_TIME"]);
                                    Longitude = Convert.ToDecimal(jObject["data"][i]["LONGITUDE"]);
                                    Latitude = Convert.ToDecimal(jObject["data"][i]["LATITUDE"]);
                                    j = i;
                                }
                                //i++;
                            }
                            if (dataCount > 0)
                            {
                                Averagrvelocity = Sumvelocity / dataCount;
                                Averagrsensor = Sumsensor / dataCount;
                                if (Averagrvelocity < Averagrsensor)
                                {
                                    Averagrvelocity = Averagrsensor;
                                }
                            }
                        }
                        //entity.Lastoilmax = lom;
                        //entity.Lastoilmaxdate = lomdate;
                        entity.Lasttime = endtime;
                        if (sfcdjksh)
                        {
                            //判断油量值是否为0
                            if (lom == 0)
                            {
                                //油针故障-欧姆值为0
                                await ZeroOhmic(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, omzwl);
                                continue;
                            }
                            else
                            {
                                //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
                                if (Averagrvelocity > sdyz)
                                {
                                    //油针故障-车跑直线
                                    await CarStraightline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, cpzx);
                                    continue;
                                }
                                else
                                {
                                    //油量下降
                                    if ((lom - entity.Lastoilmax) < 0)
                                    {
                                        await OilDecline(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, ylycxj);
                                        continue;
                                    }
                                    //油量上升
                                    else if ((entity.Lastoilmax - lom) < 0)
                                    {
                                        await OilRise(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, jyl);
                                        continue;
                                    }
                                    //判断油量曲线凌乱
                                    await CurveMessy(entity, motorCadeInfoList, XJUserList, lomdate, Longitude, Latitude, endtime, lom, qxbdl, qxllbdcs, qxllbdsc);
                                    continue;
                                }
                            }
                        }
                        if (lom > 0)
                        {
                            entity.Lastoilmax = lom;
                            entity.Lastoilmaxdate = lomdate;
                            entity.Oilstate = 0;
                        }
                        Thread.Sleep(1);
                    }
                    flag = await _context.SaveChangesAsync() > 0;
                }
                return flag;
            }
            catch (Exception ex)
            {
                log.Error(taskName + "异常信息：" + ex.Message);
                log.Error(taskName + "异常对象：" + ex.Source);
                log.Error(taskName + "调用堆栈：" + ex.StackTrace.Trim());
                log.Error(taskName + "触发方法：" + ex.TargetSite + "\n");
                return false;
            }
        }

        /// 根据id删除：巡检数据
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id)
        {
            //根据id查出相对应需要删除的信息
            var entities = _context.XJData.Where(item => item.Id == id);
            //循环遍历查到的，将状态改为true的
            entities.ForEach(item => item.IsDeleted = true);
            //提交：成功返回true，否则false
            return await _context.SaveChangesAsync() > 0;
        }
        /// <summary>
        /// 客户级别
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<CostomerTypeDto>> SearchcostomerLevel(BaseFilter filters, string typegroupname)
        {
            var query = _context.CostomerType.Where(x => !x.IsDeleted)
              .WhereIf(typegroupname.IsNotBlank(), x => x.CostomerType == typegroupname);
            return await query.Select(x => new CostomerTypeDto
            {
                Id = x.Id,
                CostomerType = x.CostomerType,
            }).ToListAsync();
        }
        /// <summary>
        /// 维护区域
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        //public async Task<List<DistributionAreaDto>> SearchareaName(BaseFilter filters, string typegroupname)
        //{
        //    var query = _context.DistributionArea.Where(x => !x.IsDeleted)
        //        .WhereIf(typegroupname.IsNotBlank(), x => x.AreaName == typegroupname);
        //    return await query.Select(x => new DistributionAreaDto
        //    {
        //        Id = x.Id,
        //        AreaName = x.AreaName,
        //    }).ToListAsync();
        //}
        public async Task<List<TypeDto>> SearchareaName(BaseFilter filters, string typegroupname)
        {
            var query = _context.Type.Where(item => !item.IsDeleted);
            query = query.Where(x => x.TypeGroup.TypeGroupCode.Equals(x.TypeName.Contains("WHArea")));
            return await query.Select(x => new TypeDto
            {
                Id = x.Id,
                TypeName = x.TypeName
            }).ToListAsync();
        }
        /// <summary>
        /// 巡检区域
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<DistributionAreaDto>> SearchxJAreaName(BaseFilter filters, string typegroupname)
        {
            var query = _context.DistributionArea.Where(x => !x.IsDeleted)
              .WhereIf(typegroupname.IsNotBlank(), x => x.XJAreaName == typegroupname);
            return await query.Select(x => new DistributionAreaDto
            {
                Id = x.Id,
                XJAreaName = x.XJAreaName,
            }).ToListAsync();
        }
        /// <summary>
        /// 账号名称
        /// </summary>
        /// <returns></returns>
        public async Task<List<XJUserDto>> SearchloginName()
        {
            var query = await _context.XJUser.Where(x => !x.IsDeleted).ToListAsync();
            List<XJUserDto> list = new List<XJUserDto>();
            foreach (var XJDataDtoentity in query)
            {
                XJUserDto d = new XJUserDto();
                d.CBLAccount = XJDataDtoentity.CBLAccount;
                list.Add(d);
            }
            return list;
        }
        /// <summary>
        /// 车队名称
        /// </summary>
        /// <returns></returns>
        public async Task<List<MotorCadeInfoDto>> SearchmotorCadeName()
        {
            var query = await _context.MotorCadeInfo.Where(x => !x.IsDeleted).ToListAsync();
            List<MotorCadeInfoDto> list = new List<MotorCadeInfoDto>();
            foreach (var XJDataDtoentity in query)
            {
                MotorCadeInfoDto d = new MotorCadeInfoDto();
                d.MotorCadeName = XJDataDtoentity.MotorCadeName;
                list.Add(d);
            }
            return list;
        }
        /// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        public async Task<List<XJUserDto>> SearchcostomerName()
        {
            var query = await _context.XJUser.Where(x => !x.IsDeleted).ToListAsync();
            List<XJUserDto> list = new List<XJUserDto>();
            foreach (var XJDataDtoentity in query)
            {
                XJUserDto d = new XJUserDto();
                d.CostomerName = XJDataDtoentity.CostomerName;
                list.Add(d);
            }
            return list;
        }
        /// <summary>
        /// 车辆名称
        /// </summary>
        /// <returns></returns>
        public async Task<List<CarAbnormalDto>> SearchcarNum(string ID)
        {
            var query = await _context.CarAbnormal.Where(x => !x.IsDeleted && x.XJDataID == ID).ToListAsync();
            List<CarAbnormalDto> list = new List<CarAbnormalDto>();
            foreach (var XJDataDtoentity in query)
            {
                CarAbnormalDto d = new CarAbnormalDto();
                d.CarNum = XJDataDtoentity.CarNum;
                list.Add(d);
            }
            return list;
        }
        /// <summary>
        /// 车辆名称Y
        /// </summary>
        /// <returns></returns>
        public async Task<List<CarAbnormalDto>> SearchcarNumY(string ID)
        {
            var query = await _context.CarAbnormal.Where(x => !x.IsDeleted && x.XJDataID == ID && x.YNAbnormal == "是").ToListAsync();
            List<CarAbnormalDto> list = new List<CarAbnormalDto>();
            foreach (var XJDataDtoentity in query)
            {
                CarAbnormalDto d = new CarAbnormalDto();
                d.CarNum = XJDataDtoentity.CarNum;
                list.Add(d);
            }
            return list;
        }
    }
}