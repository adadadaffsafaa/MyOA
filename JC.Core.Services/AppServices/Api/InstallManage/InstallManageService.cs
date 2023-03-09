using JC.Core.Data;
using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.InstallManage
{
    public class InstallManageService : IInstallManageService
    {
        private readonly MySQLContext _context;

        public InstallManageService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray"></param>
        /// <param name="startDateStr"></param>
        /// <param name="endDateStr"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<int> GetNotFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query =await NotFinishInstallTaskListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组未完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<InstallApiEntity>> NotFinishInstallTaskListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers =await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();
                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是").ToListAsync();

                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new InstallApiEntity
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
            }).Skip(skip).Take(pageSize);

            return new PagedResult<InstallApiEntity>
            {
                rows = appInstallApiEntitySelect.ToList(),
                records = queryInstallList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetSurpassOneMonthNotFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await SurpassOneMonthNotFinishInstallTaskListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组超一个月未完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<InstallApiEntity>> SurpassOneMonthNotFinishInstallTaskListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete != "是" && x.PlannedInstallationTime.Value.AddMonths(1) < DateTime.Now).ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new InstallApiEntity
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
            }).Skip(skip).Take(pageSize);

            return new PagedResult<InstallApiEntity>
            {
                rows = appInstallApiEntitySelect.ToList(),
                records = queryInstallList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            }; 
        }

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await FinishInstallTaskListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组已完成安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<InstallApiEntity>> FinishInstallTaskListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.Iscomplete == "是" ).ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appInstallApiEntitySelect = queryInstallList.Select(item => new InstallApiEntity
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
            }).Skip(skip).Take(pageSize);

            return new PagedResult<InstallApiEntity>
            {
                rows = appInstallApiEntitySelect.ToList(),
                records = queryInstallList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetInstallCarSumTotal(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await InstallCarSumListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }
         
        /// <summary>
        /// 获取当前小组车辆总数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<CarInfoApiEntity>> InstallCarSumListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<InstallEntity> queryInstallList = new();
            List<CKSIMInfoEntity> queryCKSIMInfoList = new();
            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness)).ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();
            }

            var query = (from i in queryInstallList
                    join c in queryCKSIMInfoList on i.Id equals c.InstallID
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
                        createdatetimestring =  Convert.ToDateTime(c.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss"),
                        enclosure = c.Enclosure
                    });

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCarInfoApiEntitySelect = query.Skip(skip).Take(pageSize);

            return new PagedResult<CarInfoApiEntity>
            {
                rows = appCarInfoApiEntitySelect.ToList(),
                records = query.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await NotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组未完成维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<MaintainDataApiEntity>> NotFinishMaintenanceTaskListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<MaintainDataEntity> queryMaintainDataList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.IsOver == "未完成").ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryMaintainDataList = queryMaintainDataList.Where(x => Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryMaintainDataList = queryMaintainDataList.Where(x => Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).ToList();
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryMaintainDataList.Select(item => new MaintainDataApiEntity
            {
                id = item.Id,
                createdatetime = item.CreateDateTime,
                creator = item.Creator,
                updater = item.Updater,
                updatetime = item.UpdateTime,
                isdeleted = item.IsDeleted,
                bussiness = item.Bussiness,
                costomername = item.CostomerName,
                motorcadetel = item.MotorCadeTel,
                motorcadename = item.MotorCadeName,
                area = item.Area,
                costomertype = item.CostomerType,
                ismaintain = item.IsMaintain,
                isover = item.IsOver,
                bosstel = item.BossTel,
                processmess = item.ProcessMess,
                dutyman = item.DutyMan,
                workman = item.WorkMan,
                workman1 = item.WorkMan1,
                carnum = item.CarNum,
                carnumber = item.CarNumber,
                drivertel = item.DriverTel,
                abnormaltype = item.AbnormalType,
                abnormaltime = item.AbnormalTime,
                abnormaldate = item.AbnormalDate,
                maintainmatter = item.MaintainMatter,
                q5maintainmess = item.Q5maintainMess,
                remarks = item.Remarks,
                carAbnormal_id = item.CarAbnormal_ID,
                isnystatement = item.ISNYStatement,
                khautograph = item.KHAutograph,
                sharemess = item.ShareMess,
                thismaintainmess = item.ThisMaintainMess,
                maintainlevel = item.Maintainlevel,
                takesharemess = item.TakeShareMess,
                reason = item.Reason,
                technicalproposal = item.TechnicalProposal,
                maintaindate = item.MaintainDate,
                thiscontact = item.ThisContact,
                thisdrivertel = item.thisDriverTel,
                costomerlevel = item.CostomerLevel,
                communicateexperience = item.CommunicateExperience,
                gpsaddress = item.GPSAddress,
                partsinfo = item.PartsInfo,
                photographurl = item.PhotographURL,
                ynartificialdestruction = item.YNArtificialDestruction,
                ynreplacementparts = item.YNReplacementParts,
                sblx = item.SBLX,
                sbtmodel = item.SBTmodel,
                sbtype = item.SBType,
                simnumber = item.SimNumber,
                simother = item.SimOther,
                recorder = item.Recorder,
                recordertime = item.RecorderTime
            }).Skip(skip).Take(pageSize);


            return new PagedResult<MaintainDataApiEntity>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryMaintainDataList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<int> GetSurpassHalfMonthNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            int count;

            var query = await SurpassHalfMonthNotFinishMaintenanceTaskListAsync(belongingBusinessIdArray, startDateStr, endDateStr, pageIndex, pageSize);

            count = query.records > 0 ? query.records : 0;

            return count;
        }

        /// <summary>
        /// 获取当前小组半个月未完成维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<MaintainDataApiEntity>> SurpassHalfMonthNotFinishMaintenanceTaskListAsync(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex = 1, int pageSize = 10)
        {
            List<MaintainDataEntity> queryMaintainDataList = new();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();

                queryMaintainDataList = await _context.MaintainData.Where(x => !x.IsDeleted && queryUsers.Contains(x.Bussiness) && x.IsOver == "未完成" && x.AbnormalTime.Value.AddDays(15) < DateTime.Now).ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appMaintainDataApiEntitySelect = queryMaintainDataList.Select(item => new MaintainDataApiEntity
            {
                id = item.Id,
                createdatetime = item.CreateDateTime,
                creator = item.Creator,
                updater = item.Updater,
                updatetime = item.UpdateTime,
                isdeleted = item.IsDeleted,
                bussiness = item.Bussiness,
                costomername = item.CostomerName,
                motorcadetel = item.MotorCadeTel,
                motorcadename = item.MotorCadeName,
                area = item.Area,
                costomertype = item.CostomerType,
                ismaintain = item.IsMaintain,
                isover = item.IsOver,
                bosstel = item.BossTel,
                processmess = item.ProcessMess,
                dutyman = item.DutyMan,
                workman = item.WorkMan,
                workman1 = item.WorkMan1,
                carnum = item.CarNum,
                carnumber = item.CarNumber,
                drivertel = item.DriverTel,
                abnormaltype = item.AbnormalType,
                abnormaltime = item.AbnormalTime,
                abnormaldate = item.AbnormalDate,
                maintainmatter = item.MaintainMatter,
                q5maintainmess = item.Q5maintainMess,
                remarks = item.Remarks,
                carAbnormal_id = item.CarAbnormal_ID,
                isnystatement = item.ISNYStatement,
                khautograph = item.KHAutograph,
                sharemess = item.ShareMess,
                thismaintainmess = item.ThisMaintainMess,
                maintainlevel = item.Maintainlevel,
                takesharemess = item.TakeShareMess,
                reason = item.Reason,
                technicalproposal = item.TechnicalProposal,
                maintaindate = item.MaintainDate,
                thiscontact = item.ThisContact,
                thisdrivertel = item.thisDriverTel,
                costomerlevel = item.CostomerLevel,
                communicateexperience = item.CommunicateExperience,
                gpsaddress = item.GPSAddress,
                partsinfo = item.PartsInfo,
                photographurl = item.PhotographURL,
                ynartificialdestruction = item.YNArtificialDestruction,
                ynreplacementparts = item.YNReplacementParts,
                sblx = item.SBLX,
                sbtmodel = item.SBTmodel,
                sbtype = item.SBType,
                simnumber = item.SimNumber,
                simother = item.SimOther,
                recorder = item.Recorder,
                recordertime = item.RecorderTime
            }).Skip(skip).Take(pageSize);

            return new PagedResult<MaintainDataApiEntity>
            {
                rows = appMaintainDataApiEntitySelect.ToList(),
                records = queryMaintainDataList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取当前小组各业务员安装车辆数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员小组id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <returns></returns>
        public async Task<List<InstallGroupInfoApi>> GetBelongingBusinessInstallCarSumList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr)
        {

            List<InstallEntity> queryInstallList = new();
            List<CKSIMInfoEntity> queryCKSIMInfoList = new();
            List<InstallGroupInfoApi> installGroupInfoApiList = new();
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsersName = queryUsers.Select(x => x.RealName).ToList();
                queryInstallList = await _context.Install.Where(x => !x.IsDeleted && queryUsersName.Contains(x.Bussiness)).ToListAsync();
                if (startDateStr != "" && endDateStr != "")
                {
                    var startDate = DateTime.Parse(startDateStr);
                    var endDate = DateTime.Parse(endDateStr);
                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                else
                {
                    DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                    DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                    DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                    queryInstallList = queryInstallList.Where(x => Convert.ToDateTime(x.PlannedInstallationTime) >= startDate && Convert.ToDateTime(x.PlannedInstallationTime) <= endDate).ToList();
                }
                queryCKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted).ToListAsync();
            }

            var query = (from i in queryInstallList
                         join c in queryCKSIMInfoList on i.Id equals c.InstallID
                         select new 
                         {
                             i.Bussiness,
                             c
                         });

            foreach (var item in belongingBusinessIdArray)
            {
                var RealName = queryUsers.Where(x => x.Id == item).FirstOrDefault().RealName;
                InstallGroupInfoApi installGroupInfoApiEntity = new InstallGroupInfoApi
                {
                    name = RealName,
                    bussinessId = item,
                    installcars = query.Where(x => x.Bussiness == RealName).Count()
                };

                installGroupInfoApiList.Add(installGroupInfoApiEntity);
            }

            return installGroupInfoApiList;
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
        /// 获取所有用户信息
        /// </summary>
        public async Task<List<UserDto>> GetBusinessNameList()
        {
            List<UserDto> userDtoList = new();
            var queryUserList = await _context.Users.Where(x => !x.IsDeleted).ToListAsync();
            foreach (var item in queryUserList)
            {
                UserDto userDto = new();
                userDto.Id = item.Id;
                userDto.RealName = item.RealName;
                userDtoList.Add(userDto);
            }

            return userDtoList;
        }

        /// <summary>
        /// 获取所有客户信息
        /// </summary>
        public async Task<List<CustomerArchivesDto>> GetCustomerUnitList()
        {
            List<CustomerArchivesDto> customerArchivesDtoList = new();
            var queryUserList = await _context.CustomerArchives.Where(x => !x.IsDeleted).ToListAsync();
            foreach (var item in queryUserList)
            {
                CustomerArchivesDto customerArchivesDto = new();
                customerArchivesDto.Id = item.Id;
                customerArchivesDto.CustomerUnit = item.CustomerUnit;
                customerArchivesDtoList.Add(customerArchivesDto);
            }

            return customerArchivesDtoList;
        }
    }
}
