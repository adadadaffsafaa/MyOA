using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using System;
using JC.Core.Data.Entity.XJData;
using JC.Core.Data.Entity.Sys;
using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Models.logging;
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.Enums;
using JC.Core.Data.Entity.Customer;
using JC.Core.Models.SMS;
using JC.Core.Interfaces.SMS;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.DailySummary;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Data.Entity.AbnormalDaily;
using Microsoft.Extensions.Options;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public class MaintainDataService : IMaintainDataService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISysService _sysService;
        private readonly ISMSDataService _smsDataService;
        private readonly IDingTalkService _dingTalkService;
        private readonly ITypeService _typeService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IDailySummaryService _dailySummaryService;
        private readonly IAbnormalPoolService _abnormalPoolService;
        private readonly DingTalkSetting _dingTalkSetting;
        StatusDto Fail(string msg) => new() { Success = false, Message = msg };

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public MaintainDataService(MySQLContext context,
            IMapper mapper, ISysService sysService,ITypeService typeService, ISMSDataService smsDataService, IDingTalkService dingTalkService, INotificationConfigService notificationConfigService, IDailySummaryService dailySummaryService, IAbnormalPoolService abnormalPoolService, IOptionsSnapshot<DingTalkSetting> opt)
        {
            _mapper = mapper;
            _context = context;
            _sysService = sysService;
            _typeService = typeService;
            _smsDataService = smsDataService;
            _dingTalkService = dingTalkService;
            _notificationConfigService = notificationConfigService;
            _dailySummaryService = dailySummaryService;
            _abnormalPoolService = abnormalPoolService;
            _dingTalkSetting = opt.Value;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<StatusDto> ImportExcel(MaintainDataFilters filters)
        {
            var query = _context.MaintainData.Where(item => !item.IsDeleted);

            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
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
            if (filters.area.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.area);
                query = query.Where(x => x.Area.Contains(type_areaName.AreaName));
            }
            if (filters.isMaintain.IsNotBlank())
            {
                query = query.Where(x => x.IsMaintain.Contains(filters.isMaintain));
            }
            if (filters.isOver.IsNotBlank())
            {
                query = query.Where(x => x.IsOver.Contains(filters.isOver));
            }
            //异常类型
            if (filters.AbnormalType.IsNotBlank())
            {
                var type_AbnormalType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.AbnormalType);
                query = query.Where(x => x.AbnormalType.Contains(type_AbnormalType.TypeName));
            }
            if (filters.maintainType.IsNotBlank())
            {
                query = query.Where(x => x.MaintainType.Equals(filters.maintainType));
            }
            if (filters.abnormalISNYStatement.IsNotBlank())
            {
                if (filters.abnormalISNYStatement == "否")
                {
                    query = query.Where(x => x.AbnormalISNYStatement.Equals(filters.abnormalISNYStatement) || x.AbnormalISNYStatement == null || x.AbnormalISNYStatement == "");
                }
                else
                {
                    query = query.Where(x => x.AbnormalISNYStatement.Equals(filters.abnormalISNYStatement));
                }
            }

            //维护日期
            if (filters.MaintainDate != null && filters.MaintainDate_end == null)
            {
                query = query.Where(x => x.MaintainDate == filters.MaintainDate);
            }
            if (filters.MaintainDate == null && filters.MaintainDate_end != null)
            {
                query = query.Where(x => x.MaintainDate == filters.MaintainDate_end);
            }
            if (filters.MaintainDate != null && filters.MaintainDate_end != null)
            {
                query = query.Where(x => x.MaintainDate >= filters.MaintainDate && x.MaintainDate <= filters.MaintainDate_end);
            }
            //技服
            if (filters.WorkMan.IsNotBlank())
            {
                query = query.Where(x => x.WorkMan == filters.WorkMan || x.DutyMan == filters.WorkMan || x.WorkMan1 == filters.WorkMan);
            }
            //下单人（entity的Recorder并不是下单人，而是录单人，为技服人员）
            if (filters.Recorder.IsNotBlank())
            {
                //query = query.Where(x => x.Recorder.Contains(filters.Recorder));lxw于2022/4/2注释
                query = query.Where(x => x.Creator.Contains(filters.Recorder));//lxw于2022/4/2修改
            }
            //下单日期（entity的创建时间即为下单时间，RecorderTime为“录单时间”是由技服人员操作）lxw于2022/4/2补充与修改和注释
            if (filters.RecorderTime_start != null && filters.RecorderTime_end == null)
            {
                //query = query.Where(x => x.RecorderTime.Contains(Convert.ToDateTime(filters.RecorderTime_start).ToString("yyyy-MM-dd")));
                query = query.Where(x => x.CreateDateTime >= filters.RecorderTime_start);//lxw于2022/4/2修改
            }
            if (filters.RecorderTime_start == null && filters.RecorderTime_end != null)
            {
                //query = query.Where(x => x.RecorderTime.Contains(Convert.ToDateTime(filters.RecorderTime_end).ToString("yyyy-MM-dd")));
                query = query.Where(x => x.CreateDateTime <= filters.RecorderTime_end);//lxw于2022/4/2修改
            }
            if (filters.RecorderTime_start != null && filters.RecorderTime_end != null)
            {
                /*var list = query.ToList();
                list = list.Where(x => Convert.ToDateTime(x.RecorderTime) >= filters.RecorderTime_start && Convert.ToDateTime(x.RecorderTime) <= filters.RecorderTime_end).ToList();
                query = list.OrderByDescending(item => item.RecorderTime).AsQueryable();*/
                filters.RecorderTime_start = Convert.ToDateTime(filters.RecorderTime_start.ToString());//取起始日期的最小时间（yyyy-MM-dd hh:mm:ss）lxw于2022/4/7补充
                filters.RecorderTime_end = Convert.ToDateTime(filters.RecorderTime_end.ToString()).AddDays(1).AddSeconds(-1);//取截止日期的最大时间（yyyy-MM-dd hh:mm:ss）lxw于2022/4/7补充
                query = query.Where(x => x.CreateDateTime >= filters.RecorderTime_start && x.CreateDateTime <= filters.RecorderTime_end);//lxw于2022/4/2修改
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("是否安排维护/技服", typeof(string));
            dt.Columns.Add("维护区域", typeof(string));
            dt.Columns.Add("维护日期", typeof(string));
            dt.Columns.Add("技术是否完成", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("异常时间", typeof(string));
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("故障描述", typeof(string));
            dt.Columns.Add("下单人", typeof(string));
            dt.Columns.Add("下单时间", typeof(string));
            dt.Columns.Add("维护跟进情况", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("异常时长", typeof(string));
            dt.Columns.Add("备注", typeof(string));



            foreach (MaintainDataEntity ve in query)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["是否安排维护/技服"] = ve.IsMaintain;
                row["维护区域"] = ve.Area;
                row["维护日期"] = ve.MaintainDate;
                row["技术是否完成"] = ve.IsOver;
                row["客户名称"] = ve.CostomerName;
                row["车队名称"] = ve.MotorCadeName;
                row["车牌号"] = ve.CarNum;
                row["异常时间"] = ve.AbnormalTime;
                row["异常类型"] = ve.AbnormalType;
                row["故障描述"] = ve.troubleMess;
                row["下单人"] = ve.Creator;
                row["下单时间"] = ve.CreateDateTime;
                row["维护跟进情况"] = ve.maintainMess;
                row["客户类型"] = ve.CostomerType;
                row["客户级别"] = ve.CostomerLevel;
                row["自编号"] = ve.CarNumber;
                row["异常时长"] = ve.AbnormalDate;
                row["备注"] = ve.Remarks;


                dt.Rows.Add(row);
            }

            var fileName = "维护跟进";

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
            return new StatusDto
            {
                Success = flag,
                Url = flag ? getpath : null,
                Message = flag ? null : "导出失败"
            };
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<MaintainDataDto>> SearchAsync(MaintainDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<MaintainDataDto>();

            List<MaintainDataEntity> list1 = null;

            var dbSet = _context.MaintainData;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.ThisDriverTel.IsNotBlank())
            {
                query = query.Where(x => x.thisDriverTel.Contains(filters.ThisDriverTel));
            }
            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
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
            if (filters.area.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.area);
                query = query.Where(x => x.Area.Contains(type_areaName.AreaName));
            }
            if (filters.isMaintain.IsNotBlank())
            {
                query = query.Where(x => x.IsMaintain.Contains(filters.isMaintain));
            }
            if (filters.isOver.IsNotBlank())
            {
                query = query.Where(x => x.IsOver.Contains(filters.isOver));
            }
            //异常类型
            if (filters.AbnormalType.IsNotBlank())
            {
                var type_AbnormalType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.AbnormalType);
                query = query.Where(x => x.AbnormalType.Contains(type_AbnormalType.TypeName));
            }
            if (filters.maintainType.IsNotBlank())
            {
                query = query.Where(x => x.MaintainType.Equals(filters.maintainType));
            }
            if (filters.abnormalISNYStatement.IsNotBlank())
            {
                if(filters.abnormalISNYStatement == "否")
                {
                    query = query.Where(x => x.AbnormalISNYStatement.Equals(filters.abnormalISNYStatement) || x.AbnormalISNYStatement == null || x.AbnormalISNYStatement == "");
                }
                else
                {
                    query = query.Where(x => x.AbnormalISNYStatement.Equals(filters.abnormalISNYStatement));
                }
            }

            //维护日期
            if (filters.MaintainDate != null && filters.MaintainDate_end == null)
            {
                query = query.Where(x => x.MaintainDate == filters.MaintainDate);
            }
            if (filters.MaintainDate == null && filters.MaintainDate_end != null)
            {
                query = query.Where(x => x.MaintainDate == filters.MaintainDate_end);
            }
            if (filters.MaintainDate != null && filters.MaintainDate_end != null)
            {
                query = query.Where(x => x.MaintainDate >= filters.MaintainDate && x.MaintainDate <= filters.MaintainDate_end);
            }
            //技服
            if (filters.WorkMan.IsNotBlank())
            {
                query = query.Where(x => x.WorkMan == filters.WorkMan || x.DutyMan == filters.WorkMan || x.WorkMan1 == filters.WorkMan);
            }
            //下单人(entity里的Recorder为录单人是技服人员，并不是下单人)
            if (filters.Recorder.IsNotBlank())
            {
                //query = query.Where(x => x.Recorder.Contains(filters.Recorder));lxw于2022/4/2注释
                query = query.Where(x => x.Creator.Contains(filters.Recorder));//lxw于2022/4/2修改
            }
            //下单日期（entity的创建时间即为下单时间，RecorderTime为“录单时间”是由技服人员操作）lxw于2022/4/2补充与修改和注释
            if (filters.RecorderTime_start != null && filters.RecorderTime_end == null)
            {
                //query = query.Where(x => x.RecorderTime.Contains(Convert.ToDateTime(filters.RecorderTime_start).ToString("yyyy-MM-dd")));lxw于2022/4/2注释
                query = query.Where(x => x.CreateDateTime >= filters.RecorderTime_start);//lxw于2022/4/2修改
            }
            if (filters.RecorderTime_start == null && filters.RecorderTime_end != null)
            {
                //query = query.Where(x => x.RecorderTime.Contains(Convert.ToDateTime(filters.RecorderTime_end).ToString("yyyy-MM-dd"))); lxw于2022/4/2注释
                query = query.Where(x => x.CreateDateTime <= filters.RecorderTime_end);//lxw于2022/4/2修改
            }
            if (filters.RecorderTime_start != null && filters.RecorderTime_end != null)
            {
                /* var list  = query.ToList();
                  list = list.Where(x => Convert.ToDateTime(x.RecorderTime) >= filters.RecorderTime_start && Convert.ToDateTime(x.RecorderTime) <= filters.RecorderTime_end).ToList() ;
                  list1 = list.OrderByDescending(item => item.RecorderTime).ToList();*/ //lxw于2022/4/2注释
                filters.RecorderTime_start = Convert.ToDateTime(filters.RecorderTime_start.ToString());//取起始日期的最小时间（yyyy-MM-dd hh:mm:ss）lxw于2022/4/7补充
                filters.RecorderTime_end = Convert.ToDateTime(filters.RecorderTime_end.ToString()).AddDays(1).AddSeconds(-1);//取截止日期的最大时间（yyyy-MM-dd hh:mm:ss）lxw于2022/4/7补充
                query = query.Where(x => x.CreateDateTime >= filters.RecorderTime_start && x.CreateDateTime <= filters.RecorderTime_end);//lxw于2022/4/2修改
            }

            list1 = query.OrderByDescending(item => item.CreateDateTime).ToList();//lxw于2022/4/2修改
            if (list1 != null)
            {
                var querySelect =  list1
                .Select(item => new MaintainDataDto
                {
                    Id = item.Id,
                    IsMaintain = item.IsMaintain,//是否安排维护
                    IsOver = item.IsOver,//技术是否完成
                    Area = item.Area,
                    CostomerName = item.CostomerName,
                    CostomerType = item.CostomerType,
                    CostomerLevel = item.CostomerLevel,
                    MotorCadeName = item.MotorCadeName,
                    CarNum = item.CarNum,
                    CarNumber = item.CarNumber,
                    //AbnormalTime = item.AbnormalTime,
                    AbnormalTimeString = (item.AbnormalTime != null) ? Convert.ToDateTime(item.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss") : "",
                    AbnormalDate = item.AbnormalDate,
                    AbnormalType = item.AbnormalType,
                    MaintainType = item.MaintainType,
                    troubleMess = item.troubleMess,
                    Creator= item.Creator,
                    CreateTime = item.CreateDateTime,
                    maintainMess = item.maintainMess,
                    ProcessMess = item.ProcessMess,
                    Remarks = item.Remarks,
                    DutyMan = item.DutyMan,
                    MaintainDateString = (item.MaintainDate != null) ? Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd") : "",//维护日期
                });

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                querySelect = querySelect.Skip(skip).Take(filters.rows).ToList();
                return new PagedResult<MaintainDataDto>
                {
                    rows = querySelect.ToList(),
                    records = list1.Count(),
                    page = filters.page,
                    pagesize = filters.rows
                };
            }

            return await query.OrderByDescending(item => item.CreateDateTime)
            .Select(item => new MaintainDataDto
            {
                Id = item.Id,
                IsMaintain = item.IsMaintain,//是否安排维护
                IsOver = item.IsOver,//技术是否完成
                Area = item.Area,
                CostomerName = item.CostomerName,
                CostomerType = item.CostomerType,
                CostomerLevel = item.CostomerLevel,
                MotorCadeName = item.MotorCadeName,
                CarNum = item.CarNum,
                CarNumber = item.CarNumber,
                //AbnormalTime = item.AbnormalTime,
                AbnormalTimeString = (item.AbnormalTime != null) ? Convert.ToDateTime(item.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss") : "",
                AbnormalDate = item.AbnormalDate,
                AbnormalType = item.AbnormalType,
                MaintainType = item.MaintainType,
                troubleMess = item.troubleMess,
                Creator = item.Creator,
                CreateTime = item.CreateDateTime,
                maintainMess = item.maintainMess,
                ProcessMess = item.ProcessMess,
                Remarks = item.Remarks,
                DutyMan = item.DutyMan,
                MaintainDateString = (item.MaintainDate != null) ? Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd") : "",//维护日期
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(MaintainDataAddDto dto)
        {
            var entity = _mapper.Map<MaintainDataAddDto, MaintainDataEntity>(dto);

            //初始化实体
            entity.Init();
            var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);
            if (entity_User != null)
            {
                entity.Creator = entity_User.RealName;
                entity.Recorder = entity_User.RealName;
            }
           

            var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.CarNum == dto.CarNum);
            //判断车辆是否参加了巡检
            if (entity_CarAbnormal != null)
            {
                var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity_CarAbnormal.MotorCadeInfoId);
                var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);

                //entity.CarAbnormal_ID = entity_CarAbnormal.Id;
                entity.IsMaintain = dto.IsMaintain;//是否安排维护
                if (dto.IsOver == "已完成")
                {
                    entity.IsOver = dto.IsOver;//技术是否完成

                    var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x =>!x.IsDeleted && x.CarNum == dto.CarNum && x.UseState == "在网");
                    if (basicInformation != null && basicInformation.BelongingBusinessId.IsNotBlank())
                    {
                        var users = await _context.Users.FirstOrDefaultAsync(x => basicInformation.BelongingBusinessId == x.Id);
                        if (users != null)
                        {
                            // 将维护完成记录添加到每日汇总，不再立即发送消息
                            await _dailySummaryService.AddMaintainRecordAsync(
                                users.RealName,
                                users.Id,
                                users.DUserId ?? "",
                                dto.CarNum ?? "",
                                dto.CostomerName ?? "",
                                dto.AbnormalType ?? "",
                                DateTime.Now
                            );
                        }
                    }
                }
                else
                {
                    entity.IsOver = "未完成";//技术是否完成
                }

                entity.Area = dto.Area;//区域
                entity.CarNumber = dto.CarNumber;//自编号
                entity.AbnormalTime = dto.AbnormalTime;//异常时间
                entity.AbnormalDate = dto.AbnormalTime1;//异常时长
                entity.AbnormalDate = dto.AbnormalDate;//异常类型
                entity.AbnormalType = dto.AbnormalType;//异常类型
                entity.troubleMess = dto.troubleMess;//故障描述
                                                     //Entity_MaintainData.maintainMess = dto.maintainMess;//维护跟进情况
                entity.Remarks = dto.Remarks;//备注
                entity.ThisMaintainMess = dto.ThisMaintainMess;//本次跟进情况
                entity.Bussiness = dto.Bussiness;//本次跟进情况
                entity.DriverTel = dto.DriverTel;//本次跟进情况
                entity.MotorCadeTel = dto.MotorCadeTel;//本次跟进情况
                entity.Bussiness = dto.Bussiness;//负责人
                entity.thisDriverTel = dto.thisDriverTel;//本次联系电话
                entity.ThisContact = dto.ThisContact;//本次联系人

                //自动填充
                if (entity_XJUser.CostomerName.IsNotBlank())
                {
                    entity.CostomerName = entity_XJUser.CostomerName;//客户名称
                }
                if (entity_XJUser.UserType.IsNotBlank())
                {
                    entity.CostomerType = entity_XJUser.UserType;//客户类型
                }
                if (entity_XJUser.CostomerTypeName.IsNotBlank())
                {
                    entity.CostomerLevel = entity_XJUser.CostomerTypeName;//客户级别
                }


                //是否人为破坏
                entity.YNArtificialDestruction = dto.YNArtificialDestruction;
                if (dto.YNArtificialDestruction == "是")
                {
                    entity.PhotographURL = dto.PhotographURL;//拍照留证
                }

                //是否更换配件
                entity.YNReplacementParts = dto.YNReplacementParts;
                if (dto.YNReplacementParts == "是")
                {
                    //配件信息
                    entity.PartsInfo = dto.PartsInfo;
                    string[] ddr = dto.PartsInfo.Split(",");
                    foreach (var item in ddr)
                    {

                        if (item == "设备")
                        {
                            //设备
                            entity.SBType = dto.SBType;
                            entity.SBTmodel = dto.SBTmodel;
                            entity.SBLX = dto.SBLX;
                        }
                        if (item == "Sim卡")
                        {
                            //Sim卡
                            entity.SimNumber = dto.SimNumber;
                            entity.SimOther = dto.SimOther;
                        }
                    }
                }


                //是否安排维护
                if (dto.IsMaintain == "已安排")
                {
                    entity.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;//技服短信通知电话
                    if (dto.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                    {
                        var telephoneList = dto.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                        var existingTelephones = await _context.CustomerarCarNumTelephone
                            .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                            .Select(x => x.Telephone)
                            .ToListAsync();

                        var newTelephoneEntities = telephoneList
                            .Where(t => !existingTelephones.Contains(t))
                            .Select(t => new CustomerarCarNumTelephoneEntity
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                CreateDateTime = DateTime.Now,
                                Type = 1,
                                Data = dto.CostomerName,
                                Telephone = t
                            })
                            .ToList();

                        if (newTelephoneEntities.Count > 0)
                        {
                            _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                        }
                    }

                    entity.MaintainMatter = dto.MaintainMatter;//维护注意事项
                    entity.Area = dto.Area;//维护区域
                    entity.Maintainlevel = dto.Maintainlevel;//维护级别
                    entity.MaintainType = dto.MaintainType;//维护类型
                    entity.DutyMan = dto.DutyMan;//责任人
                    entity.WorkMan = dto.WorkMan;//技服1
                    entity.WorkMan1 = dto.WorkMan1;//技服2
                    entity.MaintainDate = dto.MaintainDate;
                }
                else
                {
                    entity.IsMaintain = "未安排";
                    entity.MaintainMatter = null;//维护注意事项
                    entity.Area = null;//维护区域
                    entity.Maintainlevel = null;//维护级别
                    entity.DutyMan = null;//责任人
                    entity.WorkMan = null;//技服1
                    entity.WorkMan1 = null;//技服2
                    entity.MaintainDate = null; ///
                }

                //本次跟进情况，累加到【维护跟进情况】字段
                if (dto.ThisMaintainMess != null)
                {
                    entity.maintainMess = entity.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ThisMaintainMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                }

                //技服是否完成
                if (dto.IsOver == "已完成")
                {
                    entity.KHAutograph = dto.KHAutograph;//客户签名
                                                         //本次跟进情况，累加到【维护跟进情况】字段
                    if (dto.ProcessMess != null)
                    {
                        entity.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ProcessMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                    }
                    //entity.ProcessMess = dto.ProcessMess;//处理情况
                    entity.ShareMess = dto.ShareMess;//维护心得
                    entity.ISNYStatement = dto.ISNYStatement;//是否结单
                    entity.TakeShareMess = dto.TakeShareMess;//采取心得

                    entity.Reason = null;//原因

                    //判断是否结单后的操作
                    if (dto.ISNYStatement == "是")
                    {
                        if (dto.CoordinateIsSmsNotice == 1 && dto.CoordinateSmsNoticeTelephone.IsNotBlank())
                        {
                            var telephoneList = dto.CoordinateSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                            var existingTelephones = await _context.CustomerarCarNumTelephone
                                .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                .Select(x => x.Telephone)
                                .ToListAsync();

                            var newTelephoneEntities = telephoneList
                                .Where(t => !existingTelephones.Contains(t))
                                .Select(t => new CustomerarCarNumTelephoneEntity
                                {
                                    Id = Guid.NewGuid().ToString("N"),
                                    CreateDateTime = DateTime.Now,
                                    Type = 1,
                                    Data = dto.CostomerName,
                                    Telephone = t
                                })
                                .ToList();

                            if (newTelephoneEntities.Count > 0)
                            {
                                _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                            }

                            foreach(var item in telephoneList)
                            {
                                var templateParam = JsonConvert.SerializeObject(new { costomername = dto.CostomerName, carnum = dto.CarNum, abnormaltype = dto.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                                var content = "尊敬的" + dto.CostomerName + "，您的" + dto.CarNum + "关于" + dto.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                                SMSDataAddDto sMSDataAdd = new();
                                sMSDataAdd.Phone = item;
                                sMSDataAdd.Sign = "佳创天狮";
                                sMSDataAdd.TemplateCode = "SMS_491405397";
                                sMSDataAdd.Content = content;
                                sMSDataAdd.TemplateParamJson = templateParam;
                                sMSDataAdd.Creator = dto.Creator;

                                await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                            }
                        }

                        //客户是否签名
                        var KHAutograph = "";
                        if (entity.KHAutograph != null || entity.KHAutograph != "")
                        {
                            KHAutograph = "是";
                        }
                        else
                        {
                            KHAutograph = "否";
                        }

                        //结单，则将数据存入“历史维护中心”，
                        HistoryMaintainDataAddDto HistoryMaintainDataAdd = new HistoryMaintainDataAddDto()
                        {
                            Area = dto.Area,//区域
                            CostomerName = entity_XJUser.CostomerName,//客户名称
                            CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                            CostomerType = entity_XJUser.UserType,//客户类型
                            MotorCadeName = dto.MotorCadeName,//车队名称
                            CarNum = dto.CarNum,//车牌号
                            CarNumber = dto.CarNumber,//自编号
                            AbnormalType = dto.AbnormalType,//异常类型
                            AbnormalTime = dto.AbnormalTime,//异常时间
                            troubleMess = dto.troubleMess,//故障描述
                            MaintainDate = dto.MaintainDate,//维护日期
                            ProcessMess = dto.ProcessMess,//处理情况
                            maintainMess = dto.maintainMess,//维护跟进情况
                            DutyMan = dto.DutyMan,//责任人
                            WorkMan = dto.WorkMan,//技服1
                            WorkMan1 = dto.WorkMan1,//技服2
                            IsSign = KHAutograph,//是否签名
                            Remarks = dto.Remarks,//备注


                            Bussiness = dto.Bussiness,//业务员

                            BossTel = dto.BossTel,//老板电话
                            MotorCadeTel = dto.MotorCadeTel,//车队电话
                            DriverTel = dto.DriverTel,//司机电话
                            thisDriverTel = dto.thisDriverTel,//联系电话
                            ThisContact = dto.ThisContact,//联系人
                            Recorder = dto.Recorder,//录单人
                            RecorderTime = dto.RecorderTime,//录单时间

                            TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone,
                            IsComputeCommission = dto.IsComputeCommission,
                            NotComputeCommissionReason = dto.NotComputeCommissionReason,
                            CoordinateIsSmsNotice = dto.CoordinateIsSmsNotice,
                            CoordinateSmsNoticeTelephone = dto.CoordinateSmsNoticeTelephone
                        //MaintainData_ID = Entity_MaintainData.Id//MaintainDataID
                    };
                        var entity_HistoryMaintainDataDto = _mapper.Map<HistoryMaintainDataAddDto, HistoryMaintainDataEntity>(HistoryMaintainDataAdd);
                        entity_HistoryMaintainDataDto.Init();
                        _context.HistoryMaintainData.Add(entity_HistoryMaintainDataDto);
                    }
                    else if (dto.ISNYStatement == "否")
                    {
                        //不结单，则将此维护数据“技术是否完成状态”变更为未完成


                        entity.Reason = dto.Reason;//原因
                                                   //变更状态为“未完成”
                        entity.IsOver = "未完成";
                    }

                    //采取心得
                    if (dto.TakeShareMess == "采取")
                    {
                        //若采取心得，则将维护心得及故障描述、分享人等存入“技术心得”
                        ShareMessAddDto ShareMessDto = new ShareMessAddDto()
                        {
                            ShareMan = entity_User.RealName,//分享人（当前登录用户）
                            ShareDate = DateTime.Now.ToString(),//分享时间
                            TroubleMess = dto.troubleMess,//故障描述
                            ShareMess = dto.ShareMess,//分享内容
                        };
                        var entity_ShareMessDto = _mapper.Map<ShareMessAddDto, ShareMessEntity>(ShareMessDto);
                        entity_ShareMessDto.Init();
                        _context.ShareMess.Add(entity_ShareMessDto);
                    }
                }
                else
                {

                    entity.Reason = dto.Reason;//原因
                }

            }
            else
            {
                //不参加巡检的车辆

                var CostomerName = "";//【客户名称】变量
                //根据车牌获得终端信息
                var data1 = await _sysService.GetPageList(dto.CarNum);
                JObject json1 = (JObject)JsonConvert.DeserializeObject(data1);

                //不在巡检的车再次判断车辆是否存在在车百路中
                if (json1["data"].ToString() != "[]")
                {
                    //获得车队信息
                    var data2 = await _sysService.GetMotorCade(json1["data"][0]["MOTORCADE_ID"].ToString());
                    JObject json2 = (JObject)JsonConvert.DeserializeObject(data2);
                    var CUSTOMER_ID = json2["data"][0]["CUSTOMER_ID"].ToString();

                    //根据车队获得客户名称
                    var data3 = await _sysService.GetCustomer(CUSTOMER_ID);
                    JObject json3 = (JObject)JsonConvert.DeserializeObject(data3);

                    //客户名称
                    CostomerName = json3["data"][0]["CUSTOMER_NAME"].ToString();

                    //_________________________________________________________

                    //entity.CarAbnormal_ID = entity_CarAbnormal.Id;
                    entity.IsMaintain = dto.IsMaintain;//是否安排维护
                    //entity.IsOver = dto.IsOver;//技术是否完成
                    if (dto.IsOver == "已完成")
                    {
                        entity.IsOver = dto.IsOver;//技术是否完成
                    }
                    else
                    {
                        entity.IsOver = "未完成";//技术是否完成
                    }
                    entity.Area = dto.Area;//区域
                    entity.CarNumber = dto.CarNumber;//自编号
                    entity.AbnormalTime = dto.AbnormalTime;//异常时间
                    entity.AbnormalDate = dto.AbnormalTime1;//异常时长
                    entity.AbnormalDate = dto.AbnormalDate;//异常类型
                    entity.AbnormalType = dto.AbnormalType;//异常类型
                    entity.troubleMess = dto.troubleMess;//故障描述
                                                         //Entity_MaintainData.maintainMess = dto.maintainMess;//维护跟进情况
                    entity.Remarks = dto.Remarks;//备注
                    entity.ThisMaintainMess = dto.ThisMaintainMess;//本次跟进情况
                    entity.Bussiness = dto.Bussiness;//本次跟进情况
                    entity.DriverTel = dto.DriverTel;//本次跟进情况
                    entity.MotorCadeTel = dto.MotorCadeTel;//本次跟进情况
                    entity.Bussiness = dto.Bussiness;//负责人
                    entity.thisDriverTel = dto.thisDriverTel;//本次联系电话
                    entity.ThisContact = dto.ThisContact;//本次联系人

                    //自动填充

                    entity.CostomerName = CostomerName;//客户名称

                    //是否人为破坏
                    entity.YNArtificialDestruction = dto.YNArtificialDestruction;
                    if (dto.YNArtificialDestruction == "是")
                    {
                        entity.PhotographURL = dto.PhotographURL;//拍照留证
                    }

                    //是否更换配件
                    entity.YNReplacementParts = dto.YNReplacementParts;
                    if (dto.YNReplacementParts == "是")
                    {
                        //配件信息
                        entity.PartsInfo = dto.PartsInfo;
                        string[] ddr = dto.PartsInfo.Split(",");
                        foreach (var item in ddr)
                        {

                            if (item == "设备")
                            {
                                //设备
                                entity.SBType = dto.SBType;
                                entity.SBTmodel = dto.SBTmodel;
                                entity.SBLX = dto.SBLX;
                            }
                            if (item == "Sim卡")
                            {
                                //Sim卡
                                entity.SimNumber = dto.SimNumber;
                                entity.SimOther = dto.SimOther;
                            }

                        }



                    }


                    //是否安排维护
                    if (dto.IsMaintain == "已安排")
                    {
                        if (dto.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                        {
                            var telephoneList = dto.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                            var existingTelephones = await _context.CustomerarCarNumTelephone
                                .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                .Select(x => x.Telephone)
                                .ToListAsync();

                            var newTelephoneEntities = telephoneList
                                .Where(t => !existingTelephones.Contains(t))
                                .Select(t => new CustomerarCarNumTelephoneEntity
                                {
                                    Id = Guid.NewGuid().ToString("N"),
                                    CreateDateTime = DateTime.Now,
                                    Type = 1,
                                    Data = dto.CostomerName,
                                    Telephone = t
                                })
                                .ToList();

                            if (newTelephoneEntities.Count > 0)
                            {
                                _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                            }
                        }

                        entity.MaintainMatter = dto.MaintainMatter;//维护注意事项
                        entity.Area = dto.Area;//维护区域
                        entity.Maintainlevel = dto.Maintainlevel;//维护级别
                        entity.DutyMan = dto.DutyMan;//责任人
                        entity.WorkMan = dto.WorkMan;//技服1
                        entity.WorkMan1 = dto.WorkMan1;//技服2
                        entity.MaintainDate = dto.MaintainDate;
                    }
                    else
                    {
                        entity.IsMaintain = "未安排";
                        entity.MaintainMatter = null;//维护注意事项
                        entity.Area = null;//维护区域
                        entity.Maintainlevel = null;//维护级别
                        entity.DutyMan = null;//责任人
                        entity.WorkMan = null;//技服1
                        entity.WorkMan1 = null;//技服2
                        entity.MaintainDate = null; ///
                    }

                    //本次跟进情况，累加到【维护跟进情况】字段
                    if (dto.ThisMaintainMess != null)
                    {
                        entity.maintainMess = entity.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ThisMaintainMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                    }

                    //技服是否完成
                    if (dto.IsOver == "已完成")
                    {
                        entity.KHAutograph = dto.KHAutograph;//客户签名
                                                             //本次跟进情况，累加到【维护跟进情况】字段
                        if (dto.ProcessMess != null)
                        {
                            entity.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ProcessMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                        }
                        //entity.ProcessMess = dto.ProcessMess;//处理情况
                        entity.ShareMess = dto.ShareMess;//维护心得
                        entity.ISNYStatement = dto.ISNYStatement;//是否结单
                        entity.TakeShareMess = dto.TakeShareMess;//采取心得

                        entity.Reason = null;//原因

                        //判断是否结单后的操作
                        if (dto.ISNYStatement == "是")
                        {
                            if (dto.CoordinateIsSmsNotice == 1 && dto.CoordinateSmsNoticeTelephone.IsNotBlank())
                            {
                                var telephoneList = dto.CoordinateSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                                var existingTelephones = await _context.CustomerarCarNumTelephone
                                    .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                    .Select(x => x.Telephone)
                                    .ToListAsync();

                                var newTelephoneEntities = telephoneList
                                    .Where(t => !existingTelephones.Contains(t))
                                    .Select(t => new CustomerarCarNumTelephoneEntity
                                    {
                                        Id = Guid.NewGuid().ToString("N"),
                                        CreateDateTime = DateTime.Now,
                                        Type = 1,
                                        Data = dto.CostomerName,
                                        Telephone = t
                                    })
                                    .ToList();

                                if (newTelephoneEntities.Count > 0)
                                {
                                    _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                                }

                                foreach (var item in telephoneList)
                                {
                                    var templateParam = JsonConvert.SerializeObject(new { costomername = dto.CostomerName, carnum = dto.CarNum, abnormaltype = dto.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                                    var content = "尊敬的" + dto.CostomerName + "，您的" + dto.CarNum + "关于" + dto.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                                    SMSDataAddDto sMSDataAdd = new();
                                    sMSDataAdd.Phone = item;
                                    sMSDataAdd.Sign = "佳创天狮";
                                    sMSDataAdd.TemplateCode = "SMS_491405397";
                                    sMSDataAdd.Content = content;
                                    sMSDataAdd.TemplateParamJson = templateParam;
                                    sMSDataAdd.Creator = dto.Creator;

                                    await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                                }
                            }

                            //客户是否签名
                            var KHAutograph = "";
                            if (entity.KHAutograph != null || entity.KHAutograph != "")
                            {
                                KHAutograph = "是";
                            }
                            else
                            {
                                KHAutograph = "否";
                            }

                            //结单，则将数据存入“历史维护中心”，
                            HistoryMaintainDataAddDto HistoryMaintainDataAdd = new HistoryMaintainDataAddDto()
                            {
                                Area = dto.Area,//区域
                                MotorCadeName = dto.MotorCadeName,//车队名称
                                CarNum = dto.CarNum,//车牌号
                                CarNumber = dto.CarNumber,//自编号
                                AbnormalType = dto.AbnormalType,//异常类型
                                AbnormalTime = dto.AbnormalTime,//异常时间
                                troubleMess = dto.troubleMess,//故障描述
                                MaintainDate = dto.MaintainDate,//维护日期
                                ProcessMess = dto.ProcessMess,//处理情况
                                maintainMess = dto.maintainMess,//维护跟进情况
                                DutyMan = dto.DutyMan,//责任人
                                WorkMan = dto.WorkMan,//技服1
                                WorkMan1 = dto.WorkMan1,//技服2
                                IsSign = KHAutograph,//是否签名
                                Remarks = dto.Remarks,//备注


                                Bussiness = dto.Bussiness,//业务员

                                BossTel = dto.BossTel,//老板电话
                                MotorCadeTel = dto.MotorCadeTel,//车队电话
                                DriverTel = dto.DriverTel,//司机电话
                                thisDriverTel = dto.thisDriverTel,//联系电话
                                ThisContact = dto.ThisContact,//联系人
                                Recorder = dto.Recorder,//录单人
                                RecorderTime = dto.RecorderTime,//录单时间
                                //MaintainData_ID = Entity_MaintainData.Id//MaintainDataID

                                TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone,
                                IsComputeCommission = dto.IsComputeCommission,
                                NotComputeCommissionReason = dto.NotComputeCommissionReason,
                                CoordinateIsSmsNotice = dto.CoordinateIsSmsNotice,
                                CoordinateSmsNoticeTelephone = dto.CoordinateSmsNoticeTelephone
                            };
                            var entity_HistoryMaintainDataDto = _mapper.Map<HistoryMaintainDataAddDto, HistoryMaintainDataEntity>(HistoryMaintainDataAdd);
                            entity_HistoryMaintainDataDto.Init();
                            _context.HistoryMaintainData.Add(entity_HistoryMaintainDataDto);
                        }
                        else if (dto.ISNYStatement == "否")
                        {
                            //不结单，则将此维护数据“技术是否完成状态”变更为未完成


                            entity.Reason = dto.Reason;//原因
                                                       //变更状态为“未完成”
                            entity.IsOver = "未完成";
                        }

                        //采取心得
                        if (dto.TakeShareMess == "采取")
                        {
                            //若采取心得，则将维护心得及故障描述、分享人等存入“技术心得”
                            ShareMessAddDto ShareMessDto = new ShareMessAddDto()
                            {
                                ShareMan = entity_User.RealName,//分享人（当前登录用户）
                                ShareDate = DateTime.Now.ToString(),//分享时间
                                TroubleMess = dto.troubleMess,//故障描述
                                ShareMess = dto.ShareMess,//分享内容
                            };
                            var entity_ShareMessDto = _mapper.Map<ShareMessAddDto, ShareMessEntity>(ShareMessDto);
                            entity_ShareMessDto.Init();
                            _context.ShareMess.Add(entity_ShareMessDto);
                        }
                    }
                    else
                    {

                        entity.Reason = dto.Reason;//原因
                    }
                }
                else
                {
                    //车不在巡检中，也不在车百路中

                    //entity.CarAbnormal_ID = entity_CarAbnormal.Id;
                    entity.IsMaintain = dto.IsMaintain;//是否安排维护
                    //entity.IsOver = dto.IsOver;//技术是否完成
                    if (dto.IsOver == "已完成")
                    {
                        entity.IsOver = dto.IsOver;//技术是否完成
                    }
                    else
                    {
                        entity.IsOver = "未完成";//技术是否完成
                    }
                    entity.Area = dto.Area;//区域
                    entity.CarNumber = dto.CarNumber;//自编号
                    entity.AbnormalTime = dto.AbnormalTime;//异常时间
                    entity.AbnormalDate = dto.AbnormalTime1;//异常时长
                    entity.AbnormalDate = dto.AbnormalDate;//异常类型
                    entity.AbnormalType = dto.AbnormalType;//异常类型
                    entity.troubleMess = dto.troubleMess;//故障描述
                                                         //Entity_MaintainData.maintainMess = dto.maintainMess;//维护跟进情况
                    entity.Remarks = dto.Remarks;//备注
                    entity.ThisMaintainMess = dto.ThisMaintainMess;//本次跟进情况
                    entity.Bussiness = dto.Bussiness;//本次跟进情况
                    entity.DriverTel = dto.DriverTel;//本次跟进情况
                    entity.MotorCadeTel = dto.MotorCadeTel;//本次跟进情况
                    entity.Bussiness = dto.Bussiness;//负责人
                    entity.thisDriverTel = dto.thisDriverTel;//本次联系电话
                    entity.ThisContact = dto.ThisContact;//本次联系人
                    entity.CostomerName = dto.CostomerName;//客户名称


                    //是否人为破坏
                    entity.YNArtificialDestruction = dto.YNArtificialDestruction;
                    if (dto.YNArtificialDestruction == "是")
                    {
                        entity.PhotographURL = dto.PhotographURL;//拍照留证
                    }

                    //是否更换配件
                    entity.YNReplacementParts = dto.YNReplacementParts;
                    if (dto.YNReplacementParts == "是")
                    {
                        //配件信息
                        entity.PartsInfo = dto.PartsInfo;
                        string[] ddr = dto.PartsInfo.Split(",");
                        foreach (var item in ddr)
                        {

                            if (item == "设备")
                            {
                                //设备
                                entity.SBType = dto.SBType;
                                entity.SBTmodel = dto.SBTmodel;
                                entity.SBLX = dto.SBLX;
                            }
                            if (item == "Sim卡")
                            {
                                //Sim卡
                                entity.SimNumber = dto.SimNumber;
                                entity.SimOther = dto.SimOther;
                            }

                        }



                    }


                    //是否安排维护
                    if (dto.IsMaintain == "已安排")
                    {
                        if (dto.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                        {
                            var telephoneList = dto.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                            var existingTelephones = await _context.CustomerarCarNumTelephone
                                .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                .Select(x => x.Telephone)
                                .ToListAsync();

                            var newTelephoneEntities = telephoneList
                                .Where(t => !existingTelephones.Contains(t))
                                .Select(t => new CustomerarCarNumTelephoneEntity
                                {
                                    Id = Guid.NewGuid().ToString("N"),
                                    CreateDateTime = DateTime.Now,
                                    Type = 1,
                                    Data = dto.CostomerName,
                                    Telephone = t
                                })
                                .ToList();

                            if (newTelephoneEntities.Count > 0)
                            {
                                _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                            }
                        }

                        entity.MaintainMatter = dto.MaintainMatter;//维护注意事项
                        entity.Area = dto.Area;//维护区域
                        entity.Maintainlevel = dto.Maintainlevel;//维护级别
                        entity.DutyMan = dto.DutyMan;//责任人
                        entity.WorkMan = dto.WorkMan;//技服1
                        entity.WorkMan1 = dto.WorkMan1;//技服2
                        entity.MaintainDate = dto.MaintainDate;
                    }
                    else
                    {
                        entity.IsMaintain = "未安排";
                        entity.MaintainMatter = null;//维护注意事项
                        entity.Area = null;//维护区域
                        entity.Maintainlevel = null;//维护级别
                        entity.DutyMan = null;//责任人
                        entity.WorkMan = null;//技服1
                        entity.WorkMan1 = null;//技服2
                        entity.MaintainDate = null; ///
                    }

                    //本次跟进情况，累加到【维护跟进情况】字段
                    if (dto.ThisMaintainMess != null)
                    {
                        entity.maintainMess = entity.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ThisMaintainMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                    }

                    //技服是否完成
                    if (dto.IsOver == "已完成")
                    {
                        entity.KHAutograph = dto.KHAutograph;//客户签名
                                                             //本次跟进情况，累加到【维护跟进情况】字段
                        if (dto.ProcessMess != null)
                        {
                            entity.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "|" + dto.ProcessMess + "|" + entity_User.RealName + "\r\n";//维护跟进情况
                        }
                        //entity.ProcessMess = dto.ProcessMess;//处理情况
                        entity.ShareMess = dto.ShareMess;//维护心得
                        entity.ISNYStatement = dto.ISNYStatement;//是否结单
                        entity.TakeShareMess = dto.TakeShareMess;//采取心得

                        entity.Reason = null;//原因

                        //判断是否结单后的操作
                        if (dto.ISNYStatement == "是")
                        {
                            if (dto.CoordinateIsSmsNotice == 1 && dto.CoordinateSmsNoticeTelephone.IsNotBlank())
                            {
                                var telephoneList = dto.CoordinateSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                                var existingTelephones = await _context.CustomerarCarNumTelephone
                                    .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                    .Select(x => x.Telephone)
                                    .ToListAsync();

                                var newTelephoneEntities = telephoneList
                                    .Where(t => !existingTelephones.Contains(t))
                                    .Select(t => new CustomerarCarNumTelephoneEntity
                                    {
                                        Id = Guid.NewGuid().ToString("N"),
                                        CreateDateTime = DateTime.Now,
                                        Type = 1,
                                        Data = dto.CostomerName,
                                        Telephone = t
                                    })
                                    .ToList();

                                if (newTelephoneEntities.Count > 0)
                                {
                                    _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                                }

                                foreach (var item in telephoneList)
                                {
                                    var templateParam = JsonConvert.SerializeObject(new { costomername = dto.CostomerName, carnum = dto.CarNum, abnormaltype = dto.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                                    var content = "尊敬的" + dto.CostomerName + "，您的" + dto.CarNum + "关于" + dto.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                                    SMSDataAddDto sMSDataAdd = new();
                                    sMSDataAdd.Phone = item;
                                    sMSDataAdd.Sign = "佳创天狮";
                                    sMSDataAdd.TemplateCode = "SMS_491405397";
                                    sMSDataAdd.Content = content;
                                    sMSDataAdd.TemplateParamJson = templateParam;
                                    sMSDataAdd.Creator = dto.Creator;

                                    await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                                }
                            }

                            //客户是否签名
                            var KHAutograph = "";
                            if (entity.KHAutograph != null || entity.KHAutograph != "")
                            {
                                KHAutograph = "是";
                            }
                            else
                            {
                                KHAutograph = "否";
                            }

                            //结单，则将数据存入“历史维护中心”，
                            HistoryMaintainDataAddDto HistoryMaintainDataAdd = new HistoryMaintainDataAddDto()
                            {
                                Area = dto.Area,//区域
                                                //CostomerName = entity_XJUser.CostomerName,//客户名称
                                                //CostomerLevel = entity_XJUser.CostomerTypeName,//客户级别
                                                //CostomerType = dto.UserType,//客户类型
                                MotorCadeName = dto.MotorCadeName,//车队名称
                                CarNum = dto.CarNum,//车牌号
                                CarNumber = dto.CarNumber,//自编号
                                AbnormalType = dto.AbnormalType,//异常类型
                                AbnormalTime = dto.AbnormalTime,//异常时间
                                troubleMess = dto.troubleMess,//故障描述
                                MaintainDate = dto.MaintainDate,//维护日期
                                ProcessMess = dto.ProcessMess,//处理情况
                                maintainMess = dto.maintainMess,//维护跟进情况
                                DutyMan = dto.DutyMan,//责任人
                                WorkMan = dto.WorkMan,//技服1
                                WorkMan1 = dto.WorkMan1,//技服2
                                IsSign = KHAutograph,//是否签名
                                Remarks = dto.Remarks,//备注


                                Bussiness = dto.Bussiness,//业务员

                                BossTel = dto.BossTel,//老板电话
                                MotorCadeTel = dto.MotorCadeTel,//车队电话
                                DriverTel = dto.DriverTel,//司机电话
                                thisDriverTel = dto.thisDriverTel,//联系电话
                                ThisContact = dto.ThisContact,//联系人
                                Recorder = dto.Recorder,//录单人
                                RecorderTime = dto.RecorderTime,//录单时间
                                //MaintainData_ID = Entity_MaintainData.Id//MaintainDataID

                                TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone,
                                IsComputeCommission = dto.IsComputeCommission,
                                NotComputeCommissionReason = dto.NotComputeCommissionReason,
                                CoordinateIsSmsNotice = dto.CoordinateIsSmsNotice,
                                CoordinateSmsNoticeTelephone = dto.CoordinateSmsNoticeTelephone
                            };
                            var entity_HistoryMaintainDataDto = _mapper.Map<HistoryMaintainDataAddDto, HistoryMaintainDataEntity>(HistoryMaintainDataAdd);
                            entity_HistoryMaintainDataDto.Init();
                            _context.HistoryMaintainData.Add(entity_HistoryMaintainDataDto);
                        }
                        else if (dto.ISNYStatement == "否")
                        {
                            //不结单，则将此维护数据“技术是否完成状态”变更为未完成


                            entity.Reason = dto.Reason;//原因
                                                       //变更状态为“未完成”
                            entity.IsOver = "未完成";
                        }

                        //采取心得
                        if (dto.TakeShareMess == "采取")
                        {
                            //若采取心得，则将维护心得及故障描述、分享人等存入“技术心得”
                            ShareMessAddDto ShareMessDto = new ShareMessAddDto()
                            {
                                ShareMan = entity_User.RealName,//分享人（当前登录用户）
                                ShareDate = DateTime.Now.ToString(),//分享时间
                                TroubleMess = dto.troubleMess,//故障描述
                                ShareMess = dto.ShareMess,//分享内容
                            };
                            var entity_ShareMessDto = _mapper.Map<ShareMessAddDto, ShareMessEntity>(ShareMessDto);
                            entity_ShareMessDto.Init();
                            _context.ShareMess.Add(entity_ShareMessDto);
                        }
                    }
                    else
                    {

                        entity.Reason = dto.Reason;//原因
                    }

                }

            }
            _context.MaintainData.Add(entity);

            var saveSuccess = await _context.SaveChangesAsync() > 0;
            var result = saveSuccess ? entity.Id : string.Empty;

            if (saveSuccess && dto.ISNYStatement != "是")
            {
                // 扫描维护单异常
                try
                {
                    await _abnormalPoolService.ScanMaintainNewAbnormalAsync(entity);
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响主流程
                }

                if (entity.IsMaintain != "已安排")
                {
                    string notificationType = "MaintainAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(entity.Area))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && entity.Area.Contains(x.AreaName));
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
                                    .Replace("{Bussiness}", entity.Bussiness ?? "")
                                    .Replace("{Costomerunit}", entity.CostomerName ?? "")
                                    .Replace("{Area}", entity.Area ?? "");
                        await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 根据车牌查看维护跟进表是否存在此车维护单
        /// </summary>
        /// <param name="carNum">根据车牌查看维护跟进表是否存在此车维护单</param>
        /// <returns></returns>
        public async Task<StatusDto> BusinessAddGetcarInNoaAsync(string carNum)
        {
            StatusDto dto = new() { Success = true };

            if (carNum.IsBlank())
            {
                return new StatusDto { Success = false, Message = "车牌号为空" };
            }

            String[] notString = new String[] { "挂", "中", "曼", "巴", "架" };
            var carNumArray = StringExtension.GetArraySubString(carNum, notString);

            // 判断是否存在重复车牌号数据
            var duplicateCarNums = carNumArray.GroupBy(i => i)
                                              .Where(g => g.Count() > 1)
                                              .Select(g => g.Key)
                                              .ToArray();
            if (duplicateCarNums.Any())
            {
                dto.Success = false;
                dto.Message = string.Join("，", duplicateCarNums) + "车牌号存在多个，请检查好车牌号再重新下单";
                return dto;
            }

            //校验是否已存在维护单
            var maintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum)).Select(x => x.CarNum).ToArrayAsync();
            if (maintainDataList.Any())
            {
                dto.Success = false;
                dto.Message = maintainDataList.Join(",") + "车辆已经存在维护单";
                return dto;
            }

            // 获取存在基础资料表中的车牌号
            var existingCarNums = await _context.BasicInformation
                                                .Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum))
                                                .Select(x => x.CarNum)
                                                .ToArrayAsync();

            // 找出carNumArray中不存在于基础资料表中的车牌号
            var nonExistingCarNums = carNumArray.Except(existingCarNums).ToArray();
            if (nonExistingCarNums.Any())
            {
                dto.Success = false;
                dto.Message = string.Join(",", nonExistingCarNums) + " 不存在基础资料，请检查车牌号是否正确";
                return dto;
            }

            return dto;
        }

        /// <summary>
        /// 业务添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        public async Task<StatusDto> BusinessAddAsync(MaintainDataAddDto dto)
        {
            StatusDto statusDto = new();
            try
            {
                String[] notString = new String[] { "挂", "中", "曼", "巴", "架" };
                string dtoCarNum = dto.CarNum.IsNotBlank() ? dto.CarNum : dto.BatchCarNumStr.IsNotBlank() ? dto.BatchCarNumStr : string.Empty;
                var carNumArray = StringExtension.GetArraySubString(dtoCarNum, notString);

                List<MaintainDataEntity> list = new();

                var carAbnormalList = await _context.CarAbnormal.Where(u => carNumArray.Contains(u.CarNum)).ToListAsync();

                var motorCadeInfoIds = carAbnormalList.Select(x => x.MotorCadeInfoId).Distinct().ToList();

                var motorCadeInfoList = await _context.MotorCadeInfo.Where(u => motorCadeInfoIds.Contains(u.Id)).ToListAsync();

                var xjUserIds = motorCadeInfoList.Select(x => x.XJUserId).Distinct().ToList();

                var xjUserList = await _context.XJUser.Where(u => xjUserIds.Contains(u.Id)).ToListAsync();

                var carAbnormalDict = carAbnormalList.GroupBy(x => x.CarNum).ToDictionary(x => x.Key, x => x.First());

                var motorCadeDict = motorCadeInfoList.ToDictionary(x => x.Id);

                var xjUserDict = xjUserList.ToDictionary(x => x.Id);


                foreach (var item in carNumArray)
                {
                    carAbnormalDict.TryGetValue(item, out var carAbnormal);

                    MotorCadeInfoEntity motorCadeInfo = null;
                    XJUserEntity xjUser = null;

                    if (carAbnormal != null &&
                        motorCadeDict.TryGetValue(carAbnormal.MotorCadeInfoId, out motorCadeInfo))
                    {
                        xjUserDict.TryGetValue(motorCadeInfo.XJUserId, out xjUser);
                    }

                    MaintainDataEntity maintainDataEntity = new()
                    {
                        Creator = dto.UserName,
                        Recorder = dto.UserName,
                        Area = dto.Area,
                        CarNum = item,
                        CostomerName = dto.CostomerName,
                        thisDriverTel = dto.thisDriverTel,
                        ThisContact = dto.ThisContact,
                        ThisContactName = dto.ThisContactName,
                        AbnormalType = dto.AbnormalType,
                        Remarks = dto.Remarks,
                        troubleMess = dto.troubleMess,
                        RecorderTime = DateTime.Now.ToString(),
                        IsMaintain = "未安排",
                        DataSource = DataSourceType.PC,
                    };
                    maintainDataEntity.Init();

                    if (xjUser != null)
                    {
                        if (xjUser.UserType.IsNotBlank())
                            maintainDataEntity.CostomerType = xjUser.UserType;

                        if (xjUser.CostomerTypeName.IsNotBlank())
                            maintainDataEntity.CostomerLevel = xjUser.CostomerTypeName;
                    }


                    list.Add(maintainDataEntity);
                }


                await _context.MaintainData.AddRangeAsync(list);
                statusDto.Success = await _context.SaveChangesAsync() > 0;

                if (statusDto.Success)
                {
                    // 扫描维护单异常
                    try
                    {
                        await _abnormalPoolService.BatchScanMaintainNewAbnormalAsync(list);
                    }
                    catch (Exception ex)
                    {
                        // 记录异常但不影响主流程
                    }

                    // 从配置中获取通知设置
                    string notificationType = "MaintainAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);
                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(dto.Area))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && dto.Area.Contains(x.AreaName) );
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
                                    .Replace("{Bussiness}", dto.UserName ?? "")
                                    .Replace("{Costomerunit}", dto.CostomerName ?? "")
                                    .Replace("{Area}", dto.Area ?? "");
                        await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                    }
                }
            }
            catch(Exception e)
            {
                statusDto.Success = false;
                statusDto.Message = e.Message;
            }
            return statusDto;
        }

        /// <summary>
        /// 第三方监控添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        public async Task<StatusDto> ThirdPartyMonitorAdd(MaintainDataAddDto dto)
        {
            StatusDto statusDto = new();
            try
            {
                var maintainData = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                if(maintainData != null)
                {
                    statusDto.Success = false;
                    statusDto.Message = "该车牌已存在维护单，添加失败";

                    return statusDto;
                }

                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == dto.CarNum);
                if (basicInformation == null)
                {
                    statusDto.Success = false;
                    statusDto.Message = "该车牌不存在基础资料，添加失败";

                    return statusDto;
                }

                MaintainDataEntity maintainDataEntity = new()
                {
                    Creator = "第三方监控平台",
                    Recorder = "第三方监控平台",
                    CarNum = dto.CarNum,
                    CostomerName = dto.CostomerName,
                    AbnormalType = dto.AbnormalType,
                    Remarks = dto.Remarks,
                    AbnormalTime = dto.AbnormalTime,
                    RecorderTime = DateTime.Now.ToString(),
                    IsMaintain = "未安排",
                    DataSource = DataSourceType.ThirdPartyMonitor,
                    ThirdPartyMonitorId = dto.ThirdPartyMonitorId
                };
                maintainDataEntity.Init();

                await _context.MaintainData.AddAsync(maintainDataEntity);
                statusDto.Success = await _context.SaveChangesAsync() > 0;

                if (statusDto.Success)
                {
                    // 扫描维护单异常
                    try
                    {
                        await _abnormalPoolService.ScanMaintainNewAbnormalAsync(maintainDataEntity);
                    }
                    catch (Exception ex)
                    {
                        // 记录异常但不影响主流程
                    }
                }
            }
            catch (Exception e)
            {
                statusDto.Success = false;
                statusDto.Message = e.Message;
            }
            return statusDto;
        }

        public async Task<StatusDto> ThirdPartySelectMonitorById(MaintainDataFilters filters)
        {
            StatusDto statusDto = new();

            // 合并处理ID列表
            var idList = new List<string>();
            if (!string.IsNullOrWhiteSpace(filters.ThirdPartyMonitorId))
                idList.Add(filters.ThirdPartyMonitorId);

            if (filters.ThirdPartyMonitorIdList?.Any() == true)
                idList.AddRange(filters.ThirdPartyMonitorIdList);

            // 去重并过滤空值
            var validIds = idList.Where(id => !string.IsNullOrWhiteSpace(id))
                                .Distinct()
                                .ToList();

            if (!validIds.Any())
            {
                statusDto.Success = false;
                statusDto.Message = "请传入有效的ID";
                return statusDto;
            }

            try
            {
                var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && validIds.Contains(x.ThirdPartyMonitorId)).ToListAsync();
                var queryHistoryMaintainDataList = await _context.HistoryMaintainData.Where(x => !x.IsDeleted && validIds.Contains(x.ThirdPartyMonitorId)).ToListAsync();

                var maintainDict = queryMaintainDataList.ToDictionary(x => x.ThirdPartyMonitorId);
                var historyDict = queryHistoryMaintainDataList.ToDictionary(x => x.ThirdPartyMonitorId);

                var result = validIds.Select(id =>
                {
                    if (maintainDict.TryGetValue(id, out var current))
                    {
                        return _mapper.Map<MaintainDataDto>(current);
                    }

                    if (historyDict.TryGetValue(id, out var historical))
                    {
                        var dto = _mapper.Map<MaintainDataDto>(historical);
                        dto.IsMaintain = "已安排";
                        dto.IsOver = "已完成";
                        dto.ISNYStatement = "已结单";
                        return dto;
                    }

                    return null;
                }).Where(dto => dto != null).ToList();


                statusDto.Success = true;
                statusDto.DataList = result;
            }
            catch (Exception e)
            {
                statusDto.Success = false;
                statusDto.Message = e.Message;
            }
            return statusDto;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<MaintainDataDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.MaintainData.FirstOrDefaultAsync(u => u.Id == id);
            if (entity == null)
            {
                entity = await _context.MaintainData.FirstOrDefaultAsync(u => u.CarNum == id && !u.IsDeleted && u.IsOver == "异常");
            }
            MaintainDataDto dto = new MaintainDataDto();
            if (entity != null)
            {
                dto = _mapper.Map<MaintainDataEntity, MaintainDataDto>(entity);

                //查询异常表
                if (entity.CarAbnormal_ID != null)
                {
                    var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == entity.CarAbnormal_ID);

                    if (entity_CarAbnormal != null)
                    {
                        var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity_CarAbnormal.MotorCadeInfoId);
                        var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);
                        //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => u.TerminalID == entity_CarAbnormal.TerminalID);
                        var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == entity_CarAbnormal.CarNum);

                        dto.Bussiness = entity_CarAbnormal.MotorCadeInfo.XJUser.Business;
                        dto.MotorCadeName = entity_CarAbnormal.MotorCadeInfo.MotorCadeName;
                        dto.MotorCadeTel = entity_CarAbnormal.MotorCadeInfo.MotorCadeTel;
                        dto.BossTel = entity_CarAbnormal.MotorCadeInfo.XJUser.BossTel;
                        if (entity_CarInfo != null)
                        {
                            dto.DriverTel = entity_CarInfo.DriverTel;
                        }

                        dto.TerminalID = entity_CarAbnormal.TerminalID;
                        dto.MotorCadeInfoId = entity_MotorCadeInfo.Id;
                    }
                }
                var quer = await _context.HistoryMaintainData.Where(u => !u.IsDeleted && u.CarNum == entity.CarNum).ToListAsync();
                //var quer = entity_HistoryMaintainData.OrderByDescending(item => item.CreateDateTime);
                var ccc = "";
                if (quer.Count != 0)
                {
                    if (quer.Count >= 5)
                    {
                        for (int i = quer.Count; i >= (quer.Count - 4); i--)
                        {

                            int j = i - 1;
                            if (j >= 0)
                            {

                                if (ccc.Length != 0)
                                {
                                    ccc = ccc + quer[j].ProcessMess + "\r\n";
                                }
                                else
                                {
                                    ccc = quer[j].ProcessMess + "\r\n";
                                }
                            }
                        }

                    }
                    else
                    {
                        for (int i = quer.Count; i >= 1; i--)
                        {
                            int j = i - 1;

                            if (j >= 0)
                            {

                                if (ccc.Length != 0)
                                {
                                    ccc = ccc + quer[j].ProcessMess + "\r\n";
                                }
                                else
                                {
                                    ccc = quer[j].ProcessMess + "\r\n";
                                }
                            }
                        }
                    }



                }
                dto.Q5maintainMess = ccc;
                DateTime aa = new DateTime();
                aa = DateTime.Now;
                aa = aa.AddDays(1);
                var bb = aa.ToString("yyyy-MM-dd");


                dto.MaintainDateString = entity.MaintainDate != null ? Convert.ToDateTime(entity.MaintainDate).ToString("yyyy-MM-dd") : bb;
                //dto.MaintainDateString = entity.MaintainDate != null ? Convert.ToDateTime(entity.MaintainDate).ToString("yyyy-MM-dd") : "";
                return dto;
            }
            return dto;
        }

        /// 根据主键查询模型查看
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<MaintainDataDto> FindAsyncselect(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.MaintainData.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<MaintainDataEntity, MaintainDataDto>(entity);

            //查询异常表
            //if (entity.CarAbnormal_ID != null)
            //{
            //    var entity_CarAbnormal = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == entity.CarAbnormal_ID);
            //    if (entity_CarAbnormal != null)
            //    {


            //        var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity_CarAbnormal.MotorCadeInfoId);
            //        var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId);
            //        //var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => u.TerminalID == entity_CarAbnormal.TerminalID);
            //        var entity_CarInfo = await _context.CarInfo.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == entity_CarAbnormal.CarNum);

            //        dto.Bussiness = entity_CarAbnormal.MotorCadeInfo.XJUser.Business;
            //        dto.MotorCadeName = entity_CarAbnormal.MotorCadeInfo.MotorCadeName;
            //        dto.MotorCadeTel = entity_CarAbnormal.MotorCadeInfo.MotorCadeTel;
            //        dto.BossTel = entity_CarAbnormal.MotorCadeInfo.XJUser.BossTel;
            //        if (entity_CarInfo != null)
            //        {
            //            dto.DriverTel = entity_CarInfo.DriverTel;
            //        }

            //        dto.TerminalID = entity_CarAbnormal.TerminalID;
            //        dto.MotorCadeInfoId = entity_MotorCadeInfo.Id;
            //    }
            //}
            var quer = await _context.HistoryMaintainData.Where(u => !u.IsDeleted && u.CarNum == entity.CarNum).ToListAsync();
            //var quer = entity_HistoryMaintainData.OrderByDescending(item => item.CreateDateTime);
            var ccc = "";
            if (quer.Count != 0)
            {
                if (quer.Count >= 5)
                {
                    for (int i = quer.Count; i >= (quer.Count - 4); i--)
                    {

                        int j = i - 1;
                        if (j >= 0)
                        {

                            if (ccc.Length != 0)
                            {
                                ccc = ccc + quer[j].ProcessMess + "\r\n";
                            }
                            else
                            {
                                ccc = quer[j].ProcessMess + "\r\n";
                            }
                        }
                    }

                }
                else
                {
                    for (int i = quer.Count; i >= 1; i--)
                    {
                        int j = i - 1;

                        if (j >= 0)
                        {

                            if (ccc.Length != 0)
                            {
                                ccc = ccc + quer[j].ProcessMess + "\r\n";
                            }
                            else
                            {
                                ccc = quer[j].ProcessMess + "\r\n";
                            }
                        }
                    }
                }



            }
            dto.Q5maintainMess = ccc;
            DateTime aa = new DateTime();
            aa = DateTime.Now;
            aa = aa.AddDays(1);
            var bb = aa.ToString("yyyy-MM-dd");


            //dto.MaintainDateString = entity.MaintainDate != null ? Convert.ToDateTime(entity.MaintainDate).ToString("yyyy-MM-dd") : bb;
            dto.MaintainDateString = entity.MaintainDate != null ? Convert.ToDateTime(entity.MaintainDate).ToString("yyyy-MM-dd") : "";
            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(MaintainDataUpdateDto dto)
        {
            //获取当前操作人（当前登录用户）
            var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);
            var Entity_MaintainData = _context.MaintainData.FirstOrDefault(m => m.Id == dto.Id);
            Entity_MaintainData.IsMaintain = dto.IsMaintain;//是否安排维护

            if (dto.IsOver == "已完成")
            {
                Entity_MaintainData.IsOver = dto.IsOver;//技术是否完成

                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.CarNum == Entity_MaintainData.CarNum && x.UseState == "在网");
                if (basicInformation != null && basicInformation.BelongingBusinessId.IsNotBlank())
                {
                    var users = await _context.Users.FirstOrDefaultAsync(x => basicInformation.BelongingBusinessId == x.Id);
                    if (users != null)
                    {
                        // 将维护完成记录添加到每日汇总，不再立即发送消息
                        await _dailySummaryService.AddMaintainRecordAsync(
                            users.RealName,
                            users.Id,
                            users.DUserId ?? "",
                            Entity_MaintainData.CarNum ?? "",
                            Entity_MaintainData.CostomerName ?? "",
                            Entity_MaintainData.AbnormalType ?? "",
                            DateTime.Now
                        );
                    }
                }
            }
            else
            {
                Entity_MaintainData.IsOver = "未完成";//技术是否完成
                //var oilentiy = await _context.OilAbnormal.FirstOrDefaultAsync(x => !x.IsDeleted && x.CarNum == Entity_MaintainData.CarNum && x.HandleType == 3);
                //if (oilentiy != null)
                //{
                //    oilentiy.HandleType = 5;
                //}
            }

            //配置维护数据
            SetMaintainDataEntity(ref Entity_MaintainData, dto);

            var oilabnormalentity = _context.OilAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == Entity_MaintainData.CarAbnormal_ID);

            //是否安排维护
            if (dto.IsMaintain == "已安排")
            {
                Entity_MaintainData.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;
                if (dto.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                {
                    var telephoneList = dto.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                    var existingTelephones = await _context.CustomerarCarNumTelephone
                        .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                        .Select(x => x.Telephone)
                        .ToListAsync();

                    var newTelephoneEntities = telephoneList
                        .Where(t => !existingTelephones.Contains(t))
                        .Select(t => new CustomerarCarNumTelephoneEntity
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            CreateDateTime = DateTime.Now,
                            Type = 1,
                            Data = dto.CostomerName,
                            Telephone = t
                        })
                        .ToList();

                    if (newTelephoneEntities.Count > 0)
                    {
                        _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                    }
                }
                Entity_MaintainData.MaintainMatter = dto.MaintainMatter;//维护注意事项
                Entity_MaintainData.Area = dto.Area;//维护区域
                Entity_MaintainData.Maintainlevel = dto.Maintainlevel;//维护级别
                Entity_MaintainData.MaintainType = dto.MaintainType;//维护级别
                Entity_MaintainData.DutyMan = dto.DutyMan;//责任人
                Entity_MaintainData.WorkMan = dto.WorkMan;//技服1
                Entity_MaintainData.WorkMan1 = dto.WorkMan1;//技服2
                Entity_MaintainData.MaintainDate = dto.MaintainDate;
                Entity_MaintainData.DetailsDate = DateTime.Now;
                Entity_MaintainData.DetailsName = entity_User.RealName;
                Entity_MaintainData.AbnormalISNYStatementTime = null;
                Entity_MaintainData.AbnormalISNYStatementName = null;
                Entity_MaintainData.AbnormalISNYStatement = null;

                if (null != oilabnormalentity)
                {
                    oilabnormalentity.MaintainCarefulMatter = dto.MaintainMatter;//维护注意事项
                    oilabnormalentity.Area = dto.Area;//维护区域
                    oilabnormalentity.Maintainlevel = dto.Maintainlevel;//维护级别
                    oilabnormalentity.PersonLiable = dto.DutyMan;//责任人
                    oilabnormalentity.JFOne = dto.WorkMan;//技服1
                    oilabnormalentity.JFTwo = dto.WorkMan1;//技服2
                    oilabnormalentity.MaintainDate = dto.MaintainDate;
                    oilabnormalentity.IsMaintain = "已安排";
                }

            }
            else
            {
                Entity_MaintainData.IsMaintain = "未安排";

                Entity_MaintainData.MaintainMatter = null;//维护注意事项
                Entity_MaintainData.Area = null;//维护区域
                Entity_MaintainData.Maintainlevel = null;//维护级别
                Entity_MaintainData.DutyMan = null;//责任人
                Entity_MaintainData.WorkMan = null;//技服1
                Entity_MaintainData.WorkMan1 = null;//技服2
                Entity_MaintainData.MaintainDate = null;

                if (null != oilabnormalentity)
                {
                    oilabnormalentity.MaintainCarefulMatter = null;//维护注意事项
                    oilabnormalentity.Area = null;//维护区域
                    oilabnormalentity.Maintainlevel = null;//维护级别
                    oilabnormalentity.PersonLiable = null;//责任人
                    oilabnormalentity.JFOne = null;//技服1
                    oilabnormalentity.JFTwo = null;//技服2
                    oilabnormalentity.MaintainDate = null;
                    oilabnormalentity.IsMaintain = "未安排";
                }

            }

            //本次跟进情况，累加到【维护跟进情况】字段
            if (null != dto.ThisMaintainMess)
            {
                Entity_MaintainData.maintainMess = Entity_MaintainData.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.ThisMaintainMess + "  |  " + entity_User.RealName + "\r\n";//维护跟进情况
            }

            //技服是否完成
            if (dto.IsOver == "已完成")
            {
                if (null != oilabnormalentity)
                {
                    oilabnormalentity.HandleType = 2;
                    oilabnormalentity.IsHandle = true;
                    var yjcarentity = _context.YjCar.FirstOrDefault(x => !x.IsDeleted && x.SimId == oilabnormalentity.SimId);
                    if (null != yjcarentity) { yjcarentity.IsNeedle = true; yjcarentity.Lasttime = DateTime.Now.AddMinutes(-30); }
                }
                Entity_MaintainData.KHAutograph = dto.KHAutograph;//客户签名
                if (null != dto.ProcessMess)    //处理情况只存最后记录
                {
                    //Entity_MaintainData.ProcessMess = Entity_MaintainData.ProcessMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.ProcessMess + "  |  " + entity_User.RealName + "\r\n";//维护跟进情况
                    Entity_MaintainData.ProcessMess = DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + dto.ProcessMess + "  |  " + entity_User.RealName + "\r\n";//维护跟进情况
                }
                // Entity_MaintainData.ProcessMess = dto.ProcessMess;//处理情况
                Entity_MaintainData.ShareMess = dto.ShareMess;//维护心得
                Entity_MaintainData.ISNYStatement = dto.ISNYStatement;//是否结单
                Entity_MaintainData.TakeShareMess = dto.TakeShareMess;//采取心得

                Entity_MaintainData.Reason = null;//原因

                //判断是否结单后的操作
                if (dto.ISNYStatement == "是")
                {
                    Entity_MaintainData.IsComputeCommission = dto.IsComputeCommission;
                    Entity_MaintainData.NotComputeCommissionReason = dto.NotComputeCommissionReason;
                    Entity_MaintainData.CoordinateIsSmsNotice = dto.CoordinateIsSmsNotice;
                    Entity_MaintainData.CoordinateSmsNoticeTelephone = dto.CoordinateSmsNoticeTelephone;
                    if (dto.CoordinateIsSmsNotice == 1 && dto.CoordinateSmsNoticeTelephone.IsNotBlank())
                    {
                        var telephoneList = dto.CoordinateSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                        var existingTelephones = await _context.CustomerarCarNumTelephone
                            .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                            .Select(x => x.Telephone)
                            .ToListAsync();

                        var newTelephoneEntities = telephoneList
                            .Where(t => !existingTelephones.Contains(t))
                            .Select(t => new CustomerarCarNumTelephoneEntity
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                CreateDateTime = DateTime.Now,
                                Type = 1,
                                Data = dto.CostomerName,
                                Telephone = t
                            })
                            .ToList();

                        if (newTelephoneEntities.Count > 0)
                        {
                            _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                        }

                        foreach (var item in telephoneList)
                        {
                            var templateParam = JsonConvert.SerializeObject(new { costomername = Entity_MaintainData.CostomerName, carnum = Entity_MaintainData.CarNum, abnormaltype = Entity_MaintainData.AbnormalType, currenttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") });
                            var content = "尊敬的" + Entity_MaintainData.CostomerName + "，您的" + Entity_MaintainData.CarNum + "关于" + Entity_MaintainData.AbnormalType + "的维护，于" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "已检查维修正常，祝您生活愉快，谢谢！";
                            SMSDataAddDto sMSDataAdd = new();
                            sMSDataAdd.Phone = item;
                            sMSDataAdd.Sign = "佳创天狮";
                            sMSDataAdd.TemplateCode = "SMS_491405397";
                            sMSDataAdd.Content = content;
                            sMSDataAdd.TemplateParamJson = templateParam;
                            sMSDataAdd.Creator = entity_User.RealName;

                            await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                        }
                    }
                    var historymaintaindata = GetHistoryMaintainDataEntity(Entity_MaintainData, Convert.ToDateTime(dto.MaintainDate), dto.ProcessMess);
                    await _context.HistoryMaintainData.AddAsync(historymaintaindata);
                }
                else if (dto.ISNYStatement == "否")
                {
                    //不结单，则将此维护数据“技术是否完成状态”变更为未完成
                    Entity_MaintainData.Reason = dto.Reason;//原因
                    //变更状态为“未完成”
                    Entity_MaintainData.IsOver = "未完成";
                }

                //采取心得
                if (dto.TakeShareMess == "采取")
                {
                    //若采取心得，则将维护心得及故障描述、分享人等存入“技术心得”
                    ShareMessAddDto ShareMessDto = new ShareMessAddDto()
                    {
                        ShareMan = entity_User.RealName,//分享人（当前登录用户）
                        ShareDate = DateTime.Now.ToString(),//分享时间
                        TroubleMess = dto.troubleMess,//故障描述
                        ShareMess = dto.ShareMess,//分享内容
                    };
                    var entity_ShareMessDto = _mapper.Map<ShareMessAddDto, ShareMessEntity>(ShareMessDto);
                    entity_ShareMessDto.Init();
                    await _context.ShareMess.AddAsync(entity_ShareMessDto);
                }
            }
            else
            {
                Entity_MaintainData.Reason = dto.Reason;//原因
            }

            //此维护处理进行更新时，同时更新到异常车辆表和更新历史巡检数据表
            await UpdateCarAbnormalandHistoryXJData(Entity_MaintainData, dto);
            //if (dto.IsMaintain == "已安排")
            //{
            //    entity_CarAbnormal.IsFollow = "是";
            //    entity_CarAbnormal.IsMaintain = "已安排";
            //}
            //else
            //{
            //    entity_CarAbnormal.IsFollow = "否";
            //    entity_CarAbnormal.IsMaintain = "未安排";
            //}
            //entity_CarAbnormal.CommunicationSituation = dto.ThisMaintainMess;
            //entity_CarAbnormal.MaintainCarefulMatter = dto.MaintainMatter;
            //entity_CarAbnormal.Area = dto.Area;
            //entity_CarAbnormal.Maintainlevel = dto.Maintainlevel;
            //entity_CarAbnormal.PersonLiable = dto.DutyMan;
            //entity_CarAbnormal.JFOne = dto.WorkMan;
            //entity_CarAbnormal.JFTwo = dto.WorkMan1;
            //entity_CarAbnormal.FollowUp = Entity_MaintainData.maintainMess;//维护跟进情况
            //entity_CarAbnormal.Remarks = dto.Remarks;

            // //此维护处理进行更新时，同时更新历史巡检数据表
            // var entity_HistoryXJData = await _context.HistoryXJData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarAbnormal_ID == Entity_MaintainData.CarAbnormal_ID);
            // entity_HistoryXJData.AbnormalDate = dto.AbnormalDate;
            // entity_HistoryXJData.AbnormalTime = dto.AbnormalTime.ToString();
            // entity_HistoryXJData.troubleMess = dto.troubleMess;
            //// entity_HistoryXJData.connectMess = dto.ThisMaintainMess;
            // entity_HistoryXJData.XJAreaName = dto.Area;
            // entity_HistoryXJData.XJMan = dto.DutyMan;


            var abnormalPool = await _context.AbnormalPool.FirstOrDefaultAsync(x => !x.IsClosed && x.BizId == Entity_MaintainData.Id);

            if (abnormalPool != null)
            {
                if (dto.ISNYStatement == "是")
                {
                    abnormalPool.IsClosed = true;
                    abnormalPool.CloseReason = "已结单";
                }else if(dto.IsOver == "已完成")
                {
                    abnormalPool.DispatchStatus = "Assigned";
                    abnormalPool.CurrentStatus = "未结单";
                }
                else if(dto.IsMaintain == "已安排")
                {
                    abnormalPool.DispatchStatus = "Assigned";
                    abnormalPool.CurrentStatus = "未完成";
                }
            }

            //大于0返回true，否则返回false
            _context.Entry(Entity_MaintainData).State = EntityState.Modified;
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 配置维护数据实体
        /// </summary>
        /// <param name="Entity_MaintainData"></param>
        /// <param name="dto"></param>
        private void SetMaintainDataEntity(ref MaintainDataEntity Entity_MaintainData, MaintainDataUpdateDto dto)
        {
            Entity_MaintainData.Area = dto.Area;//区域
            Entity_MaintainData.CarNumber = dto.CarNumber;//自编号
            Entity_MaintainData.AbnormalTime = dto.AbnormalTime;//异常时间
            Entity_MaintainData.AbnormalType = dto.AbnormalType;//异常类型
            Entity_MaintainData.troubleMess = dto.troubleMess;//故障描述
            //Entity_MaintainData.maintainMess = dto.maintainMess;//维护跟进情况
            Entity_MaintainData.Remarks = dto.Remarks;//备注
            Entity_MaintainData.ThisMaintainMess = dto.ThisMaintainMess;//本次跟进情况

            Entity_MaintainData.BossTel = dto.BossTel;//备注
            Entity_MaintainData.DriverTel = dto.DriverTel;//本次跟进情况
            Entity_MaintainData.MotorCadeTel = dto.MotorCadeTel;//备注
            Entity_MaintainData.Bussiness = dto.Bussiness;//本次跟进情况
            Entity_MaintainData.thisDriverTel = dto.thisDriverTel;//备注
            Entity_MaintainData.ThisContact = dto.ThisContact;//本次跟进情况
            Entity_MaintainData.ThisContactName = dto.ThisContactName;//本次联系人名字
            Entity_MaintainData.TechnicalProposal = dto.TechnicalProposal;//技术建议

            //2020-5月进行处理的修改/2020-9-8控件修改
            Entity_MaintainData.YNArtificialDestruction = dto.YNArtificialDestruction;//是否人为破坏
            Entity_MaintainData.PhotographURL = dto.PhotographURL;

            Entity_MaintainData.YNReplacementParts = dto.YNReplacementParts;//是否更换配件
            //配件信息
            Entity_MaintainData.PartsInfo = dto.PartsInfo;
            //设备种类
            Entity_MaintainData.SBType = dto.SBType;
            Entity_MaintainData.SBTmodel = dto.SBTmodel;
            Entity_MaintainData.SBLX = dto.SBLX;
            //Sim卡号
            Entity_MaintainData.SimNumber = dto.SimNumber;
            Entity_MaintainData.SimOther = dto.SimOther;

            Entity_MaintainData.CommunicateExperience = dto.CommunicateExperience;
            Entity_MaintainData.GPSAddress = dto.GPSAddress;
            Entity_MaintainData.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;
        }

        /// <summary>
        /// 更新到异常车辆表和更新历史巡检数据表
        /// </summary>
        /// <param name="maintainDataEntity"></param>
        /// <param name="maintainDataDto"></param>
        /// <returns></returns>
        private async Task UpdateCarAbnormalandHistoryXJData(MaintainDataEntity maintainDataEntity, MaintainDataUpdateDto maintainDataDto)
        {
            var carAbnormalentity = _context.CarAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == maintainDataEntity.CarAbnormal_ID);
            if (carAbnormalentity == null) { carAbnormalentity = _context.CarAbnormal.FirstOrDefault(u => !u.IsDeleted && u.Id == maintainDataEntity.CarNum); }

            if (null != carAbnormalentity)
            {
                if (maintainDataDto.IsMaintain == "已安排")
                {
                    carAbnormalentity.IsFollow = "是";
                    carAbnormalentity.IsMaintain = "已安排";
                }
                else
                {
                    carAbnormalentity.IsFollow = "否";
                    carAbnormalentity.IsMaintain = "未安排";
                }
                carAbnormalentity.CommunicationSituation = maintainDataDto.ThisMaintainMess;
                carAbnormalentity.MaintainCarefulMatter = maintainDataDto.MaintainMatter;
                carAbnormalentity.Area = maintainDataDto.Area;
                carAbnormalentity.Maintainlevel = maintainDataDto.Maintainlevel;
                carAbnormalentity.PersonLiable = maintainDataDto.DutyMan;
                carAbnormalentity.JFOne = maintainDataDto.WorkMan;
                carAbnormalentity.JFTwo = maintainDataDto.WorkMan1;
                carAbnormalentity.FollowUp = maintainDataEntity.maintainMess;//维护跟进情况
                carAbnormalentity.Remarks = maintainDataDto.Remarks;

                //此维护处理进行更新时，同时更新历史巡检数据表
                var entity_HistoryXJData = _context.HistoryXJData.FirstOrDefault(u => !u.IsDeleted && u.CarAbnormal_ID == maintainDataEntity.CarAbnormal_ID);
                if (null != entity_HistoryXJData)
                {
                    entity_HistoryXJData.AbnormalDate = maintainDataDto.AbnormalDate;
                    entity_HistoryXJData.AbnormalTime = maintainDataDto.AbnormalTime.ToString();
                    entity_HistoryXJData.troubleMess = maintainDataDto.troubleMess;
                    // entity_HistoryXJData.connectMess = dto.ThisMaintainMess;
                    entity_HistoryXJData.XJAreaName = maintainDataDto.Area;
                    entity_HistoryXJData.XJMan = maintainDataDto.DutyMan;
                }
            }

            await _context.SaveChangesAsync();

        }


        /// <summary>
        /// 获取历史维护实体
        /// </summary>
        /// <param name="maintainDataEntity">维护数据实体</param>
        /// <param name="maintainDate">维护时间</param>
        /// <param name="processmess"></param>
        /// <returns></returns>
        private HistoryMaintainDataEntity GetHistoryMaintainDataEntity(MaintainDataEntity maintainDataEntity, DateTime maintainDate, string processmess)
        {
            //客户是否签名
            string KHAutograph;
            if (null != maintainDataEntity.KHAutograph || maintainDataEntity.KHAutograph != "")
            {
                KHAutograph = "是";
            }
            else
            {
                KHAutograph = "否";
            }

            //结单，则将数据存入“历史维护中心”，
            HistoryMaintainDataAddDto historymaintaindataDto = new HistoryMaintainDataAddDto()
            {
                Area = maintainDataEntity.Area,//区域
                CostomerName = maintainDataEntity.CostomerName,//客户名称
                CostomerLevel = maintainDataEntity.CostomerLevel,//客户级别
                CostomerType = maintainDataEntity.CostomerType,//客户类型
                MotorCadeName = maintainDataEntity.MotorCadeName,//车队名称
                CarNum = maintainDataEntity.CarNum,//车牌号
                CarNumber = maintainDataEntity.CarNumber,//自编号
                AbnormalType = maintainDataEntity.AbnormalType,//异常类型
                AbnormalTime = maintainDataEntity.AbnormalTime,//异常时间
                troubleMess = maintainDataEntity.troubleMess,//故障描述
                MaintainDate = maintainDate,//维护日期

                //结单时，【历史维护中心--处理情况】保存内容为：录单日期 ｜ 处理情况 ｜ 录单人
                ProcessMess = maintainDataEntity.RecorderTime + "|" + processmess + "|" + maintainDataEntity.Recorder + "\r\n",//处理情况
                //2023-7.25 改为结单时，【历史维护中心--处理情况】保存内容为：跟维护单处理情况一致
                //ProcessMess = maintainDataEntity.ProcessMess + "\r\n",//处理情况

                maintainMess = maintainDataEntity.maintainMess,//维护跟进情况
                DutyMan = maintainDataEntity.DutyMan,//责任人
                WorkMan = maintainDataEntity.WorkMan,//技服1
                WorkMan1 = maintainDataEntity.WorkMan1,//技服2
                IsSign = KHAutograph,//是否签名
                Remarks = maintainDataEntity.Remarks,//备注


                Bussiness = maintainDataEntity.Bussiness,//业务员

                BossTel = maintainDataEntity.BossTel,//老板电话
                MotorCadeTel = maintainDataEntity.MotorCadeTel,//车队电话
                DriverTel = maintainDataEntity.DriverTel,//司机电话
                thisDriverTel = maintainDataEntity.thisDriverTel,//联系电话
                ThisContact = maintainDataEntity.ThisContact,//联系人

                //MaintainData_ID = Entity_MaintainData.Id//MaintainDataID

                //2020-10-29：为了APP历史维护任务模块，将【历史维护中心】表结构靠拢维护跟进表结构改进
                TechnicalProposal = maintainDataEntity.TechnicalProposal,//技术建议
                MaintainMatter = maintainDataEntity.MaintainMatter,//注意事项
                YNReplacementParts = maintainDataEntity.YNReplacementParts,//是否更换配件
                PartsInfo = maintainDataEntity.PartsInfo,//配件信息
                SBType = maintainDataEntity.SBType,//设备种类
                SBTmodel = maintainDataEntity.SBTmodel,//设备型号
                SimNumber = maintainDataEntity.SimNumber,//Sim卡号
                ShareMess = maintainDataEntity.ShareMess,//维护心得
                Recorder = maintainDataEntity.Recorder,//录单人
                RecorderTime = maintainDataEntity.RecorderTime,//录单时间

                DataSource = maintainDataEntity.DataSource,
                ThirdPartyMonitorId = maintainDataEntity.ThirdPartyMonitorId,
                IsComputeCommission = maintainDataEntity.IsComputeCommission,
                NotComputeCommissionReason = maintainDataEntity.NotComputeCommissionReason,
                TechnicalServiceSmsNoticeTelephone = maintainDataEntity.TechnicalServiceSmsNoticeTelephone,
                CoordinateIsSmsNotice = maintainDataEntity.CoordinateIsSmsNotice,
                CoordinateSmsNoticeTelephone = maintainDataEntity.CoordinateSmsNoticeTelephone
            };
            var historymaintaindataentity = _mapper.Map<HistoryMaintainDataAddDto, HistoryMaintainDataEntity>(historymaintaindataDto);
            historymaintaindataentity.Init();
            return historymaintaindataentity;

        }

        /// 根据id删除,真实删除，不是逻辑删除
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id)
        {
            //结单后移入历史维护中心后，将此条维护数据删除
            MaintainDataEntity Delete_MaintainData = new MaintainDataEntity()
            {
                Id = id
            };
            //根据id查出相对应需要删除的信息
            var entities = _context.MaintainData.Attach(Delete_MaintainData);
            //Remove()起到了标记当前对象为删除状态，可以删除
            _context.MaintainData.Remove(Delete_MaintainData);

            //提交：成功返回true，否则false
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 逻辑删除（记录删除原因）
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="updater">用户信息</param>
        /// <param name="deleteReason">删除原因</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(List<string> ids, string updater, string deleteReason)
        {
            var entities = await _context.MaintainData.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToListAsync();
            entities.ForEach(item =>
            {
                item.IsDeleted = true;
                item.Updater = updater;
                item.UpdateTime = DateTime.Now;
                item.DeleteReason = deleteReason;
            });

            var abnormalPools = await _context.AbnormalPool.Where(x => !x.IsClosed && ids.Contains(x.BizId)).ToListAsync();
            abnormalPools.ForEach(item =>
            {
                item.IsClosed = true;
                item.CloseReason = DateTime.Now + updater + "已手动删除维护数据";
            });

            return await _context.SaveChangesAsync() > 0;
        }

        /// 根据id批量删除,真实删除，不是逻辑删除
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        public async Task<bool> DeleteByIdsAsync(string ids)
        {
            var IdArray = ids.Split(",");
            int i = 0;
            do
            {
                //结单后移入历史维护中心后，将此条维护数据删除
                MaintainDataEntity Delete_MaintainData = new MaintainDataEntity()
                {
                    Id = IdArray[i]
                };
                //根据id查出相对应需要删除的信息
                var entities = _context.MaintainData.Attach(Delete_MaintainData);
                //Remove()起到了标记当前对象为删除状态，可以删除
                _context.MaintainData.Remove(Delete_MaintainData);
                i++;
            } while (i < IdArray.Length);
            

            //提交：成功返回true，否则false
            return await _context.SaveChangesAsync() > 0;
        }


        //查看功能：根据车牌号查出相应数据
        public async Task<MaintainDataDto> Getcar(string CarNum)
        {
            MaintainDataDto dto = new MaintainDataDto();
            if (CarNum != null)
            {
                var entity = await _context.CarAbnormal.Where(u => u.CarNum == CarNum && !u.IsDeleted).OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync();

                if (entity != null)
                {
                    
                        dto.CarNumber = entity.CarNumber;
                    if (null == dto.CarNumber || dto.CarNumber == "")
                    {
                        //通过车百路平台获取自编号
                        var terminalsInfo = await _sysService.GetPageList(CarNum);
                        JObject json1 = (JObject)JsonConvert.DeserializeObject(terminalsInfo);
                        if (json1["data"].ToString() != "[]")
                        {
                            dto.CarNumber = json1["data"][0]["SELF_MADE_NUMBER"].ToString();
                        }
                    }
                    
                    dto.DriverTel = entity.DriverTel;
                    var entity_MotorCadeInfo = await _context.MotorCadeInfo.FirstOrDefaultAsync(u => u.Id == entity.MotorCadeInfoId && !u.IsDeleted);

                    if (entity_MotorCadeInfo != null)
                    {
                        dto.MotorCadeName = entity_MotorCadeInfo.MotorCadeName;
                        dto.MotorCadeTel = entity_MotorCadeInfo.MotorCadeTel;
                        var entity_XJUser = await _context.XJUser.FirstOrDefaultAsync(u => u.Id == entity_MotorCadeInfo.XJUserId && !u.IsDeleted);
                        if (entity_XJUser != null)
                        {
                            dto.BossTel = entity_XJUser.BossTel;
                            dto.Bussiness = entity_XJUser.Business;
                            dto.CostomerName = entity_XJUser.CostomerName;
                        }
                    }
                }
                dto.AbnormalTime = entity.AbnormalDate;
                dto.AbnormalTimeString = Convert.ToDateTime(entity.AbnormalDate).ToString("yyyy-MM-dd HH:mm:ss");
                dto.AbnormalDate = entity.AbnormalDuration.ToString();
                dto.AbnormalType = entity.AbnormalType;
            }

            return dto;
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<string> IsOverExistsAsync(string ids)
        {
            var idsArrary = ids.Split(",");

            var isOver = await _context.MaintainData.Where(u => idsArrary.Contains(u.Id) && !u.IsDeleted && u.IsOver != "已完成").ToListAsync();
            if (isOver.Count() > 0)
                return "存在未完成或异常车辆!";

            return "ok";
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<MaintainDataUpdateDto> GetCarNumsByIds(string ids)
        {
            var idsArrary = ids.Split(",");
            MaintainDataUpdateDto dto = new MaintainDataUpdateDto();
            if (ids != null)
            {
                var maintainDataList = await _context.MaintainData.Where(u => idsArrary.Contains(u.Id) && !u.IsDeleted).ToListAsync();
                var carnums = maintainDataList.Select(x => x.CarNum).ToList();
                if (carnums != null)
                {
                    dto.CarNum = carnums.Join(",");

                }

                dto.CostomerName = maintainDataList.Select(x => x.CostomerName).FirstOrDefault();
            }

            return dto;
        }

        /// <summary>
        /// 批量更新派单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOrdersInfoAsync(MaintainDataUpdateDto dto)
        {
            var idsArrary = dto.Id.Split(",");
            bool result = false;
            if (idsArrary != null)
            {
                var entity = await _context.MaintainData.Where(u => idsArrary.Contains(u.Id) && !u.IsDeleted).ToListAsync();
                var users = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserID && !u.IsDeleted);

                if (entity != null)
                {
                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        if (dto.IsMaintain == "已安排")
                        {
                            if (dto.TechnicalServiceSmsNoticeTelephone.IsNotBlank())
                            {
                                var telephoneList = dto.TechnicalServiceSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                                var existingTelephones = await _context.CustomerarCarNumTelephone
                                    .Where(x => x.Data == dto.CostomerName && telephoneList.Contains(x.Telephone))
                                    .Select(x => x.Telephone)
                                    .ToListAsync();

                                var newTelephoneEntities = telephoneList
                                    .Where(t => !existingTelephones.Contains(t))
                                    .Select(t => new CustomerarCarNumTelephoneEntity
                                    {
                                        Id = Guid.NewGuid().ToString("N"),
                                        CreateDateTime = DateTime.Now,
                                        Type = 1,
                                        Data = dto.CostomerName,
                                        Telephone = t
                                    })
                                    .ToList();

                                if (newTelephoneEntities.Count > 0)
                                {
                                    _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                                }
                            }
                        }

                        foreach (var item in entity)
                        {
                            item.IsMaintain = dto.IsMaintain;
                            item.MaintainDate = dto.MaintainDate;
                            item.ThisContact = dto.ThisContact;
                            item.thisDriverTel = dto.thisDriverTel;
                            item.MaintainMatter = dto.MaintainMatter;
                            item.Remarks = dto.Remarks;
                            item.Area = dto.Area;
                            item.Maintainlevel = dto.Maintainlevel;
                            item.DutyMan = dto.DutyMan;
                            item.WorkMan = dto.WorkMan;
                            item.WorkMan1 = dto.WorkMan1;
                            item.DetailsDate = DateTime.Now;
                            item.DetailsName = users.RealName;
                            item.UpdateTime = DateTime.Now;
                            item.Updater = users.RealName;
                            var oilabnormalentity = _context.OilAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == item.CarAbnormal_ID);
                            if (dto.IsMaintain == "已安排")
                            {
                                item.TechnicalServiceSmsNoticeTelephone = dto.TechnicalServiceSmsNoticeTelephone;
                                item.AbnormalISNYStatementTime = null;
                                item.AbnormalISNYStatementName = null;
                                item.AbnormalISNYStatement = null;

                                if (null != oilabnormalentity)
                                {
                                    oilabnormalentity.MaintainCarefulMatter = dto.MaintainMatter;//维护注意事项
                                    oilabnormalentity.Area = dto.Area;//维护区域
                                    oilabnormalentity.Maintainlevel = dto.Maintainlevel;//维护级别
                                    oilabnormalentity.PersonLiable = dto.DutyMan;//责任人
                                    oilabnormalentity.JFOne = dto.WorkMan;//技服1
                                    oilabnormalentity.JFTwo = dto.WorkMan1;//技服2
                                    oilabnormalentity.MaintainDate = dto.MaintainDate;
                                    oilabnormalentity.IsMaintain = "已安排";
                                }

                            }
                            else
                            {
                                if (null != oilabnormalentity)
                                {
                                    oilabnormalentity.MaintainCarefulMatter = null;//维护注意事项
                                    oilabnormalentity.Area = null;//维护区域
                                    oilabnormalentity.Maintainlevel = null;//维护级别
                                    oilabnormalentity.PersonLiable = null;//责任人
                                    oilabnormalentity.JFOne = null;//技服1
                                    oilabnormalentity.JFTwo = null;//技服2
                                    oilabnormalentity.MaintainDate = null;
                                    oilabnormalentity.IsMaintain = "未安排";
                                }

                            }

                        }

                        var abnormalPoolLList = await _context.AbnormalPool.Where(x => !x.IsClosed && idsArrary.Contains(x.BizId)).ToListAsync();
                        foreach (var abnormalPool in abnormalPoolLList)
                        {
                            if (dto.ISNYStatement == "是")
                            {
                                abnormalPool.IsClosed = true;
                                abnormalPool.CloseReason = "已结单";
                            }
                            else if (dto.IsOver == "已完成")
                            {
                                abnormalPool.DispatchStatus = "Assigned";
                                abnormalPool.CurrentStatus = "未结单";
                            }
                            else if (dto.IsMaintain == "已安排")
                            {
                                abnormalPool.DispatchStatus = "Assigned";
                                abnormalPool.CurrentStatus = "未完成";
                            }
                        }
                        result = await _context.SaveChangesAsync() > 0;

                        transaction.Commit();
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 批量更新结单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<bool> UpdateStatementInfoAsync(MaintainDataUpdateDto dto)
        {
            var idsArrary = dto.Id.Split(",");
            List<MaintainDataEntity> entity = null;
            OilAbnormalEntity oilabnormalentity = null;
            bool result = false;
           var UserID = dto.UserID;
            var entity_User = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserID);
            if (idsArrary != null)
            {
                entity = await _context.MaintainData.Where(u => idsArrary.Contains(u.Id) && !u.IsDeleted).ToListAsync();

                if (entity != null)
                {
                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        foreach (var item in entity)
                        {
                            item.ISNYStatement = dto.ISNYStatement;
                            item.TakeShareMess = dto.TakeShareMess;
                            oilabnormalentity = _context.OilAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == item.CarAbnormal_ID);

                            if (null != oilabnormalentity)
                            {
                                oilabnormalentity.HandleType = 2;
                                oilabnormalentity.IsHandle = true;
                                var yjcarentity = _context.YjCar.FirstOrDefault(x => !x.IsDeleted && x.SimId == oilabnormalentity.SimId);
                                if (null != yjcarentity) { yjcarentity.IsNeedle = true; }
                            }
                            //判断是否结单后的操作
                            if (dto.ISNYStatement == "是")
                            {
                                item.IsComputeCommission = dto.IsComputeCommission;
                                item.NotComputeCommissionReason = dto.NotComputeCommissionReason;
                                var historymaintaindata = GetHistoryMaintainDataEntity(item, Convert.ToDateTime(item.MaintainDate), item.ProcessMess);
                                await _context.HistoryMaintainData.AddAsync(historymaintaindata);
                            }
                            else if (dto.ISNYStatement == "否")
                            {
                                //变更状态为“未完成”
                                item.IsOver = "未完成";
                            }

                            //采取心得
                            if (dto.TakeShareMess == "采取")
                            {
                                //若采取心得，则将维护心得及故障描述、分享人等存入“技术心得”
                                ShareMessAddDto ShareMessDto = new ShareMessAddDto()
                                {
                                    ShareMan = entity_User.RealName,//分享人（当前登录用户）
                                    ShareDate = DateTime.Now.ToString(),//分享时间
                                    TroubleMess = item.troubleMess,//故障描述
                                    ShareMess = item.ShareMess,//分享内容
                                };
                                var entity_ShareMessDto = _mapper.Map<ShareMessAddDto, ShareMessEntity>(ShareMessDto);
                                entity_ShareMessDto.Init();
                                await _context.ShareMess.AddAsync(entity_ShareMessDto);
                            }
                            
                        }

                        var abnormalPoolLList = await _context.AbnormalPool.Where(x => !x.IsClosed && idsArrary.Contains(x.BizId)).ToListAsync();
                        foreach (var abnormalPool in abnormalPoolLList)
                        {
                            if (dto.ISNYStatement == "是")
                            {
                                abnormalPool.IsClosed = true;
                                abnormalPool.CloseReason = "已结单";
                            }
                        }
                        result = await _context.SaveChangesAsync() > 0;

                        transaction.Commit();
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取车牌下拉框
        /// </summary>
        /// <returns></returns>
        public async Task<PagedResult<CarAbnormalDto>> SearchAsync_GetCar(CarAbnormalFilters filters)
        {
            if (filters == null)
                return new PagedResult<CarAbnormalDto>(1, 0);

            var query = _context.CarAbnormal.Where(item => !item.IsDeleted);

            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }


            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new CarAbnormalDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 车牌
        /// </summary>
        /// <returns></returns>
        public async Task<List<CarAbnormalDto>> SearchtroubleMess()
        {
            //var query = await _context.CarAbnormal.Where(x => !x.IsDeleted).ToListAsync();
            var query = _context.CarAbnormal.Where(x => !x.IsDeleted).GroupBy(x => x.FaultDescription).Select(x => x.Key);

            List<CarAbnormalDto> list = new List<CarAbnormalDto>();
            foreach (var aa in query)
            {
                CarAbnormalDto d = new CarAbnormalDto();
                if (aa != null) { d.FaultDescription = aa; list.Add(d); }
            }
            return list.Distinct().ToList();
        }

        /// <summary>
        /// 操作记录
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OperateLogDto>> SearchAsync_Operatelog(string id, DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<OperateLogDto>();

            var dbSet = _context.OperateLog;
            var query = dbSet.Where(item => !item.IsDeleted && item.DataId == id);

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new OperateLogDto
                {
                    Id = item.Id,
                    FunctionName = item.FunctionName,
                    OperatorName = item.OperatorName,
                    CreateDateTime = item.CreateDateTime,
                    CreateDateTimeString = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss")

                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 操作记录类型
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogDto>> SearchAsync_DataLog(string id, DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<DataLogDto>();

            var dbSet = _context.DataLog;
            var query = dbSet.Where(item => !item.IsDeleted && item.OperateId == id);

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new DataLogDto
                {
                    Id = item.Id,
                    EntityName = item.EntityName,
                    Name = item.Name,
                    EntityKey = item.EntityKey,
                    OperateType = (JC.Core.Models.logging.OperatingType)item.OperateType,
                    CreateDateTime = item.CreateDateTime,
                    CreateDateTimeString = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss")
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 操作记录详情
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogItemDto>> SearchAsync_DataLogItem(string id, DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<DataLogItemDto>();

            var dbSet = _context.DataLogItem;
            var query = dbSet.Where(item => !item.IsDeleted && item.DataLogId == id);

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new DataLogItemDto
                {
                    Id = item.Id,
                    Field = item.Field,
                    FieldName = item.FieldName,
                    OriginalValue = item.OriginalValue,
                    NewValue = item.NewValue,
                    DataType = item.DataType,
                }).PagingAsync(filters.page, filters.rows);
        }

        public async Task<StatusDto> AbnormalISNYStatementAsync(string id, string userName)
        {
            var maintain = await _context.MaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (maintain == null)
                return Fail("未找到维护单，结单失败。");

            maintain.AbnormalISNYStatement = "是";
            maintain.AbnormalISNYStatementTime = DateTime.Now;
            maintain.AbnormalISNYStatementName = userName;

            _context.MaintainData.Update(maintain);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }
    }
}
