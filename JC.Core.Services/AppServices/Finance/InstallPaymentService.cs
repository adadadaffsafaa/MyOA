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
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Data.Entity.Finance;

namespace JC.Core.Services.AppServices
{
    public class InstallPaymentService : IInstallPaymentService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ICommissionService _commissionService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallPaymentService(MySQLContext context, IMapper mapper, ICommissionService commissionService)
        {
            _mapper = mapper;
            _context = context;
            _commissionService = commissionService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="InstallPayment"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallPaymentAddDto installpayment)
        {
            var entity = _mapper.Map<InstallPaymentAddDto, InstallPaymentEntity>(installpayment);
            _context.InstallPayment.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<InstallPaymentEntity>> InstallPaymentList(IEnumerable<string> ids)
        {
            var query = _context.InstallPayment.Where(u => !u.IsDeleted && ids.Contains(u.Id));
            return await query.ToListAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public InstallPaymentUpdateDto BatchEdit(IEnumerable<string> ids)
        {
            var entities = _context.InstallPayment.Where(item => ids.Contains(item.Id));
            var carNums = String.Join(",", entities.Select(b => b.CarNum).ToArray());
            InstallPaymentUpdateDto dto = new()
            {
                Ids = String.Join(",", ids),
                Remarks = "此次批量操作" + ids.Count() + "辆车;" + " 【" + carNums + "】"
            };
            return dto;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> BatchEditAsync(InstallPaymentUpdateDto dto)
        {
            var boolFlag = false;
            var BatchId = Guid.NewGuid().ToString("N");

            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.InstallPayment.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id)).ToList();
                foreach (var item in entity)
                {
                    var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                    var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                    var oldEntryAmount = item.EntryAmount; //旧入账金额
                    var oldEntryType = item.EntryType; //旧入账方式
                    var oldEntryDate = item.EntryDate; //旧入账时间
                    var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                    var oldPreferentialAmount = item.PreferentialAmount; //旧优惠金额

                    var remarks = " 【本次批量操作号为：" + BatchId + "；在" + dto.UpdateTime + "时刻，" + dto.Updater + "更新了数据，";

                    if (null != dto.FirstSigningTime)
                    {
                        item.FirstSigningTime = dto.FirstSigningTime;
                        remarks += "第一签约时间：由" + oldFirstSigningTime + "变更为" + item.FirstSigningTime + "；";
                    }

                    if (null != dto.NextTimePayDate)
                    {
                        item.NextTimePayDate = dto.NextTimePayDate;
                        remarks += "下次缴费时间：由" + oldNextTimePayDate + "变更为" + item.NextTimePayDate + "；";
                    }

                    if (null != dto.EntryAmount)
                    {
                        item.EntryAmount = dto.EntryAmount;
                        remarks += "入账金额：由" + oldEntryAmount + "变更为" + item.EntryAmount + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.EntryType))
                    {
                        item.EntryType = dto.EntryType;
                        remarks += "入账方式：由" + oldEntryType + "变更为" + item.EntryType + "；";
                    }

                    if (null != dto.EntryDate)
                    {
                        item.EntryDate = dto.EntryDate;
                        remarks += "入账时间：由" + oldEntryDate + "变更为" + item.EntryDate + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.EntryBusiness))
                    {
                        item.EntryBusiness = dto.EntryBusiness;
                        remarks += "入账业务员：由" + oldEntryBusiness + "变更为" + item.EntryBusiness + "；";
                    }

                    if (null != dto.PreferentialAmount)
                    {
                        item.PreferentialAmount = dto.PreferentialAmount;
                        remarks += "优惠金额：由" + oldPreferentialAmount + "变更为" + item.PreferentialAmount + "；";
                    }

                    item.Updater = dto.Updater;
                    item.UpdateTime = dto.UpdateTime;

                    remarks += "】";
                    item.Remarks += remarks;

                    UpdateInstallAccount(item, oldEntryAmount);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 计算单条提成
        /// </summary>
        /// <param name="installPaymentEntity">新装回款表实体</param>
        /// <param name="oldEntryAmount">该笔数据原来入账金额</param>
        /// <returns></returns>
        public void UpdateInstallAccount(InstallPaymentEntity installPaymentEntity, decimal? oldEntryAmount)
        {
            decimal? entryAmount = installPaymentEntity.EntryAmount == null ? 0 : installPaymentEntity.EntryAmount; //入账金额
            decimal? differ = entryAmount - oldEntryAmount; //新装回款记录 编辑前后入账金额差 100-200=-100  200-100=100
            decimal? realityEntryAmount = 0; //实际入账金额

            var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => u.Id == installPaymentEntity.InstallAccountId);
            if (null != installAccountEntity)
            {
                var receivedAmount = installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount; //该车已收金额
                var notReceivedAmount = installAccountEntity.InstallFee - receivedAmount - installPaymentEntity.PreferentialAmount; //[新装的安装费就是应收金额]该车还应收金额
                notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;
                if (differ >= 0) //表示当前录入的入账金额大于之前的入账金额
                {
                    realityEntryAmount = differ > notReceivedAmount ? notReceivedAmount : differ; //这部分金额相当于再次录入一笔收款金额
                }
                else
                {
                    realityEntryAmount = differ; //这个是负数了
                }

                receivedAmount += realityEntryAmount;
                notReceivedAmount = installAccountEntity.InstallFee - receivedAmount - installPaymentEntity.PreferentialAmount;

                if (notReceivedAmount == 0)
                {
                    installAccountEntity.PaymentState = "已回款";
                }
                else if (receivedAmount > 0 && notReceivedAmount > 0)
                {
                    installAccountEntity.PaymentState = "部分回款";
                }
                else if (receivedAmount == 0)
                {
                    installAccountEntity.PaymentState = "未回款";
                }

                installAccountEntity.ReceivedAmount = receivedAmount;
                installAccountEntity.NotReceivedAmount = notReceivedAmount;
                installAccountEntity.FirstSigningTime = installPaymentEntity.FirstSigningTime;
                installAccountEntity.EntryBusinessId = installPaymentEntity.EntryBusinessId;
                installAccountEntity.EntryBusiness = installPaymentEntity.EntryBusiness;
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallPaymentUpdateDto dto)
        {
            var boolFlag = false;
            decimal? oldReceivedAmount = 0;//原来挂账已收金额
            decimal? oldEntryAmount = 0;//该笔数据原来入账金额

            decimal? entryAmount = dto.EntryAmount == null ? 0 : dto.EntryAmount;
            decimal? differ = 0;
            decimal? realityEntryAmount = 0; //实际入账金额

            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.InstallPayment.FirstOrDefault(u => u.Id == dto.Id);

                oldEntryAmount = entity.EntryAmount;
                differ = entryAmount - oldEntryAmount; //新装回款记录 编辑前后入账金额差 100-200=-100  200-100=100
                entity.InstallAccountId = dto.InstallAccountId;
                entity.BasicInformationId = dto.BasicInformationId;
                entity.InstallId = dto.InstallId;
                entity.BatchId = dto.BatchId;
                entity.CostomerUnit = dto.CostomerUnit;
                entity.MotorCade = dto.MotorCade;
                entity.CarNum = dto.CarNum;
                entity.CarNum_query = dto.CarNum_query;
                entity.SelfMadeNumber = dto.SelfMadeNumber;
                entity.TerminalID = dto.TerminalID;
                entity.EquipmentName = dto.EquipmentName;
                entity.DepartmentId = dto.DepartmentId;
                entity.DepartmentName = dto.DepartmentName;
                entity.BusinessId = dto.BusinessId;
                entity.Business = dto.Business;
                entity.EntryBusinessId = dto.EntryBusinessId;
                entity.EntryBusiness = dto.EntryBusiness;
                entity.FirstSignerId = dto.FirstSignerId;
                entity.FirstSigner = dto.FirstSigner;
                entity.FirstSigningTime = dto.FirstSigningTime;
                entity.InstallDate = dto.InstallDate;
                entity.InstallFee = dto.InstallFee;
                entity.NextTimePayDate = dto.NextTimePayDate;
                entity.EntryAmount = dto.EntryAmount;
                entity.EntryDate = dto.EntryDate;
                entity.EntryType = dto.EntryType;
                entity.CostType = dto.CostType;
                entity.PreferentialAmount = dto.PreferentialAmount;
                entity.IsAbnormal = dto.IsAbnormal;
                entity.MarketFee = dto.MarketFee;
                entity.CheckStatus = dto.CheckStatus;
                entity.Remarks = dto.Remarks;
                entity.CreateDateTime = dto.CreateDateTime;
                entity.Creator = dto.Creator;
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;
                entity.IsDeleted = dto.IsDeleted;

                var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => u.BasicInformationId == dto.BasicInformationId);
                if (null != installAccountEntity)
                {
                    oldReceivedAmount = installAccountEntity.ReceivedAmount;
                    var receivedAmount = installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount; //该车已收金额
                    var notReceivedAmount = dto.InstallFee - receivedAmount - dto.PreferentialAmount; //[新装的安装费就是应收金额]该车还应收金额
                    notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;
                    if (differ >= 0)
                    {
                        realityEntryAmount = differ > notReceivedAmount ? notReceivedAmount : differ;
                    }
                    else
                    {
                        realityEntryAmount = differ;
                    }

                    receivedAmount += realityEntryAmount;
                    notReceivedAmount = dto.InstallFee - receivedAmount - dto.PreferentialAmount;

                    if (notReceivedAmount == 0)
                    {
                        installAccountEntity.PaymentState = "已回款";
                    }
                    else if (receivedAmount > 0 && notReceivedAmount > 0)
                    {
                        installAccountEntity.PaymentState = "部分回款";
                    }
                    else if (receivedAmount == 0)
                    {
                        installAccountEntity.PaymentState = "未回款";
                    }

                    installAccountEntity.ReceivedAmount = receivedAmount;
                    installAccountEntity.NotReceivedAmount = notReceivedAmount;

                    installAccountEntity.CarNum = dto.CarNum;
                    installAccountEntity.CarNum_query = dto.CarNum_query;
                    installAccountEntity.SelfMadeNumber = dto.SelfMadeNumber;
                    installAccountEntity.CostomerUnit = dto.CostomerUnit;
                    installAccountEntity.MotorCade = dto.MotorCade;
                    installAccountEntity.TerminalID = dto.TerminalID;
                    installAccountEntity.EquipmentName = dto.EquipmentName;
                    installAccountEntity.InstallDate = dto.InstallDate;
                    installAccountEntity.DepartmentId = dto.DepartmentId;
                    installAccountEntity.DepartmentName = dto.DepartmentName;
                    installAccountEntity.BusinessId = dto.BusinessId;
                    installAccountEntity.Business = dto.Business;
                    installAccountEntity.EntryBusinessId = dto.EntryBusinessId;
                    installAccountEntity.EntryBusiness = dto.EntryBusiness;
                    installAccountEntity.FirstSignerId = dto.FirstSignerId;
                    installAccountEntity.FirstSigner = dto.FirstSigner;
                    installAccountEntity.FirstSigningTime = dto.FirstSigningTime;
                    installAccountEntity.InstallFee = dto.InstallFee;
                    installAccountEntity.MarketFee = dto.MarketFee;
                    installAccountEntity.ReceivableAmount = dto.InstallFee;
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 单条取消入账
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CancelEntryAsync(string id, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var installPaymentEntity = _context.InstallPayment.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                if (null != installPaymentEntity)
                {
                    var installAccountEntity = _context.InstallAccount.FirstOrDefault(item => !item.IsDeleted && installPaymentEntity.InstallAccountId == item.Id);
                    if (null != installAccountEntity)
                    {
                        installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount + installPaymentEntity.EntryAmount + installPaymentEntity.PreferentialAmount;
                        installAccountEntity.ReceivedAmount = installAccountEntity.ReceivedAmount - installPaymentEntity.EntryAmount;
                        installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount > installAccountEntity.ReceivableAmount ? installAccountEntity.ReceivableAmount : installAccountEntity.NotReceivedAmount;
                        installAccountEntity.ReceivedAmount = installAccountEntity.ReceivedAmount < 0 ? 0 : installAccountEntity.ReceivedAmount;
                        installAccountEntity.Updater = updater;
                        installAccountEntity.UpdateTime = DateTime.Now;
                        if (installAccountEntity.NotReceivedAmount == 0)
                        {
                            installAccountEntity.PaymentState = "已回款";
                        }
                        else if (installAccountEntity.ReceivedAmount > 0 && installAccountEntity.NotReceivedAmount > 0)
                        {
                            installAccountEntity.PaymentState = "部分回款";
                        }
                        else if (installAccountEntity.ReceivedAmount == 0)
                        {
                            installAccountEntity.PaymentState = "未回款";
                        }
                        installPaymentEntity.Remarks = installPaymentEntity.Remarks + " 【在" + installAccountEntity.UpdateTime + "时刻，" + installAccountEntity.Updater + "操作了取消入账】";
                        installPaymentEntity.IsDeleted = true;
                        installPaymentEntity.Updater = updater;
                        installPaymentEntity.UpdateTime = installAccountEntity.UpdateTime;
                    }
                    else
                    {
                        var industryCustomerAccountDetails = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(item => !item.IsDeleted && installPaymentEntity.InstallAccountId == item.Id);
                        if (null != industryCustomerAccountDetails)
                        {
                            var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == industryCustomerAccountDetails.IndustryCustomerAccountId);
                            if (industryCustomerAccount != null) {
                                industryCustomerAccountDetails.Updater = updater;
                                industryCustomerAccountDetails.UpdateTime = DateTime.Now;
                                industryCustomerAccountDetails.IsEntry = false;

                                industryCustomerAccount.Updater = updater;
                                industryCustomerAccount.UpdateTime = DateTime.Now;
                                industryCustomerAccount.IsEntry = false;
                                industryCustomerAccount.CarCount += 1;
                                industryCustomerAccount.Money += industryCustomerAccountDetails.Money;

                                installPaymentEntity.Remarks = installPaymentEntity.Remarks + " 【在" + industryCustomerAccountDetails.UpdateTime + "时刻，" + industryCustomerAccountDetails.Updater + "操作了取消入账】";
                                installPaymentEntity.IsDeleted = true;
                                installPaymentEntity.Updater = updater;
                                installPaymentEntity.UpdateTime = industryCustomerAccountDetails.UpdateTime;
                            }
                        }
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
        public async Task<InstallPaymentDto> FindAsync(string id)
        {
            var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallPaymentEntity, InstallPaymentDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.InstallPayment.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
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
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.InstallPayment.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                if (null != entities && entities.Count > 0)
                {
                    var basicInformationIds = entities.Select(x => x.BasicInformationId);
                    var industryCustomerAccountIds = entities.Select(x => x.IndustryCustomerAccountId);
                    var basicInformationList = _context.BasicInformation.Where(u => !u.IsDeleted && basicInformationIds.Contains(u.Id)).ToList();
                    foreach (var entity in entities)
                    {
                        entity.CheckStatus = "已审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                        var basicInformationEntity = basicInformationList.FirstOrDefault(u => u.Id == entity.BasicInformationId);
                        if (null != basicInformationEntity)
                        {
                            JObject obj = new JObject();
                            obj["ThisTimePayDate"] = basicInformationEntity.ThisTimePayDate;
                            obj["NextTimePayDate"] = basicInformationEntity.NextTimePayDate;
                            obj["LastPayDate"] = basicInformationEntity.LastPayDate;
                            obj["MarketFee"] = basicInformationEntity.MarketFee;
                            obj["EntryBusinessId"] = basicInformationEntity.EntryBusinessId;
                            obj["EntryBusiness"] = basicInformationEntity.EntryBusiness;
                            string strdata = obj.ToString();
                            basicInformationEntity.SelfMadeNumber = entity.SelfMadeNumber;
                            basicInformationEntity.CostomerUnit = entity.CostomerUnit;
                            basicInformationEntity.TerminalID = entity.TerminalID;
                            basicInformationEntity.EquipmentName = entity.EquipmentName;
                            basicInformationEntity.InstallDate = entity.InstallDate;
                            basicInformationEntity.DepartmentId = entity.DepartmentId;
                            basicInformationEntity.DepartmentName = entity.DepartmentName;
                            basicInformationEntity.BusinessId = entity.BusinessId;
                            basicInformationEntity.Business = entity.Business;
                            basicInformationEntity.EntryBusinessId = entity.EntryBusinessId;
                            basicInformationEntity.EntryBusiness = entity.EntryBusiness;
                            basicInformationEntity.FirstSignerId = entity.FirstSignerId;
                            basicInformationEntity.FirstSigner = entity.FirstSigner;
                            basicInformationEntity.FirstSigningTime = entity.FirstSigningTime;
                            basicInformationEntity.InstallFee = entity.InstallFee;
                            basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                            basicInformationEntity.MarketFee = entity.MarketFee;
                            var str = basicInformationEntity.ModifiedContents;
                            if (basicInformationEntity.CarNum != entity.CarNum)
                                str += " 【" + DateTime.Now + "|原车牌：" + basicInformationEntity.CarNum + "|" + entity.Updater + "】";
                            if (basicInformationEntity.MotorCade != entity.MotorCade)
                                str += " 【" + DateTime.Now + "|原车队：" + basicInformationEntity.MotorCade + "|" + entity.Updater + "】";
                            basicInformationEntity.CarNum = entity.CarNum;
                            basicInformationEntity.CarNum_query = entity.CarNum_query;
                            basicInformationEntity.MotorCade = entity.MotorCade;
                            basicInformationEntity.LastPayDate = entity.EntryDate;
                            basicInformationEntity.ModifiedContents = str;
                        }

                        await _commissionService.AddCommissionOnInstallPayment(entity);
                    }

                    var installPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    var industryCustomerMessageList = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    foreach (var industryCustomerAccountId in industryCustomerAccountIds)
                    {
                        if (!string.IsNullOrWhiteSpace(industryCustomerAccountId))
                        {
                            var queryInstallPaymentCount = installPaymentList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId && x.CheckStatus != "已审核").Count();
                            var industryCustomerMessage = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId);
                            if (queryInstallPaymentCount == 0) // 在新装回款表数据中，该行业客户入账Id对应的都是已审核数据
                            {
                                foreach (var item in industryCustomerMessage)
                                {
                                    item.DetailAuditState = "已审核";
                                }
                            }
                            else if (industryCustomerMessage.FirstOrDefault().DetailAuditState != "部分未审核") // 如果明细审核状态原本就是部分未审核，不必再更新
                            {
                                foreach (var item in industryCustomerMessage)
                                {
                                    item.DetailAuditState = "部分未审核";
                                }
                            }
                        }
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CheckAsync(string id, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
                entity.CheckStatus = "已审核";
                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;
                entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                var basicInformationEntity = _context.BasicInformation.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                if (null != basicInformationEntity)
                {
                    JObject obj = new JObject();
                    obj["ThisTimePayDate"] = basicInformationEntity.ThisTimePayDate;
                    obj["NextTimePayDate"] = basicInformationEntity.NextTimePayDate;
                    obj["LastPayDate"] = basicInformationEntity.LastPayDate;
                    obj["MarketFee"] = basicInformationEntity.MarketFee;
                    obj["EntryBusinessId"] = basicInformationEntity.EntryBusinessId;
                    obj["EntryBusiness"] = basicInformationEntity.EntryBusiness;
                    basicInformationEntity.InstallPayOldContent = obj.ToString();
                    basicInformationEntity.SelfMadeNumber = entity.SelfMadeNumber;
                    basicInformationEntity.CostomerUnit = entity.CostomerUnit;
                    basicInformationEntity.TerminalID = entity.TerminalID;
                    basicInformationEntity.EquipmentName = entity.EquipmentName;
                    basicInformationEntity.InstallDate = entity.InstallDate;
                    basicInformationEntity.DepartmentId = entity.DepartmentId;
                    basicInformationEntity.DepartmentName = entity.DepartmentName;
                    basicInformationEntity.BusinessId = entity.BusinessId;
                    basicInformationEntity.Business = entity.Business;
                    basicInformationEntity.EntryBusinessId = entity.EntryBusinessId;
                    basicInformationEntity.EntryBusiness = entity.EntryBusiness;
                    basicInformationEntity.FirstSignerId = entity.FirstSignerId;
                    basicInformationEntity.FirstSigner = entity.FirstSigner;
                    basicInformationEntity.FirstSigningTime = entity.FirstSigningTime;
                    basicInformationEntity.InstallFee = entity.InstallFee;
                    basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                    basicInformationEntity.MarketFee = entity.MarketFee;
                    var str = basicInformationEntity.ModifiedContents;
                    if (basicInformationEntity.CarNum != entity.CarNum)
                        str += " 【" + DateTime.Now + "|原车牌：" + basicInformationEntity.CarNum + "|" + entity.Updater + "】";
                    if (basicInformationEntity.MotorCade != entity.MotorCade)
                        str += " 【" + DateTime.Now + "|原车队：" + basicInformationEntity.MotorCade + "|" + entity.Updater + "】";
                    basicInformationEntity.CarNum = entity.CarNum;
                    basicInformationEntity.CarNum_query = entity.CarNum_query;
                    basicInformationEntity.MotorCade = entity.MotorCade;
                    basicInformationEntity.LastPayDate = entity.EntryDate;
                    basicInformationEntity.ModifiedContents = str;
                }

                if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                {
                    var queryInstallPaymentCount = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "已审核").Count();
                    var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                    if (queryInstallPaymentCount == 0) // 在新装回款表数据中，该行业客户入账Id对应的都是已审核数据
                    {
                        foreach (var item in industryCustomerMessage)
                        {
                            item.DetailAuditState = "已审核";
                        }
                    }
                    else if (industryCustomerMessage.FirstOrDefault().DetailAuditState != "部分未审核") // 如果明细审核状态原本就是部分未审核，不必再更新
                    {
                        foreach (var item in industryCustomerMessage)
                        {
                            item.DetailAuditState = "部分未审核";
                        }
                    }
                }

                await _commissionService.AddCommissionOnInstallPayment(entity);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 批量取消审核
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> BatchCancelCheckAsync(IEnumerable<string> ids, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.InstallPayment.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                if (null != entities && entities.Count > 0)
                {
                    var industryCustomerAccountIds = entities.Select(x => x.IndustryCustomerAccountId);
                    foreach (var entity in entities)
                    {
                        entity.CheckStatus = "未审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                        await _commissionService.DelCommissionOnInstallPayment(entity);
                    }

                    var installPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    var industryCustomerMessageList = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    foreach (var industryCustomerAccountId in industryCustomerAccountIds)
                    {
                        if (!string.IsNullOrWhiteSpace(industryCustomerAccountId))
                        {
                            var queryInstallPaymentCount = installPaymentList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId && x.CheckStatus != "未审核").Count();
                            var industryCustomerMessage = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId);
                            if (queryInstallPaymentCount == 0) // 在新装回款表数据中，该行业客户入账Id对应的都是未审核数据
                            {
                                foreach (var item in industryCustomerMessage)
                                {
                                    item.DetailAuditState = "未审核";
                                }
                            }
                            else if (industryCustomerMessage.FirstOrDefault().DetailAuditState == "已审核") // 如果明细审核状态原本就是已审核，则更新明细审核状态为部分未审核
                            {
                                foreach (var item in industryCustomerMessage)
                                {
                                    item.DetailAuditState = "部分未审核";
                                }
                            }
                        }
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CancelCheckAsync(string id, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => u.Id == id);
                if (null != entity)
                {
                    var basicInformationIdEntity = await _context.BasicInformation.FirstOrDefaultAsync(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                    if (null != basicInformationIdEntity && basicInformationIdEntity.InstallPayOldContent.IsNotBlank())
                    {
                        var json = JsonConvert.DeserializeObject(basicInformationIdEntity.InstallPayOldContent);
                        JObject obj = JObject.Parse(basicInformationIdEntity.InstallPayOldContent);
                        basicInformationIdEntity.NextTimePayDate = string.IsNullOrEmpty(obj["NextTimePayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["NextTimePayDate"].ToString());
                        basicInformationIdEntity.LastPayDate = string.IsNullOrEmpty(obj["LastPayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["LastPayDate"].ToString());
                        basicInformationIdEntity.MarketFee = string.IsNullOrEmpty(obj["MarketFee"].ToString()) ? new decimal() :Convert.ToDecimal(obj["MarketFee"].ToString());
                        basicInformationIdEntity.EntryBusinessId = obj["EntryBusinessId"].ToString();
                        basicInformationIdEntity.EntryBusiness = obj["EntryBusiness"].ToString();

                    }
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    //if (entity.IndustryCustomerAccountId != null)
                    //{
                    //    var queryInstallPayment = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                    //    var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                    //    if (queryInstallPayment.Where(x => x.CheckStatus != "未审核" && x.Id != entity.Id).Count() == 0)
                    //    {
                    //        foreach (var item in industryCustomerMessage)
                    //        {
                    //            item.DetailAuditState = "未审核";
                    //        }
                    //    }
                    //    else if (industryCustomerMessage.FirstOrDefault().DetailAuditState == "已审核")
                    //    {
                    //        foreach (var item in industryCustomerMessage)
                    //        {
                    //            item.DetailAuditState = "部分未审核";
                    //        }
                    //    }
                    //}

                    if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                    {
                        var queryInstallPaymentCount = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核").Count();
                        var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                        if (queryInstallPaymentCount == 0) // 在新装回款表数据中，该行业客户入账Id对应的都是未审核数据
                        {
                            foreach (var item in industryCustomerMessage)
                            {
                                item.DetailAuditState = "未审核";
                            }
                        }
                        else if (industryCustomerMessage.FirstOrDefault().DetailAuditState == "已审核") // 如果明细审核状态原本就是已审核，则更新明细审核状态为部分未审核
                        {
                            foreach (var item in industryCustomerMessage)
                            {
                                item.DetailAuditState = "部分未审核";
                            }
                        }
                    }

                    await _commissionService.DelCommissionOnInstallPayment(entity);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(InstallPaymentFilters filters)
        {
            var resultStr = "";

            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);

            if (null != query && query.Count() > 0)
            {
                resultStr += "  入账金额合计：" + String.Format("{0:N2}", await query.Select(x => x.EntryAmount).SumAsync()) + "元；";
                resultStr += "  优惠金额合计：" + String.Format("{0:N2}", await query.Select(x => x.PreferentialAmount).SumAsync()) + "元；";
            }
            return resultStr;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallPaymentDto>> SearchAsync(InstallPaymentFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallPaymentDto>(1, 0);

            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);

            var querySelect = query.Select(x => new InstallPaymentDto
            {
                InstallAccountId = x.InstallAccountId,
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
                BatchId = x.BatchId,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                InstallFee = x.InstallFee,
                NextTimePayDate = x.NextTimePayDate,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                PreferentialAmount = x.PreferentialAmount,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                IsAbnormal = x.IsAbnormal,
                MarketFee = x.MarketFee,
                CheckStatus = x.CheckStatus,
                Remarks = x.Remarks,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted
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

            querySelect = querySelect.Skip(skip).Take(filters.rows);

            return new PagedResult<InstallPaymentDto>
            {
                rows = await querySelect.ToListAsync(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(InstallPaymentFilters filters)
        {
            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);

            var queryData = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("审核状态", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
            dt.Columns.Add("安装业务员", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("安装费", typeof(string));
            dt.Columns.Add("入账金额", typeof(string));
            dt.Columns.Add("入账时间", typeof(string));
            dt.Columns.Add("入账方式", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("优惠金额", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("备注", typeof(string));

            foreach (InstallPaymentEntity ve in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["审核状态"] = ve.CheckStatus;
                row["单位名称"] = ve.CostomerUnit;
                row["隶属车队"] = ve.MotorCade;
                row["车牌号"] = ve.CarNum;
                row["自编号"] = ve.SelfMadeNumber;
                row["车载号"] = ve.TerminalID;
                row["设备名称"] = ve.EquipmentName;
                row["安装业务员"] = ve.Business;
                row["入账业务员"] = ve.EntryBusiness;
                row["第一签约人"] = ve.FirstSigner;
                row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                row["安装费"] = ve.InstallFee;
                row["入账金额"] = ve.EntryAmount;
                row["入账时间"] = ve.EntryDate == null ? "" : Convert.ToDateTime(ve.EntryDate).ToString("yyyy-MM-dd");
                row["入账方式"] = ve.EntryType;
                row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                row["优惠金额"] = ve.PreferentialAmount;
                row["市场费"] = ve.MarketFee;
                row["备注"] = ve.Remarks;

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务新装回款查询资料.xls";
            //引用样式
            ExcelHelper eh = new(path);
            var sheetname = "财务新装回款查询资料";//title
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
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<InstallPaymentEntity> QueryFilterData(InstallPaymentFilters filters)
        {
            var query = from i in _context.InstallPayment
                        join b in _context.InstallAccount on i.InstallAccountId equals b.Id
                        where !i.IsDeleted && !b.IsDeleted
                        select i;

            if (filters.CheckStatus.IsNotBlank())
            {
                query = query.Where(x => x.CheckStatus == filters.CheckStatus);
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.MotorCade.IsNotBlank())
            {
                query = query.Where(x => x.MotorCade != null && x.MotorCade.Contains(filters.MotorCade));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.SelfMadeNumber.IsNotBlank())
            {
                query = query.Where(x => x.SelfMadeNumber != null && x.SelfMadeNumber.Contains(filters.SelfMadeNumber));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentName != null && x.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.EntryBusinessId == filters.EntryBusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.StartEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            if (filters.EntryAmount > 0)
            {
                query = query.Where(x => x.EntryAmount == filters.EntryAmount);
            }
            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType == filters.EntryType);
            }
            if (filters.IndustryCustomerAccountId.IsNotBlank() && filters.IndustryCustomerAccountId != "undefined")
            {
                query = query.Where(x => x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.EntryBusinessId != null && filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }

            return query;
        }

        public async Task<InstallPaymentUpdateDto> FindUpdateDtoAsync(string id)
        {
            var entity = await _context.InstallPayment.FirstOrDefaultAsync(item => item.Id == id);
            var dto = _mapper.Map<InstallPaymentEntity, InstallPaymentDto>(entity);
            var updatedto = _mapper.Map<InstallPaymentDto, InstallPaymentUpdateDto>(dto);
            var basicInformationIdEntity = await _context.BasicInformation.FirstOrDefaultAsync(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
            if (null != basicInformationIdEntity && basicInformationIdEntity.InstallPayOldContent.IsNotBlank())
            {
                JObject obj = JObject.Parse(basicInformationIdEntity.InstallPayOldContent);
                updatedto.OldNextTimePayDate = string.IsNullOrEmpty(obj["NextTimePayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["NextTimePayDate"].ToString());
                updatedto.OldLastPayDate = string.IsNullOrEmpty(obj["LastPayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["LastPayDate"].ToString());
            }
            return updatedto;
        }

        public async Task<bool> BackCheckAsync(InstallPaymentUpdateDto dto, string updater)
        {

            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);
                if (null != entity)
                {
                    var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                    if (null != basicInformationIdEntity)
                    {
                        basicInformationIdEntity.NextTimePayDate = dto.OldNextTimePayDate;
                        basicInformationIdEntity.LastPayDate = dto.OldLastPayDate;
                    }
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    if (entity.IndustryCustomerAccountId != null)
                    {
                        var queryInstallPayment = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                        var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                        if (queryInstallPayment.Where(x => x.CheckStatus != "未审核" && x.Id != entity.Id).Count() == 0)
                        {
                            foreach (var item in industryCustomerMessage)
                            {
                                item.DetailAuditState = "未审核";
                            }
                        }
                        else if (industryCustomerMessage.FirstOrDefault().DetailAuditState == "已审核")
                        {
                            foreach (var item in industryCustomerMessage)
                            {
                                item.DetailAuditState = "部分未审核";
                            }
                        }
                    }

                    await _commissionService.DelCommissionOnInstallPayment(entity);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }
    }
}
