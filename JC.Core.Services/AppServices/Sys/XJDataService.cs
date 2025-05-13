using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Models.XJData;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using System.IO;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.CBLApiModels;
using JC.Core.Data.Entity.XJData;
using Jcts.Core.Infrastructure.Utilities;
using System.Data;
using System.Threading;
using JctsSafe.Core.Infrastructure.Utilities;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 巡检数据
    /// </summary>
    public class XJDataService : IXJDataService
    {
        private readonly ISysService _Sys;
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ICarAbnormalService _CarAbnormalService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public XJDataService(ICarAbnormalService CarAbnormalService, ISysService SysService, MySQLContext context,
            IMapper mapper)
        {
            _Sys = SysService;
            _mapper = mapper;
            _CarAbnormalService = CarAbnormalService;
            _context = context;
        }


        public PagedResult<XJDataDto> SelectList(XJDataFilters filters, IEnumerable<XJDataDto> querySelect, List<XJDataEntity> queryList)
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
            return new PagedResult<XJDataDto>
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
        public async Task<PagedResult<XJDataDto>> SearchAsync(XJDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<XJDataDto>();
            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted && item.XJModel == "车队").ToList();
            var dbset_motorcade = _context.MotorCadeInfo;
            var query_motorcade = dbset_motorcade.Where(x => !x.IsDeleted && query.Contains(dbSet.FirstOrDefault(z => z.Id== x.XJUserId))&& x.IsXJ == "是" );
            //查询巡检数据
            var dbSet_XJData = _context.XJData;
            var query_XJData = dbSet_XJData.Where(item => !item.IsDeleted && query_motorcade.Contains(dbset_motorcade.FirstOrDefault(x => x.Id == item.MotorCadeid)));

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
            var query_XJDatalist = query_XJData.OrderByDescending(item => item.CreateDateTime).OrderBy(x => x.CostomerName).ToList();
            var querySelect = query_XJDatalist.Select(item => new XJDataDto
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
            });

            return SelectList(filters, querySelect, query_XJDatalist);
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
            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted && item.XJModel == "账号").ToList();
            var dbset_motorcade = _context.MotorCadeInfo;
            var query_motorcade = dbset_motorcade.Where(x => !x.IsDeleted && query.Contains(dbSet.FirstOrDefault(z => z.Id == x.XJUserId)) && x.IsXJ == "是");

            var dbSet_XJData = _context.XJData;
            var query_XJData = dbSet_XJData.Where(item => !item.IsDeleted && query_motorcade.Contains(dbset_motorcade.FirstOrDefault(x => x.Id == item.MotorCadeid)));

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

            var query_XJData_List = await query_XJData.OrderByDescending(item => item.CreateDateTime).ToListAsync();
            List<XJDataDto> query_XJDataDto_List = query_XJData_List.GroupBy(w => new { w.LoginName })
                .Select(item => new XJDataDto
                {
                    Id = item.FirstOrDefault().Id,
                    XJDate = item.FirstOrDefault().XJDate,//上次巡检时间
                    Gttime = item.Max(max => max.Gttime),//上次沟通时间
                    Gttimestring = item.Max(max => max.Gttime) != null ? Convert.ToDateTime(item.Max(max => max.Gttime)).ToString("yyyy-MM-dd HH:mm") : "",
                    OverdueState = item.FirstOrDefault(x => x.OverdueState == "超期") == null ?"未超期":"超期",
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
                    XJAreaName = item.FirstOrDefault(x => x.XJAreaName != null && x.XJAreaName != "") == null ? "" : item.FirstOrDefault(x => x.XJAreaName != null && x.XJAreaName != "").XJAreaName,
                    Area = item.FirstOrDefault(x => x.Area != null && x.Area != "") == null ? "" : item.FirstOrDefault(x => x.Area != null && x.Area != "").Area,
                }).ToList();

            return new PagedResult<XJDataDto>
            {
                rows = query_XJDataDto_List.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList(),
                records = query_XJDataDto_List.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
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
            //    query = query.Where(x => x.AbnormalType.Contains(filters.processFlg));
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
                    Remarks = x.Remarks,
                    CarNumber = x.CarNumber,
                    MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                    plNum=x.plNum,
                    csNum=x.csNum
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
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber,
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        plNum = x.plNum,
                        csNum = x.csNum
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
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber,
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        plNum = x.plNum,
                        csNum = x.csNum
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
                        Remarks = x.Remarks,
                        CarNumber = x.CarNumber,
                        MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                        plNum = x.plNum,
                        csNum = x.csNum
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
                            Remarks = x.Remarks,
                            CarNumber = x.CarNumber,
                            MotorCadeName = x.MotorCadeInfo.MotorCadeName,
                            plNum = x.plNum,
                            csNum = x.csNum
                        }).PagingAsync(filters.page, filters.rows);
                    }

                }
            }
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(CarAbnormalFilters filters, string[] id)
        {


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

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("司机电话", typeof(string));
            dt.Columns.Add("是否异常", typeof(string));
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("异常时间", typeof(string));
            dt.Columns.Add("异常时长", typeof(string));
            dt.Columns.Add("本次跟进情况", typeof(string));
           
            dt.Columns.Add("备注", typeof(string));



            foreach (CarAbnormalEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["车牌号"] = ve.CarNum;
                row["司机电话"] = ve.DriverTel;
                row["是否异常"] = ve.YNAbnormal;
                row["异常类型"] = ve.AbnormalType;

                if (ve.AbnormalDate != null)
                {
                    row["异常时间"] = ve.AbnormalDate.Value.ToString("yyyy-MM-dd");
                    TimeSpan span = DateTime.Now.Subtract(ve.AbnormalDate.Value);


                    row["异常时长"] = span.Days + "天" + span.Hours + "时" + span.Minutes + "分";
                }
                else
                {
                    row["异常时间"] = "";

                    row["异常时长"] = 0 + "天" + 0 + "时" + 0 + "分";
                    //ve.AbnormalDurationString = 0 + "天" + 0 + "时" + 0 + "分";

                    //if (ve.AbnormalDate != null)
                    //    row["异常时间"] = ve.AbnormalDate.Value.ToString("yyyy-MM-dd");
                    //else
                    //    row["异常时间"] = "";
                }
                row["本次跟进情况"] = ve.FollowUp;
                row["备注"] = ve.Remarks;
             
             



                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "巡检查看帐号下车辆信息.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "巡检查看帐号下车辆信息";//title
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

        /// <summary>
        ///根据巡检用户更新所有巡检数据及车队，车辆
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync_XJDataBackup()
        {

            try
            {
                //查出所有巡检用户，巡检标识typenum == 0
                var XJUser_List = _context.XJUser.Where(item => !item.IsDeleted && item.Typenum == 0 /*&& item.Id == "eae09770814447938351b104bbae3497"*/).OrderByDescending(x => x.CreateDateTime).ToList();

                //查询异常间隔时间表
                var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
                var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
                var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

                CarXJAbnormalTime_Data.FirstOrDefault().XJTime = DateTime.Now;   //巡检时间

                //循环遍历所有巡检用户-----------------测试能正常走完巡检用户-----------------
                foreach (var item_XJUser in XJUser_List)
                {
                    //车百路：获取用户信息
                    var GetUserInfo = await _Sys.GetUserInfo(item_XJUser.CBLId);
                    JObject json_GetUserInfo = (JObject)JsonConvert.DeserializeObject(GetUserInfo);

                    //判断车百路中是否存在此巡检用户
                    if ((json_GetUserInfo["response"]["data"]).ToString() != "[]")
                    {

                        //根据巡检用户id查询用户下车队
                        var MotorcadeInfo_List = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.XJUserId == item_XJUser.Id).ToList();
                        //当用户下无车队时就不跳过不做操作
                        if (MotorcadeInfo_List.Count() > 0)
                        {

                            //遍历循环车队，以去车百路中查询最新车队信息-----------------测试能正常走完车队-----------------
                            foreach (var item_MotorcadeInfo in MotorcadeInfo_List)
                            {

                                //车百路：获取车队信息
                                var GetMotorCade = await _Sys.GetMotorCade(item_MotorcadeInfo.CBLId);
                                JObject json_GetMotorCade = (JObject)JsonConvert.DeserializeObject(GetMotorCade);

                                //车百路：根据车队ID获取车辆总数(根据车百路用户id与车队id查询车队下的车辆总数)
                                var GetMotorCadeCarSum = await _Sys.GetMotorCadeCarSum(item_XJUser.CBLId, item_MotorcadeInfo.CBLId);

                                //判断车百路中是否存在此车队
                                if (json_GetMotorCade["data"].ToString() != "[]")
                                {

                                    //更新车队信息----------------测试能正常更新----------------------
                                    //根据车队id查出相应的数据
                                    var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == item_MotorcadeInfo.Id);
                                    entity_MotorCadeInfo.CarNum = GetMotorCadeCarSum;//车队车辆数
                                    entity_MotorCadeInfo.UpdateTime = DateTime.Now;

                                    //更新XJDta巡检表--------------测试能正常更新----------------------
                                    var entity_XJData = await _context.XJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CBLId == item_MotorcadeInfo.CBLId && u.MotorCadeid == item_MotorcadeInfo.Id);
                                    entity_XJData.SumNum = GetMotorCadeCarSum.ToString();//车队车辆数
                                    entity_XJData.XJDate = DateTime.Now.ToString();//上次沟通时间
                                    entity_XJData.UpdateTime = DateTime.Now;


                                    //开始处理车辆终端---------------start测试正常走完---------------
                                    //创建List集合，用于存放车辆终端的TERMINALS_ID
                                    List<JToken> list = new List<JToken>();
                                    //车百路：根据用户与车队获取终端
                                    string rs_GetUserAndCar = await _Sys.GetDataByTerminalsForMotor(item_XJUser.CBLId, item_MotorcadeInfo.CBLId);
                                    JObject json4 = (JObject)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                                    //JArray json4 = (JArray)JsonConvert.DeserializeObject(rs_GetUserAndCar);
                                    var CarList = json4["response"]["data"].ToList();
                                    foreach (var item in CarList)
                                    {
                                        var TERMINALS_ID = item["TERMINALS_ID"];
                                        list.Add(TERMINALS_ID.ToString());
                                    }
                                    //-----------------------end-----------------------


                                    //判断车百路车队下是否有车辆终端
                                    if (rs_GetUserAndCar != "[]")
                                    {

                                        //【特殊情况】为一次性查询后终端数据超过164辆车时，将车进行分割为小于或等于 <= 164以下
                                        #region
                                        //定义一个JToken集合用来存放最后的终端数据
                                        List<JToken> rs_ZDList = new List<JToken>();
                                        //当一次性查询终端数超过164时，需要将其分组操作
                                        if (list.Count() > 164)
                                        {
                                            List<List<JToken>> listGroup = new List<List<JToken>>();//得到分割的组数
                                                                                                    //以164为一组分割
                                            int j = 164;
                                            for (int x = 0; x < list.Count; x += 164)
                                            {
                                                List<JToken> cList = new List<JToken>();
                                                cList = list.Take(j).Skip(x).ToList();
                                                j += 164;
                                                listGroup.Add(cList);
                                            }

                                            List<JToken> Z_List = new List<JToken>();
                                            //将分好的组进行循环
                                            foreach (var item_listGroup in listGroup)
                                            {
                                                var terminastring = "";
                                                //将集合转为Json格式
                                                foreach (var TERMINALS_ID in item_listGroup)
                                                {

                                                    if (terminastring == "")
                                                    {
                                                        terminastring = TERMINALS_ID.ToString();
                                                    }
                                                    else
                                                    {
                                                        terminastring = terminastring + "," + TERMINALS_ID.ToString();
                                                    }
                                                }
                                                //将集合转为Json格式
                                                String json_ = JsonConvert.SerializeObject(item_listGroup);
                                                //车百路：根据TERMINALS_ID获取最后终端数据
                                                string Get_ = await _Sys.GetTerminalsInfo(terminastring);
                                                JObject JK_Json = (JObject)JsonConvert.DeserializeObject(Get_);

                                                Z_List.AddRange(JK_Json["response"]["data"].ToList());
                                            }
                                            rs_ZDList = Z_List;
                                        }
                                        else
                                        {
                                            List<List<JToken>> listGroup = new List<List<JToken>>();
                                            listGroup.Add(list);

                                            List<JToken> Z_List = new List<JToken>();
                                            //将分好的组进行循环
                                            foreach (var item_listGroup in listGroup)
                                            {
                                                var terminastring = "";
                                                //将集合转为Json格式
                                                foreach (var TERMINALS_ID in item_listGroup)
                                                {

                                                    if (terminastring == "")
                                                    {
                                                        terminastring = TERMINALS_ID.ToString();
                                                    }
                                                    else
                                                    {
                                                        terminastring = terminastring + "," + TERMINALS_ID.ToString();
                                                    }
                                                }
                                                if (terminastring != "")
                                                {
                                                    String json_ = JsonConvert.SerializeObject(item_listGroup);
                                                    //车百路：根据TERMINALS_ID获取最后终端数据
                                                    string Get_ = await _Sys.GetTerminalsInfo(terminastring);
                                                    JObject JK_Json = (JObject)JsonConvert.DeserializeObject(Get_);

                                                    Z_List.AddRange(JK_Json["response"]["data"].ToList());
                                                }

                                            }
                                            rs_ZDList = Z_List;

                                        }
                                        #endregion


                                        //对比车百路与OA中的车辆，存在则更新，不存则从OA中删除-----------
                                        #region
                                        //本地车辆
                                        var CarAbnormal_List = _context.CarAbnormal.Where(u => !u.IsDeleted && u.XJDataID == entity_XJData.Id).ToList();
                                        //车百路车辆
                                        var ISNONULL_CarAbnormal_List = CarList.ToList();

                                        //创建一个字典，作为容器
                                        Dictionary<string, string> dic = new Dictionary<string, string>();
                                        //循环往容器内加车百路车辆
                                        foreach (var itemCBL in ISNONULL_CarAbnormal_List)
                                        {
                                            dic.Add(itemCBL["TERMINALS_ID"].ToString(), itemCBL["TERMINALS_ID"].ToString());
                                        }
                                        //循环遍历本地车辆
                                        foreach (var itemOA in CarAbnormal_List)
                                        {
                                            //进行对比key后删除
                                            if (!dic.ContainsKey(itemOA.TerminalID))
                                            {
                                                //删除
                                                var entities = _context.CarAbnormal.Attach(itemOA);
                                                //Remove()起到了标记当前对象为删除状态，可以删除
                                                _context.CarAbnormal.Remove(itemOA);

                                            }
                                        }
                                        #endregion


                                        var NormalNum_Count = 0;//正常车辆数
                                        var AbnormalNum_Count = 0;//异常车辆数
                                        var ProcessNum_Count = 0;//未处理车辆数
                                        var NeedMaintainNum_Count = 0;//需要维护车辆数
                                        var NomaintainNum_Count = 0;//未安排维护车辆数

                                        //【车从未上过线】
                                        #region
                                        if (CarList.Count != rs_ZDList.Count)
                                        {
                                            foreach (var item in CarList)
                                            {
                                                int flg = 0;
                                                foreach (var item1 in rs_ZDList)
                                                {
                                                    if (item1["TERMINALS_ID"].ToString() == item["TERMINALS_ID"].ToString())
                                                    {
                                                        flg = 1;
                                                        break;
                                                    }
                                                }
                                                if (flg == 0)
                                                {
                                                    AbnormalNum_Count += 1;
                                                    var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item["TERMINALS_ID"].ToString() && u.XJDataID == entity_XJData.Id);//根据TerminaID与巡检ID去查询
                                                    if (entity_CarAbnormal == null)
                                                    {
                                                        ProcessNum_Count += 1;
                                                        string rs_ZDXX = await _Sys.GetDataFrom(item["TERMINALS_ID"].ToString());  //0304     ID=578不返回数据
                                                        JObject json6 = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                                                        var rs_ZDXXList = json6["data"].ToList();

                                                        //循环终端
                                                        foreach (var item1 in rs_ZDXXList)
                                                        {
                                                            CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                                                            {
                                                                TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                                                                SimID = item1["SIM_ID"].ToString(),//Sim卡号
                                                                CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                                                                CarNumber = "",//自编号
                                                                MotorCadeInfoId = item_MotorcadeInfo.Id, //所属车队ID
                                                                CBLId = "",//车百路平台车辆ID                                     
                                                                YNAbnormal = "是",//是否异常
                                                                AbnormalType = "离线",//异常类型
                                                                AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                                                                AbnormalDuration = 0,//异常时长
                                                                TimeUnit = DW,
                                                                FollowUp = "",//本次跟进情况
                                                                QThreemaintain = "",//前三次维护情况                           
                                                                XJDataID = entity_XJData.Id,//巡检数据ID
                                                                Remarks = ""//备注
                                                            };
                                                            var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (entity_CarAbnormal.IsFollow == null)
                                                            ProcessNum_Count += 1;
                                                        else if (entity_CarAbnormal.IsFollow == "是")
                                                        {
                                                            NeedMaintainNum_Count += 1;
                                                            if (entity_CarAbnormal.IsMaintain != "已安排")
                                                                NomaintainNum_Count += 1;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        #endregion


                                        //循环车队下车百路的车辆终端
                                        foreach (var item1 in rs_ZDList)
                                        {

                                            var DISPLAY_NAME = item1["DISPLAY_NAME"];//车牌号
                                            var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                                            var IO_STATE = item1["IO_STATE"];//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}

                                            var SPEED_SATELLITE = item1["SPEED_SATELLITE"];//卫星速度
                                            var SPEED_SENSOR = item1["SPEED_SENSOR"];//传感器速度

                                            var ACC_CHANGE_TIME = item1["ACC_CHANGE_TIME"];//ACC开时，点火续时：当前时间
                                            var ACCON_STATIC_FLAG = item1["ACCON_STATIC_FLAG"];
                                            var ACCON_STATIC_TIME = item1["ACCON_STATIC_TIME"];//静止续时：当前时间
                                            var VOLTAGE = item1["VOLTAGE"];//电压

                                            var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                                            var LONGITUDE = item1["LONGITUDE"];//经度
                                            var LATITUDE = item1["LATITUDE"];//纬度                                

                                            //CarXJAbnormalTime_Data.FirstOrDefault().UpdateTime = DateTime.Now;   //巡检时间

                                            //车百路终端最后一次传回的位置时间
                                            var ssss = LOCATION_TIME.ToString();
                                            var CBLLasTime = Convert.ToDateTime(ssss);
                                            //当前时间
                                            DateTime GetNowTime = DateTime.Now;
                                            //目前已经离线的时长
                                            System.TimeSpan T3 = GetNowTime - CBLLasTime;
                                            if (item1["TERMINALS_ID"].ToString() == "31661")
                                            {
                                                var aaa = "31661";
                                            }

                                            //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                                            var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.TerminalID == item1["TERMINALS_ID"].ToString() && u.XJDataID == entity_XJData.Id);//根据TerminaID与巡检ID去查询

                                            string AbnormalType = "";  //异常类型
                                            string YNAbnormal = "";    //是否异常
                                            DateTime? AbnormalDate = null;//异常时间
                                            double getMinute = 0;

                                            if (DW == "分钟")
                                            {
                                                getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                                                getMinute = Convert.ToInt32(getMinute);

                                                //判断终端离线时间是否大于设置的异常间隔时间
                                                if (getMinute > Convert.ToInt32(JGSJ))
                                                {
                                                    //当为异常时，将异常车辆加入车辆异常表
                                                    AbnormalNum_Count += 1;
                                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                    YNAbnormal = "是";
                                                    AbnormalDate = CBLLasTime;
                                                }
                                                else
                                                {
                                                    //在不离线的基础之上，判断是否不定位                                        
                                                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                    {
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "不定位";
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else  //车辆正常时
                                                    {
                                                        NormalNum_Count += 1;
                                                        AbnormalType = "";//当为大于设定时间时，为离线
                                                        YNAbnormal = "否";
                                                        AbnormalDate = null;
                                                        getMinute = 0;
                                                    }
                                                }
                                            }
                                            if (DW == "小时")
                                            {
                                                getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                                                getMinute = Convert.ToInt32(getMinute);

                                                //判断终端离线时间是否大于设置的异常间隔时间
                                                if (getMinute > Convert.ToInt32(JGSJ))
                                                {
                                                    //当为异常时，将异常车辆加入车辆异常表
                                                    AbnormalNum_Count += 1;
                                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                    YNAbnormal = "是";
                                                    AbnormalDate = CBLLasTime;
                                                }
                                                else
                                                {
                                                    //在不离线的基础之上，判断是否不定位                                       
                                                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                    {
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "不定位";
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else  //车辆正常时
                                                    {
                                                        NormalNum_Count += 1;
                                                        AbnormalType = "";//当为大于设定时间时，为离线
                                                        YNAbnormal = "否";
                                                        AbnormalDate = null;
                                                        getMinute = 0;
                                                    }
                                                }
                                            }
                                            if (DW == "天")
                                            {
                                                getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                                                getMinute = Convert.ToInt32(getMinute);

                                                //判断终端离线时间是否大于设置的异常间隔时间
                                                if (getMinute > Convert.ToInt32(JGSJ))
                                                {
                                                    //当为异常时，将异常车辆加入车辆异常表
                                                    AbnormalNum_Count += 1;
                                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                    YNAbnormal = "是";
                                                    AbnormalDate = CBLLasTime;
                                                }
                                                else
                                                {
                                                    //在不离线的基础之上，判断是否不定位
                                                    if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                    {
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "不定位";
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else  //车辆正常时      
                                                    {
                                                        NormalNum_Count += 1;
                                                        AbnormalType = "";//当为大于设定时间时，为离线
                                                        YNAbnormal = "否";
                                                        AbnormalDate = null;
                                                        getMinute = 0;
                                                    }
                                                }
                                            }


                                            //更新数据【正常车辆】
                                            //先查询车百路中此车队下是否存在此车
                                            if (entity_CarAbnormal != null)
                                            {
                                                if (YNAbnormal == "是")
                                                {
                                                    if (entity_CarAbnormal.IsFollow == null)
                                                        ProcessNum_Count += 1;
                                                    else if (entity_CarAbnormal.IsFollow == "是")
                                                    {
                                                        NeedMaintainNum_Count += 1;
                                                        if (entity_CarAbnormal.IsMaintain != "已安排")
                                                            NomaintainNum_Count += 1;
                                                    }
                                                }

                                                //如果此车存在则更新为车百路最新数据
                                                entity_CarAbnormal.TerminalID = item1["TERMINALS_ID"].ToString();//终端ID
                                                entity_CarAbnormal.SimID = item1["SIM_ID"].ToString();//Sim卡号
                                                entity_CarAbnormal.CarNum = item1["DISPLAY_NAME"].ToString();//车牌号
                                                entity_CarAbnormal.CarNumber = "";//自编号
                                                entity_CarAbnormal.MotorCadeInfoId = item_MotorcadeInfo.Id;//所属车队ID

                                                entity_CarAbnormal.CBLId = "";//车百路平台车辆ID
                                                                              //entity_CarAbnormal.DriverTel = "";//司机联系电话

                                                entity_CarAbnormal.YNAbnormal = YNAbnormal;//是否异常
                                                entity_CarAbnormal.AbnormalType = AbnormalType;//异常类型

                                                entity_CarAbnormal.AbnormalDate = AbnormalDate;//异常时间
                                                entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);//异常时长
                                                entity_CarAbnormal.TimeUnit = DW;

                                                //entity_CarAbnormal.FollowUp = "";//本次跟进情况
                                                entity_CarAbnormal.QThreemaintain = "";//前三次维护情况
                                                entity_CarAbnormal.XJDataID = entity_XJData.Id;//巡检数据ID
                                                                                               //entity_CarAbnormal.Remarks = "";//备注
                                                entity_CarAbnormal.UpdateTime = DateTime.Now;

                                            }
                                            else
                                            {

                                                if (YNAbnormal == "是")
                                                {
                                                    ProcessNum_Count += 1;
                                                }
                                                //车百路中无此终端，则删除此车
                                                CarAbnormalAddDto CarAbnormal = new CarAbnormalAddDto()
                                                {
                                                    TerminalID = item1["TERMINALS_ID"].ToString(),//终端ID
                                                    SimID = item1["SIM_ID"].ToString(),//Sim卡号
                                                    CarNum = item1["DISPLAY_NAME"].ToString(),//车牌号
                                                    CarNumber = "",//自编号
                                                    MotorCadeInfoId = item_MotorcadeInfo.Id, //所属车队ID
                                                    CBLId = "",//车百路平台车辆ID                                     
                                                    YNAbnormal = YNAbnormal,//是否异常
                                                    AbnormalType = AbnormalType,//异常类型
                                                    AbnormalDate = CBLLasTime,//异常时间
                                                    AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                                                    TimeUnit = DW,
                                                    XJDataID = entity_XJData.Id,//巡检数据ID
                                                };
                                                var CarAbnormalResult = await _CarAbnormalService.AddAsync(CarAbnormal);

                                            }
                                        }

                                        //更新 总车辆数,正常车辆数,异常车辆数,未处理车辆数
                                        entity_XJData.XJDate = DateTime.Now.ToString();
                                        entity_XJData.UpdateTime = DateTime.Now;
                                        entity_XJData.SumNum = item_MotorcadeInfo.CarNum.ToString();//总车辆数
                                        entity_XJData.NormalNum = NormalNum_Count.ToString();//正常车辆数
                                        entity_XJData.AbnormalNum = AbnormalNum_Count.ToString();//异常车辆数
                                        entity_XJData.ProcessNum = ProcessNum_Count.ToString();//未处理车辆数
                                        entity_XJData.CarNum = NeedMaintainNum_Count;//需要维护车辆数
                                        entity_XJData.NomaintainNum = NomaintainNum_Count.ToString();//未维护车辆数


                                    }
                                    else
                                    {
                                        //车队下无终端进入此处
                                    }



                                }


                            }

                        }


                    }


                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("err:" + ex);
                WriteLog(ex);
            }



            //提交操作
            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 根据巡检用户更新所有巡检数据及车队，车辆
        /// motorcadeInfoAllList：数据库中所有巡检用户的车队
        /// XJDataAllList：数据库中所有巡检数据
        /// carAbnormalAllList：数据库中所有异常车辆数据
        /// usersInfos：所有巡检用户对应的车百路用户数据
        /// motorCadeAllList：所有巡检用户对应的车百路车队数据
        /// terminalsAllList：数据库中所有巡检用户的车队对应的车百路终端信息数据
        /// terminalsInUserAllList：数据库中所有巡检用户对应的车百路用户和终端对应的信息数据
        /// /**************************************************************************************
        ///  * allTERMINALS_IDList 是所有的终端ID集                                               *
        ///  * 这里的所有指的是：                                                                 *
        ///  * 第一步：先根据terminalsAllList和motorcadeInfoAllList中的车队ID查询出终端ID交集a；  *
        ///  * 第二步：然后再根据terminalsInUserAllList和XJUser_List中的用户ID查询出终端ID交集b； *
        ///  * 第三步：最后根据条件终端ID在交集a和交集b中查询出终端ID交集allTERMINALS_IDList;     *
        ///  **************************************************************************************/
        /// terminalsInfoAllList：获取车百路中包含allTERMINALS_IDList数据集的终端数据
        /// XJUser_List：查出所有巡检用户，巡检标识typenum == 0
        /// CBLUserId：所有巡检用户对应车百路用户ID
        /// XJUserId：所有巡检用户ID
        /// motorcadeId：依据所有巡检用户作为条件，获取对应的车百路车队ID
        /// deleteCarAbnormalList：需要删除的异常车辆列表
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateAsync_XJData()
        {
            List<MotorCadeInfoEntity> motorcadeInfoAllList = new List<MotorCadeInfoEntity>(); 
            List<XJDataEntity> XJDataAllList = new List<XJDataEntity>(); 
            List<CarAbnormalEntity> carAbnormalAllList = new List<CarAbnormalEntity>(); 
            List<UsersInfo> usersInfos = new List<UsersInfo>();
            List<MotorCade> motorCadeAllList = new List<MotorCade>(); 
            List<Terminals> terminalsAllList = new List<Terminals>(); 
            List<TerminalsInUser> terminalsInUserAllList = new List<TerminalsInUser>(); 
            IEnumerable<int> allTERMINALS_IDList = null;
            List<TerminalsInfoAPI> terminalsInfoAllList = new List<TerminalsInfoAPI>();
            List<CarAbnormalEntity> deleteCarAbnormalList = new List<CarAbnormalEntity>();
            try
            {
                var XJUser_List = await _context.XJUser.Where(item => !item.IsDeleted && item.Typenum == 0).OrderByDescending(x => x.CreateDateTime).ToListAsync();
                XJDataAllList = await _context.XJData.Where(item => !item.IsDeleted).OrderByDescending(x => x.CreateDateTime).ToListAsync();
                carAbnormalAllList = await _context.CarAbnormal.Where(u => !u.IsDeleted).ToListAsync();
                IEnumerable<string> CBLUserId = XJUser_List.Select(it => it.CBLId);
                IEnumerable<string> XJUserId = XJUser_List.Select(it => it.Id);
                IEnumerable<string> motorcadeId = null;

                var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
                var JGSJ = CarXJAbnormalTime_Data.CarXJAbnormalTime;
                var DW = CarXJAbnormalTime_Data.Company;
                CarXJAbnormalTime_Data.XJTime = DateTime.Now;

                var GetUserInfoList = await _Sys.GetUserInfoList(CBLUserId);
                string responseUserInfoListStr = ResponseDataStr(GetUserInfoList);
                if (responseUserInfoListStr != "[]")
                {
                    usersInfos = JsonHelper.DeserializeJsonToList<UsersInfo>(responseUserInfoListStr);

                    var terminalsInUserAllListStr = await _Sys.GetTerminalsInUserAllList(CBLUserId);
                    var responseterminalsInUserAllListStr = ResponseDataStr(terminalsInUserAllListStr);
                    if (responseterminalsInUserAllListStr != "[]")
                        terminalsInUserAllList = JsonHelper.DeserializeJsonToList<TerminalsInUser>(responseterminalsInUserAllListStr);

                    var XJUserIdArr = XJUserId.ToArray();
                    motorcadeInfoAllList = await _context.MotorCadeInfo.Where(item => !item.IsDeleted && XJUserIdArr.Contains(item.XJUserId) && item.IsXJ == "是").ToListAsync();
                    if (null != motorcadeInfoAllList && motorcadeInfoAllList.Count > 0)
                    {
                        motorcadeId = motorcadeInfoAllList.Select(it => it.CBLId);
                        var terminalsAllListStr = await _Sys.GetTerminalsAllList(motorcadeId);
                        var responseterminalsAllListStr = ResponseDataStr(terminalsAllListStr);
                        if (responseterminalsAllListStr != "[]")
                        {
                            terminalsAllList = JsonHelper.DeserializeJsonToList<Terminals>(responseterminalsAllListStr);
                            allTERMINALS_IDList = GetAllTERMINALS_IDList(motorcadeInfoAllList, terminalsAllList, terminalsInUserAllList, XJUser_List);

                            var terminalsInfoListStr = await _Sys.GetTerminalsInfoList(allTERMINALS_IDList);
                            var responseTerminalsInfoListStr = ResponseDataStr(terminalsInfoListStr);
                            if (responseTerminalsInfoListStr != "[]")
                                terminalsInfoAllList = JsonHelper.DeserializeJsonToList<TerminalsInfoAPI>(responseTerminalsInfoListStr);
                        }

                        var motorCadeAllListStr = await _Sys.GetMotorCadeList(motorcadeId);
                        var responsemotorCadeAllListStr = ResponseDataStr(motorCadeAllListStr);
                        if (responsemotorCadeAllListStr != "[]")
                            motorCadeAllList = JsonHelper.DeserializeJsonToList<MotorCade>(responsemotorCadeAllListStr);
                    }
                }

                foreach (var item_XJUser in XJUser_List)
                {
                    if (usersInfos.Where(a => a.USER_ID == item_XJUser.CBLId).AnyOne()) //判断车百路中是否存在此巡检用户
                    {
                        var MotorcadeInfo_List = motorcadeInfoAllList.Where(item => item.XJUserId == item_XJUser.Id).ToList(); //根据巡检用户id查询用户下车队
                        if (MotorcadeInfo_List.Count() > 0) //当用户下有车队时往下执行
                        {
                            foreach (var item_MotorcadeInfo in MotorcadeInfo_List) //遍历循环车队，以去车百路中查询最新车队信息
                            {
                                if (motorCadeAllList.Where(a => a.MOTORCADE_ID == item_MotorcadeInfo.CBLId).AnyOne()) //判断车百路中是否存在此车队
                                {
                                    //车百路：根据车队ID获取车辆总数(根据车百路用户id与车队id查询车队下的车辆总数)
                                    List<int> getMotorCadeCarList = GetMotorCadeCarList(terminalsAllList, terminalsInUserAllList, item_XJUser, item_MotorcadeInfo);
                                    var GetMotorCadeCarSum = getMotorCadeCarList.Count();
                                    item_MotorcadeInfo.CarNum = GetMotorCadeCarSum;
                                    item_MotorcadeInfo.UpdateTime = DateTime.Now;
                                    //更新XJDta巡检表
                                    XJDataEntity entity_XJData = XJDataAllList.FirstOrDefault(u => u.CBLId == item_MotorcadeInfo.CBLId && u.MotorCadeid == item_MotorcadeInfo.Id);
                                   
                                    if (null != entity_XJData)
                                    {
                                        //entity_XJData = new XJDataEntity();
                                        //entity_XJData.Id = Guid.NewGuid().ToString("N");
                                        //entity_XJData.CreateDateTime = DateTime.Now;
                                        //entity_XJData.IsDeleted = false;
                                        //entity_XJData.CBLId = item_MotorcadeInfo.CBLId;
                                        //entity_XJData.MotorCadeid = item_MotorcadeInfo.Id;


                                        entity_XJData.SumNum = GetMotorCadeCarSum.ToString();
                                        entity_XJData.XJDate = DateTime.Now.ToString();
                                        entity_XJData.UpdateTime = DateTime.Now;

                                        var TERMINALS_IDArr = getMotorCadeCarList.ToArray();

                                        //开始处理车辆终端

                                        //判断车百路车队下是否有车辆终端
                                        if (GetMotorCadeCarSum > 0)
                                        {
                                            var terminalsInfoLis = terminalsInfoAllList.Where(item => TERMINALS_IDArr.Contains(item.TERMINALS_ID)).ToList();
                                            AddDeleteCarAbnormal(carAbnormalAllList, deleteCarAbnormalList, getMotorCadeCarList, entity_XJData.Id);

                                            var NormalNum_Count = 0;//正常车辆数
                                            var AbnormalNum_Count = 0;//异常车辆数
                                            var ProcessNum_Count = 0;//处理车辆数
                                            var NeedMaintainNum_Count = 0;//需要维护车辆数
                                            var NomaintainNum_Count = 0;//未安排维护车辆数

                                            //【车从未上过线】
                                            #region
                                            if (getMotorCadeCarList.Count() != terminalsInfoLis.Count)
                                            {
                                                foreach (var item in getMotorCadeCarList)
                                                {
                                                    int flg = 0;
                                                    foreach (var item1 in terminalsInfoLis)
                                                    {
                                                        if (item1.TERMINALS_ID.ToString() == item.ToString())
                                                        {
                                                            flg = 1;
                                                            break;
                                                        }
                                                    }
                                                    if (flg == 0)
                                                    {
                                                        AbnormalNum_Count += 1;
                                                        var entity_CarAbnormal = carAbnormalAllList.FirstOrDefault(u => u.TerminalID == item.ToString() && u.XJDataID == entity_XJData.Id);//根据TerminaID与巡检ID去查询
                                                        if (entity_CarAbnormal == null)
                                                        {
                                                            ProcessNum_Count += 1;

                                                            var motorCadeCarTerminalsLis = terminalsInfoAllList.Where(it => it.TERMINALS_ID == item).ToList();

                                                            foreach (var item1 in motorCadeCarTerminalsLis)
                                                            {
                                                                _context.CarAbnormal.Add(new CarAbnormalEntity
                                                                {
                                                                    Id = Guid.NewGuid().ToString("N"),
                                                                    CreateDateTime = DateTime.Now,
                                                                    IsDeleted = false,
                                                                    TerminalID = item1.TERMINALS_ID.ToString(),
                                                                    SimID = item1.SIM_ID.ToString(),
                                                                    CarNum = item1.DISPLAY_NAME.ToString(),
                                                                    CarNumber = item1.SELF_MADE_NUMBER,
                                                                    MotorCadeInfoId = item_MotorcadeInfo.Id,
                                                                    CBLId = "",
                                                                    YNAbnormal = "是",
                                                                    AbnormalType = "离线",
                                                                    AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),
                                                                    AbnormalDuration = 0,
                                                                    TimeUnit = DW,
                                                                    FollowUp = "",
                                                                    QThreemaintain = "",
                                                                    XJDataID = entity_XJData.Id,
                                                                    Remarks = ""
                                                                });
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (entity_CarAbnormal.IsFollow == null)
                                                                ProcessNum_Count += 1;
                                                            else if (entity_CarAbnormal.IsFollow == "是")
                                                            {
                                                                NeedMaintainNum_Count += 1;
                                                                if (entity_CarAbnormal.IsMaintain != "已安排")
                                                                    NomaintainNum_Count += 1;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            #endregion

                                            //循环车队下车百路的车辆终端
                                            foreach (var item1 in terminalsInfoLis)
                                            {
                                                var DISPLAY_NAME = item1.DISPLAY_NAME;
                                                var LOCATION_TIME = item1.LOCATION_TIME;
                                                var IO_STATE = item1.IO_STATE;
                                                var SPEED_SATELLITE = item1.SPEED_SATELLITE;
                                                var SPEED_SENSOR = item1.SPEED_SENSOR;
                                                var ACC_CHANGE_TIME = item1.ACC_CHANGE_TIME;
                                                var ACCON_STATIC_FLAG = item1.ACCON_STATIC_FLAG;
                                                var ACCON_STATIC_TIME = item1.ACCON_STATIC_TIME;
                                                var VOLTAGE = item1.VOLTAGE;
                                                var STATE = item1.STATE;
                                                var LONGITUDE = item1.LONGITUDE;
                                                var LATITUDE = item1.LATITUDE;
                                                //车百路终端最后一次传回的位置时间
                                                var ssss = LOCATION_TIME.ToString();
                                                var CBLLasTime = Convert.ToDateTime(ssss);
                                                //当前时间
                                                DateTime GetNowTime = DateTime.Now;
                                                //目前已经离线的时长
                                                TimeSpan T3 = GetNowTime - CBLLasTime;
                                                //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                                                var entity_CarAbnormal = carAbnormalAllList.FirstOrDefault(u => u.TerminalID == item1.TERMINALS_ID.ToString() && u.XJDataID == entity_XJData.Id);//根据TerminaID与巡检ID去查询

                                                string AbnormalType = "";  //异常类型
                                                string YNAbnormal = "";    //是否异常
                                                DateTime? AbnormalDate = null;//异常时间
                                                double getMinute = 0;
                                                if (DW == "分钟")
                                                {
                                                    getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                                                    getMinute = Convert.ToInt32(getMinute);

                                                    //判断终端离线时间是否大于设置的异常间隔时间
                                                    if (getMinute > Convert.ToInt32(JGSJ))
                                                    {
                                                        //当为异常时，将异常车辆加入车辆异常表
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else
                                                    {
                                                        //在不离线的基础之上，判断是否不定位                                        
                                                        if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                        {
                                                            AbnormalNum_Count += 1;
                                                            AbnormalType = "不定位";
                                                            YNAbnormal = "是";
                                                            AbnormalDate = CBLLasTime;
                                                        }
                                                        else  //车辆正常时
                                                        {
                                                            NormalNum_Count += 1;
                                                            AbnormalType = "";//当为大于设定时间时，为离线
                                                            YNAbnormal = "否";
                                                            AbnormalDate = null;
                                                            getMinute = 0;
                                                        }
                                                    }
                                                }
                                                if (DW == "小时")
                                                {
                                                    getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                                                    getMinute = Convert.ToInt32(getMinute);

                                                    //判断终端离线时间是否大于设置的异常间隔时间
                                                    if (getMinute > Convert.ToInt32(JGSJ))
                                                    {
                                                        //当为异常时，将异常车辆加入车辆异常表
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else
                                                    {
                                                        //在不离线的基础之上，判断是否不定位                                       
                                                        if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                        {
                                                            AbnormalNum_Count += 1;
                                                            AbnormalType = "不定位";
                                                            YNAbnormal = "是";
                                                            AbnormalDate = CBLLasTime;
                                                        }
                                                        else  //车辆正常时
                                                        {
                                                            NormalNum_Count += 1;
                                                            AbnormalType = "";//当为大于设定时间时，为离线
                                                            YNAbnormal = "否";
                                                            AbnormalDate = null;
                                                            getMinute = 0;
                                                        }
                                                    }
                                                }
                                                if (DW == "天")
                                                {
                                                    getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                                                    getMinute = Convert.ToInt32(getMinute);

                                                    //判断终端离线时间是否大于设置的异常间隔时间
                                                    if (getMinute > Convert.ToInt32(JGSJ))
                                                    {
                                                        //当为异常时，将异常车辆加入车辆异常表
                                                        AbnormalNum_Count += 1;
                                                        AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                                        YNAbnormal = "是";
                                                        AbnormalDate = CBLLasTime;
                                                    }
                                                    else
                                                    {
                                                        //在不离线的基础之上，判断是否不定位
                                                        if ((Convert.ToInt64(STATE) & 0x02) != 0x02)
                                                        {
                                                            AbnormalNum_Count += 1;
                                                            AbnormalType = "不定位";
                                                            YNAbnormal = "是";
                                                            AbnormalDate = CBLLasTime;
                                                        }
                                                        else  //车辆正常时      
                                                        {
                                                            NormalNum_Count += 1;
                                                            AbnormalType = "";//当为大于设定时间时，为离线
                                                            YNAbnormal = "否";
                                                            AbnormalDate = null;
                                                            getMinute = 0;
                                                        }
                                                    }
                                                }

                                                //更新数据【正常车辆】
                                                //先查询车百路中此车队下是否存在此车
                                                if (entity_CarAbnormal != null)
                                                {
                                                    if (YNAbnormal == "是")
                                                    {
                                                        if (entity_CarAbnormal.IsFollow == null)
                                                            ProcessNum_Count += 1;
                                                        else if (entity_CarAbnormal.IsFollow == "是")
                                                        {
                                                            NeedMaintainNum_Count += 1;
                                                            if (entity_CarAbnormal.IsMaintain != "已安排")
                                                                NomaintainNum_Count += 1;
                                                        }
                                                    }
                                                    //如果此车存在则更新为车百路最新数据
                                                    entity_CarAbnormal.TerminalID = item1.TERMINALS_ID.ToString();
                                                    entity_CarAbnormal.SimID = item1.SIM_ID.ToString();
                                                    entity_CarAbnormal.CarNum = item1.DISPLAY_NAME.ToString();
                                                    entity_CarAbnormal.CarNumber = item1.SELF_MADE_NUMBER;
                                                    entity_CarAbnormal.MotorCadeInfoId = item_MotorcadeInfo.Id;
                                                    entity_CarAbnormal.CBLId = "";
                                                    entity_CarAbnormal.YNAbnormal = YNAbnormal;
                                                    entity_CarAbnormal.AbnormalType = AbnormalType;
                                                    entity_CarAbnormal.AbnormalDate = AbnormalDate;
                                                    entity_CarAbnormal.AbnormalDuration = Convert.ToInt32(getMinute);
                                                    entity_CarAbnormal.TimeUnit = DW;
                                                    entity_CarAbnormal.QThreemaintain = "";
                                                    entity_CarAbnormal.XJDataID = entity_XJData.Id;
                                                    entity_CarAbnormal.UpdateTime = DateTime.Now;
                                                }
                                                else
                                                {
                                                    if (YNAbnormal == "是")
                                                        ProcessNum_Count += 1;

                                                    _context.CarAbnormal.Add(new CarAbnormalEntity
                                                    {
                                                        Id = Guid.NewGuid().ToString("N"),
                                                        CreateDateTime = DateTime.Now,
                                                        IsDeleted = false,
                                                        TerminalID = item1.TERMINALS_ID.ToString(),
                                                        SimID = item1.SIM_ID.ToString(),
                                                        CarNum = item1.DISPLAY_NAME.ToString(),
                                                        CarNumber = item1.SELF_MADE_NUMBER,
                                                        MotorCadeInfoId = item_MotorcadeInfo.Id,
                                                        CBLId = "",
                                                        YNAbnormal = YNAbnormal,
                                                        AbnormalType = AbnormalType,
                                                        AbnormalDate = CBLLasTime,
                                                        AbnormalDuration = Convert.ToInt32(getMinute),
                                                        TimeUnit = DW,
                                                        XJDataID = entity_XJData.Id
                                                    });
                                                }
                                            }
                                            //更新 总车辆数,正常车辆数,异常车辆数,未处理车辆数
                                            //entity_XJData.XJDate = DateTime.Now.ToString();
                                            //entity_XJData.UpdateTime = DateTime.Now;
                                            entity_XJData.SumNum = item_MotorcadeInfo.CarNum.ToString();
                                            entity_XJData.NormalNum = NormalNum_Count.ToString();
                                            entity_XJData.AbnormalNum = AbnormalNum_Count.ToString();
                                            entity_XJData.ProcessNum = ProcessNum_Count.ToString();
                                            entity_XJData.CarNum = NeedMaintainNum_Count;
                                            entity_XJData.NomaintainNum = NomaintainNum_Count.ToString();
                                        }
                                    }
                                }
                                Thread.Sleep(1);
                            }
                        }
                    }
                }

                if (null != deleteCarAbnormalList && deleteCarAbnormalList.Count > 0)
                {
                    deleteCarAbnormalList.ToList().ForEach(t => _context.Entry(t).State = EntityState.Deleted);
                    _context.CarAbnormal.RemoveRange(deleteCarAbnormalList);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("err:" + ex);
                WriteLog(ex);
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 对比车百路与OA中的车辆，存在则更新，不存则从OA中删除
        /// </summary>
        /// <param name="carAbnormalAllList">数据库中所有异常车辆数据</param>
        /// <param name="deleteCarAbnormalList">需要删除的异常车辆列表</param>
        /// <param name="getMotorCadeCarList">终端ID集</param>
        /// <param name="XJDataID">巡检数据ID</param>
        private static void AddDeleteCarAbnormal(List<CarAbnormalEntity> carAbnormalAllList, List<CarAbnormalEntity> deleteCarAbnormalList, List<int> getMotorCadeCarList, string XJDataID)
        {
            var CarAbnormal_List = carAbnormalAllList.Where(u => u.XJDataID == XJDataID).ToList();
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (var itemCBL in getMotorCadeCarList)
            {
                dic.Add(itemCBL.ToString(), itemCBL.ToString());
            }
            //循环遍历本地车辆
            foreach (var itemOA in CarAbnormal_List)
            {
                if (!dic.ContainsKey(itemOA.TerminalID))
                {
                    deleteCarAbnormalList.Add(itemOA);
                }
            }
        }

        /// <summary>
        /// 车百路：根据车队ID和用户ID获取车辆终端ID
        /// </summary>
        /// <param name="terminalsAllList">数据库中所有巡检用户的车队对应的车百路终端信息数据</param>
        /// <param name="terminalsInUserAllList">数据库中所有巡检用户对应的车百路用户和终端对应的信息数据</param>
        /// <param name="item_XJUser">巡检用户</param>
        /// <param name="item_MotorcadeInfo">车队</param>
        /// <returns></returns>
        private static List<int> GetMotorCadeCarList(List<Terminals> terminalsAllList, List<TerminalsInUser> terminalsInUserAllList, XJUserEntity item_XJUser, MotorCadeInfoEntity item_MotorcadeInfo)
        {
            return (from t in terminalsAllList
                    join tu in terminalsInUserAllList
                    on t.TERMINALS_ID equals tu.TERMINALS_ID
                    where t.MOTORCADE_ID == item_MotorcadeInfo.CBLId && tu.USER_ID == item_XJUser.CBLId
                    select new
                    {
                        TERMINALS_ID = tu.TERMINALS_ID
                    }).ToList().Select(it => it.TERMINALS_ID).ToList<int>();
        }

        /// <summary>
        /// 返回终端ID集
        /// </summary>
        /// <param name="motorcadeInfoAllList">数据库中所有巡检用户的车队</param>
        /// <param name="terminalsAllList">数据库中所有巡检用户的车队对应的车百路终端信息数据</param>
        /// <param name="terminalsInUserAllList">数据库中所有巡检用户对应的车百路用户和终端对应的信息数据</param>
        /// <param name="XJUser_List">所有巡检用户</param>
        /// <returns></returns>
        private static IEnumerable<int> GetAllTERMINALS_IDList(List<MotorCadeInfoEntity> motorcadeInfoAllList, List<Terminals> terminalsAllList, List<TerminalsInUser> terminalsInUserAllList, List<XJUserEntity> XJUser_List)
        {
            IEnumerable<int> allTERMINALS_IDList;
            var terminalsAllListExt = (from t in terminalsAllList
                                       join m in motorcadeInfoAllList
                                       on t.MOTORCADE_ID equals m.CBLId
                                       select new
                                       {
                                           TERMINALS_ID = t.TERMINALS_ID
                                       }).ToList();

            var terminalsInUserAllListExt = (from t in terminalsInUserAllList
                                             join u in XJUser_List
                                             on t.USER_ID equals u.CBLId
                                             select new
                                             {
                                                 TERMINALS_ID = t.TERMINALS_ID
                                             }).ToList();

            allTERMINALS_IDList = (from t in terminalsAllListExt
                                   join tu in terminalsInUserAllListExt
                                   on t.TERMINALS_ID.ToString() equals tu.TERMINALS_ID.ToString()
                                   select new
                                   {
                                       TERMINALS_ID = t.TERMINALS_ID
                                   }).ToList().Select(u => u.TERMINALS_ID).ToList<int>();

            return allTERMINALS_IDList;
        }

        /// <summary>
        /// 返回json字符串中的["response"]["data"]字符串
        /// </summary>
        /// <param name="str">json字符串</param>
        /// <returns></returns>
        private static string ResponseDataStr(string str)
        {
            JObject json = (JObject)JsonConvert.DeserializeObject(str);
            return (json["response"]["data"]).ToString();
        }

        /// <summary>
        /// 将异常打印到LOG文件
        /// </summary>
        /// <param name="ex">异常</param>
        /// <param name="LogAddress">日志文件地址</param>
        public static void WriteLog(Exception ex, string LogAddress = "")
        {
            //如果日志文件为空，则默认在Debug目录下新建YYYY-mm-dd_Log.log文件
            if (LogAddress == "")
            {
                LogAddress = Environment.CurrentDirectory + '\\' +
                    DateTime.Now.Year + '-' +
                    DateTime.Now.Month + '-' +
                    DateTime.Now.Day + "_Log.log";
            }

            //把异常信息输出到文件
            StreamWriter sw = new StreamWriter(LogAddress, true);
            //sw.WritLine("当前时间： " + DateTime.Now.ToString());

            sw.WriteLine("异常信息：" + ex.Message);
            sw.WriteLine("异常对象：" + ex.Source);
            sw.WriteLine("调用堆栈：\n" + ex.StackTrace.Trim());
            sw.WriteLine("触发方法：" + ex.TargetSite);
            sw.WriteLine();
            sw.Close();
        }


        #region
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //public async Task<bool> OilUpdateAsync_XJData()
        //{
        //    try
        //    {
        //        var query = _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle).OrderBy(x => x.CreateDateTime).Take(500);
        //        foreach (var entity in query)
        //        {
        //            var startime = DateTime.Now.AddMinutes(-30);
        //            var endtime = DateTime.Now;
        //            if (entity.Isfirst)
        //            {
        //                endtime = startime.AddMinutes(3);
        //            }
        //            else
        //            {
        //                startime = entity.Lasttime;
        //                endtime = startime.AddMinutes(3);
        //            }
        //            if (entity.SimId == "013917072406")
        //            {
        //                var aaa = 0;
        //            }

        //            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
        //            CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间

        //            var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
        //            JObject json1 = (JObject)JsonConvert.DeserializeObject(model);
        //            //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
        //            //var CarList = json1.ToList();
        //            //获取两分钟时间段内油量最大值
        //            decimal lom = 0;
        //            DateTime lomdate = DateTime.Now;
        //            //int i = 0;
        //            int j = 0;
        //            int Averagrvelocity = 0;
        //            int Sumvelocity = 0;
        //            int Sumsensor = 0;
        //            bool sfcdjksh = false;
        //            decimal Longitude = 0;
        //            decimal Latitude = 0;
        //            if (!json1.ToString().Contains("出现错误") && !json1.ToString().Contains("已拒绝为此请求授权") && json1["data"].Count() > 0)
        //            {
        //                sfcdjksh = true;
        //                for (int i = 0; i < json1["data"].Count(); i++)
        //                {
        //                    Sumvelocity = Sumvelocity + Convert.ToInt32(json1["data"][i]["SPEED_SATELLITE"]);
        //                    Sumsensor = Sumsensor + Convert.ToInt32(json1["data"][i]["SPEED_SENSOR"]);
        //                    if (Convert.ToDecimal(json1["data"][i]["OIL"]) > lom)
        //                    {
        //                        lom = Convert.ToDecimal(json1["data"][i]["OIL"]);
        //                        lomdate = Convert.ToDateTime(json1["data"][i]["LOCATION_TIME"]);
        //                        Longitude = Convert.ToDecimal(json1["data"][i]["LONGITUDE"]);
        //                        Latitude = Convert.ToDecimal(json1["data"][i]["LATITUDE"]);
        //                        j = i;
        //                    }
        //                    i++;
        //                }
        //                if (json1["data"].Count() > 0)
        //                {
        //                    Averagrvelocity = Sumvelocity / json1["data"].Count();
        //                    Sumsensor = Sumsensor / json1["data"].Count();
        //                    if (Averagrvelocity < Sumsensor)
        //                    {
        //                        Averagrvelocity = Sumsensor;
        //                    }
        //                }
        //            }

        //            //entity.Lastoilmax = lom;
        //            //entity.Lastoilmaxdate = lomdate;
        //            entity.Lasttime = endtime;
        //            if (entity.Isfirst)
        //            {
        //                entity.Isfirst = false;

        //                continue;
        //            }

        //            if (sfcdjksh)
        //            {
        //                //判断油量值是否为0
        //                if (lom == 0)
        //                {
        //                    var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "1" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                    var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                    if (entity.Oilstate == 1)
        //                    {
        //                        if (oilabnormal != null)
        //                        {
        //                            oilabnormal.EndTime = lomdate;
        //                            oilabnormal.Longitude = Longitude;//经度
        //                            oilabnormal.Latitude = Latitude;//纬度
        //                        }
        //                        else
        //                        {
        //                            if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                            {
        //                                OilAbnormalDto CarAbnormal = new OilAbnormalDto();
        //                                CarAbnormal.CostomerName = userentity.CostomerName;
        //                                CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                CarAbnormal.CostomerType = userentity.UserType;
        //                                CarAbnormal.Business = userentity.Business;
        //                                CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                CarAbnormal.SimId = entity.SimId;
        //                                CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                CarAbnormal.OilUnusual = 0;//车牌号
        //                                CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                CarAbnormal.Longitude = Longitude;//经度
        //                                CarAbnormal.Latitude = Latitude;//纬度
        //                                CarAbnormal.Type = "1";
        //                                CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                var oilabnormalentity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(CarAbnormal);
        //                                oilabnormalentity.Init();
        //                                _context.OilAbnormal.Add(oilabnormalentity);
        //                            }
        //                        }
        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Oilstate = 1;

        //                    }
        //                    else
        //                    {


        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Unstartime = lomdate;
        //                        entity.Oilstate = 1;
        //                    }
        //                    await _context.SaveChangesAsync();
        //                    continue;
        //                }
        //                else
        //                {
        //                    //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
        //                    if (Averagrvelocity > 5)
        //                    {
        //                        //车在行驶过程中油量不变，状态为2
        //                        if (entity.Lastoilmax == lom)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "2" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                }
        //                                else
        //                                {
        //                                    //(lomdate - entity.Unstartime).Hours > 2
        //                                    if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                                    {
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = 0;//车牌号
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "2";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            else
        //                            {
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                entity.Oilstate = 0;
        //                            }
        //                        }


        //                    }
        //                    else
        //                    {
        //                        if ((lom - entity.Lastoilmax) < 0)
        //                        {

        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "3" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                            if (entity.Oilstate == 3)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "3";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 3;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 3;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else if ((entity.Lastoilmax - lom) < 0)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + lom - entity.Lastoilmax;
        //                            if (entity.Oilstate == 4)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "4";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 4;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 4;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            entity.Oilstate = 0;
        //                            entity.Unoilnum = 0;
        //                            entity.Unstartime = DateTime.Now.AddYears(-1000);
        //                        }
        //                    }

        //                }
        //            }
        //            if (lom > 0)
        //            {
        //                entity.Lastoilmax = lom;
        //                entity.Lastoilmaxdate = lomdate;
        //                entity.Oilstate = 0;
        //            }
        //        }

        //        return await _context.SaveChangesAsync() > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("油检错误：" + ex);
        //        return false;
        //    }

        //}
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //public async Task<bool> OilUpdateAsync_XJDatab()
        //{
        //    try
        //    {
        //        var query = _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle).OrderBy(x => x.CreateDateTime).Skip(1000).Take(1000);
        //        foreach (var entity in query)
        //        {
        //            var startime = DateTime.Now.AddMinutes(-30);
        //            var endtime = DateTime.Now;
        //            if (entity.Isfirst)
        //            {
        //                endtime = startime.AddMinutes(3);
        //            }
        //            else
        //            {
        //                startime = entity.Lasttime;
        //                endtime = startime.AddMinutes(3);
        //            }
        //            if (entity.SimId == "013917072406")
        //            {
        //                var aaa = 0;
        //            }

        //            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
        //            CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间

        //            var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
        //            JObject json1 = (JObject)JsonConvert.DeserializeObject(model);
        //            //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
        //            //var CarList = json1.ToList();
        //            //获取两分钟时间段内油量最大值
        //            decimal lom = 0;
        //            DateTime lomdate = DateTime.Now;
        //            //int i = 0;
        //            int j = 0;
        //            int Averagrvelocity = 0;
        //            int Sumvelocity = 0;
        //            int Sumsensor = 0;
        //            bool sfcdjksh = false;
        //            decimal Longitude = 0;
        //            decimal Latitude = 0;
        //            if (!json1.ToString().Contains("出现错误") && !json1.ToString().Contains("已拒绝为此请求授权") && json1["data"].Count() > 0)
        //            {
        //                sfcdjksh = true;
        //                for (int i = 0; i < json1["data"].Count(); i++)
        //                {
        //                    Sumvelocity = Sumvelocity + Convert.ToInt32(json1["data"][i]["SPEED_SATELLITE"]);
        //                    Sumsensor = Sumsensor + Convert.ToInt32(json1["data"][i]["SPEED_SENSOR"]);
        //                    if (Convert.ToDecimal(json1["data"][i]["OIL"]) > lom)
        //                    {
        //                        lom = Convert.ToDecimal(json1["data"][i]["OIL"]);
        //                        lomdate = Convert.ToDateTime(json1["data"][i]["LOCATION_TIME"]);
        //                        Longitude = Convert.ToDecimal(json1["data"][i]["LONGITUDE"]);
        //                        Latitude = Convert.ToDecimal(json1["data"][i]["LATITUDE"]);
        //                        j = i;
        //                    }
        //                    i++;
        //                }
        //                if (json1["data"].Count() > 0)
        //                {
        //                    Averagrvelocity = Sumvelocity / json1["data"].Count();
        //                    Sumsensor = Sumsensor / json1["data"].Count();
        //                    if (Averagrvelocity < Sumsensor)
        //                    {
        //                        Averagrvelocity = Sumsensor;
        //                    }
        //                }
        //            }

        //            //entity.Lastoilmax = lom;
        //            //entity.Lastoilmaxdate = lomdate;
        //            entity.Lasttime = endtime;
        //            if (entity.Isfirst)
        //            {
        //                entity.Isfirst = false;

        //                continue;
        //            }

        //            if (sfcdjksh)
        //            {
        //                //判断油量值是否为0
        //                if (lom == 0)
        //                {
        //                    var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "1" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                    var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                    if (entity.Oilstate == 1)
        //                    {
        //                        if (oilabnormal != null)
        //                        {
        //                            oilabnormal.EndTime = lomdate;
        //                            oilabnormal.Longitude = Longitude;//经度
        //                            oilabnormal.Latitude = Latitude;//纬度
        //                        }
        //                        else
        //                        {
        //                            if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                            {
        //                                OilAbnormalDto CarAbnormal = new OilAbnormalDto();
        //                                CarAbnormal.CostomerName = userentity.CostomerName;
        //                                CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                CarAbnormal.CostomerType = userentity.UserType;
        //                                CarAbnormal.Business = userentity.Business;
        //                                CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                CarAbnormal.SimId = entity.SimId;
        //                                CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                CarAbnormal.OilUnusual = 0;//车牌号
        //                                CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                CarAbnormal.Longitude = Longitude;//经度
        //                                CarAbnormal.Latitude = Latitude;//纬度
        //                                CarAbnormal.Type = "1";
        //                                CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                var oilabnormalentity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(CarAbnormal);
        //                                oilabnormalentity.Init();
        //                                _context.OilAbnormal.Add(oilabnormalentity);
        //                            }
        //                        }
        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Oilstate = 1;

        //                    }
        //                    else
        //                    {


        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Unstartime = lomdate;
        //                        entity.Oilstate = 1;
        //                    }
        //                    await _context.SaveChangesAsync();
        //                    continue;
        //                }
        //                else
        //                {
        //                    //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
        //                    if (Averagrvelocity > 5)
        //                    {
        //                        //车在行驶过程中油量不变，状态为2
        //                        if (entity.Lastoilmax == lom)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "2" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                }
        //                                else
        //                                {
        //                                    //(lomdate - entity.Unstartime).Hours > 2
        //                                    if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                                    {
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = 0;//车牌号
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "2";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            else
        //                            {
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                entity.Oilstate = 0;
        //                            }
        //                        }


        //                    }
        //                    else
        //                    {
        //                        if ((lom - entity.Lastoilmax) < 0)
        //                        {

        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "3" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                            if (entity.Oilstate == 3)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "3";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 3;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 3;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else if ((entity.Lastoilmax - lom) < 0)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + lom - entity.Lastoilmax;
        //                            if (entity.Oilstate == 4)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "4";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 4;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 4;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            entity.Oilstate = 0;
        //                            entity.Unoilnum = 0;
        //                            entity.Unstartime = DateTime.Now.AddYears(-1000);
        //                        }
        //                    }

        //                }
        //            }
        //            if (lom > 0)
        //            {
        //                entity.Lastoilmax = lom;
        //                entity.Lastoilmaxdate = lomdate;
        //                entity.Oilstate = 0;
        //            }
        //        }

        //        return await _context.SaveChangesAsync() > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("油检错误：" + ex);
        //        return false;
        //    }
        //}
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //public async Task<bool> OilUpdateAsync_XJDatac()
        //{
        //    try
        //    {
        //        var query = _context.YjCar.Where(x => !x.IsDeleted && x.IsNeedle).OrderBy(x => x.CreateDateTime).Skip(2000).Take(1000);
        //        foreach (var entity in query)
        //        {
        //            var startime = DateTime.Now.AddMinutes(-30);
        //            var endtime = DateTime.Now;
        //            if (entity.Isfirst)
        //            {
        //                endtime = startime.AddMinutes(3);
        //            }
        //            else
        //            {
        //                startime = entity.Lasttime;
        //                endtime = startime.AddMinutes(3);
        //            }
        //            if (entity.SimId == "013917072406")
        //            {
        //                var aaa = 0;
        //            }

        //            var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item => !item.IsDeleted);
        //            CarXJAbnormalTime_Data.YJTime = DateTime.Now;   //油检时间

        //            var model = await _Sys.GetWarehouseBySimID(entity.SimId, startime.ToString("yyyy-MM-dd HH:mm:ss"), endtime.ToString("yyyy-MM-dd HH:mm:ss"));
        //            JObject json1 = (JObject)JsonConvert.DeserializeObject(model);
        //            //JArray json1 = (JArray)JsonConvert.DeserializeObject(model);
        //            //var CarList = json1.ToList();
        //            //获取两分钟时间段内油量最大值
        //            decimal lom = 0;
        //            DateTime lomdate = DateTime.Now;
        //            //int i = 0;
        //            int j = 0;
        //            int Averagrvelocity = 0;
        //            int Sumvelocity = 0;
        //            int Sumsensor = 0;
        //            bool sfcdjksh = false;
        //            decimal Longitude = 0;
        //            decimal Latitude = 0;
        //            if (!json1.ToString().Contains("出现错误") && !json1.ToString().Contains("已拒绝为此请求授权") && json1["data"].Count() > 0)
        //            {
        //                sfcdjksh = true;
        //                for (int i = 0; i < json1["data"].Count(); i++)
        //                {
        //                    Sumvelocity = Sumvelocity + Convert.ToInt32(json1["data"][i]["SPEED_SATELLITE"]);
        //                    Sumsensor = Sumsensor + Convert.ToInt32(json1["data"][i]["SPEED_SENSOR"]);
        //                    if (Convert.ToDecimal(json1["data"][i]["OIL"]) > lom)
        //                    {
        //                        lom = Convert.ToDecimal(json1["data"][i]["OIL"]);
        //                        lomdate = Convert.ToDateTime(json1["data"][i]["LOCATION_TIME"]);
        //                        Longitude = Convert.ToDecimal(json1["data"][i]["LONGITUDE"]);
        //                        Latitude = Convert.ToDecimal(json1["data"][i]["LATITUDE"]);
        //                        j = i;
        //                    }
        //                    i++;
        //                }
        //                if (json1["data"].Count() > 0)
        //                {
        //                    Averagrvelocity = Sumvelocity / json1["data"].Count();
        //                    Sumsensor = Sumsensor / json1["data"].Count();
        //                    if (Averagrvelocity < Sumsensor)
        //                    {
        //                        Averagrvelocity = Sumsensor;
        //                    }
        //                }
        //            }

        //            //entity.Lastoilmax = lom;
        //            //entity.Lastoilmaxdate = lomdate;
        //            entity.Lasttime = endtime;
        //            if (entity.Isfirst)
        //            {
        //                entity.Isfirst = false;

        //                continue;
        //            }

        //            if (sfcdjksh)
        //            {
        //                //判断油量值是否为0
        //                if (lom == 0)
        //                {
        //                    var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "1" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                    var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                    var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                    if (entity.Oilstate == 1)
        //                    {
        //                        if (oilabnormal != null)
        //                        {
        //                            oilabnormal.EndTime = lomdate;
        //                            oilabnormal.Longitude = Longitude;//经度
        //                            oilabnormal.Latitude = Latitude;//纬度
        //                        }
        //                        else
        //                        {
        //                            if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                            {
        //                                OilAbnormalDto CarAbnormal = new OilAbnormalDto();
        //                                CarAbnormal.CostomerName = userentity.CostomerName;
        //                                CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                CarAbnormal.CostomerType = userentity.UserType;
        //                                CarAbnormal.Business = userentity.Business;
        //                                CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                CarAbnormal.SimId = entity.SimId;
        //                                CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                CarAbnormal.OilUnusual = 0;//车牌号
        //                                CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                CarAbnormal.Longitude = Longitude;//经度
        //                                CarAbnormal.Latitude = Latitude;//纬度
        //                                CarAbnormal.Type = "1";
        //                                CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                var oilabnormalentity = _mapper.Map<OilAbnormalDto, OilAbnormalEntity>(CarAbnormal);
        //                                oilabnormalentity.Init();
        //                                _context.OilAbnormal.Add(oilabnormalentity);
        //                            }
        //                        }
        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Oilstate = 1;

        //                    }
        //                    else
        //                    {


        //                        entity.Lasttime = endtime;
        //                        entity.Lastoilmax = lom;
        //                        entity.Lastoilmaxdate = lomdate;
        //                        entity.Unstartime = lomdate;
        //                        entity.Oilstate = 1;
        //                    }
        //                    await _context.SaveChangesAsync();
        //                    continue;
        //                }
        //                else
        //                {
        //                    //int speed = Convert.ToInt32(CarList[j]["SPEED_SATELLITE"]);
        //                    if (Averagrvelocity > 5)
        //                    {
        //                        //车在行驶过程中油量不变，状态为2
        //                        if (entity.Lastoilmax == lom)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "2" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                }
        //                                else
        //                                {
        //                                    //(lomdate - entity.Unstartime).Hours > 2
        //                                    if ((lomdate.Subtract(entity.Unstartime).TotalHours) > 2 && entity.Unstartime > Convert.ToDateTime("2000-01-01 00:00"))
        //                                    {
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = 0;//车牌号
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "2";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            else
        //                            {
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 2;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            if (entity.Oilstate == 2)
        //                            {
        //                                entity.Oilstate = 0;
        //                            }
        //                        }


        //                    }
        //                    else
        //                    {
        //                        if ((lom - entity.Lastoilmax) < 0)
        //                        {

        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "3" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                            if (entity.Oilstate == 3)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "3";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 3;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 3;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else if ((entity.Lastoilmax - lom) < 0)
        //                        {
        //                            var oilabnormal = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsHandle && !x.IsDeleted && x.Type == "4" && x.SimId == entity.SimId && x.StartTime == entity.Unstartime);
        //                            var motoentity = await _context.MotorCadeInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.CBLId == entity.CBL_MotorcadeId);
        //                            var userentity = await _context.XJUser.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == motoentity.XJUserId);
        //                            entity.Unoilnum = entity.Unoilnum + lom - entity.Lastoilmax;
        //                            if (entity.Oilstate == 4)
        //                            {
        //                                //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                if (oilabnormal != null)
        //                                {
        //                                    oilabnormal.EndTime = lomdate;
        //                                    oilabnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);
        //                                    oilabnormal.Longitude = Longitude;//经度
        //                                    oilabnormal.Latitude = Latitude;//纬度
        //                                    if (entity.Unoilnum < 50)
        //                                    {
        //                                        _context.OilAbnormal.Remove(oilabnormal);
        //                                        await _context.SaveChangesAsync();
        //                                        continue;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    if (entity.Unoilnum > 50)
        //                                    {
        //                                        //entity.Unoilnum = entity.Unoilnum + entity.Lastoilmax - lom;
        //                                        OilAbnormalEntity CarAbnormal = new OilAbnormalEntity();
        //                                        CarAbnormal.CostomerName = userentity.CostomerName;
        //                                        CarAbnormal.CostomerLevel = userentity.CostomerTypeName;
        //                                        CarAbnormal.CostomerType = userentity.UserType;
        //                                        CarAbnormal.Business = userentity.Business;
        //                                        CarAbnormal.MtorCadeInfo_ID = motoentity.Id;
        //                                        CarAbnormal.SimId = entity.SimId;
        //                                        CarAbnormal.CarNum = entity.CarNum;//车牌号
        //                                        CarAbnormal.OilUnusual = Convert.ToInt32(entity.Unoilnum);//异常油量值
        //                                        CarAbnormal.MotorCadeName = entity.MotorcadeName;//车队名称
        //                                        CarAbnormal.StartTime = entity.Unstartime; //异常开始时间
        //                                        CarAbnormal.EndTime = lomdate;//异常结束时间                                     
        //                                        CarAbnormal.UserLogin = userentity == null ? "" : userentity.CBLAccount;//登录名
        //                                        CarAbnormal.Longitude = Longitude;//经度
        //                                        CarAbnormal.Latitude = Latitude;//纬度
        //                                        CarAbnormal.Type = "4";
        //                                        CarAbnormal.Bossphone = userentity == null ? "" : userentity.BossTel;

        //                                        CarAbnormal.Init();
        //                                        _context.OilAbnormal.Add(CarAbnormal);
        //                                    }
        //                                }
        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Oilstate = 4;
        //                            }
        //                            else
        //                            {

        //                                entity.Lasttime = endtime;
        //                                entity.Lastoilmax = lom;
        //                                entity.Lastoilmaxdate = lomdate;
        //                                entity.Unstartime = lomdate;
        //                                entity.Oilstate = 4;

        //                            }
        //                            await _context.SaveChangesAsync();
        //                            continue;
        //                        }
        //                        else
        //                        {
        //                            entity.Oilstate = 0;
        //                            entity.Unoilnum = 0;
        //                            entity.Unstartime = DateTime.Now.AddYears(-1000);
        //                        }
        //                    }

        //                }
        //            }
        //            if (lom > 0)
        //            {
        //                entity.Lastoilmax = lom;
        //                entity.Lastoilmaxdate = lomdate;
        //                entity.Oilstate = 0;
        //            }
        //        }

        //        return await _context.SaveChangesAsync() > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("油检错误：" + ex);
        //        return false;
        //    }
        //}
        #endregion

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
        //    var query = _context.DistributionArea.Where(x => !x.IsDeleted)
        //        .WhereIf(typegroupname.IsNotBlank(), x => x.AreaName == typegroupname);
        //    return await query.Select(x => new DistributionAreaDto
        //    {
        //        Id = x.Id,
        //        AreaName = x.AreaName,
        //    }).ToListAsync();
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
        /// 异常类型
        /// </summary>
        /// <param name="typegroupcode">类型Code</param>
        /// <returns></returns>
        public async Task<List<TypeDto>> SearchAbnormalType(BaseFilter filters, string typegroupcode)
        {
            var typegroup = _context.TypeGroup.FirstOrDefault(item => !item.IsDeleted && item.TypeGroupCode == typegroupcode);
            var query = _context.Type.Where(item => !item.IsDeleted);
            query = query.Where(x => x.TypeGroupId.Equals(typegroup.Id));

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


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> xjdataImportExcel(XJDataFilters filters)
        {
            var query = _context.XJData.Where(item => !item.IsDeleted);

            if (filters.loginName.IsNotBlank())
            {
                query = query.Where(x => x.LoginName.Contains(filters.loginName));
            }
            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerLevel.IsNotBlank())
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.costomerLevel);
                query = query.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }
            if (filters.costomerType.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.areaName.IsNotBlank())
            {
                var type_areaName = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.areaName);
                query = query.Where(x => x.Area.Contains(type_areaName.TypeName));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query = query.Where(x => x.XJAreaName.Contains(filters.xJAreaName));
            }
            if (filters.overdueState.IsNotBlank())
            {
                query = query.Where(x => x.OverdueState.Contains(filters.overdueState));
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("上次沟通时间", typeof(string));
            dt.Columns.Add("是否超期", typeof(string));
            dt.Columns.Add("巡检区域", typeof(string));
            dt.Columns.Add("所属区域", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("账号名称", typeof(string));
            dt.Columns.Add("总车辆数", typeof(string));
            dt.Columns.Add("正常车辆数", typeof(string));
            dt.Columns.Add("异常车辆数", typeof(string));
            dt.Columns.Add("异常未处理", typeof(string));
            dt.Columns.Add("需要维护", typeof(string));
            dt.Columns.Add("未安排维护", typeof(string));
            dt.Columns.Add("业务负责人", typeof(string));
            dt.Columns.Add("备注", typeof(string));



            foreach (XJDataEntity ve in query)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["上次沟通时间"] = ve.Gttime == null ? "0000-01-01" : ve.Gttime.Value.ToString("yyyy-MM-dd");
                row["是否超期"] = ve.OverdueState;
                row["巡检区域"] = ve.XJAreaName;
                row["所属区域"] = ve.Area;
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CarNum;
                row["车队名称"] = ve.MotorCadeName;
                row["账号名称"] = ve.CostomerType;
                row["总车辆数"] = ve.SumNum;
                row["正常车辆数"] = ve.NormalNum;
                row["异常车辆数"] = ve.AbnormalNum;
                row["异常未处理"] = ve.ProcessNum;
                row["需要维护"] = ve.CarNum;
                row["未安排维护"] = ve.NomaintainNum;
                row["业务负责人"] = ve.Business;
                row["备注"] = ve.Remarks;


                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "巡检数据.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "巡检数据";//title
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
