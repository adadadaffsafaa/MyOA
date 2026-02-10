using AutoMapper;
using JC.Core.Interfaces.Install;
using JC.Core.Models.Install;
using JC.Core.Models.Filters.Install;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models;
using JC.Core.Models.parts;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Infrastructure.Enums;
using JC.Core.Interfaces.AbnormalDaily;

namespace JC.Core.Services.AppServices.Install
{
    public class StoreHouseService : IStoreHouseService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IpartsService _partsService;
        private readonly IInstallService _install;
        private readonly IAbnormalPoolService _abnormalPoolService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public StoreHouseService(MySQLContext context, IMapper mapper, IpartsService partsSvc, IInstallService install, IAbnormalPoolService abnormalPoolService)
        {
            _mapper = mapper;
            _context = context;
            _partsService = partsSvc;
            _install = install;
            _abnormalPoolService = abnormalPoolService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="Install"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallAddDto install)
        {

            var entity = _mapper.Map<InstallAddDto, InstallEntity>(install);

            //-----------------------新装主表添加---------------------------------
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == install.Bussiness);
            if (User != null)
            {
                entity.Bussiness = User.RealName;//业务负责人
            }
            entity.Init();
            entity.Ordertime = entity.CreateDateTime;
            entity.IsStock = "未备货";
            entity.IsdistributeLeaflets = "否";
            entity.OnThePlatform = "未处理";

            #region--------------------------添加配件表----------------------------
            //设备
            if (install.Equipment != null)
            {
                //判断设备进行添加到配件表【设备】
                if (install.Equipment.IndexOf(',') != -1)
                {
                    //多个设备
                    //分割
                    string[] strArr = install.Equipment.Split(",");
                    string[] strArr_Num = install.EquipmentNumber.Split(",");
                    //始终是同一长度的数组
                    for (int i = 0; i < strArr.Count(); i++)
                    {
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = strArr[i],//设备名称
                            PartsNum = strArr_Num[i],//设备数量
                            PartsType = "设备",//设备类型
                            InstallID = entity.Id,//新装表关联ID
                        };
                        //var x = _partsService.AddAsync(Dto);
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：PC端
                        entity_parts.DataSource = DataSourceType.PC;

                        _context.parts.Add(entity_parts);
                    }
                }
                else
                {
                    //单个设备
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = install.RegularAccessories,//设备名称
                        PartsNum = install.RegularAccessoriesNumber,//设备数量
                        PartsType = "常规配件",//配件类型
                        InstallID = entity.Id,//新装表关联ID
                    };
                    
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    //数据来源：PC端
                    entity_parts.DataSource = DataSourceType.PC;

