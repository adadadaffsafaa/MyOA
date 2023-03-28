using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.InstallManage;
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

namespace JC.Core.Services.AppServices.Api.InstallManage
{
    public class InstallManageService : IInstallManageService
    {
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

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
        /// 添加安装单-获取当前登录用户
        /// <param name="userId">用户id</param>
        /// </summary>
        public async Task<string> GetUsersName(string userId)
        {
            string userName = "";
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == userId).FirstOrDefaultAsync();

            if(queryUsers != null)
            {
                userName = queryUsers.RealName;
            }
            return userName;
        }

        /// <summary>
        /// 添加安装单-获取所有用户信息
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
        /// 添加安装单-获取所有客户信息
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

        /// <summary>
        /// 添加安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddInstallForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                var installEntity = await AddInstallEntity(apiInstallFormFilters);
                if (installEntity.Id != null)
                {
                    var entities = _context.parts.Where(x => !x.IsDeleted && x.InstallID == installEntity.Id);
                    entities.ForEach(item => item.IsDeleted = true);

                    if (apiInstallFormFilters.EquipmentNameStr != "" && apiInstallFormFilters.EquipmentNumStr != "")
                    {
                        AddPartsEntity(installEntity, "设备", apiInstallFormFilters.EquipmentNameStr, apiInstallFormFilters.EquipmentNumStr);
                    }
                    if (apiInstallFormFilters.RoutineFittingsNameStr != "" && apiInstallFormFilters.RoutineFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "常规配件", apiInstallFormFilters.RoutineFittingsNameStr, apiInstallFormFilters.RoutineFittingsNumStr);
                    }
                    if (apiInstallFormFilters.CameraFittingsNameStr != "" && apiInstallFormFilters.CameraFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "摄像头配件", apiInstallFormFilters.CameraFittingsNameStr, apiInstallFormFilters.CameraFittingsNumStr);
                    }
                    if (apiInstallFormFilters.StorageFittingsNameStr != "" && apiInstallFormFilters.StorageFittingsNumStr != "")
                    {
                        AddPartsEntity(installEntity, "存储配件", apiInstallFormFilters.StorageFittingsNameStr, apiInstallFormFilters.StorageFittingsNumStr);
                    }

                    await AddCKSIMInfo(apiInstallFormFilters, installEntity);
                }
                transaction.Commit();
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加安装单-添加新装单
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        private async Task<InstallEntity> AddInstallEntity(ApiInstallFormFilters api)
        {
            var queryInstallList = await _context.Install.Where(x => x.Id == api.Id && !x.IsDeleted).ToListAsync();
            InstallEntity installEntity = new();
            if (queryInstallList.Count == 0)
            {
                var queryUsers = await _context.Users.Where(x => x.Id == api.UserId).FirstOrDefaultAsync();
                string usersName = "";
                if (queryUsers != null)
                {
                    usersName = queryUsers.RealName;
                }

                installEntity.Bussiness = api.Business;
                installEntity.BusinessId = api.BusinessId;
                installEntity.CostomerName = api.CostomerName;
                installEntity.ContactTel = api.ContactTel;
                installEntity.Costomerunit = api.CustomerUnit;
                installEntity.InstallArea = api.InstallArea;
                installEntity.InstallAddress = api.InstallAddress;
                installEntity.CostomerType = api.CostomerType;
                installEntity.InstallationMode = api.InstallAtionMode;
                installEntity.InstallationStandard = api.InstallAtionStandard;
                installEntity.SiteRequirements = api.SiteRequireMents;
                installEntity.CustomerPayment = api.CustomerPayment;
                if (!string.IsNullOrEmpty(api.CollectingAmount) && !string.IsNullOrEmpty(api.CollectingAmount))
                {
                    installEntity.CollectingAmount = Convert.ToDecimal(api.CollectingAmount);
                }
                installEntity.IsTakeProve = api.IsTakeProve == "是";
                installEntity.IsTakeContract = api.IsTakeContract == "是";
                installEntity.IsNeedTurnTheNet = api.IsNeedTurnThenet == "是";
                installEntity.IsCollectFreightInfo = api.IsCollectFreightInfo == "是";
                installEntity.PlannedInstallationTime = Convert.ToDateTime(api.PlannedInstallAtionTime);
                installEntity.InstalledQuantity = Convert.ToInt32(api.InstallEdQuanTity);
                installEntity.Attention = api.Attention;
                installEntity.OnThePlatform = api.OnthePlatform;
                installEntity.ServiceFee = Convert.ToDecimal(api.ServiceFee);
                installEntity.ServiceFeeUnit = api.ServiceFeeUnit;
                installEntity.PaymentMode = api.PayMentMode;
                installEntity.InstallFee = Convert.ToDecimal(api.InstallFee);
                installEntity.YNTechnologyScene = api.YnTechnologyScene == "是" ;
                installEntity.YNCKStockUp = api.YnckStockUp == "是";
                installEntity.CarType = api.CarType;
                installEntity.Init();
                installEntity.Id = api.Id;
                installEntity.OaOperator = usersName;
                installEntity.Creator = usersName;
                installEntity.Ordertime = installEntity.CreateDateTime;
                installEntity.BusinessId = api.UserId;
                installEntity.IsStock = "未备货";
                installEntity.IsdistributeLeaflets = "否";
                //新增单时初始化状态为“未阅”
                installEntity.YNConsult = "未阅";
                //默认数量正常
                installEntity.NumberYNAbnormal = "数量正常";
                //数据来源：钉钉系统
                installEntity.DataSource = DataSourceType.DingTalk;

                var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == installEntity.InstallArea);
                if (area != null)
                {
                    installEntity.xJAreaName = area.XJAreaName;
                }

                //是否上平台
                if (installEntity.OnThePlatform == "是")
                {
                    installEntity.NewAndOldCostomer = api.NewAndOldCostomer;
                    installEntity.NewAccount = api.NewAccount;
                    installEntity.SubjectionMotorcade = api.SubjectionMotoRcade;
                    installEntity.VehicleContact = api.VehicleContact;
                    installEntity.PlatformName = api.PlatFormName;
                    installEntity.PlatformRequirement = api.PlatformRequirement;
                }


                _context.Install.Add(installEntity);
            }
            return installEntity;
        }

        /// <summary>
        /// 添加安装单-添加新装单的配件
        /// </summary>
        /// <param name="partsType">配件类型</param>
        /// <param name="nameStr">配件名字字符串</param>
        /// <param name="numStr">配件数量字符串</param>
        /// <returns></returns>

        private void AddPartsEntity(InstallEntity installEntity, string partsType, string nameStr, string numStr)
        {

            var nameStrArray = nameStr.Split(",");
            var numStrArray = numStr.Split(",");

            List<partsEntity> partsEntityList = new();

            if (installEntity.YNCKStockUp)
            {
                for (var i=0;i<nameStrArray.Length; i++)
                {
                    partsEntity parts = new();
                    parts.Init();
                    parts.Creator = installEntity.Creator;
                    parts.InstallID = installEntity.Id;
                    parts.PartsName = nameStrArray[i];
                    parts.PartsNum = numStrArray[i];
                    parts.PartsType = partsType;
                    parts.DataSource = DataSourceType.DingTalk;

                    partsEntityList.Add(parts);
                }
                 _context.parts.AddRange(partsEntityList);
            }
        }

        /// <summary>
        /// 添加安装单-添加CKSIMInfo
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <param name="installEntity">新装单数据</param>
        /// <returns></returns>
        private async Task AddCKSIMInfo(ApiInstallFormFilters api, InstallEntity installEntity)
        {
            var usedCarArray = api.UsedCarStr.Split(",");
            var carNumArray = api.CarNumStr.Split(",");
            var ownerPhoneArray = api.OwnerPhoneStr.Split(",");
            var frameNumBerArray = api.FrameNumBerStr.Split(",");
            var equipmentIdArray = api.EquipmentIdStr.Split(",");
            var carInfoiscompleteArray = api.CarInfoiscompleteStr.Split(",");
            var zlsfbqArray = api.ZlsfbqStr.Split(",");

            List<CKSIMInfoEntity> cKSIMInfoEntityList = new();

            for (var i = 0; i < usedCarArray.Length; i++)
            {
                CKSIMInfoEntity cksiminfo = new();
                cksiminfo.Init();
                cksiminfo.Creator = installEntity.Creator;
                cksiminfo.InstallID = installEntity.Id;
                cksiminfo.UsedCar = usedCarArray[i] == "空" ? "" : usedCarArray[i];
                cksiminfo.CarNum = carNumArray[i] == "空" ? "" : carNumArray[i];
                cksiminfo.OwnerPhone = ownerPhoneArray[i] == "空" ? "" : ownerPhoneArray[i];
                cksiminfo.FrameNumber = frameNumBerArray[i] == "空" ? "" : frameNumBerArray[i];
                cksiminfo.EquipmentID = equipmentIdArray[i] == "空" ? "" : equipmentIdArray[i];
                cksiminfo.CarInfoISComplete = carInfoiscompleteArray[i] == "是";
                cksiminfo.ZLSFBQ = zlsfbqArray[i] == "是";
                cksiminfo.JFSFWCAZ = "未完成";
                cksiminfo.JSYNComplete = "未结单";
                cksiminfo.XTYNExamine = GetXTYNExamine(api.OnthePlatform, api.YnTechnologyScene, carInfoiscompleteArray[i]);
                cksiminfo.YNPlatform = "否";
                cksiminfo.installLevel = "立即";
                cksiminfo.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));
                cksiminfo.DataSource = DataSourceType.DingTalk;

                cKSIMInfoEntityList.Add(cksiminfo);
            }

            if (cKSIMInfoEntityList.Count > 0)
            {
                _context.CKSIMInfo.AddRange(cKSIMInfoEntityList);
            }

            var basicInformationEntity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.CostomerUnit == installEntity.Costomerunit);
            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == installEntity.Bussiness); //获取业务负责人在用户表中的实体数据
            var departmentsEntityList =await _context.Departments.Where(x => !x.IsDeleted).ToListAsync();

            List<BasicInformationEntity> basicInformationEntityList = new();
            foreach (var item in cKSIMInfoEntityList)
            {
                if (item.XTYNExamine == "已审核")
                {
                    //安装模式是移装、平移、安装、对接+新安装、对接都进基础资料表
                    if (installEntity.InstallationMode == "移装" || installEntity.InstallationMode == "平移" || installEntity.InstallationMode == "安装" || installEntity.InstallationMode == "对接+新安装" || installEntity.InstallationMode == "对接")
                    {
                        var basicInformation = AddDateToBasicInformation(basicInformationEntity, userEntity, departmentsEntityList, installEntity, item);
                        basicInformationEntityList.Add(basicInformation);
                    }
                }
            }

            if (basicInformationEntityList.Count > 0)
            {
                _context.BasicInformation.AddRange(basicInformationEntityList);
            }
        }

        /// <summary>
        /// 添加安装单-新装结单--安装模式为移装、平移、安装、对接+新安装、对接的数据，添加到基础资料表
        /// </summary>
        /// <param name="basicInformationEntity">基础资料数据</param>
        /// <param name="userEntity">用户表数据</param>
        /// <param name="departmentsEntityList">公司表数据</param>
        /// <param name="installEntity">新装单数据</param>
        /// <param name="CKSIMInfo">仓库SIM数据</param>
        /// <returns></returns>
        private BasicInformationEntity AddDateToBasicInformation(BasicInformationEntity basicInformationEntity, UserEntity userEntity, List<DepartmentEntity> departmentsEntityList, InstallEntity installEntity, CKSIMInfoEntity CKSIMInfo)
        {
            BasicInformationEntity basicInformation = new();
            try
            {
                string firstSignerId = null; //第一签约人ID
                string departmentId = null; //部门ID
                string departmentName = null; //部门名称
                string businessId = null; //业务负责人ID
                string business = installEntity.Bussiness; //业务负责人姓名

                if (null != userEntity)
                {
                    businessId = userEntity.Id;
                    departmentId = userEntity.DepartmentId;
                }

                //第一签约人默认为安装任务中业务负责人、第一签约时默认间为此任务中安装日期
                firstSignerId = businessId;
                string firstSigner = installEntity.Bussiness; //第一签约人姓名
                DateTime? firstSigningTime = installEntity.PlannedInstallationTime; //第一签约时间

                //客户单位在基础资料中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间
                if (null != basicInformationEntity && installEntity.CarType == "行业车")
                {
                    firstSignerId = basicInformationEntity.FirstSignerId;
                    firstSigner = basicInformationEntity.FirstSigner;
                    firstSigningTime = basicInformationEntity.FirstSigningTime;
                }

                if (!string.IsNullOrEmpty(departmentId))
                {
                    var departmentsEntity = departmentsEntityList.FirstOrDefault(x => x.Id == departmentId);
                    if (null != departmentsEntity)
                        departmentName = departmentsEntity.Name;
                }

                basicInformation.Init();
                basicInformation.Creator = installEntity.Creator;
                basicInformation.InstallId = installEntity.Id;
                basicInformation.CKSIMInfoId = CKSIMInfo.Id;
                basicInformation.CarNum = CKSIMInfo.CarNum;
                basicInformation.CarNum_query = CKSIMInfo.CarNum == null ? "" : Regex.Replace(CKSIMInfo.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                basicInformation.SecondCarNum = CKSIMInfo.SecondCarNum;
                basicInformation.SelfMadeNumber = CKSIMInfo.SelfNumbering;
                //去掉客户名称中的空格、回车、tab以及空行
                basicInformation.CostomerUnit = installEntity.Costomerunit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                basicInformation.CostomerType = installEntity.CostomerType;
                basicInformation.SimID = CKSIMInfo.SimNumber;
                basicInformation.TerminalID = CKSIMInfo.EquipmentID;
                basicInformation.FrameNumber = CKSIMInfo.FrameNumber;
                basicInformation.MotorCade = installEntity.SubjectionMotorcade;
                basicInformation.EquipmentName = CKSIMInfo.CKSimEquipment;
                basicInformation.InstallDate = CKSIMInfo.installTime;
                basicInformation.DepartmentId = departmentId;
                basicInformation.DepartmentName = departmentName;
                basicInformation.BusinessId = businessId;
                basicInformation.Business = business;
                basicInformation.EntryBusinessId = businessId;
                basicInformation.EntryBusiness = business;
                basicInformation.FirstSignerId = firstSignerId;
                basicInformation.FirstSigner = firstSigner;
                basicInformation.FirstSigningTime = firstSigningTime;
                basicInformation.PlatformType = installEntity.PlatformName;
                basicInformation.ThisTimePayDate = null;
                basicInformation.NextTimePayDate = firstSigningTime;
                basicInformation.LastPayDate = null;
                basicInformation.UseState = "在网";
                basicInformation.UseStateDate = null;
                basicInformation.ContactMode = null;
                basicInformation.MarketFee = null;
                basicInformation.IsRead = false;
                basicInformation.Remarks = "";
                basicInformation.InstallationMode = installEntity.InstallationMode;//安装模式
                basicInformation.ServiceFee = installEntity.ServiceFee;//服务费
                basicInformation.ServiceFeeUnit = installEntity.ServiceFeeUnit;//服务费单位
                basicInformation.PaymentMode = installEntity.PaymentMode;//缴费方式
                basicInformation.InstallFee = installEntity.InstallFee;//安装费
                basicInformation.CarType = installEntity.CarType;
                basicInformation.DataSource = DataSourceType.DingTalk;
            }
            catch (Exception ex)
            {
                log.Error("新装自动流转到基础资料：" + ex.Message);
            }

            return basicInformation;
        }

        /// <summary>
        /// 添加安装单-获取协调审核状态
        /// </summary>
        /// <param name="onthePlatform">是否上平台</param>
        /// <param name="ynTechnologyScene">是否需要技术到现场</param>
        /// <param name="carInfoiscomplete">车辆资料是否齐全</param>
        /// <returns></returns>
        private static string GetXTYNExamine(string onthePlatform, string ynTechnologyScene, string carInfoiscomplete)
        {
            if (onthePlatform == "是" && ynTechnologyScene == "否" && carInfoiscomplete == "是")
                return "已审核";

            return "未审核";
        }

        /// <summary>
        /// 添加维护单-查询异常车辆集合
        /// </summary>        
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        public async Task<List<MaintainDataDto>> GetCarNumList(string carNumStr, string customerUnit)
        {
            List<string> motorCadeInfoIdList =new();
            List<string> xJUserIdList = new();
            List<MaintainDataDto> maintainDataDtoList = new();

            var carAbnormalList = await _context.CarAbnormal.Where(x => !x.IsDeleted ).Select(x=> new { x.CarNum,x.MotorCadeInfoId}).ToListAsync();

            if (carNumStr.IsNotBlank())
            {
                carAbnormalList = carAbnormalList.Where(x => x.CarNum.Contains(carNumStr)).ToList();
            }

            foreach(var item in carAbnormalList)
            {
                motorCadeInfoIdList.Add(item.MotorCadeInfoId);
            }

            var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && motorCadeInfoIdList.Contains(x.Id)).Select(x=> new {x.Id,x.XJUserId }).ToListAsync();

            foreach (var item in motorCadeInfoList)
            {   
                xJUserIdList.Add(item.XJUserId);
            }

            var xJUserList = await _context.XJUser.Where(x => !x.IsDeleted && xJUserIdList.Contains(x.Id)).Select(x=>new {x.Id,x.CostomerName }).ToListAsync();

            foreach(var item in carAbnormalList)
            {
                var motorCadeInfo = motorCadeInfoList.Where(x => x.Id == item.MotorCadeInfoId).FirstOrDefault();
                var xJUser = xJUserList.Where(x => x.Id == motorCadeInfo.XJUserId).FirstOrDefault();
                MaintainDataDto maintainDataDto = new();
                maintainDataDto.CarNum = item.CarNum;
                if(xJUser != null)
                {
                    maintainDataDto.CostomerName = xJUser.CostomerName;
                }
                if (customerUnit.IsNotBlank() ) //用于前端选择客户后，筛选出该客户名称下的车牌
                {
                    if (maintainDataDto.CostomerName == customerUnit)
                    {
                        maintainDataDtoList.Add(maintainDataDto);
                    }
                }
                else //前端没有选择客户时，查出所有车牌
                {
                    maintainDataDtoList.Add(maintainDataDto);
                }
            }

            return maintainDataDtoList;

        }

        /// <summary>
        /// 添加维护单-查询异常车辆的客户集合
        /// </summary>        
        /// <returns></returns>
        public async Task<List<MaintainDataDto>> GetCostomerNameList()
        {
            List<string> motorCadeInfoIdList = new();
            List<string> xJUserIdList = new();
            List<MaintainDataDto> maintainDataDtoList = new();

            var carAbnormalList = await _context.CarAbnormal.Where(x => !x.IsDeleted).Select(x => new { x.MotorCadeInfoId }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                motorCadeInfoIdList.Add(item.MotorCadeInfoId);
            }

            var motorCadeInfoList = await _context.MotorCadeInfo.Where(x => !x.IsDeleted && motorCadeInfoIdList.Contains(x.Id)).Select(x => new { x.Id, x.XJUserId }).ToListAsync();

            foreach (var item in motorCadeInfoList)
            {
                xJUserIdList.Add(item.XJUserId);
            }

            var xJUserList = await _context.XJUser.Where(x => !x.IsDeleted && xJUserIdList.Contains(x.Id)).Select(x => new { x.Id, x.CostomerName }).ToListAsync();

            foreach (var item in carAbnormalList)
            {
                var motorCadeInfo = motorCadeInfoList.Where(x => x.Id == item.MotorCadeInfoId).FirstOrDefault();
                var xJUser = xJUserList.Where(x => x.Id == motorCadeInfo.XJUserId).FirstOrDefault();
                MaintainDataDto maintainDataDto = new();
                if (xJUser != null)
                {
                    maintainDataDto.CostomerName = xJUser.CostomerName;
                }
                maintainDataDtoList.Add(maintainDataDto);
            }

            maintainDataDtoList = maintainDataDtoList.GroupBy(x => x.CostomerName).Select(x => x.First()).ToList();

            return maintainDataDtoList;

        }

        /// <summary>
        ///// 添加维护单-异常车牌号对应联系人的联系电话
        /// </summary>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="thisContact">本次联系人</param>
        /// <returns></returns>
        public async Task<string> GetThisDriverTel(string carNumStr,string thisContact)
        {
            var queryList_CarAbnormal =await _context.CarAbnormal.Where(item => !item.IsDeleted && item.CarNum == carNumStr).FirstOrDefaultAsync();

            List<MaintainDataDto> maintainDataDtoList = new();
            //电话号码
            var TelNumber = "";
            if (queryList_CarAbnormal == null)
            {
                //当手机为空时，返回空字符串即可。
                TelNumber = "";

            }
            else
            {
                var queryList__MotorCadeInfo =await _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == queryList_CarAbnormal.MotorCadeInfoId).FirstOrDefaultAsync();
                var queryList__XJUser =await _context.XJUser.Where(item => !item.IsDeleted && item.Id == queryList__MotorCadeInfo.XJUserId).FirstOrDefaultAsync();
                var queryList__CarInfo =await _context.CarInfo.Where(item => !item.IsDeleted && item.CarNum == queryList_CarAbnormal.CarNum).FirstOrDefaultAsync();

                //进行标识判断
                if (thisContact == "车队")
                {
                    if (queryList__MotorCadeInfo != null)
                    {
                        TelNumber = queryList__MotorCadeInfo.MotorCadeTel;
                    }
                }
                if (thisContact == "老板")
                {
                    if (queryList__XJUser != null)
                    {
                        TelNumber = queryList__XJUser.BossTel;
                    }
                }
                if (thisContact == "司机")
                {
                    if (queryList__CarInfo != null)
                    {
                        TelNumber = queryList__CarInfo.DriverTel;
                    }
                }
            }

            return TelNumber;
        }

        /// <summary>
        /// 添加维护单-该车辆是否已经存在维护单了
        /// </summary>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        public async Task<bool> CarNumIsExistMainTainFormParams(string carNumStr)
        {
            bool isCarNum = false;

            var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.CarNum == carNumStr).FirstOrDefaultAsync();

            if(queryMaintainData != null)
            {
                isCarNum = true;
            }

            return isCarNum;
        }

        /// <summary>
        /// 添加维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddMainTainForm(ApiInstallFormFilters apiInstallFormFilters)
        {
            var queryMaintainData = await _context.MaintainData.Where(x => !x.IsDeleted && x.Id == apiInstallFormFilters.Id).FirstOrDefaultAsync();

            if (queryMaintainData == null) //防止重复点击多次导致添加多个单
            {
                var queryUsers = await _context.Users.Where(x =>!x.IsDeleted && x.Id == apiInstallFormFilters.UserId).FirstOrDefaultAsync();
                MaintainDataEntity maintainDataEntity = new();
                maintainDataEntity.Init();
                maintainDataEntity.Id = apiInstallFormFilters.Id;
                if(queryUsers != null)
                {
                    maintainDataEntity.Creator = queryUsers.RealName;
                    maintainDataEntity.Recorder = queryUsers.RealName;
                }
                maintainDataEntity.CarNum = apiInstallFormFilters.CarNumStr;
                maintainDataEntity.CostomerName = apiInstallFormFilters.CustomerUnit;
                maintainDataEntity.thisDriverTel = apiInstallFormFilters.ThisDriverTel;
                maintainDataEntity.ThisContact = apiInstallFormFilters.ThisContact;
                maintainDataEntity.AbnormalType = apiInstallFormFilters.AbnormalType;
                maintainDataEntity.Remarks = apiInstallFormFilters.Remarks;
                maintainDataEntity.RecorderTime = DateTime.Now.ToString();
                await _context.MaintainData.AddAsync(maintainDataEntity);
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
