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
using JC.Core.Data.Entity.Finance;

namespace JC.Core.Services.AppServices
{
    public class ServiceFeeRecordsService : IServiceFeeRecordsService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;
        private readonly ICommissionService _commissionService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public ServiceFeeRecordsService(MySQLContext context, IMapper mapper, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService, ICommissionService commissionService)
        {
            _mapper = mapper;
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
            _commissionService = commissionService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="ServiceFeeRecords"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(ServiceFeeRecordsAddDto servicefeerecords)
        {
            var entity = _mapper.Map<ServiceFeeRecordsAddDto, ServiceFeeRecordsEntity>(servicefeerecords);
            _context.ServiceFeeRecords.Add(entity);

            //同步添加入账查询表
            AddCollection(servicefeerecords, entity.Id);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 将服务费收款记录添加到回款表
        /// </summary>
        /// <param name="servicefeerecords"></param>
        /// <param name="id"></param>
        public void AddCollection(ServiceFeeRecordsAddDto servicefeerecords, string id)
        {
            var entity = _mapper.Map<ServiceFeeRecordsAddDto, CollectionEntity>(servicefeerecords);

            var basicInformation = _context.BasicInformation.FirstOrDefault(x => !x.IsDeleted && x.Id == entity.BasicInformationId);

            entity.OldId = id;
            entity.Id = Guid.NewGuid().ToString("N");

            _context.Collection.Add(entity);
        }

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<ServiceFeeRecordsEntity>> ServiceFeeRecordsList(IEnumerable<string> ids)
        {
            //根据服务费回款表获取数据
            //var query = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && ids.Contains(u.Id));

            //根据入账查询表获取数据
            var queries = _context.Collection.Where(u => !u.IsDeleted && ids.Contains(u.Id) && u.CostType == "服务费");
            var query = queries.Select(x => new ServiceFeeRecordsEntity
            {
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentName = x.DepartmentName,
                Business = x.Business,
                EntryBusiness = x.EntryBusiness,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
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
            });
            return await query.ToListAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public ServiceFeeRecordsUpdateDto BatchEdit(IEnumerable<string> ids)
        {
            //根据服务费回款表获取数据
            //var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));

            //根据入账查询表获取数据
            var entities = _context.Collection.Where(item => ids.Contains(item.Id) && item.CostType == "服务费");

            var carNums = String.Join(",", entities.Select(b => b.CarNum).ToArray());
            ServiceFeeRecordsUpdateDto dto = new ServiceFeeRecordsUpdateDto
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
        public async Task<bool> BatchEditAsync(ServiceFeeRecordsUpdateDto dto)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var BatchId = Guid.NewGuid().ToString("N");
                //根据服务费回款表对数据进行查询
                //var entity = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && dto.ids.Contains(u.Id));

                //根据入账查询表进行查询
                var entity = SetPaymentStringIds(dto.Ids);

                foreach (var item in entity)
                {
                    var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                    var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                    var oldEntryAmount = item.EntryAmount; //旧入账金额
                    var oldEntryType = item.EntryType; //旧入账方式
                    var oldEntryDate = item.EntryDate; //旧入账时间
                    var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                    var oldPreferentialAmount = item.PreferentialAmount; //旧优惠金额

                    if (null == item.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                    {
                        item.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(item.BatchId, item.NextTimePayDate);
                    }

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
                }

                //同步批量更新入账查询数据
                BatchEditPayment(dto, BatchId);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 同步批量更新入账查询数据
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="BatchId"></param>
        public void BatchEditPayment(ServiceFeeRecordsUpdateDto dto, string BatchId)
        {
            var entity = _context.Collection.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id));
            foreach (var item in entity)
            {
                var oldFirstSigningTime = item.FirstSigningTime; //旧第一签约时间
                var oldNextTimePayDate = item.NextTimePayDate; //旧下次缴费时间
                var oldEntryAmount = item.EntryAmount; //旧入账金额
                var oldEntryType = item.EntryType; //旧入账方式
                var oldEntryDate = item.EntryDate; //旧入账时间
                var oldEntryBusiness = item.EntryBusiness; //旧入账业务员
                var oldPreferentialAmount = item.PreferentialAmount; //旧优惠金额

                if (null == item.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                {
                    item.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(item.BatchId, item.NextTimePayDate);
                }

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
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ServiceFeeRecordsUpdateDto dto)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                //根据服务费回款表ID进行查询
                //var entity = _context.ServiceFeeRecords.FirstOrDefault(u => u.Id == dto.Id);

                //根据入账查询表ID进行查询
                var payment = _context.Collection.FirstOrDefault(u => u.Id == dto.Id);
                var entity = _context.ServiceFeeRecords.FirstOrDefault(u => u.Id == payment.OldId);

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
                entity.ReceivableAmount = dto.ReceivableAmount;
                entity.EntryAmount = dto.EntryAmount;
                entity.EntryDate = dto.EntryDate;
                entity.EntryType = dto.EntryType;
                entity.CostType = dto.CostType;
                if (null == dto.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                {
                    entity.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(dto.BatchId, dto.NextTimePayDate);
                }
                entity.NextTimePayDate = dto.NextTimePayDate;
                entity.PreferentialAmount = dto.PreferentialAmount;
                entity.PreferentialMonths = dto.PreferentialMonths;
                entity.IsAbnormal = dto.IsAbnormal;
                entity.Remarks = dto.Remarks;
                entity.MarketFee = dto.MarketFee;
                entity.CheckStatus = dto.CheckStatus;
                entity.CreateDateTime = dto.CreateDateTime;
                entity.Creator = dto.Creator;
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;
                entity.IsDeleted = dto.IsDeleted;

                //同步更新数据入账查询表
                UpdatePayment(dto);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 同步更新数据到入账查询表
        /// </summary>
        /// <param name="dto"></param>
        public void UpdatePayment(ServiceFeeRecordsUpdateDto dto)
        {
            var entity = _context.Collection.FirstOrDefault(u => u.Id == dto.Id);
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
            entity.ReceivableAmount = dto.ReceivableAmount;
            entity.EntryAmount = dto.EntryAmount;
            entity.EntryDate = dto.EntryDate;
            entity.EntryType = dto.EntryType;
            entity.CostType = dto.CostType;
            if (null == dto.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
            {
                entity.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(dto.BatchId, dto.NextTimePayDate);
            }
            entity.NextTimePayDate = dto.NextTimePayDate;
            entity.PreferentialAmount = dto.PreferentialAmount;
            entity.PreferentialMonths = dto.PreferentialMonths;
            entity.IsAbnormal = dto.IsAbnormal;
            entity.Remarks = dto.Remarks;
            entity.MarketFee = dto.MarketFee;
            entity.CheckStatus = dto.CheckStatus;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;
        }

        /// <summary>
        /// 更新市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateMarketFee(ServiceFeeRecordsUpdateDto dto)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                //根据服务费回款表进行查询
                //var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);

                //根据入账查询表进行查询
                var payment = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);
                var serviceFeeRecordsEntity = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == payment.OldId);

                if (null != serviceFeeRecordsEntity)
                {
                    serviceFeeRecordsEntity.MarketFee = dto.MarketFee;

                    if (null == serviceFeeRecordsEntity.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                    {
                        serviceFeeRecordsEntity.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(serviceFeeRecordsEntity.BatchId, serviceFeeRecordsEntity.NextTimePayDate);
                    }
                }

                //同步修改入账查询内的市场费
                UpdatePaymentMarketFee(dto);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步修改入账查询内的市场费
        /// </summary>
        /// <param name="dto"></param>
        public void UpdatePaymentMarketFee(ServiceFeeRecordsUpdateDto dto)
        {
            var payment = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);

            if (null != payment)
            {
                payment.MarketFee = dto.MarketFee;

                if (null == payment.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                {
                    payment.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(payment.BatchId, payment.NextTimePayDate);
                }
            }
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<ServiceFeeRecordsDto> FindAsync(string id)
        {
            //根据主键查询服务费回款表
            //var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => u.Id == id);
            //var dto = _mapper.Map<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>(entity);

            //根据主键查询入账回款表
            var entity = await _context.Collection.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CollectionEntity, ServiceFeeRecordsDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                //根据服务费回款表查询模型
                //var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));

                //根据入账查询表查询模型
                var entities = SetPaymentIds(ids);
                var payment = _context.Collection.Where(item => ids.Contains(item.Id));
                payment.ForEach(item => item.IsDeleted = true);

                //逻辑删除服务费回款表数据
                entities.ForEach(item => item.IsDeleted = true);
                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 获取根据入账查询id组，查询服务费回款表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IQueryable<ServiceFeeRecordsEntity> SetPaymentIds(IEnumerable<string> ids)
        {
            var oldIds = "";
            var payment = _context.Collection.Where(item => ids.Contains(item.Id));
            foreach (var u in payment)
            {
                oldIds += u.OldId;
            };
            var entities = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && oldIds.Contains(u.Id));

            return entities;
        }

        /// <summary>
        /// 获取根据入账查询id组，查询服务费回款表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public IQueryable<ServiceFeeRecordsEntity> SetPaymentStringIds(string ids)
        {
            var oldIds = "";
            var payment = _context.Collection.Where(item => ids.Contains(item.Id));
            foreach (var u in payment)
            {
                oldIds += u.OldId;
            };
            var entities = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && oldIds.Contains(u.Id));

            return entities;
        }

        /// <summary>
        /// 根据入账查询ID，查询服务费回款模型
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public ServiceFeeRecordsEntity SetPaymentId(string id)
        {
            var payment = _context.Collection.FirstOrDefault(item => item.Id == id);
            var entities = _context.ServiceFeeRecords.FirstOrDefault(u => !u.IsDeleted && u.Id == payment.OldId);

            return entities;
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
                //根据服务费回款表查询
                //var entities = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();

                //根据入账查询表进行查询
                var entities = SetPaymentIds(ids).ToList();

                //同步修改入账查询表
                BatchCheckPayment(ids, updater);

                if (null != entities && entities.Count > 0)
                {
                    foreach (var entity in entities)
                    {
                        entity.CheckStatus = "已审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                        var basicInformationEntity = _context.BasicInformation.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                        if (null != basicInformationEntity)
                        {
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
                            //basicInformationEntity.NextTimePayDate = item.NextTimePayDate;
                            basicInformationEntity.MarketFee = entity.MarketFee;
                            var str = basicInformationEntity.ModifiedContents;
                            if (basicInformationEntity.CarNum != entity.CarNum)
                                str += " 【" + DateTime.Now + "|原车牌：" + basicInformationEntity.CarNum + "|" + entity.Updater + "】";
                            if (basicInformationEntity.MotorCade != entity.MotorCade)
                                str += " 【" + DateTime.Now + "|原车队：" + basicInformationEntity.MotorCade + "|" + entity.Updater + "】";
                            basicInformationEntity.CarNum = entity.CarNum;
                            basicInformationEntity.CarNum_query = entity.CarNum_query;
                            basicInformationEntity.MotorCade = entity.MotorCade;
                            basicInformationEntity.ModifiedContents = str;

                            basicInformationEntity.OldContent = "ThisTimePayDate：" + basicInformationEntity.ThisTimePayDate + "|NextTimePayDate：" + basicInformationEntity.NextTimePayDate + "|LastPayDate：" + basicInformationEntity.LastPayDate
                                               + "|MarketFee：" + basicInformationEntity.MarketFee + "|EntryBusinessId：" + basicInformationEntity.EntryBusinessId + "|EntryBusiness：" + basicInformationEntity.EntryBusiness;
                            basicInformationEntity.ThisTimePayDate = entity.ThisTimePayDate;
                            basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                            basicInformationEntity.LastPayDate = entity.EntryDate;
                        }

                        await _commissionService.AddCommissionOnServiceFeeRecords(entity);
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 同步修改入账查询的数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        public void BatchCheckPayment(IEnumerable<string> ids, string updater)
        {
            var entities = _context.Collection.Where(x => !x.IsDeleted && ids.Contains(x.Id));
            if (null != entities && entities.Count() > 0)
            {
                foreach (var entity in entities)
                {
                    entity.CheckStatus = "已审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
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
            using (var transaction = _context.Database.BeginTransaction())
            {
                //根据服务费回款表id进行查询
                //var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);

                //根据入账查询表进行查询
                var entity = SetPaymentId(id);

                //同步修改入账查询表
                CheckPayment(id, updater);

                entity.CheckStatus = "已审核";
                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;
                entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
                entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                var basicInformationEntity = _context.BasicInformation.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                if (null != basicInformationEntity)
                {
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
                    //basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                    basicInformationEntity.MarketFee = entity.MarketFee;
                    var str = basicInformationEntity.ModifiedContents;
                    if (basicInformationEntity.CarNum != entity.CarNum)
                        str += " 【" + DateTime.Now + "|原车牌：" + basicInformationEntity.CarNum + "|" + entity.Updater + "】";
                    if (basicInformationEntity.MotorCade != entity.MotorCade)
                        str += " 【" + DateTime.Now + "|原车队：" + basicInformationEntity.MotorCade + "|" + entity.Updater + "】";
                    basicInformationEntity.CarNum = entity.CarNum;
                    basicInformationEntity.CarNum_query = entity.CarNum_query;
                    basicInformationEntity.MotorCade = entity.MotorCade;
                    basicInformationEntity.ModifiedContents = str;

                    basicInformationEntity.OldContent = "ThisTimePayDate：" + basicInformationEntity.ThisTimePayDate + "|NextTimePayDate：" + basicInformationEntity.NextTimePayDate + "|LastPayDate：" + basicInformationEntity.LastPayDate
                                               + "|MarketFee：" + basicInformationEntity.MarketFee + "|EntryBusinessId：" + basicInformationEntity.EntryBusinessId + "|EntryBusiness：" + basicInformationEntity.EntryBusiness;
                    basicInformationEntity.ThisTimePayDate = entity.ThisTimePayDate;
                    basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                    basicInformationEntity.LastPayDate = entity.EntryDate;
                }

                await _commissionService.AddCommissionOnServiceFeeRecords(entity);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步修改入账查询的数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        public void CheckPayment(string id, string updater)
        {
            var entity = _context.Collection.FirstOrDefault(x => !x.IsDeleted && id == x.Id);

            entity.CheckStatus = "已审核";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
            entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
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
                //根据服务费回款ID组进行查询
                //var entities = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();

                //根据入账查询表ID组进行查询
                var entities = _context.Collection.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();

                if (null != entities && entities.Count > 0)
                {
                    //同步修改服务费回款表
                    CheckServiceFee(ids, updater);

                    foreach (var entity in entities)
                    {
                        var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                        if (null != basicInformationIdEntity && basicInformationIdEntity.OldContent != null)
                        {
                            //恢复基础资料相关字段数据
                            var arrs = basicInformationIdEntity.OldContent.Split('|');
                            foreach (var arr in arrs.ToList())
                            {
                                var item = arr.Split('：');
                                if (item[0] == "ThisTimePayDate")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                    {
                                        string time = "";
                                        if (item[1].Contains("下午") || item[1].Contains("PM"))
                                        {
                                            var arrtime = item[1].Contains("下午") ? item[1].ToString().Split("下午") : item[1].ToString().Split("PM");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else if (item[1].Contains("上午") || item[1].Contains("AM"))
                                        {
                                            var arrtime = item[1].Contains("上午") ? item[1].ToString().Split("上午") : item[1].ToString().Split("AM");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else
                                        {
                                            time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        basicInformationIdEntity.ThisTimePayDate = Convert.ToDateTime(time);
                                    }
                                    else
                                    {
                                        basicInformationIdEntity.ThisTimePayDate = new DateTime?();
                                    }
                                }
                                else if (item[0] == "NextTimePayDate")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                    {
                                        string time = "";
                                        if (item[1].Contains("下午"))
                                        {
                                            var arrtime = item[1].ToString().Split("下午");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else if (item[1].Contains("上午"))
                                        {
                                            var arrtime = item[1].ToString().Split("上午");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else
                                        {
                                            time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        basicInformationIdEntity.NextTimePayDate = Convert.ToDateTime(time);
                                    }
                                    else
                                    {
                                        basicInformationIdEntity.NextTimePayDate = new DateTime?();
                                    }
                                }
                                else if (item[0] == "LastPayDate")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                    {
                                        string time = "";
                                        if (item[1].Contains("下午"))
                                        {
                                            var arrtime = item[1].ToString().Split("下午");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else if (item[1].Contains("上午"))
                                        {
                                            var arrtime = item[1].ToString().Split("上午");
                                            string strtime = arrtime[0] + "" + arrtime[1];
                                            time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        else
                                        {
                                            time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                        }
                                        basicInformationIdEntity.LastPayDate = Convert.ToDateTime(time);
                                    }
                                    else
                                    {
                                        basicInformationIdEntity.LastPayDate = new DateTime?();
                                    }
                                }
                                else if (item[0] == "MarketFee")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                        basicInformationIdEntity.MarketFee = Convert.ToDecimal(item[1]);
                                }
                                else if (item[0] == "EntryBusinessId")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                        basicInformationIdEntity.EntryBusinessId = item[1];
                                }
                                else if (item[0] == "EntryBusiness")
                                {
                                    if (!string.IsNullOrEmpty(item[1]))
                                        basicInformationIdEntity.EntryBusiness = item[1];
                                }
                            }
                        }
                        entity.CheckStatus = "未审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                        //根据服务费回款表进行关联
                        //await _commissionService.DelCommissionOnServiceFeeRecords(entity);

                        //根据入账查询表进行关联(最新会使用的方法，)
                        //await _commissionService.DelCommissionPayment(entity);
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步更新服务费回款查询的数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        public void CheckServiceFee(IEnumerable<string> ids, string updater)
        {
            var entities = SetPaymentIds(ids).ToList();
            if (null != entities && entities.Count > 0)
            {
                foreach (var entity in entities)
                {
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";
                }
            }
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
                //根据服务费回款查询模型
                //var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);

                //根据入账查询表查询模型
                var entity = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == id);

                if (null != entity)
                {
                    //同步修改服务费回款表
                    CheckServiceFee(id, updater);

                    var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                    if (null != basicInformationIdEntity && basicInformationIdEntity.OldContent != null)
                    {
                        //恢复基础资料相关字段数据
                        var arrs = basicInformationIdEntity.OldContent.Split('|');
                        foreach (var arr in arrs.ToList())
                        {
                            var item = arr.Split('：');
                            if (item[0] == "ThisTimePayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午") || item[1].Contains("PM"))
                                    {
                                        var arrtime = item[1].Contains("下午") ? item[1].ToString().Split("下午") : item[1].ToString().Split("PM");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else if (item[1].Contains("上午") || item[1].Contains("AM"))
                                    {
                                        var arrtime = item[1].Contains("上午") ? item[1].ToString().Split("上午") : item[1].ToString().Split("AM");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.ThisTimePayDate = Convert.ToDateTime(time);
                                }
                                else
                                {
                                    basicInformationIdEntity.ThisTimePayDate = new DateTime?();
                                }
                            }
                            else if (item[0] == "NextTimePayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午"))
                                    {
                                        var arrtime = item[1].ToString().Split("下午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else if (item[1].Contains("上午"))
                                    {
                                        var arrtime = item[1].ToString().Split("上午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.NextTimePayDate = Convert.ToDateTime(time);
                                }
                                else
                                {
                                    basicInformationIdEntity.NextTimePayDate = new DateTime?();
                                }
                            }
                            else if (item[0] == "LastPayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午"))
                                    {
                                        var arrtime = item[1].ToString().Split("下午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else if (item[1].Contains("上午"))
                                    {
                                        var arrtime = item[1].ToString().Split("上午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.LastPayDate = Convert.ToDateTime(time);
                                }
                                else
                                {
                                    basicInformationIdEntity.LastPayDate = new DateTime?();
                                }
                            }
                            else if (item[0] == "MarketFee")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.MarketFee = Convert.ToDecimal(item[1]);
                            }
                            else if (item[0] == "EntryBusinessId")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.EntryBusinessId = item[1];
                            }
                            else if (item[0] == "EntryBusiness")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.EntryBusiness = item[1];
                            }
                        }
                    }
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    //关联服务费回款表逻辑删除提成数据
                    //await _commissionService.DelCommissionOnServiceFeeRecords(entity);

                    //关联入账查询表逻辑删除提成数据(使用了新的方法，暂未上传)
                    //await _commissionService.DelCommissionPayment(entity);
                }
                
                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步更新服务费回款查询的数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        public void CheckServiceFee(string id, string updater)
        {
            var payment = _context.Collection.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            var entity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && id == payment.OldId);

            entity.CheckStatus = "未审核";
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

        }

        /// <summary>
        /// 服务费取消入账
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> CancelEntryAsync(string id, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                //根据服务费回款查询
                //var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && item.Id == id);

                //根据入账查询表查询模型
                var serviceFeeRecordsEntity = _context.Collection.FirstOrDefault(item => !item.IsDeleted && item.Id == id);

                //同步落入服务费回款表的数据
                EntryServiceFee(id, updater);

                if (null != serviceFeeRecordsEntity) //取消服务费入账，需要逻辑删掉服务费收款记录数据
                {
                    var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && serviceFeeRecordsEntity.BasicInformationId == item.Id);
                    if (null != basicInformationIdEntity && basicInformationIdEntity.OldContent != null)
                    {
                        //恢复基础资料相关字段数据
                        var arrs = basicInformationIdEntity.OldContent.Split('|');
                        foreach (var arr in arrs.ToList())
                        {
                            var item = arr.Split('：');
                            if (item[0] == "ThisTimePayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午") || item[1].Contains("PM"))
                                    {
                                        var arrtime = item[1].Contains("下午") ? item[1].ToString().Split("下午") : item[1].ToString().Split("PM");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }else if (item[1].Contains("上午") || item[1].Contains("AM"))
                                    {
                                        var arrtime = item[1].Contains("上午") ? item[1].ToString().Split("上午") : item[1].ToString().Split("AM");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.ThisTimePayDate = Convert.ToDateTime(time);
                                }
                            }
                            else if (item[0] == "NextTimePayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午"))
                                    {
                                        var arrtime = item[1].ToString().Split("下午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else if (item[1].Contains("上午"))
                                    {
                                        var arrtime = item[1].ToString().Split("上午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.NextTimePayDate = Convert.ToDateTime(time);
                                }
                            }
                            else if (item[0] == "LastPayDate")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                {
                                    string time = "";
                                    if (item[1].Contains("下午"))
                                    {
                                        var arrtime = item[1].ToString().Split("下午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else if (item[1].Contains("上午"))
                                    {
                                        var arrtime = item[1].ToString().Split("上午");
                                        string strtime = arrtime[0] + "" + arrtime[1];
                                        time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    else
                                    {
                                        time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                    }
                                    basicInformationIdEntity.LastPayDate = Convert.ToDateTime(time);
                                }
                            }
                            else if (item[0] == "MarketFee")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.MarketFee = Convert.ToDecimal(item[1]);
                            }
                            else if (item[0] == "EntryBusinessId")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.EntryBusinessId = item[1];
                            }
                            else if (item[0] == "EntryBusiness")
                            {
                                if (!string.IsNullOrEmpty(item[1]))
                                    basicInformationIdEntity.EntryBusiness = item[1];
                            }
                        }
                    }

                    basicInformationIdEntity.Updater = updater;
                    basicInformationIdEntity.UpdateTime = DateTime.Now;

                    serviceFeeRecordsEntity.Remarks = serviceFeeRecordsEntity.Remarks + " 【在" + basicInformationIdEntity.UpdateTime + "时刻，" + basicInformationIdEntity.Updater + "操作了取消入账】";
                    serviceFeeRecordsEntity.IsDeleted = true;
                    serviceFeeRecordsEntity.Updater = updater;
                    serviceFeeRecordsEntity.UpdateTime = basicInformationIdEntity.UpdateTime;

                    var industryCustomerAccountDetails = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(x => x.Id == serviceFeeRecordsEntity.InstallId);
                    if(industryCustomerAccountDetails != null)
                    {
                        var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == industryCustomerAccountDetails.IndustryCustomerAccountId);
                        if (industryCustomerAccount != null)
                        {
                            industryCustomerAccountDetails.IsEntry = false;
                            industryCustomerAccountDetails.Updater = updater;
                            industryCustomerAccountDetails.UpdateTime = DateTime.Now;

                            industryCustomerAccount.IsEntry = false;
                            industryCustomerAccount.CarCount += 1;
                            industryCustomerAccount.Money += industryCustomerAccountDetails.Money;
                            industryCustomerAccount.Updater = updater;
                            industryCustomerAccount.UpdateTime = DateTime.Now;
                        }
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步更新服务费回款查询的数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        public void EntryServiceFee(string id, string updater)
        {
            var payment = _context.Collection.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && id == payment.OldId);
            var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && serviceFeeRecordsEntity.BasicInformationId == item.Id);

            serviceFeeRecordsEntity.Remarks = serviceFeeRecordsEntity.Remarks + " 【在" + basicInformationIdEntity.UpdateTime + "时刻，" + basicInformationIdEntity.Updater + "操作了取消入账】";
            serviceFeeRecordsEntity.IsDeleted = true;
            serviceFeeRecordsEntity.Updater = updater;
            serviceFeeRecordsEntity.UpdateTime = basicInformationIdEntity.UpdateTime;

        }

        /// <summary>
        /// 批量录入市场费
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="marketFee">批量市场费</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> BatchMarketFee(IEnumerable<string> ids, decimal marketFee, string updater)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var count = ids.Count();
                var singleMarketFee = marketFee / count;
                //根据服务费回款表Id组进行查询
                //var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));

                //根据入账查询表ID组进行查询
                var entities = SetPaymentIds(ids);

                entities.ToList().ForEach(item =>
                {
                    item.MarketFee = singleMarketFee;
                    item.Updater = updater;
                    item.UpdateTime = DateTime.Now;
                });

                BatchPaymentMarketFee(ids, updater, singleMarketFee);
                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 同步批量录入市场费时同步修改入账查询表
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="updater"></param>
        /// <param name="singleMarketFee"></param>
        public void BatchPaymentMarketFee(IEnumerable<string> ids, string updater, decimal singleMarketFee)
        {
            var entities = _context.Collection.Where(item => ids.Contains(item.Id));
            entities.ToList().ForEach(item =>
            {
                item.MarketFee = singleMarketFee;
                item.Updater = updater;
                item.UpdateTime = DateTime.Now;
            });
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(ServiceFeeRecordsFilters filters)
        {
            var resultStr = "";

            //根据服务服务回款表进行查询
            //IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);

            //根据入账查询表进行查询
            IQueryable<ServiceFeeRecordsDto> query = QueryPaymentData(filters);

            if (null != query && query.Count() > 0)
            {
                resultStr += "  入账金额合计：" + String.Format("{0:N2}", await query.Select(x => x.EntryAmount).SumAsync()) + "元；";
                resultStr += "  优惠金额合计：" + String.Format("{0:N2}", await query.Select(x => x.PreferentialAmount).SumAsync()) + "元；";
                resultStr += "  优惠月数合计：" + await query.Select(x => x.PreferentialMonths).SumAsync() + "个月；";
            }
            return resultStr;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ServiceFeeRecordsDto>> SearchAsync(ServiceFeeRecordsFilters filters)
        {
            if (filters == null)
                return new PagedResult<ServiceFeeRecordsDto>(1, 0);

            //根据服务服务回款表进行查询
            //IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);

            //根据入账查询表进行查询
            IQueryable<ServiceFeeRecordsDto> query = QueryPaymentData(filters);

            var querySelect = query.Select(x => new ServiceFeeRecordsDto
            {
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
                ReceivableAmount = x.ReceivableAmount,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                NextTimePayDate = x.NextTimePayDate,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                IsAbnormal = x.IsAbnormal,
                Remarks = x.Remarks,
                MarketFee = x.MarketFee,
                CheckStatus = x.CheckStatus,
                IsCanCancelEntry = x.IsCanCancelEntry,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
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

            return new PagedResult<ServiceFeeRecordsDto>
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
        public async Task<bool> ImportExcel(ServiceFeeRecordsFilters filters)
        {
            var usersList = await _context.Users.Where(item => !item.IsDeleted).ToListAsync();

            //根据服务服务回款表进行查询
            //IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);

            //根据入账查询表进行查询
            IQueryable<ServiceFeeRecordsDto> query = QueryPaymentData(filters);

            var queryData = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("审核状态", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("安装时间", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("入账金额", typeof(string));
            dt.Columns.Add("入账时间", typeof(string));
            dt.Columns.Add("入账方式", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("市场费", typeof(string));

            foreach (ServiceFeeRecordsDto ve in queryData)
            {
                DataRow row = dt.NewRow();
                row["审核状态"] = ve.CheckStatus;
                row["单位名称"] = ve.CostomerUnit;
                row["车牌号"] = ve.CarNum;
                row["车载号"] = ve.TerminalID;
                row["第一签约人"] = ve.FirstSigner;
                row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                row["安装时间"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                row["入账业务员"] = ve.EntryBusiness.Length == 20 ? (usersList.Where(x => x.Id == ve.EntryBusinessId).FirstOrDefault() == null ? "" : usersList.Where(x => x.Id == ve.EntryBusinessId).FirstOrDefault().RealName) : ve.EntryBusiness;
                row["入账金额"] = ve.EntryAmount;
                row["入账时间"] = ve.EntryDate == null ? "" : Convert.ToDateTime(ve.EntryDate).ToString("yyyy-MM-dd");
                row["入账方式"] = ve.EntryType;
                row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                row["市场费"] = ve.MarketFee;
                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务服务费回款资料.xls";
            //引用样式
            ExcelHelper eh = new(path);
            var sheetname = "财务服务费回款资料";
            int count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

            if (count == 0 || count == -1)
                return false;

            return true;
        }

        /// <summary>
        /// 获取过滤后的基础资料数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<ServiceFeeRecordsDto> QueryFilterData(ServiceFeeRecordsFilters filters)
        {
            var query = from s in _context.ServiceFeeRecords
                        join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                        where !s.IsDeleted && !b.IsDeleted
                        select new ServiceFeeRecordsDto
                        {
                            BasicInformationId = s.BasicInformationId,
                            InstallId = s.InstallId,
                            BatchId = s.BatchId,
                            CostomerUnit = s.CostomerUnit,
                            MotorCade = s.MotorCade,
                            CarNum = s.CarNum,
                            CarNum_query = s.CarNum_query,
                            SelfMadeNumber = s.SelfMadeNumber,
                            TerminalID = s.TerminalID,
                            EquipmentName = s.EquipmentName,
                            DepartmentId = s.DepartmentId,
                            DepartmentName = s.DepartmentName,
                            BusinessId = s.BusinessId,
                            Business = s.Business,
                            EntryBusinessId = s.EntryBusinessId,
                            EntryBusiness = s.EntryBusiness,
                            FirstSignerId = s.FirstSignerId,
                            FirstSigner = s.FirstSigner,
                            FirstSigningTime = s.FirstSigningTime,
                            InstallDate = s.InstallDate,
                            ReceivableAmount = s.ReceivableAmount,
                            EntryAmount = s.EntryAmount,
                            EntryDate = s.EntryDate,
                            EntryType = s.EntryType,
                            CostType = s.CostType,
                            NextTimePayDate = s.NextTimePayDate,
                            PreferentialAmount = s.PreferentialAmount,
                            PreferentialMonths = s.PreferentialMonths,
                            IsAbnormal = s.IsAbnormal,
                            Remarks = s.Remarks,
                            MarketFee = s.MarketFee,
                            CheckStatus = s.CheckStatus,
                            IndustryCustomerAccountId=s.IndustryCustomerAccountId,
                            IsCanCancelEntry = string.IsNullOrEmpty(b.OldContent) ? false : true,
                            Id = s.Id,
                            CreateDateTime = s.CreateDateTime,
                            Creator = s.Creator,
                            Updater = s.Updater,
                            UpdateTime = s.UpdateTime,
                            IsDeleted = s.IsDeleted
                        };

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
            if (filters.EntryAmount > 0)
            {
                query = query.Where(x => x.EntryAmount == filters.EntryAmount);
            }
            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType == filters.EntryType);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.EntryBusinessId != null && filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            if (filters.IndustryCustomerAccountId.IsNotBlank() && filters.IndustryCustomerAccountId != "undefined")
            {
                query = query.Where(x => x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId);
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
        /// 获取过滤后的基础资料数据-关联入账查询表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<ServiceFeeRecordsDto> QueryPaymentData(ServiceFeeRecordsFilters filters)
        {
            var query = from s in _context.Collection
                        join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                        where !s.IsDeleted && !b.IsDeleted && s.CostType == "服务费"
                        select new ServiceFeeRecordsDto
                        {
                            BasicInformationId = s.BasicInformationId,
                            InstallId = s.InstallId,
                            BatchId = s.BatchId,
                            CostomerUnit = s.CostomerUnit,
                            MotorCade = s.MotorCade,
                            CarNum = s.CarNum,
                            CarNum_query = s.CarNum_query,
                            SelfMadeNumber = s.SelfMadeNumber,
                            TerminalID = s.TerminalID,
                            EquipmentName = s.EquipmentName,
                            DepartmentId = s.DepartmentId,
                            DepartmentName = s.DepartmentName,
                            BusinessId = s.BusinessId,
                            Business = s.Business,
                            EntryBusinessId = s.EntryBusinessId,
                            EntryBusiness = s.EntryBusiness,
                            FirstSignerId = s.FirstSignerId,
                            FirstSigner = s.FirstSigner,
                            FirstSigningTime = s.FirstSigningTime,
                            InstallDate = s.InstallDate,
                            ReceivableAmount = s.ReceivableAmount,
                            EntryAmount = s.EntryAmount,
                            EntryDate = s.EntryDate,
                            EntryType = s.EntryType,
                            CostType = s.CostType,
                            NextTimePayDate = s.NextTimePayDate,
                            PreferentialAmount = s.PreferentialAmount,
                            PreferentialMonths = s.PreferentialMonths,
                            IsAbnormal = s.IsAbnormal,
                            Remarks = s.Remarks,
                            MarketFee = s.MarketFee,
                            CheckStatus = s.CheckStatus,
                            IndustryCustomerAccountId = s.IndustryCustomerAccountId,
                            IsCanCancelEntry = string.IsNullOrEmpty(b.OldContent) ? false : true,
                            Id = s.Id,
                            CreateDateTime = s.CreateDateTime,
                            Creator = s.Creator,
                            Updater = s.Updater,
                            UpdateTime = s.UpdateTime,
                            IsDeleted = s.IsDeleted
                        };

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
            if (filters.EntryAmount > 0)
            {
                query = query.Where(x => x.EntryAmount == filters.EntryAmount);
            }
            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType == filters.EntryType);
            }
            if (null != filters.BusinessIdArray && !filters.BusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.EntryBusinessId != null && filters.BusinessIdArray.Contains(x.EntryBusinessId));
            }
            if (filters.StartEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query = query.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            if (filters.IndustryCustomerAccountId.IsNotBlank() && filters.IndustryCustomerAccountId != "undefined")
            {
                query = query.Where(x => x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId);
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
        /// 单条取消审核查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceFeeRecordsUpdateDto> FindUpdateDtoAsync(string id)
        {
            //查询服务费回款表数据
            //var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => u.Id == id);
            //var dto = _mapper.Map<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>(entity);
            //var updatedto = _mapper.Map<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>(dto);

            //查询入账查询表数据
            var entity = await _context.Collection.FirstOrDefaultAsync(u => u.Id == id);
            var updatedto = _mapper.Map<CollectionEntity, ServiceFeeRecordsUpdateDto>(entity);

            if(null != updatedto)
            {
                var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                if (null != basicInformationIdEntity && basicInformationIdEntity.OldContent != null)
                {
                    
                    var arrs = basicInformationIdEntity.OldContent.Split('|');
                    foreach (var arr in arrs.ToList())
                    {
                        var item = arr.Split('：');
                        if (item[0] == "ThisTimePayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                            {
                                string time = "";
                                if (item[1].Contains("下午") || item[1].Contains("PM"))
                                {
                                    var arrtime = item[1].Contains("下午") ? item[1].ToString().Split("下午") : item[1].ToString().Split("PM");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else if (item[1].Contains("上午") || item[1].Contains("AM"))
                                {
                                    var arrtime = item[1].Contains("上午") ? item[1].ToString().Split("上午") : item[1].ToString().Split("AM");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else
                                {
                                    time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                updatedto.OldThisTimePayDate = Convert.ToDateTime(time);
                            }
                            else
                            {
                                updatedto.OldThisTimePayDate = new DateTime?();
                            }
                        }
                        else if (item[0] == "NextTimePayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                            {
                                string time = "";
                                if (item[1].Contains("下午"))
                                {
                                    var arrtime = item[1].ToString().Split("下午");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else if (item[1].Contains("上午"))
                                {
                                    var arrtime = item[1].ToString().Split("上午");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else
                                {
                                    time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                updatedto.OldNextTimePayDate = Convert.ToDateTime(time);
                            }
                            else
                            {
                                updatedto.OldNextTimePayDate = new DateTime?();
                            }
                        }
                        else if (item[0] == "LastPayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                            {
                                string time = "";
                                if (item[1].Contains("下午"))
                                {
                                    var arrtime = item[1].ToString().Split("下午");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).AddHours(12).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else if (item[1].Contains("上午"))
                                {
                                    var arrtime = item[1].ToString().Split("上午");
                                    string strtime = arrtime[0] + "" + arrtime[1];
                                    time = Convert.ToDateTime(strtime).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                else
                                {
                                    time = Convert.ToDateTime(item[1]).ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                updatedto.OldLastPayDate = Convert.ToDateTime(time);
                            }
                            else
                            {
                                updatedto.OldLastPayDate = new DateTime?();
                            }
                        }
                        
                    }
                }
            }

            return updatedto;

        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="updater"></param>
        /// <returns></returns>
        public async Task<bool> BackCheckAsync(ServiceFeeRecordsUpdateDto dto, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                //通过服务费回款表ID进行查询查询
                //var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);

                //通过入账查询表ID进行查询
                var entity = await _context.Collection.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);

                if (null != entity)
                {
                    var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                    if (null != basicInformationIdEntity)
                    {
                        basicInformationIdEntity.ThisTimePayDate = dto.OldThisTimePayDate;
                        basicInformationIdEntity.NextTimePayDate = dto.OldNextTimePayDate;
                        basicInformationIdEntity.LastPayDate = dto.OldLastPayDate;
                    }
                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = DateTime.Now;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    //服务费回款取消审核后，逻辑删除提成数据
                    //await _commissionService.DelCommissionOnServiceFeeRecords(entity);

                    //服务费回款取消审核后，根据入账查询表关联,逻辑删除提成数据(使用了新的方法，暂未上传新的方法)
                    //await _commissionService.DelCommissionPayment(entity);
                }

                BackCheckPayment(dto.Id, updater);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;

        }

        /// <summary>
        /// 单条取消审核时，同步修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updater"></param>
        public void BackCheckPayment(string id, string updater)
        {
            var entity = SetPaymentId(id);

            if (null != entity)
            {
                entity.CheckStatus = "未审核";
                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;
                entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";
            }
        }

    }
}