                    _context.parts.Add(entity_parts);
                }
            }

            if (install.RegularAccessories != null)
            {
                //判断配件进行添加到配件表【常规配件】
                if (install.RegularAccessories.IndexOf(',') != -1)
                {
                    //多个配件
                    //分割
                    string[] strArr = install.RegularAccessories.Split(",");
                    string[] strArr_Num = install.RegularAccessoriesNumber.Split(",");
                    //始终是同一长度的数组
                    for (int i = 0; i < strArr.Count(); i++)
                    {
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = strArr[i],//配件名称
                            PartsNum = strArr_Num[i],//配件数量
                            PartsType = "常规配件",//配件类型
                            InstallID = entity.Id,//新装表关联ID
                        };
                        //var x = _partsService.AddAsync(Dto);
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：PC端
                        entity_parts.DataSource = DataSourceType.PC;

                        _context.parts.Add(entity_parts);
                    }
                }
                else
                {
                    //单个配件
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = install.RegularAccessories,//配件名称
                        PartsNum = install.RegularAccessoriesNumber,//配件数量
                        PartsType = "常规配件",//配件类型
                        InstallID = entity.Id,//新装表关联ID
                    };
                    //var x = _partsService.AddAsync(Dto);
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    //数据来源：PC端
                    entity_parts.DataSource = DataSourceType.PC;

                    _context.parts.Add(entity_parts);
                }
            }

            if (install.CameraAccessories != null)
            {
                //判断配件进行添加到配件表【摄像头配件】
                if (install.CameraAccessories.IndexOf(',') != -1)
                {
                    //分割
                    string[] strArr = install.CameraAccessories.Split(",");
                    string[] strArr_Num = install.CameraAccessoriesNumber.Split(",");
                    for (int i = 0; i < strArr.Count(); i++)
                    {
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = strArr[i],//配件名称
                            PartsNum = strArr_Num[i],//配件数量
                            PartsType = "摄像头配件",//配件类型
                            InstallID = entity.Id,//新装表关联ID
                        };
                        //var x = _partsService.AddAsync(Dto);
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：PC端
                        entity_parts.DataSource = DataSourceType.PC;

                        _context.parts.Add(entity_parts);
                    }
                }
                else
                {
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = install.CameraAccessories,//配件名称
                        PartsNum = install.CameraAccessoriesNumber,//配件数量
                        PartsType = "摄像头配件",//配件类型
                        InstallID = entity.Id,//新装表关联ID
                    };
                    //var x = _partsService.AddAsync(Dto);
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    //数据来源：PC端
                    entity_parts.DataSource = DataSourceType.PC;

                    _context.parts.Add(entity_parts);
                }
            }

            if (install.StorageAccessories != null)
            {
                //判断配件进行添加到配件表【存储配件】
                if (install.StorageAccessories.IndexOf(',') != -1)
                {
                    //分割
                    string[] strArr = install.StorageAccessories.Split(",");
                    string[] strArr_Num = install.StorageAccessoriesNumber.Split(",");
                    for (int i = 0; i < strArr.Count(); i++)
                    {
                        partsAddDto Dto = new partsAddDto()
                        {
                            PartsName = strArr[i],//配件名称
                            PartsNum = strArr_Num[i],//配件数量
                            PartsType = "存储配件",//配件类型
                            InstallID = entity.Id,//新装表关联ID
                        };
                        //var x = _partsService.AddAsync(Dto);
                        var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                        entity_parts.Init();

                        //数据来源：PC端
                        entity_parts.DataSource = DataSourceType.PC;

                        _context.parts.Add(entity_parts);
                    }
                }
                else
                {
                    partsAddDto Dto = new partsAddDto()
                    {
                        PartsName = install.StorageAccessories,//配件名称
                        PartsNum = install.StorageAccessoriesNumber,//配件数量
                        PartsType = "存储配件",//配件类型
                        InstallID = entity.Id,//新装表关联ID
                    };
                    //var x = _partsService.AddAsync(Dto);
                    var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                    entity_parts.Init();

                    //数据来源：PC端
                    entity_parts.DataSource = DataSourceType.PC;

                    _context.parts.Add(entity_parts);
                }
            }

            #endregion

            //数据来源：PC端
            entity.DataSource = DataSourceType.PC;

            _context.Install.Add(entity);
            var saveSuccess = await _context.SaveChangesAsync() > 0;
            var result = saveSuccess ? entity.Id : string.Empty;

            if (saveSuccess && entity.YNTechnologyScene)
            {
                // 扫描安装单异常
                try
                {
                    await _abnormalPoolService.ScanInstallNewAbnormalAsync(entity);
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响主流程
                }
            }

            return result;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallUpdateDto dto)
        {
            var entity = _context.Install.FirstOrDefault(u => u.Id == dto.Id);
            entity.Bussiness = dto.Bussiness;
            entity.CostomerName = dto.CostomerName;
            entity.ContactTel = dto.ContactTel;
            entity.Costomerunit = dto.Costomerunit;
            entity.InstallArea = dto.InstallArea;
            entity.InstallAddress = dto.InstallAddress;
            entity.CostomerType = dto.CostomerType;
            entity.Equipment = dto.Equipment;
            entity.RegularAccessories = dto.RegularAccessories;
            entity.CameraAccessories = dto.CameraAccessories;
            entity.StorageAccessories = dto.StorageAccessories;
            entity.InstallationMode = dto.InstallationMode;
            entity.InstallationStandard = dto.InstallationStandard;
            entity.SiteRequirements = dto.SiteRequirements;
            entity.CustomerPayment = dto.CustomerPayment;
            entity.PlannedInstallationTime = dto.PlannedInstallationTime;
            entity.InstalledQuantity = dto.InstalledQuantity;
            entity.Attention = dto.Attention;
            entity.XZRemarks = dto.XZRemarks;
            entity.XZISTH = dto.XZISTH;
            entity.EquipmentNumber = dto.EquipmentNumber;
            entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
            entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
            entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
            entity.PlannedCSTime = dto.PlannedCSTime;
            entity.CompleteStock = dto.CompleteStock;
            entity.ExpectedArrivalTime = dto.ExpectedArrivalTime;
            entity.CKRemarks = dto.CKRemarks;
            entity.CKISTH = dto.CKISTH;
            entity.NewAndOldCostomer = dto.NewAndOldCostomer;
            entity.NewAccount = dto.NewAccount;
            entity.JoinAccount = dto.JoinAccount;
            entity.JoinPlatform = dto.JoinPlatform;
            entity.SubjectionMotorcade = dto.SubjectionMotorcade;
            entity.FrameNumber = dto.FrameNumber;
            entity.PlanInstalledQuantity = dto.PlanInstalledQuantity;
            entity.StartInstallationTime = dto.StartInstallationTime;
            entity.StartInstallationTimestring = dto.StartInstallationTimestring;
            entity.Ordertime = dto.Ordertime;
            entity.Ordertimestring = dto.Ordertimestring;
            entity.followup = dto.followup;
            entity.Historicalfollowup = dto.Historicalfollowup;
            entity.IsStock = dto.IsStock;
            entity.IsdistributeLeaflets = dto.IsdistributeLeaflets;
            entity.OnThePlatform = dto.OnThePlatform;
            entity.PTRemarks = dto.PTRemarks;
            entity.PTISTH = dto.PTISTH;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallDto> FindAsync(string id)
        {
            var entity = await _context.Install.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallEntity, InstallDto>(entity);
            if (dto!=null)
            {
                dto.PlannedInstallationTimeString = entity.PlannedInstallationTime != null ? Convert.ToDateTime(entity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";
            }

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
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.Install.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新（仓库处理操作）
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> Process(InstallDto dto, string username)
        {
            var Installentity = await _context.Install.FirstOrDefaultAsync(u => u.Id == dto.Id);
            var CKSIMInfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.InstallID == dto.Id);

            /*由于安装管理（Install表）是“协调”使用，而仓库处理（CKSIMInfo表）是由“仓库”使用,
             然仓库处理时会操作Install表的IsStock字段（未备齐、未备货、已备齐）所以操作人处理如下：*/
            //操作人
            if(Installentity.Updater != null)
            {
                Installentity.Updater = Installentity.Updater + username + DateTime.Now + "\r\n";
            }
            else
            {
                Installentity.Updater = username + "\r\n";
            }
            CKSIMInfoentity.Updater = username;

            //操作时间
            Installentity.UpdateTime = DateTime.Now;
            CKSIMInfoentity.UpdateTime = DateTime.Now;
            //修改备货状态
            Installentity.IsStock = dto.IsStock;
            //由于Install表和CKSIMInfo表都“仓库备注”字段，所以仓库处理时则修改两张表
            if (dto.CKRemarks != null)
            {
                Installentity.CKRemarks = dto.CKRemarks + DateTime.Now + "\r\n";
                CKSIMInfoentity.CKPTRemarks = dto.CKRemarks + DateTime.Now + "\r\n";
            }
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallCKSIMInfoDto> SelectFindAsync(string id)
        {

            var cksiminfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == id);
            var installentity = await _context.Install.FirstOrDefaultAsync(u => u.Id == cksiminfoentity.InstallID);
            //var dto = _mapper.Map<InstallEntity, InstallCKSIMInfoDto>(installentity);
            InstallCKSIMInfoDto dto = new InstallCKSIMInfoDto();
            dto.Id = cksiminfoentity.Id;
            dto.Bussiness = installentity.Bussiness;
            dto.CostomerName = installentity.CostomerName;
            dto.ContactTel = installentity.ContactTel;
            dto.Costomerunit = installentity.Costomerunit;
            dto.InstallArea = installentity.InstallArea;
            dto.InstallAddress = installentity.InstallAddress;
            dto.CostomerType = installentity.CostomerType;
            dto.Equipment = installentity.Equipment;
            dto.RegularAccessories = installentity.RegularAccessories;
            dto.CameraAccessories = installentity.CameraAccessories;
            dto.StorageAccessories = installentity.StorageAccessories;
            dto.EquipmentNumber = installentity.EquipmentNumber;
            dto.RegularAccessoriesNumber = installentity.RegularAccessoriesNumber;
            dto.CameraAccessoriesNumber = installentity.CameraAccessoriesNumber;
            dto.StorageAccessoriesNumber = installentity.StorageAccessoriesNumber;
            dto.CKRemarks = installentity.CKRemarks;
            dto.PTRemarks = installentity.PTRemarks;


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
            dto.CKEquipment = cksiminfoentity.CKSimEquipment;
            dto.EquipmentModel = cksiminfoentity.EquipmentModel;
            dto.CKRegularAccessories = cksiminfoentity.RegularAccessories;
            dto.CKCameraAccessories = cksiminfoentity.CameraAccessories;
            dto.CKStorageAccessories = cksiminfoentity.StorageAccessories;
            dto.CKEquipmentNumber = cksiminfoentity.CKSimEquipmentNumber;
            dto.CKRegularAccessoriesNumber = cksiminfoentity.RegularAccessoriesNumber;
            dto.CKCameraAccessoriesNumber = cksiminfoentity.CameraAccessoriesNumber;
            dto.CKStorageAccessoriesNumber = cksiminfoentity.StorageAccessoriesNumber;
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
            dto.PtOperator = cksiminfoentity.PtOperator;
            dto.PtCompleteTimestring = cksiminfoentity.PtCompleteTime != null ? Convert.ToDateTime(cksiminfoentity.PtCompleteTime).ToString("yyyy-MM-dd") : "";
            dto.Coordinate = installentity.Coordinate;
            dto.JdDistributeLeafletsTimestring = installentity.JdDistributeLeafletsTime != null ? Convert.ToDateTime(installentity.JdDistributeLeafletsTime).ToString("yyyy-MM-dd") : "";
            dto.ShCoordinate = cksiminfoentity.ShCoordinate;
            dto.ShCompleteTimestring = cksiminfoentity.ShCompleteTime != null ? Convert.ToDateTime(cksiminfoentity.ShCompleteTime).ToString("yyyy-MM-dd") : "";
            dto.JSYNComplete = cksiminfoentity.JSYNComplete;
            dto.InstallersPeople = cksiminfoentity.InstallersPeople;
            dto.CustomerPayment = installentity.CustomerPayment;
            dto.CollectionOrNot = cksiminfoentity.CollectionOrNot;
            dto.AmountCollected = Math.Round(Convert.ToDecimal(cksiminfoentity.AmountCollected), 2);
            dto.installTimestring = cksiminfoentity.installTime != null ? Convert.ToDateTime(cksiminfoentity.installTime).ToString("yyyy-MM-dd") : "";
            dto.installLevel = cksiminfoentity.installLevel;
            dto.installLevelRegion = cksiminfoentity.installLevelRegion;
            dto.VehicleUserPhone = cksiminfoentity.VehicleUserPhone;
            dto.VehicleUserInstallAddress = cksiminfoentity.InstallAddress;
            dto.AbnormalRegister = cksiminfoentity.AbnormalRegister;
            dto.JFYNWCAZ = cksiminfoentity.JFSFWCAZ;
            dto.JFRemarks = cksiminfoentity.JFRemarks;

            return dto;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallDto>> SearchAsync(InstallFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallDto>(1, 0);

            var query = _context.Install.Where(item => !item.IsDeleted && item.YNCKStockUp == true);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
           
            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }
           
            if (filters.equipment.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.equipment);
                query = query.Where(x => x.Equipment.Contains(type_costomerType.TypeName));
            }
            if (filters.isStock.IsNotBlank())
            {
                query = query.Where(x => x.IsStock.Contains(filters.isStock));
            }

            if (filters.plannedInstallationTime != null)
            {
                query = query.Where(x => x.PlannedInstallationTime >= filters.plannedInstallationTime);
               //query = query.Where(x => DateTime.Parse(x.PlannedInstallationTime.Value.ToString("yyyy-MM-dd")) >= filters.plannedInstallationTime);
            }
            if (filters.plannedInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.plannedInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.PlannedInstallationTime <= aa);
                //query = query.Where(x => DateTime.Parse(x.PlannedInstallationTime.Value.ToString("yyyy-MM-dd")) <= aa);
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
                //JoinAccount = x.JoinAccount,
                JoinAccount = x.JoinAccount != null ? x.JoinAccount : x.NewAccount,
                JoinPlatform = x.JoinPlatform,
                SubjectionMotorcade = x.SubjectionMotorcade,
                FrameNumber = x.FrameNumber,
                PlanInstalledQuantity = x.PlanInstalledQuantity,
                StartInstallationTime = x.StartInstallationTime,
                StartInstallationTimestring = x.StartInstallationTimestring,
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
                IsDeleted = x.IsDeleted,
                YNCKStockUp = x.YNCKStockUp,//是否需要仓库备货


            });

            return _install.SelectList(filters, querySelect, queryList);
        }

        /// <summary>
        /// 分页搜索(系统首页-仓库看板)
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallDto>> SearchAsyncKB(InstallFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallDto>(1, 0);

            var query = _context.Install.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.costomerunit));
            }

            if (filters.equipment.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.equipment);
                query = query.Where(x => x.Equipment.Contains(type_costomerType.TypeName));
            }
            if (filters.isStock.IsNotBlank())
            {
                query = query.Where(x => x.IsStock.Contains(filters.isStock));
            }

            if (filters.plannedInstallationTime != null)
            {
                query = query.Where(x => x.PlannedInstallationTime >= filters.plannedInstallationTime);
                //query = query.Where(x => DateTime.Parse(x.PlannedInstallationTime.Value.ToString("yyyy-MM-dd")) >= filters.plannedInstallationTime);
            }
            if (filters.plannedInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.plannedInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);
                query = query.Where(x => x.PlannedInstallationTime <= aa);
                //query = query.Where(x => DateTime.Parse(x.PlannedInstallationTime.Value.ToString("yyyy-MM-dd")) <= aa);
            }
            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new InstallDto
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
                    //JoinAccount = x.JoinAccount,
                    JoinAccount = x.JoinAccount != null ? x.JoinAccount : x.NewAccount,
                    JoinPlatform = x.JoinPlatform,
                    SubjectionMotorcade = x.SubjectionMotorcade,
                    FrameNumber = x.FrameNumber,
                    PlanInstalledQuantity = x.PlanInstalledQuantity,
                    StartInstallationTime = x.StartInstallationTime,
                    StartInstallationTimestring = x.StartInstallationTimestring,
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
                    IsDeleted = x.IsDeleted,
                    YNCKStockUp = x.YNCKStockUp,//是否需要仓库备货


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallDto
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
                        //JoinAccount = x.JoinAccount,
                        JoinAccount = x.JoinAccount != null ? x.JoinAccount : x.NewAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTimestring,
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
                        IsDeleted = x.IsDeleted,
                        YNCKStockUp = x.YNCKStockUp,//是否需要仓库备货

                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallDto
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
                        //JoinAccount = x.JoinAccount,
                        JoinAccount = x.JoinAccount != null ? x.JoinAccount : x.NewAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTimestring,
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
                        IsDeleted = x.IsDeleted,
                        YNCKStockUp = x.YNCKStockUp,//是否需要仓库备货

                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


    }
}
