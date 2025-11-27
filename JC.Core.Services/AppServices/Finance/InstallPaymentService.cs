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
using JC.Core.Models.Finance;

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

            //去掉客户名称中的空格、回车、tab以及空行
            entity.CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");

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
        /// 根据id集获取回款表数据
        /// </summary>
        /// <param name="ids">回款表id集</param>
        /// <returns></returns>
        public async Task<List<CollectionEntity>> InstallCollectionList(IEnumerable<string> ids)
        {
            var query = _context.Collection.Where(u => !u.IsDeleted && ids.Contains(u.Id));
            return await query.ToListAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public InstallPaymentUpdateDto BatchEdit(IEnumerable<string> ids)
        {
            #region 使用回款表后，需要删掉的
            var entities = _context.InstallPayment.Where(item => ids.Contains(item.Id));
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var entities = _context.Collection.Where(item => ids.Contains(item.Id));
            #endregion
            var carNums = string.Join(",", entities.Select(b => b.CarNum).ToArray());
            InstallPaymentUpdateDto dto = new()
            {
                Ids = string.Join(",", ids),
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
            var batchId = Guid.NewGuid().ToString("N");

            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var installPaymentList = _context.InstallPayment.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id)).ToList();
                #endregion
                #region 使用回款表后，经测试使用无Bug问题后，再删除
                //var installPaymentList = GetInstallPaymentListByCollectionIds(dto.Ids);
                #endregion
                #region 使用回款表，经测试使用无Bug问题后，再删除
                foreach (var item in installPaymentList)
                {
                    var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                    var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                    var oldEntryAmount = item.EntryAmount; //旧入账金额
                    var oldEntryType = item.EntryType; //旧入账方式
                    var oldEntryDate = item.EntryDate; //旧入账时间
                    var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                    var oldPreferentialAmount = item.PreferentialAmount; //旧优惠金额

                    var remarks = " 【本次批量操作号为：" + batchId + "；在" + dto.UpdateTime + "时刻，" + dto.Updater + "更新了数据，";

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

                    #region 使用回款表后，需要删掉的
                    UpdateInstallAccount(item, oldEntryAmount);
                    #endregion
                }
                #endregion
                #region 使用回款表后，需要走的逻辑
                //BatchEditCollection(dto, batchId);
                #endregion

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 根据回款表id集获取新装回款数据
        /// </summary>
        /// <param name="ids">回款表id集</param>
        /// <returns></returns>
        public IQueryable<InstallPaymentEntity> GetInstallPaymentListByCollectionIds(string ids)
        {
            var oldIdList = _context.Collection.Where(u => !u.IsDeleted && ids.Contains(u.Id)).Select(x=>x.OldId).ToList();

            return _context.InstallPayment.Where(u => !u.IsDeleted && oldIdList.Contains(u.Id));
        }

        /// <summary>
        /// 批量编辑回款表数据
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="batchId">批量Id</param>
        public void BatchEditCollection(InstallPaymentUpdateDto dto, string batchId)
        {
            var collectionList = _context.Collection.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id)).ToList();
            foreach (var item in collectionList)
            {
                var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                var oldEntryAmount = item.EntryAmount; //旧入账金额
                var oldEntryType = item.EntryType; //旧入账方式
                var oldEntryDate = item.EntryDate; //旧入账时间
                var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                var oldPreferentialAmount = item.PreferentialAmount; //旧优惠金额

                var remarks = " 【本次批量操作号为：" + batchId + "；在" + dto.UpdateTime + "时刻，" + dto.Updater + "更新了数据，";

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
        }

        /// <summary>
        /// 更新新装挂账数据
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
        /// 更新新装挂账数据
        /// </summary>
        /// <param name="collectionEntity">回款表实体</param>
        /// <param name="oldEntryAmount">该笔数据原来入账金额</param>
        public void UpdateInstallAccount(CollectionEntity collectionEntity, decimal? oldEntryAmount)
        {
            decimal? entryAmount = collectionEntity.EntryAmount == null ? 0 : collectionEntity.EntryAmount; //入账金额
            decimal? differ = entryAmount - oldEntryAmount; //新装回款记录 编辑前后入账金额差 100-200=-100  200-100=100
            decimal? realityEntryAmount = 0; //实际入账金额

            var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => u.Id == collectionEntity.InstallAccountId);
            if (null != installAccountEntity)
            {
                var receivedAmount = installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount; //该车已收金额
                var notReceivedAmount = installAccountEntity.InstallFee - receivedAmount - collectionEntity.PreferentialAmount; //[新装的安装费就是应收金额]该车还应收金额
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
                notReceivedAmount = installAccountEntity.InstallFee - receivedAmount - collectionEntity.PreferentialAmount;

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
                installAccountEntity.FirstSigningTime = collectionEntity.FirstSigningTime;
                installAccountEntity.EntryBusinessId = collectionEntity.EntryBusinessId;
                installAccountEntity.EntryBusiness = collectionEntity.EntryBusiness;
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

            decimal? entryAmount = dto.EntryAmount == null ? 0 : dto.EntryAmount;
            decimal? differ = 0;
            decimal? realityEntryAmount = 0; //实际入账金额

            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                UpdataInstallPayment(dto, entryAmount, out differ);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //dto.Id = UpdateCollection(dto, entryAmount, out differ);
                //UpdataInstallPayment(dto);
                #endregion

                var installAccountEntity = _context.InstallAccount.FirstOrDefault(u => u.BasicInformationId == dto.BasicInformationId);
                if (null != installAccountEntity)
                {
                    UpdateInstallAccount(dto, out oldReceivedAmount, differ, out realityEntryAmount, installAccountEntity);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 更新新装回款数据
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="entryAmount">入账金额</param>
        /// <param name="differ">编辑前后入账金额差</param>
        private void UpdataInstallPayment(InstallPaymentUpdateDto dto, decimal? entryAmount, out decimal? differ)
        {
            var entity = _context.InstallPayment.FirstOrDefault(u => u.Id == dto.Id);

            decimal? oldEntryAmount = entity.EntryAmount; //该笔数据原来入账金额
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
        }

        /// <summary>
        /// 更新回款表数据
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="entryAmount">入账金额</param>
        /// <param name="differ">编辑前后入账金额差</param>
        public string UpdateCollection(InstallPaymentUpdateDto dto, decimal? entryAmount, out decimal? differ)
        {
            var entity = _context.Collection.FirstOrDefault(u => u.Id == dto.Id);

            decimal? oldEntryAmount = entity.EntryAmount; //该笔数据原来入账金额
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

            return entity.OldId;
        }

        /// <summary>
        /// 更新新装回款数据
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="entryAmount">入账金额</param>
        /// <param name="differ">编辑前后入账金额差</param>
        private void UpdataInstallPayment(InstallPaymentUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Id))
            {
                var entity = _context.InstallPayment.FirstOrDefault(u => u.Id == dto.Id);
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
            }
        }
        
        /// <summary>
        /// 更新新装挂账数据
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="oldReceivedAmount">原来挂账已收金额</param>
        /// <param name="differ">编辑前后入账金额差</param>
        /// <param name="realityEntryAmount">实际入账金额</param>
        /// <param name="installAccountEntity">新装挂账数据</param>
        private static void UpdateInstallAccount(InstallPaymentUpdateDto dto, out decimal? oldReceivedAmount, decimal? differ, out decimal? realityEntryAmount, InstallAccountEntity installAccountEntity)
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
                var updateTime = DateTime.Now;
                #region 使用回款表后，需要删掉的
                var installPaymentEntity = _context.InstallPayment.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var installPaymentEntity = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == id);
                #endregion
                if (null != installPaymentEntity)
                {
                    var installAccountEntity = _context.InstallAccount.FirstOrDefault(item => !item.IsDeleted && installPaymentEntity.InstallAccountId == item.Id);
                    if (null != installAccountEntity)
                    {
                        installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount + installPaymentEntity.EntryAmount + installPaymentEntity.PreferentialAmount;
                        installAccountEntity.ReceivedAmount -= installPaymentEntity.EntryAmount;
                        installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount > installAccountEntity.ReceivableAmount ? installAccountEntity.ReceivableAmount : installAccountEntity.NotReceivedAmount;
                        installAccountEntity.ReceivedAmount = installAccountEntity.ReceivedAmount < 0 ? 0 : installAccountEntity.ReceivedAmount;
                        installAccountEntity.Updater = updater;
                        installAccountEntity.UpdateTime = updateTime;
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
                                industryCustomerAccountDetails.UpdateTime = updateTime;
                                industryCustomerAccountDetails.IsEntry = false;

                                industryCustomerAccount.Updater = updater;
                                industryCustomerAccount.UpdateTime = updateTime;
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
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //CancelInstallPaymentEntry(installPaymentEntity.OldId, updater, updateTime);
                    #endregion
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 取消新装回款表入账数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="updater">操作人</param>
        /// <param name="updateTime">操作时间</param>
        public void CancelInstallPaymentEntry(string id, string updater, DateTime updateTime)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var installPaymentEntity = _context.InstallPayment.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                if (null != installPaymentEntity)
                {
                    installPaymentEntity.Remarks = installPaymentEntity.Remarks + " 【在" + updateTime + "时刻，" + updater + "操作了取消入账】";
                    installPaymentEntity.IsDeleted = true;
                    installPaymentEntity.Updater = updater;
                    installPaymentEntity.UpdateTime = updateTime;
                }
            }
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallPaymentDto> FindAsync(string id)
        {
            #region 使用回款表后，需要删掉的
            var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallPaymentEntity, InstallPaymentDto>(entity);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var entity = await _context.Collection.FirstOrDefaultAsync(u => u.Id == id);
            //var dto = _mapper.Map<CollectionEntity, InstallPaymentDto>(entity);
            #endregion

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
            var updateTime = DateTime.Now;
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var entities = _context.InstallPayment.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var entities = _context.Collection.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                #endregion

                if (null != entities && entities.Count > 0)
                {
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //var oldIds = entities.Select(x => x.OldId);
                    //BatchCheckInstallPayment(oldIds, updater, updateTime);
                    #endregion
                    var basicInformationIds = entities.Select(x => x.BasicInformationId);
                    var industryCustomerAccountIds = entities.Select(x => x.IndustryCustomerAccountId);
                    var basicInformationList = _context.BasicInformation.Where(u => !u.IsDeleted && basicInformationIds.Contains(u.Id)).ToList();

                    //查找续费证明集合
                    var gpsRenewalProveList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "未回款" && basicInformationIds.Contains(x.BasicInformationId)).ToList();

                    var carNumArrays = basicInformationList.Select(x => x.CarNum);
                    var installIdArrays = basicInformationList.Select(x => x.InstallId);
                    var queryBasicInformationList = await _context.BasicInformation.Where(u => !u.IsDeleted && carNumArrays.Contains(u.CarNum) && installIdArrays.Contains(u.InstallId)).ToListAsync();
                    foreach (var entity in entities)
                    {
                        entity.CheckStatus = "已审核";
                        entity.Updater = updater;
                        entity.UpdateTime = updateTime;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                        var basicInformation = basicInformationList.FirstOrDefault(u => u.Id == entity.BasicInformationId);
                        if (null != basicInformation)
                        {
                            JObject obj = FillJObject(basicInformation);
                            basicInformation.InstallPayOldContent = obj.ToString();
                            basicInformation.SelfMadeNumber = entity.SelfMadeNumber;
                            basicInformation.CostomerUnit = entity.CostomerUnit;
                            basicInformation.EquipmentName = entity.EquipmentName;
                            basicInformation.InstallDate = entity.InstallDate;
                            basicInformation.DepartmentId = entity.DepartmentId;
                            basicInformation.DepartmentName = entity.DepartmentName;
                            basicInformation.BusinessId = entity.BusinessId;
                            basicInformation.Business = entity.Business;
                            basicInformation.EntryBusinessId = entity.EntryBusinessId;
                            basicInformation.EntryBusiness = entity.EntryBusiness;
                            basicInformation.FirstSignerId = entity.FirstSignerId;
                            basicInformation.FirstSigner = entity.FirstSigner;
                            basicInformation.FirstSigningTime = entity.FirstSigningTime;
                            //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                            if (entity.NextTimePayDate > basicInformation.NextTimePayDate)
                            {
                                basicInformation.NextTimePayDate = entity.NextTimePayDate;
                            }
                            basicInformation.MarketFee = entity.MarketFee;
                            var str = basicInformation.ModifiedContents;

                            /*if (basicInformation.CarNum != entity.CarNum)
                                str += " 【" + DateTime.Now + "|原车牌：" + basicInformation.CarNum + "|" + entity.Updater + "】";
                            if ((!basicInformation.MotorCade.IsBlank() && !entity.MotorCade.IsBlank()) && basicInformation.MotorCade != entity.MotorCade)
                                str += " 【" + DateTime.Now + "|原车队：" + basicInformation.MotorCade + "|" + entity.Updater + "】";
                            if (basicInformation.TerminalID != entity.TerminalID)
                                str += " 【" + DateTime.Now + "|原车载号：" + basicInformation.TerminalID + "|" + entity.Updater + "】";
                            basicInformation.CarNum = entity.CarNum;
                            basicInformation.CarNum_query = entity.CarNum_query;
                            basicInformation.TerminalID = entity.TerminalID;
                            basicInformation.MotorCade = entity.MotorCade;*/
                            basicInformation.LastPayDate = entity.EntryDate;
                            basicInformation.ModifiedContents = str;

                            //查询该辆车(必须是安装单流转进来的数据)同一笔安装单下的其他设备并同步更新他的下次缴费时间跟最后入账时间
                            if (basicInformation.InstallId.IsNotBlank())
                            {
                                var queryList = queryBasicInformationList.Where(x => x.Id != basicInformation.Id && x.InstallId == basicInformation.InstallId && x.CarNum == basicInformation.CarNum).ToList();
                                foreach (var query in queryList)
                                {
                                    JObject queryoObj = FillJObject(query);
                                    query.InstallPayOldContent = queryoObj.ToString();

                                    //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                                    if (entity.NextTimePayDate > query.NextTimePayDate)
                                    {
                                        var modifiedContents = "【" + DateTime.Now + "财务审核，同一笔安装单下其他设备入账同步更新缴费时间|原下次缴费时间：" + query.NextTimePayDate + "|审核后变更" + entity.NextTimePayDate + "】";
                                        query.NextTimePayDate = entity.NextTimePayDate;
                                        query.ModifiedContents += modifiedContents;
                                    }
                                    query.EntryBusinessId = entity.EntryBusinessId;
                                    query.EntryBusiness = entity.EntryBusiness;
                                    query.LastPayDate = entity.EntryDate;
                                    query.MarketFee = entity.MarketFee;
                                }
                            }
                        }

                        //查找该辆车的续费证明并标记为已回款
                        //条件为服务有效期开始，结束时间跟金额都必须相等
                        var gpsRenewalProve = gpsRenewalProveList.FirstOrDefault(x => !x.IsDeleted && x.BasicInformationId == entity.BasicInformationId && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                        if (gpsRenewalProve != null)
                        {
                            gpsRenewalProve.PaymentState = "已回款";
                        }
                        #region 使用回款表后，需要删掉的
                        await _commissionService.AddCommissionOnInstallPayment(entity);
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        //await _commissionService.AddInstallCollectionCommission(entity);
                        #endregion
                    }

                    #region 使用回款表后，需要删掉的
                    var installPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //var installPaymentList = _context.Collection.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    #endregion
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
        /// 批量更新新装回款审核状态
        /// </summary>
        /// <param name="oldIds">新装回款表Id</param>
        /// <param name="updater">更新人</param>
        /// <param name="updateTime">更新时间</param>
        private void BatchCheckInstallPayment(IEnumerable<string> oldIds, string updater, DateTime updateTime)
        {
            if (oldIds.Any())
            {
                var installPaymentList = _context.InstallPayment.Where(item => !item.IsDeleted && oldIds.Contains(item.Id)).ToList();
                foreach (var installPayment in installPaymentList)
                {
                    installPayment.CheckStatus = "已审核";
                    installPayment.Updater = updater;
                    installPayment.UpdateTime = updateTime;
                    installPayment.Remarks = installPayment.Remarks + " 【在" + installPayment.UpdateTime + "时刻，" + installPayment.Updater + "操作了审核】";
                }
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
            var boolFlag = false;
            var updateTime = DateTime.Now;
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                InstallPaymentEntity entity = await CheckInstallPayment(id, updater, updateTime);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //CollectionEntity entity = await CheckCollection(id, updater, updateTime);
                #endregion
                #region 使用回款表，经测试使用无Bug问题后，再删除
                //await CheckInstallPayment(entity.OldId, updater, updateTime);
                #endregion
                var basicInformationEntity = _context.BasicInformation.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);;

                if (null != basicInformationEntity)
                {
                    JObject obj = FillJObject(basicInformationEntity);
                    basicInformationEntity.InstallPayOldContent = obj.ToString();
                    basicInformationEntity.SelfMadeNumber = entity.SelfMadeNumber;
                    basicInformationEntity.CostomerUnit = entity.CostomerUnit;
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
                    //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                    if (entity.NextTimePayDate > basicInformationEntity.NextTimePayDate)
                    {
                        basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                    }
                    basicInformationEntity.MarketFee = entity.MarketFee;
                    var str = basicInformationEntity.ModifiedContents;
                    /*if (basicInformationEntity.CarNum != entity.CarNum)
                        str += " 【" + DateTime.Now + "|原车牌：" + basicInformationEntity.CarNum + "|" + entity.Updater + "】";
                    if ((!basicInformationEntity.MotorCade.IsBlank() && !entity.MotorCade.IsBlank()) && basicInformationEntity.MotorCade != entity.MotorCade)
                        str += " 【" + DateTime.Now + "|原车队：" + basicInformationEntity.MotorCade + "|" + entity.Updater + "】";
                    if (basicInformationEntity.TerminalID != entity.TerminalID)
                        str += " 【" + DateTime.Now + "|原车载号：" + basicInformationEntity.TerminalID + "|" + entity.Updater + "】";
                    basicInformationEntity.CarNum = entity.CarNum;
                    basicInformationEntity.CarNum_query = entity.CarNum_query;
                    basicInformationEntity.TerminalID = entity.TerminalID;
                    basicInformationEntity.MotorCade = entity.MotorCade;*/
                    basicInformationEntity.LastPayDate = entity.EntryDate;
                    basicInformationEntity.ModifiedContents = str;

                    //查询该辆车(必须是安装单流转进来的数据)同一笔安装单下的其他设备并同步更新他的下次缴费时间跟最后入账时间
                    if (basicInformationEntity.InstallId.IsNotBlank())
                    {
                        var queryList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.Id != basicInformationEntity.Id && basicInformationEntity.CarNum == x.CarNum && basicInformationEntity.InstallId == x.InstallId).ToListAsync();

                        foreach (var query in queryList)
                        {
                            JObject queryoObj = FillJObject(query);
                            query.InstallPayOldContent = queryoObj.ToString();

                            //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                            if (entity.NextTimePayDate > query.NextTimePayDate)
                            {
                                var modifiedContents = "【" + DateTime.Now + "财务审核，同一笔安装单下其他设备入账同步更新缴费时间|原下次缴费时间：" + query.NextTimePayDate + "|审核后变更" + entity.NextTimePayDate + "】";
                                query.NextTimePayDate = entity.NextTimePayDate;
                                query.ModifiedContents += modifiedContents;
                            }
                            query.EntryBusinessId = entity.EntryBusinessId;
                            query.EntryBusiness = entity.EntryBusiness;
                            query.LastPayDate = entity.EntryDate;
                            query.MarketFee = entity.MarketFee;
                        }
                    }
                }

                //查找该辆车的续费证明并标记为已回款
                //条件为服务有效期开始，结束时间跟金额都必须相等
                var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "未回款" && x.BasicInformationId == entity.BasicInformationId && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                if (gpsRenewalProve != null)
                {
                    gpsRenewalProve.PaymentState = "已回款";
                }

                if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                {
                    #region 使用回款表后，需要删掉的
                    var queryInstallPaymentCount = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "已审核" && x.Id != entity.Id).Count();
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //var queryInstallPaymentCount = _context.Collection.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "已审核" && x.Id != entity.Id).Count();
                    #endregion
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

                #region 使用回款表后，需要删掉的
                await _commissionService.AddCommissionOnInstallPayment(entity);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //await _commissionService.AddInstallCollectionCommission(entity);
                #endregion

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 审核新装回款数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="updater">操作人</param>
        /// <param name="updateTime">操作时间</param>
        /// <returns></returns>
        private async Task<InstallPaymentEntity> CheckInstallPayment(string id, string updater, DateTime updateTime)
        {
            InstallPaymentEntity entity = new();
            if (!string.IsNullOrWhiteSpace(id))
            {
                entity = await _context.InstallPayment.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
                entity.CheckStatus = "已审核";
                entity.Updater = updater;
                entity.UpdateTime = updateTime;
                entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
            }
            return entity;
        }

        /// <summary>
        /// 审核新装回款数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="updater">操作人</param>
        /// <param name="updateTime">操作时间</param>
        /// <returns></returns>
        private async Task<CollectionEntity> CheckCollection(string id, string updater, DateTime updateTime)
        {
            var collectionEntity = await _context.Collection.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
            collectionEntity.CheckStatus = "已审核";
            collectionEntity.Updater = updater;
            collectionEntity.UpdateTime = updateTime;
            collectionEntity.Remarks = collectionEntity.Remarks + " 【在" + collectionEntity.UpdateTime + "时刻，" + collectionEntity.Updater + "操作了审核】";

            return collectionEntity;
        }

        /// <summary>
        /// 填充 JObject
        /// </summary>
        /// <param name="basicInformationEntity">基础资料数据</param>
        /// <param name="entity">新装挂账数据</param>
        /// <returns></returns>
        private static JObject FillJObject(BasicInformationEntity basicInformationEntity)
        {
            JObject obj = new JObject();
            obj["ThisTimePayDate"] = basicInformationEntity.ThisTimePayDate;
            obj["NextTimePayDate"] = basicInformationEntity.NextTimePayDate;
            obj["LastPayDate"] = basicInformationEntity.LastPayDate;
            obj["MarketFee"] = basicInformationEntity.MarketFee;
            obj["EntryBusinessId"] = basicInformationEntity.EntryBusinessId;
            obj["EntryBusiness"] = basicInformationEntity.EntryBusiness;
            return obj;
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
                    var basicInformationIdArray = entities.Select(x => x.BasicInformationId).ToArray();
                    var basicInformationList = await _context.BasicInformation.Where(item => !item.IsDeleted && basicInformationIdArray.Contains(item.Id)).ToListAsync();

                    //查找续费证明集合
                    var gpsRenewalProveList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "已回款" && basicInformationIdArray.Contains(x.BasicInformationId)).ToList();

                    var carNumArrays = basicInformationList.Select(x => x.CarNum);
                    var installIdArrays = basicInformationList.Select(x => x.InstallId);
                    var queryBasicInformationList = await _context.BasicInformation.Where(u => !u.IsDeleted && carNumArrays.Contains(u.CarNum) && installIdArrays.Contains(u.InstallId)).ToListAsync();
                    foreach (var entity in entities)
                    {
                        var basicInformation= basicInformationList.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                        if (null != basicInformation)
                        {
                            var queryList = queryBasicInformationList.Where(x => x.CarNum == basicInformation.CarNum && x.InstallId == basicInformation.InstallId).ToList();

                            foreach (var query in queryList)
                            {
                                if (query.InstallPayOldContent.IsNotBlank())
                                {
                                    var json = JsonConvert.DeserializeObject(query.InstallPayOldContent);
                                    JObject obj = JObject.Parse(query.InstallPayOldContent);
                                    query.NextTimePayDate = string.IsNullOrEmpty(obj["NextTimePayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["NextTimePayDate"].ToString());
                                    query.LastPayDate = string.IsNullOrEmpty(obj["LastPayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["LastPayDate"].ToString());
                                    query.MarketFee = string.IsNullOrEmpty(obj["MarketFee"].ToString()) ? new decimal() : Convert.ToDecimal(obj["MarketFee"].ToString());
                                    query.EntryBusinessId = obj["EntryBusinessId"].ToString();
                                    query.EntryBusiness = obj["EntryBusiness"].ToString();
                                }
                            }

                        }
                        entity.CheckStatus = "未审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                        //查找该辆车的续费证明并标记为未回款
                        //条件为服务有效期开始，结束时间跟金额都必须相等
                        var gpsRenewalProve = gpsRenewalProveList.FirstOrDefault(x => !x.IsDeleted && x.BasicInformationId == entity.BasicInformationId && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                        if (gpsRenewalProve != null)
                        {
                            gpsRenewalProve.PaymentState = "未回款";
                        }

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

                    if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                    {
                        var queryInstallPaymentCount = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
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

            #region 使用回款表后，需要删掉的
            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<CollectionEntity> query = QueryCollectionFilterData(filters);
            #endregion

            if (null != query && query.Any())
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

            #region 使用回款表后，需要删掉的
            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<CollectionEntity> query = QueryCollectionFilterData(filters);
            #endregion
            var queryList = await query.ToListAsync();
            if (!queryList.Any())
                return new PagedResult<InstallPaymentDto>(filters.page, 0);
            // 查询 InstallAccount，字典化避免重复查找
            var installAccountIds = queryList.Where(x => x.InstallAccountId != null).Select(x => x.InstallAccountId).Distinct().ToList();
            var installAccountDict = await _context.InstallAccount
                .Where(x => x.Id != null && installAccountIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.InstallFee);

            var querySelect = queryList.Select(x => new InstallPaymentDto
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
                InstallAccountFee = x.InstallAccountId.IsNotBlank() ? (installAccountDict.TryGetValue(x.InstallAccountId, out var fee) ? fee : 0) : 0,
                NextTimePayDate = x.NextTimePayDate,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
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
            }).ToList();

            if (filters.QueryAmountSearchAbnormalCarSum)
            {
                querySelect = querySelect.Where(x => x.InstallFee != x.InstallAccountFee).ToList();
            }

            // 计算异常数
            var amountAbnormalCarSum = querySelect.Count(x => x.InstallFee != x.InstallAccountFee);

            // 排序
            querySelect = SortResult(querySelect, filters);

            // 分页
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var pagedList = querySelect.Skip(skip).Take(filters.rows).ToList();

            // 设置异常统计
            pagedList.ForEach(x => x.AmountAbnormalCarSum = amountAbnormalCarSum.ToString());

            return new PagedResult<InstallPaymentDto>
            {
                rows = pagedList,
                records = queryList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        private List<InstallPaymentDto> SortResult(List<InstallPaymentDto> list, InstallPaymentFilters filters)
        {
            if (string.IsNullOrEmpty(filters.sidx))
                return list.OrderByDescending(x => x.CreateDateTime).ToList();

            var propertyName = char.ToUpper(filters.sidx[0]) + filters.sidx.Substring(1);

            return filters.sord.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? list.OrderBy(x => ToolUtil.GetPropertyValue(x, propertyName)).ToList()
                : list.OrderByDescending(x => ToolUtil.GetPropertyValue(x, propertyName)).ToList();
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(InstallPaymentFilters filters)
        {
            #region 使用回款表后，需要删掉的
            IQueryable<InstallPaymentEntity> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<CollectionEntity> query = QueryCollectionFilterData(filters);
            #endregion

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
            dt.Columns.Add("优惠月数", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("备注", typeof(string));

            foreach (var item in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["审核状态"] = item.CheckStatus;
                row["单位名称"] = item.CostomerUnit;
                row["隶属车队"] = item.MotorCade;
                row["车牌号"] = item.CarNum;
                row["自编号"] = item.SelfMadeNumber;
                row["车载号"] = item.TerminalID;
                row["设备名称"] = item.EquipmentName;
                row["安装业务员"] = item.Business;
                row["入账业务员"] = item.EntryBusiness;
                row["第一签约人"] = item.FirstSigner;
                row["第一签约时间"] = item.FirstSigningTime == null ? "" : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd");
                row["安装日期"] = item.InstallDate == null ? "" : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");
                row["安装费"] = item.InstallFee;
                row["入账金额"] = item.EntryAmount;
                row["入账时间"] = item.EntryDate == null ? "" : Convert.ToDateTime(item.EntryDate).ToString("yyyy-MM-dd");
                row["入账方式"] = item.EntryType;
                row["下次缴费时间"] = item.NextTimePayDate == null ? "" : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");
                row["优惠金额"] = item.PreferentialAmount;
                row["优惠月数"] = item.PreferentialMonths;
                row["市场费"] = item.MarketFee;
                row["备注"] = item.Remarks;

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
            //var query = from i in _context.InstallPayment
            //            join b in _context.InstallAccount on i.InstallAccountId equals b.Id
            //            where !i.IsDeleted && !b.IsDeleted
            //            select i;

            var query = from i in _context.InstallPayment 
                        where !i.IsDeleted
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

        /// <summary>
        /// 获取过滤后的新装回款数据
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<CollectionEntity> QueryCollectionFilterData(InstallPaymentFilters filters)
        {
            var query = from i in _context.Collection
                        where !i.IsDeleted && i.CostType == "安装费"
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

        // <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallPaymentUpdateDto> FindUpdateDtoAsync(string id)
        {
            InstallPaymentDto dto = new();
            #region 使用回款表后，需要删掉的
            var entity = await _context.InstallPayment.FirstOrDefaultAsync(item => item.Id == id);
            dto = _mapper.Map<InstallPaymentEntity, InstallPaymentDto>(entity);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var CollectionEntity = await _context.Collection.FirstOrDefaultAsync(item => item.Id == id);
            //var entity = _mapper.Map<CollectionEntity, InstallPaymentEntity>(CollectionEntity);
            //dto = _mapper.Map<InstallPaymentEntity, InstallPaymentDto>(entity);
            #endregion

            var updatedto = _mapper.Map<InstallPaymentDto, InstallPaymentUpdateDto>(dto);
            var basicInformationIdEntity = await _context.BasicInformation.FirstOrDefaultAsync(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
            if (null != basicInformationIdEntity && basicInformationIdEntity.InstallPayOldContent.IsNotBlank())
            {
                JObject obj = JObject.Parse(basicInformationIdEntity.InstallPayOldContent);
                updatedto.OldNextTimePayDate = string.IsNullOrEmpty(obj["NextTimePayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["NextTimePayDate"].ToString());
                updatedto.OldLastPayDate = string.IsNullOrEmpty(obj["LastPayDate"].ToString()) ? new DateTime?() : Convert.ToDateTime(obj["LastPayDate"].ToString());
                updatedto.OldMarketFee = string.IsNullOrEmpty(obj["MarketFee"].ToString()) ? new decimal() : Convert.ToDecimal(obj["MarketFee"].ToString());
                updatedto.OldEntryBusinessId = obj["EntryBusinessId"].ToString();
                updatedto.OldEntryBusiness = obj["EntryBusiness"].ToString();
            }
            return updatedto;
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="dto">新装回款更新Dto</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> BackCheckAsync(InstallPaymentUpdateDto dto, string updater)
        {
            var boolFlag = false;
            var updateTime = DateTime.Now;
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var entity = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);
                #endregion
                if (null != entity)
                {
                    var basicInformation= _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);

                    if (null != basicInformation)
                    {
                        var queryBasicInformationIdEntityList = await _context.BasicInformation.Where(item => !item.IsDeleted && item.CarNum == basicInformation.CarNum && item.InstallId == basicInformation.InstallId).ToListAsync();
                        foreach (var basicInformationIdEntity in queryBasicInformationIdEntityList)
                        {
                            basicInformationIdEntity.NextTimePayDate = dto.OldNextTimePayDate;
                            basicInformationIdEntity.LastPayDate = dto.OldLastPayDate;
                            basicInformationIdEntity.MarketFee = dto.OldMarketFee;
                            basicInformationIdEntity.EntryBusiness = dto.OldEntryBusiness;
                            basicInformationIdEntity.EntryBusinessId = dto.OldEntryBusinessId;
                        }
                    }
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = updateTime;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //UpdateInstallPaymentCheckStatus(entity.OldId, updateTime, updater);
                    #endregion

                    if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                    {
                        #region 使用回款表后，需要删掉的
                        var queryInstallPaymentCount = _context.InstallPayment.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        //var queryInstallPaymentCount = _context.Collection.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
                        #endregion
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
                    //查找该辆车的续费证明并标记为未回款
                    //条件为服务有效期开始，结束时间跟金额都必须相等
                    var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "已回款" && x.BasicInformationId == entity.BasicInformationId && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                    if (gpsRenewalProve != null)
                    {
                        gpsRenewalProve.PaymentState = "未回款";
                    }

                    #region 使用回款表后，需要删掉的
                    await _commissionService.DelCommissionOnInstallPayment(entity);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //await _commissionService.DelInstallCollectionCommission(entity);
                    #endregion
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 更新回款表审核状态
        /// </summary>
        /// <param name="installPaymentId">新装回款表Id</param>
        /// <param name="updateTime">更新时间</param>
        /// <param name="updater">更新人</param>
        public void UpdateInstallPaymentCheckStatus(string installPaymentId, DateTime updateTime, string updater)
        {
            if (!string.IsNullOrWhiteSpace(installPaymentId))
            {
                var entity = _context.InstallPayment.FirstOrDefault(u => !u.IsDeleted && u.Id == installPaymentId);

                if (null != entity)
                {
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = updateTime;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";
                }
            }
        }

        /// <summary>
        /// 入账日期和本次应缴费日期对比
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<ContrastEntryDataDto> EntryDateAndThisTimePayDateContrastAsync(string id)
        {
            ContrastEntryDataDto contrastEntryDataDto = new();
            var entity = await _context.InstallPayment.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
            if (null != entity)
            {
                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                if (null != basicInformation)
                {
                    contrastEntryDataDto.EntryDate = entity.EntryDate != null ? Convert.ToDateTime(entity.EntryDate).ToString("yyyy-MM-dd") : "";
                    contrastEntryDataDto.ThisTimePayDate = basicInformation.NextTimePayDate != null ? Convert.ToDateTime(basicInformation.NextTimePayDate).ToString("yyyy-MM-dd") : "";
                    contrastEntryDataDto.IsSame = contrastEntryDataDto.EntryDate == contrastEntryDataDto.ThisTimePayDate;
                }
            }

            return contrastEntryDataDto;
        }
    }
}
