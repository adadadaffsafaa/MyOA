using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Data.Entity.Finance;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.Finance;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.Notifications;
using Jcts.Core.Infrastructure.Utilities;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    public class IndustryCustomerRecordedAuditService : IIndustryCustomerRecordedAuditService
    {
        private readonly MySQLContext _context;
        private readonly IDingTalkService _dingTalkService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly DingTalkSetting _dingTalkSetting;
        private readonly IWeappSubscribeNotifyClient _weappSubscribeNotifyClient;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public IndustryCustomerRecordedAuditService(
            MySQLContext context, 
            IDingTalkService dingTalkService, 
            INotificationConfigService notificationConfigService,
            IWeappSubscribeNotifyClient weappSubscribeNotifyClient,
            IOptionsSnapshot<DingTalkSetting> opt)
        {
            _context = context;
            _dingTalkService = dingTalkService;
            _notificationConfigService = notificationConfigService;
            _weappSubscribeNotifyClient = weappSubscribeNotifyClient;
            _dingTalkSetting = opt.Value;
        }

        /// <summary>
        /// 行业客户入账审核-审核操作
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> AuditAsync(string industryCustomerAccountId, string updater)
        {
            var boolFlag = false;

            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted && x.EntryAuditState == "已入账,未审核");
          
            var basicinformationIds = queryIndustryCustomerMessage.Select(x => x.BasicinformationId).ToList();
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.Id));
            var queryList = (from m in queryIndustryCustomerMessage
                             join b in queryBasicInformation on m.BasicinformationId equals b.Id
                             select new CollectionEntity
                             {
                                 BasicInformationId = m.BasicinformationId,
                                 CostomerUnit = b.CostomerUnit,
                                 MotorCade = m.MotorCade,
                                 CarNum = m.CarNum,
                                 CarNum_query = m.CarNum == null ? "" : Regex.Replace(m.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                                 SelfMadeNumber = m.SelfMadeNumber,
                                 TerminalID = m.TerminalID,
                                 EntryBusiness = m.EntryBusiness,
                                 FirstSigner = m.FirstSigner,
                                 FirstSigningTime = m.FirstSigningTime,
                                 ReceivableAmount = m.ReceivablesMoney,
                                 EntryAmount = m.Money,
                                 EntryDate = m.EntryTime,
                                 EntryType = m.EntryType,
                                 CostType = m.FeeType,
                                 NextTimePayDate = m.ServiceEndTime,
                                 ThisTimePayDate = m.ServiceBeginTime,
                                 Remarks = m.Remarks,
                                 CreateDateTime = m.CreateDateTime,
                                 Creator = m.Creator,
                                 Updater = m.Updater,
                                 UpdateTime = m.UpdateTime,
                                 IsDeleted = m.IsDeleted,
                                 InstallAccountId = m.InstallAccountId,
                                 EquipmentName = b.EquipmentName,
                                 InstallDate = b.InstallDate,
                                 DepartmentId = b.DepartmentId,
                                 DepartmentName = b.DepartmentName,
                                 BusinessId = b.BusinessId,
                                 Business = b.Business,
                                 EntryBusinessId = m.EntryBusinessId,
                                 FirstSignerId = b.FirstSignerId,
                                 MarketFee = b.MarketFee,
                                 InstallId = b.InstallId,
                                 IndustryCustomerAccountId = m.IndustryCustomerAccountId,
                                 InstallFee = m.InstallFee,
                                 PreferentialAmount = m.PreferentialAmount,
                                 PreferentialMonths = m.PreferentialMonths,

                             }).ToList();

            var costomerUnitList = queryList.Select(x => x.CostomerUnit).ToList();
            var carNumList = queryList.Select(x => x.CarNum).ToList();
            var terminalIDList = queryList.Select(x => x.TerminalID).ToList();
            var installAccountIdList = queryList.Select(x => x.InstallAccountId).ToList();

            var queryServiceFeeRecordsList = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.BasicInformationId)).ToList();
            var queryInstallPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.BasicInformationId)).ToList();
            var queryInstallAccountList = _context.InstallAccount.Where(x => !x.IsDeleted && installAccountIdList.Contains(x.Id)).ToList();

            using (var transaction = _context.Database.BeginTransaction())
            {
                foreach (var collection in queryList)
                {
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    collection.OldId = Guid.NewGuid().ToString("N"); //回款表的 OldId，是 ServiceFeeRecords 或是 InstallPayment 的表Id
                    #endregion
                    var basicInformation = queryBasicInformation.FirstOrDefault(x => x.Id == collection.BasicInformationId);
                    if (collection.CostType == "服务费")
                    {
                        var serviceFeeRecords = queryServiceFeeRecordsList.Where(x => collection.BasicInformationId == x.BasicInformationId).OrderByDescending(x => x.EntryDate).FirstOrDefault();
                        var installPayment = queryInstallPaymentList.Where(x => collection.BasicInformationId == x.BasicInformationId).OrderByDescending(x => x.EntryDate).FirstOrDefault();
                        #region 使用回款表，经测试使用无Bug问题后，再删除
                        AddServiceFeeRecords(collection, serviceFeeRecords, installPayment);
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        // AddServiceCollection(collection, basicInformation);
                        #endregion
                    }
                    else if (collection.CostType == "安装费")
                    {

                        #region 使用回款表，经测试使用无Bug问题后，再删除
                        //添加新装回款记录
                        AddInstallPayment(collection);
                        //更新新装挂账记录为已收款
                        var installAccount = queryInstallAccountList.FirstOrDefault(x => x.Id == collection.InstallAccountId);
                        if (installAccount != null)
                        {
                            UpdaterInstallAccount(installAccount, collection, updater);
                        }
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        // AddInstallCollection(collection, basicInformation);
                        #endregion
                    }
                }

                var currentTime = DateTime.Now;
                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = currentTime;
                    ent.EntryAuditState = "已审核";
                    ent.EntryAuditState = "已审核";
                    ent.DetailAuditState = "未审核";
                    ent.EntryAuditStateRemarks = "该客户于" + string.Format("{0:g}", currentTime) + "由" + updater + "已审核";
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 填充服务费收款记录表数据
        /// </summary>
        /// <param name="collection">回款表实体数据</param>
        /// <param name="serviceFeeRecords">服务费回款表实体数据</param>
        /// <param name="installPayment">安装费回款表实体数据</param>
        private void AddServiceFeeRecords(CollectionEntity collection, ServiceFeeRecordsEntity serviceFeeRecords, InstallPaymentEntity installPayment)
        {
            ServiceFeeRecordsEntity serviceFeeRecordsEntity = new();

            serviceFeeRecordsEntity.BasicInformationId = collection.BasicInformationId;
            //去掉客户名称中的空格、回车、tab以及空行
            serviceFeeRecordsEntity.CostomerUnit = collection.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
            serviceFeeRecordsEntity.MotorCade = collection.MotorCade;
            serviceFeeRecordsEntity.CarNum = collection.CarNum;
            serviceFeeRecordsEntity.CarNum_query = collection.CarNum_query;
            serviceFeeRecordsEntity.SelfMadeNumber = collection.SelfMadeNumber;
            serviceFeeRecordsEntity.TerminalID = collection.TerminalID;
            serviceFeeRecordsEntity.EntryBusiness = collection.EntryBusiness;
            serviceFeeRecordsEntity.FirstSigner = collection.FirstSigner;
            serviceFeeRecordsEntity.FirstSigningTime = collection.FirstSigningTime;
            serviceFeeRecordsEntity.ReceivableAmount = collection.ReceivableAmount;
            serviceFeeRecordsEntity.EntryAmount = collection.EntryAmount;
            serviceFeeRecordsEntity.EntryDate = collection.EntryDate;
            serviceFeeRecordsEntity.EntryType = collection.EntryType;
            serviceFeeRecordsEntity.CostType = collection.CostType;
            serviceFeeRecordsEntity.NextTimePayDate = collection.NextTimePayDate;
            serviceFeeRecordsEntity.ThisTimePayDate = collection.ThisTimePayDate;
            serviceFeeRecordsEntity.Remarks = collection.Remarks;
            serviceFeeRecordsEntity.Id = collection.OldId;
            serviceFeeRecordsEntity.CreateDateTime = DateTime.Now;
            serviceFeeRecordsEntity.Creator = collection.Creator;
            serviceFeeRecordsEntity.EquipmentName = collection.EquipmentName;
            serviceFeeRecordsEntity.InstallDate = collection.InstallDate;
            serviceFeeRecordsEntity.DepartmentId = collection.DepartmentId;
            serviceFeeRecordsEntity.DepartmentName = collection.DepartmentName;
            serviceFeeRecordsEntity.BusinessId = collection.BusinessId;
            serviceFeeRecordsEntity.Business = collection.Business;
            serviceFeeRecordsEntity.EntryBusinessId = collection.EntryBusinessId;
            serviceFeeRecordsEntity.FirstSignerId = collection.FirstSignerId;
            serviceFeeRecordsEntity.MarketFee = collection.MarketFee;
            serviceFeeRecordsEntity.InstallId = collection.InstallId;
            serviceFeeRecordsEntity.IndustryCustomerAccountId = collection.IndustryCustomerAccountId;
            serviceFeeRecordsEntity.PreferentialAmount=collection.PreferentialAmount;
            serviceFeeRecordsEntity.PreferentialMonths = collection.PreferentialMonths;
            serviceFeeRecordsEntity.Remarks = collection.Remarks;
            var serviceNextTimePayDate = serviceFeeRecords?.NextTimePayDate;
            var installNextTimePayDate = installPayment?.NextTimePayDate;
            if (serviceFeeRecords != null && installPayment != null)
            {
                if (serviceNextTimePayDate > installNextTimePayDate)
                {
                    serviceFeeRecordsEntity.LastEntryAmount = serviceFeeRecords.EntryAmount; //记录距离最近的入账单里入账金额是多少
                    serviceFeeRecordsEntity.LastRecordedNextTimePayDate = serviceFeeRecords.NextTimePayDate;//记录距离最近的入账单里下次缴费时间是多少
                }
                else
                {
                    serviceFeeRecordsEntity.LastEntryAmount = installPayment.EntryAmount;
                    serviceFeeRecordsEntity.LastRecordedNextTimePayDate = installPayment.NextTimePayDate;
                }
            } else {
                if (serviceFeeRecords != null)
                {
                    serviceFeeRecordsEntity.LastEntryAmount = serviceFeeRecords.EntryAmount; //记录距离最近的入账单里入账金额是多少
                    serviceFeeRecordsEntity.LastRecordedNextTimePayDate = serviceFeeRecords.NextTimePayDate;//记录距离最近的入账单里下次缴费时间是多少
                } else if (installPayment != null)
                {
                    serviceFeeRecordsEntity.LastEntryAmount = installPayment.EntryAmount;
                    serviceFeeRecordsEntity.LastRecordedNextTimePayDate = installPayment.NextTimePayDate;
                }
            }

            _context.ServiceFeeRecords.Add(serviceFeeRecordsEntity);
        }

        /// <summary>
        /// 填充回款表服务费数据
        /// </summary>
        /// <param name="collection">回款表实体数据</param>
        /// <param name="basicInformation">基础资料表实体数据</param>
        public void AddServiceCollection(CollectionEntity collection, BasicInformationEntity basicInformation)
        {
            _context.Collection.Add(new CollectionEntity
            {
                BasicInformationId = collection.BasicInformationId,
                CostomerUnit = collection.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = collection.MotorCade,
                CarNum = collection.CarNum,
                CarNum_query = collection.CarNum_query,
                SelfMadeNumber = collection.SelfMadeNumber,
                TerminalID = collection.TerminalID,
                EntryBusiness = collection.EntryBusiness,
                FirstSigner = collection.FirstSigner,
                FirstSigningTime = collection.FirstSigningTime,
                ReceivableAmount = collection.ReceivableAmount,
                EntryAmount = collection.EntryAmount,
                EntryDate = collection.EntryDate,
                EntryType = collection.EntryType,
                CostType = collection.CostType,
                NextTimePayDate = collection.NextTimePayDate,
                ThisTimePayDate = collection.ThisTimePayDate,
                PreferentialAmount = collection.PreferentialAmount,
                PreferentialMonths = collection.PreferentialMonths,
                IsAbnormal = collection.IsAbnormal,
                Remarks = collection.Remarks,
                CheckStatus = collection.CheckStatus,
                Id = Guid.NewGuid().ToString("N"),
                OldId = collection.OldId,
                CreateDateTime = DateTime.Now,
                Creator = collection.Creator,
                EquipmentName = collection.EquipmentName,
                InstallDate = collection.InstallDate,
                DepartmentId = collection.DepartmentId,
                DepartmentName = collection.DepartmentName,
                BusinessId = collection.BusinessId,
                Business = collection.Business,
                EntryBusinessId = collection.EntryBusinessId,
                FirstSignerId = collection.FirstSignerId,
                MarketFee = collection.MarketFee,
                InstallId = collection.InstallId,
                IndustryCustomerAccountId = collection.IndustryCustomerAccountId,
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness,
                CostomerType = basicInformation.CostomerType,
                CarType = basicInformation.CarType,
            });
        }

        /// <summary>
        /// 填充新装回款表数据
        /// </summary>
        /// <param name="collection">回款表实体数据</param>
        private void AddInstallPayment(CollectionEntity collection)
        {
            _context.InstallPayment.Add(new InstallPaymentEntity
            {
                BasicInformationId = collection.BasicInformationId,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = collection.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = collection.MotorCade,
                CarNum = collection.CarNum,
                CarNum_query = collection.CarNum_query,
                SelfMadeNumber = collection.SelfMadeNumber,
                TerminalID = collection.TerminalID,
                EntryBusiness = collection.EntryBusiness,
                FirstSigner = collection.FirstSigner,
                FirstSigningTime = collection.FirstSigningTime,
                EntryAmount = collection.EntryAmount,
                PreferentialAmount = collection.PreferentialAmount,
                PreferentialMonths = collection.PreferentialMonths,
                EntryDate = collection.EntryDate,
                EntryType = collection.EntryType,
                CostType = collection.CostType,
                NextTimePayDate = collection.NextTimePayDate,
                Remarks = collection.Remarks,
                Id = collection.OldId,
                CreateDateTime = DateTime.Now,
                Creator = collection.Creator,
                EquipmentName = collection.EquipmentName,
                InstallDate = collection.InstallDate,
                DepartmentId = collection.DepartmentId,
                DepartmentName = collection.DepartmentName,
                InstallFee = collection.InstallFee,
                BusinessId = collection.BusinessId,
                Business = collection.Business,
                EntryBusinessId = collection.EntryBusinessId,
                FirstSignerId = collection.FirstSignerId,
                MarketFee = collection.MarketFee,
                InstallAccountId = collection.InstallAccountId,
                IndustryCustomerAccountId = collection.IndustryCustomerAccountId,
            });
        }

        /// <summary>
        /// 更新新装挂账表数据为已收款
        /// </summary>
        /// <param name="entity">新装挂账实体</param>
        /// <param name="collection">回款表实体数据</param>
        /// <param name="updater">更新人</param>
        private void UpdaterInstallAccount(InstallAccountEntity entity, CollectionEntity collection, string updater)
        {
            var entryAmount = collection.InstallFee + collection.PreferentialAmount;
            entity.ReceivedAmount = entity.ReceivedAmount != null? entity.ReceivedAmount + entryAmount : entryAmount;
            entity.BusinessId = collection.BusinessId;
            entity.Business = collection.Business;
            entity.EntryBusinessId = collection.EntryBusinessId;
            entity.EntryBusiness = collection.EntryBusiness;
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            entity.NotReceivedAmount = entity.NotReceivedAmount == 0 ? 0 : entity.NotReceivedAmount - entryAmount;
            if (entity.NotReceivedAmount <= 0)
            {
                entity.PaymentState = "已回款";
            }
            else if (entity.NotReceivedAmount < entity.ReceivableAmount)
            {
                entity.PaymentState = "部分回款";
            }
        }
        /// <summary>
        /// 填充回款表新装费数据
        /// </summary>
        /// <param name="collection">回款表实体数据</param>
        /// <param name="basicInformation">基础资料表实体数据</param>
        public void AddInstallCollection(CollectionEntity collection, BasicInformationEntity basicInformation)
        {
            _context.Collection.Add(new CollectionEntity
            {
                BasicInformationId = collection.BasicInformationId,
                CostomerUnit = collection.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = collection.MotorCade,
                CarNum = collection.CarNum,
                CarNum_query = collection.CarNum_query,
                SelfMadeNumber = collection.SelfMadeNumber,
                TerminalID = collection.TerminalID,
                EntryBusiness = collection.EntryBusiness,
                FirstSigner = collection.FirstSigner,
                FirstSigningTime = collection.FirstSigningTime,
                EntryAmount = collection.EntryAmount,
                EntryDate = collection.EntryDate,
                EntryType = collection.EntryType,
                CostType = collection.CostType,
                NextTimePayDate = collection.NextTimePayDate,
                PreferentialAmount = collection.PreferentialAmount,
                IsAbnormal = collection.IsAbnormal,
                Remarks = collection.Remarks,
                CheckStatus = collection.CheckStatus,
                Id = Guid.NewGuid().ToString("N"),
                OldId = collection.OldId,
                CreateDateTime = DateTime.Now,
                Creator = collection.Creator,
                EquipmentName = collection.EquipmentName,
                InstallDate = collection.InstallDate,
                DepartmentId = collection.DepartmentId,
                DepartmentName = collection.DepartmentName,
                InstallFee = collection.InstallFee,
                BusinessId = collection.BusinessId,
                Business = collection.Business,
                EntryBusinessId = collection.EntryBusinessId,
                FirstSignerId = collection.FirstSignerId,
                MarketFee = collection.MarketFee,
                InstallAccountId = collection.InstallAccountId,
                IndustryCustomerAccountId = collection.IndustryCustomerAccountId,
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness,
                CostomerType = basicInformation.CostomerType,
                CarType = basicInformation.CarType,
            });
        }

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="industryCustomerAccountId">批量入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> CancelAuditAsync(string industryCustomerAccountId, string updater)
        {
            //将行业信息表中该入帐单的车辆数据查出来
            var queryIndustryCustomerMessage =await _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted && x.EntryAuditState== "已审核").ToListAsync();

            var InstallAccountIdList = queryIndustryCustomerMessage.Select(x => x.InstallAccountId).ToList();

            var boolFlag = false;
            
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var feeType = queryIndustryCustomerMessage.Select(x => x.FeeType).FirstOrDefault();
                if (feeType == "服务费")
                {
                    //将服务费收款记录表中该入帐单的车辆数据查出来
                    var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();

                    //当前客户在服务费收款表中存在已经被审核的车辆时不能取消审核
                    if (queryServiceFeeRecords.Any(x => x.CheckStatus == "已审核"))
                    {
                        return false;
                    }

                    //删除服务费收款表数据
                    foreach (var item in queryServiceFeeRecords)
                    {
                        item.UpdateTime = DateTime.Now;
                        item.Updater = updater;
                        item.IsDeleted = true;
                    }
                }
                else if (feeType == "安装费")
                {
                    //将新装回款表中该入帐单的车辆数据查出来
                    var queryInstallPayment = await _context.InstallPayment.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();

                    //当前客户在新装回款里存在已经被审核的车辆时不能取消审核
                    if (queryInstallPayment.Any(x => x.CheckStatus == "已审核"))
                    {
                        return false;
                    }

                    var queryInstallAccountList = await _context.InstallAccount.Where(x => InstallAccountIdList.Contains(x.Id) && !x.IsDeleted).ToListAsync();

                    foreach(var item in queryInstallAccountList)
                    {
                        var industryCustomerMessage = queryIndustryCustomerMessage.FirstOrDefault(x => x.InstallAccountId == item.Id);
                        if (industryCustomerMessage != null)
                        {
                            var entryAmount = industryCustomerMessage.InstallFee + industryCustomerMessage.PreferentialAmount;
                            item.NotReceivedAmount = item.NotReceivedAmount != null ? item.NotReceivedAmount + entryAmount : entryAmount;
                            item.ReceivedAmount = item.ReceivedAmount != null ? item.ReceivedAmount - entryAmount : 0;
                        }
                        item.UpdateTime = DateTime.Now;
                        item.Updater = updater;
                        item.PaymentState = item.NotReceivedAmount < item.ReceivableAmount ? "部分回款" : "未回款";
                    }

                    //删除新装回款表里的数据
                    foreach (var item in queryInstallPayment)
                    {
                        item.UpdateTime = DateTime.Now;
                        item.Updater = updater;
                        item.IsDeleted = true;
                    }
                }
                #endregion
                #region 使用回款表后，需要走的逻辑
                ////将入账查询表中该入帐单的车辆数据查出来
                //var queryCollectionList = await _context.Collection.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();
                //// 如果当前回款表中存在已经被审核的数据时是不能取消审核
                //if (queryCollectionList.Any(x => x.CheckStatus == "已审核"))
                //{
                //    return false;
                //}
                //_context.Collection.RemoveRange(queryCollectionList);

                //var feeType = queryIndustryCustomerMessage.Select(x => x.FeeType).FirstOrDefault();
                //if (feeType == "服务费")
                //{
                //    //将服务费收款记录表中该入帐单的车辆数据查出来
                //    var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();

                //    //如果当前客户在服务费收款表中存在已经被审核的车辆时是不能取消审核
                //    if (!queryServiceFeeRecords.Any(x => x.CheckStatus == "已审核"))
                //    {
                //        _context.ServiceFeeRecords.RemoveRange(queryServiceFeeRecords);
                //    }
                //}
                //else if (feeType == "安装费")
                //{
                //    //将新装回款表中该入帐单的车辆数据查出来
                //    var queryInstallPayment = await _context.InstallPayment.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();

                //    //如果当前客户在新装回款里存在已经被审核的车辆时是不能取消审核
                //    if (!queryInstallPayment.Any(x => x.CheckStatus == "已审核"))
                //    {
                //        _context.InstallPayment.RemoveRange(queryInstallPayment);
                //    }
                //}
                #endregion

                //将行业信息表的状态进行更改
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = DateTime.Now;
                    ent.EntryAuditState = "已入账,未审核";
                    ent.DetailAuditState = "金额未审核";
                    ent.EntryAuditStateRemarks = " ";
                }

                //修改行业客户信息表的数据
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                boolFlag=await _context.SaveChangesAsync() > 0;
                transaction.Commit();
             }
            return boolFlag;
        }

        /// <summary>
        /// 行业客户入账审核-批量审核操作
        /// </summary>
        /// <param name="gpsDataList">要审核的Gps数据</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> BatchAuditArray(List<IndustryCustomerRecordedFilters> gpsDataList, string updater)
        {
            var boolFlag = false;

            var industryCustomerAccountIdArray = gpsDataList.Select(x => x.IndustryCustomerAccountId).ToArray();

            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && industryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId) && x.EntryAuditState == "已入账,未审核");

            var basicinformationIds = queryIndustryCustomerMessage.Select(x => x.BasicinformationId).ToList();
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.Id));
            var queryList = (from m in queryIndustryCustomerMessage
                             join b in queryBasicInformation on m.BasicinformationId equals b.Id
                             select new CollectionEntity
                             {
                                 BasicInformationId = m.BasicinformationId,
                                 CostomerUnit = b.CostomerUnit,
                                 MotorCade = m.MotorCade,
                                 CarNum = m.CarNum,
                                 CarNum_query = m.CarNum == null ? "" : Regex.Replace(m.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                                 SelfMadeNumber = m.SelfMadeNumber,
                                 TerminalID = m.TerminalID,
                                 EntryBusiness = m.EntryBusiness,
                                 FirstSigner = m.FirstSigner,
                                 FirstSigningTime = m.FirstSigningTime,
                                 ReceivableAmount = m.ReceivablesMoney,
                                 EntryAmount = m.Money,
                                 EntryDate = m.EntryTime,
                                 EntryType = m.EntryType,
                                 CostType = m.FeeType,
                                 NextTimePayDate = m.ServiceEndTime,
                                 ThisTimePayDate = m.ServiceBeginTime,
                                 Remarks = m.Remarks,
                                 CreateDateTime = m.CreateDateTime,
                                 Creator = m.Creator,
                                 Updater = m.Updater,
                                 UpdateTime = m.UpdateTime,
                                 IsDeleted = m.IsDeleted,
                                 InstallAccountId = m.InstallAccountId,
                                 EquipmentName = b.EquipmentName,
                                 InstallDate = b.InstallDate,
                                 DepartmentId = b.DepartmentId,
                                 DepartmentName = b.DepartmentName,
                                 BusinessId = b.BusinessId,
                                 Business = b.Business,
                                 EntryBusinessId = m.EntryBusinessId,
                                 FirstSignerId = b.FirstSignerId,
                                 MarketFee = b.MarketFee,
                                 InstallId = b.InstallId,
                                 IndustryCustomerAccountId = m.IndustryCustomerAccountId,
                                 InstallFee = m.InstallFee,
                                 PreferentialAmount = m.PreferentialAmount,
                                 PreferentialMonths = m.PreferentialMonths,
                             }).ToList();

            var costomerUnitList = queryList.Select(x => x.CostomerUnit).ToList();
            var carNumList = queryList.Select(x => x.CarNum).ToList();
            var terminalIDList = queryList.Select(x => x.TerminalID).ToList();
            var installAccountIdList = queryList.Select(x => x.InstallAccountId).ToList();

            var queryServiceFeeRecordsList = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.BasicInformationId)).ToList();
            var queryInstallPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && basicinformationIds.Contains(x.BasicInformationId)).ToList();
            var queryInstallAccountList = _context.InstallAccount.Where(x => !x.IsDeleted && installAccountIdList.Contains(x.Id)).ToList();

            using (var transaction = _context.Database.BeginTransaction())
            {
                foreach (var collection in queryList)
                {
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    collection.OldId = Guid.NewGuid().ToString("N"); //回款表的 OldId，是 ServiceFeeRecords 或是 InstallPayment 的表Id
                    #endregion
                    var basicInformation = queryBasicInformation.FirstOrDefault(x => x.Id == collection.BasicInformationId);
                    if (collection.CostType == "服务费")
                    {
                        var serviceFeeRecords = queryServiceFeeRecordsList.Where(x => collection.BasicInformationId == x.BasicInformationId).OrderByDescending(x => x.EntryDate).FirstOrDefault();
                        var installPayment = queryInstallPaymentList.Where(x => collection.BasicInformationId == x.BasicInformationId).OrderByDescending(x => x.EntryDate).FirstOrDefault();
                        AddServiceFeeRecords(collection, serviceFeeRecords, installPayment);
                    }
                    else if (collection.CostType == "安装费")
                    {
                        //添加新装回款记录
                        AddInstallPayment(collection);
                        //更新新装挂账记录为已收款
                        var installAccount = queryInstallAccountList.FirstOrDefault(x => x.Id == collection.InstallAccountId);
                        if (installAccount != null)
                        {
                            UpdaterInstallAccount(installAccount, collection, updater);
                        }
                    }
                }

                var currentTime = DateTime.Now;
                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = currentTime;
                    ent.EntryAuditState = "已审核";
                    ent.DetailAuditState = "未审核";
                    ent.EntryAuditStateRemarks = "该客户于" + string.Format("{0:g}", currentTime) + "由" + updater + "已审核";
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 行业客户入账审核-退回操作说明
        /// </summary>
        /// <param name="entryAuditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> BouncedExplainAsync(string entryAuditStateRemarks, string industryCustomerAccountId, string updater)
        {
            var userId = string.Empty;
            var feeType = string.Empty;
            var message = string.Empty;
            var entryTime = string.Empty;
            decimal entryMoney = 0;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var updateTime = DateTime.Now;
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId.Equals(industryCustomerAccountId)).ToList();
                if (queryIndustryCustomerMessage.Any())
                {
                    var first = queryIndustryCustomerMessage.First();
                    userId = first.EntryBusinessId;
                    feeType = first.FeeType;
                    entryTime = first.EntryTime?.ToString("yyyy-MM-dd");
                    entryMoney = first.EntryMoney ?? 0;

                    message = first.CarType == "个人车辆"
                        ? string.Join(",", queryIndustryCustomerMessage.Select(x => x.CarNum))
                        : first.CostomerUnit;
                }

                var queryIndustryRecordedDetails = _context.IndustryRecordedDetails.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId.Equals(industryCustomerAccountId)).ToList();
                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = updateTime;
                    ent.EntryAuditState = "退回";
                    ent.EntryAuditStateRemarks = "理由：" + entryAuditStateRemarks +"," + updater + "在" + string.Format("{0:g}", updateTime) + "退回该数据" ;
                }
                foreach (var industryRecordedDetails in queryIndustryRecordedDetails)
                {
                    industryRecordedDetails.IsDeleted = true;
                    industryRecordedDetails.Updater = updater;
                    industryRecordedDetails.UpdateTime = updateTime;
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                _context.IndustryRecordedDetails.UpdateRange(queryIndustryRecordedDetails);

                transaction.Commit();
            }

            var result =  await _context.SaveChangesAsync() > 0;

            if (result && userId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (user != null)
                {
                    var extUserBinding = await _context.ExtUserBindings.FirstOrDefaultAsync(x => !x.IsDeleted && x.LocalUserId == user.Id);
                    if (extUserBinding != null && extUserBinding.Subject.IsNotBlank())
                    {
                        var payload = new
                        {
                            applyType = "OA入账申请退回提醒",
                            approver = updater,
                            applyName = feeType,
                            rejectTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            rejectReason = entryAuditStateRemarks
                        };

                        var request = new WeappSubscribeSendRequest
                        {
                            BizCode = "APPLICATION_REJECT_NOTICE",
                            ToKeycloakUserId = extUserBinding.Subject,
                            Payload = payload
                        };

                        await _weappSubscribeNotifyClient.SendAsync(request);
                    }

                    string notificationType = "EntryBounced";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                    {
                        await _notificationConfigService.SendNotificationError(config, notificationType);
                    }
                    else
                    {
                        var sendMessage = config.MessageTemplate?
                                    .Replace("{FeeType}", feeType ?? "")
                                    .Replace("{EntryMoney}", entryMoney.ToString() ?? "")
                                    .Replace("{EntryTime}", entryTime ?? "")
                                    .Replace("{EntryAuditStateRemarks}", entryAuditStateRemarks ?? "");
                        await _notificationConfigService.SendNotificationToUserAsync(config, sendMessage, user.RealName, user.Id);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 行业客户入账分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters)
        {
            var queryIndustryCustomerMessage = QueryFilterData(filters);
            var queryOneStop =await OneStopQueryFilterData(filters);

            List<IndustryCustomerMessageEntity> IndustryCustomerMessageEntityList =await queryIndustryCustomerMessage.ToListAsync();
            List<IndustryCustomerMessageDto> OneStopList = queryOneStop;

            if (filters.CarNum.IsNotBlank())
            {
                IndustryCustomerMessageEntityList = IndustryCustomerMessageEntityList.Where(x => x.CarNum.Contains(filters.CarNum)).ToList();
                OneStopList = OneStopList.Where(x => x.CarNumString.Contains(filters.CarNum)).ToList();
            }

            var query = (from m in IndustryCustomerMessageEntityList
                         select new IndustryCustomerMessageDto
                         {
                             Id = m.Id,
                             CostomerUnit = m.CostomerUnit,
                             CustomerUnit = m.CostomerUnit,
                             IsNotInvoiceStr = m.IsNotInvoice == true ? "是" : "否",
                             FeeType = m.FeeType,
                             EntryType = m.EntryType,
                             EntryTime = m.EntryTime,
                             ServiceEndTime = m.ServiceEndTime,
                             BelongingBusiness = m.EntryBusiness,
                             EntryAuditState = m.EntryAuditState,
                             EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                             DetailAuditState = m.DetailAuditState,
                             CostomerType = m.CostomerType,
                             CarType = m.CarType,
                             RealityCollectionPeople = m.RealityCollectionPeople,
                             IndustryCustomerAccountId = m.IndustryCustomerAccountId,
                             EntryRemarks = m.EntryRemarks,
                         }).ToList();

            var queryGroup = query.OrderByDescending(x=>x.EntryAuditStateRemarks).GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();
            queryGroup = queryGroup.Concat(OneStopList).ToList();

            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryGroup = queryGroup.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                }
                else
                {
                    queryGroup = queryGroup.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                }
            }
            else
            {
                queryGroup = queryGroup.OrderBy(x => x.EntryTime).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroup.Skip(skip).Take(filters.rows).ToList();

            //查询入账总金额(GPS费用加上一站式费用)
            var entryMoneySum = queryIndustryCustomerMessage.Sum(x => x.Money) + queryOneStop.Sum(x => x.EntryMoney);

            //把要统计的数据先查出来，避免在for里面每次都在所有数据里查询出相对应的数据进行统计（速度慢）
            var IndustryCustomerAccountIdArray = queryList.Select(x => x.IndustryCustomerAccountId).ToArray();
            var industryCustomerMessageList = queryIndustryCustomerMessage.Where(x => IndustryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId)).ToList();

            foreach (var item in queryList)
            {
                item.EntryMoneySum = entryMoneySum;

                if (item.CarType != "一站式")
                {
                    var queryCarCount = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId).ToList();

                    //查出该笔入帐单下的优惠总金额跟优惠总月数
                    item.PreferentialAmount = industryCustomerMessageList.Where(y => y.IndustryCustomerAccountId == item.IndustryCustomerAccountId).Sum(y => y.PreferentialAmount);
                    item.PreferentialMonths = industryCustomerMessageList.Where(y => y.IndustryCustomerAccountId == item.IndustryCustomerAccountId).Sum(y => y.PreferentialMonths);

                    //查询总入账车辆数跟入账总金额数
                    item.EntryMoney = queryCarCount.Sum(x => x.Money);
                    item.CarCount = queryCarCount.Count;
                    if (item.CarType == "个人车辆")
                    {
                        item.CarNumString = queryCarCount.Select(x => x.CarNum).ToArray().Join(",");
                    }
                }

            }

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = queryList.ToList(),
                records = queryGroup.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询条件</param>
        public async Task<string> ExportExcel(IndustryCustomerRecordedFilters filters)
        {
            var queryIndustryCustomerMessage = QueryFilterData(filters);
            var queryOneStopList = await OneStopQueryFilterData(filters);

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var queryCarCount = from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                    EntryMoney = grp.Sum(x => x.Money),
                                    grp.Key.IndustryCustomerAccountId,
                                    CarCount = grp.Count(),
                                };

            var query = await (from m in queryIndustryCustomerMessage.OrderBy(x => x.EntryTime)
                               join c in queryCarCount on m.IndustryCustomerAccountId equals c.IndustryCustomerAccountId
                               select new
                               {
                                   m.Id,
                                   m.CostomerUnit,
                                   m.FeeType,
                                   c.EntryMoney,
                                   m.EntryType,
                                   m.EntryTime,
                                   m.ServiceEndTime,
                                   m.EntryBusiness,
                                   m.EntryAuditState,
                                   m.EntryAuditStateRemarks,
                                   m.CostomerType,
                                   m.IndustryCustomerAccountId,
                                   m.CreateDateTime,
                                   m.DetailAuditState,
                                   m.EntryRemarks,
                                   c.CarCount,
                                   m.CarType,
                                   m.CarNum,
                                   m.RealityCollectionPeople,
                               }).ToListAsync();

            var queryGroup = query.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First());

            //Gps费用
            var queryData = queryGroup.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                FeeType = x.FeeType,
                CostomerType = x.CostomerType,
                EntryMoney = x.EntryMoney,
                EntryType = x.EntryType,
                EntryTime = x.EntryTime,
                ServiceEndTime = x.ServiceEndTime,
                BelongingBusiness = x.EntryBusiness,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                CarCount = x.CarCount,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                CreateDateTime = x.CreateDateTime,
                DetailAuditState = x.DetailAuditState,
                EntryRemarks = x.EntryRemarks,
                CarType = x.CarType,
                RealityCollectionPeople = x.RealityCollectionPeople,
            }).ToList();

            //将GPS费用跟一站式费用数据合并
            queryData = queryData.Concat(queryOneStopList).ToList();

            foreach (var item in queryData)
            {
                if (item.CarType == "个人车辆")
                {
                    var queryCount = query.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId).ToList();
                    item.CarNumString = queryCount.Select(x => x.CarNum).ToArray().Join(",");
                }
            }
            try
            {
                if (queryData.Count > 0)
                {

                    DataTable dt = new();
                    dt.Columns.Add("客户全称", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("客户类型", typeof(string));
                    dt.Columns.Add("回款类型", typeof(string));
                    dt.Columns.Add("入账车辆总数", typeof(string));
                    dt.Columns.Add("入账总金额（元）", typeof(string));
                    dt.Columns.Add("所属业务员", typeof(string));
                    dt.Columns.Add("实际收款人", typeof(string));
                    dt.Columns.Add("入账时间", typeof(string));
                    dt.Columns.Add("入账方式", typeof(string));
                    dt.Columns.Add("下次缴费时间", typeof(string));
                    dt.Columns.Add("入账业务员备注", typeof(string));
                    dt.Columns.Add("审核状态备注", typeof(string));

                    foreach (IndustryCustomerMessageDto ve in queryData)
                    {
                        DataRow row = dt.NewRow();
                        row["客户全称"] = ve.CostomerUnit;
                        row["车牌号"] = ve.CarNumString;
                        row["客户类型"] = ve.CostomerType;
                        row["回款类型"] = ve.FeeType;
                        row["入账车辆总数"] = ve.CarCount;
                        row["入账总金额（元）"] = ve.EntryMoney;
                        row["所属业务员"] = ve.BelongingBusiness;
                        row["实际收款人"] = ve.RealityCollectionPeople;
                        row["入账时间"] = ve.EntryTime == null ? "" : Convert.ToDateTime(ve.EntryTime).ToString("yyyy-MM-dd");
                        row["入账方式"] = ve.EntryType;
                        row["下次缴费时间"] = ve.ServiceEndTime == null ? "" : Convert.ToDateTime(ve.ServiceEndTime).ToString("yyyy-MM-dd");
                        row["入账业务员备注"] = ve.EntryRemarks;
                        row["审核状态备注"] = ve.EntryAuditStateRemarks;
                        dt.Rows.Add(row);
                    }
                    var fileName = "行业入账审核";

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
                Console.WriteLine("UploadFiles Exception: " + ex.Message);
                return "导出失败" + ex.ToString();
            }

        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private IQueryable<IndustryCustomerMessageEntity> QueryFilterData(IndustryCustomerRecordedFilters filters)
        {
            var query = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.EntryAuditState != "未入账");

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.IsNotInvoice.IsNotBlank() && filters.IsNotInvoice != "全部")
            {
                var isNotInvoice = filters.IsNotInvoice == "是";
                query = query.Where(x => x.IsNotInvoice == isNotInvoice);
            }
            if (filters.PersonalCostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.PersonalCostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType.Equals(filters.CostomerType));
            }

            if (filters.FeeType.IsNotBlank() && filters.FeeType != "全部")
            {
                query = query.Where(x => x.FeeType.Equals(filters.FeeType));
            }

            if (filters.DetailAuditState.IsNotBlank() && filters.DetailAuditState != "全部")
            {
                if (filters.DetailAuditState == "退回")
                {
                    query = query.Where(x => x.EntryAuditState.Equals(filters.DetailAuditState));
                }
                else
                {
                    query = query.Where(x => x.DetailAuditState == filters.DetailAuditState);
                }
            }
            else
            {
                query = query.Where(x =>x.EntryAuditState != "退回" && x.DetailAuditState != "已审核");
            }

            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType == filters.EntryType);
            }

            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.EntryBusinessId == filters.BelongingBusinessId);
            }

            if (filters.RealityCollectionPeopleId.IsNotBlank())
            {
                query = query.Where(x => x.RealityCollectionPeopleId == filters.RealityCollectionPeopleId);
            }

            if (filters.StartEntryTime != null)
            {
                query = query.Where(x => x.EntryTime.Value >= filters.StartEntryTime);
            }
            if (filters.EndEntryTime != null)
            {
                query = query.Where(x => x.EntryTime.Value <= filters.EndEntryTime);
            }

            return query;
        }

        /// <summary>
        /// 查询过滤(一站式)
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private async Task<List<IndustryCustomerMessageDto>> OneStopQueryFilterData(IndustryCustomerRecordedFilters filters)
        {
            var query = await GetOneStopData();

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit)).ToList();
            }
            if (filters.IsNotInvoice.IsNotBlank() && filters.IsNotInvoice != "全部")
            {
                query = query.Where(x => x.IsNotInvoiceStr == filters.IsNotInvoice).ToList();
            }
            if (filters.PersonalCostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.PersonalCostomerUnit)).ToList();
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType.Equals(filters.CostomerType)).ToList();
            }

            if (filters.FeeType.IsNotBlank() && filters.FeeType != "全部")
            {
                query = query.Where(x => x.FeeType.Equals(filters.FeeType)).ToList();
            }

            if (filters.DetailAuditState.IsNotBlank() && filters.DetailAuditState != "全部")
            {
                if (filters.DetailAuditState == "未审核")
                {
                    filters.DetailAuditState = "已入账,未审核";
                }
                query = query.Where(x => x.EntryAuditState == filters.DetailAuditState).ToList();
            }
            else
            {
                query = query.Where(x => x.EntryAuditState != "已审核").ToList();
            }

            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType == filters.EntryType).ToList();
            }

            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId).ToList();
            }

            if (filters.RealityCollectionPeopleId.IsNotBlank())
            {
                query = query.Where(x => x.RealityCollectionPeopleId == filters.RealityCollectionPeopleId).ToList();
            }

            if (filters.StartEntryTime != null)
            {
                query = query.Where(x => x.EntryTime.Value >= filters.StartEntryTime).ToList();
            }
            if (filters.EndEntryTime != null)
            {
                query = query.Where(x => x.EntryTime.Value <= filters.EndEntryTime).ToList();
            }

            return query;
        }

        /// <summary>
        /// 查询一站式六个表的数据，并将数据进行合并
        /// </summary>
        /// <returns></returns>
        public async Task<List<IndustryCustomerMessageDto>> GetOneStopData()
        {
            var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();
            var queryOneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();
            var queryOneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();
            var queryOneStopInSuranceList = await _context.OneStopInSurance.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();
            var idArray = queryOneStopInSuranceList.Select(x => x.Id).ToArray();
            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && idArray.Contains(x.OneStopinSuranceId)).ToListAsync();
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && (x.RecordedState == "已审核" || x.RecordedState == "已入账,未审核")).ToListAsync();

            var oneStopAnnualAuditList = OneStopAnnualAuditConverted(queryOneStopAnnualAuditList);
            var oneStopAnnualDetectionList = OneStopAnnualDetectionConverted(queryOneStopAnnualDetectionList);
            var oneStopInSuranceList = OneStopInSuranceConverted(queryOneStopInSuranceList, queryOneStopinSurancePurchaseTypesList);
            var oneStopBusinessLicenseList = OneStopBusinessLicenseConverted(queryOneStopBusinessLicenseList);
            var oneStopTransferList = OneStopTransferConverted(queryOneStopTransferList);
            var oneStopQualificationList = OneStopQualificationConverted(queryOneStopQualificationList);
            
            //将一站式服务的表合并起来
            var query = oneStopAnnualDetectionList.Concat(oneStopAnnualAuditList).ToList();
            query = query.Concat(oneStopBusinessLicenseList).ToList();
            query = query.Concat(oneStopInSuranceList).ToList();
            query = query.Concat(oneStopQualificationList).ToList();
            query = query.Concat(oneStopTransferList).ToList();

            return query;
        }

        /// <summary>
        /// 将一站式年审的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopAnnualAuditList">一站式年审数据集合</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopAnnualAuditConverted(List<OneStopAnnualAuditEntity> queryOneStopAnnualAuditList)
        {
            var queryOneStopAnnualAuditGroupByList = queryOneStopAnnualAuditList.GroupBy(x => x.BatchRecordedId).Select(x => x.FirstOrDefault()).ToList();

            var oneStopAnnualAuditList = queryOneStopAnnualAuditGroupByList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式年审",
                IsNotInvoiceStr =  "否",
                FeeType = "年审",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.BatchRecordedId,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
            }).ToList();

            foreach(var item in oneStopAnnualAuditList)
            {
                var query = queryOneStopAnnualAuditList.Where(x => x.BatchRecordedId == item.IndustryCustomerAccountId).ToList();

                item.CarNumString = query.Select(x => x.CarNum).Join(",");
                item.CarCount = query.Count;
                item.EntryMoney = query.Sum(x => x.AnnualAuditFees);
            }

            return oneStopAnnualAuditList;
        }

        /// <summary>
        /// 将一站式年检的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopAnnualAuditList">一站式年检数据集合</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopAnnualDetectionConverted(List<OneStopAnnualDetectionEntity> queryOneStopAnnualAuditList)
        {
            var oneStopAnnualAuditList = queryOneStopAnnualAuditList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式年检",
                IsNotInvoiceStr = "否",
                FeeType = "年检",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                EntryMoney = m.DetectionFees,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.Id,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                CarCount = 1,
                CarNumString = m.CarNum,
            }).ToList();

            return oneStopAnnualAuditList;
        }

        /// <summary>
        /// 将一站式工商营业执照的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopBusinessLicenseList">一站式年审数据集合</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopBusinessLicenseConverted(List<OneStopBusinessLicenseEntity> queryOneStopBusinessLicenseList)
        {
            var oneStopBusinessLicenseList = queryOneStopBusinessLicenseList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式工商营业执照",
                IsNotInvoiceStr = "否",
                FeeType = "工商营业执照",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                EntryMoney = m.BusinessLicenseFees,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.Id,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                CarCount = 1,
                CarNumString = m.CarNum,
            }).ToList();

            return oneStopBusinessLicenseList;
        }

        /// <summary>
        /// 将一站式保险的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopInSuranceSingleList">一站式保险数据集合</param>
        /// <param name="queryOneStopinSurancePurchaseTypesList">保险购买种类数据</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopInSuranceConverted(List<OneStopInSuranceEntity> queryOneStopInSuranceSingleList, List<OneStopinSurancePurchaseTypesEntity> queryOneStopinSurancePurchaseTypesList)
        {
            var oneStopInSuranceSingleList = queryOneStopInSuranceSingleList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式保险",
                IsNotInvoiceStr = "否",
                FeeType = "保险",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.Id,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
            }).ToList();

            foreach(var item in oneStopInSuranceSingleList)
            {
                var oneStopinSurancePurchaseTypesList = queryOneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.Id).ToList();
                var oneStopinSurancePurchaseTypesGroupByList = oneStopinSurancePurchaseTypesList.GroupBy(x => x.CarNum).Select(x => x.FirstOrDefault()).ToList();
                item.CarNumString = oneStopinSurancePurchaseTypesGroupByList.Select(x => x.CarNum).Join(",");
                item.CarCount = oneStopinSurancePurchaseTypesGroupByList.Count;
                item.EntryMoney = oneStopinSurancePurchaseTypesList.Sum(x => x.CommissionOneMoney);
            }

            return oneStopInSuranceSingleList;
        }

        /// <summary>
        /// 将一站式从业资格证的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopQualificationList">一站式年审数据集合</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopQualificationConverted(List<OneStopQualificationEntity> queryOneStopQualificationList)
        {
            var oneStopQualificationList = queryOneStopQualificationList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式从业资格证",
                IsNotInvoiceStr = "否",
                FeeType = "从业资格证",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                EntryMoney = m.Amount,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.Id,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                CarCount = 1,
                CarNumString = m.Name,
            }).ToList();

            return oneStopQualificationList;
        }

        /// <summary>
        /// 将一站式年检的数据转化为行业客户信息
        /// </summary>
        /// <param name="queryOneStopTransferList">一站式年审数据集合</param>
        /// <returns></returns>
        public static List<IndustryCustomerMessageDto> OneStopTransferConverted(List<OneStopTransferEntity> queryOneStopTransferList)
        {
            var oneStopTransferList = queryOneStopTransferList.Select(m => new IndustryCustomerMessageDto
            {
                Id = m.Id,
                CostomerUnit = "一站式过户",
                IsNotInvoiceStr = "否",
                FeeType = "过户",
                EntryType = m.EntryType,
                EntryTime = m.PurchaseDate,
                EntryMoney = m.TransferFees,
                ServiceEndTime = null,
                BelongingBusiness = m.BelongsPerson,
                BelongingBusinessId = m.BelongsPersonId,
                EntryAuditState = m.RecordedState,
                EntryAuditStateRemarks = m.EntryAuditStateRemarks,
                DetailAuditState = "",
                CostomerType = "",
                CarType = "一站式",
                RealityCollectionPeople = m.RealityCollectionPeople,
                RealityCollectionPeopleId = m.RealityCollectionPeopleId,
                IndustryCustomerAccountId = m.Id,
                EntryRemarks = m.Remarks,
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                CarCount = 1,
                CarNumString = m.CarNum,
            }).ToList();

            return oneStopTransferList;
        }

        /// <summary>
        /// 返回服务费回款生成数据是否异常
        /// </summary>
        /// <param name="carSum">车辆数</param>
        /// <param name="id">入账id</param>
        /// <returns></returns>
        public async Task<bool> GetServiceFeeRecordsDataGenerateNumberIsError(string carSum, string id)
        {
            var getBool = false;
            var query = await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == id).ToListAsync();

            if(query.Count().ToString() != carSum)
            {
                getBool = true;
            }

            return getBool;
        }

        /// <summary>
        /// 返回安装费回款生成数据是否异常
        /// </summary>
        /// <param name="carSum">车辆数</param>
        /// <param name="id">入账id</param>
        /// <returns></returns>
        public async Task<bool> GetInstallPaymentDataGenerateNumberIsError(string carSum, string id)
        {
            var getBool = false;
            var query = await _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == id).ToListAsync();

            if (query.Count().ToString() != carSum)
            {
                getBool = true;
            }

            return getBool;
        }
    }
}
