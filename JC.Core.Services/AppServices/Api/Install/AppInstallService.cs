using JC.Core.Data;
using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Install;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Install
{
    public class AppInstallService : IAppInstallService
    {
        private readonly IInstallService _InstallService;
        private readonly MySQLContext _context;

        public AppInstallService(IInstallService InstallService, MySQLContext context)
        {
            _InstallService = InstallService;
            _context = context;
        }

        /// <summary>
        /// 获取当前小组安装任务数
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        public async Task<string> GetGroupInstallCountAsync(string querytime, string groupmembers)
        {
            int isCompleteRecords = 0; //已完成记录
            int noIsCompleteRecords = 0; //未完成记录
            int overNoIsCompleteRecords = 0; //计划安装时间1月后未完成安装
            int total = 0; //车辆数合计

            string[] businessArray = groupmembers.Split(',');
            PagedResult<InstallEntity> pagedResult = new PagedResult<InstallEntity>();

            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
                var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

                total = (from i in installList
                         join c in cksimInfoList on i.Id equals c.InstallID
                         where businessArray.Contains(i.Bussiness) && Convert.ToDateTime(i.PlannedInstallationTime) >= startDate && Convert.ToDateTime(i.PlannedInstallationTime) <= endDate
                         select new
                         {
                             c.Id
                         }).Count();

                installList = installList.Where(x => businessArray.Contains(x.Bussiness)).ToList();

                isCompleteRecords = installList.Where(x => x.Iscomplete == "是" && Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).Count();
                noIsCompleteRecords = installList.Where(x => x.Iscomplete != "是" && Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).Count();

                overNoIsCompleteRecords = installList.Where(x => x.Iscomplete != "是" && Convert.ToDateTime(x.PlannedInstallationTime).AddMonths(1) < DateTime.Now).Count();
            }

            return noIsCompleteRecords + "," + overNoIsCompleteRecords + "," + isCompleteRecords + "," + total;
        }

        /// <summary>
        /// 获取当前小组业务员及安装车辆数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallGroupInfoApi>> PostGroupInstallInfoListAsync(string querytime, string groupMembers, int pageIndex, int pageSize)
        {
            PagedResult<InstallGroupInfoApi> pagedResult = new PagedResult<InstallGroupInfoApi>();
            List<InstallGroupInfoApi> installGroupInfoApiList = new List<InstallGroupInfoApi>();

            string[] businessArray = groupMembers.Split(',');
            Dictionary<string, int> businessext = new Dictionary<string, int>();
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                string[] businessArrayExt = new string[businessArray.Length];
                for (int j = 0; j < businessArray.Length; j++)
                {
                    var tempArr = businessArray[j].Split('|');
                    businessArrayExt[j] = tempArr[0];
                    businessext.Add(tempArr[0], Convert.ToInt32(tempArr[1]));
                }

                var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
                var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

                var cksimInfoExtList = (from i in installList
                                        join c in cksimInfoList on i.Id equals c.InstallID
                                        where businessArrayExt.Contains(i.Bussiness) && Convert.ToDateTime(i.PlannedInstallationTime) >= startDate && Convert.ToDateTime(i.PlannedInstallationTime) <= endDate
                                        select new
                                        {
                                            i.Bussiness,
                                            c
                                        }).ToList();

                foreach (var item in businessArrayExt)
                {
                    InstallGroupInfoApi installGroupInfoApiEntity = new InstallGroupInfoApi
                    {
                        name = item,
                        shouquanid = businessext.ContainsKey(item) ? businessext[item].ToString() : "",
                        installcars = cksimInfoExtList.Where(x => x.Bussiness == item).Count()
                    };

                    installGroupInfoApiList.Add(installGroupInfoApiEntity);
                }
            }

            pagedResult.rows = installGroupInfoApiList;
            pagedResult.records = installGroupInfoApiList.Count();
            pagedResult.page = 1;
            pagedResult.pagesize = 100;

            return pagedResult;
        }

        /// <summary>
        /// 获取当前小组未完成安装任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallApiEntity>> PostInstallTaskListAsync(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallApiEntity> pagedResult = new PagedResult<InstallApiEntity>();
            List<InstallEntity> installList = new List<InstallEntity>();
            List<InstallApiEntity> installApiList = new List<InstallApiEntity>();

            var query = await _context.Install.Where(x => !x.IsDeleted && x.Iscomplete != "是").ToListAsync();

            string[] businessArray = groupmembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                query = query.Where(x => businessArray.Contains(x.Bussiness) && Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerName.Contains(key) || x.Costomerunit.Contains(key) || x.ContactTel.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                installList = pagedQuery.ToList();
                foreach (var item in installList)
                {
                    InstallApiEntity installApiEntity = new InstallApiEntity
                    {
                        id = item.Id,
                        createdatetime = item.CreateDateTime,
                        creator = item.Creator,
                        updater = item.Updater,
                        updatetime = item.UpdateTime,
                        isdeleted = item.IsDeleted,
                        businessid = item.BusinessId,
                        bussiness = item.Bussiness,
                        costomername = item.CostomerName,
                        contacttel = item.ContactTel,
                        costomerunit = item.Costomerunit,
                        installarea = item.InstallArea,
                        installaddress = item.InstallAddress,
                        costomertype = item.CostomerType,
                        equipmentid = item.EquipmentID,
                        equipment = item.Equipment,
                        regularaccessoriesid = item.RegularAccessoriesID,
                        regularaccessories = item.RegularAccessories,
                        cameraaccessoriesid = item.CameraAccessoriesID,
                        cameraaccessories = item.CameraAccessories,
                        storageaccessoriesid = item.StorageAccessoriesID,
                        storageaccessories = item.StorageAccessories,
                        installationmode = item.InstallationMode,
                        installationstandard = item.InstallationStandard,
                        siterequirements = item.SiteRequirements,
                        customerpayment = item.CustomerPayment,
                        plannedinstallationtime = item.PlannedInstallationTime,
                        installedquantity = item.PlanInstalledQuantity,
                        attention = item.Attention,
                        xzremarks = item.XZRemarks,
                        xzisth = item.XZISTH,
                        installlevel = item.installLevel,
                        equipmentnumber = item.EquipmentNumber,
                        regularaccessoriesnumber = item.RegularAccessoriesNumber,
                        cameraaccessoriesnumber = item.CameraAccessoriesNumber,
                        storageaccessoriesnumber = item.StorageAccessoriesNumber,
                        plannedcstime = item.PlannedCSTime,
                        completestock = item.CompleteStock,
                        expectedarrivaltime = item.ExpectedArrivalTime,
                        ckremarks = item.CKRemarks,
                        ckisth = item.CKISTH,
                        platformname = item.PlatformName,
                        platformrequirement = item.PlatformRequirement,
                        newandoldcostomer = item.NewAndOldCostomer,
                        newaccount = item.NewAccount,
                        joinaccount = item.JoinAccount,
                        vehiclecontact = item.VehicleContact,
                        joinplatform = item.JoinPlatform,
                        subjectionmotorcade = item.SubjectionMotorcade,
                        framenumber = item.FrameNumber,
                        planinstalledquantity = item.PlanInstalledQuantity,
                        startinstallationtime = item.StartInstallationTime,
                        startinstallationtimestring = item.StartInstallationTimestring,
                        oaoperator = item.OaOperator,
                        ordertime = item.Ordertime,
                        ordertimestring = item.Ordertimestring,
                        jddistributeleafletstime = item.JdDistributeLeafletsTime,
                        coordinate = item.Coordinate,
                        followup = item.followup,
                        historicalfollowup = item.Historicalfollowup,
                        isstock = item.IsStock,
                        isdistributeleaflets = item.IsdistributeLeaflets,
                        ontheplatform = item.OnThePlatform,
                        ptremarks = item.PTRemarks,
                        ptisth = item.PTISTH,
                        iscomplete = item.Iscomplete,
                        pttreatment = item.PtTreatment,
                        shstarttime = item.ShStartTime,
                        ptstarttime = item.PtStartTime,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        terminalid = item.TerminalID,
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        entryamount = item.EntryAmount,
                        nexttimepaydate = item.NextTimePayDate,
                        entrydate = item.EntryDate,
                        entrytype = item.EntryType,
                        xjareaname = item.xJAreaName,
                        numberynabnormal = item.NumberYNAbnormal,
                        ynconsult = item.YNConsult,
                        ynunlocking = item.YNUnlocking,
                        ynplatformnamehy = item.YNPlatformNameHY,
                        hyzlsfbq = item.HYZLSFBQ,
                        enclosure = item.Enclosure,
                        yntechnologyscene = item.YNTechnologyScene,
                        ynckstockup = item.YNCKStockUp,
                        carsdetailext = GetCarsDetailExt(item.Id)
                    };
                    installApiList.Add(installApiEntity);
                }
            }

            pagedResult.rows = installApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 根据安装主表ID，获取车的计划安装数、派单数、安装数
        /// </summary>
        /// <param name="InstallID">安装主表ID</param>
        /// <returns></returns>
        public string GetCarsDetailExt(string InstallID)
        {
            int planInstallCount = 0; //计划安装数
            int distributeLeafletsCount = 0; //派单数
            int InstallCount = 0; //已安装数
            var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == InstallID).ToList();
            planInstallCount = entities.Count;
            if (null != entities && planInstallCount > 0)
            {
                distributeLeafletsCount = entities.Where(a => a.XTYNDistributeLeaflets == "是").Count();
                InstallCount = entities.Where(a => a.JFSFWCAZ == "已完成").Count();
            }
            return "计划(" + planInstallCount + ")     派单(" + distributeLeafletsCount + ")     安装(" + InstallCount + ")";
        }

        /// <summary>
        /// 获取当前业务员所属小组超1月未完成安装的任务列表
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallApiEntity>> PostOverInstallTaskListAsync(string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallApiEntity> pagedResult = new PagedResult<InstallApiEntity>();
            List<InstallEntity> installList = new List<InstallEntity>();
            List<InstallApiEntity> installApiList = new List<InstallApiEntity>();

            var query = await _context.Install.Where(x => !x.IsDeleted && x.Iscomplete != "是").ToListAsync();

            string[] businessArray = groupmembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.Bussiness) && Convert.ToDateTime(x.PlannedInstallationTime).AddMonths(1) < DateTime.Now).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerName.Contains(key) || x.Costomerunit.Contains(key) || x.ContactTel.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                installList = pagedQuery.ToList();
                foreach (var item in installList)
                {
                    InstallApiEntity installApiEntity = new InstallApiEntity
                    {
                        id = item.Id,
                        createdatetime = item.CreateDateTime,
                        creator = item.Creator,
                        updater = item.Updater,
                        updatetime = item.UpdateTime,
                        isdeleted = item.IsDeleted,
                        businessid = item.BusinessId,
                        bussiness = item.Bussiness,
                        costomername = item.CostomerName,
                        contacttel = item.ContactTel,
                        costomerunit = item.Costomerunit,
                        installarea = item.InstallArea,
                        installaddress = item.InstallAddress,
                        costomertype = item.CostomerType,
                        equipmentid = item.EquipmentID,
                        equipment = item.Equipment,
                        regularaccessoriesid = item.RegularAccessoriesID,
                        regularaccessories = item.RegularAccessories,
                        cameraaccessoriesid = item.CameraAccessoriesID,
                        cameraaccessories = item.CameraAccessories,
                        storageaccessoriesid = item.StorageAccessoriesID,
                        storageaccessories = item.StorageAccessories,
                        installationmode = item.InstallationMode,
                        installationstandard = item.InstallationStandard,
                        siterequirements = item.SiteRequirements,
                        customerpayment = item.CustomerPayment,
                        plannedinstallationtime = item.PlannedInstallationTime,
                        installedquantity = item.PlanInstalledQuantity,
                        attention = item.Attention,
                        xzremarks = item.XZRemarks,
                        xzisth = item.XZISTH,
                        installlevel = item.installLevel,
                        equipmentnumber = item.EquipmentNumber,
                        regularaccessoriesnumber = item.RegularAccessoriesNumber,
                        cameraaccessoriesnumber = item.CameraAccessoriesNumber,
                        storageaccessoriesnumber = item.StorageAccessoriesNumber,
                        plannedcstime = item.PlannedCSTime,
                        completestock = item.CompleteStock,
                        expectedarrivaltime = item.ExpectedArrivalTime,
                        ckremarks = item.CKRemarks,
                        ckisth = item.CKISTH,
                        platformname = item.PlatformName,
                        platformrequirement = item.PlatformRequirement,
                        newandoldcostomer = item.NewAndOldCostomer,
                        newaccount = item.NewAccount,
                        joinaccount = item.JoinAccount,
                        vehiclecontact = item.VehicleContact,
                        joinplatform = item.JoinPlatform,
                        subjectionmotorcade = item.SubjectionMotorcade,
                        framenumber = item.FrameNumber,
                        planinstalledquantity = item.PlanInstalledQuantity,
                        startinstallationtime = item.StartInstallationTime,
                        startinstallationtimestring = item.StartInstallationTimestring,
                        oaoperator = item.OaOperator,
                        ordertime = item.Ordertime,
                        ordertimestring = item.Ordertimestring,
                        jddistributeleafletstime = item.JdDistributeLeafletsTime,
                        coordinate = item.Coordinate,
                        followup = item.followup,
                        historicalfollowup = item.Historicalfollowup,
                        isstock = item.IsStock,
                        isdistributeleaflets = item.IsdistributeLeaflets,
                        ontheplatform = item.OnThePlatform,
                        ptremarks = item.PTRemarks,
                        ptisth = item.PTISTH,
                        iscomplete = item.Iscomplete,
                        pttreatment = item.PtTreatment,
                        shstarttime = item.ShStartTime,
                        ptstarttime = item.PtStartTime,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        terminalid = item.TerminalID,
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        entryamount = item.EntryAmount,
                        nexttimepaydate = item.NextTimePayDate,
                        entrydate = item.EntryDate,
                        entrytype = item.EntryType,
                        xjareaname = item.xJAreaName,
                        numberynabnormal = item.NumberYNAbnormal,
                        ynconsult = item.YNConsult,
                        ynunlocking = item.YNUnlocking,
                        ynplatformnamehy = item.YNPlatformNameHY,
                        hyzlsfbq = item.HYZLSFBQ,
                        enclosure = item.Enclosure,
                        yntechnologyscene = item.YNTechnologyScene,
                        ynckstockup = item.YNCKStockUp,
                        carsdetailext = GetCarsDetailExt(item.Id)
                    };
                    installApiList.Add(installApiEntity);
                }
            }

            pagedResult.rows = installApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取当前小组已完成安装任务列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallApiEntity>> PostHistoryInstallTaskListAsync(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallApiEntity> pagedResult = new PagedResult<InstallApiEntity>();
            List<InstallEntity> installList = new List<InstallEntity>();
            List<InstallApiEntity> installApiList = new List<InstallApiEntity>();

            var query = await _context.Install.Where(x => !x.IsDeleted && x.Iscomplete == "是").ToListAsync();

            string[] businessArray = groupmembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                query = query.Where(x => businessArray.Contains(x.Bussiness) && Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerName.Contains(key) || x.Costomerunit.Contains(key) || x.ContactTel.Contains(key)).ToList();
                }

                var pagedQuery = query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize);

                installList = pagedQuery.ToList();

                foreach (var item in installList)
                {
                    InstallApiEntity installApiEntity = new InstallApiEntity
                    {
                        id = item.Id,
                        createdatetime = item.CreateDateTime,
                        creator = item.Creator,
                        updater = item.Updater,
                        updatetime = item.UpdateTime,
                        isdeleted = item.IsDeleted,
                        businessid = item.BusinessId,
                        bussiness = item.Bussiness,
                        costomername = item.CostomerName,
                        contacttel = item.ContactTel,
                        costomerunit = item.Costomerunit,
                        installarea = item.InstallArea,
                        installaddress = item.InstallAddress,
                        costomertype = item.CostomerType,
                        equipmentid = item.EquipmentID,
                        equipment = item.Equipment,
                        regularaccessoriesid = item.RegularAccessoriesID,
                        regularaccessories = item.RegularAccessories,
                        cameraaccessoriesid = item.CameraAccessoriesID,
                        cameraaccessories = item.CameraAccessories,
                        storageaccessoriesid = item.StorageAccessoriesID,
                        storageaccessories = item.StorageAccessories,
                        installationmode = item.InstallationMode,
                        installationstandard = item.InstallationStandard,
                        siterequirements = item.SiteRequirements,
                        customerpayment = item.CustomerPayment,
                        plannedinstallationtime = item.PlannedInstallationTime,
                        installedquantity = item.PlanInstalledQuantity,
                        attention = item.Attention,
                        xzremarks = item.XZRemarks,
                        xzisth = item.XZISTH,
                        installlevel = item.installLevel,
                        equipmentnumber = item.EquipmentNumber,
                        regularaccessoriesnumber = item.RegularAccessoriesNumber,
                        cameraaccessoriesnumber = item.CameraAccessoriesNumber,
                        storageaccessoriesnumber = item.StorageAccessoriesNumber,
                        plannedcstime = item.PlannedCSTime,
                        completestock = item.CompleteStock,
                        expectedarrivaltime = item.ExpectedArrivalTime,
                        ckremarks = item.CKRemarks,
                        ckisth = item.CKISTH,
                        platformname = item.PlatformName,
                        platformrequirement = item.PlatformRequirement,
                        newandoldcostomer = item.NewAndOldCostomer,
                        newaccount = item.NewAccount,
                        joinaccount = item.JoinAccount,
                        vehiclecontact = item.VehicleContact,
                        joinplatform = item.JoinPlatform,
                        subjectionmotorcade = item.SubjectionMotorcade,
                        framenumber = item.FrameNumber,
                        planinstalledquantity = item.PlanInstalledQuantity,
                        startinstallationtime = item.StartInstallationTime,
                        startinstallationtimestring = item.StartInstallationTimestring,
                        oaoperator = item.OaOperator,
                        ordertime = item.Ordertime,
                        ordertimestring = item.Ordertimestring,
                        jddistributeleafletstime = item.JdDistributeLeafletsTime,
                        coordinate = item.Coordinate,
                        followup = item.followup,
                        historicalfollowup = item.Historicalfollowup,
                        isstock = item.IsStock,
                        isdistributeleaflets = item.IsdistributeLeaflets,
                        ontheplatform = item.OnThePlatform,
                        ptremarks = item.PTRemarks,
                        ptisth = item.PTISTH,
                        iscomplete = item.Iscomplete,
                        pttreatment = item.PtTreatment,
                        shstarttime = item.ShStartTime,
                        ptstarttime = item.PtStartTime,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        terminalid = item.TerminalID,
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        entryamount = item.EntryAmount,
                        nexttimepaydate = item.NextTimePayDate,
                        entrydate = item.EntryDate,
                        entrytype = item.EntryType,
                        xjareaname = item.xJAreaName,
                        numberynabnormal = item.NumberYNAbnormal,
                        ynconsult = item.YNConsult,
                        ynunlocking = item.YNUnlocking,
                        ynplatformnamehy = item.YNPlatformNameHY,
                        hyzlsfbq = item.HYZLSFBQ,
                        enclosure = item.Enclosure,
                        yntechnologyscene = item.YNTechnologyScene,
                        ynckstockup = item.YNCKStockUp,
                        carsdetailext = GetCarsDetailExt(item.Id)
                    };
                    installApiList.Add(installApiEntity);
                }
            }

            pagedResult.rows = installApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取当前小组车辆总数列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarInfoApiEntity>> PostCarsInstallTaskListAsync(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<CarInfoApiEntity> pagedResult = new PagedResult<CarInfoApiEntity>();
            List<CarInfoApiEntity> cksimInfoApiList = new List<CarInfoApiEntity>();

            IEnumerable<CarInfoApiEntity> query = null;

            string[] businessArray = groupmembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
                var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

                query = from i in installList
                        join c in cksimInfoList on i.Id equals c.InstallID
                        where businessArray.Contains(i.Bussiness) && Convert.ToDateTime(i.PlannedInstallationTime) >= startDate && Convert.ToDateTime(i.PlannedInstallationTime) <= endDate
                        select new CarInfoApiEntity
                        {
                            id = c.Id,
                            bussiness = i.Bussiness,
                            carnum = c.CarNum,
                            secondcarnum = c.SecondCarNum,
                            usedcar = c.UsedCar,
                            selfnumbering = c.SelfNumbering,
                            equipmentid = c.EquipmentID,
                            simnumber = c.SimNumber,
                            ownerphone = c.OwnerPhone,
                            framenumber = c.FrameNumber,
                            ynplatformnamehy = c.YNPlatformNameHY == true ? "是" : "否",
                            carInfoiscomplete = c.CarInfoISComplete == true ? "是" : "否",
                            zlsfbq = c.ZLSFBQ == true ? "是" : "否",
                            xmperson = c.XMPerson,
                            xtyndistributeleaflets = c.XTYNDistributeLeaflets,
                            pdcoordinate = c.PdCoordinate,
                            xtdistributeleafletstimestring = c.XTDistributeLeafletsTime == null ? null : Convert.ToDateTime(c.XTDistributeLeafletsTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            installlevelregion = c.installLevelRegion,
                            installlevel = c.installLevel,
                            installtimestring = c.installTime == null ? null : Convert.ToDateTime(c.installTime).ToString("yyyy-MM-dd"),
                            installerspeople = c.InstallersPeople,
                            technicalservice = c.TechnicalService,
                            jsyncomplete = c.JSYNComplete,
                            jfsfwcaz = c.JFSFWCAZ,
                            jfcompletetimestring = c.JFCompleteTime == null ? null : Convert.ToDateTime(c.JFCompleteTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            xtynexamine = c.XTYNExamine,
                            shcoordinate = c.ShCoordinate,
                            shcompletetimestring = c.ShCompleteTime == null ? null : Convert.ToDateTime(c.ShCompleteTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            createdatetimestring = c.CreateDateTime == null ? null : Convert.ToDateTime(c.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            enclosure = c.Enclosure
                        };

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.carnum.Contains(key) || x.carnum.Contains(key) || x.carnum.Contains(key));
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var cksimInfoExtList = pagedQuery.ToList();
                foreach (var item in cksimInfoExtList)
                {
                    cksimInfoApiList.Add(item);
                }
            }

            pagedResult.rows = cksimInfoApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组个人已安装车辆列表
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="bussiness">业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarInfoApiEntity>> PostPersonalInstallTaskListAsync(string querytime, string bussiness, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<CarInfoApiEntity> pagedResult = new PagedResult<CarInfoApiEntity>();
            List<CarInfoApiEntity> cksimInfoApiList = new List<CarInfoApiEntity>();

            IEnumerable<CarInfoApiEntity> query = null;

            if (!string.IsNullOrEmpty(bussiness))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
                var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

                query = from i in installList
                        join c in cksimInfoList on i.Id equals c.InstallID
                        where i.Bussiness == bussiness && Convert.ToDateTime(i.PlannedInstallationTime) >= startDate && Convert.ToDateTime(i.PlannedInstallationTime) <= endDate
                        select new CarInfoApiEntity
                        {
                            id = c.Id,
                            bussiness = i.Bussiness,
                            carnum = c.CarNum,
                            secondcarnum = c.SecondCarNum,
                            usedcar = c.UsedCar,
                            selfnumbering = c.SelfNumbering,
                            equipmentid = c.EquipmentID,
                            simnumber = c.SimNumber,
                            ownerphone = c.OwnerPhone,
                            framenumber = c.FrameNumber,
                            ynplatformnamehy = c.YNPlatformNameHY == true ? "是" : "否",
                            carInfoiscomplete = c.CarInfoISComplete == true ? "是" : "否",
                            zlsfbq = c.ZLSFBQ == true ? "是" : "否",
                            xmperson = c.XMPerson,
                            xtyndistributeleaflets = c.XTYNDistributeLeaflets,
                            pdcoordinate = c.PdCoordinate,
                            xtdistributeleafletstimestring = c.XTDistributeLeafletsTime == null ? null : Convert.ToDateTime(c.XTDistributeLeafletsTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            installlevelregion = c.installLevelRegion,
                            installlevel = c.installLevel,
                            installtimestring = c.installTime == null ? null : Convert.ToDateTime(c.installTime).ToString("yyyy-MM-dd"),
                            installerspeople = c.InstallersPeople,
                            technicalservice = c.TechnicalService,
                            jsyncomplete = c.JSYNComplete,
                            jfsfwcaz = c.JFSFWCAZ,
                            jfcompletetimestring = c.JFCompleteTime == null ? null : Convert.ToDateTime(c.JFCompleteTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            xtynexamine = c.XTYNExamine,
                            shcoordinate = c.ShCoordinate,
                            shcompletetimestring = c.ShCompleteTime == null ? null : Convert.ToDateTime(c.ShCompleteTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            createdatetimestring = c.CreateDateTime == null ? null : Convert.ToDateTime(c.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            enclosure = c.Enclosure
                        };

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.carnum.Contains(key) || x.carnum.Contains(key) || x.carnum.Contains(key));
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var cksimInfoExtList = pagedQuery.ToList();
                foreach (var item in cksimInfoExtList)
                {
                    cksimInfoApiList.Add(item);
                }
            }

            pagedResult.rows = cksimInfoApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 根据id获取安装实体数据
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        public async Task<InstallApiEntity> PostInstallEntityAsync(string id)
        {
            InstallEntity installEntity = new InstallEntity();
            if (!string.IsNullOrEmpty(id))
                installEntity = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id).ConfigureAwait(false);

            InstallApiEntity installApiEntity = new InstallApiEntity
            {
                id = installEntity.Id,
                createdatetime = installEntity.CreateDateTime,
                creator = installEntity.Creator,
                updater = installEntity.Updater,
                updatetime = installEntity.UpdateTime,
                isdeleted = installEntity.IsDeleted,
                businessid = installEntity.BusinessId,
                bussiness = installEntity.Bussiness,
                costomername = installEntity.CostomerName,
                contacttel = installEntity.ContactTel,
                costomerunit = installEntity.Costomerunit,
                installarea = installEntity.InstallArea,
                installaddress = installEntity.InstallAddress,
                costomertype = installEntity.CostomerType,
                equipmentid = installEntity.EquipmentID,
                equipment = installEntity.Equipment,
                regularaccessoriesid = installEntity.RegularAccessoriesID,
                regularaccessories = installEntity.RegularAccessories,
                cameraaccessoriesid = installEntity.CameraAccessoriesID,
                cameraaccessories = installEntity.CameraAccessories,
                storageaccessoriesid = installEntity.StorageAccessoriesID,
                storageaccessories = installEntity.StorageAccessories,
                installationmode = installEntity.InstallationMode,
                installationstandard = installEntity.InstallationStandard,
                siterequirements = installEntity.SiteRequirements,
                customerpayment = installEntity.CustomerPayment,
                collectingamount = installEntity.CollectingAmount,
                istakeprove = installEntity.IsTakeProve == true? "是" : "否",
                istakecontract = installEntity.IsTakeContract == true ? "是" : "否",
                isneedturnthenet = installEntity.IsNeedTurnTheNet == true ? "是" : "否",
                iscollectfreightinfo = installEntity.IsCollectFreightInfo == true ? "是" : "否",
                plannedinstallationtime = installEntity.PlannedInstallationTime,
                installedquantity = installEntity.PlanInstalledQuantity,
                attention = installEntity.Attention,
                xzremarks = installEntity.XZRemarks,
                xzisth = installEntity.XZISTH,
                installlevel = installEntity.installLevel,
                equipmentnumber = installEntity.EquipmentNumber,
                regularaccessoriesnumber = installEntity.RegularAccessoriesNumber,
                cameraaccessoriesnumber = installEntity.CameraAccessoriesNumber,
                storageaccessoriesnumber = installEntity.StorageAccessoriesNumber,
                plannedcstime = installEntity.PlannedCSTime,
                completestock = installEntity.CompleteStock,
                expectedarrivaltime = installEntity.ExpectedArrivalTime,
                ckremarks = installEntity.CKRemarks,
                ckisth = installEntity.CKISTH,
                platformname = installEntity.PlatformName,
                platformrequirement = installEntity.PlatformRequirement,
                newandoldcostomer = installEntity.NewAndOldCostomer,
                newaccount = installEntity.NewAccount,
                joinaccount = installEntity.JoinAccount,
                vehiclecontact = installEntity.VehicleContact,
                joinplatform = installEntity.JoinPlatform,
                subjectionmotorcade = installEntity.SubjectionMotorcade,
                framenumber = installEntity.FrameNumber,
                planinstalledquantity = installEntity.PlanInstalledQuantity,
                startinstallationtime = installEntity.StartInstallationTime,
                startinstallationtimestring = installEntity.StartInstallationTimestring,
                oaoperator = installEntity.OaOperator,
                ordertime = installEntity.Ordertime,
                ordertimestring = installEntity.Ordertimestring,
                jddistributeleafletstime = installEntity.JdDistributeLeafletsTime,
                coordinate = installEntity.Coordinate,
                followup = installEntity.followup,
                historicalfollowup = installEntity.Historicalfollowup,
                isstock = installEntity.IsStock,
                isdistributeleaflets = installEntity.IsdistributeLeaflets,
                ontheplatform = installEntity.OnThePlatform,
                ptremarks = installEntity.PTRemarks,
                ptisth = installEntity.PTISTH,
                iscomplete = installEntity.Iscomplete,
                pttreatment = installEntity.PtTreatment,
                shstarttime = installEntity.ShStartTime,
                ptstarttime = installEntity.PtStartTime,
                secondcarnum = installEntity.SecondCarNum,
                selfmadenumber = installEntity.SelfMadeNumber,
                terminalid = installEntity.TerminalID,
                platformtype = installEntity.PlatformType,
                servicefee = installEntity.ServiceFee,
                servicefeeunit = installEntity.ServiceFeeUnit,
                paymentmode = installEntity.PaymentMode,
                installfee = installEntity.InstallFee,
                entryamount = installEntity.EntryAmount,
                nexttimepaydate = installEntity.NextTimePayDate,
                entrydate = installEntity.EntryDate,
                entrytype = installEntity.EntryType,
                xjareaname = installEntity.xJAreaName,
                numberynabnormal = installEntity.NumberYNAbnormal,
                ynconsult = installEntity.YNConsult,
                ynunlocking = installEntity.YNUnlocking,
                ynplatformnamehy = installEntity.YNPlatformNameHY,
                hyzlsfbq = installEntity.HYZLSFBQ,
                enclosure = installEntity.Enclosure,
                yntechnologyscene = installEntity.YNTechnologyScene,
                ynckstockup = installEntity.YNCKStockUp,
                cartype = installEntity.CarType,
                installedcount = GetInstalledCount(id)
            };

            return installApiEntity;
        }

        /// <summary>
        /// 根据id获取安装实体数据,用于显示，不做编辑使用
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        public async Task<InstallDisplayApiEntity> PostInstallDisplayEntityAsync(string id)
        {
            InstallEntity installEntity = new InstallEntity();
            if (!string.IsNullOrEmpty(id))
                installEntity = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id).ConfigureAwait(false);

            InstallDisplayApiEntity installApiEntity = new InstallDisplayApiEntity
            {
                id = installEntity.Id,
                createdatetime = installEntity.CreateDateTime == null ? null : Convert.ToDateTime(installEntity.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss"),
                creator = installEntity.Creator,
                updater = installEntity.Updater,
                updatetime = installEntity.UpdateTime == null ? null : Convert.ToDateTime(installEntity.UpdateTime).ToString("yyyy-MM-dd HH:mm:ss"),
                isdeleted = installEntity.IsDeleted,
                businessid = installEntity.BusinessId,
                bussiness = installEntity.Bussiness,
                costomername = installEntity.CostomerName,
                contacttel = installEntity.ContactTel,
                costomerunit = installEntity.Costomerunit,
                installarea = installEntity.InstallArea,
                installaddress = installEntity.InstallAddress,
                costomertype = installEntity.CostomerType,
                equipmentid = installEntity.EquipmentID,
                equipment = installEntity.Equipment,
                regularaccessoriesid = installEntity.RegularAccessoriesID,
                regularaccessories = installEntity.RegularAccessories,
                cameraaccessoriesid = installEntity.CameraAccessoriesID,
                cameraaccessories = installEntity.CameraAccessories,
                storageaccessoriesid = installEntity.StorageAccessoriesID,
                storageaccessories = installEntity.StorageAccessories,
                installationmode = installEntity.InstallationMode,
                installationstandard = installEntity.InstallationStandard,
                siterequirements = installEntity.SiteRequirements,
                customerpayment = installEntity.CustomerPayment,
                plannedinstallationtime = installEntity.PlannedInstallationTime == null ? null : Convert.ToDateTime(installEntity.PlannedInstallationTime).ToString("yyyy-MM-dd"),
                installedquantity = installEntity.PlanInstalledQuantity,
                attention = installEntity.Attention,
                xzremarks = installEntity.XZRemarks,
                xzisth = installEntity.XZISTH,
                installlevel = installEntity.installLevel,
                equipmentnumber = installEntity.EquipmentNumber,
                regularaccessoriesnumber = installEntity.RegularAccessoriesNumber,
                cameraaccessoriesnumber = installEntity.CameraAccessoriesNumber,
                storageaccessoriesnumber = installEntity.StorageAccessoriesNumber,
                plannedcstime = installEntity.PlannedCSTime == null ? null : Convert.ToDateTime(installEntity.PlannedCSTime).ToString("yyyy-MM-dd"),
                completestock = installEntity.CompleteStock == true ? "是" : "否",
                expectedarrivaltime = installEntity.ExpectedArrivalTime == null ? null : Convert.ToDateTime(installEntity.ExpectedArrivalTime).ToString("yyyy-MM-dd"),
                ckremarks = installEntity.CKRemarks,
                ckisth = installEntity.CKISTH,
                platformname = installEntity.PlatformName,
                platformrequirement = installEntity.PlatformRequirement,
                newandoldcostomer = installEntity.NewAndOldCostomer,
                newaccount = installEntity.NewAccount,
                joinaccount = installEntity.JoinAccount,
                vehiclecontact = installEntity.VehicleContact,
                joinplatform = installEntity.JoinPlatform,
                subjectionmotorcade = installEntity.SubjectionMotorcade,
                framenumber = installEntity.FrameNumber,
                planinstalledquantity = installEntity.PlanInstalledQuantity,
                startinstallationtime = installEntity.StartInstallationTime == null ? null : Convert.ToDateTime(installEntity.StartInstallationTime).ToString("yyyy-MM-dd"),
                startinstallationtimestring = installEntity.StartInstallationTimestring,
                oaoperator = installEntity.OaOperator,
                ordertime = installEntity.Ordertime == null ? null : Convert.ToDateTime(installEntity.Ordertime).ToString("yyyy-MM-dd HH:mm:ss"),
                ordertimestring = installEntity.Ordertimestring,
                jddistributeleafletstime = installEntity.JdDistributeLeafletsTime == null ? null : Convert.ToDateTime(installEntity.JdDistributeLeafletsTime).ToString("yyyy-MM-dd HH:mm:ss"),
                coordinate = installEntity.Coordinate,
                followup = installEntity.followup,
                historicalfollowup = installEntity.Historicalfollowup,
                isstock = installEntity.IsStock,
                isdistributeleaflets = installEntity.IsdistributeLeaflets,
                ontheplatform = installEntity.OnThePlatform,
                ptremarks = installEntity.PTRemarks,
                ptisth = installEntity.PTISTH,
                iscomplete = installEntity.Iscomplete,
                pttreatment = installEntity.PtTreatment,
                shstarttime = installEntity.ShStartTime == null ? null : Convert.ToDateTime(installEntity.ShStartTime).ToString("yyyy-MM-dd"),
                ptstarttime = installEntity.PtStartTime == null ? null : Convert.ToDateTime(installEntity.PtStartTime).ToString("yyyy-MM-dd"),
                secondcarnum = installEntity.SecondCarNum,
                selfmadenumber = installEntity.SelfMadeNumber,
                terminalid = installEntity.TerminalID,
                platformtype = installEntity.PlatformType,
                servicefee = installEntity.ServiceFee,
                servicefeeunit = installEntity.ServiceFeeUnit,
                paymentmode = installEntity.PaymentMode,
                installfee = installEntity.InstallFee,
                entryamount = installEntity.EntryAmount,
                nexttimepaydate = installEntity.NextTimePayDate == null ? null : Convert.ToDateTime(installEntity.NextTimePayDate).ToString("yyyy-MM-dd"),
                entrydate = installEntity.EntryDate == null ? null : Convert.ToDateTime(installEntity.EntryDate).ToString("yyyy-MM-dd HH:mm:ss"),
                entrytype = installEntity.EntryType,
                xjareaname = installEntity.xJAreaName,
                numberynabnormal = installEntity.NumberYNAbnormal,
                ynconsult = installEntity.YNConsult,
                ynunlocking = installEntity.YNUnlocking,
                ynplatformnamehy = installEntity.YNPlatformNameHY,
                hyzlsfbq = installEntity.HYZLSFBQ == true ? "是" : "否",
                enclosure = installEntity.Enclosure,
                yntechnologyscene = installEntity.YNTechnologyScene == true ? "是" : "否",
                ynckstockup = installEntity.YNCKStockUp == true ? "是" : "否",
                cartype = installEntity.CarType,
                installedcount = GetInstalledCount(id)
            };

            return installApiEntity;
        }

        /// <summary>
        /// 根据安装主表ID，获取已安装数量
        /// </summary>
        /// <param name="id">安装主表ID</param>
        /// <returns></returns>
        public string GetInstalledCount(string id)
        {
            int InstallCount = 0; //已安装数
            var entities = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == id).ToList();
            if (null != entities && entities.Count > 0)
            {
                InstallCount = entities.Where(a => a.JFSFWCAZ == "已完成").Count();
            }
            return InstallCount.ToString();
        }

        /// <summary>
        /// 根据id获取车实体数据
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        public async Task<CarInfoApiEntity> PostCarEntityAsync(string id)
        {
            CarInfoApiEntity carInfoApiEntity = new CarInfoApiEntity();
            if (!string.IsNullOrEmpty(id))
            {
                var installList = await _context.Install.Where(x => !x.IsDeleted).ToListAsync();
                var cksimInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();

                var CKSIMInfo = (from i in installList
                                 join c in cksimInfoList on i.Id equals c.InstallID
                                 where !i.IsDeleted && !c.IsDeleted && c.Id == id
                                 select new { i.Bussiness, c }).ToList();

                if (CKSIMInfo != null && CKSIMInfo.Count>0)
                {
                    carInfoApiEntity.id = CKSIMInfo[0].c.Id;
                    carInfoApiEntity.bussiness = CKSIMInfo[0].Bussiness;
                    carInfoApiEntity.carnum = CKSIMInfo[0].c.CarNum;
                    carInfoApiEntity.secondcarnum = CKSIMInfo[0].c.SecondCarNum;
                    carInfoApiEntity.usedcar = CKSIMInfo[0].c.UsedCar;
                    carInfoApiEntity.selfnumbering = CKSIMInfo[0].c.SelfNumbering;
                    carInfoApiEntity.equipmentid = CKSIMInfo[0].c.EquipmentID;
                    carInfoApiEntity.simnumber = CKSIMInfo[0].c.SimNumber;
                    carInfoApiEntity.ownerphone = CKSIMInfo[0].c.OwnerPhone;
                    carInfoApiEntity.framenumber = CKSIMInfo[0].c.FrameNumber;
                    carInfoApiEntity.ynplatformnamehy = CKSIMInfo[0].c.YNPlatformNameHY == true ? "是" : "否";
                    carInfoApiEntity.carInfoiscomplete = CKSIMInfo[0].c.CarInfoISComplete == true ? "是" : "否";
                    carInfoApiEntity.zlsfbq = CKSIMInfo[0].c.ZLSFBQ == true ? "是" : "否";
                    carInfoApiEntity.xmperson = CKSIMInfo[0].c.XMPerson;
                    carInfoApiEntity.xtyndistributeleaflets = CKSIMInfo[0].c.XTYNDistributeLeaflets;
                    carInfoApiEntity.pdcoordinate = CKSIMInfo[0].c.PdCoordinate;
                    carInfoApiEntity.xtdistributeleafletstimestring = CKSIMInfo[0].c.XTDistributeLeafletsTime == null ? null : Convert.ToDateTime(CKSIMInfo[0].c.XTDistributeLeafletsTime).ToString("yyyy-MM-dd HH:mm:ss");
                    carInfoApiEntity.installlevelregion = CKSIMInfo[0].c.installLevelRegion;
                    carInfoApiEntity.installlevel = CKSIMInfo[0].c.installLevel;
                    carInfoApiEntity.installtimestring = CKSIMInfo[0].c.installTime == null ? null : Convert.ToDateTime(CKSIMInfo[0].c.installTime).ToString("yyyy-MM-dd");
                    carInfoApiEntity.installerspeople = CKSIMInfo[0].c.InstallersPeople;
                    carInfoApiEntity.technicalservice = CKSIMInfo[0].c.TechnicalService;
                    carInfoApiEntity.jsyncomplete = CKSIMInfo[0].c.JSYNComplete;
                    carInfoApiEntity.jfsfwcaz = CKSIMInfo[0].c.JFSFWCAZ;
                    carInfoApiEntity.jfcompletetimestring = CKSIMInfo[0].c.JFCompleteTime == null ? null : Convert.ToDateTime(CKSIMInfo[0].c.JFCompleteTime).ToString("yyyy-MM-dd HH:mm:ss");
                    carInfoApiEntity.xtynexamine = CKSIMInfo[0].c.XTYNExamine;
                    carInfoApiEntity.shcoordinate = CKSIMInfo[0].c.ShCoordinate;
                    carInfoApiEntity.shcompletetimestring = CKSIMInfo[0].c.ShCompleteTime == null ? null : Convert.ToDateTime(CKSIMInfo[0].c.ShCompleteTime).ToString("yyyy-MM-dd HH:mm:ss");
                    carInfoApiEntity.createdatetimestring = CKSIMInfo[0].c.CreateDateTime == null ? null : Convert.ToDateTime(CKSIMInfo[0].c.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss");
                    carInfoApiEntity.enclosure = CKSIMInfo[0].c.Enclosure;
                }
            }
            return carInfoApiEntity;
        }
    }
}
