using AutoMapper;
using JC.Core.Data.Entity;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using log4net;
using JC.Core.Infrastructure.Utilities;
using System.Text.RegularExpressions;
using JC.Core.Data.Entity.Finance;
using JC.Core.Infrastructure.Enums;

namespace JC.Core.Services.AppServices
{
    public class BasicInformationService : IBasicInformationService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IDataCacheService _dataCacheService;
        private readonly ICommissionService _commissionService;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public BasicInformationService(MySQLContext context, IMapper mapper, IDataCacheService dataCacheService, ICommissionService commissionService)
        {
            _mapper = mapper;
            _context = context;
            _dataCacheService = dataCacheService;
            _commissionService = commissionService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="basicinformation">基础资料实体</param>
        /// <returns></returns>
        public async Task<string> AddAsync(BasicInformationAddDto basicinformation)
        {
            string id = string.Empty;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _mapper.Map<BasicInformationAddDto, BasicInformationEntity>(basicinformation);

                //数据来源：PC端
                entity.DataSource = DataSourceType.PC;

                if (entity.InstallationMode == "移装")//安装模式为移装不需要挂新装账
                {
                    entity.IsOnAccount = false;
                }

                _context.BasicInformation.Add(entity);
                id = entity.Id;
                if (!string.IsNullOrEmpty(id) && entity.IsOnAccount)
                {
                    InstallAccountAddDto installAccountAddDto = new()
                    {
                        Creator = entity.Creator,
                        BasicInformationId = entity.Id,
                        InstallId = entity.InstallId,
                        CostomerUnit = entity.CostomerUnit,
                        MotorCade = entity.MotorCade,
                        CarType = entity.CarType,
                        UseState = entity.UseState,
                        CarNum = entity.CarNum,
                        CarNum_query = entity.CarNum_query,
                        SelfMadeNumber = entity.SelfMadeNumber,
                        TerminalID = entity.TerminalID,
                        EquipmentName = entity.EquipmentName,
                        DepartmentId = entity.DepartmentId,
                        DepartmentName = entity.DepartmentName,
                        BusinessId = entity.BusinessId,
                        Business = entity.Business,
                        BelongingBusiness =entity.BelongingBusiness,
                        BelongingBusinessId =entity.BelongingBusinessId,
                        FirstSignerId = entity.FirstSignerId,
                        FirstSigner = entity.FirstSigner,
                        FirstSigningTime = entity.FirstSigningTime,
                        InstallDate = entity.InstallDate,
                        PaymentMode = entity.PaymentMode,
                        InstallFee = entity.InstallFee,
                        ServiceFee = entity.ServiceFee,
                        ReceivableAmount = entity.InstallFee,
                        NotReceivedAmount = entity.InstallFee,
                        Remarks = entity.Creator + "在添加基础资料时，不存在挂账单，系统自动挂账； " + entity.Remarks,
                    };
                    var installAccount = _mapper.Map<InstallAccountAddDto, InstallAccountEntity>(installAccountAddDto);
                    //数据来源：PC端
                    installAccount.DataSource = DataSourceType.PC;
                    _context.InstallAccount.Add(installAccount);
                }
                id = await _context.SaveChangesAsync() > 0 ? id : string.Empty;
                transaction.Commit();
            }
            return id;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(BasicInformationUpdateDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.BasicInformation.FirstOrDefault(u => u.Id == dto.Id);
                var installAccountEntity = _context.InstallAccount.FirstOrDefault(x =>!x.IsDeleted && x.BasicInformationId == entity.Id);
                var dtoCostomerUnit = dto.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");

                //变更内容
                var str = "";
                if (entity.CarNum != dto.CarNum)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原车牌：" + entity.CarNum + "|新车牌：" + dto.CarNum+ "】" + "\n";
                }
                if (entity.MotorCade != dto.MotorCade)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原车队：" + entity.MotorCade + "|新车队：" + dto.MotorCade + "】" + "\n";
                }
                if (entity.UseState != dto.UseState)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原使用状态：" + entity.UseState + "|新使用状态：" + dto.UseState + "】" + "\n";
                }
                if (entity.TerminalID != dto.TerminalID)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原车载号：" + entity.TerminalID + "|新车载号：" + dto.TerminalID + "】" + "\n";
                }
                if (entity.CostomerUnit != dtoCostomerUnit)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原客户名称：" + entity.CostomerUnit + "|新客户名称：" + dtoCostomerUnit + "】" + "\n";
                }
                if (entity.InstallationMode != dto.InstallationMode)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原安装模式：" + entity.InstallationMode + "|新安装模式：" + dto.InstallationMode + "】" + "\n";
                }
                str += entity.ModifiedContents;

                entity.InstallationMode = dto.InstallationMode;
                entity.CarType = dto.CarType;
                entity.CarNum = dto.CarNum;
                entity.CarNum_query = dto.CarNum_query;
                entity.SelfMadeNumber = dto.SelfMadeNumber;
                //去掉客户名称中的空格、回车、tab以及空行
                entity.CostomerUnit = dtoCostomerUnit;
                entity.SimID = dto.SimID;
                entity.TerminalID = dto.TerminalID;
                entity.MotorCade = dto.MotorCade;
                entity.UseState = dto.UseState;
                entity.UseStateDate = dto.UseStateDate;
                if (dto.RemarksExt.IsNotBlank())
                {
                    entity.Remarks = " 【" + DateTime.Now + "|" + dto.Updater + "操作了基础资料并备注" + dto.RemarksExt + "】" + "\n" + entity.Remarks;//备注
                }

                if (!dto.IsPlatFormHillock)//不是平台岗账号才对一下数据进行更新
                {
                    if (entity.BelongingBusiness != dto.BelongingBusiness)
                    {
                        str += " 【" + DateTime.Now + "|" + dto.Updater + "|原所属业务员：" + entity.BelongingBusiness + "|新所属业务员：" + dto.BelongingBusiness + "】" + "\n";
                    }
                    if (dto.NextTimePayDate != null && entity.NextTimePayDate != dto.NextTimePayDate)
                    {
                        str += " 【" + DateTime.Now + "|" + dto.Updater + "|原下次缴费时间：" + entity.NextTimePayDate + "|新下次缴费时间：" + dto.NextTimePayDate + "】" + "\n";
                    }
                    entity.InstallId = dto.InstallId;
                    entity.CKSIMInfoId = dto.CKSIMInfoId;
                    entity.SecondCarNum = dto.SecondCarNum;
                    entity.CostomerType = dto.CostomerType;
                    entity.FrameNumber = dto.FrameNumber;
                    entity.EquipmentName = dto.EquipmentName;
                    entity.InstallDate = dto.InstallDate;
                    entity.DepartmentId = dto.DepartmentId;
                    entity.DepartmentName = dto.DepartmentName;
                    entity.BusinessId = dto.BusinessId;
                    entity.Business = dto.Business;
                    entity.EntryBusinessId = dto.EntryBusinessId;
                    entity.EntryBusiness = dto.EntryBusiness;
                    entity.FirstSignerId = dto.FirstSignerId;
                    entity.FirstSigner = dto.FirstSigner;
                    entity.BelongingBusinessId = dto.BelongingBusinessId;
                    entity.BelongingBusiness = dto.BelongingBusiness;
                    entity.FirstSigningTime = dto.FirstSigningTime;
                    entity.PlatformType = dto.PlatformType;
                    entity.ServiceFee = dto.ServiceFee;
                    entity.ServiceFeeUnit = dto.ServiceFeeUnit;
                    entity.PaymentMode = dto.PaymentMode;
                    entity.InstallFee = dto.InstallFee;
                    entity.ThisTimePayDate = dto.ThisTimePayDate;
                    entity.NextTimePayDate = dto.NextTimePayDate;
                    entity.LastPayDate = dto.LastPayDate;
                    entity.ContactMode = dto.ContactMode;
                    entity.MarketFee = dto.MarketFee;
                    entity.IsOnAccount = dto.IsOnAccount;
                    entity.IsRead = dto.IsRead;
                    entity.CheckStatus = dto.CheckStatus;
                    entity.CreateDateTime = dto.CreateDateTime;
                    entity.Creator = dto.Creator;
                    entity.Updater = dto.Updater;
                    entity.UpdateTime = dto.UpdateTime;
                    entity.IsDeleted = dto.IsDeleted;
                }
                entity.ModifiedContents = str;

                //安装模式为移装时将新装账单的数据删除掉，不为移装时修改新装挂账数据，如果新装挂账数据不存在则新增一条
                if (entity.InstallationMode != "移装")
                {
                   
                    //更新内容同步到新装入账
                    if (null != installAccountEntity)
                    {
                        entity.IsOnAccount = true;
                        installAccountEntity.SelfMadeNumber = entity.SelfMadeNumber;
                        installAccountEntity.CostomerUnit = entity.CostomerUnit;
                        installAccountEntity.TerminalID = entity.TerminalID;
                        installAccountEntity.MotorCade = entity.MotorCade;
                        installAccountEntity.CarType = entity.CarType;
                        installAccountEntity.UseState = entity.UseState;

                        if (!dto.IsPlatFormHillock)//不是平台岗账号才对一下数据进行更新
                        {
                            installAccountEntity.InstallId = entity.InstallId;
                            installAccountEntity.EquipmentName = entity.EquipmentName;
                            installAccountEntity.InstallDate = entity.InstallDate;
                            installAccountEntity.DepartmentId = entity.DepartmentId;
                            installAccountEntity.DepartmentName = entity.DepartmentName;
                            installAccountEntity.BelongingBusinessId = entity.BelongingBusinessId;
                            installAccountEntity.BelongingBusiness = entity.BelongingBusiness;
                            installAccountEntity.BusinessId = entity.BusinessId;
                            installAccountEntity.Business = entity.Business;
                            installAccountEntity.EntryBusinessId = entity.EntryBusinessId;
                            installAccountEntity.EntryBusiness = entity.EntryBusiness;
                            installAccountEntity.FirstSignerId = entity.FirstSignerId;
                            installAccountEntity.FirstSigner = entity.FirstSigner;
                            installAccountEntity.FirstSigningTime = entity.FirstSigningTime;
                            installAccountEntity.ServiceFee = entity.ServiceFee;
                            installAccountEntity.PaymentMode = entity.PaymentMode;
                            installAccountEntity.InstallFee = entity.InstallFee;
                            installAccountEntity.MarketFee = entity.MarketFee;
                            installAccountEntity.CreateDateTime = entity.CreateDateTime;
                            installAccountEntity.Creator = entity.Creator;
                            installAccountEntity.Updater = entity.Updater;
                            installAccountEntity.UpdateTime = entity.UpdateTime;
                            installAccountEntity.IsDeleted = entity.IsDeleted;
                            installAccountEntity.CarNum = entity.CarNum;
                            installAccountEntity.CarNum_query = entity.CarNum_query;
                            installAccountEntity.NotReceivedAmount = entity.InstallFee - (installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount);
                            installAccountEntity.ReceivableAmount = entity.InstallFee;

                            if (installAccountEntity.NotReceivedAmount <= 0)
                            {
                                installAccountEntity.PaymentState = "已回款";
                            } 
                            else if (installAccountEntity.NotReceivedAmount < installAccountEntity.ReceivableAmount)
                            {
                                installAccountEntity.PaymentState = "部分回款";
                            }
                            else
                            {
                                installAccountEntity.PaymentState = "未回款";
                            }
                        }
                    }
                } 
                else
                {
                    //更新内容同步到新装入账
                    if (null != installAccountEntity)
                    {
                        installAccountEntity.Updater = entity.Updater;
                        installAccountEntity.UpdateTime = entity.UpdateTime;
                        installAccountEntity.IsDeleted = true;
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<BasicInformationEntity, BasicInformationDto>(entity);

            return dto;
        }

        /// <summary>
        /// 根据车牌号查询模型
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindByCarNumAsync(string carNum)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == carNum);
            var dto = _mapper.Map<BasicInformationEntity, BasicInformationDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                //单条或批量逻辑删除基础资料表数据
                var entities = await _context.BasicInformation.Where(item => ids.Contains(item.Id)).ToListAsync();
                entities.ForEach(item =>
                {
                    item.IsDeleted = true;
                    item.Updater = updater;
                    item.UpdateTime = DateTime.Now;
                });

                //单条或批量逻辑删除新装挂账、装挂回款和相应提成表数据
                var installAccountEntities = await _context.InstallAccount.Where(item => !item.IsDeleted && ids.Contains(item.BasicInformationId)).ToListAsync();
                var installAccountIdArray = installAccountEntities.Select(x => x.Id).ToArray();
                if (null != installAccountIdArray && !installAccountIdArray.Any(x => string.IsNullOrEmpty(x)))
                {
                    installAccountEntities.ForEach(item =>
                    {
                        item.IsDeleted = true;
                        item.Updater = updater;
                        item.UpdateTime = DateTime.Now;
                    });

                    await DelInstallPayment(updater, installAccountIdArray);

                    #region 使用回款表后，需要走的逻辑，测试没有问题后，需要删掉 await DelInstallPayment(updater, installAccountIdArray);
                    // var collectionEntities = await DelCollection(updater, "安装费", installAccountIdArray);

                    // await DelCommissionByCostTypeAndCollection("安装费", collectionEntities);
                    #endregion
                }

                await DelServiceFeeRecords(updater, ids);

                #region 使用回款表后，需要走的逻辑，测试没有问题后，需要删掉 await DelServiceFeeRecords(updater, ids);
                // var collectionList = await DelCollection(updater, "服务费", ids.ToArray());

                // await DelCommissionByCostTypeAndCollection("服务费", collectionList);
                #endregion

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 根据新装挂账Id数组逻辑删除新装回款表数据
        /// </summary>
        /// <param name="updater">更新人</param>
        /// <param name="installAccountIdArray">新装挂账Id数组</param>
        /// <returns></returns>
        private async Task DelInstallPayment(string updater, string[] installAccountIdArray)
        {
            var installPaymentEntities = await _context.InstallPayment.Where(item => !item.IsDeleted && installAccountIdArray.Contains(item.InstallAccountId)).ToListAsync();
            if (null != installPaymentEntities && installPaymentEntities.Count > 0)
            {
                foreach (var item in installPaymentEntities)
                {
                    item.Updater = updater;
                    item.IsDeleted = true;
                    item.UpdateTime = DateTime.Now;

                    #region 使用回款表后，这行代码需要删掉
                    await _commissionService.DelCommissionOnInstallPayment(item);
                    #endregion
                }
            }
        }

        /// <summary>
        /// 根据费用类型和新装挂账Id数组逻辑删除回款表数据
        /// </summary>
        /// <param name="updater">更新人</param>
        /// <param name="costType">费用类型</param>
        /// <param name="ids">费用类型为安装费的话，这里是新装挂账Id数组;费用类型为服务费的话，这里是基础资料Id数组</param>
        private async Task<List<CollectionEntity>> DelCollection(string updater, string costType, string[] ids)
        {
            List<CollectionEntity> collectionEntities = null;
            if (costType == "安装费")
                collectionEntities = await _context.Collection.Where(item => !item.IsDeleted && ids.Contains(item.InstallAccountId) && item.CostType == costType).ToListAsync();
            else if (costType == "服务费")
                collectionEntities = await _context.Collection.Where(item => !item.IsDeleted && ids.Contains(item.BasicInformationId) && item.CostType == costType).ToListAsync();
            
            if (null != collectionEntities && collectionEntities.Count > 0)
            {
                foreach (var item in collectionEntities)
                {
                    item.Updater = updater;
                    item.IsDeleted = true;
                    item.UpdateTime = DateTime.Now;
                }
            }

            return collectionEntities;
        }

        /// <summary>
        /// 根据费用类型和回款表删除提成数据
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="collectionEntities">回款表数据集</param>
        /// <returns></returns>
        private async Task DelCommissionByCostTypeAndCollection(string costType, List<CollectionEntity> collectionEntities)
        {
            if (null != collectionEntities && collectionEntities.Count > 0)
            {
                foreach (var collection in collectionEntities)
                {
                    await _commissionService.DelCommissionByCostTypeAndCollection(costType, collection);
                }
            }
        }

        /// <summary>
        /// 根据基础资料Id数组逻辑删除服务费收款记录表数据
        /// </summary>
        /// <param name="updater"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        private async Task DelServiceFeeRecords(string updater, IEnumerable<string> ids)
        {
            var serviceFeeRecordsEntities = await _context.ServiceFeeRecords.Where(item => !item.IsDeleted && ids.Contains(item.BasicInformationId)).ToListAsync();
            if (null != serviceFeeRecordsEntities && serviceFeeRecordsEntities.Count > 0)
            {
                foreach (var item in serviceFeeRecordsEntities)
                {
                    item.Updater = updater;
                    item.IsDeleted = true;
                    item.UpdateTime = DateTime.Now;

                    #region 使用回款表后，这行代码需要删掉
                    await _commissionService.DelCommissionOnServiceFeeRecords(item);
                    #endregion
                }
            }
        }

        /// <summary>
        /// 是否存在已挂账数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> IsHasAccountedAsync(IEnumerable<string> ids)
        {
            var query = _context.BasicInformation.Where(u => !u.IsDeleted && ids.Contains(u.Id) && u.IsOnAccount);
            return await query.AnyAsync();
        }

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<BasicInformationEntity>> BasicInformationList(IEnumerable<string> ids)
        {
            var query = _context.BasicInformation.Where(u => !u.IsDeleted && ids.Contains(u.Id));
            return await query.ToListAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public BasicInformationUpdateDto BatchEdit(IEnumerable<string> ids)
        {
            var entities = _context.BasicInformation.Where(item => ids.Contains(item.Id));
            var carNums = String.Join(",", entities.Select(b => b.CarNum).ToArray());
            BasicInformationUpdateDto dto = new BasicInformationUpdateDto
            {
                Ids = String.Join(",", ids),
                Remarks = "此次批量操作" + ids.Count() + "辆车;" + " 【" + carNums + "】",
            };
            return dto;
        }

        /// <summary>
        /// 补充车主联系电话
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="ownerPhone">联系电话</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddOwnersPhoneAsync(string[] ids, string ownerPhone, string userName)
        {
            var queryList = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            foreach(var item in queryList)
            {
                if (item.ContactMode != ownerPhone)
                {
                    var remarks = " 【" + DateTime.Now + "|" + userName + "|原联系方式：" + item.ContactMode + "|新联系方式：" + ownerPhone + "】" + "\n"; ;
                    item.ContactMode = ownerPhone;
                    item.Updater = userName;
                    item.UpdateTime = DateTime.Now;
                    item.Remarks = remarks + item.Remarks;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> BatchUpdateAsync(BasicInformationUpdateDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var BatchId = Guid.NewGuid().ToString("N");
                var entity = _context.BasicInformation.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id));
                var installAccountEntityList =await _context.InstallAccount.Where(x =>!x.IsDeleted && dto.Ids.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in entity)
                {
                    var installAccountEntity = installAccountEntityList.Where(x => x.BasicInformationId == item.Id).FirstOrDefault();

                    var oldCostomerUnit = item.CostomerUnit; //旧客户单位名称
                    var oldEquipmentName = item.EquipmentName; //旧设备名称
                    var oldDepartmentName = item.DepartmentName; //旧部门名称
                    var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                    var oldFirstSigner = item.FirstSigner; //旧第一签约人
                    var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                    var oldServiceFee = item.ServiceFee; //旧服务费
                    var oldServiceFeeUnit = item.ServiceFeeUnit; //旧服务费单位
                    var oldPaymentMode = item.PaymentMode; //旧缴费方式
                    var oldInstallFee = item.InstallFee; //旧安装费
                    var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                    var oldUseState = item.UseState; //旧使用状态
                    var oldCarType = item.CarType; //车类型【行业车或是个人车辆】
                    var oldBelongingBusiness = item.BelongingBusiness; //旧所属业务员
                    var oldCostomerType = item.CostomerType; //旧客户类型
                    var oldInstallationMode = item.InstallationMode; //旧安装模式
                    var oldMotorCade = item.MotorCade; //旧车队

                    var remarks = " 【本次批量操作号为：" + BatchId + "；在" + dto.UpdateTime + "时刻，" + dto.Updater + "更新了数据,";

                    if (dto.RemarksExt.IsNotBlank())
                    {
                        remarks += "并备注了：" + dto.RemarksExt + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.CostomerUnit))
                    {
                        if(installAccountEntity != null)
                        {
                            installAccountEntity.CostomerUnit = dto.CostomerUnit;
                        }
                        item.CostomerUnit = dto.CostomerUnit;
                        remarks += "客户单位名称：由" + oldCostomerUnit + "变更为" + item.CostomerUnit + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.EquipmentName))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.EquipmentName = dto.EquipmentName;
                        }
                        item.EquipmentName = dto.EquipmentName;
                        remarks += "设备名称：由" + oldEquipmentName + "变更为" + item.EquipmentName + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.DepartmentNameExt))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.DepartmentId = dto.DepartmentId;
                            installAccountEntity.DepartmentName = dto.DepartmentNameExt;
                        }
                        item.DepartmentId = dto.DepartmentId;
                        item.DepartmentName = dto.DepartmentNameExt;
                        remarks += "部门名称：由" + oldDepartmentName + "变更为" + item.DepartmentName + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.EntryBusinessExt))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.EntryBusinessId = dto.EntryBusinessId;
                            installAccountEntity.EntryBusiness = dto.EntryBusinessExt;
                        }
                        item.EntryBusinessId = dto.EntryBusinessId;
                        item.EntryBusiness = dto.EntryBusinessExt;
                        remarks += "入账业务员：由" + oldEntryBusiness + "变更为" + item.EntryBusiness + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.FirstSignerExt))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.FirstSignerId = dto.FirstSignerId;
                            installAccountEntity.FirstSigner = dto.FirstSignerExt;
                        }
                        item.FirstSignerId = dto.FirstSignerId;
                        item.FirstSigner = dto.FirstSignerExt;
                        remarks += "第一签约人：由" + oldFirstSigner + "变更为" + item.FirstSigner + "；";
                    }

                    if (null != dto.FirstSigningTime)
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.FirstSigningTime = dto.FirstSigningTime;
                        }
                        item.FirstSigningTime = dto.FirstSigningTime;
                        remarks += "第一签约时间：由" + oldFirstSigningTime + "变更为" + item.FirstSigningTime + "；";
                    }

                    if (null != dto.ServiceFee)
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.ServiceFee = dto.ServiceFee;
                        }
                        item.ServiceFee = dto.ServiceFee;
                        remarks += "服务费：由" + oldServiceFee + "变更为" + item.ServiceFee + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.ServiceFeeUnit))
                    {
                        item.ServiceFeeUnit = dto.ServiceFeeUnit;
                        remarks += "服务费单位：由" + oldServiceFeeUnit + "变更为" + item.ServiceFeeUnit + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.PaymentMode))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.PaymentMode = dto.PaymentMode;
                        }
                        item.PaymentMode = dto.PaymentMode;
                        remarks += "缴费方式：由" + oldPaymentMode + "变更为" + item.PaymentMode + "；";
                    }

                    if (null != dto.InstallFee)
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.InstallFee = dto.InstallFee;
                            installAccountEntity.NotReceivedAmount = dto.InstallFee - (installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount);
                            installAccountEntity.ReceivableAmount = dto.InstallFee;

                            if (installAccountEntity.NotReceivedAmount <= 0)
                            {
                                installAccountEntity.PaymentState = "已回款";
                            }
                            else if (installAccountEntity.NotReceivedAmount < installAccountEntity.ReceivableAmount)
                            {
                                installAccountEntity.PaymentState = "部分回款";
                            }
                            else
                            {
                                installAccountEntity.PaymentState = "未回款";
                            }
                        }
                        item.InstallFee = dto.InstallFee;
                        remarks += "安装费：由" + oldInstallFee + "变更为" + item.InstallFee + "；";
                    }

                    if (null != dto.NextTimePayDate)
                    {
                        item.NextTimePayDate = dto.NextTimePayDate;
                        remarks += "下次缴费时间：由" + oldNextTimePayDate + "变更为" + item.NextTimePayDate + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.UseStateName))
                    {
                        item.UseState = dto.UseStateName;
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.UseState = dto.UseStateName;
                        }

                        remarks += "使用状态：由" + oldUseState + "变更为" + item.UseState + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.CarType))
                    {
                        item.CarType = dto.CarType;
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.CarType = dto.CarType;
                        }

                        remarks += "车类型：由" + oldCarType + "变更为" + item.CarType + "；";
                    }
                    if (!string.IsNullOrEmpty(dto.CostomerType))
                    {
                        item.CostomerType = dto.CostomerType;
                        remarks += "客户类型：由" + oldCostomerType + "变更为" + item.CostomerType + "；";
                    }
                    if (!string.IsNullOrEmpty(dto.BelongingBusinessExt))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.BelongingBusinessId = dto.BelongingBusinessId;
                            installAccountEntity.BelongingBusiness = dto.BelongingBusinessExt;
                        }
                        item.BelongingBusinessId = dto.BelongingBusinessId;
                        item.BelongingBusiness = dto.BelongingBusinessExt;
                        remarks += "所属业务员：由" + oldBelongingBusiness + "变更为" + item.BelongingBusiness + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.InstallationMode))
                    {
                        remarks += "安装模式：由" + oldInstallationMode + "变更为" + item.InstallationMode + "；";

                        if (installAccountEntity != null && dto.InstallationMode == "移装") //安装模式为移装，删除挂账
                        {
                            installAccountEntity.IsDeleted = true;
                            item.IsOnAccount = false;
                            remarks += "安装模式更改为移装后同步删除挂账记录。";
                        }
                        item.InstallationMode = dto.InstallationMode;
                    }
                    if (!string.IsNullOrEmpty(dto.MotorCade))
                    {
                        if (installAccountEntity != null)
                        {
                            installAccountEntity.MotorCade = dto.MotorCade;
                        }
                        item.MotorCade = dto.MotorCade;

                        remarks += "隶属车队：由" + oldMotorCade + "变更为" + item.MotorCade + "；";
                    }

                    if (installAccountEntity != null)
                    {
                        installAccountEntity.Updater = dto.Updater;
                        installAccountEntity.UpdateTime = dto.UpdateTime;
                    }
                    item.Updater = dto.Updater;
                    item.UpdateTime = dto.UpdateTime;

                    remarks += "】";
                    item.Remarks += remarks;
                }
                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 根据客户单位名称获取上条数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="costomerUnit">客户单位名称</param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindLastByCostomerUnitAsync(string id, string costomerUnit)
        {
            var entity = await _context.BasicInformation.OrderByDescending(u => u.CreateDateTime).FirstOrDefaultAsync(u => !u.IsDeleted && u.Id != id && u.CostomerUnit == costomerUnit);
            var dto = _mapper.Map<BasicInformationEntity, BasicInformationDto>(entity);
            return dto;
        }

        /// <summary>
        /// 检测是否存在车载号
        /// </summary>
        /// <param name="basicinformationId">基础资料表ID，可以为空</param>
        /// <param name="terminalID">车载号</param>
        /// <returns></returns>
        public async Task<bool> ExistsTerminalIDAsync(string basicinformationId, string terminalID)
        {
            var query = _context.BasicInformation.Where(u => !u.IsDeleted && u.TerminalID == terminalID)
                .WhereIf(basicinformationId.IsNotBlank(), u => u.Id != basicinformationId);
            return await query.AnyAsync();
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> SearchAsync(BasicInformationFilters filters)
        {
            if (filters == null)
                return new PagedResult<BasicInformationDto>(1, 1);

            IQueryable<BasicInformationEntity> query = await QueryBasicinformation(filters, true);

            var currentDate = DateTime.Now;
            var querySelect = query.Select(x => new BasicInformationDto
            {
                InstallId = x.InstallId,
                CKSIMInfoId = x.CKSIMInfoId,
                InstallationMode = x.InstallationMode,
                CarNum = x.CarNum,
                SecondCarNum = x.SecondCarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                SimID = x.SimID,
                TerminalID = x.TerminalID,
                FrameNumber = x.FrameNumber,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                PlatformType = x.PlatformType,
                ServiceFee = x.ServiceFee,
                AccumulatedArrears =
                    x.NextTimePayDate != null &&
                    x.ServiceFee != null &&
                    x.NextTimePayDate.Value < currentDate
                    ? (
                        (currentDate.Year - x.NextTimePayDate.Value.Year) +
                        (x.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                    ) * x.ServiceFee.Value
                    : 0,
                ServiceFeeUnit = x.ServiceFeeUnit,
                PaymentMode = x.PaymentMode,
                InstallFee = x.InstallFee,
                ThisTimePayDate = x.ThisTimePayDate,
                NextTimePayDate = x.NextTimePayDate,
                LastPayDate = x.LastPayDate,
                UseState = x.UseState,
                UseStateDate = x.UseStateDate,
                ContactMode = x.ContactMode,
                MarketFee = x.MarketFee,
                IsOnAccount = x.IsOnAccount,
                IsRead = x.IsRead,
                Remarks = x.Remarks,
                ModifiedContents = x.ModifiedContents,
                CheckStatus = x.CheckStatus,
                CarType = x.CarType,
                BelongingBusinessId = x.BelongingBusinessId,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                ChargeStatus = x.ChargeStatus
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            List<BasicInformationDto> querySelectList = new(); //返回的集合
            int records = new(); //数据总数

            if (filters.DebtSituation.IsBlank() || filters.DebtSituation == "全部")
            {
                if (String.IsNullOrEmpty(filters.sidx))
                {
                    querySelect = querySelect.OrderByDescending(x => x.CreateDateTime);
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                    }
                    else
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                    }
                }

                var queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();

                querySelectList = queryList;
                records = querySelect.Count();
            }
            else
            {
                var queryList = await querySelect
                                .Where(x => x.NextTimePayDate < currentDate && x.UseState != "退网")
                                .ToListAsync();

                var queryBasicInformationIdArray = queryList.Select(x => x.Id).ToArray();

                // 获取不挂账且未回款的安装账户列表
                var queryInstallAccountList = await _context.InstallAccount
                    .Where(x => !x.IsDeleted
                        && queryBasicInformationIdArray.Contains(x.BasicInformationId)
                        && x.PaymentState != "已回款")
                    .Select(x => new { x.BasicInformationId, x.PaymentMode, x.InstallDate })
                    .ToListAsync();

                // 使用字典来加快查找速度
                var installAccountDict = queryInstallAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                List<BasicInformationDto> selectList = new();

                foreach (var item in queryList)
                {
                    DateTime? startDate = null;

                    // 如果有挂账安装费未回款
                    if (installAccountDict.ContainsKey(item.Id))
                    {
                        var acc = installAccountDict[item.Id]
                                  .OrderByDescending(x => x.InstallDate)
                                  .FirstOrDefault();

                        if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                        {
                            var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                            if (startDate == null || tmpStartDate > startDate.Value)
                            {
                                startDate = tmpStartDate;
                            }
                        }
                    }

                    // 如果 NextTimePayDate 也有值 → 和 startDate 比较取最大
                    if (item.NextTimePayDate.HasValue)
                    {
                        if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                        {
                            startDate = item.NextTimePayDate.Value;
                        }
                    }

                    if (startDate == null) continue;

                    if (startDate > currentDate) continue;

                    selectList.Add(item);
                }

                if (String.IsNullOrEmpty(filters.sidx))
                {
                    selectList = selectList.OrderByDescending(x => x.CreateDateTime).ToList();
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        selectList = selectList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                    }
                    else
                    {
                        selectList = selectList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                    }
                }
                querySelectList = selectList.Skip(skip).Take(filters.rows).ToList();
                records = selectList.Count;
            }

            var querIdList = querySelectList.Select(x => x.Id).ToList();
            var gpsRenewalProveList = await _context.GpsRenewalProve.Where(x =>!x.IsDeleted && querIdList.Contains(x.BasicInformationId) && !x.IsInvalidated).ToListAsync();
            foreach(var item in querySelectList)
            {
                var gpsRenewalProve = gpsRenewalProveList.Where(x => x.BasicInformationId == item.Id).OrderByDescending(x => x.ServeValidLastDate).FirstOrDefault();
                if(gpsRenewalProve != null)
                {
                    item.ServeValidLastDate = gpsRenewalProve.ServeValidLastDate;
                }
            }

            return new PagedResult<BasicInformationDto>
            {
                rows = querySelectList,
                records = records,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(BasicInformationFilters filters)
        {
            IQueryable<BasicInformationEntity> query = await QueryBasicinformation(filters);
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var queryList = await query
                .Where(x => x.NextTimePayDate < currentDate && x.UseState != "退网")
                .Select(x => new { x.ServiceFee, x.Id, x.NextTimePayDate })
                .ToListAsync();

            var queryBasicInformationIdArray = queryList.Select(x => x.Id).ToArray();

            // 查询安装账户
            var queryInstallAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted
                    && queryBasicInformationIdArray.Contains(x.BasicInformationId)
                    && x.PaymentState != "已回款")
                .Select(x => new { x.BasicInformationId, x.PaymentMode, x.InstallDate })
                .ToListAsync();

            // 字典结构：每个 BasicInformationId 对应的安装记录
            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            decimal serviceFee = 0;

            foreach (var item in queryList)
            {
                DateTime? startDate = null;

                // 如果有挂账安装费未回款
                if (installAccountDict.ContainsKey(item.Id))
                {
                    var acc = installAccountDict[item.Id]
                              .OrderByDescending(x => x.InstallDate)
                              .FirstOrDefault();

                    if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                    {
                        var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                        if (startDate == null || tmpStartDate > startDate.Value)
                        {
                            startDate = tmpStartDate;
                        }
                    }
                }

                // 如果 NextTimePayDate 也有值 → 和 startDate 比较取最大
                if (item.NextTimePayDate.HasValue)
                {
                    if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                    {
                        startDate = item.NextTimePayDate.Value;
                    }
                }

                if (startDate == null) continue;

                if (startDate > currentDate) continue;

                if (item.ServiceFee.HasValue)
                {
                    int years = currentDate.Year - startDate.Value.Year;

                    if (startDate.Value.Month <= currentDate.Month)
                        years++;

                    years = years <= 0 ? 1 : years;

                    serviceFee += item.ServiceFee.Value * years;
                }
            }

            return "服务费欠款(不包含安装费挂账)合计：" + String.Format("{0:N2}", serviceFee) + "元；";
        }



        /// <summary>
        /// 返回个人车辆数据集合
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetPersonalCarDataListAsync(BasicInformationFilters filters)
        {
            if (filters == null)
                return new PagedResult<BasicInformationDto>(1, 1);

            filters.CarType = "个人车辆";

            var query = await QueryBasicinformation(filters, true);

            var queryList = await query.ToListAsync();


            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            else
            {
                queryList = queryList.OrderByDescending(x => x.CreateDateTime).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var querySelect = queryList.Select(x => new BasicInformationDto
            {
                Id = x.Id,
                InstallId = x.InstallId,
                InstallationMode = x.InstallationMode,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                TerminalID = x.TerminalID,
                ServiceFee = x.ServiceFee,
                InstallFee = x.InstallFee,
                Business = x.Business,
                NextTimePayDate = x.NextTimePayDate,
                UseState = x.UseState,
                BelongingBusiness = x.BelongingBusiness,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<BasicInformationDto>
            {
                rows = querySelect,
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 分页搜索异常数据
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<AbnormalPaymentDto>> SearchAbnormalAsync(AbnormalFilters filters)
        {
            if (filters == null)
                return new PagedResult<AbnormalPaymentDto>(1, 1);

            var installAccount = _context.InstallAccount.Where(item => !item.IsDeleted && item.ReceivableAmount != item.ReceivedAmount); //挂账异常数据（应收不等于已收） 
            #region 使用回款表后，需要删掉的
            var installPayment = _context.InstallPayment.Where(item => !item.IsDeleted && item.PreferentialAmount > 0); //新装回款异常数据（有优惠金额）
            var serviceFeeRecords = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && (item.IsAbnormal || item.PreferentialAmount > 0 || item.PreferentialMonths > 0 || (item.ReceivableAmount != item.EntryAmount))); //服务费收款异常数据（手动修改下次缴费时间时为“服务时间异常”或是有优惠金额、月数或是应收不等于入账）
            #endregion
            #region 使用回款表后，需要走的逻辑
            // var collection = _context.Collection.Where(item => !item.IsDeleted && ((item.CostType == "安装费" && item.PreferentialAmount > 0) || (item.CostType == "服务费" && (item.IsAbnormal || item.PreferentialAmount > 0 || item.PreferentialMonths > 0 || (item.ReceivableAmount != item.EntryAmount)))));
            #endregion
            var commission = _context.Commission.Where(item => !item.IsDeleted && item.IsAbnormal);

            if (filters.CarNum.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.CarNum == filters.CarNum);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.CarNum == filters.CarNum);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.CarNum == filters.CarNum);
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => x.CarNum == filters.CarNum);
                #endregion
                commission = commission.Where(x => x.CarNum == filters.CarNum);
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.CarNumArray.Contains(x.CarNum));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #endregion
                commission = commission.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #endregion
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.DepartmentId == filters.DepartmentId);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.DepartmentId == filters.DepartmentId);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.DepartmentId == filters.DepartmentId);
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => x.DepartmentId == filters.DepartmentId);
                #endregion
                commission = commission.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.BusinessId == filters.BusinessId);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.BusinessId == filters.BusinessId);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.BusinessId == filters.BusinessId);
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => x.BusinessId == filters.BusinessId);
                #endregion
                commission = commission.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #endregion
                #region 使用回款表后，需要走的逻辑
                // collection = collection.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #endregion
                commission = commission.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            var installAccountList = await installAccount.ToListAsync();
            #region 使用回款表后，需要删掉的
            var installPaymentList = await installPayment.ToListAsync();
            var serviceFeeRecordsList = await serviceFeeRecords.ToListAsync();
            #endregion
            #region 使用回款表后，需要走的逻辑
            // var collectionList = await collection.ToListAsync();
            #endregion
            var commissionList = await commission.ToListAsync();

            var _installAccount = installAccountList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "金额异常",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = null,
                EntryAmount = x.ReceivedAmount,
                ReceivableAmount = x.ReceivableAmount,
                PreferentialAmount = x.ReceivableAmount - x.ReceivedAmount - x.NotReceivedAmount,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = false
            });

            #region 使用回款表后，需要删掉的
            var _installPayment = installPaymentList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "申请优惠",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.InstallFee,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });

            var _serviceFeeRecords = serviceFeeRecordsList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = ServiceFeeRecordsAbnormal(x.IsAbnormal, x.PreferentialAmount, x.PreferentialMonths, x.ReceivableAmount, x.EntryAmount),
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.ReceivableAmount,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var _collection = collectionList.Select(x => new AbnormalPaymentDto()
            //{
            //    Id = x.Id,
            //    CostType = x.CostType,
            //    AbnormalType = CollectionAbnormal(x.CostType, x.IsAbnormal, x.PreferentialAmount, x.PreferentialMonths, x.ReceivableAmount, x.EntryAmount),
            //    DepartmentName = x.DepartmentName,
            //    Business = x.Business,
            //    FirstSigner = x.FirstSigner,
            //    CarNum = x.CarNum,
            //    CostomerUnit = x.CostomerUnit,
            //    MotorCade = x.MotorCade,
            //    EquipmentName = x.EquipmentName,
            //    InstallDate = x.InstallDate,
            //    EntryDate = x.EntryDate,
            //    EntryAmount = x.EntryAmount,
            //    ReceivableAmount = x.CostType == "安装费" ? x.InstallFee : x.ReceivableAmount,
            //    PreferentialAmount = x.PreferentialAmount,
            //    PreferentialMonths = x.PreferentialMonths,
            //    Remarks = x.Remarks,
            //    IsAbnormal = x.IsAbnormal
            //});
            #endregion

            var _commission = commissionList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "提成异常",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = "",
                EquipmentName = "",
                InstallDate = x.InstallDate,
                EntryDate = x.CollectionDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.EntryAmount,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });

            IEnumerable<AbnormalPaymentDto> query = null;

            if (filters.AbnormalType.IsNotBlank())
            {
                if (filters.AbnormalType == "金额异常")
                {
                    #region 使用回款表后，需要删掉的
                    _serviceFeeRecords = _serviceFeeRecords.Where(item => item.ReceivableAmount != item.EntryAmount);
                    query = _installAccount.Concat(_serviceFeeRecords);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    // _collection = _collection.Where(item => item.CostType == "服务费" && item.ReceivableAmount != item.EntryAmount);
                    // query = _installAccount.Concat(_collection);
                    #endregion
                }
                else if (filters.AbnormalType == "申请优惠")
                {
                    #region 使用回款表后，需要删掉的
                    _serviceFeeRecords = _serviceFeeRecords.Where(item => item.PreferentialAmount > 0 || item.PreferentialMonths > 0);
                    query = _installPayment.Concat(_serviceFeeRecords);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    // query = _collection.Where(item => item.CostType == "安装费" || (item.CostType == "服务费" && (item.PreferentialAmount > 0 || item.PreferentialMonths > 0)));
                    #endregion
                }
                else if (filters.AbnormalType == "服务时间异常")
                {
                    #region 使用回款表后，需要删掉的
                    query = _serviceFeeRecords.Where(item => item.IsAbnormal);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    // query = _collection.Where(item => item.CostType == "服务费" && item.IsAbnormal);
                    #endregion
                }
                else if (filters.AbnormalType == "提成异常")
                {
                    query = _commission;
                }
            }
            else
            {
                #region 使用回款表后，需要删掉的
                query = _installAccount.Concat(_installPayment);
                query = query.Concat(_serviceFeeRecords);
                #endregion
                #region 使用回款表后，需要走的逻辑
                // query = _installAccount.Concat(_collection);
                #endregion
                query = query.Concat(_commission);
            }

            var skip = 0;
            var queryList = query;
            skip = Math.Max((filters.page - 1) * filters.rows, 0);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = query.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    queryList = query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }

            queryList = query.Select(x => new AbnormalPaymentDto
            {
                Id = x.Id,
                AbnormalType = x.AbnormalType,
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.ReceivableAmount,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                Remarks = x.Remarks
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<AbnormalPaymentDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 计算服务费回款异常数据
        /// </summary>
        /// <param name="isAbnormal">服务时间异常</param>
        /// <param name="preferentialAmount">优惠金额</param>
        /// <param name="preferentialMonths">优惠月数</param>
        /// <param name="receivableAmount">应收金额</param>
        /// <param name="entryAmount">入账金额</param>
        /// <returns></returns>
        private static string ServiceFeeRecordsAbnormal(bool isAbnormal,decimal? preferentialAmount, decimal? preferentialMonths, decimal? receivableAmount, decimal? entryAmount)
        {
            if (isAbnormal)
                return "服务时间异常";
            if (preferentialAmount>0 || preferentialMonths>0)
                return "申请优惠";
            if (receivableAmount != entryAmount)
                return "金额异常";

            return "";
        }

        /// <summary>
        /// 获取回款表异常名称
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="isAbnormal">服务时间异常</param>
        /// <param name="preferentialAmount">优惠金额</param>
        /// <param name="preferentialMonths">优惠月数</param>
        /// <param name="receivableAmount">应收金额</param>
        /// <param name="entryAmount">入账金额</param>
        /// <returns></returns>
        private static string CollectionAbnormal(string costType, bool isAbnormal, decimal? preferentialAmount, decimal? preferentialMonths, decimal? receivableAmount, decimal? entryAmount)
        {
            if (costType == "安装费")
                return "申请优惠";
            else
            {
                if (isAbnormal)
                    return "服务时间异常";
                if (preferentialAmount > 0 || preferentialMonths > 0)
                    return "申请优惠";
                if (receivableAmount != entryAmount)
                    return "金额异常";
            }

            return "";
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<string> ImportExcel(BasicInformationFilters filters)
        {
            try
            {
                IQueryable<BasicInformationEntity> query = await QueryBasicinformation(filters);

                List<BasicInformationEntity> queryData = new();

                if (filters.DebtSituation.IsNotBlank() && filters.DebtSituation != "全部")
                {

                    var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

                    var queryList = await query.Where(x => x.NextTimePayDate < currentDate && x.UseState != "退网").ToListAsync();
                    // 获取基础信息的ID数组
                    var queryBasicInformationIdArray = queryList.Select(x => x.Id).ToArray();

                    // 获取不挂账且未回款的安装账户列表
                    var queryInstallAccountList = await _context.InstallAccount
                        .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                        .ToListAsync();

                    // 使用字典来加快查找速度
                    var installAccountDict = queryInstallAccountList
                        .GroupBy(x => x.BasicInformationId)
                        .ToDictionary(g => g.Key, g => g.ToList());

                    foreach (var item in queryList)
                    {
                        if (!installAccountDict.ContainsKey(item.Id))
                        {
                            queryData.Add(item);
                        }
                    }
                }
                else
                {
                    queryData = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();
                }

                if (queryData.Count > 0)
                {

                    //添加Excel列头
                    DataTable dt = new();
                    dt.Columns.Add("数据来源", typeof(string));
                    dt.Columns.Add("是否挂账", typeof(string));
                    dt.Columns.Add("车类型", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("第二车牌号", typeof(string));
                    dt.Columns.Add("自编号", typeof(string));
                    dt.Columns.Add("客户单位名称", typeof(string));
                    dt.Columns.Add("客户类型", typeof(string));
                    dt.Columns.Add("SIM卡号", typeof(string));
                    dt.Columns.Add("车载号", typeof(string));
                    dt.Columns.Add("车架号", typeof(string));
                    dt.Columns.Add("隶属车队", typeof(string));
                    dt.Columns.Add("设备名称", typeof(string));
                    dt.Columns.Add("安装日期", typeof(string));
                    dt.Columns.Add("部门", typeof(string));
                    dt.Columns.Add("安装业务员", typeof(string));
                    dt.Columns.Add("入账业务员", typeof(string));
                    dt.Columns.Add("所属业务员", typeof(string));
                    dt.Columns.Add("第一签约人", typeof(string));
                    dt.Columns.Add("第一签约时间", typeof(string));
                    dt.Columns.Add("平台名称", typeof(string));
                    dt.Columns.Add("服务费", typeof(string));
                    dt.Columns.Add("累计欠款", typeof(string));
                    dt.Columns.Add("服务费单位", typeof(string));
                    dt.Columns.Add("缴费方式", typeof(string));
                    dt.Columns.Add("安装费", typeof(string));
                    dt.Columns.Add("上次缴费时间", typeof(string));
                    dt.Columns.Add("下次缴费时间", typeof(string));
                    dt.Columns.Add("最后入账时间", typeof(string));
                    dt.Columns.Add("使用状态", typeof(string));
                    dt.Columns.Add("退网/暂停时间", typeof(string));
                    dt.Columns.Add("车主联系方式", typeof(string));
                    dt.Columns.Add("市场费", typeof(string));
                    dt.Columns.Add("变更内容", typeof(string));
                    dt.Columns.Add("备注", typeof(string));

                    var currentDate = DateTime.Now;

                    foreach (BasicInformationEntity ve in queryData)
                    {
                        var AccumulatedArrears =
                            ve.NextTimePayDate != null &&
                            ve.ServiceFee != null &&
                            ve.NextTimePayDate.Value < currentDate
                            ? (
                                (currentDate.Year - ve.NextTimePayDate.Value.Year) +
                                (ve.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                            ) * ve.ServiceFee.Value
                            : 0;

                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["数据来源"] = ve.InstallId.IsBlank() == true ? "手动录入" : "新装结单";
                        row["是否挂账"] = ve.IsOnAccount == true ? "已挂账" : "未挂账";
                        row["车类型"] = ve.CarType;
                        row["车牌号"] = ve.CarNum;
                        row["第二车牌号"] = ve.SecondCarNum;
                        row["自编号"] = ve.SelfMadeNumber;
                        row["客户单位名称"] = ve.CostomerUnit;
                        row["客户类型"] = ve.CostomerType;
                        row["SIM卡号"] = ve.SimID;
                        row["车载号"] = ve.TerminalID;
                        row["车架号"] = ve.FrameNumber;
                        row["隶属车队"] = ve.MotorCade;
                        row["设备名称"] = ve.EquipmentName;
                        row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                        row["部门"] = ve.DepartmentName;
                        row["安装业务员"] = ve.Business;
                        row["入账业务员"] = ve.EntryBusiness;
                        row["所属业务员"] = ve.BelongingBusiness;
                        row["第一签约人"] = ve.FirstSigner;
                        row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                        row["平台名称"] = ve.PlatformType;
                        row["服务费"] = ve.ServiceFee;
                        row["累计欠款"] = AccumulatedArrears;
                        row["服务费单位"] = ve.ServiceFeeUnit;
                        row["缴费方式"] = ve.PaymentMode;
                        row["安装费"] = ve.InstallFee;
                        row["上次缴费时间"] = ve.ThisTimePayDate == null ? "" : Convert.ToDateTime(ve.ThisTimePayDate).ToString("yyyy-MM-dd");
                        row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                        row["最后入账时间"] = ve.LastPayDate == null ? "" : Convert.ToDateTime(ve.LastPayDate).ToString("yyyy-MM-dd");
                        row["使用状态"] = ve.UseState;
                        row["退网/暂停时间"] = ve.UseStateDate == null ? "" : Convert.ToDateTime(ve.UseStateDate).ToString("yyyy-MM-dd");
                        row["车主联系方式"] = ve.ContactMode;
                        row["市场费"] = ve.MarketFee;
                        row["变更内容"] = ve.ModifiedContents;
                        row["备注"] = ve.Remarks;

                        dt.Rows.Add(row);
                    }
                    var fileName = "财务基础资料";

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

                    if (flag)
                    {
                        return "导出成功" + getpath;
                    }
                    else
                    {
                        return "导出失败";
                    }
                }
                else
                {
                    return "要导的数据为空";
                }

            }
            catch (Exception ex)
            {
                log.Error("【财务基础资料导出】" + ex.ToString());
                return "导出失败" + ex.ToString();
            }
        }

        /// <summary>
        /// 导出excel-服务费入账
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel_FWFRZ(BasicInformationFilters filters)
        {
            IQueryable<BasicInformationEntity> query = await QueryBasicinformation(filters);

            var queryData = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("是否挂账", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("第二车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("客户单位名称", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("SIM卡号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("车架号", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("部门", typeof(string));
            dt.Columns.Add("安装业务员", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("平台名称", typeof(string));
            dt.Columns.Add("服务费", typeof(string));
            dt.Columns.Add("服务费单位", typeof(string));
            dt.Columns.Add("缴费方式", typeof(string));
            dt.Columns.Add("安装费", typeof(string));
            dt.Columns.Add("上次缴费时间", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("最后入账时间", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));
            dt.Columns.Add("退网/暂停时间", typeof(string));
            dt.Columns.Add("车主联系方式", typeof(string));
            dt.Columns.Add("市场费", typeof(string));

            foreach (BasicInformationEntity ve in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["是否挂账"] = ve.IsOnAccount == true ? "已挂账" : "未挂账";
                row["车牌号"] = ve.CarNum;
                row["第二车牌号"] = ve.SecondCarNum;
                row["自编号"] = ve.SelfMadeNumber;
                row["客户单位名称"] = ve.CostomerUnit;
                row["客户类型"] = ve.CostomerType;
                row["SIM卡号"] = ve.SimID;
                row["车载号"] = ve.TerminalID;
                row["车架号"] = ve.FrameNumber;
                row["隶属车队"] = ve.MotorCade;
                row["设备名称"] = ve.EquipmentName;
                row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                row["部门"] = ve.DepartmentName;
                row["安装业务员"] = ve.Business;
                row["入账业务员"] = ve.EntryBusiness;
                row["第一签约人"] = ve.FirstSigner;
                row["第一签约时间"] = ve.CreateDateTime.ToString("yyyy-MM-dd");
                row["平台名称"] = ve.PlatformType;
                row["服务费"] = ve.ServiceFee;
                row["服务费单位"] = ve.ServiceFeeUnit;
                row["缴费方式"] = ve.PaymentMode;
                row["安装费"] = ve.InstallFee;
                row["上次缴费时间"] = ve.ThisTimePayDate == null ? "" : Convert.ToDateTime(ve.ThisTimePayDate).ToString("yyyy-MM-dd");
                row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                row["最后入账时间"] = ve.LastPayDate == null ? "" : Convert.ToDateTime(ve.LastPayDate).ToString("yyyy-MM-dd");
                row["使用状态"] = ve.UseState;
                row["退网/暂停时间"] = ve.UseStateDate == null ? "" : Convert.ToDateTime(ve.UseStateDate).ToString("yyyy-MM-dd");
                row["车主联系方式"] = ve.ContactMode;
                row["市场费"] = ve.MarketFee;

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务服务费入账资料.xls";
            //引用样式
            ExcelHelper eh = new(path);
            var sheetname = "财务服务费入账资料";//title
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
        /// 导出excel-异常数据
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel_Abnormal(AbnormalFilters filters)
        {
            var installAccount = _context.InstallAccount.Where(item => !item.IsDeleted && item.ReceivableAmount != item.ReceivedAmount); //挂账异常数据（应收不等于已收） 
            #region 使用回款表后，需要删掉的
            var installPayment = _context.InstallPayment.Where(item => !item.IsDeleted && item.PreferentialAmount > 0); //新装回款异常数据（有优惠金额）
            var serviceFeeRecords = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && (item.IsAbnormal || item.PreferentialAmount > 0 || item.PreferentialMonths > 0 || (item.ReceivableAmount != item.EntryAmount))); //服务费收款异常数据（手动修改下次缴费时间时为“服务时间异常”或是有优惠金额、月数或是应收不等于入账）
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var collection = _context.Collection.Where(item => !item.IsDeleted && ((item.CostType == "安装费" && item.PreferentialAmount > 0) || (item.CostType == "服务费" && (item.IsAbnormal || item.PreferentialAmount > 0 || item.PreferentialMonths > 0 || (item.ReceivableAmount != item.EntryAmount)))));
            #endregion
            var commission = _context.Commission.Where(item => !item.IsDeleted && item.IsAbnormal);

            if (filters.CarNum.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.CarNum == filters.CarNum);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.CarNum == filters.CarNum);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.CarNum == filters.CarNum);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => x.CarNum == filters.CarNum);
                #endregion
                commission = commission.Where(x => x.CarNum == filters.CarNum);
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.CarNumArray.Contains(x.CarNum));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => filters.CarNumArray.Contains(x.CarNum));
                #endregion
                commission = commission.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => filters.TerminalIDArray.Contains(x.TerminalID));
                #endregion
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.DepartmentId == filters.DepartmentId);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.DepartmentId == filters.DepartmentId);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.DepartmentId == filters.DepartmentId);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => x.DepartmentId == filters.DepartmentId);
                #endregion
                commission = commission.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                installAccount = installAccount.Where(x => x.BusinessId == filters.BusinessId);
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => x.BusinessId == filters.BusinessId);
                serviceFeeRecords = serviceFeeRecords.Where(x => x.BusinessId == filters.BusinessId);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => x.BusinessId == filters.BusinessId);
                #endregion
                commission = commission.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                installAccount = installAccount.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #region 使用回款表后，需要删掉的
                installPayment = installPayment.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                serviceFeeRecords = serviceFeeRecords.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #endregion
                #region 使用回款表后，需要走的逻辑
                //collection = collection.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
                #endregion
                commission = commission.Where(x => filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }

            var installAccountList = await installAccount.ToListAsync();
            #region 使用回款表后，需要删掉的
            var installPaymentList = await installPayment.ToListAsync();
            var serviceFeeRecordsList = await serviceFeeRecords.ToListAsync();
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var collectionList = await collection.ToListAsync();
            #endregion
            var commissionList = await commission.ToListAsync();

            var _installAccount = installAccountList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "金额异常",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = null,
                EntryAmount = x.ReceivedAmount,
                ReceivableAmount = x.ReceivableAmount,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = false
            });
            #region 使用回款表后，需要删掉的
            var _installPayment = installPaymentList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "申请优惠",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.InstallFee,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });

            var _serviceFeeRecords = serviceFeeRecordsList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = ServiceFeeRecordsAbnormal(x.IsAbnormal, x.PreferentialAmount, x.PreferentialMonths, x.ReceivableAmount, x.EntryAmount),
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.ReceivableAmount,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var _collection = collectionList.Select(x => new AbnormalPaymentDto()
            //{
            //    Id = x.Id,
            //    CostType = x.CostType,
            //    AbnormalType = CollectionAbnormal(x.CostType, x.IsAbnormal, x.PreferentialAmount, x.PreferentialMonths, x.ReceivableAmount, x.EntryAmount),
            //    DepartmentName = x.DepartmentName,
            //    Business = x.Business,
            //    FirstSigner = x.FirstSigner,
            //    CarNum = x.CarNum,
            //    CostomerUnit = x.CostomerUnit,
            //    MotorCade = x.MotorCade,
            //    EquipmentName = x.EquipmentName,
            //    InstallDate = x.InstallDate,
            //    EntryDate = x.EntryDate,
            //    EntryAmount = x.EntryAmount,
            //    ReceivableAmount = x.CostType == "安装费" ? x.InstallFee : x.ReceivableAmount,
            //    PreferentialAmount = x.PreferentialAmount,
            //    PreferentialMonths = x.PreferentialMonths,
            //    Remarks = x.Remarks,
            //    IsAbnormal = x.IsAbnormal
            //});
            #endregion

            var _commission = commissionList.Select(x => new AbnormalPaymentDto()
            {
                Id = x.Id,
                AbnormalType = "提成异常",
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                FirstSigner = x.FirstSigner,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                MotorCade = "",
                EquipmentName = "",
                InstallDate = x.InstallDate,
                EntryDate = x.CollectionDate,
                EntryAmount = x.EntryAmount,
                ReceivableAmount = x.EntryAmount,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                Remarks = x.Remarks,
                IsAbnormal = x.IsAbnormal
            });

            IEnumerable<AbnormalPaymentDto> query = null;

            if (filters.AbnormalType.IsNotBlank())
            {
                if (filters.AbnormalType == "金额异常")
                {
                    #region 使用回款表后，需要删掉的
                    _serviceFeeRecords = _serviceFeeRecords.Where(item => item.ReceivableAmount != item.EntryAmount);
                    query = _installAccount.Concat(_serviceFeeRecords);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //_collection = _collection.Where(item => item.CostType == "服务费" && item.ReceivableAmount != item.EntryAmount);
                    //query = _installAccount.Concat(_collection);
                    #endregion
                }
                else if (filters.AbnormalType == "申请优惠")
                {
                    #region 使用回款表后，需要删掉的
                    _serviceFeeRecords = _serviceFeeRecords.Where(item => item.PreferentialAmount > 0 || item.PreferentialMonths > 0);
                    query = _installPayment.Concat(_serviceFeeRecords);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //query = _collection.Where(item => item.CostType == "安装费" || (item.CostType == "服务费" && (item.PreferentialAmount > 0 || item.PreferentialMonths > 0)));
                    #endregion
                }
                else if (filters.AbnormalType == "服务时间异常")
                {
                    #region 使用回款表后，需要删掉的
                    query = _serviceFeeRecords.Where(item => item.IsAbnormal);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //query = _collection.Where(item => item.CostType == "服务费" && item.IsAbnormal);
                    #endregion
                }
                else if (filters.AbnormalType == "提成异常")
                {
                    query = _commission;
                }
            }
            else
            {
                #region 使用回款表后，需要删掉的
                query = _installAccount.Concat(_installPayment);
                query = query.Concat(_serviceFeeRecords);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //query = _installAccount.Concat(_collection);
                #endregion
                query = query.Concat(_commission);
            }

            //添加Excel列头
            DataTable dt = new DataTable();

            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("客户单位名称", typeof(string));
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("部门", typeof(string));
            dt.Columns.Add("业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("应收金额", typeof(string));
            dt.Columns.Add("入账金额", typeof(string));
            dt.Columns.Add("入账时间", typeof(string));
            dt.Columns.Add("优惠金额", typeof(string));
            dt.Columns.Add("优惠月数", typeof(string));
            dt.Columns.Add("备注", typeof(string));


            foreach (AbnormalPaymentDto ve in query)
            {
                DataRow row = dt.NewRow();
                row["车牌号"] = ve.CarNum;
                row["客户单位名称"] = ve.CostomerUnit;
                row["异常类型"] = ve.AbnormalType;
                row["部门"] = ve.DepartmentName;
                row["业务员"] = ve.Business;
                row["第一签约人"] = ve.FirstSigner;
                row["应收金额"] = ve.ReceivableAmount;
                row["入账金额"] = ve.EntryAmount;
                row["入账时间"] = ve.EntryDate == null ? "" : Convert.ToDateTime(ve.EntryDate).ToString("yyyy-MM-dd");
                row["优惠金额"] = ve.PreferentialAmount;
                row["优惠月数"] = ve.PreferentialMonths;
                row["备注"] = ve.Remarks;

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "异常数据.xls";
            //引用样式
            ExcelHelper eh = new(path);
            var sheetname = "异常数据";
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
        /// 获取过滤后的基础资料数据
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <param name="isCache">是否缓存不存在的车牌号码数据</param>
        /// <returns></returns>
        private async Task<IQueryable<BasicInformationEntity>> QueryFilterData(BasicInformationFilters filters,bool isCache=false)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted);

            if (filters.InstallationMode.IsNotBlank())
            {
                query = query.Where(x => x.InstallationMode == filters.InstallationMode);
            }
            if (filters.CarType.IsNotBlank())
            {
                query = query.Where(x => x.CarType == filters.CarType);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade != null && x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value >= filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value <= filters.EndNextTimePayDate);
            }
            if (filters.PlatformType.IsNotBlank())
            {
                query = query.Where(x => x.PlatformType != null && x.PlatformType.Contains(filters.PlatformType));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.IsOnAccount.IsNotBlank())
            {
                query = query.Where(x => filters.IsOnAccount == "1" ? x.IsOnAccount : !x.IsOnAccount);
            }
            if (filters.InstallId.IsNotBlank())
            {
                query = query.Where(x => filters.InstallId == "1" ? (x.InstallId != null && x.InstallId != "") : (x.InstallId == null || x.InstallId == ""));
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.EntryBusinessId != null && filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                query = query.Where(x => x.LastPayDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query = query.Where(x => x.LastPayDate.Value <= filters.EndEntryDate);
            }
            if (filters.CheckStatus.IsNotBlank())
            {
                query = query.Where(x => x.CheckStatus == filters.CheckStatus);
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID == filters.TerminalID);
            }
            if (filters.FirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value == filters.FirstSigningTime);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));

                if (isCache)
                  await CacheNoExistCarNum(filters, query);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));

                if (isCache)
                    await CacheNoExistTerminalID(filters, query);
            }

            return query;
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="queryList"></param>
        private async Task CacheNoExistCarNum(BasicInformationFilters filters, IQueryable<BasicInformationEntity> query)
        {
            string[] queryCarNumArray = await query.Select(a => a.CarNum.Trim()).ToArrayAsync();
            string[] queryCarNum_queryArray = await query.Select(a => a.CarNum_query.Trim()).ToArrayAsync();
            string[] carNumArray = queryCarNumArray.Union(queryCarNum_queryArray).ToArray<string>(); //剔除重复项
            string[] differenceCarNumArray = filters.CarNumArray.Except(carNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceCarNumArrayString, options);
        }


        /// <summary>
        /// 缓存不存在的ID
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="query"></param>
        private async Task CacheNoExistTerminalID(BasicInformationFilters filters, IQueryable<BasicInformationEntity> query)
        {
            string[] queryTerminalIDArray = await query.Select(a => a.TerminalID.Trim()).ToArrayAsync();
            string[] differenceTerminalIDArray = filters.TerminalIDArray.Except(queryTerminalIDArray).ToArray();//filters.TerminalIDArray中有queryTerminalIDArray中没有的
            var differenceTerminalIDArrayString = differenceTerminalIDArray.Join(",");
            if (string.IsNullOrEmpty(differenceTerminalIDArrayString))
                differenceTerminalIDArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceTerminalIDArrayString, options);
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        public async Task<string> UploadFiles(IFormFile files, string username)
        {
            //导入数据总数
            int sum = 0;
            DataRow dr;
            long size = files.Length;
            string ids = "";
            //验证车辆信息表列表字段  间隔符用英文，
            string column = "安装模式(必填),车牌号(必填),第二车牌号,自编号,客户单位名称(必填),客户类型,SIM卡号,车载号(必填),车架号,隶属车队,设备名称,安装日期(必填),部门(必填),安装业务员(必填),入账业务员(拥有此条数据权限的人员),第一签约人(必填),第一签约时间(必填),平台名称,服务费(必填),服务费单位(必填),缴费方式(必填),安装费(必填),使用状态,退网/暂停时间,车主联系方式,市场费,车类型(必填),所属业务员(必填)";
            try
            {
                var formFile = files;
                if (formFile.Length > 0)
                {
                  
                    List<BasicInformationEntity> BasicInformationEntitys = new List<BasicInformationEntity>();

                    DataTable data = ExcelHelper.ExcelToDataTable(formFile.FileName, "财务基础资料表", true, formFile.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ContainAllColumns(data, column);
                    //列表字段不符合直接返回
                    if (!flag) return "列表字段不符合，请核对财务基础资料表列表字段";

                    //获取安装模式的字典数据
                    List<string> installationModeTypeNameList = new();
                    var queryTypeGroupCode = await _context.TypeGroup.FirstOrDefaultAsync(x =>!x.IsDeleted && x.TypeGroupCode == "InstallationMode");
                    if (queryTypeGroupCode != null) {
                        var queryType = await _context.Type.Where(x => !x.IsDeleted && x.TypeGroupId == queryTypeGroupCode.Id).ToListAsync();
                        installationModeTypeNameList = queryType.Select(x => x.TypeName).ToList();
                    }

                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow rows in data.Rows)
                            {
                                if (sum == 0)
                                {
                                    sum++;
                                    continue;
                                }
                                dr = rows;

                                BasicInformationEntity sptBasicInformation = new BasicInformationEntity();
                                if (rows["安装模式(必填)"].ToString() == null || rows["安装模式(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "安装模式必填";
                                }
                                else
                                {
                                    if (!installationModeTypeNameList.Contains(rows["安装模式(必填)"].ToString()))
                                    {
                                        return "系统不存在：" + "第" + sum + "条数据 -" + "安装模式--" + rows["安装模式(必填)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }

                                    sptBasicInformation.InstallationMode = rows["安装模式(必填)"].ToString();
                                }
                                if (rows["车牌号(必填)"].ToString() == null || rows["车牌号(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "车牌号必填";
                                }
                                else
                                {
                                    sptBasicInformation.CarNum = rows["车牌号(必填)"].ToString();
                                }
                                sptBasicInformation.SecondCarNum = rows["第二车牌号"].ToString();
                                sptBasicInformation.SelfMadeNumber = rows["自编号"].ToString();
                                if (rows["车类型(必填)"].ToString() == null || rows["车类型(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "车类型必填";
                                }
                                else
                                {
                                    sptBasicInformation.CarType = rows["车类型(必填)"].ToString();
                                }
                                if (rows["所属业务员(必填)"].ToString() == null || rows["所属业务员(必填)"].ToString() == "")
                                {
                                    return "第" + sum + "条数据 -" + "所属业务员必填";
                                }
                                else
                                {
                                    var usersEntity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.RealName == rows["所属业务员(必填)"].ToString());//查询字典
                                    if (usersEntity != null)
                                    {
                                        sptBasicInformation.BelongingBusiness = rows["所属业务员(必填)"].ToString();
                                        sptBasicInformation.BelongingBusinessId = usersEntity.Id.ToString();
                                    }
                                    else
                                    {
                                        return "系统不存在" + "第" + sum + "条数据 -" + "所属业务员--" + rows["所属业务员(必填)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                }
                                if (rows["客户单位名称(必填)"].ToString() == null || rows["客户单位名称(必填)"].ToString() == "")
                                {
                                    return "第" + sum + "条数据 -" + "客户单位名称必填";
                                }
                                else
                                {
                                    sptBasicInformation.CostomerUnit = rows["客户单位名称(必填)"].ToString();
                                }
                                if (rows["客户类型"].ToString()!=null&& rows["客户类型"].ToString() !="")
                                {
                                    var costomerTypeEntity = await _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == rows["客户类型"].ToString());//查询字典
                                    if (costomerTypeEntity == null)
                                    {

                                        return "系统不存在：" + "第" + sum + "条数据 -" + "客户类型--" + rows["客户类型"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                    else
                                    {
                                        sptBasicInformation.CostomerType = rows["客户类型"].ToString();
                                    }
                                }
                               
                                sptBasicInformation.SimID = rows["SIM卡号"].ToString();

                                if (rows["车载号(必填)"].ToString() == null || rows["车载号(必填)"].ToString() == "")
                                {

                                   
                                    return "第" + sum + "条数据 -" + "车载号必填";
                                }
                                else
                                {
                                    sptBasicInformation.TerminalID = rows["车载号(必填)"].ToString();
                                }
                                sptBasicInformation.FrameNumber = rows["车架号"].ToString();
                                sptBasicInformation.MotorCade = rows["隶属车队"].ToString();
                                sptBasicInformation.EquipmentName = rows["设备名称"].ToString();
                               
                                if (rows["安装日期(必填)"].ToString() != null&& rows["安装日期(必填)"].ToString() != "")
                                {
                                    if (rows["安装日期(必填)"].ToString() == "0001-01-01" || rows["安装日期(必填)"].ToString() == "0001/01/01" || rows["安装日期(必填)"].ToString() == "0001/1/01")
                                    {

                                    }
                                    {
                                        DateTime dt;
                                        //验证日期
                                        if (DateTime.TryParse(rows["安装日期(必填)"].ToString(), out dt))
                                        {
                                            sptBasicInformation.InstallDate = dt;
                                            sptBasicInformation.NextTimePayDate = dt;//导入新的数据下次缴费时间默认为安装时间
                                        }
                                        else
                                        {

                                            return "第" + sum + "条数据 -" + "安装日期(必填)格式不正确" + "\r\n"+ "正确时间格式:2021/01/01";
                                        }
                                    }
                                  
                                }
                                else
                                {
                                   
                                        return "第" + sum + "条数据 -" + "安装日期必填";
                                  
                                  
                                }
                                if (rows["部门(必填)"].ToString() != null && rows["部门(必填)"].ToString() != "")
                                {
                                    var departmentNameEntity = await _context.Departments.FirstOrDefaultAsync(item => !item.IsDeleted && item.Name == rows["部门(必填)"].ToString());//查询字典
                                    if (departmentNameEntity == null)
                                    {

                                        return "系统不存在" + "第" + sum + "条数据 -" + "部门--" + rows["部门(必填)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                    else
                                    {
                                        sptBasicInformation.DepartmentName = rows["部门(必填)"].ToString();
                                        sptBasicInformation.DepartmentId = departmentNameEntity.Id.ToString();
                                    }
                                }
                                else
                                {
                                    return "第" + sum + "条数据 -" + "部门必填";
                                }
                                   
                                if (rows["安装业务员(必填)"].ToString() == null || rows["安装业务员(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "安装业务员必填";

                                    
                                }
                                else
                                {
                                  
                                    var usersEntity =await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.RealName == rows["安装业务员(必填)"].ToString());//查询字典
                                    if (usersEntity!=null) 
                                    {
                                        sptBasicInformation.Business = rows["安装业务员(必填)"].ToString();
                                        sptBasicInformation.BusinessId = usersEntity.Id.ToString(); 
                                    }
                                    else
                                    {
                                        return "系统不存在" + "第" + sum + "条数据 -" + "安装业务员--" + rows["安装业务员"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                }
                                if (rows["入账业务员(拥有此条数据权限的人员)"].ToString() == null || rows["入账业务员(拥有此条数据权限的人员)"].ToString() == "")
                                {
                                    if (rows["安装业务员(必填)"].ToString() != null && rows["安装业务员(必填)"].ToString() != "")
                                    {
                                        var usersEntity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.RealName == rows["安装业务员(必填)"].ToString());//查询字典
                                        if (usersEntity != null)
                                        {
                                            sptBasicInformation.EntryBusiness = rows["安装业务员(必填)"].ToString();
                                            sptBasicInformation.EntryBusinessId = usersEntity.Id.ToString();
                                        }
                                        else
                                        {

                                            return "系统不存在" + "第" + sum + "条数据 -" + "入账业务员--" + rows["入账业务员(拥有此条数据权限的人员)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                        }
                                    }
                                        
                                }
                                else
                                {
                                    var usersEntity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.RealName == rows["入账业务员(拥有此条数据权限的人员)"].ToString());//查询字典
                                    if (usersEntity != null)
                                    {
                                        sptBasicInformation.EntryBusiness = rows["入账业务员(拥有此条数据权限的人员)"].ToString();
                                        sptBasicInformation.EntryBusinessId = usersEntity.Id.ToString();
                                    }
                                    else
                                    {
                                        return "系统不存在" + "第" + sum + "条数据 -" + "入账业务员--" + rows["入账业务员(拥有此条数据权限的人员)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                }

                                if (rows["第一签约人(必填)"].ToString() == null || rows["第一签约人(必填)"].ToString() == "")
                                {
                                    return "第" + sum + "条数据 -" + "第一签约人必填";

                                }
                                else
                                {

                                    var usersEntity = await _context.Users.FirstOrDefaultAsync(item => !item.IsDeleted && item.RealName == rows["第一签约人(必填)"].ToString());//查询字典
                                    if (usersEntity != null)
                                    {
                                        sptBasicInformation.FirstSigner = rows["第一签约人(必填)"].ToString();
                                        sptBasicInformation.FirstSignerId = usersEntity.Id.ToString();
                                    }
                                    else
                                    {
                                        return "系统不存在" + "第" + sum + "条数据 -" + "第一签约人--" + rows["第一签约人(必填)"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }

                                }
                                if (rows["第一签约时间(必填)"].ToString() != null&& rows["第一签约时间(必填)"].ToString() != "" )
                                {
                                    if (rows["第一签约时间(必填)"].ToString() == "0001-01-01" || rows["第一签约时间(必填)"].ToString() == "0001/01/01" || rows["第一签约时间(必填)"].ToString() == "0001/1/01")
                                    {

                                    }
                                    {
                                        DateTime dt;
                                        //验证日期
                                        if (DateTime.TryParse(rows["第一签约时间(必填)"].ToString(), out dt))
                                        {
                                            sptBasicInformation.FirstSigningTime = dt;
                                        }
                                        else
                                        {
                                            return "第" + sum + "条数据 -" + "第一签约时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                                        }
                                    }

                                }
                                else
                                {
                                    return "第" + sum + "条数据 -" + "第一签约时间必填";
                                }
                               
                                if (rows["平台名称"].ToString() == null || rows["平台名称"].ToString() == "")
                                {
                                    
                                }
                                else
                                {
                                    if (rows["平台名称"].ToString().IndexOf(',') != -1)
                                    {
                                        bool aa = true;
                                        var bb = "";
                                        //多个平台
                                        //分割
                                        string[] strArr = rows["平台名称"].ToString().Split(",");
                                        for (int i = 0; i < strArr.Count(); i++)
                                        {
                                            var platformTypeEntity = await _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == strArr[i]);//查询字典
                                            if (platformTypeEntity==null)
                                            {
                                                aa = false;
                                                bb = strArr[i];
                                                break;
                                            }
                                        }
                                        if (aa==true)
                                        {
                                            sptBasicInformation.PlatformType = rows["平台名称"].ToString();
                                        }
                                        else
                                        {
                                            return "系统不存在" + "第" + sum + "条数据 -" + "平台名称--" + bb  + "\r\n" + "请认真核实";
                                        }
                                       
                                    }
                                    else
                                    {
                                        var platformTypeEntity = await _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == rows["平台名称"].ToString());//查询字典
                                        if (platformTypeEntity == null)
                                        {
                                            return "系统不存在" + "第" + sum + "条数据 -" + "平台名称--" + rows["平台名称"].ToString() + "\r\n" + "请认真核实或者和管理员联系了解详情";
                                        }
                                        else
                                        {
                                            sptBasicInformation.PlatformType = rows["平台名称"].ToString();
                                        }
                                    }
                                }


                               
                                if (rows["服务费(必填)"].ToString() == null || rows["服务费(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "服务费(必填)";
                                }
                                else
                                {
                                    decimal temp = 0;
                                    if (decimal.TryParse(rows["服务费(必填)"].ToString(), out temp))
                                    {
                                        decimal temp1 = Convert.ToDecimal(rows["服务费(必填)"]);

                                        string temp2 = temp1.ToString("#0.00");
                                        if (temp2!= "0.00")
                                        {
                                            sptBasicInformation.ServiceFee = Convert.ToDecimal(rows["服务费(必填)"]);
                                        }
                                        else
                                        {
                                            return "第" + sum + "条数据 -" + "服务费不能为0";
                                        }
                                       
                                    }
                                    else
                                    {
                                        return "第" + sum + "条数据 -" + "服务费格式不对";
                                    }


                                }
                                if (rows["服务费单位(必填)"].ToString() != null && rows["服务费单位(必填)"].ToString() != "")
                                {
                                    //var serviceFeeUnitTypeEntity = await _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == rows["服务费单位(必填)"].ToString());//查询字典

                                    TypeEntity serviceFeeUnitTypeEntity = await (from tg in _context.TypeGroup
                                                                                 join t in _context.Type on tg.Id equals t.TypeGroupId
                                                                                 where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "ServiceFeeUnit" && t.TypeName == rows["服务费单位(必填)"].ToString()
                                                                                 select t).FirstOrDefaultAsync();

                                    if (rows["服务费单位(必填)"].ToString() == null || rows["服务费单位(必填)"].ToString() == "")
                                    {

                                        return "第" + sum + "条数据 -" + "服务费单位(必填)";
                                    }
                                    else
                                    {
                                        if (serviceFeeUnitTypeEntity != null)
                                        {
                                            sptBasicInformation.ServiceFeeUnit = rows["服务费单位(必填)"].ToString();
                                        }
                                        else
                                        {
                                            return "第" + sum + "条数据 -" + "服务费单位(必填)不正确";
                                        }

                                    }
                                }
                                   
                                if (rows["缴费方式(必填)"].ToString() == null || rows["缴费方式(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "缴费方式(必填)";
                                }
                                else
                                {
                                    var paymentModeTypeEntity = await _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == rows["缴费方式(必填)"].ToString());//查询字典
                                    if (paymentModeTypeEntity != null)
                                    {
                                        sptBasicInformation.PaymentMode = rows["缴费方式(必填)"].ToString();
                                    }
                                    else
                                    {
                                        return "第" + sum + "条数据 -" + "缴费方式(必填)不正确";
                                    }
                                    
                                }
                                if (rows["安装费(必填)"].ToString() == null || rows["安装费(必填)"].ToString() == "")
                                {

                                    return "第" + sum + "条数据 -" + "安装费(必填)";
                                }
                                else
                                {
                                    decimal temp = 0;
                                    if (decimal.TryParse(rows["安装费(必填)"].ToString(), out temp))
                                    {
                                        sptBasicInformation.InstallFee = Convert.ToDecimal(rows["安装费(必填)"]);
                                    }
                                    else
                                    {
                                        return "第" + sum + "条数据 -" + "安装费格式不对";
                                    }
                                   
                                }     
                                if (rows["使用状态"].ToString() != null && rows["使用状态"].ToString() != "")
                                {
                                    var useStateTypeEntity = _context.Type.FirstOrDefaultAsync(item => !item.IsDeleted && item.TypeName == rows["使用状态"].ToString());//查询字典
                                    if (useStateTypeEntity == null)
                                    {
                                        return "系统不存在：" + "第" + sum + "条数据 -" + "使用状态--" + rows["使用状态"].ToString() + "\r\n" + "请和系统管理员了解相关信息";
                                    }
                                    else
                                    {
                                        sptBasicInformation.UseState = rows["使用状态"].ToString();
                                    }
                                }
                                   
                                if (rows["退网/暂停时间"].ToString() != null && rows["退网/暂停时间"].ToString() != "" )
                                {
                                    if (rows["退网/暂停时间"].ToString()== "0001-01-01" || rows["退网/暂停时间"].ToString() == "0001/01/01" || rows["退网/暂停时间"].ToString() == "0001/1/01")
                                    {

                                    }
                                    else 
                                    {
                                        DateTime dt;
                                        //验证日期
                                        if (DateTime.TryParse(rows["退网/暂停时间"].ToString(), out dt))
                                        {
                                            sptBasicInformation.UseStateDate = dt;
                                        }
                                        else
                                        {
                                            return "第" + sum + "条数据 -" + "退网/暂停时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                                        }
                                    }
                                }
                               


                                sptBasicInformation.ContactMode = rows["车主联系方式"].ToString();

                                if (rows["市场费"].ToString()==null|| rows["市场费"].ToString()=="")
                                {
                                    
                                }
                                else 
                                {
                                    decimal temp = 0;
                                    if (decimal.TryParse(rows["市场费"].ToString(), out temp))
                                    {
                                        sptBasicInformation.MarketFee = Convert.ToDecimal(rows["市场费"]);
                                    }
                                    else
                                    {
                                        return "第" + sum + "条数据 -" + "市场费格式不对";
                                    }
                                   
                                }
                               
                                sptBasicInformation.IsOnAccount = false;
                                sptBasicInformation.IsRead = false;
                                sptBasicInformation.Creator = username;
                                sptBasicInformation.CheckStatus = "未审核";
                                sptBasicInformation.Init();
                                
                                //去掉客户名称中的空格、回车、tab以及空行
                                sptBasicInformation.CostomerUnit = sptBasicInformation.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");

                                //数据来源：PC端
                                sptBasicInformation.DataSource = DataSourceType.PC;

                                //记录导入的id
                                if (ids != "")
                                {
                                    ids += "," + sptBasicInformation.Id ;
                                }
                                else
                                {
                                    ids = sptBasicInformation.Id;
                                }

                                await _context.BasicInformation.AddAsync(sptBasicInformation);

                                //sptGPSInfo.CarInfoID = spt.Id;

                                //await _context.SaveChangesAsync();
                                //sptCarParameter.Init();
                                //await _context.CarParameter.AddAsync(sptCarParameter);
                                //await _context.SaveChangesAsync();
                                //sptGPSInfo.Init();
                                //await _context.GPSInfo.AddAsync(sptGPSInfo);
                                await _context.SaveChangesAsync();

                                //CarsEntitys.Add(spt);
                                //CarParameterEntitys.Add(sptCarParameter);
                                //GPSInfoEntitys.Add(sptGPSInfo);
                                sum++;
                                //Console.WriteLine("=========================================" + sum);
                            }
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                            return "第" +  sum  + "条数据 -"+ex.Message+"报错";
                        }
                    }

                    //_context.CarInfo.AddRange(CarsEntitys);
                    //var count = await _context.SaveChangesAsync();
                    //_context.CarParameter.AddRange(CarParameterEntitys);
                    //_context.GPSInfo.AddRange(GPSInfoEntitys);
                    //var counta = await _context.SaveChangesAsync();

                    if (sum > 1)
                    {
                        return "导入成功 " + "导入：" + (sum - 1) + "条数据-ids:"+ ids;
                    }
                    else
                    {
                        return "导入失败";
                    }

                }

                else
                {
                    return "文件为空，请选择文件";
                }


            }
            catch (Exception ex)
            {


                var msg = ex.Message;
                throw;
            }
        }

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CheckAsync(string id, string updater)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id);
            entity.CheckStatus = "已审核";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            entity.CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CancelCheckAsync(string id, string updater)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id);
            entity.CheckStatus = "未审核";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> BatchCheckAsync(IEnumerable<string> ids, string updater)
        {
            var entities = _context.BasicInformation.Where(item => ids.Contains(item.Id));
            entities.ToList().ForEach(item =>
            {
                item.CheckStatus = "已审核";
                item.Updater = updater;
                item.UpdateTime = DateTime.Now;
            });
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 筛选基础资料的查询条件与权限
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <param name="isCache">是否缓存不存在的车牌号码数据</param>
        /// <returns></returns>
        private async Task<IQueryable<BasicInformationEntity>> QueryBasicinformation(BasicInformationFilters filters, bool isCache = false)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted);

            if (filters.InstallationMode.IsNotBlank())
            {
                query = query.Where(x => x.InstallationMode == filters.InstallationMode);
            }
            if (filters.CarType.IsNotBlank())
            {
                query = query.Where(x => x.CarType == filters.CarType);
            }
            if (filters.CarNum.IsNotBlank())
            {
                filters.CarNum = filters.CarNum.Trim();
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                filters.TerminalID = filters.TerminalID.Trim();
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade != null && x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                filters.CostomerUnit = filters.CostomerUnit.Trim();
                query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value >= filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value <= filters.EndNextTimePayDate);
            }
            if (filters.PlatformType.IsNotBlank())
            {
                query = query.Where(x => x.PlatformType != null && x.PlatformType.Contains(filters.PlatformType));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.DepartmentId.IsNotBlank())
            {
                query = query.Where(x => x.DepartmentId == filters.DepartmentId);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.IsOnAccount.IsNotBlank())
            {
                query = query.Where(x => filters.IsOnAccount == "1" ? x.IsOnAccount : !x.IsOnAccount);
            }
            if (filters.InstallId.IsNotBlank())
            {
                query = query.Where(x => filters.InstallId == "1" ? (x.InstallId != null && x.InstallId != "") : (x.InstallId == null || x.InstallId == ""));
            }
            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => ((x.CarType == "个人车辆" || x.UseState == "退网")&& filters.IsPrivateCarFlag) || (x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId)));
            }
            if (filters.StartEntryDate != null)
            {
                query = query.Where(x => x.LastPayDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query = query.Where(x => x.LastPayDate.Value <= filters.EndEntryDate);
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID == filters.TerminalID);
            }
            if (filters.FirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value == filters.FirstSigningTime);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));

                if (isCache)
                    await CacheNoExistCarNum(filters, query);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));

                if (isCache)
                    await CacheNoExistTerminalID(filters, query);
            }
            if (filters.UploadFilesIds.IsNotBlank())
            {
                var idArray = filters.UploadFilesIds.Split(",");
                query = query.Where(x => idArray.Contains(x.Id));
            }
            return query;
        }

        public async Task<bool> ChargeAsync(BasicInformationUpdateDto dto)
        {
            var entity = _context.BasicInformation.FirstOrDefault(u => u.Id == dto.Id);
            entity.ChargeStatus = dto.ChargeStatus;
            entity.UpdateTime = dto.UpdateTime;
            entity.Updater = dto.Updater;
            if (!string.IsNullOrEmpty(dto.ChargeDescriptionText))
            {
                if (string.IsNullOrEmpty(entity.ChargeDescription))
                {
                    entity.ChargeDescription =  dto.ChargeDescriptionText + "【在" + entity.UpdateTime + "时刻，" + entity.Updater + "更改改了收费状态】";
                }
                else
                {
                    entity.ChargeDescription = entity.ChargeDescription + "\r\n" + dto.ChargeDescriptionText + "【在" + entity.UpdateTime + "时刻，" + entity.Updater + "更改改了收费状态】";
                }
               
            }
            
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
