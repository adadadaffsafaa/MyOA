using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Filters.Api;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.Harmonize
{
    public class HarmonizeService : IHarmonizeService
    {
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public HarmonizeService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取当天安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayInstallNoDispatchCountAsync()
        {
            var installEntityList = await GetInstallListAsync("是", "是", "", 1,10);

            return installEntityList.records;
        }

        /// <summary>
        /// 获取历史安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryInstallNoDispatchCountAsync()
        {
            var installEntityList = await GetInstallListAsync("否", "是", "", 1, 10);

            return installEntityList.records;
        }

        /// <summary>
        /// 获取当天安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayInstallFinishDispatchCountAsync()
        {
            var installEntityList = await GetInstallListAsync("是", "否", "", 1, 10);

            return installEntityList.records;
        }

        /// <summary>
        /// 获取历史安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryInstallFinishDispatchCountAsync()
        {
            var installEntityList = await GetInstallListAsync("否","否", "", 1, 10);

            return installEntityList.records;
        }

        /// <summary>
        /// 获取安装单异常单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetInstallAbnormalCountAsync()
        {
            //查询出未结单的异常安装单数量
            var queryInstallList = await _context.Install.Where(x => !x.IsDeleted && x.Iscomplete != "是" && x.InstallAbnormal == "是").ToListAsync();

            return queryInstallList.Count;
        }

        /// <summary>
        /// 获取协调安装单的集合
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="TimeScope">时间状态</param>
        /// <param name="dispatchScope">派单状态</param>
        /// <param name="abnormalScope">异常状态</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetHarmonizeInstallListAsync(string searchValue, string TimeScope, string dispatchScope, string abnormalScope, int page, int rows)
        {
            //正常数据
            if (string.IsNullOrEmpty(abnormalScope))
            {
                var isCreateDateTime = "是";
                var isNum = "是";

                if (TimeScope == "历史")
                {
                    isCreateDateTime = "否";
                }
                if (dispatchScope == "已派单")
                {
                    isNum = "否";
                }

                var installList = await GetInstallListAsync(isCreateDateTime, isNum, searchValue, page, rows);

                return installList;

            }
            else
            {
                var installAbnormalList = await GetInstallAbnormalScopeListAsync(searchValue, page, rows);

                return installAbnormalList;
            }

        }

        /// <summary>
        /// 查看异常记录
        /// </summary>
        /// <param name="id">车辆id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetAbnormalRecordAsync(string id)
        {
            var entity = await _context.InstallAbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.CKSimInfoID == id);

            AppInstallManageDto appInstallManageDto = new();

            if (entity != null)
            {
                appInstallManageDto.CarNum = entity.CarNum;
                appInstallManageDto.AbnormalType = entity.AbnormalType;
                appInstallManageDto.AbnormalSituation = entity.AbnormalSituation;
                appInstallManageDto.TechnicalProposal = entity.TechnicalProposal;
                appInstallManageDto.NexTimeOfAppointmentStr = entity.NexTimeOfAppointment?.ToString("yyyy-MM-dd");
            }
            return appInstallManageDto;
        }

        /// <summary>
        /// 如果岗位是协调则将状态更改为已阅
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="id">安装单id</param>
        /// <returns></returns>
        public async Task<bool> UpdateInstallYnConsultStateAsync(string userId, string id)
        {
            var isBool = false;
            var userData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);

            //判断是否是协调
            if (userData.PostName.IsNotBlank())
            {
                if (userData.PostName.Contains("协调"))
                {
                    var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
                    if (EntityInstall.YNConsult == "未阅") {
                        EntityInstall.YNConsult = "已阅";
                        //操作人操作时间
                        EntityInstall.Updater = userData.RealName;
                        EntityInstall.UpdateTime = DateTime.Now;
                        isBool = await _context.SaveChangesAsync() > 0;
                    }
                }
            }

            return isBool;
        }

        /// <summary>
        /// 解锁编辑
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="id">安装单id</param>
        /// <returns></returns>
        public async Task<bool> UnlockInstallUpdateStateAsync(string userId, string id)
        {

            var EntityInstall = _context.Install.FirstOrDefault(u => u.Id == id);
            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);
            if (user != null) {

                //操作人操作时间
                EntityInstall.Updater = user.RealName;
                EntityInstall.UpdateTime = DateTime.Now;

                //解锁后查阅状态为“未阅”
                EntityInstall.YNConsult = "未阅";
                EntityInstall.YNUnlocking = "是";
            }

           return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取安装单车辆派单的集合
        /// </summary>
        /// <param name="id">安装单id</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetHarmonizeInstallCarDispatchListAsync(string id, string searchValue, int page, int rows)
        {
            var queryCKSIMInfo = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id);
            var queryInstall =await _context.Install.FirstOrDefaultAsync(x =>x.Id == id);


            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCKSIMInfo = queryCKSIMInfo.Where(x => x.CarNum.Contains(searchValue));
            }

            var queryCKSIMInfoList = await queryCKSIMInfo.ToListAsync();

            var skip = Math.Max((page - 1) * rows, 0);

            var queryList = queryCKSIMInfoList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                CarNumStr = item.CarNum,
                EquipmentIdStr = item.EquipmentID,
                InstallLevelRegion = item.installLevelRegion,
                InstallTimeString = item.installTime?.ToString("yyyy-MM-dd"),
                JFSFWCAZ = item.JFSFWCAZ,
                JSYNComplete = item.JSYNComplete,
                XTYNExamine = item.XTYNExamine,
                InstallAbnormal = queryInstall.InstallAbnormal,
            }).Skip(skip).Take(rows).ToList();

            foreach(var item in queryList)
            {
                var cKSIMInfo = queryCKSIMInfoList.FirstOrDefault(x => x.Id == item.Id);

                if(cKSIMInfo != null)
                {
                    item.XTYNDistributeLeafletsAndWorkMan = cKSIMInfo.XTYNDistributeLeaflets == "是" ? "已派单" : "未派单";

                    if(queryInstall.InstallAbnormal == "是")
                    {
                        item.XTYNDistributeLeafletsAndWorkMan = "异常";
                    }

                    if(cKSIMInfo.XTYNDistributeLeaflets == "是")
                    {
                        item.XTYNDistributeLeafletsAndWorkMan += "+" + cKSIMInfo.XMPerson;

                        if (!string.IsNullOrEmpty(cKSIMInfo.TechnicalService))
                        {
                            item.XTYNDistributeLeafletsAndWorkMan += "," + cKSIMInfo.TechnicalService;
                        }
                    }
                }
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = queryList,
                records = queryCKSIMInfoList.Count,
                page = page,
                pagesize = rows,
            }; 
        }

        /// <summary>
        /// 获取安装单的数据
        /// </summary>
        /// <param name="isCreateDateTime">是今天还是历史</param>
        /// <param name="isNum">计划安装数量是否大于已安装数量(大于是未完成派单，小于是已完成派单)</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetInstallListAsync(string isCreateDateTime ,string isNum, string searchValue, int page, int rows)
        {
            List<InstallEntity> installEntityList = new();

            var theDay = DateTime.Now.Date;

            //查询出未结单的安装单数据
            var queryInstallData = _context.Install.Where(x => !x.IsDeleted && x.Iscomplete != "是" && x.InstallAbnormal != "是");

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryInstallData = queryInstallData.Where(x => x.OaOperator.Contains(searchValue) || x.Costomerunit.Contains(searchValue) || x.InstallArea.Contains(searchValue));
            }

            if (isCreateDateTime == "是") //isCreateDateTime 值为‘是’代表的查询当天的安装单，‘否’则是查询历史的安装单
            {
                queryInstallData = queryInstallData.Where(x => x.CreateDateTime >= theDay);
            }
            else
            {
                queryInstallData = queryInstallData.Where(x => x.CreateDateTime < theDay);
            }

            var queryInstallDataList = await queryInstallData.ToListAsync();

            var queryInstallArray = queryInstallDataList.Select(x => x.Id).ToArray();

            //查询出车辆信息，用于统计计划安装车辆数是否大于实际安装车辆数
            var queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && queryInstallArray.Contains(x.InstallID) && x.XTYNDistributeLeaflets == "是").ToListAsync();

            foreach (var item in queryInstallDataList)
            {
                var query = queryCKSIMInfoList.Where(x => x.InstallID == item.Id ).ToList();

                if (isNum == "是" && item.PlanInstalledQuantity > query.Count) //isNum值为‘是’代表的查询未完成派单的，‘否’则是查询已完成派单的
                {
                    installEntityList.Add(item);
                }

                if (isNum == "否" && item.PlanInstalledQuantity <= query.Count)
                {
                    installEntityList.Add(item);
                }
            }

            installEntityList = installEntityList.OrderByDescending(x => x.CreateDateTime).ToList();

            var skip = Math.Max((page - 1) * rows, 0);

            var queryList = installEntityList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                CostomerUnit = item.Costomerunit,
                Area = item.InstallArea,
                Ordertimestring = item.Ordertime?.ToString("yyyy-MM-dd"),
                OaOperator = item.OaOperator,
                Bussiness = item.Bussiness,
                PlannedInstallationTimeString = item.PlannedInstallationTime.Value.ToString("yyyy-MM-dd"),
                PlanInstalledQuantity = item.PlanInstalledQuantity,
                YNConsult = item.YNConsult,
            }).Skip(skip).Take(rows).ToList();

            return new PagedResult<AppInstallManageDto>
            {
                rows = queryList,
                records = installEntityList.Count,
                page = page,
                pagesize = rows,
            };
        }

        /// <summary>
        /// 获取异常安装单的数据
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetInstallAbnormalScopeListAsync(string searchValue, int page, int rows)
        {
            //查询出未结单的异常安装单数据
            var queryInstallData = _context.Install.Where(x => !x.IsDeleted && x.Iscomplete != "是" && x.InstallAbnormal == "是");

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryInstallData = queryInstallData.Where(x => x.OaOperator.Contains(searchValue) || x.Costomerunit.Contains(searchValue) || x.InstallArea.Contains(searchValue));
            }

            var queryInstallDataList = await queryInstallData.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            var skip = Math.Max((page - 1) * rows, 0);

            var queryList = queryInstallDataList.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                CostomerUnit = item.Costomerunit,
                Area = item.InstallArea,
                Ordertimestring = item.Ordertime?.ToString("yyyy-MM-dd"),
                OaOperator = item.OaOperator,
                Bussiness = item.Bussiness,
                PlannedInstallationTimeString = item.PlannedInstallationTime.Value.ToString("yyyy-MM-dd"),
                PlanInstalledQuantity = item.PlanInstalledQuantity,
                YNConsult = item.YNConsult,
            }).Skip(skip).Take(rows).ToList();

            return new PagedResult<AppInstallManageDto>
            {
                rows = queryList,
                records = queryInstallDataList.Count,
                page = page,
                pagesize = rows,
            };
        }

        /// <summary>
        /// 删除车辆
        /// </summary>
        /// <param name="id">车辆表id</param>
        /// <param name="userId">操作人id</param>
        /// <returns></returns>
        public async Task<bool> DeleteCarAsync(string id, string userId)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryCKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(x => x.Id == id);
                var users = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                queryCKSIMInfo.IsDeleted = true;
                queryCKSIMInfo.UpdateTime = DateTime.Now;

                if (users != null)
                {
                    queryCKSIMInfo.Updater = users.RealName;
                }
                //更新安装单仓库备货状态跟数量是否异常状态
                var install = await _context.Install.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == queryCKSIMInfo.InstallID);
                var parts = await _context.parts.Where(u => !u.IsDeleted && u.InstallID == queryCKSIMInfo.InstallID && u.PartsType == "设备").ToListAsync();
                
                //查询车辆表时需要屏蔽正在被删除的车辆，便于对比派单的数量跟更新状态
                var cKSIMInfoToList = await _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == queryCKSIMInfo.InstallID && u.Id != id).ToListAsync();

                int parts_partsnum = 0;//仓库需要备货设备数量
                if (parts.Count > 0)
                {
                    parts_partsnum = parts.Sum(x => Convert.ToInt32(x.PartsNum));

                    if (parts_partsnum < cKSIMInfoToList.Count || parts_partsnum == cKSIMInfoToList.Count)
                    {
                        install.IsStock = "已备齐";
                    }
                    else
                    {
                        install.IsStock = "未备齐";
                    }

                    //计算安装数量是否异常
                    install.NumberYNAbnormal = cKSIMInfoToList.Count > parts_partsnum ? "数量异常" : "数量正常";
                }

                //该安装单下还存在车辆时，更新开始安装时间为最大的那个安装时间
                if (cKSIMInfoToList.Count > 0)
                {
                    install.StartInstallationTime = cKSIMInfoToList.OrderByDescending(x=>x.installTime).FirstOrDefault().installTime;
                }
                else //该安装单下不存在车辆时，说明还没开始安排安装，需要更改开始安装时间跟是否已派单的状态
                {
                    install.StartInstallationTime = null;
                    install.IsdistributeLeaflets = "否";
                }

                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return isBool;
        }

        /// <summary>
        /// 添加派单车辆
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        public async Task<bool> AddCarDispatchAsync(ApiInstallFormFilters api)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == api.UserId);

                CKSIMInfoEntity entity = new();
                entity.Init();
                entity.InstallID = api.InstallId;
                entity.CarNum = api.CarNumStr;
                entity.EquipmentID = api.EquipmentIdStr;
                entity.SimNumber = api.SimNumber;
                entity.ContractNo = api.ContractNo;
                entity.CertificateNo = api.CertificateNo;
                entity.XMPerson = api.XmPerson;             
                entity.installLevelRegion = api.InstallLevelRegion;
                entity.installLevel = api.InstallLevel;
                entity.installTime = Convert.ToDateTime(api.InstallTime);
                entity.VehicleUserPhone = api.VehicleUserPhone;
                entity.InstallAddress = api.InstallAddress;
                entity.JSYNComplete = "未结单";
                entity.JFSFWCAZ = "未完成";
                entity.XTYNDistributeLeaflets = "是";
                entity.YNPlatform = "否";
                entity.XTYNExamine = "未审核";
                entity.CkCompleteTime = DateTime.Now;
                entity.XTDistributeLeafletsTime = DateTime.Now;

                //拼接技服名称
                if (!string.IsNullOrEmpty(api.WorkManOne))
                {
                    entity.TechnicalService += api.WorkManOne + ",";
                }
                if (!string.IsNullOrEmpty(api.WorkManTwo))
                {
                    entity.TechnicalService += api.WorkManTwo + ",";
                }
                if (!string.IsNullOrEmpty(entity.TechnicalService)) //不为空说明存在技服的名称需要去除最后拼接的逗号
                {
                    entity.TechnicalService = entity.TechnicalService.Substring(0, entity.TechnicalService.LastIndexOf(","));
                }

                if (user != null)
                {
                    entity.PdCoordinate = user.RealName;
                    entity.Creator = user.RealName;
                }
                //数据来源：PC端
                entity.DataSource = DataSourceType.DingTalk;
                _context.CKSIMInfo.Add(entity);

                //更新安装单仓库备货状态跟数量是否异常状态
                var install = await _context.Install.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == entity.InstallID);
                var parts = await _context.parts.Where(u => !u.IsDeleted && u.InstallID == entity.InstallID && u.PartsType == "设备").ToListAsync();
                var cKSIMInfo = await _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == entity.InstallID).ToListAsync();
                int parts_partsnum = 0;//仓库需要备货设备数量

                install.StartInstallationTime = entity.installTime;
                install.IsdistributeLeaflets = "是";

                if (parts.Count > 0)
                {
                    parts_partsnum = parts.Sum(x => Convert.ToInt32(x.PartsNum))-1; //减1是因为正在进行派车的数据还没存储到车辆表中

                    if (parts_partsnum < cKSIMInfo.Count || parts_partsnum == cKSIMInfo.Count)
                    {
                        install.IsStock = "已备齐";
                    }

                    //计算安装数量是否异常
                    install.NumberYNAbnormal = cKSIMInfo.Count > parts_partsnum ? "数量异常" : "数量正常";
                }

                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return isBool;
        }

        /// <summary>
        /// 编辑派单车辆
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        public async Task<bool> EditCarDispatchAsync(ApiInstallFormFilters api)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == api.UserId);
                var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(x=>x.Id == api.Id);

                if (entity != null)
                {
                    entity.CarNum = api.CarNumStr;
                    entity.EquipmentID = api.EquipmentIdStr;
                    entity.SimNumber = api.SimNumber;
                    entity.ContractNo = api.ContractNo;
                    entity.CertificateNo = api.CertificateNo;
                    entity.XMPerson = api.XmPerson;
                    entity.installLevelRegion = api.InstallLevelRegion;
                    entity.installLevel = api.InstallLevel;
                    entity.installTime = Convert.ToDateTime(api.InstallTime);
                    entity.VehicleUserPhone = api.VehicleUserPhone;
                    entity.InstallAddress = api.InstallAddress;
                    entity.JSYNComplete = "未结单";
                    entity.JFSFWCAZ = "未完成";
                    entity.XTYNDistributeLeaflets = "是";
                    entity.YNPlatform = "否";
                    entity.XTYNExamine = "未审核";
                    entity.CkCompleteTime = DateTime.Now;
                    entity.XTDistributeLeafletsTime = DateTime.Now;
                    entity.UpdateTime = DateTime.Now;

                    //拼接技服名称
                    entity.TechnicalService = "";
                    if (!string.IsNullOrEmpty(api.WorkManOne))
                    {
                        entity.TechnicalService += api.WorkManOne + ",";
                    }
                    if (!string.IsNullOrEmpty(api.WorkManTwo))
                    {
                        entity.TechnicalService += api.WorkManTwo + ",";
                    }
                    if (!string.IsNullOrEmpty(entity.TechnicalService)) //不为空说明存在技服的名称需要去除最后拼接的逗号
                    {
                        entity.TechnicalService = entity.TechnicalService.Substring(0, entity.TechnicalService.LastIndexOf(","));
                    }

                    if (user != null)
                    {
                        entity.PdCoordinate = user.RealName;
                        entity.Updater = user.RealName;
                    }

                    var install = await _context.Install.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == entity.InstallID);
                    if (install != null)
                    {
                        install.StartInstallationTime = entity.installTime;
                    }
                }
                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return isBool;
        }

        /// <summary>
        /// 审核车辆
        /// </summary>
        /// <param name="api">api参数集</param>
        /// <returns></returns>
        public async Task<bool> CarToExamineAsync(ApiInstallFormFilters api)
        {
            var boolFlag = false;

            //获取操作人名称
            string userName = "";
            var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == api.UserId);
            if (users != null)
            {
                userName = users.RealName;
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == api.Id);
                    if (null != entity)
                    {
                        entity.UsedCar = api.UsedCarStr;
                        entity.CarNum = api.CarNumStr;
                        entity.FrameNumber = api.FrameNumBerStr;
                        entity.SimNumber = api.SimNumber;
                        entity.EquipmentID = api.EquipmentIdStr;
                        entity.CarInfoISComplete = api.CarInfoiscompleteStr == "是";//车辆资料是否齐全
                        entity.ZLSFBQ = api.ZlsfbqStr == "是";//货运资料是否齐全
                        entity.OwnerPhone = api.OwnerPhoneStr;//车主实名认证电话
                        entity.ShCompleteTime = DateTime.Now;
                        entity.UpdateTime = DateTime.Now;
                        entity.XTYNExamine = "已审核";
                        entity.ShCoordinate = userName;
                        entity.Updater = userName;

                        var installdata = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == entity.InstallID);
                        if (installdata != null)
                        {
                            if (installdata.ShStartTime == null)
                            {
                                installdata.ShStartTime = entity.ShCompleteTime;
                            }

                            if (api.IsAddBasicInformationStr == "是")
                            {
                                //本来只有安装单进入基础资料表
                                //现在是移装、平移、安装、对接+新安装、对接都进基础资料表
                                //网约车=》1.如果基础资料存在该车牌号数据则更新车载号跟安装时间字段，不存在则添加数据
                                //         2.存在基础资料的情况下同时存在新装挂账数据，则更新新装挂账数据，不存在新装挂账数据，则新增一条新装挂账数据
                                var queryBasicInformation = _context.BasicInformation.FirstOrDefault(x => !x.IsDeleted && x.CarNum == api.CarNumStr);
                                if (queryBasicInformation != null && installdata.CostomerType == "网约车")
                                {
                                    UpdateBasicInformation(queryBasicInformation, installdata, entity);

                                    var queryInstallAccount = _context.InstallAccount.FirstOrDefault(x => x.CarNum == api.CarNumStr);
                                    if (queryInstallAccount == null)
                                    {
                                        await AddInstallAccount(installdata, queryBasicInformation);
                                    }
                                    else
                                    {
                                        UpdateInstallAccount(queryInstallAccount, queryBasicInformation);
                                    }
                                }
                                else
                                {
                                    await AddDateToBasicInformation(userName, installdata, entity);
                                }
                            }
                        }
                    }
                    boolFlag = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    log.Error("协调审核：" + e.Message);
                    transaction.Rollback();
                    return boolFlag;
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 更新基础资料数据
        /// </summary>
        /// <param name="basicInformation">基础资料</param>
        /// <param name="entity">安装单表</param>
        /// <param name="cKSIMInfo">sim卡表</param>
        public void UpdateBasicInformation(BasicInformationEntity basicInformation, InstallEntity entity, CKSIMInfoEntity cKSIMInfo)
        {
            basicInformation.InstallId = entity.Id;
            basicInformation.CKSIMInfoId = cKSIMInfo.Id;
            basicInformation.TerminalID = cKSIMInfo.EquipmentID;
            basicInformation.InstallDate = cKSIMInfo.installTime;
            basicInformation.Updater = cKSIMInfo.Creator;
            basicInformation.UpdateTime = DateTime.Now;
            _context.BasicInformation.UpdateRange(basicInformation);
        }

        /// <summary>
        /// 更新新装挂账数据
        /// </summary>
        /// <param name="installAccount">新装挂账数据</param>
        /// <param name="basicInformation">基础资料</param>
        public void UpdateInstallAccount(InstallAccountEntity installAccount, BasicInformationEntity basicInformation)
        {
            installAccount.InstallId = basicInformation.InstallId;
            installAccount.TerminalID = basicInformation.TerminalID;
            installAccount.InstallDate = basicInformation.InstallDate;
            installAccount.Updater = basicInformation.Updater;
            installAccount.UpdateTime = DateTime.Now;
            _context.InstallAccount.UpdateRange(installAccount);
        }

        /// <summary>
        /// 添加新装挂账数据
        /// </summary>
        /// <param name="entity">安装单数据</param>
        /// <param name="basicInformation">基础资料数据</param>
        public async Task AddInstallAccount(InstallEntity entity, BasicInformationEntity basicInformation)
        {
            string belongingBusiness = null;//所属业务员
            string belongingBusinessid = null;//所属业务员ID

            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == entity.Bussiness); //获取业务负责人在用户表中的实体数据

            //客户单位在客户档案中若存在且安装单为行业车，则获取此条数据的第所属业务员
            if (entity.CarType == "行业车")
            {
                var customerInfo = await _context.CustomerArchives.FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerUnit == entity.Costomerunit);
                if (null != customerInfo)
                {
                    belongingBusinessid = customerInfo.BelongingBusinessId;
                    belongingBusiness = customerInfo.BelongingBusiness;
                }
            }
            else //若不存在，则第一签约人为安装任务中业务负责人、第一签约时间为此任务中安装日期
            {
                belongingBusiness = entity.Bussiness;
                if (userEntity != null)
                {
                    belongingBusinessid = userEntity.Id;
                }
            }

            InstallAccountEntity ibaEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime =DateTime.Now,
                Creator = entity.Creator,
                IsDeleted = false,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                CostomerUnit = basicInformation.CostomerUnit,
                MotorCade = basicInformation.MotorCade,
                CarNum = basicInformation.CarNum,
                CarNum_query = basicInformation.CarNum_query,
                SelfMadeNumber = basicInformation.SelfMadeNumber,
                TerminalID = basicInformation.TerminalID,
                EquipmentName = basicInformation.EquipmentName,
                DepartmentId = basicInformation.DepartmentId,
                DepartmentName = basicInformation.DepartmentName,
                BusinessId = basicInformation.BusinessId,
                Business = basicInformation.Business,
                EntryBusinessId = basicInformation.EntryBusinessId,
                EntryBusiness = basicInformation.EntryBusiness,
                FirstSignerId = basicInformation.FirstSignerId,
                FirstSigner = basicInformation.FirstSigner,
                FirstSigningTime = basicInformation.FirstSigningTime,
                InstallDate = basicInformation.InstallDate,
                PaymentMode = basicInformation.PaymentMode,
                InstallFee = basicInformation.InstallFee,
                ServiceFee = basicInformation.ServiceFee,
                ReceivableAmount = basicInformation.InstallFee,
                MarketFee = basicInformation.MarketFee,
                NotReceivedAmount = basicInformation.InstallFee,
                Remarks = basicInformation.Creator + "审核安装单后并同步信息到基础资料，并挂账了； " + basicInformation.Remarks,
                BelongingBusinessId = belongingBusinessid,
                BelongingBusiness = belongingBusiness,
                DataSource = basicInformation.DataSource,
            };
            _context.InstallAccount.Add(ibaEntity);
        }

        /// <summary>
        /// 审核--将数据添加到基础资料表
        /// </summary>
        /// <returns></returns>
        public async Task AddDateToBasicInformation(string username, InstallEntity entity, CKSIMInfoEntity CKSIMInfo)
        {
            BasicInformationEntity basicInformationEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                IsDeleted = false,
                Creator = username,
                InstallId = entity.Id,
                CKSIMInfoId = CKSIMInfo.Id,
                CarNum = CKSIMInfo.CarNum,
                CarNum_query = CKSIMInfo.CarNum == null ? "" : Regex.Replace(CKSIMInfo.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                SecondCarNum = CKSIMInfo.SecondCarNum,
                SelfMadeNumber = CKSIMInfo.SelfNumbering,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = entity.Costomerunit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                CostomerType = entity.CostomerType,
                SimID = CKSIMInfo.SimNumber,
                TerminalID = CKSIMInfo.EquipmentID,
                FrameNumber = CKSIMInfo.FrameNumber,
                MotorCade = entity.SubjectionMotorcade,
                EquipmentName = CKSIMInfo.CKSimEquipment,
                PlatformType = entity.PlatformName,
                ThisTimePayDate = null,
                LastPayDate = null,
                UseState = "在网",
                UseStateDate = null,
                ContactMode = null,
                MarketFee = null,
                IsRead = false,
                InstallationMode = entity.InstallationMode,//安装模式
                ServiceFee = entity.ServiceFee,//服务费
                ServiceFeeUnit = entity.ServiceFeeUnit,//服务费单位
                PaymentMode = entity.PaymentMode,//缴费方式
                InstallFee = entity.InstallFee,//安装费
                CarType = entity.CarType,
                IsOnAccount = true,//是否挂账
                DataSource = entity.DataSource,//数据来源取跟安装单一样的路径
            };

            if (basicInformationEntity.InstallationMode == "移装")
            {
                basicInformationEntity.IsOnAccount = false;
            }

            //补充基础资料数据，避免放在同一个方法下导致代码量庞大
            var queryBasicInformationEntity = await SupplementBasicInformation(basicInformationEntity, entity, CKSIMInfo);

            _context.BasicInformation.Add(queryBasicInformationEntity);

            if (queryBasicInformationEntity.IsOnAccount)//安装模式为移装的不需要挂新装账
            {
                await AddInstallAccount(entity, queryBasicInformationEntity);
            }
        }

        /// <summary>
        /// 补充基础资料数据
        /// </summary>
        /// <param name="entity">需要补充数据的基础资料</param>
        /// <param name="installEntity">安装单数据</param>
        /// <param name="CKSIMInfo">车辆表数据</param>
        /// <returns></returns>
        public async Task<BasicInformationEntity> SupplementBasicInformation(BasicInformationEntity entity, InstallEntity installEntity, CKSIMInfoEntity CKSIMInfo)
        {
            var basicInformationEntity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.CostomerUnit == installEntity.Costomerunit);

            string firstSignerId = null; //第一签约人ID
            string firstSigner = null; //第一签约人姓名
            DateTime? firstSigningTime = null; //第一签约时间
            string departmentId = null; //部门ID
            string departmentName = null; //部门名称
            string businessId = null; //业务负责人ID
            string business = installEntity.Bussiness; //业务负责人姓名
            string belongingBusiness = null;//所属业务员
            string belongingBusinessid = null;//所属业务员ID

            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == installEntity.Bussiness); //获取业务负责人在用户表中的实体数据
            if (null != userEntity)
            {
                businessId = userEntity.Id;
                departmentId = userEntity.DepartmentId;
            }

            //客户单位在客户档案中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间、所属业务员
            if (installEntity.CarType == "行业车")
            {
                var customerInfo = await _context.CustomerArchives.FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerUnit == installEntity.Costomerunit);
                if (null != customerInfo)
                {
                    firstSignerId = customerInfo.FirstSignerId;
                    firstSigner = customerInfo.FirstSigner;
                    firstSigningTime = customerInfo.FirstSigningTime;
                    belongingBusinessid = customerInfo.BelongingBusinessId;
                    belongingBusiness = customerInfo.BelongingBusiness;
                }
            }
            else //若不存在，则第一签约人为安装任务中业务负责人、第一签约时间为此任务中安装日期
            {
                firstSignerId = businessId;
                firstSigner = installEntity.Bussiness;
                firstSigningTime = installEntity.PlannedInstallationTime;
                belongingBusiness = installEntity.Bussiness;
                belongingBusinessid = businessId;
            }

            if (!string.IsNullOrEmpty(departmentId))
            {
                var departmentsEntity = await _context.Departments.FirstOrDefaultAsync(x => x.Id == departmentId);
                if (null != departmentsEntity)
                    departmentName = departmentsEntity.Name;
            }

            DateTime? installTime = CKSIMInfo.installTime;

            // 如果安装时间为空且不需要技服现场安装，将协调审核时间赋予安装时间，协调审核时间为空时将计划安装时间赋给安装时间（针对新增跟编辑操作符合三个特定条件的数据）
            if (CKSIMInfo.installTime == null && installEntity.YNTechnologyScene == false && CKSIMInfo.ShCompleteTime != null)
            {
                installTime = Convert.ToDateTime(Convert.ToDateTime(CKSIMInfo.ShCompleteTime).ToString("yyyy-MM-dd"));
            }
            else if (CKSIMInfo.installTime == null && CKSIMInfo.ShCompleteTime == null)
            {
                installTime = installEntity.PlannedInstallationTime;
            }

            entity.InstallDate = installTime;
            entity.DepartmentId = departmentId;
            entity.DepartmentName = departmentName;
            entity.BusinessId = businessId;
            entity.Business = business;
            entity.EntryBusinessId = businessId;
            entity.EntryBusiness = business;
            entity.FirstSignerId = firstSignerId;
            entity.FirstSigner = firstSigner;
            entity.FirstSigningTime = firstSigningTime;
            entity.NextTimePayDate = installTime;
            entity.BelongingBusinessId = belongingBusinessid;
            entity.BelongingBusiness = belongingBusiness;

            return entity;
        }

        /// <summary>
        /// 查询是否存在基础资料
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="equipmentId">设备id</param>
        /// <returns></returns>
        public async Task<bool> IsRepeatBasicInformationAsync(string carNum, string equipmentId)
        {
            var query = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.CarNum == carNum && x.TerminalID == equipmentId);

            if(query == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 查询车辆派单信息
        /// </summary>
        /// <param name="id">车辆表id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetCarDispatchDataAsync(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            var queryCKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(x => x.Id == id);

            if(queryCKSIMInfo != null)
            {
                appInstallManageDto.CarNum = queryCKSIMInfo.CarNum;
                appInstallManageDto.EquipmentIdStr = queryCKSIMInfo.EquipmentID;
                appInstallManageDto.SimNumber = queryCKSIMInfo.SimNumber;
                appInstallManageDto.ContractNo = queryCKSIMInfo.ContractNo;
                appInstallManageDto.CertificateNo = queryCKSIMInfo.CertificateNo;
                appInstallManageDto.XMPerson = queryCKSIMInfo.XMPerson;
                appInstallManageDto.InstallLevelRegion = queryCKSIMInfo.installLevelRegion;
                appInstallManageDto.InstallLevel = queryCKSIMInfo.installLevel;
                appInstallManageDto.InstallTimeStr = queryCKSIMInfo.installTime?.ToString("yyyy-MM-dd");
                appInstallManageDto.VehicleUserPhone = queryCKSIMInfo.VehicleUserPhone;
                appInstallManageDto.InstallAddress = queryCKSIMInfo.InstallAddress;
                appInstallManageDto.JSYNComplete = queryCKSIMInfo.JSYNComplete;
                appInstallManageDto.JFSFWCAZ = queryCKSIMInfo.JFSFWCAZ;
                appInstallManageDto.XTYNExamine = queryCKSIMInfo.XTYNExamine;
                appInstallManageDto.UsedCarStr = queryCKSIMInfo.UsedCar;
                appInstallManageDto.CarInfoiscompleteStr = queryCKSIMInfo.CarInfoISComplete ? "是" : "否";
                appInstallManageDto.ZlsfbqStr = queryCKSIMInfo.ZLSFBQ ? "是" : "否";
                appInstallManageDto.OwnerPhoneStr = queryCKSIMInfo.OwnerPhone;
                appInstallManageDto.FrameNumBerStr = queryCKSIMInfo.FrameNumber;
                appInstallManageDto.EquipmentModel = queryCKSIMInfo.EquipmentModel;
                appInstallManageDto.OilNeedle = queryCKSIMInfo.OilNeedle;
                appInstallManageDto.InstallersPeople = queryCKSIMInfo.InstallersPeople;
                appInstallManageDto.AbnormalRegister = queryCKSIMInfo.AbnormalRegister;
                appInstallManageDto.JFRemarks = queryCKSIMInfo.JFRemarks;
                appInstallManageDto.UncollectedReason = queryCKSIMInfo.UncollectedReason;
                appInstallManageDto.AmountCollectedStr = Math.Round(Convert.ToDecimal(queryCKSIMInfo.AmountCollected), 2).ToString();
                appInstallManageDto.CollectionOrNot = queryCKSIMInfo.CollectionOrNot;
                appInstallManageDto.EquipmentShowStr = GetEquipmentMessage(queryCKSIMInfo.CKSimEquipment,queryCKSIMInfo.CKSimEquipmentNumber);
                appInstallManageDto.RoutineFittingsShowStr = GetEquipmentMessage(queryCKSIMInfo.RegularAccessories, queryCKSIMInfo.RegularAccessoriesNumber);
                appInstallManageDto.CameraFittingsShowStr = GetEquipmentMessage(queryCKSIMInfo.CameraAccessories, queryCKSIMInfo.CameraAccessoriesNumber);
                appInstallManageDto.StorageFittingsShowStr = GetEquipmentMessage(queryCKSIMInfo.StorageAccessories, queryCKSIMInfo.StorageAccessoriesNumber);

                var install = await _context.Install.FirstOrDefaultAsync(x => x.Id == queryCKSIMInfo.InstallID);
                if(install != null)
                {
                    appInstallManageDto.CustomerPayment = install.CustomerPayment;
                }

                if (!string.IsNullOrEmpty(queryCKSIMInfo.TechnicalService))//先判断有没有其他技服
                {
                    if(queryCKSIMInfo.TechnicalService.IndexOf(",") != -1) // 存在逗号则为存在两个技服，这时候要根据逗号切割成数组，得到两个技福名称
                    {
                       var technicalServiceArray = queryCKSIMInfo.TechnicalService.Split(",");

                        appInstallManageDto.WorkMan = technicalServiceArray[0];
                        appInstallManageDto.WorkMan2 = technicalServiceArray[1];
                    }
                    else// 不存在逗号则为只有一个技服，这时候直接赋值就行
                    {
                        appInstallManageDto.WorkMan = queryCKSIMInfo.TechnicalService;
                    }
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 返回设备信息
        /// </summary>
        /// <param name="equipmentNameStr">设备名称拼接字符串</param>
        /// <param name="equipmentNumStr">设备数量拼接字符串</param>
        /// <returns></returns>
        public static string GetEquipmentMessage(string equipmentNameStr ,string equipmentNumStr)
        {
            string equipment = "";

            //这里判断设备名称跟设备数量要同时不为空并且两个的集合长度要相同，是防止脏数据导致系统出现bug
            //合理的数据存在设备名称就应该存在设备数量，同理存在设备数量就应该存在设备名称并且是一个设备名称要对应一个设备数量
            if (equipmentNameStr.IsNotBlank() && equipmentNumStr.IsNotBlank())
            {
                var equipmentNameArray = equipmentNameStr.Split(",");
                var equipmentNumArray = equipmentNumStr.Split(",");
                if (equipmentNameArray.Length == equipmentNumArray.Length)
                {
                    for (var i = 0; i < equipmentNameArray.Length; i++)
                    {
                         equipment += equipmentNameArray[i] + "*" + equipmentNumArray[i]+",";
                    }

                    equipment = equipment.Substring(0, equipment.LastIndexOf(","));
                }
            }

            return equipment;
        }


        /// <summary>
        /// 获取当天维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayMaintenanceNoDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.CreateDateTime >= theDay && x.IsMaintain == "未安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取历史维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryMaintenanceNoDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.CreateDateTime < theDay && x.IsMaintain == "未安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取当天维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetTheDayMaintenanceFinishDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.DetailsDate >= theDay && x.IsMaintain == "已安排").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取历史维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetHistoryMaintenanceFinishDispatchCountAsync()
        {
            var theDay = DateTime.Now.Date;

            //DetailsDate要判断为空是因为在2023-07-15号之前没有派单时间的字段，所以以前的时间都为空
            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && (x.DetailsDate == null || x.DetailsDate < theDay) && x.IsMaintain == "已安排" && x.IsOver != "异常").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取维护单异常的数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetMaintenanceAbnormalCountAsync()
        {
            var queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && x.IsOver == "异常").ToListAsync();

            return queryMaintainDataList.Count;
        }

        /// <summary>
        /// 获取维护单的集合
        /// </summary>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="TimeScope">时间状态</param>
        /// <param name="dispatchScope">派单状态</param>
        /// <param name="page">当前页数</param>
        /// <param name="rows">每页显示数量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppInstallManageDto>> GetMaintenanceListAsync(string searchValue, string TimeScope, string dispatchScope, int page, int rows)
        {
            var date = DateTime.Now.Date;

            var query = _context.MaintainData.Where(x => !x.IsDeleted);
            if (dispatchScope == "未安排") //未安排的按照下单时间查找
            {
                if (TimeScope == "当天")
                {
                    query = query.Where(x => x.CreateDateTime >= date && x.IsMaintain == dispatchScope);
                }
                else
                {
                    query = query.Where(x => x.CreateDateTime < date && x.IsMaintain == dispatchScope);
                }
            }
            else if(dispatchScope == "已安排")//已安排的按照派单时间查找,并且去除异常的单数据
            {
                if (TimeScope == "当天")
                {
                    query = query.Where(x => x.DetailsDate >= date && x.IsMaintain == dispatchScope);
                }
                else
                {
                    //DetailsDate要判断为空是因为在2023-07-18号之前没有派单时间的字段，所以以前的时间都为空
                    query = query.Where(x =>( x.DetailsDate == null || x.DetailsDate < date ) && x.IsMaintain == dispatchScope && x.IsOver != "异常");
                }
            }
            else if(dispatchScope == "异常")
            {
                query = query.Where(x =>x.IsOver == "异常");
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Creator.Contains(searchValue) || x.CostomerName.Contains(searchValue) || x.CarNum.Contains(searchValue));
            }

            query = query.OrderByDescending(x => x.CreateDateTime);

            var skip = Math.Max((page - 1) * rows, 0);

            var queryList = await query.Select(item => new AppInstallManageDto
            {
                Id = item.Id,
                CostomerUnit = item.CostomerName,
                CarNum = item.CarNum,
                Area = item.Area,
                CreateDateTimeString = item.CreateDateTime.ToString("yyyy-MM-dd"),
                MaintainDateStr = item.MaintainDate == null ? "" : item.MaintainDate.Value.ToString("yyyy-MM-dd"),
                DetailsDateStr = item.DetailsDate == null ? "" : item.DetailsDate.Value.ToString("yyyy-MM-dd"),
                DetailsName = item.DetailsName,
                Creator = item.Creator,
                AbnormalType = item.AbnormalType,
                WorkMan = item.WorkMan,
                WorkMan2 = item.WorkMan1,
                DutyMan = item.DutyMan ?? "空",
                IsOver = item.IsOver
            }).Skip(skip).Take(rows).ToListAsync();

            if(dispatchScope != "未安排")
            {
                foreach (var item in queryList)
                {
                    //拼接责任人跟技服名称，只拼接非空名称
                    if (!string.IsNullOrEmpty(item.WorkMan))
                    {
                        item.DutyMan += "," + item.WorkMan;
                    }

                    if (!string.IsNullOrEmpty(item.WorkMan2))
                    {
                        item.DutyMan += "," + item.WorkMan2;
                    }
                }
            }

            return new PagedResult<AppInstallManageDto>
            {
                rows = queryList,
                records = query.Count(),
                page = page,
                pagesize = rows,
            };
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserDto>> GetWorkManListAsync()
        {
            List<UserDto> userDtoList = new();

            var queryList =await _context.Users.Where(item => !item.IsDeleted && (item.PostName == "技服组长" || item.PostName == "技服专员")).ToListAsync();

            foreach(var item in queryList)
            {
                UserDto userDto = new();
                userDto.Id = item.Id;
                userDto.RealName = item.RealName;

                userDtoList.Add(userDto);
            }

            return userDtoList;
        }


        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMaintenanceFromDetailsAsync(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (queryMaintainData != null)
                {
                    appInstallManageDto.CarNum = queryMaintainData.CarNum;
                    appInstallManageDto.CostomerName = queryMaintainData.CostomerName;
                    appInstallManageDto.CarNumber = queryMaintainData.CarNumber;
                    appInstallManageDto.MotorCadeName = queryMaintainData.MotorCadeName;
                    appInstallManageDto.MotorCadeTel = queryMaintainData.MotorCadeTel;
                    appInstallManageDto.ThisContact = queryMaintainData.ThisContact;
                    appInstallManageDto.ThisContactName = queryMaintainData.ThisContactName;
                    appInstallManageDto.ThisDriverTel = queryMaintainData.thisDriverTel;
                    appInstallManageDto.Bussiness = queryMaintainData.Bussiness;
                    appInstallManageDto.AbnormalType = queryMaintainData.AbnormalType;
                    appInstallManageDto.AbnormalTimeStr = queryMaintainData.AbnormalTime?.ToString("yyyy-MM-dd");
                    appInstallManageDto.AbnormalDate = queryMaintainData.AbnormalDate;
                    appInstallManageDto.IsMaintain = queryMaintainData.IsMaintain;
                    appInstallManageDto.DutyMan = queryMaintainData.DutyMan;
                    appInstallManageDto.WorkMan = queryMaintainData.WorkMan;
                    appInstallManageDto.WorkMan2 = queryMaintainData.WorkMan1;
                    appInstallManageDto.IsOver = queryMaintainData.IsOver;
                    appInstallManageDto.Remarks = queryMaintainData.Remarks;
                    appInstallManageDto.CostomerLevel = queryMaintainData.CostomerLevel;
                    appInstallManageDto.CostomerType = queryMaintainData.CostomerType;
                    appInstallManageDto.Area = queryMaintainData.Area;
                    appInstallManageDto.Maintainlevel = queryMaintainData.Maintainlevel;
                    appInstallManageDto.MaintainDateStr = queryMaintainData.MaintainDate?.ToString("yyyy-MM-dd");
                    appInstallManageDto.SBType = queryMaintainData.SBType;
                    appInstallManageDto.SBLX = queryMaintainData.SBLX;
                    appInstallManageDto.Recorder = queryMaintainData.Recorder;
                    appInstallManageDto.RecorderTimeStr = queryMaintainData.RecorderTime;
                    appInstallManageDto.TroubleMess = queryMaintainData.troubleMess;
                    appInstallManageDto.MaintainMatter = queryMaintainData.MaintainMatter;
                    appInstallManageDto.ThisMaintainMess = queryMaintainData.ThisMaintainMess;
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 返回异常单详情
        /// </summary>
        /// <param name="id">维护id</param>
        /// <returns></returns>
        public async Task<AppInstallManageDto> GetMainTainAbnormalDetailsAsync(string id)
        {
            AppInstallManageDto appInstallManageDto = new();

            if (!string.IsNullOrEmpty(id))
            {
                var queryMaintainData =await _context.AbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.MaintainDataID == id);
                if (queryMaintainData != null)
                {
                    appInstallManageDto.CarNum = queryMaintainData.CarNum;
                    appInstallManageDto.FaultType = queryMaintainData.FaultType;
                    appInstallManageDto.AbnormalType = queryMaintainData.AbnormalType;
                    appInstallManageDto.AbnormalSituation = queryMaintainData.AbnormalSituation;
                    appInstallManageDto.NexTimeOfAppointmentStr = queryMaintainData.NexTimeOfAppointment?.ToString("yyyy-MM-dd");
                    appInstallManageDto.TechnicalProposal = queryMaintainData.TechnicalProposal;
                }
            }

            return appInstallManageDto;
        }

        /// <summary>
        /// 维护单派单
        /// </summary>
        /// <param name="api">api参数</param>
        /// <returns></returns>
        public async Task<bool> MainTainFormDispatchAsync(ApiInstallFormFilters api)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var query = await _context.MaintainData.FirstOrDefaultAsync(x => x.Id == api.Id);
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == api.UserId);

                query.ThisContact = api.ThisContact;
                query.ThisContactName = api.ThisContactName;
                query.thisDriverTel = api.ThisDriverTel;
                query.AbnormalType = api.AbnormalType;
                query.troubleMess = api.TroubleMess;
                query.MaintainMatter = api.MaintainMatter;
                query.IsMaintain = "已安排";
                query.Area = api.Area;
                query.MaintainDate = Convert.ToDateTime(api.MaintainDate);
                query.Maintainlevel = api.Maintainlevel;
                query.DutyMan = api.DutyMan;
                query.WorkMan = api.WorkManOne;
                query.WorkMan1 = api.WorkManTwo;
                query.Remarks = api.Remarks;
                query.UpdateTime = DateTime.Now;
                query.DetailsDate = DateTime.Now;
                query.IsOver = "未完成";
                if (user != null)
                {
                    query.Updater = user.RealName;
                    query.DetailsName = user.RealName;
                }
                //本次跟进情况，累加到【维护跟进情况】字段
                if (!string.IsNullOrEmpty(api.ThisMaintainMess) && user != null)
                {
                    query.ThisMaintainMess = api.ThisMaintainMess;
                    query.maintainMess = query.maintainMess + DateTime.Now.ToString("yyyy-MM-dd") + "  |  " + api.ThisMaintainMess + "  |  " + user.RealName + "\r\n";//维护跟进情况
                }

                //更新油检异常数据
                var oilabnormalentity = _context.OilAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == query.CarAbnormal_ID);
                if (null != oilabnormalentity)
                {
                    oilabnormalentity.MaintainCarefulMatter = query.MaintainMatter;//维护注意事项
                    oilabnormalentity.Area = query.Area;//维护区域
                    oilabnormalentity.Maintainlevel = query.Maintainlevel;//维护级别
                    oilabnormalentity.PersonLiable = query.DutyMan;//责任人
                    oilabnormalentity.JFOne = query.WorkMan;//技服1
                    oilabnormalentity.JFTwo = query.WorkMan1;//技服2
                    oilabnormalentity.MaintainDate = query.MaintainDate;
                    oilabnormalentity.IsMaintain = "已安排";
                }

                //更新异常车辆数据
                var carAbnormalentity = _context.CarAbnormal.FirstOrDefault(x => !x.IsDeleted && x.Id == query.CarAbnormal_ID);
                if (null != carAbnormalentity)
                {
                    carAbnormalentity.IsFollow = "是";
                    carAbnormalentity.IsMaintain = "已安排";
                    carAbnormalentity.CommunicationSituation = query.ThisMaintainMess;
                    carAbnormalentity.MaintainCarefulMatter = query.MaintainMatter;
                    carAbnormalentity.Area = query.Area;
                    carAbnormalentity.Maintainlevel = query.Maintainlevel;
                    carAbnormalentity.PersonLiable = query.DutyMan;
                    carAbnormalentity.JFOne = query.WorkMan;
                    carAbnormalentity.JFTwo = query.WorkMan1;
                    carAbnormalentity.FollowUp = query.maintainMess;//维护跟进情况
                    carAbnormalentity.Remarks = query.Remarks;

                    //此维护处理进行更新时，同时更新历史巡检数据表
                    var entity_HistoryXJData = _context.HistoryXJData.FirstOrDefault(u => !u.IsDeleted && u.CarAbnormal_ID == query.CarAbnormal_ID);
                    if (null != entity_HistoryXJData)
                    {
                        entity_HistoryXJData.AbnormalDate = query.AbnormalDate;
                        entity_HistoryXJData.AbnormalTime = query.AbnormalTime.ToString();
                        entity_HistoryXJData.troubleMess = query.troubleMess;
                        entity_HistoryXJData.XJAreaName = query.Area;
                        entity_HistoryXJData.XJMan = query.DutyMan;
                    }
                }

                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return isBool;
        }

       
    }
}
