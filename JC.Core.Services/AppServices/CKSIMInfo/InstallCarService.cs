using AutoMapper;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using System.Data;
using Jcts.Core.Infrastructure.Utilities;
using JC.Core.Models;
using JC.Core.Models.Filters.Install;
using System.IO;
using JC.Core.Interfaces.Install;

namespace JC.Core.Services.AppServices.CKSIMInfo
{
    public class InstallCarService : IInstallCarService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IInstallService _install;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallCarService(MySQLContext context, IMapper mapper, IInstallService install)
        {
            _mapper = mapper;
            _context = context;
            _install = install;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CKSIMInfoDto> FindAsync(string id)
        {
            var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CKSIMInfoEntity, CKSIMInfoDto>(entity);
            return dto;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallCKSIMInfoDto>> SearchAsync(CKSIMInfoFilters filters)
        {
            var query = from i in _context.Install
                        join c in _context.CKSIMInfo on i.Id equals c.InstallID
                        where !i.IsDeleted && !c.IsDeleted && c.XTYNExamine == "已审核"
                        select new InstallCKSIMInfoDto
                        {
                            Id = c.Id,
                            CreateDateTime = i.CreateDateTime,
                            Ordertime = i.Ordertime,
                            OaOperator = i.OaOperator,
                            CarNum = c.CarNum,
                            SimNumber = c.SimNumber,
                            EquipmentID = c.EquipmentID,
                            FrameNumber = c.FrameNumber,
                            Bussiness = i.Bussiness,
                            Costomerunit = i.Costomerunit,
                            CKEquipment = c.CKSimEquipment,
                            CKEquipmentNumber = c.CKSimEquipmentNumber,
                            CKRegularAccessories = c.RegularAccessories,
                            CKCameraAccessories = c.CameraAccessories,
                            CKStorageAccessories = c.StorageAccessories,
                            CKRegularAccessoriesNumber = c.RegularAccessoriesNumber,
                            CKCameraAccessoriesNumber = c.CameraAccessoriesNumber,
                            CKStorageAccessoriesNumber = c.StorageAccessoriesNumber,
                            InstallersPeople = c.InstallersPeople,
                            XMPerson = c.XMPerson,
                            TechnicalService = c.TechnicalService,
                            InstallID = c.InstallID,
                            UpperPlatform = c.UpperPlatform,
                            JFCompleteTime = c.JFCompleteTime,
                            JFCompleteTimestring = c.JFCompleteTime != null ? Convert.ToDateTime(c.JFCompleteTime).ToString("yyyy-MM-dd") : ""
                        };

            if (filters.equipment.IsNotBlank())
            {
                query = query.Where(x => x.CKEquipment.Contains(filters.equipment));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentID.Contains(filters.equipmentID));
            }
            if (filters.frameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.frameNumber));
            }
            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.ordertime != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime);
            }
            if (filters.ordertime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.ordertime_end).AddDays(1).ToString("yyyy-MM-dd").ToString()).AddSeconds(-1);
                query = query.Where(x => x.Ordertime <= end);
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            if (filters.workMan.IsNotBlank())
            {
                query = query.Where(x => x.InstallersPeople.Contains(filters.workMan));
            }
            if (filters.upperPlatform != null)
            {
                query = query.Where(x => x.UpperPlatform >= filters.upperPlatform);
            }
            if (filters.upperPlatform_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.upperPlatform_end).AddDays(1).ToString("yyyy-MM-dd").ToString()).AddSeconds(-1);
                query = query.Where(x => x.UpperPlatform <= end);
            }
            if (filters.jfCompleteTime != null)
            {
                query = query.Where(x => x.JFCompleteTime >= filters.jfCompleteTime);
            }
            if (filters.jfCompleteTime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.jfCompleteTime_end).AddDays(1).ToString("yyyy-MM-dd").ToString()).AddSeconds(-1);
                query = query.Where(x => x.JFCompleteTime <= end);
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallCKSIMInfoDto
            {
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Ordertime = x.Ordertime,
                OaOperator = x.OaOperator,
                CarNum = x.CarNum,
                SimNumber = x.SimNumber,
                EquipmentID = x.EquipmentID,
                FrameNumber = x.FrameNumber,
                Bussiness = x.Bussiness,
                Costomerunit = x.Costomerunit,
                CKEquipment = x.CKEquipment,
                CKEquipmentNumber = x.CKEquipmentNumber,
                CKRegularAccessories = x.RegularAccessories,
                CKCameraAccessories = x.CameraAccessories,
                CKStorageAccessories = x.StorageAccessories,
                CKRegularAccessoriesNumber = x.RegularAccessoriesNumber,
                CKCameraAccessoriesNumber = x.CameraAccessoriesNumber,
                CKStorageAccessoriesNumber = x.StorageAccessoriesNumber,
                InstallersPeople = x.InstallersPeople,
                XMPerson = x.XMPerson,
                TechnicalService = x.TechnicalService,
                InstallID = x.InstallID,
                UpperPlatform = x.UpperPlatform,
                JFCompleteTime = x.JFCompleteTime,
                JFCompleteTimestring = x.JFCompleteTime != null ? Convert.ToDateTime(x.JFCompleteTime).ToString("yyyy-MM-dd") : ""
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
            return new PagedResult<InstallCKSIMInfoDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 计算计划/实际安装数量合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(InstallFilters filters)
        {
            var resultStr = "";
            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete == "是");

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerType.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }

            if (filters.installArea.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.ptStartTime != null)
            {
                query = query.Where(x => x.PtStartTime >= filters.ptStartTime);
            }
            if (filters.ptStartTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ptStartTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.PtStartTime <= aa);
            }
            if (filters.ordertime != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime);
            }
            if (filters.ordertime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ordertime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.Ordertime <= aa);
            }

            var result = await query.ToListAsync();
            if (null != result && result.Count > 0)
            {
                resultStr += "  计划安装数量合计：" + "<font style='color:#f00;'>" + result.Select(x => x.PlanInstalledQuantity).Sum() + "</font>";
                resultStr += " &nbsp;&nbsp; 实际安装数量合计：" + "<font style='color:#f00;'>"+ result.Select(x => x.InstalledQuantity).Sum()+ "</font>";
            }
            return resultStr;
        }

            /// <summary>
            /// 分页搜索
            /// </summary>
            /// <param name="filters">查询过滤参数</param>
            /// <returns></returns>
            public async Task<PagedResult<InstallDto>> SearchAsynchistory(InstallFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallDto>(1, 0);
            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete == "是");

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerType.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }

            if (filters.installArea.IsNotBlank())
            {
                //query = query.Where(x => x.InstallArea.Contains(filters.installArea));
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.ptStartTime != null)
            {

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) >= filters.startInstallationTime);
                query = query.Where(x => x.PtStartTime >= filters.ptStartTime);
            }
            if (filters.ptStartTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ptStartTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                //query = query.Where(x => DateTime.Parse(x.StartInstallationTime.Value.ToString("yyyy-MM-dd")) <= aa);
                query = query.Where(x => x.PtStartTime <= aa);
            }
            if (filters.ordertime != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime);
            }
            if (filters.ordertime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ordertime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);


                query = query.Where(x => x.Ordertime <= aa);
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallDto
            {
                Bussiness = x.Bussiness,
                CostomerName = x.CostomerName,
                ContactTel = x.ContactTel,
                Costomerunit = x.Costomerunit,
                InstallArea = x.InstallArea,
                InstallAddress = x.InstallAddress,
                CostomerType = x.CostomerType,
                Equipment = x.Equipment,
                RegularAccessories = x.RegularAccessories,
                CameraAccessories = x.CameraAccessories,
                StorageAccessories = x.StorageAccessories,
                InstallationMode = x.InstallationMode,
                InstallationStandard = x.InstallationStandard,
                SiteRequirements = x.SiteRequirements,
                CustomerPayment = x.CustomerPayment,
                StartInstallationTimestring = x.StartInstallationTime != null ? Convert.ToDateTime(x.StartInstallationTime).ToString("yyyy-MM-dd") : "",
                PtStartTimestring = x.PtStartTime != null ? Convert.ToDateTime(x.PtStartTime).ToString("yyyy-MM-dd") : "",
                PlannedInstallationTime = x.PlannedInstallationTime,
                PlannedInstallationTimeString = Convert.ToDateTime(x.PlannedInstallationTime).ToString("yyyy-MM-dd"),//计划安装时间string
                InstalledQuantity = x.InstalledQuantity,
                Attention = x.Attention,
                XZRemarks = x.XZRemarks,
                XZISTH = x.XZISTH,
                EquipmentNumber = x.EquipmentNumber,
                RegularAccessoriesNumber = x.RegularAccessoriesNumber,
                CameraAccessoriesNumber = x.CameraAccessoriesNumber,
                StorageAccessoriesNumber = x.StorageAccessoriesNumber,
                PlannedCSTime = x.PlannedCSTime,
                CompleteStock = x.CompleteStock,
                ExpectedArrivalTime = x.ExpectedArrivalTime,
                CKRemarks = x.CKRemarks,
                CKISTH = x.CKISTH,
                NewAndOldCostomer = x.NewAndOldCostomer,
                NewAccount = x.NewAccount,
                JoinAccount = x.JoinAccount,
                JoinPlatform = x.JoinPlatform,
                SubjectionMotorcade = x.SubjectionMotorcade,
                FrameNumber = x.FrameNumber,
                PlanInstalledQuantity = x.PlanInstalledQuantity,
                StartInstallationTime = x.StartInstallationTime,

                Ordertime = x.Ordertime,
                Ordertimestring = Convert.ToDateTime(x.Ordertime).ToString("yyyy-MM-dd"),//下单时间string
                followup = x.followup,
                Historicalfollowup = x.Historicalfollowup,
                IsStock = x.IsStock,
                IsdistributeLeaflets = x.IsdistributeLeaflets,
                OnThePlatform = x.OnThePlatform,
                PTRemarks = x.PTRemarks,
                PTISTH = x.PTISTH,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted
            });

            return _install.SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallCKSIMInfoDto> SelectProcessFindAsync(string id)
        {
            var cksiminfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == id);
            var installentity = await _context.Install.FirstOrDefaultAsync(u => u.Id == cksiminfoentity.InstallID);
            //var dto = _mapper.Map<InstallEntity, InstallCKSIMInfoDto>(installentity);
            InstallCKSIMInfoDto dto = new InstallCKSIMInfoDto();
            dto.Id = cksiminfoentity.Id;
            dto.OaOperator = installentity.OaOperator;
            dto.Ordertime = installentity.Ordertime;
            dto.Bussiness = installentity.Bussiness;
            dto.CostomerName = installentity.CostomerName;
            dto.ContactTel = installentity.ContactTel;
            dto.Costomerunit = installentity.Costomerunit;
            dto.InstallArea = installentity.InstallArea;
            dto.InstallAddress = installentity.InstallAddress;
            dto.CostomerType = installentity.CostomerType;
            //dto.Equipment = installentity.Equipment;
            //dto.RegularAccessories = installentity.RegularAccessories;
            //dto.CameraAccessories = installentity.CameraAccessories;
            //dto.StorageAccessories = installentity.StorageAccessories;
            //dto.EquipmentNumber = installentity.EquipmentNumber;
            //dto.RegularAccessoriesNumber = installentity.RegularAccessoriesNumber;
            //dto.CameraAccessoriesNumber = installentity.CameraAccessoriesNumber;
            //dto.StorageAccessoriesNumber = installentity.StorageAccessoriesNumber;
            dto.InstallationMode = installentity.InstallationMode;
            dto.InstallationStandard = installentity.InstallationStandard;
            dto.SiteRequirements = installentity.SiteRequirements;
            dto.CustomerPayment = installentity.CustomerPayment;
            dto.Attention = installentity.Attention;


            dto.NewAndOldCostomer = installentity.NewAndOldCostomer;
            dto.NewAccount = installentity.NewAccount;
            dto.JoinAccount = installentity.JoinAccount;
            dto.JoinPlatform = installentity.JoinPlatform;
            dto.SubjectionMotorcade = installentity.SubjectionMotorcade;

            dto.PlanInstalledQuantity = installentity.PlanInstalledQuantity;
            //entity.StartInstallationTime = dto.StartInstallationTime;
            //entity.StartInstallationTimestring = dto.StartInstallationTimestring;

            dto.PlatformRequirement = installentity.PlatformRequirement;
            dto.VehicleContact = installentity.VehicleContact;
            dto.followup = installentity.followup;
            dto.Historicalfollowup = installentity.Historicalfollowup;
            //entity.IsStock = dto.IsStock;
            //entity.IsdistributeLeaflets = dto.IsdistributeLeaflets;
            //entity.OnThePlatform = dto.OnThePlatform;







            dto.PlannedInstallationTimeString = installentity.PlannedInstallationTime != null ? Convert.ToDateTime(installentity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";
            dto.CarNum = cksiminfoentity.CarNum;
            dto.EquipmentID = cksiminfoentity.EquipmentID;
            dto.SimNumber = cksiminfoentity.SimNumber;
            dto.OilNeedle = cksiminfoentity.OilNeedle;
            dto.FrameNumber = cksiminfoentity.FrameNumber;
            //dto.Equipment = cksiminfoentity.Equipment;
            //dto.Equipment = cksiminfoentity.Equipment;
            //dto.Equipment = cksiminfoentity.Equipment;
            dto.OaOperator = installentity.OaOperator;
            dto.XTYNExamine = cksiminfoentity.XTYNExamine;
            dto.Ordertimestring = installentity.Ordertime != null ? Convert.ToDateTime(installentity.Ordertime).ToString("yyyy-MM-dd") : "";
            dto.CkOperator = cksiminfoentity.CkOperator;
            dto.CkCompleteTimestring = cksiminfoentity.CkCompleteTime != null ? Convert.ToDateTime(cksiminfoentity.CkCompleteTime).ToString("yyyy-MM-dd") : "";
            dto.PdCoordinate = cksiminfoentity.PdCoordinate;
            dto.XTDistributeLeafletsTimestring = cksiminfoentity.XTDistributeLeafletsTime != null ? Convert.ToDateTime(cksiminfoentity.XTDistributeLeafletsTime).ToString("yyyy-MM-dd") : "";
            dto.XMPerson = cksiminfoentity.XMPerson;
            dto.TechnicalService = cksiminfoentity.TechnicalService;
            dto.JFCompleteTimestring = cksiminfoentity.JFCompleteTime != null ? Convert.ToDateTime(cksiminfoentity.JFCompleteTime).ToString("yyyy-MM-dd") : "";
            dto.Coordinate = installentity.Coordinate;
            dto.JdDistributeLeafletsTimestring = installentity.JdDistributeLeafletsTime != null ? Convert.ToDateTime(installentity.JdDistributeLeafletsTime).ToString("yyyy-MM-dd") : "";
            dto.InstallersPeople = cksiminfoentity.InstallersPeople;
            dto.CollectionOrNot = cksiminfoentity.CollectionOrNot;
            dto.AmountCollected = Math.Round(Convert.ToDecimal(cksiminfoentity.AmountCollected), 2);
            dto.JFRemarks = cksiminfoentity.JFRemarks;
            dto.ShCompleteTimestring = cksiminfoentity.ShCompleteTime != null ? Convert.ToDateTime(cksiminfoentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
            dto.ShCoordinate = cksiminfoentity.ShCoordinate;
            dto.CKEquipment = cksiminfoentity.CKSimEquipment;
            dto.EquipmentModel = cksiminfoentity.EquipmentModel;
            dto.CKRegularAccessories = cksiminfoentity.CameraAccessories;
            dto.CKCameraAccessories = cksiminfoentity.RegularAccessories;
            dto.CKStorageAccessories = cksiminfoentity.StorageAccessories;
            dto.CKEquipmentNumber = cksiminfoentity.CKSimEquipmentNumber;
            dto.CKRegularAccessoriesNumber = cksiminfoentity.RegularAccessoriesNumber;
            dto.CKCameraAccessoriesNumber = cksiminfoentity.CameraAccessoriesNumber;
            dto.CKStorageAccessoriesNumber = cksiminfoentity.StorageAccessoriesNumber;
            dto.PTRemarks = installentity.PTRemarks;
            dto.PtOperator = cksiminfoentity.PtOperator;



            //-------读取配件表为查询数据来源------
            var partsSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "设备").ToList();
            var SBName = "";
            var SBNum = "";
            foreach (var item in partsSB)
            {
                SBName += item.PartsName + ",";
                SBNum += item.PartsNum + ",";
            }
            dto.Equipment = SBName;
            dto.EquipmentNumber = SBNum;

            var partsCGPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "常规配件").ToList();
            var CGPJName = "";
            var CGPJNum = "";
            foreach (var item in partsCGPJ)
            {
                CGPJName += item.PartsName + ",";
                CGPJNum += item.PartsNum + ",";
            }
            dto.RegularAccessories = CGPJName;
            dto.RegularAccessoriesNumber = CGPJNum;

            var partsSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "摄像头配件").ToList();
            var SXTPJName = "";
            var SXTPJNum = "";
            foreach (var item in partsSXTPJ)
            {
                SXTPJName += item.PartsName + ",";
                SXTPJNum += item.PartsNum + ",";
            }
            dto.CameraAccessories = SXTPJName;
            dto.CameraAccessoriesNumber = SXTPJNum;

            var partsCCSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "存储配件").ToList();
            var CCPJName = "";
            var CCPJNum = "";
            foreach (var item in partsSXTPJ)
            {
                CCPJName += item.PartsName + ",";
                CCPJNum += item.PartsNum + ",";
            }
            dto.StorageAccessories = CCPJName;
            dto.StorageAccessoriesNumber = CCPJNum;


            return dto;
        }

        /// <summary>
        /// 历史订单导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(InstallFilters filters)
        {

            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete == "是");

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerType.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }

            if (filters.installArea.IsNotBlank())
            {

                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.ptStartTime != null)
            {
                query = query.Where(x => x.PtStartTime >= filters.ptStartTime);
            }
            if (filters.ptStartTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ptStartTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);


                query = query.Where(x => x.PtStartTime <= aa);
            }
            if (filters.ordertime != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime);
            }
            if (filters.ordertime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ordertime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);


                query = query.Where(x => x.Ordertime <= aa);
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("上平台", typeof(string));
            dt.Columns.Add("上平台时间", typeof(string));
            dt.Columns.Add("业务负责人", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("安装区域", typeof(string));
            dt.Columns.Add("下单时间", typeof(string));
            dt.Columns.Add("计划安装数量", typeof(string));
            dt.Columns.Add("已安装数量", typeof(string));
            dt.Columns.Add("计划安装时间", typeof(string));
            dt.Columns.Add("开始安装时间", typeof(string));
            dt.Columns.Add("跟进历史情况", typeof(string));




            foreach (InstallEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["上平台"] = ve.OnThePlatform;

                if (ve.PtStartTime != null)
                    row["上平台时间"] = ve.PtStartTime.Value.ToString("yyyy-MM-dd");
                else
                    row["上平台时间"] = "";
                row["业务负责人"] = ve.Bussiness;
                row["客户名称"] = ve.CostomerName;
                row["客户类型"] = ve.CostomerType;
                row["安装区域"] = ve.InstallArea;

                if (ve.Ordertime != null)
                    row["下单时间"] = ve.Ordertime.Value.ToString("yyyy-MM-dd");
                else
                    row["下单时间"] = "";
                row["计划安装数量"] = ve.PlanInstalledQuantity;
                row["已安装数量"] = ve.InstalledQuantity;

                if (ve.PlannedInstallationTime != null)
                    row["计划安装时间"] = ve.PlannedInstallationTime.Value.ToString("yyyy-MM-dd");
                else
                    row["计划安装时间"] = "";

                if (ve.StartInstallationTime != null)
                    row["开始安装时间"] = ve.StartInstallationTime.Value.ToString("yyyy-MM-dd");
                else
                    row["开始安装时间"] = "";
                row["跟进历史情况"] = ve.Historicalfollowup;


                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + "\\wwwroot\\UploadFile\\历史安装任务资料.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "历史安装任务资料";//title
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
        /// 导出excel历史车辆
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcelcar(CKSIMInfoFilters filters)
        {
            var query = from i in _context.Install
                        join c in _context.CKSIMInfo on i.Id equals c.InstallID
                        where !i.IsDeleted && !c.IsDeleted && c.XTYNExamine == "已审核"
                        select new InstallCKSIMInfoDto
                        {
                            Id = c.Id,
                            CreateDateTime = i.CreateDateTime,
                            Ordertime = i.Ordertime,
                            OaOperator = i.OaOperator,
                            CarNum = c.CarNum,
                            SimNumber = c.SimNumber,
                            EquipmentID = c.EquipmentID,
                            FrameNumber = c.FrameNumber,
                            Bussiness = i.Bussiness,
                            Costomerunit = i.Costomerunit,
                            CKEquipment = c.CKSimEquipment,
                            CKEquipmentNumber = c.CKSimEquipmentNumber,
                            CKRegularAccessories = c.RegularAccessories,
                            CKCameraAccessories = c.CameraAccessories,
                            CKStorageAccessories = c.StorageAccessories,
                            CKRegularAccessoriesNumber = c.RegularAccessoriesNumber,
                            CKCameraAccessoriesNumber = c.CameraAccessoriesNumber,
                            CKStorageAccessoriesNumber = c.StorageAccessoriesNumber,
                            InstallersPeople = c.InstallersPeople,
                            XMPerson = c.XMPerson,
                            TechnicalService = c.TechnicalService,
                            InstallID = c.InstallID,
                            UpperPlatform = c.UpperPlatform,
                            JFCompleteTime = c.JFCompleteTime,
                            JFCompleteTimestring = c.JFCompleteTime != null ? Convert.ToDateTime(c.JFCompleteTime).ToString("yyyy-MM-dd") : ""
                        };

            if (filters.equipment.IsNotBlank())
            {
                query = query.Where(x => x.CKEquipment.Contains(filters.equipment));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentID.Contains(filters.equipmentID));
            }
            if (filters.frameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.frameNumber));
            }
            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
            if (filters.ordertime != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime);
            }
            if (filters.ordertime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.ordertime_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                query = query.Where(x => x.Ordertime <= end);
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            if (filters.workMan.IsNotBlank())
            {
                query = query.Where(x => x.InstallersPeople.Contains(filters.workMan));
            }
            if (filters.upperPlatform != null)
            {
                query = query.Where(x => x.UpperPlatform >= filters.upperPlatform);
            }
            if (filters.upperPlatform_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.upperPlatform_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                query = query.Where(x => x.UpperPlatform <= end);
            }
            if (filters.jfCompleteTime != null)
            {
                query = query.Where(x => x.JFCompleteTime >= filters.jfCompleteTime);
            }
            if (filters.jfCompleteTime_end != null)
            {
                DateTime end = Convert.ToDateTime(Convert.ToDateTime(filters.jfCompleteTime_end).AddDays(1).ToString("D").ToString()).AddSeconds(-1);
                query = query.Where(x => x.JFCompleteTime <= end);
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("佳创号/车牌", typeof(string));
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("SIM", typeof(string));
            dt.Columns.Add("车架号", typeof(string));
            dt.Columns.Add("业务", typeof(string));
            dt.Columns.Add("客户单位", typeof(string));
            dt.Columns.Add("设备", typeof(string));
            dt.Columns.Add("数量", typeof(string));
            dt.Columns.Add("常规配件", typeof(string));
            dt.Columns.Add("常规配件数量", typeof(string));
            dt.Columns.Add("摄像头", typeof(string));
            dt.Columns.Add("摄像头数量", typeof(string));
            dt.Columns.Add("存储设备", typeof(string));
            dt.Columns.Add("存储设备数量", typeof(string));
            dt.Columns.Add("项目负责人", typeof(string));
            dt.Columns.Add("项目组员", typeof(string));
            dt.Columns.Add("安装人", typeof(string));
            dt.Columns.Add("项目负责人结单时间", typeof(string));
            dt.Columns.Add("下单人", typeof(string));
            dt.Columns.Add("下单时间", typeof(string));

            //获取随机数
            Random rd = new Random();
            var random = rd.Next(1, 100);

            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "历史安装车辆资料.xls";
            var temp = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFileTemp" + Path.DirectorySeparatorChar + "历史安装车辆资料"+ random + ".xls";
            var tempFile = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFileTemp";
            DirectoryInfo dir = new DirectoryInfo(tempFile);
            
            if (!dir.Exists)
            {
                Directory.CreateDirectory(tempFile);
            }

            //引用样式
            ExcelHelper eh = new ExcelHelper(temp);
            var sheetname = "历史安装车辆资料";//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            foreach (InstallCKSIMInfoDto ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["佳创号/车牌"] = ve.CarNum;
                row["ID"] = ve.EquipmentID;
                row["SIM"] = ve.SimNumber;
                row["车架号"] = ve.FrameNumber;
                row["业务"] = ve.Bussiness;
                row["客户单位"] = ve.Costomerunit;
                row["设备"] = ve.CKEquipment;
                row["数量"] = ve.CKEquipmentNumber;
                row["常规配件"] = ve.CKRegularAccessories;
                row["常规配件数量"] = ve.CKRegularAccessoriesNumber;
                row["摄像头"] = ve.CKCameraAccessories;
                row["摄像头数量"] = ve.CKCameraAccessoriesNumber;
                row["存储设备"] = ve.CKStorageAccessories;
                row["存储设备数量"] = ve.CKStorageAccessoriesNumber;
                row["项目负责人"] = ve.XMPerson;
                row["项目组员"] = ve.TechnicalService;
                row["安装人"] = ve.InstallersPeople;
                row["项目负责人结单时间"] = ve.JFCompleteTimestring;
                row["下单人"] = ve.OaOperator;
                row["下单时间"] = ve.Ordertime.Value.ToString("yyyy-MM-dd");


                dt.Rows.Add(row);
            }
            int count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");
            
            if (count == 0 || count == -1)
            {
                return false;
            }
            else
            {
                //将临时文件copy到导出文件夹
                File.Copy(temp, path, true);
                //删除临时文件
                File.Delete(temp);

                return true;
            }
        }
    }
}
