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
using System.Threading.Tasks;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models;
using JC.Core.Models.parts;
using JC.Core.Data.Entity.Install;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Models.CKSIMInfo;
using log4net;
using JC.Core.Infrastructure.Utilities;
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using System.Text.RegularExpressions;
using JC.Core.Infrastructure.Enums;
using JC.Core.Data.Entity.Customer;
using Newtonsoft.Json;
using JC.Core.Models.SMS;
using JC.Core.Interfaces.SMS;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.AbnormalDaily;

namespace JC.Core.Services.AppServices.Install
{
    public class InstallService : IInstallService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        private readonly ISMSDataService _smsDataService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IAbnormalPoolService _abnormalPoolService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallService(MySQLContext context, IMapper mapper, ISMSDataService smsDataService, INotificationConfigService notificationConfigService, IAbnormalPoolService abnormalPoolService)
        {
            _mapper = mapper;
            _context = context;
            _smsDataService = smsDataService;
            _notificationConfigService = notificationConfigService;
            _abnormalPoolService = abnormalPoolService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="Install"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallAddDto install,string postData, List<CKSIMInfoAddDto> motorCadeInfos)
        {
            var boolFlag = false;
            var entity = _mapper.Map<InstallAddDto, InstallEntity>(install);

            using (var transaction = _context.Database.BeginTransaction())
            {
                //-----------------------新装主表添加---------------------------------
                var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == install.Bussiness);
                if (User != null)
                {
                    entity.Bussiness = User.RealName;//下单业务员
                }
                entity.Init();

                entity.Ordertime = entity.CreateDateTime;

                entity.IsStock = "未备货";
                entity.IsdistributeLeaflets = "否";


                //新增单时初始化状态为“未阅”
                entity.YNConsult = "未阅";

                var area = await _context.DistributionArea.FirstOrDefaultAsync(x => x.AreaName == install.InstallArea);

                if (area != null)
                {
                    entity.xJAreaName = area.XJAreaName;
                }

                //默认数量正常
                entity.NumberYNAbnormal = "数量正常";


                #region--------------------------添加配件表----------------------------
                var SBID = "";
                var CGID = "";
                var SXTID = "";
                var CCID = "";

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

                                SBID += entity_parts.Id + ",";
                            }
                        }
                        else
                        {
                            //单个设备
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = install.Equipment,//设备名称
                                PartsNum = install.EquipmentNumber,//设备数量
                                PartsType = "设备",//配件类型
                                InstallID = entity.Id,//新装表关联ID
                            };

                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();
                            _context.parts.Add(entity_parts);

                            SBID += entity_parts.Id + ",";
                        }
                        SBID = SBID.ToString().TrimEnd(',');
                    }
                entity.EquipmentID = SBID;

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

                                CGID += entity_parts.Id + ",";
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

                            CGID += entity_parts.Id + ",";
                        }
                        CGID = CGID.ToString().TrimEnd(',');
                    }
                entity.RegularAccessoriesID = CGID;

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

                                SXTID += entity_parts.Id + ",";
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

                            SXTID += entity_parts.Id + ",";
                        }
                        SXTID = SXTID.ToString().TrimEnd(',');
                    }
                entity.CameraAccessoriesID = SXTID;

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

                                CCID += entity_parts.Id + ",";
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

                            CCID += entity_parts.Id + ",";
                        }
                        CCID = CCID.ToString().TrimEnd(',');
                    }
                entity.StorageAccessoriesID = CCID;

                #endregion
                

                //是否上平台
                if (install.OnThePlatform == "否")
                {
                    install.PlatformName = "";
                }

                //数据来源：PC端
                entity.DataSource = DataSourceType.PC;

                _context.Install.Add(entity);
                await AddCKSIMInfo(entity, postData, motorCadeInfos);

                boolFlag = await _context.SaveChangesAsync() > 0;

                if (boolFlag)
                {
                    if (entity.YNTechnologyScene)
                    {
                        // 扫描安装单异常
                        try
                        {
                            await _abnormalPoolService.ScanInstallNewAbnormalAsync(entity);
                        }
                        catch (Exception ex)
                        {
                            log.Error("扫描安装单异常失败", ex);
                        }
                    }

                    string notificationType = "InstallAdd";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config != null && config.Users != null && config.Users.Any())
                    {
                        string xJAreaName = null;
                        if (!string.IsNullOrWhiteSpace(entity.InstallArea))
                        {
                            var distArea = await _context.DistributionArea
                                .FirstOrDefaultAsync(x => !x.IsDeleted && entity.InstallArea.Contains(x.AreaName));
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
                        await _notificationConfigService.SendNotificationByEntityAsync(config, entity);
                    }
                }

                transaction.Commit();
            }
            return boolFlag? entity.Id : string.Empty;
        }

        /// <summary>
        /// 添加SIm卡表数据
        /// </summary>
        /// <param name="install"></param>
        /// <param name="postData"></param>
        /// <param name="motorCadeInfos"></param>
        /// <returns></returns>
        public async Task AddCKSIMInfo(InstallEntity install,string postData, List<CKSIMInfoAddDto> motorCadeInfos)
        {
            //向仓库sim卡表添加车
            if (postData != "[]")
            {
                foreach (var item in motorCadeInfos)
                {
                    item.CarNum = item.CarNum?.Trim();
                    item.EquipmentID = item.EquipmentID?.Trim();
                }

                //获取该笔安装单中存在基础资料的车辆数据以及新装挂账的数据
                var cKSIMInfoEntityListCarNumArray = motorCadeInfos.Select(x => x.CarNum).ToArray();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && cKSIMInfoEntityListCarNumArray.Contains(x.CarNum) && x.UseState != "退网").ToListAsync();
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && cKSIMInfoEntityListCarNumArray.Contains(x.CarNum)).ToListAsync();
                List<BasicInformationEntity> storageBasicInformation = new();//存储当前操作，要准备存储的基础资料数据

                foreach (var item in motorCadeInfos)
                {
                    //组装前端列表数据
                    CKSIMInfoAddDto CKDto = new()
                    {
                        UsedCar = item.UsedCar,//旧车牌
                        CarNum = item.CarNum,
                        OwnerPhone = item.OwnerPhone,//车主实名认证电话
                        FrameNumber = item.FrameNumber,
                        EquipmentID = item.EquipmentID,
                        CarInfoISComplete = item.CarInfoISComplete,//车辆资料是否齐全
                        ZLSFBQ = item.ZLSFBQ,//货运资料是否备齐
                        Enclosure = item.Enclosure,//附件
                        InstallID = install.Id,//主表id
                    };
                    var entity = _mapper.Map<CKSIMInfoAddDto, CKSIMInfoEntity>(CKDto);
                    entity.Init();
                    //自动填充的数据
                    entity.CreateDateTime = DateTime.Now;
                    entity.Creator = install.Creator;
                    entity.JFSFWCAZ = "未完成";
                    entity.JSYNComplete = "未结单";//是否结单
                                               
                    entity.XTYNExamine = "未审核";//现在所有的车辆信息必须经过协调审核
                    entity.YNPlatform = "否";//是否上平台
                    entity.installLevel = "立即";//安装等级
                    entity.installTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd HH:mm:ss"));//安装时间为当天

                    //数据来源：PC端
                    entity.DataSource = DataSourceType.PC;

                    _context.CKSIMInfo.Add(entity);

                    if (install.OnThePlatform == "是" && install.YNTechnologyScene == false && entity.CarInfoISComplete == true)
                    {
                        entity.XTYNExamine = "已审核";//已审核

                        if (install.ShStartTime == null)
                        {
                            install.ShStartTime = entity.ShCompleteTime;
                        }

                        //本来只有安装单进入基础资料表
                        //现在是移装、平移、安装、对接+新安装、对接都进基础资料表
                        //网约车=》1.如果基础资料存在该车牌号数据则更新车载号跟安装时间字段，不存在则添加数据
                        //         2.存在基础资料的情况下同时存在新装挂账数据，则更新新装挂账数据，不存在新装挂账数据，则新增一条新装挂账数据
                        if (install.InstallationMode == "移装" || install.InstallationMode == "平移" || install.InstallationMode == "安装" || install.InstallationMode == "对接+新安装" || install.InstallationMode == "对接")
                        {
                            var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.CarNum == item.CarNum);
                            if (queryBasicInformation != null && install.CostomerType == "网约车")
                            {
                                UpdateBasicInformation(queryBasicInformation, install, entity);

                                var queryInstallAccount = queryInstallAccountList.FirstOrDefault(x => x.CarNum == item.CarNum);
                                if (queryInstallAccount == null)
                                {
                                   await AddInstallAccount(install, queryBasicInformation);
                                }
                                else
                                {
                                    UpdateInstallAccount(queryInstallAccount, queryBasicInformation);
                                }
                            }
                            else
                            {
                                InstallCKSIMInfoDto installCKSIMInfoDto = new();
                                installCKSIMInfoDto.Costomerunit = install.Costomerunit;
                                installCKSIMInfoDto.BasicInformationId = Guid.NewGuid().ToString("N");
                                installCKSIMInfoDto.InstallAccountId = Guid.NewGuid().ToString("N");
                                await AddDateToBasicInformation(storageBasicInformation, install.Creator, install, entity, installCKSIMInfoDto);
                            }
                        }
                        else
                            await AddFinanceOtherTasks(install.Creator, install, entity);
                    }

                }
            }
        }

        /// <summary>
        /// 编辑操作更新基础资料数据
        /// </summary>
        /// <param name="basicInformation">基础资料</param>
        /// <param name="entity">安装单表</param>
        /// <param name="cKSIMInfo">sim卡表</param>
        public void EditUpdateBasicInformation(BasicInformationEntity basicInformation, InstallEntity entity, CKSIMInfoEntity cKSIMInfo)
        {
            var remarks = " 【在" + DateTime.Now + "时刻，" + cKSIMInfo.Creator + "编辑了安装单信息，系统同步更新了数据,但不更新费用金额\n";

            basicInformation.InstallDate = cKSIMInfo.installTime == null ? entity.PlannedInstallationTime : cKSIMInfo.installTime;
            basicInformation.CostomerType = entity.CostomerType;
            basicInformation.SimID = cKSIMInfo.SimNumber;
            basicInformation.FrameNumber = cKSIMInfo.FrameNumber;
            basicInformation.MotorCade = entity.SubjectionMotorcade;
            basicInformation.EquipmentName = cKSIMInfo.CKSimEquipment;
            basicInformation.PlatformType = entity.PlatformName;
            basicInformation.InstallationMode = entity.InstallationMode;//安装模式
            basicInformation.PaymentMode = entity.PaymentMode;//缴费方式
            basicInformation.ServiceFeeUnit = entity.ServiceFeeUnit;//服务费单位

            if (basicInformation.InstallFee != 0)
            {
                if (basicInformation.ServiceFee != entity.ServiceFee || basicInformation.InstallFee != entity.InstallFee)
                {
                    remarks = " 【在" + DateTime.Now + "时刻，" + cKSIMInfo.Creator + "编辑了安装单信息，系统同步更新了数据,并更新了费用\n";
                }
                basicInformation.ServiceFee = entity.ServiceFee;//服务费
                basicInformation.InstallFee = entity.InstallFee;//安装费

            }
            basicInformation.CarType = entity.CarType;
            basicInformation.Updater = cKSIMInfo.Creator;
            basicInformation.UpdateTime = DateTime.Now;
            basicInformation.Remarks = remarks + basicInformation.Remarks;
            _context.BasicInformation.UpdateRange(basicInformation);
        }

        /// <summary>
        /// 编辑操作更新新装挂账数据
        /// </summary>
        /// <param name="basicInformation">基础资料</param>
        /// <param name="entity">新装挂账</param>
        public void EditUpdateInstallAccount(BasicInformationEntity basicInformation, InstallAccountEntity entity)
        {
            if (basicInformation.ServiceFee != entity.ServiceFee || basicInformation.InstallFee != entity.InstallFee)
            {
                entity.Remarks = " 【在" + DateTime.Now + "时刻，" + basicInformation.Updater + "编辑了安装单信息，系统同步更新了数据,并更新了费用\n" + entity.Remarks;
            }
            else
            {
                entity.Remarks = " 【在" + DateTime.Now + "时刻，" + basicInformation.Updater + "编辑了安装单信息，系统同步更新了数据,但不更新费用\n" + entity.Remarks;
            }
            entity.InstallDate = basicInformation.InstallDate;
            entity.PaymentMode = basicInformation.PaymentMode;
            entity.InstallFee = basicInformation.InstallFee;
            entity.ServiceFee = basicInformation.ServiceFee;
            entity.ReceivableAmount = basicInformation.InstallFee;
            entity.MarketFee = basicInformation.MarketFee;
            entity.NotReceivedAmount = basicInformation.InstallFee;
            entity.Updater = basicInformation.Updater;
            entity.UpdateTime =DateTime.Now;

            _context.InstallAccount.UpdateRange(entity);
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
            basicInformation.EquipmentName = cKSIMInfo.CKSimEquipment;
            basicInformation.GpsDeviceMode = cKSIMInfo.GpsDeviceMode;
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

            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == entity.Bussiness); //获取下单业务员在用户表中的实体数据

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
            else //若不存在，则第一签约人为安装任务中下单业务员、第一签约时间为此任务中安装日期
            {
                belongingBusiness = entity.Bussiness;
                if (userEntity != null) {
                    belongingBusinessid = userEntity.Id;
                }
            }

            InstallAccountAddDto installAccountAddDto = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = entity.Creator,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                CostomerUnit = basicInformation.CostomerUnit,
                MotorCade = basicInformation.MotorCade,
                CarType = basicInformation.CarType,
                UseState = basicInformation.UseState,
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
                BelongingBusiness = belongingBusiness
            };
            var ibaEntity = _mapper.Map<InstallAccountAddDto, InstallAccountEntity>(installAccountAddDto);
            ibaEntity.DataSource = DataSourceType.PC;//数据来源：PC端
            _context.InstallAccount.Add(ibaEntity);
        }

        /// <summary>
        /// 重新添加新装挂账数据
        /// </summary>
        /// <param name="entity">安装单数据</param>
        /// <param name="basicInformation">基础资料数据</param>
        public void AgainAddInstallAccount(CKSIMInfoEntity data, InstallEntity entity, BasicInformationEntity basicInformation)
        {
            var installTime = data.installTime;
            if (entity.FirstServiceTime != null)
            {
                installTime = entity.FirstServiceTime;
            }
            else
            {
                if (data.installTime == null && data.ShCompleteTime == null)
                {
                    installTime = entity.PlannedInstallationTime;
                }
            }

            InstallAccountAddDto installAccountAddDto = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = entity.Creator,
                BasicInformationId = basicInformation.Id,
                InstallId = entity.Id,
                CostomerUnit = basicInformation.CostomerUnit,
                MotorCade = basicInformation.MotorCade,
                CarType = basicInformation.CarType,
                UseState = basicInformation.UseState,
                CarNum = basicInformation.CarNum,
                CarNum_query = basicInformation.CarNum_query,
                SelfMadeNumber = basicInformation.SelfMadeNumber,
                TerminalID = basicInformation.TerminalID,
                EquipmentName = data.CKSimEquipment,
                DepartmentId = basicInformation.DepartmentId,
                DepartmentName = basicInformation.DepartmentName,
                BusinessId = basicInformation.BusinessId,
                Business = basicInformation.Business,
                EntryBusinessId = basicInformation.EntryBusinessId,
                EntryBusiness = basicInformation.EntryBusiness,
                FirstSignerId = basicInformation.FirstSignerId,
                FirstSigner = basicInformation.FirstSigner,
                FirstSigningTime = basicInformation.FirstSigningTime,
                InstallDate = installTime,
                PaymentMode = basicInformation.PaymentMode,
                InstallFee = entity.InstallFee,
                ServiceFee = entity.ServiceFee,
                ReceivableAmount = entity.InstallFee,
                MarketFee = basicInformation.MarketFee,
                NotReceivedAmount = entity.InstallFee,
                Remarks = basicInformation.Creator + "审核安装单后并同步信息到基础资料，并挂账了； " + basicInformation.Remarks,
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness
            };
            var ibaEntity = _mapper.Map<InstallAccountAddDto, InstallAccountEntity>(installAccountAddDto);
            ibaEntity.DataSource = DataSourceType.PC;//数据来源：PC端
            _context.InstallAccount.Add(ibaEntity);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallUpdateDto dto)
        {
            var entity = _context.Install.FirstOrDefault(u => u.Id == dto.Id);

            #region--------------------------更新主表----------------------------
            //下单业务员
            var SelectUser = _context.Users.FirstOrDefault(u => u.Id == dto.Bussiness);
            if (SelectUser != null)
            {
                entity.Bussiness = SelectUser.RealName;
            }
            else
            {
                entity.Bussiness = dto.Bussiness;
            }

            entity.Updater = dto.Updater; //操作人
            entity.UpdateTime = DateTime.Now; //更新时间
            entity.CostomerName = dto.CostomerName;
            entity.ContactTel = dto.ContactTel;
            entity.VehicleOwnerTel = dto.VehicleOwnerTel;
            entity.VehicleContact = dto.VehicleOwnerTel;
            entity.InstallArea = dto.InstallArea;
            entity.xJAreaName = dto.xJAreaName;
            entity.InstallAddress = dto.InstallAddress;
            entity.CostomerType = dto.CostomerType;
            entity.YNTechnologyScene = dto.YNTechnologyScene; //是否需要技术到现场
            entity.PlatformName = dto.PlatformName; //平台名称
            entity.InstallationMode = dto.InstallationMode;
            entity.InstallationStandard = dto.InstallationStandard;
            entity.SiteRequirements = dto.SiteRequirements;
            entity.CustomerPayment = dto.CustomerPayment;
            entity.CollectingAmount = dto.CollectingAmount;
            entity.IsTakeProve = dto.IsTakeProve;
            entity.IsTakeContract = dto.IsTakeContract;
            entity.IsNeedTurnTheNet = dto.IsNeedTurnTheNet;
            entity.IsCollectFreightInfo = dto.IsCollectFreightInfo;
            entity.PlannedInstallationTime = dto.PlannedInstallationTime;
            entity.Attention = dto.Attention;
            entity.NewAndOldCostomer = dto.NewAndOldCostomer;
            entity.NewAccount = dto.NewAccount;
            entity.JoinAccount = dto.JoinAccount;
            entity.JoinPlatform = dto.JoinPlatform;
            entity.SubjectionMotorcade = dto.SubjectionMotorcade;
            entity.PlanInstalledQuantity = dto.PlanInstalledQuantity;
            entity.PlatformRequirement = dto.PlatformRequirement;
            entity.ServiceFee = dto.ServiceFee;//服务费
            entity.ServiceFeeUnit = dto.ServiceFeeUnit;//服务费单位
            entity.PaymentMode = dto.PaymentMode;//缴费方式
            entity.InstallFee = dto.InstallFee;//安装费
            entity.OnThePlatform = dto.OnThePlatform; //是否上平台
            entity.FirstServiceTime = dto.FirstServiceTime; //首次服务时间
            entity.AmountRemarks = dto.AmountRemarks; //金额备注
            #endregion


            //是否需要仓库备货
            entity.YNCKStockUp = dto.YNCKStockUp;
           
            #region--------------------------更新配件表----------------------------
            
            //设备
                if (dto.EquipmentID != null)
                {
                    //存放不删除的配件id
                    List<string> IDList = new List<string>();

                    //查出所有的设备
                    var AllSelecctSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "设备").ToList();

                    //判断单个设备或多个设备
                    //多个
                    if (dto.EquipmentID.IndexOf(',') != -1)
                    {

                        string[] strArr_SBID = dto.EquipmentID.Split(",");//配件id
                        string[] strArr_SB = dto.Equipment.Split(",");//配件名称
                        string[] strArr_SBNum = dto.EquipmentNumber.Split(",");//配件数量
                                                                               //进行判断：判断配件表增删改
                        for (int i = 0; i < strArr_SBID.Count(); i++)
                        {
                            //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                            var SelectPartsSB = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_SBID[i]);

                            if (SelectPartsSB != null)
                            {//更新配件
                                SelectPartsSB.PartsName = strArr_SB[i];//配件名称
                                SelectPartsSB.PartsNum = strArr_SBNum[i];//配件数量
                                SelectPartsSB.Updater = dto.Updater;//更新人
                                SelectPartsSB.UpdateTime = DateTime.Now;//更新的时间

                                IDList.Add(SelectPartsSB.Id);
                            }
                            else if (strArr_SBID[i] == "")
                            {//新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_SB[i],//配件名称
                                    PartsNum = strArr_SBNum[i],//配件数量
                                    PartsType = "设备",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctSB)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallSBID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSBID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.EquipmentID = InstallSBID.Substring(0, InstallSBID.LastIndexOf(","));
                        entity.Equipment = dto.Equipment;
                        entity.EquipmentNumber = dto.EquipmentNumber;

                    }
                    //单个
                    else
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectPartsSB = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.EquipmentID);

                        if (SelectPartsSB != null)
                        {//更新配件
                            SelectPartsSB.PartsName = dto.Equipment;//配件名称
                            SelectPartsSB.PartsNum = dto.EquipmentNumber;//配件数量
                            SelectPartsSB.Updater = dto.Updater;//更新人
                            SelectPartsSB.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectPartsSB.Id);
                        }
                        else if (dto.EquipmentID == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.Equipment,//配件名称
                                PartsNum = dto.EquipmentNumber,//配件数量
                                PartsType = "设备",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctSB)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallSBID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSBID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.EquipmentID = InstallSBID.Substring(0, InstallSBID.LastIndexOf(","));
                        entity.Equipment = dto.Equipment;
                        entity.EquipmentNumber = dto.EquipmentNumber;
                    }
                }
            else
                {
                    //当设备id为空，设备不为空时，为新增
                    if (dto.Equipment != null)
                    {
                        //存放拼接id
                        List<string> IDList = new List<string>();

                        if (dto.Equipment.IndexOf(',') != -1)
                        {
                            string[] strArr_SB = dto.Equipment.Split(",");//配件名称
                            string[] strArr_SBNum = dto.EquipmentNumber.Split(",");//配件数量
                                                                                   //多个新增设备
                            for (int i = 0; i < strArr_SB.Count(); i++)
                            {
                                //新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_SB[i],//配件名称
                                    PartsNum = strArr_SBNum[i],//配件数量
                                    PartsType = "设备",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);

                            }

                            //存到主表
                            var InstallSBID = "";
                            foreach (var item_ID in IDList)
                            {
                                InstallSBID += item_ID + ",";
                            }
                            //去尾逗号
                            entity.EquipmentID = InstallSBID.Substring(0, InstallSBID.LastIndexOf(","));
                            entity.Equipment = dto.Equipment;
                            entity.EquipmentNumber = dto.EquipmentNumber;
                        }
                        else
                        {
                            //单个新增设备
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.Equipment,//配件名称
                                PartsNum = dto.EquipmentNumber,//配件数量
                                PartsType = "设备",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);

                            //存到主表
                            entity.EquipmentID = entity_parts.Id;
                            entity.Equipment = dto.Equipment;
                            entity.EquipmentNumber = dto.EquipmentNumber;
                        }
                    }
                    else
                    {
                        //当无配件时,配件表关联配件删除，主表配件值清空
                        //更新主表
                        entity.EquipmentID = "";//设备ID
                        entity.Equipment = null;//设备名称
                        entity.EquipmentNumber = null;//设备数量

                        //查出配件表所属id的所有的设备
                        var AllSelecctSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "设备").ToList();
                        //循环删除
                        foreach (var item in AllSelecctSB)
                        {
                            //删除
                            var entities = _context.parts.Attach(item);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item);
                        }
                    }
                }
            
            //常规配件
            if (dto.RegularAccessoriesID != null)
                {
                    //存放不删除的配件id
                    List<string> IDList = new List<string>();

                    //查出所有的常规配件
                    var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "常规配件").ToList();

                    //判断单个配件或多个配件
                    //多个
                    if (dto.RegularAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CGPJID = dto.RegularAccessoriesID.Split(",");//配件id
                        string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                        string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                                                                                          //进行判断：判断配件表增删改
                        for (int i = 0; i < strArr_CGPJID.Count(); i++)
                        {
                            //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                            var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CGPJID[i]);

                            //更新配件
                            if (SelectParts != null)
                            {
                                SelectParts.PartsName = strArr_CGPJ[i];//配件名称
                                SelectParts.PartsNum = strArr_CGPJNum[i];//配件数量
                                SelectParts.Updater = dto.Updater;//更新人
                                SelectParts.UpdateTime = DateTime.Now;//更新的时间


                                IDList.Add(SelectParts.Id);
                            }
                            //新增配件
                            else if (strArr_CGPJID[i] == "")
                            {
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_CGPJ[i],//配件名称
                                    PartsNum = strArr_CGPJNum[i],//配件数量
                                    PartsType = "常规配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctCGPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallCGPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCGPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                        entity.RegularAccessories = dto.RegularAccessories;
                        entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                    }
                    //单个
                    else
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RegularAccessoriesID);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = dto.RegularAccessories;//配件名称
                            SelectParts.PartsNum = dto.RegularAccessoriesNumber;//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间


                            IDList.Add(SelectParts.Id);
                        }
                        else if (dto.RegularAccessoriesID == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.RegularAccessories,//配件名称
                                PartsNum = dto.RegularAccessoriesNumber,//配件数量
                                PartsType = "常规配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctCGPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallCGPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCGPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                        entity.RegularAccessories = dto.RegularAccessories;
                        entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                    }



                }
            else
                {
                    //当常规配件id为空，配件名不为空时，为新增
                    if (dto.RegularAccessories != null)
                    {
                        //存放拼接id
                        List<string> IDList = new List<string>();

                        if (dto.RegularAccessories.IndexOf(',') != -1)
                        {
                            string[] strArr_CGPJ = dto.RegularAccessories.Split(",");//配件名称
                            string[] strArr_CGPJNum = dto.RegularAccessoriesNumber.Split(",");//配件数量
                                                                                              //多个新增配件
                            for (int i = 0; i < strArr_CGPJ.Count(); i++)
                            {
                                //新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_CGPJ[i],//配件名称
                                    PartsNum = strArr_CGPJNum[i],//配件数量
                                    PartsType = "常规配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }

                            //存到主表
                            var InstallCGPJID = "";
                            foreach (var item_ID in IDList)
                            {
                                InstallCGPJID += item_ID + ",";
                            }
                            //去尾逗号
                            entity.RegularAccessoriesID = InstallCGPJID.Substring(0, InstallCGPJID.LastIndexOf(","));
                            entity.RegularAccessories = dto.RegularAccessories;
                            entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;

                        }
                        else
                        {
                            //单个新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.RegularAccessories,//配件名称
                                PartsNum = dto.RegularAccessoriesNumber,//配件数量
                                PartsType = "常规配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);

                            //存到主表
                            entity.RegularAccessoriesID = entity_parts.Id;
                            entity.RegularAccessories = dto.RegularAccessories;
                            entity.RegularAccessoriesNumber = dto.RegularAccessoriesNumber;
                        }
                    }
                    else
                    {
                        //当无配件时
                        //更新主表
                        entity.RegularAccessoriesID = "";//常规配件ID
                        entity.RegularAccessories = null;//常规配件名称
                        entity.RegularAccessoriesNumber = null;//常规配件数量

                        //查出所有的常规配件
                        var AllSelecctCGPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "常规配件").ToList();

                        //循环删除
                        foreach (var item in AllSelecctCGPJ)
                        {
                            //删除
                            var entities = _context.parts.Attach(item);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item);
                        }
                    }
                }
            
            //摄像头配件
            if (dto.CameraAccessoriesID != null)
                {
                    //存放不删除的配件id
                    List<string> IDList = new List<string>();

                    //查出所有的设备
                    var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "摄像头配件").ToList();

                    //判断单个配件或多个配件
                    //多个
                    if (dto.CameraAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_SXTPJID = dto.CameraAccessoriesID.Split(",");//配件id
                        string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                        string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量

                        //进行判断：判断配件表增删改
                        for (int i = 0; i < strArr_SXTPJID.Count(); i++)
                        {
                            //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                            var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_SXTPJID[i]);

                            if (SelectParts != null)
                            {//更新配件
                                SelectParts.PartsName = strArr_SXTPJ[i];//配件名称
                                SelectParts.PartsNum = strArr_SXTPJNum[i];//配件数量
                                SelectParts.Updater = dto.Updater;//更新人
                                SelectParts.UpdateTime = DateTime.Now;//更新的时间

                                IDList.Add(SelectParts.Id);
                            }
                            else if (strArr_SXTPJID[i] == "")
                            {//新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_SXTPJ[i],//配件名称
                                    PartsNum = strArr_SXTPJNum[i],//配件数量
                                    PartsType = "摄像头配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctSXTPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallSXTPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSXTPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                        entity.CameraAccessories = dto.CameraAccessories;
                        entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                    }
                    //单个
                    else
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.CameraAccessoriesID);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = dto.CameraAccessories;//配件名称
                            SelectParts.PartsNum = dto.CameraAccessoriesNumber;//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (dto.CameraAccessoriesID == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.CameraAccessories,//配件名称
                                PartsNum = dto.CameraAccessoriesNumber,//配件数量
                                PartsType = "摄像头配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctSXTPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallSXTPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallSXTPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                        entity.CameraAccessories = dto.CameraAccessories;
                        entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                    }
                }
            else
                {
                    //当常规配件id为空，配件名不为空时，为新增
                    if (dto.CameraAccessories != null)
                    {
                        //存放拼接id
                        List<string> IDList = new List<string>();

                        if (dto.CameraAccessories.IndexOf(',') != -1)
                        {
                            string[] strArr_SXTPJ = dto.CameraAccessories.Split(",");//配件名称
                            string[] strArr_SXTPJNum = dto.CameraAccessoriesNumber.Split(",");//配件数量
                                                                                              //多个新增配件
                            for (int i = 0; i < strArr_SXTPJ.Count(); i++)
                            {
                                //新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_SXTPJ[i],//配件名称
                                    PartsNum = strArr_SXTPJNum[i],//配件数量
                                    PartsType = "摄像头配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }

                            //存到主表
                            var InstallSXTPJID = "";
                            foreach (var item_ID in IDList)
                            {
                                InstallSXTPJID += item_ID + ",";
                            }
                            //去尾逗号
                            entity.CameraAccessoriesID = InstallSXTPJID.Substring(0, InstallSXTPJID.LastIndexOf(","));
                            entity.CameraAccessories = dto.CameraAccessories;
                            entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;

                        }
                        else
                        {
                            //单个新增配件
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.CameraAccessories,//配件名称
                                PartsNum = dto.CameraAccessoriesNumber,//配件数量
                                PartsType = "摄像头配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);

                            //存到主表
                            entity.CameraAccessoriesID = entity_parts.Id;
                            entity.CameraAccessories = dto.CameraAccessories;
                            entity.CameraAccessoriesNumber = dto.CameraAccessoriesNumber;
                        }
                    }
                    else
                    {
                        //当无配件时
                        //更新主表
                        entity.CameraAccessoriesID = "";//摄像头配件ID
                        entity.CameraAccessories = null;//摄像头配件名称
                        entity.CameraAccessoriesNumber = null;//摄像头配件数量

                        //查出所有的摄像头配件
                        var AllSelecctSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "摄像头配件").ToList();

                        //循环删除
                        foreach (var item in AllSelecctSXTPJ)
                        {
                            //删除
                            var entities = _context.parts.Attach(item);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item);
                        }
                    }
                }
            
            //存储配件
            if (dto.StorageAccessoriesID != null)
                {
                    //存放不删除的配件id
                    List<string> IDList = new List<string>();

                    //查出所有的设备
                    var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "存储配件").ToList();

                    //判断单个配件或多个配件
                    //多个
                    if (dto.StorageAccessories.IndexOf(',') != -1)
                    {
                        string[] strArr_CCPJID = dto.StorageAccessoriesID.Split(",");//配件id
                        string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                        string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量

                        //进行判断：判断配件表增删改
                        for (int i = 0; i < strArr_CCPJID.Count(); i++)
                        {
                            //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                            var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == strArr_CCPJID[i]);

                            if (SelectParts != null)
                            {//更新配件
                                SelectParts.PartsName = strArr_CCPJ[i];//配件名称
                                SelectParts.PartsNum = strArr_CCPJNum[i];//配件数量
                                SelectParts.Updater = dto.Updater;//更新人
                                SelectParts.UpdateTime = DateTime.Now;//更新的时间

                                IDList.Add(SelectParts.Id);
                            }
                            else if (strArr_CCPJID[i] == "")
                            {//新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_CCPJ[i],//配件名称
                                    PartsNum = strArr_CCPJNum[i],//配件数量
                                    PartsType = "存储配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctCCPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallCCPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCCPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                        entity.StorageAccessories = dto.StorageAccessories;
                        entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                    }
                    //单个
                    else
                    {
                        //看配件表中是否存在，如果【存在就更新】，【id为空就新增】，【不存在就删除】
                        var SelectParts = await _context.parts.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.StorageAccessoriesID);

                        if (SelectParts != null)
                        {//更新配件
                            SelectParts.PartsName = dto.StorageAccessories;//配件名称
                            SelectParts.PartsNum = dto.StorageAccessoriesNumber;//配件数量
                            SelectParts.Updater = dto.Updater;//更新人
                            SelectParts.UpdateTime = DateTime.Now;//更新的时间

                            IDList.Add(SelectParts.Id);
                        }
                        else if (dto.StorageAccessoriesID == "")
                        {//新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.StorageAccessories,//配件名称
                                PartsNum = dto.StorageAccessoriesNumber,//配件数量
                                PartsType = "存储配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            IDList.Add(entity_parts.Id);

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);
                        }

                        //字典进行比较删除
                        //创建一个字典，作为容器
                        Dictionary<string, string> dic = new Dictionary<string, string>();
                        foreach (var item in IDList)
                        {
                            //往容器内加要去作为对比的数据
                            dic.Add(item, item);
                        }
                        foreach (var item_ in AllSelecctCCPJ)
                        {
                            //对比的key去对比整个集合,不相等的删除
                            if (!dic.ContainsKey(item_.Id))
                            {
                                //删除
                                var entities = _context.parts.Attach(item_);
                                //Remove()起到了标记当前对象为删除状态，可以删除
                                _context.parts.Remove(item_);
                            }
                        }

                        //存到主表
                        var InstallCCPJID = "";
                        foreach (var item_ID in IDList)
                        {
                            InstallCCPJID += item_ID + ",";
                        }
                        //去尾逗号
                        entity.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                        entity.StorageAccessories = dto.StorageAccessories;
                        entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                    }
                }
            else
                {
                    //当存储配件id为空，配件名不为空时，为新增
                    if (dto.StorageAccessories != null)
                    {
                        //存放拼接id
                        List<string> IDList = new List<string>();

                        if (dto.StorageAccessories.IndexOf(',') != -1)
                        {
                            string[] strArr_CCPJ = dto.StorageAccessories.Split(",");//配件名称
                            string[] strArr_CCPJNum = dto.StorageAccessoriesNumber.Split(",");//配件数量
                                                                                              //多个新增配件
                            for (int i = 0; i < strArr_CCPJ.Count(); i++)
                            {
                                //新增配件
                                partsAddDto Dto = new partsAddDto()
                                {
                                    PartsName = strArr_CCPJ[i],//配件名称
                                    PartsNum = strArr_CCPJNum[i],//配件数量
                                    PartsType = "存储配件",//配件类型
                                    InstallID = dto.Id,//新装表关联主表ID
                                    Creator = dto.Updater,//更新人
                                };
                                var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                                entity_parts.Init();

                                IDList.Add(entity_parts.Id);

                                //数据来源：PC端
                                entity_parts.DataSource = DataSourceType.PC;

                                _context.parts.Add(entity_parts);
                            }

                            //存到主表
                            var InstallCCPJID = "";
                            foreach (var item_ID in IDList)
                            {
                                InstallCCPJID += item_ID + ",";
                            }
                            //去尾逗号
                            entity.StorageAccessoriesID = InstallCCPJID.Substring(0, InstallCCPJID.LastIndexOf(","));
                            entity.StorageAccessories = dto.StorageAccessories;
                            entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;

                        }
                        else
                        {
                            //单个新增配件
                            //新增配件
                            partsAddDto Dto = new partsAddDto()
                            {
                                PartsName = dto.StorageAccessories,//配件名称
                                PartsNum = dto.StorageAccessoriesNumber,//配件数量
                                PartsType = "存储配件",//配件类型
                                InstallID = dto.Id,//新装表关联主表ID
                                Creator = dto.Updater,//更新人
                            };
                            var entity_parts = _mapper.Map<partsAddDto, partsEntity>(Dto);
                            entity_parts.Init();

                            //数据来源：PC端
                            entity_parts.DataSource = DataSourceType.PC;

                            _context.parts.Add(entity_parts);

                            //存到主表
                            entity.StorageAccessoriesID = entity_parts.Id;
                            entity.StorageAccessories = dto.StorageAccessories;
                            entity.StorageAccessoriesNumber = dto.StorageAccessoriesNumber;
                        }
                    }
                    else
                    {
                        //当无配件时
                        //更新主表
                        entity.StorageAccessoriesID = "";//存储配件ID
                        entity.StorageAccessories = null;//存储配件名称
                        entity.StorageAccessoriesNumber = null;//存储配件数量

                        //查出所有的存储配件
                        var AllSelecctCCPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == dto.Id && x.PartsType == "存储配件").ToList();

                        //循环删除
                        foreach (var item in AllSelecctCCPJ)
                        {
                            //删除
                            var entities = _context.parts.Attach(item);
                            //Remove()起到了标记当前对象为删除状态，可以删除
                            _context.parts.Remove(item);
                        }
                    }
                }
            
            #endregion
            

            //进行安装单编辑时，如需计算安装数量是否异常，则在更新配件步骤之后(2022/3/28)
            #region 计算安装数量是否异常
            var InstallSBNumber = 0;//主表设备数量
            //var InstallData = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);//查出主表计划数量(2022/3/28 lxw注释)
            //算出设备数量(以更新后的设备信息为主)
            if (entity.EquipmentNumber != null)
            {
                if (entity.EquipmentNumber.IndexOf(',') != -1)
                {//多个
                    string[] strArr_SBNum = entity.EquipmentNumber.Split(",");//配件数量
                    foreach (var item in strArr_SBNum)
                    {
                        InstallSBNumber += Convert.ToInt32(item);
                    }
                }
                else
                {
                    //单个
                    InstallSBNumber = Convert.ToInt32(entity.EquipmentNumber);
                }
            }
            else//如果是“对接”安装模式，则没有设备数量，以计划安装数为判断依据
            {
                InstallSBNumber = entity.PlanInstalledQuantity;
            }
            var CKSimCarCount = _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == entity.Id).Count();
            //判断数量是否为异常
            if (CKSimCarCount > InstallSBNumber)
            {
                entity.NumberYNAbnormal = "数量异常";
            }
            else
            {
                entity.NumberYNAbnormal = "数量正常";
            }
            #endregion


            var cksiminfoentitys =await _context.CKSIMInfo.Where(u => u.InstallID == entity.Id).ToListAsync();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.InstallId == entity.Id).ToListAsync();
            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.InstallId == entity.Id).ToListAsync();
            List<BasicInformationEntity> storageBasicInformation = new();
            foreach (var cksiminfoentity in cksiminfoentitys)
            {
                if (dto.OnThePlatform == "是" && dto.YNTechnologyScene == false && cksiminfoentity.CarInfoISComplete == true)
                {
                    cksiminfoentity.XTYNExamine = "已审核";//已审核

                    if (entity.ShStartTime == null)
                    {
                        entity.ShStartTime = cksiminfoentity.ShCompleteTime;
                    }

                    //如果基础资料已经存在该辆车的数据，则更新基础资料的数据
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.CKSIMInfoId == cksiminfoentity.Id);
                    if (queryBasicInformation != null)
                    {
                        EditUpdateBasicInformation(queryBasicInformation, entity, cksiminfoentity);

                        var queryInstallAccount = queryInstallAccountList.FirstOrDefault(x => x.BasicInformationId == queryBasicInformation.Id);
                        if (queryInstallAccount != null)//如果新装挂账已经存在数据，则更新新装挂账的数据
                        {
                            EditUpdateInstallAccount(queryBasicInformation, queryInstallAccount);
                        }
                    }
                    else
                    {
                        //本来只有安装单进入基础资料表
                        //现在是移装、平移、安装、对接+新安装、对接都进基础资料表
                        if (entity.InstallationMode == "移装" || entity.InstallationMode == "平移" || entity.InstallationMode == "安装" || entity.InstallationMode == "对接+新安装" || entity.InstallationMode == "对接")
                        {
                            InstallCKSIMInfoDto installCKSIMInfoDto = new();
                            installCKSIMInfoDto.Costomerunit = dto.Costomerunit;
                            installCKSIMInfoDto.BasicInformationId = Guid.NewGuid().ToString("N");
                            installCKSIMInfoDto.InstallAccountId = Guid.NewGuid().ToString("N");
                            await AddDateToBasicInformation(storageBasicInformation, dto.Updater, entity, cksiminfoentity, installCKSIMInfoDto);
                        }
                        else
                            await AddFinanceOtherTasks(dto.Updater, entity, cksiminfoentity);
                    }
                }
                //else
                //{
                //    cksiminfoentity.XTYNExamine = "未审核";//未审核
                //}
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> ProcessAsync(InstallUpdateDto dto, string username)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.Install.FirstOrDefault(u => u.Id == dto.Id);
                
                entity.Iscomplete = dto.Iscomplete;

                //【是否结单业务】：结单将数据添加到【财务管理-基础资料】
                if (dto.Iscomplete == "是")
                {
                    var abnormalPool = await _context.AbnormalPool.FirstOrDefaultAsync(x => !x.IsClosed && x.BizId == entity.Id);
                    if (abnormalPool != null)
                    {
                        abnormalPool.IsClosed = true;
                        abnormalPool.CloseReason = "已结单";
                    }

                    if (dto.CoordinateIsSmsNotice == 1 && dto.CoordinateSmsNoticeTelephone.IsNotBlank())
                    {
                        var telephoneList = dto.CoordinateSmsNoticeTelephone.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

                        var existingTelephones = await _context.CustomerarCarNumTelephone
                            .Where(x => x.Data == dto.Costomerunit && telephoneList.Contains(x.Telephone))
                            .Select(x => x.Telephone)
                            .ToListAsync();

                        var newTelephoneEntities = telephoneList
                            .Where(t => !existingTelephones.Contains(t))
                            .Select(t => new CustomerarCarNumTelephoneEntity
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                CreateDateTime = DateTime.Now,
                                Type = 1,
                                Data = dto.Costomerunit,
                                Telephone = t
                            })
                            .ToList();

                        if (newTelephoneEntities.Count > 0)
                        {
                            _context.CustomerarCarNumTelephone.AddRange(newTelephoneEntities);
                        }

                        var cKSIMInfoList = await _context.CKSIMInfo.Where(x => !x.IsDeleted && x.InstallID == dto.Id).ToListAsync();
                        var carnum = "";
                        if (cKSIMInfoList.Count > 4)
                        {
                            carnum = cKSIMInfoList.Count + "辆车";
                        }
                        else
                        {
                            carnum = cKSIMInfoList.Select(x => x.CarNum).ToList().Join(",");
                        }

                        foreach (var item in telephoneList)
                        {
                            
                            var templateParam = JsonConvert.SerializeObject(new { costomername = entity.Costomerunit, carnum = carnum });
                            var content = "尊敬的" + entity.Costomerunit + "，您的" + carnum + "已完成安装，祝您生活愉快，谢谢！";

                            SMSDataAddDto sMSDataAdd = new();
                            sMSDataAdd.Phone = item;
                            sMSDataAdd.Sign = "佳创天狮";
                            sMSDataAdd.TemplateCode = "SMS_491380437";
                            sMSDataAdd.Content = content;
                            sMSDataAdd.TemplateParamJson = templateParam;
                            sMSDataAdd.Creator = username;

                            await _smsDataService.AutomaticSendSMSAsync(sMSDataAdd);
                        }
                    }
                    entity.Coordinate = username;
                    entity.JdDistributeLeafletsTime = DateTime.Now;
                    entity.CoordinateIsSmsNotice = dto.CoordinateIsSmsNotice;
                    entity.CoordinateSmsNoticeTelephone = dto.CoordinateSmsNoticeTelephone;
                    await CompleteAddDateToBasicInformation(entity, dto.Id, username);
                }

                if (dto.followup != null)
                {
                    if (entity.Historicalfollowup != null)
                    {
                        entity.Historicalfollowup = entity.Historicalfollowup + "\r\n" + dto.followup + "-" + username + "-" + DateTime.Now;
                    }
                    else
                    {
                        entity.Historicalfollowup = dto.followup + "-" + username + "-" + DateTime.Now;
                    }
                }
                entity.DispatchInstructions = dto.DispatchInstructions;
                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 新装结单=>结单后将数据添加到基础资料表
        /// </summary>
        /// <param name="entity">新装表Entity</param>
        /// <param name="installId">新装表关联id</param>
        /// <param name="username">当前登录用户名</param>
        /// <returns></returns>
        public async Task CompleteAddDateToBasicInformation(InstallEntity entity, string installId, string username)
        {
            var quertCksiminfoList = await _context.CKSIMInfo.Where(u => u.InstallID == installId && !u.IsDeleted).ToListAsync();

            if (quertCksiminfoList.Count > 0)
            {
                //查询仓库表的车辆跟sim集合
                var cksiminfoCarNumList = quertCksiminfoList.Select(x => x.CarNum).ToList();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && cksiminfoCarNumList.Contains(x.CarNum)).ToListAsync();
                List<BasicInformationEntity> storageBasicInformation = new();
                foreach (var item in quertCksiminfoList)
                {
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.CarNum == item.CarNum && x.TerminalID == item.EquipmentID);

                    if (queryBasicInformation == null)
                    {
                        InstallCKSIMInfoDto installCKSIMInfoDto = new()
                        {
                            Costomerunit = entity.Costomerunit
                        };

                        //本来只有安装单进入基础资料表
                        //现在是移装、平移、安装、对接+新安装、对接都进基础资料表
                        if (entity.InstallationMode == "移装" || entity.InstallationMode == "平移" || entity.InstallationMode == "安装" || entity.InstallationMode == "对接+新安装" || entity.InstallationMode == "对接")
                            await AddDateToBasicInformation(storageBasicInformation, username, entity, item, installCKSIMInfoDto);
                    }
                }
            }
        }

        /// <summary>
        /// 新装结单--安装模式--不为移装、平移、安装、对接+新安装、对接时；将此单存入“财务管理--其他任务”
        /// </summary>
        /// <returns></returns>
        private async Task AddFinanceOtherTasks(string username, InstallEntity entity, CKSIMInfoEntity CKSIMInfo)
        {
            try
            {
                var basicInformationEntity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.CostomerUnit == entity.Costomerunit);
                string firstSignerId = null; //第一签约人ID
                string firstSigner = null; //第一签约人姓名
                DateTime? firstSigningTime = null; //第一签约时间
                string departmentId = null; //部门ID
                string departmentName = null; //部门名称
                string businessId = null; //下单业务员ID
                string business = entity.Bussiness; //下单业务员姓名

                var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == entity.Bussiness); //获取下单业务员在用户表中的实体数据
                if (null != userEntity)
                {
                    businessId = userEntity.Id;
                    departmentId = userEntity.DepartmentId;
                }

                //客户单位在基础资料中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间
                if (null != basicInformationEntity && entity.CarType == "行业车")
                {
                    firstSignerId = basicInformationEntity.FirstSignerId;
                    firstSigner = basicInformationEntity.FirstSigner;
                    firstSigningTime = basicInformationEntity.FirstSigningTime;
                }
                else //若不存在，则第一签约人为安装任务中下单业务员、第一签约时间为此任务中安装日期
                {
                    firstSignerId = businessId;
                    firstSigner = entity.Bussiness;
                    firstSigningTime = entity.PlannedInstallationTime;
                }

                if (!string.IsNullOrEmpty(departmentId))
                {
                    var departmentsEntity = await _context.Departments.FirstOrDefaultAsync(x => x.Id == departmentId);
                    if (null != departmentsEntity)
                        departmentName = departmentsEntity.Name;
                }

                _context.FinanceOtherTask.Add(new FinanceOtherTaskEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    CreateDateTime = DateTime.Now,
                    Creator = username,
                    IsDeleted = false,
                    InstallId = entity.Id,
                    CKSIMInfoId = CKSIMInfo.Id,
                    CarNum = CKSIMInfo.CarNum,
                    SecondCarNum = CKSIMInfo.SecondCarNum,
                    SelfMadeNumber = CKSIMInfo.SelfNumbering,
                    CostomerUnit = entity.Costomerunit,
                    CostomerType = entity.CostomerType,
                    SimID = CKSIMInfo.SimNumber,
                    TerminalID = CKSIMInfo.EquipmentID,
                    FrameNumber = CKSIMInfo.FrameNumber,
                    MotorCade = entity.SubjectionMotorcade,
                    EquipmentName = CKSIMInfo.CKSimEquipment,
                    InstallDate = CKSIMInfo.installTime,
                    DepartmentId = departmentId,
                    DepartmentName = departmentName,
                    BusinessId = businessId,
                    Business = business,
                    FirstSignerId = firstSignerId,
                    FirstSigner = firstSigner,
                    FirstSigningTime = firstSigningTime,
                    PlatformType = entity.PlatformName,
                    ThisTimePayDate = null,
                    NextTimePayDate = firstSigningTime,
                    LastPayDate = null,
                    UseState = "在网",
                    UseStateDate = null,
                    ContactMode = null,
                    MarketFee = null,
                    IsRead = false,
                    Remarks = "",
                    InstallationMode = entity.InstallationMode,//安装模式
                    ServiceFee = entity.ServiceFee,//服务费
                    ServiceFeeUnit = entity.ServiceFeeUnit,//服务费单位
                    PaymentMode = entity.PaymentMode,//缴费方式
                    InstallFee = entity.InstallFee,//安装费
                    CarType = entity.CarType,
                });
            }
            catch (Exception ex)
            {
                log.Error("新装结单其他任务：" + ex.Message);
            }
        }

        /// <summary>
        /// 新装结单--安装模式为移装、平移、安装、对接+新安装、对接的数据，添加到基础资料表
        /// </summary>
        /// <returns></returns>
        public async Task AddDateToBasicInformation(List<BasicInformationEntity> storageBasicInformation, string username, InstallEntity entity, CKSIMInfoEntity CKSIMInfo, InstallCKSIMInfoDto installCKSIMInfoDto)
        {
            var basicInformationEntity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.CostomerUnit == entity.Costomerunit);
            
            string firstSignerId = null; //第一签约人ID
            string firstSigner = null; //第一签约人姓名
            DateTime? firstSigningTime = null; //第一签约时间
            string departmentId = null; //部门ID
            string departmentName = null; //部门名称
            string businessId = null; //下单业务员ID
            string business = entity.Bussiness; //下单业务员姓名
            string belongingBusiness = null;//所属业务员
            string belongingBusinessid = null;//所属业务员ID

            var userEntity = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == entity.Bussiness); //获取下单业务员在用户表中的实体数据
            if (null != userEntity)
            {
                businessId = userEntity.Id;
                departmentId = userEntity.DepartmentId;
            }

            //客户单位在客户档案中若存在且安装单为行业车，则获取此条数据的第一签约人ID、第一签约人姓名、第一签约时间、所属业务员
            if (entity.CarType == "行业车")
            {
                var customerInfo = await _context.CustomerArchives.FirstOrDefaultAsync(b => !b.IsDeleted && b.CustomerUnit == installCKSIMInfoDto.Costomerunit);
                if (null != customerInfo)
                {
                    firstSignerId = customerInfo.FirstSignerId;
                    firstSigner = customerInfo.FirstSigner;
                    firstSigningTime = customerInfo.FirstSigningTime;
                    belongingBusinessid = customerInfo.BelongingBusinessId;
                    belongingBusiness = customerInfo.BelongingBusiness;
                }
            }
            else //若不存在，则第一签约人为安装任务中下单业务员、第一签约时间为此任务中安装日期
            {
                firstSignerId = businessId;
                firstSigner = entity.Bussiness;
                firstSigningTime = entity.PlannedInstallationTime;
                belongingBusiness = entity.Bussiness;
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
            if (CKSIMInfo.installTime == null)
            {
                if (!entity.YNTechnologyScene)
                {
                    if (CKSIMInfo.ShCompleteTime != null)
                    {
                        installTime = Convert.ToDateTime(CKSIMInfo.ShCompleteTime).Date;
                    }
                    else
                    {
                        installTime = entity.PlannedInstallationTime ?? DateTime.Now;
                    }
                }
                else
                {
                    installTime = DateTime.Now;
                }
            }
            

            BasicInformationAddDto basicInformationAddDto = new()
            {
                Id = installCKSIMInfoDto.BasicInformationId,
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
                GpsDeviceMode = CKSIMInfo.GpsDeviceMode,
                InstallDate = installTime,
                DepartmentId = departmentId,
                DepartmentName = departmentName,
                BusinessId = businessId,
                Business = business,
                EntryBusinessId = businessId,
                EntryBusiness = business,
                FirstSignerId = firstSignerId,
                FirstSigner = firstSigner,
                FirstSigningTime = firstSigningTime,
                PlatformType = entity.PlatformName,
                ThisTimePayDate = null,
                NextTimePayDate = entity.FirstServiceTime != null ? entity.FirstServiceTime : installTime,
                LastPayDate = null,
                UseState = "在网",
                UseStateDate = null,
                ContactMode = null,
                MarketFee = null,
                IsRead = false,
                Remarks = string.IsNullOrEmpty(installCKSIMInfoDto.Authorizer) ? "" : installCKSIMInfoDto.Authorizer + "已授权",
                InstallationMode = entity.InstallationMode,//安装模式
                ServiceFee = entity.ServiceFee,//服务费
                ServiceFeeUnit = entity.ServiceFeeUnit,//服务费单位
                PaymentMode = entity.PaymentMode,//缴费方式
                InstallFee = entity.InstallFee,//安装费
                CarType = entity.CarType,
                IsOnAccount = true,//是否挂账
                BelongingBusinessId = belongingBusinessid,
                BelongingBusiness = belongingBusiness
            };

            var basicInformation = _mapper.Map<BasicInformationAddDto, BasicInformationEntity>(basicInformationAddDto);

            if (basicInformation.InstallationMode == "移装")
            {
                basicInformation.IsOnAccount = false;
            }

            //数据来源：PC端
            basicInformation.DataSource = DataSourceType.PC;


            if (storageBasicInformation.Count > 0)
            {
                //storageBasicInformation为存在基础资料的数据
                //用于判断同一笔安装单下同一辆车是否有多个设备
                //多个设备只需要给其中一条数据赋值金额，其他数据金额为0并且不挂帐
                //单个设备正常流程赋值金额
                var query = storageBasicInformation.OrderByDescending(x => x.InstallFee).FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (query != null && query.InstallFee != 0)
                {
                    basicInformation.InstallFee = 0;
                    basicInformation.ServiceFee = 0;
                    basicInformation.IsOnAccount = false;
                    basicInformation.Remarks = "同一笔安装单同一车牌下面存在多个设备，只在其中一个设备挂金额，其他设备金额均为零";
                }
            }

            _context.BasicInformation.Add(basicInformation);
            storageBasicInformation.Add(basicInformation);
            if (basicInformation.IsOnAccount)//安装模式为移装的不需要挂新装账
            {
                InstallAccountAddDto installAccountAddDto = new()
                {
                    Id = installCKSIMInfoDto.InstallAccountId,
                    Creator = username,
                    BasicInformationId = basicInformation.Id,
                    InstallId = basicInformation.InstallId,
                    CostomerUnit = basicInformation.CostomerUnit,
                    MotorCade = basicInformation.MotorCade,
                    CarType = basicInformation.CarType,
                    UseState = basicInformation.UseState,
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
                    BelongingBusiness = belongingBusiness
                };
                var ibaEntity = _mapper.Map<InstallAccountAddDto, InstallAccountEntity>(installAccountAddDto);
                ibaEntity.DataSource = DataSourceType.PC;//数据来源：PC端
                _context.InstallAccount.Add(ibaEntity);
            }
        }

        /// <summary>
        /// 变更客户档案
        /// </summary>
        /// <param name="id">主键</param>
        /// /// <param name="username">用户名</param>
        /// <returns></returns>
        public async Task<bool> UpdateCustomerArchives(InstallCKSIMInfoDto dto, string username)
        {
            List<CustomerArchivesChangeContentEntity> list = new();
            var data =await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            if (data != null)
            {
                var installdata =await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == data.InstallID);
                if (installdata != null && installdata.CarType == "行业车" && installdata.CostomerType != "渠道客户" && installdata.CostomerType != "代办客户")
                {
                    var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == installdata.Costomerunit && installdata.CostomerType != "渠道客户" && installdata.CostomerType != "代办客户");

                    if (queryCustomerArchives != null && queryCustomerArchives.IsIntention)
                    {
                        queryCustomerArchives.IsIntention = false;
                        var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 下安装单，所以系统自动将该客户由意向转为行业" + Environment.NewLine;
                        CustomerArchivesChangeContentEntity customerArchivesChangeContentEntity = new()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            Creator = username,
                            CreateDateTime = DateTime.Now,
                            CustomerArchivesId = queryCustomerArchives.Id,
                            BelongingBusiness = queryCustomerArchives.BelongingBusiness,
                            BelongingBusinessId = queryCustomerArchives.BelongingBusinessId,
                            ModifiedContent = modifiedContent,
                            IntentionTransferIndustryTime = DateTime.Now,
                        };
                        list.Add(customerArchivesChangeContentEntity);

                        var queryCustomerArchivesChangeContent = _context.CustomerArchivesChangeContent.OrderByDescending(x => x.IndustryTransferIntentionTime).FirstOrDefault(x => x.IndustryTransferIntentionTime != null && x.CustomerArchivesId == queryCustomerArchives.Id);

                        var firstSigningTime = data.installTime != null ? data.installTime : installdata.PlannedInstallationTime;

                        //客户档案变更记录的行业转意向为空，说明该客户是新建档案并且为意向客户，需要将第一签约人跟第一签约时间填充为安装单的安装人跟安装时间
                        //客户档案变更记录的行业转意向不为空并且转移的时间大于六个月，说明该客户是重新签约回来，需要重新归属第一签约人跟第一签约时间
                        if (queryCustomerArchivesChangeContent == null || (queryCustomerArchivesChangeContent != null && queryCustomerArchivesChangeContent.IndustryTransferIntentionTime?.AddMonths(6) < firstSigningTime)) 
                        {
                            var modifiedContent1 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 下安装单，所以系统自动将该客户的第一签约人由" + queryCustomerArchives.FirstSigner + "更改为" + installdata.Bussiness + Environment.NewLine;
                            modifiedContent1 = modifiedContent1 + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 下安装单，所以系统自动将该客户的第一签约时间由" + queryCustomerArchives.FirstSigningTime + "更改为" + firstSigningTime + Environment.NewLine;
                            CustomerArchivesChangeContentEntity customerArchivesChangeContent = new()
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                Creator = username,
                                CreateDateTime = DateTime.Now,
                                CustomerArchivesId = queryCustomerArchives.Id,
                                ModifiedContent = modifiedContent1,
                            };
                            list.Add(customerArchivesChangeContent);

                            queryCustomerArchives.FirstSigner = installdata.Bussiness;
                            if (installdata.BusinessId.IsBlank())
                            {
                                var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == installdata.Bussiness);
                                installdata.BusinessId = user != null ? user.Id :"";
                            }
                            queryCustomerArchives.FirstSignerId = installdata.BusinessId;
                            queryCustomerArchives.FirstSigningTime = firstSigningTime;
                        }

                        _context.CustomerArchivesChangeContent.AddRange(list);
                    }
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 协调审核
        /// </summary>
        /// <param name="id">主键</param>
        /// /// <param name="username">用户名</param>
        /// <returns></returns>
        public async Task<bool> ExamineAsync(InstallCKSIMInfoDto dto, string username)
        {
            dto.CarNum = dto.CarNum?.Trim();
            dto.EquipmentID = dto.EquipmentID?.Trim();

            var boolFlag = false;
            var data = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    data.ShCoordinate = username;
                    data.ShCompleteTime = DateTime.Now;
                    data.XTYNExamine = "已审核";
                    data.CarNum = dto.CarNum;
                    data.EquipmentID = dto.EquipmentID;
                    data.SimNumber = dto.SimNumber;
                    data.FrameNumber = dto.FrameNumber;
                    data.CKSimEquipment = dto.CKEquipment;
                    data.EquipmentModel = dto.EquipmentModel;
                    data.CKSimEquipmentNumber = dto.CKEquipmentNumber;
                    data.RegularAccessories = dto.CKRegularAccessories;
                    data.RegularAccessoriesNumber = dto.CKRegularAccessoriesNumber;
                    data.CameraAccessories = dto.CKCameraAccessories;
                    data.CameraAccessoriesNumber = dto.CKCameraAccessoriesNumber;
                    data.StorageAccessories = dto.CKStorageAccessories;
                    data.StorageAccessoriesNumber = dto.CKStorageAccessoriesNumber;
                    data.ContractNo = dto.ContractNo;
                    data.CertificateNo = dto.CertificateNo;
                    data.CollectionOrNot = dto.CollectionOrNot;
                    data.AmountCollected = dto.AmountCollected;
                    data.IsComputeCommission = dto.IsComputeCommission;
                    data.NotComputeCommissionReason = dto.NotComputeCommissionReason;
                    var installdata = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == data.InstallID);
                    if (installdata != null)
                        dto.Costomerunit = installdata.Costomerunit;

                    if (installdata.ShStartTime == null)
                    {
                        installdata.ShStartTime = data.ShCompleteTime;
                    }

                    //IsAddBasicInformationStr分为四种情况
                    //1.添加：正常流程流转到基础资料跟新装挂账
                    //2.不添加：不流转到基础资料跟新装挂账
                    //3.更新并挂账：更新基础资料指定字段并重新挂账
                    //4.更新不挂帐：更新基础资料指定字段但不重新挂账
                    if (dto.IsAddBasicInformationStr == "添加")
                    {
                        //本来只有安装单进入基础资料表
                        //现在是移装、平移、安装、对接+新安装、对接都进基础资料表
                        //网约车=》1.如果基础资料存在该车牌号数据则更新车载号跟安装时间字段，不存在则添加数据
                        //         2.存在基础资料的情况下同时存在新装挂账数据，则更新新装挂账数据，不存在新装挂账数据，则新增一条新装挂账数据
                        if (installdata.InstallationMode == "移装" || installdata.InstallationMode == "平移" || installdata.InstallationMode == "安装" || installdata.InstallationMode == "对接+新安装" || installdata.InstallationMode == "对接")
                        {
                            var queryBasicInformationList = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarNum == dto.CarNum && x.UseState != "退网").ToList();
                            if (queryBasicInformationList.Count > 0 && installdata.CostomerType == "网约车")
                            {
                                var queryBasicInformation = queryBasicInformationList.FirstOrDefault();
                                UpdateBasicInformation(queryBasicInformation, installdata, data);

                                var queryInstallAccount = _context.InstallAccount.FirstOrDefault(x => x.CarNum == dto.CarNum);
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
                                List<BasicInformationEntity> storageBasicInformation = queryBasicInformationList.Where(x => x.InstallId == data.InstallID).ToList();

                                await AddDateToBasicInformation(storageBasicInformation, username, installdata, data, dto);
                            }
                        }
                        else
                            await AddFinanceOtherTasks(username, installdata, data);
                    }
                    else if
                    (
                        dto.IsAddBasicInformationStr == "更新并挂账" ||
                        dto.IsAddBasicInformationStr == "更新不挂帐" ||
                        dto.IsAddBasicInformationStr == "更新不挂帐不更新缴费时间" ||
                        dto.IsAddBasicInformationStr == "更新并挂账，不更新缴费时间"
                    )
                    {
                        var queryBasicInformation = _context.BasicInformation.FirstOrDefault(x => !x.IsDeleted && x.CarNum == dto.CarNum && x.TerminalID == dto.EquipmentID && x.UseState != "退网");
                        if (queryBasicInformation != null)
                        {
                            var installTime = data.installTime;
                            if (installdata.FirstServiceTime != null)
                            {
                                installTime = installdata.FirstServiceTime;
                            }
                            else
                            {
                                if (data.installTime == null && data.ShCompleteTime == null)
                                {
                                    installTime = installdata.PlannedInstallationTime;
                                }
                            }
                            queryBasicInformation.InstallDate = installTime;

                            if (dto.IsAddBasicInformationStr != "更新不挂帐不更新缴费时间" && dto.IsAddBasicInformationStr != "更新并挂账，不更新缴费时间")
                            {
                                queryBasicInformation.NextTimePayDate = installTime;
                            }

                            queryBasicInformation.Business = installdata.Bussiness; //下单业务员姓名
                            var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == queryBasicInformation.Business);
                            if (user != null)
                            {
                                queryBasicInformation.BusinessId = user.Id;
                            }

                            queryBasicInformation.EquipmentName = data.CKSimEquipment;
                            queryBasicInformation.GpsDeviceMode = data.GpsDeviceMode;
                            queryBasicInformation.InstallFee = installdata.InstallFee;
                            queryBasicInformation.ServiceFee = installdata.ServiceFee;
                        }
                        if (dto.IsAddBasicInformationStr == "更新并挂账" || dto.IsAddBasicInformationStr == "更新并挂账，不更新缴费时间")
                        {
                            queryBasicInformation.IsOnAccount = true;

                            AgainAddInstallAccount(data, installdata, queryBasicInformation);
                        }
                    }
                    else if (dto.IsAddBasicInformationStr == "只挂账不更新")
                    {
                        var queryBasicInformation = _context.BasicInformation.FirstOrDefault(x => !x.IsDeleted && x.CarNum == dto.CarNum && x.TerminalID == dto.EquipmentID && x.UseState != "退网");
                        if (queryBasicInformation != null)
                        {
                            queryBasicInformation.IsOnAccount = true;
                            AgainAddInstallAccount(data, installdata, queryBasicInformation);
                        }
                    }
                    boolFlag = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                    return boolFlag;
                }
                catch (Exception e)
                {
                    log.Error("协调审核：" + e.Message);
                    transaction.Rollback();
                    return boolFlag;
                }
            }

        }

        /// <summary>
        /// 计算计划/实际安装数量合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(InstallFilters filters)
        {
            var resultStr = "";
            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete != "是");

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.carNum.IsNotBlank())
            {
                var CKSIMInfo_InstallID = (from c in _context.CKSIMInfo where !c.IsDeleted && c.CarNum == filters.carNum select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID.Contains(x.Id));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                var CKSIMInfo_InstallID1 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.EquipmentID == filters.equipmentID select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID1.Contains(x.Id));

            }
            if (filters.FrameNumber.IsNotBlank())
            {
                var CKSIMInfo_InstallID2 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.FrameNumber == filters.FrameNumber select c.InstallID).ToArray();

                query = query.Where(x => CKSIMInfo_InstallID2.Contains(x.Id));

            }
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
            if (filters.isdistributeLeaflets.IsNotBlank())
            {
                query = query.Where(x => x.IsdistributeLeaflets.Contains(filters.isdistributeLeaflets));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query = query.Where(x => x.xJAreaName == filters.xJAreaName);
            }
            if (filters.installArea.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.startInstallationTime != null)
            {
                query = query.Where(x => x.StartInstallationTime >= filters.startInstallationTime);
            }
            if (filters.startInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.startInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.StartInstallationTime <= aa);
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
            //是否查阅
            if (filters.YNConsult == "未阅")
            {
                query = query.Where(x => x.YNConsult == filters.YNConsult);
            }
            //数量是否异常
            if (filters.NumberYNAbnormal == "数量异常")
            {
                query = query.Where(x => x.NumberYNAbnormal == filters.NumberYNAbnormal);
            }

            var result = await query.ToListAsync();
            if (null != result && result.Count > 0)
            {
                resultStr += "  计划安装数量合计：" + "<font style='color:#f00;'>" + result.Select(x => x.PlanInstalledQuantity).Sum() + "</font>";
                resultStr += " &nbsp;&nbsp; 实际安装数量合计：" + "<font style='color:#f00;'>" + result.Select(x => x.InstalledQuantity).Sum() + "</font>";
            }
            return resultStr;
        }

        /// <summary>
        /// 安装页面派单功能根据主键查询模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<InstallUpdateDto> FindAsynctoUpdateDto(string id)
        {
            var Installentity = await _context.Install.FirstOrDefaultAsync(x => x.Id == id);
            var CKSIMInfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(x => x.InstallID == id);
            if (CKSIMInfoentity != null)
            {
                Installentity.CKRemarks = CKSIMInfoentity.CKPTRemarks;
            }
            var dto = _mapper.Map<InstallEntity, InstallUpdateDto>(Installentity);
            dto.PlannedInstallationTimeString = Installentity.PlannedInstallationTime != null ? Convert.ToDateTime(Installentity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";

            return dto;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallDto> FindAsync(string id)
        {
            var entity = await _context.Install.FirstOrDefaultAsync(u => u.Id == id);
            var CKSIMInfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(x => x.InstallID == id);
            if (CKSIMInfoentity != null)
            {
                entity.CKRemarks = CKSIMInfoentity.CKPTRemarks;
            }
            var dto = _mapper.Map<InstallEntity, InstallDto>(entity);
            dto.PlannedInstallationTimeString = entity.PlannedInstallationTime != null ? Convert.ToDateTime(entity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";


            //-------读取配件表为查询数据来源------
            var partsSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == id && x.PartsType == "设备").ToList();
            var SBName = "";
            var SBNum = "";
            foreach (var item in partsSB)
            {
                SBName += item.PartsName + ",";
                SBNum += item.PartsNum + ",";
            }
            dto.EquipmentCount = partsSB.Count;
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
            foreach (var item in partsCCSB)
            {
                CCPJName += item.PartsName + ",";
                CCPJNum += item.PartsNum + ",";
            }
            dto.StorageAccessories = CCPJName;
            dto.StorageAccessoriesNumber = CCPJNum;

            return dto;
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
            InstallCKSIMInfoDto dto = new InstallCKSIMInfoDto();
            dto.Id = cksiminfoentity.Id;
            dto.InstallID = installentity.Id;
            dto.Bussiness = installentity.Bussiness;
            dto.CostomerName = installentity.CostomerName;
            dto.ContactTel = installentity.ContactTel;
            dto.VehicleOwnerTel = installentity.VehicleOwnerTel;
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
            dto.PlatformRequirement = installentity.PlatformRequirement;
            dto.VehicleContact = installentity.VehicleContact;
            dto.followup = installentity.followup;
            dto.Historicalfollowup = installentity.Historicalfollowup;

            dto.PlannedInstallationTimeString = installentity.PlannedInstallationTime != null ? Convert.ToDateTime(installentity.PlannedInstallationTime).ToString("yyyy-MM-dd") : "";
            dto.CarNum = cksiminfoentity.CarNum;
            dto.EquipmentID = cksiminfoentity.EquipmentID;
            dto.SimNumber = cksiminfoentity.SimNumber;
            dto.OilNeedle = cksiminfoentity.OilNeedle;
            dto.FrameNumber = cksiminfoentity.FrameNumber;
            dto.ContractNo = cksiminfoentity.ContractNo;
            dto.CertificateNo = cksiminfoentity.CertificateNo;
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
            dto.CollectionOrNot = cksiminfoentity.CollectionOrNot;
            dto.AmountCollected = Math.Round(Convert.ToDecimal(cksiminfoentity.AmountCollected),2);
            dto.installTimestring = cksiminfoentity.installTime != null ? Convert.ToDateTime(cksiminfoentity.installTime).ToString("yyyy-MM-dd") : "";
            dto.installLevel = cksiminfoentity.installLevel;
            dto.installLevelRegion = cksiminfoentity.installLevelRegion;
            dto.VehicleUserPhone = cksiminfoentity.VehicleUserPhone;
            dto.VehicleUserInstallAddress = cksiminfoentity.InstallAddress;
            dto.AbnormalRegister = cksiminfoentity.AbnormalRegister;
            dto.JFYNWCAZ = cksiminfoentity.JFSFWCAZ;
            dto.JFRemarks = cksiminfoentity.JFRemarks;
            dto.CarInfoISComplete = cksiminfoentity.CarInfoISComplete;
            dto.OnThePlatform = installentity.OnThePlatform;
            dto.YNTechnologyScene = installentity.YNTechnologyScene;

            return dto;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id">安装信息</param>
        /// <returns></returns>
        public async Task<bool> SelectProcessUpdateAsync(InstallCKSIMInfoDto dto)
        {
            var cksiminfoentity = await _context.CKSIMInfo.FirstOrDefaultAsync(u => u.Id == dto.Id);
            var installentity = await _context.Install.FirstOrDefaultAsync(u => u.Id == cksiminfoentity.InstallID);
            cksiminfoentity.Id = dto.Id;
            cksiminfoentity.CarNum = dto.CarNum;
            cksiminfoentity.EquipmentID = dto.EquipmentID;
            cksiminfoentity.SimNumber = dto.SimNumber;
            cksiminfoentity.OilNeedle = dto.OilNeedle;
            cksiminfoentity.FrameNumber = dto.FrameNumber;
            cksiminfoentity.ContractNo = dto.ContractNo;
            cksiminfoentity.CertificateNo = dto.CertificateNo;
            cksiminfoentity.CKSimEquipment = dto.CKEquipment;
            cksiminfoentity.EquipmentModel = dto.EquipmentModel;
            cksiminfoentity.RegularAccessories = dto.CKRegularAccessories;
            cksiminfoentity.CameraAccessories = dto.CKCameraAccessories;
            cksiminfoentity.StorageAccessories = dto.CKStorageAccessories;
            cksiminfoentity.CKSimEquipmentNumber = dto.CKEquipmentNumber;
            cksiminfoentity.RegularAccessoriesNumber = dto.CKRegularAccessoriesNumber;
            cksiminfoentity.CameraAccessoriesNumber = dto.CKCameraAccessoriesNumber;
            cksiminfoentity.StorageAccessoriesNumber = dto.CKStorageAccessoriesNumber;
            cksiminfoentity.InstallersPeople = dto.InstallersPeople;
            cksiminfoentity.CollectionOrNot = dto.CollectionOrNot;
            cksiminfoentity.AmountCollected = dto.AmountCollected;
            cksiminfoentity.AbnormalRegister = dto.AbnormalRegister;
            cksiminfoentity.JFRemarks = dto.JFRemarks;

            //如果基础资料已经存在该辆车的数据，则更新基础资料的数据
            var basicInformation = _context.BasicInformation.FirstOrDefault(x => x.CKSIMInfoId == cksiminfoentity.Id);
            if (basicInformation != null)
            {
                if (basicInformation.FrameNumber != dto.FrameNumber)
                {
                    basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将车架号由" + basicInformation.FrameNumber + "变更为" + dto.FrameNumber + "\n" + basicInformation.Remarks;
                    basicInformation.FrameNumber = dto.FrameNumber;
                }
                if (basicInformation.CarNum != dto.CarNum)
                {
                    basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将车牌号由" + basicInformation.CarNum + "变更为" + dto.CarNum + "\n" + basicInformation.Remarks;
                    basicInformation.CarNum = dto.CarNum;
                }
                if (basicInformation.TerminalID != dto.EquipmentID)
                {
                    basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将车载号由" + basicInformation.TerminalID + "变更为" + dto.EquipmentID + "\n" + basicInformation.Remarks;
                    basicInformation.TerminalID = dto.EquipmentID;
                }
                if (basicInformation.SimID != dto.SimNumber)
                {
                    basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将Sim卡号由" + basicInformation.SimID + "变更为" + dto.SimNumber + "\n" + basicInformation.Remarks;
                    basicInformation.SimID = dto.SimNumber;
                }
                if (basicInformation.EquipmentName != dto.CKEquipment)
                {
                    basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将设备名称由" + basicInformation.EquipmentName + "变更为" + dto.CKEquipment + "\n" + basicInformation.Remarks;
                    basicInformation.EquipmentName = dto.CKEquipment;
                }

                var installAccount = _context.InstallAccount.FirstOrDefault(x => x.BasicInformationId == basicInformation.Id);
                if (installAccount != null)//如果新装挂账已经存在数据，则更新新装挂账的数据
                {
                    if (installAccount.CarNum != dto.CarNum)
                    {
                        installAccount.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将车牌号由" + installAccount.CarNum + "变更为" + dto.CarNum + "\n" + installAccount.Remarks;
                        installAccount.CarNum = dto.CarNum;
                    }
                    if (installAccount.TerminalID != dto.EquipmentID)
                    {
                        installAccount.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将车载号由" + installAccount.TerminalID + "变更为" + dto.EquipmentID + "\n" + installAccount.Remarks;
                        installAccount.TerminalID = dto.EquipmentID;
                    }
                    if (installAccount.EquipmentName != dto.CKEquipment)
                    {
                        installAccount.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装单车辆信息，系统同步更新了数据，将设备名称由" + installAccount.EquipmentName + "变更为" + dto.CKEquipment + "\n" + installAccount.Remarks;
                        installAccount.EquipmentName = dto.CKEquipment;
                    }
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids, string userName)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.Install.Where(item => ids.Contains(item.Id));
                entities.ForEach(item => item.IsDeleted = true);
                boolFlag = await _context.SaveChangesAsync() > 0;
                var iaEntities = _context.CKSIMInfo.Where(item => ids.Contains(item.InstallID));
                if (null != iaEntities && iaEntities.Count() > 0)
                {
                    iaEntities.ForEach(item => item.IsDeleted = true);
                    boolFlag = await _context.SaveChangesAsync() > 0;
                }

                var abnormalPools = await _context.AbnormalPool.Where(x => !x.IsClosed && ids.Contains(x.BizId)).ToListAsync();
                abnormalPools.ForEach(item =>
                {
                    item.IsClosed = true;
                    item.CloseReason = DateTime.Now + userName + "已手动删除安装数据";
                });

                transaction.Commit();
            }

            return boolFlag;
        }

        public PagedResult<InstallDto> SelectList(InstallFilters filters, IEnumerable<InstallDto> querySelect, List<InstallEntity> queryList)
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
            //querySelect = querySelect.Skip(skip).Take(filters.rows).ToList();
            return new PagedResult<InstallDto>
            {
                rows = querySelect.Skip(skip).Take(filters.rows).ToList(),
                records = querySelect.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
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

            //默认显示未结单数据
            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete != "是");

            if (filters.VehicleOwnerTel.IsNotBlank())
            {
                var InstallID = (from c in _context.CKSIMInfo where !c.IsDeleted && c.VehicleUserPhone.Contains(filters.VehicleOwnerTel) select c.InstallID).ToArray();
                if (InstallID == null || InstallID.Length == 0)
                {
                    query = query.Where(x => x.VehicleOwnerTel.Contains(filters.VehicleOwnerTel));
                }
                else
                {
                    query = query.Where(x => InstallID.Contains(x.Id));
                }
                
            }
            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.carNum.IsNotBlank())
            {
                var CKSIMInfo_InstallID = (from c in _context.CKSIMInfo where !c.IsDeleted && c.CarNum.Contains(filters.carNum) select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID.Contains(x.Id));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                var CKSIMInfo_InstallID1 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.EquipmentID.Contains(filters.equipmentID) select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID1.Contains(x.Id));

            }
            if (filters.FrameNumber.IsNotBlank())
            {
                var CKSIMInfo_InstallID2 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.FrameNumber.Contains(filters.FrameNumber) select c.InstallID).ToArray();

                query = query.Where(x => CKSIMInfo_InstallID2.Contains(x.Id));

            }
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
            if (filters.isdistributeLeaflets.IsNotBlank())
            {
                query = query.Where(x => x.IsdistributeLeaflets.Contains(filters.isdistributeLeaflets));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query = query.Where(x => x.xJAreaName == filters.xJAreaName);
            }
            if (filters.installArea.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.startInstallationTime != null)
            {
                query = query.Where(x => x.StartInstallationTime >= filters.startInstallationTime);
            }
            if (filters.startInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.startInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.StartInstallationTime <= aa);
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
            //是否查阅
            if (filters.YNConsult == "未阅")
            {
                query = query.Where(x => x.YNConsult == filters.YNConsult);
            }
            //数量是否异常
            if (filters.NumberYNAbnormal == "数量异常")
            {
                query = query.Where(x => x.NumberYNAbnormal == filters.NumberYNAbnormal);
            }
            //安装是否异常
            if (filters.InstallAbnormal.IsNotBlank())
            {
                query = query.Where(x => x.InstallAbnormal == filters.InstallAbnormal);
            }
            if (filters.isStock.IsNotBlank())
            {
                query = query.Where(x => x.IsStock == filters.isStock);
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallDto
            {
                Bussiness = x.Bussiness,
                CostomerName = x.CostomerName,
                ContactTel = x.ContactTel,
                VehicleOwnerTel = x.VehicleOwnerTel,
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
                JoinAccount = x.JoinAccount,
                JoinPlatform = x.JoinPlatform,
                SubjectionMotorcade = x.SubjectionMotorcade,
                FrameNumber = x.FrameNumber,
                PlanInstalledQuantity = x.PlanInstalledQuantity,
                StartInstallationTime = x.StartInstallationTime,
                StartInstallationTimestring = x.StartInstallationTime != null ? Convert.ToDateTime(x.StartInstallationTime).ToString("yyyy-MM-dd") : "",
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
                YnConsult = x.YNConsult,//是否已阅
                YnConsultText = x.YNConsult,//查阅显示
                YNUnlocking = x.YNUnlocking,//是否解锁
                NumberYNAbnormal = x.NumberYNAbnormal,//数量是否异常
                InstallAbnormal=x.InstallAbnormal//安装是否异常
            });

            return SelectList(filters, querySelect, queryList);
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        /// 系统首页-【安装】数据看板
        public async Task<PagedResult<InstallDto>> SearchAsyncKB(InstallFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallDto>(1, 0);

            var query = _context.Install.Where(item => !item.IsDeleted);

            #region---------过滤条件-----------
            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            //是否安排安装
            if (filters.isdistributeLeaflets.IsNotBlank())
            {
                query = query.Where(x => x.IsdistributeLeaflets.Contains(filters.isdistributeLeaflets) && x.YNTechnologyScene == true);
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query = query.Where(x => x.xJAreaName == filters.xJAreaName);
            }
            //是否查阅
            if (filters.YNConsult == "未阅")
            {
                query = query.Where(x => x.YNConsult == filters.YNConsult);
            }
            //数量是否异常
            if (filters.NumberYNAbnormal == "数量异常")
            {
                query = query.Where(x => x.NumberYNAbnormal == filters.NumberYNAbnormal);
            }

            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName == filters.costomerName);
            }

            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit == filters.costomerunit);
            }

            if (filters.costomerType.IsNotBlank())
            {
                var Type = await _context.Type.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType == Type.TypeName);
            }

            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness == filters.bussiness);
            }

            if (filters.installArea.IsNotBlank())
            {
                query = query.Where(x => x.InstallArea == filters.installArea);
            }

            if (filters.startInstallationTime != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.startInstallationTime.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.StartInstallationTime >= aa);
            }

            if (filters.startInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.startInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.StartInstallationTime <= aa);
            }

            if (filters.plannedInstallationTime != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.plannedInstallationTime.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.PlannedInstallationTime >= aa);
            }

            if (filters.plannedInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.plannedInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.PlannedInstallationTime <= aa);
            }

            #endregion

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new InstallDto
                {
                    Bussiness = x.Bussiness,
                    CostomerName = x.CostomerName,
                    ContactTel = x.ContactTel,
                    VehicleOwnerTel = x.VehicleOwnerTel,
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
                    JoinAccount = x.JoinAccount,
                    JoinPlatform = x.JoinPlatform,
                    SubjectionMotorcade = x.SubjectionMotorcade,
                    FrameNumber = x.FrameNumber,
                    PlanInstalledQuantity = x.PlanInstalledQuantity,
                    StartInstallationTime = x.StartInstallationTime,

                    StartInstallationTimestring = x.StartInstallationTime != null ? Convert.ToDateTime(x.StartInstallationTime).ToString("yyyy-MM-dd") : "",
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
                    YnConsult = x.YNConsult,//是否已阅
                    YnConsultText = x.YNConsult,//查阅显示
                    YNUnlocking = x.YNUnlocking,//是否解锁
                    NumberYNAbnormal = x.NumberYNAbnormal,//数量是否异常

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
                        VehicleOwnerTel = x.VehicleOwnerTel,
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
                        JoinAccount = x.JoinAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTime != null ? Convert.ToDateTime(x.StartInstallationTime).ToString("yyyy-MM-dd") : "",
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
                        YnConsult = x.YNConsult,//是否已阅
                        YnConsultText = x.YNConsult,//查阅显示
                        YNUnlocking = x.YNUnlocking,//是否解锁
                        NumberYNAbnormal = x.NumberYNAbnormal,//数量是否异常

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
                        VehicleOwnerTel = x.VehicleOwnerTel,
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
                        JoinAccount = x.JoinAccount,
                        JoinPlatform = x.JoinPlatform,
                        SubjectionMotorcade = x.SubjectionMotorcade,
                        FrameNumber = x.FrameNumber,
                        PlanInstalledQuantity = x.PlanInstalledQuantity,
                        StartInstallationTime = x.StartInstallationTime,
                        StartInstallationTimestring = x.StartInstallationTime != null ? Convert.ToDateTime(x.StartInstallationTime).ToString("yyyy-MM-dd") : "",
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
                        YnConsult = x.YNConsult,//是否已阅
                        YnConsultText = x.YNConsult,//查阅显示
                        YNUnlocking = x.YNUnlocking,//是否解锁
                        NumberYNAbnormal = x.NumberYNAbnormal,//数量是否异常

                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<List<CKSIMInfoDto>> FindcarAsync(string id)
        {
            var entity = await _context.Install.FirstOrDefaultAsync(u => u.Id == id);
            var query = _context.CKSIMInfo.Where(item => !item.IsDeleted && item.InstallID == entity.Id);
            CKSIMInfoDto dto = new CKSIMInfoDto();
            List<CKSIMInfoDto> list = new List<CKSIMInfoDto>();
            foreach (var cksimentity in query)
            {

                if (cksimentity.XTYNExamine == "未审核")
                {
                    dto.CarNum = cksimentity.CarNum;
                    dto.XTYNExamine = cksimentity.XTYNExamine;
                    list.Add(dto);
                    break;
                }


            }
            return list;
        }

        /// <summary>
        /// 补全车辆信息
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<int> CompletionCarInfo(CKSIMInfoUpdateDto dto)
        {
            int count = 0;
            using (var transaction = _context.Database.BeginTransaction())
            {
                dto.CarNum = dto.CarNum?.Trim();
                dto.EquipmentID = dto.EquipmentID?.Trim();

                var entity = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
                if (null != entity)
                {
                    entity.UsedCar = dto.UsedCar;
                    entity.CarNum = dto.CarNum;
                    entity.FrameNumber = dto.FrameNumber;
                    entity.SimNumber = dto.SimNumber;
                    entity.EquipmentID = dto.EquipmentID;
                    entity.CarInfoISComplete = dto.CarInfoISComplete;//车辆资料是否齐全
                    entity.ZLSFBQ = dto.ZLSFBQ;//货运资料是否齐全
                    entity.OwnerPhone = dto.OwnerPhone;//车主实名认证电话
                    entity.Enclosure = dto.Enclosure;//图片附件

                    //一辆车对应一条CKSIMInfo表数据，用CKSIMInfo表Id才能精准获取需要更新的基础资料数据
                    var basicInformationEntity = await _context.BasicInformation.FirstOrDefaultAsync(u => !u.IsDeleted && u.CKSIMInfoId == dto.Id);
                    if (null != basicInformationEntity)
                    {
                        if (basicInformationEntity.CarNum != dto.CarNum)
                        {
                            basicInformationEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将车牌号由" + basicInformationEntity.CarNum + "变更为" + dto.CarNum + "\n" + basicInformationEntity.Remarks;
                            basicInformationEntity.CarNum = dto.CarNum;
                            basicInformationEntity.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                        }
                        if (basicInformationEntity.FrameNumber != dto.FrameNumber)
                        {
                            basicInformationEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将车架号由" + basicInformationEntity.FrameNumber + "变更为" + dto.FrameNumber + "\n" + basicInformationEntity.Remarks;
                            basicInformationEntity.FrameNumber = dto.FrameNumber;
                        }
                        if (basicInformationEntity.SimID != dto.SimNumber)
                        {
                            basicInformationEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将Sim卡号由" + basicInformationEntity.SimID + "变更为" + dto.SimNumber + "\n" + basicInformationEntity.Remarks;
                            basicInformationEntity.SimID = dto.SimNumber;
                        }
                        if (basicInformationEntity.TerminalID != dto.EquipmentID)
                        {
                            basicInformationEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将车载号由" + basicInformationEntity.TerminalID + "变更为" + dto.EquipmentID + "\n" + basicInformationEntity.Remarks;
                            basicInformationEntity.TerminalID = dto.EquipmentID;
                        }

                        //更改基础资料时同步更新新装挂账的数据
                        var installAccountEntity = await _context.InstallAccount.FirstOrDefaultAsync(u => !u.IsDeleted && u.BasicInformationId == basicInformationEntity.Id);
                        if(installAccountEntity != null)
                        {
                            if (installAccountEntity.CarNum != dto.CarNum)
                            {
                                installAccountEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将车牌号由" + installAccountEntity.CarNum + "变更为" + dto.CarNum + "\n" + installAccountEntity.Remarks;
                                installAccountEntity.CarNum = dto.CarNum;
                                installAccountEntity.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                            }
                            if (installAccountEntity.TerminalID != dto.EquipmentID)
                            {
                                installAccountEntity.Remarks = " 【在" + DateTime.Now + "时刻，" + dto.Updater + "编辑了安装车辆管理补充信息，系统同步更新了数据，将车载号由" + installAccountEntity.TerminalID + "变更为" + dto.EquipmentID + "\n" + installAccountEntity.Remarks;
                                installAccountEntity.TerminalID = dto.EquipmentID;
                            }
                        }
                    }
                }

                count = await _context.SaveChangesAsync();
                transaction.Commit();
            }

            return count;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ExportExcel(InstallFilters filters)
        {
            var query = _context.Install.Where(item => !item.IsDeleted && item.Iscomplete != "是");

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.carNum.IsNotBlank())
            {
                var CKSIMInfo_InstallID = (from c in _context.CKSIMInfo where !c.IsDeleted && c.CarNum == filters.carNum select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID.Contains(x.Id));
            }
            if (filters.equipmentID.IsNotBlank())
            {
                var CKSIMInfo_InstallID1 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.EquipmentID == filters.equipmentID select c.InstallID).ToArray();
                query = query.Where(x => CKSIMInfo_InstallID1.Contains(x.Id));

            }
            if (filters.FrameNumber.IsNotBlank())
            {
                var CKSIMInfo_InstallID2 = (from c in _context.CKSIMInfo where !c.IsDeleted && c.FrameNumber == filters.FrameNumber select c.InstallID).ToArray();

                query = query.Where(x => CKSIMInfo_InstallID2.Contains(x.Id));

            }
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
            if (filters.isdistributeLeaflets.IsNotBlank())
            {
                query = query.Where(x => x.IsdistributeLeaflets.Contains(filters.isdistributeLeaflets));
            }
            if (filters.xJAreaName.IsNotBlank())
            {
                query = query.Where(x => x.xJAreaName == filters.xJAreaName);
            }
            if (filters.installArea.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.installArea);
                query = query.Where(x => x.InstallArea.Contains(type_areaName.AreaName));
            }
            if (filters.startInstallationTime != null)
            {
                query = query.Where(x => x.StartInstallationTime >= filters.startInstallationTime);
            }
            if (filters.startInstallationTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.startInstallationTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.StartInstallationTime <= aa);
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
            //是否查阅
            if (filters.YNConsult == "未阅")
            {
                query = query.Where(x => x.YNConsult == filters.YNConsult);
            }
            //数量是否异常
            if (filters.NumberYNAbnormal == "数量异常")
            {
                query = query.Where(x => x.NumberYNAbnormal == filters.NumberYNAbnormal);
            }
            //安装是否异常
            if (filters.InstallAbnormal.IsNotBlank())
            {
                query = query.Where(x => x.InstallAbnormal == filters.InstallAbnormal);
            }


            DataTable dt = new DataTable();
            dt.Columns.Add("查阅显示", typeof(string));
            dt.Columns.Add("数量是否异常", typeof(string));
            dt.Columns.Add("安装异常", typeof(string));
            dt.Columns.Add("备货情况", typeof(string));
            dt.Columns.Add("是否安排安装", typeof(string));
            dt.Columns.Add("下单业务员", typeof(string));
            dt.Columns.Add("客户单位", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("安装区域", typeof(string));
            dt.Columns.Add("预计安装时间", typeof(string));
            dt.Columns.Add("开始安装时间", typeof(string));
            dt.Columns.Add("计划安装数量", typeof(string));
            dt.Columns.Add("已安装数量", typeof(string));
            dt.Columns.Add("跟进历史情况", typeof(string));
            dt.Columns.Add("下单时间", typeof(string));

            foreach (InstallEntity ve in query)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["查阅显示"] = ve.YNConsult;
                dataRow["数量是否异常"] = ve.NumberYNAbnormal;
                dataRow["数量是否异常"] = ve.InstallAbnormal;
                dataRow["备货情况"] = ve.IsStock;
                dataRow["是否安排安装"] = ve.IsdistributeLeaflets;
                dataRow["下单业务员"] = ve.Bussiness;
                dataRow["客户单位"] = ve.Costomerunit;
                dataRow["客户类型"] = ve.CostomerType;
                dataRow["安装区域"] = ve.InstallArea;
                dataRow["预计安装时间"] = Convert.ToDateTime(ve.PlannedInstallationTime).ToString("yyyy-MM-dd hh:mm:ss");
                dataRow["开始安装时间"] = Convert.ToDateTime(ve.StartInstallationTime).ToString("yyyy-MM-dd hh:mm:ss");
                dataRow["计划安装数量"] = ve.PlanInstalledQuantity;
                dataRow["已安装数量"] = ve.InstalledQuantity;
                dataRow["跟进历史情况"] = ve.Historicalfollowup;
                dataRow["下单时间"] = ve.Ordertime;

                dt.Rows.Add(dataRow);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "安装数据.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "安装数据";//title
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
        /// 初始化安装异常状态
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public async Task<bool> InitInstallAbnormal(string id)
        {
            var entity_Install = _context.Install.FirstOrDefault(x => !x.IsDeleted && x.Id == id);
            //如果该安装单中不存在安装异常车辆，则将安装异常状态改为"否"
            if (null != entity_Install)
            {
                int count = _context.CKSIMInfo.Where(u => !u.IsDeleted && u.InstallID == entity_Install.Id && u.JFSFWCAZ == "异常").Count();
                if (count <= 0)
                {
                    entity_Install.InstallAbnormal = "否";
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 检查是否已存在终端ID的基础资料数据
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="equipmentID">终端ID</param>
        /// <returns></returns>
        public async Task<bool> CheckBasicInformation(string carNum, string equipmentID)
        {
            if (string.IsNullOrWhiteSpace(equipmentID) || equipmentID.Length < 12)
                return true;

            equipmentID = equipmentID?.Trim();

            var entity = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.TerminalID.Equals(equipmentID));
            if (null != entity)
            {
                return true;
            }

            return false;
        }
    }
}
