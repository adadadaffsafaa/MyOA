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
using Microsoft.EntityFrameworkCore.ChangeTracking;
using JC.Core.Models.Finance;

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

            //去掉客户名称中的空格、回车、tab以及空行
            entity.CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");

            _context.ServiceFeeRecords.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<List<ServiceFeeRecordsEntity>> ServiceFeeRecordsList(IEnumerable<string> ids)
        {
            var query = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && ids.Contains(u.Id));
            return await query.ToListAsync();
        }

        /// <summary>
        /// 根据id集获取回款表数据
        /// </summary>
        /// <param name="ids">回款表id集</param>
        /// <returns></returns>
        public async Task<List<CollectionEntity>> ServiceFeeCollectionList(IEnumerable<string> ids)
        {
            var query = _context.Collection.Where(u => !u.IsDeleted && ids.Contains(u.Id));
            return await query.ToListAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public ServiceFeeRecordsUpdateDto BatchEdit(IEnumerable<string> ids)
        {
            #region 使用回款表后，需要删掉的
            var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var entities = _context.Collection.Where(item => ids.Contains(item.Id));
            #endregion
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
            var batchId = Guid.NewGuid().ToString("N");
            #region 使用回款表后，需要删掉的
            var serviceFeeRecordsList = _context.ServiceFeeRecords.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id));
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var collectionList = await BatchEditCollection(dto, batchId);
            #region 使用回款表后，经测试使用无Bug问题后，再删除
            //var serviceFeeRecordsIds = collectionList.Select(x => x.OldId).ToList();
            //List<ServiceFeeRecordsEntity> serviceFeeRecordsList = new();
            //if (serviceFeeRecordsIds.Count > 0)
            //{
            //    serviceFeeRecordsList = await _context.ServiceFeeRecords.Where(u => !u.IsDeleted && serviceFeeRecordsIds.Contains(u.Id)).ToListAsync();
            //}
            #endregion
            #endregion
            #region 使用回款表后，经测试使用无Bug问题后，再删除，使用回款表前，代码有用，不可删除
            foreach (var item in serviceFeeRecordsList)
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
            }
            #endregion

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量编辑服务费回款数据
        /// </summary>
        /// <param name="dto">服务费回款Dto数据</param>
        /// <param name="batchId">批量Id</param>
        /// <returns></returns>
        private async Task<List<CollectionEntity>> BatchEditCollection(ServiceFeeRecordsUpdateDto dto, string batchId)
        {
            var collectionList = await _context.Collection.Where(u => !u.IsDeleted && dto.Ids.Contains(u.Id)).ToListAsync();
            foreach (var item in collectionList)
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
            }

            return collectionList;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ServiceFeeRecordsUpdateDto dto)
        {
            #region 使用回款表后，需要删掉的
            UpdateServiceFeeRecords(dto);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //dto.Id = UpdateCollection(dto);
            #region 使用回款表，经测试使用无Bug问题后，再删除
            //if (!string.IsNullOrWhiteSpace(dto.Id))
            //    UpdateServiceFeeRecords(dto);
            #endregion
            #endregion

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新回款表数据
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        private string UpdateCollection(ServiceFeeRecordsUpdateDto dto)
        {
            var entity = _context.Collection.FirstOrDefault(u => u.Id == dto.Id);
            if (entity != null)
            {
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

            return entity?.OldId;
        }

        /// <summary>
        /// 更新服务费回款数据
        /// </summary>
        /// <param name="dto">模型</param>
        private void UpdateServiceFeeRecords(ServiceFeeRecordsUpdateDto dto)
        {
            var entity = _context.ServiceFeeRecords.FirstOrDefault(u => u.Id == dto.Id);
            if (entity != null)
            {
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
        }

        /// <summary>
        /// 更新市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateMarketFee(ServiceFeeRecordsUpdateDto dto)
        {
            var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);
            if (null != serviceFeeRecordsEntity)
            {
                serviceFeeRecordsEntity.MarketFee = dto.MarketFee;

                if (null == serviceFeeRecordsEntity.ThisTimePayDate) //如果本次应缴费时间为空，则根据批量Id从服务费批量收款记录表中查询数据
                {
                    serviceFeeRecordsEntity.ThisTimePayDate = _serviceFeeBatchPaymentService.GetLastTimePayDate(serviceFeeRecordsEntity.BatchId, serviceFeeRecordsEntity.NextTimePayDate);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<ServiceFeeRecordsDto> FindAsync(string id)
        {
            #region 使用回款表后，需要删掉的
            var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>(entity);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var entity = await _context.Collection.FirstOrDefaultAsync(u => u.Id == id);
            //var dto = _mapper.Map<CollectionEntity, ServiceFeeRecordsDto>(entity);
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
            var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));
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
                var entities = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var entities = _context.Collection.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                #endregion
                if (null != entities && entities.Count > 0)
                {
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //var oldIds = entities.Select(x => x.OldId);
                    //BatchCheckServiceFeeRecords(oldIds, updater, updateTime);
                    #endregion
                    var basicInformationIds = entities.Select(x => x.BasicInformationId);
                    var industryCustomerAccountIds = entities.Select(x => x.IndustryCustomerAccountId);

                    //查找续费证明集合
                    var gpsRenewalProveList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "未回款" && basicInformationIds.Contains(x.BasicInformationId)).ToList();

                    var basicInformationList = _context.BasicInformation.Where(u => !u.IsDeleted && basicInformationIds.Contains(u.Id)).ToList();
                    var carNumArrays = basicInformationList.Select(x => x.CarNum);
                    var installIdArrays = basicInformationList.Select(x => x.InstallId);
                    var queryBasicInformationList =await _context.BasicInformation.Where(u => !u.IsDeleted && installIdArrays.Contains(u.InstallId) && carNumArrays.Contains(u.CarNum)).ToListAsync();
                    foreach (var entity in entities)
                    {
                        entity.CheckStatus = "已审核";
                        entity.Updater = updater;
                        entity.UpdateTime = updateTime;
                        entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
                        var basicInformation = basicInformationList.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                        if (null != basicInformation)
                        {
                            basicInformation.SelfMadeNumber = entity.SelfMadeNumber;
                            basicInformation.CostomerUnit = entity.CostomerUnit;
                            basicInformation.EquipmentName = entity.EquipmentName;
                            basicInformation.InstallDate = entity.InstallDate;
                            basicInformation.DepartmentId = entity.DepartmentId;
                            basicInformation.DepartmentName = entity.DepartmentName;
                            basicInformation.BusinessId = entity.BusinessId;
                            basicInformation.Business = entity.Business;
                            basicInformation.FirstSignerId = entity.FirstSignerId;
                            basicInformation.FirstSigner = entity.FirstSigner;
                            basicInformation.FirstSigningTime = entity.FirstSigningTime;
                            //basicInformationEntity.NextTimePayDate = item.NextTimePayDate;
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

                            basicInformation.OldContent = "ThisTimePayDate：" + basicInformation.ThisTimePayDate + "|NextTimePayDate：" + basicInformation.NextTimePayDate + "|LastPayDate：" + basicInformation.LastPayDate
                                               + "|MarketFee：" + basicInformation.MarketFee + "|EntryBusinessId：" + basicInformation.EntryBusinessId + "|EntryBusiness：" + basicInformation.EntryBusiness + "|ServiceFee：" + basicInformation.ServiceFee;

                            //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                            if (entity.NextTimePayDate > basicInformation.NextTimePayDate)
                            {
                                basicInformation.ThisTimePayDate = entity.ThisTimePayDate;
                                basicInformation.NextTimePayDate = entity.NextTimePayDate;
                            }
                            basicInformation.LastPayDate = entity.EntryDate;
                            basicInformation.MarketFee = entity.MarketFee;
                            basicInformation.EntryBusinessId = entity.EntryBusinessId;
                            basicInformation.EntryBusiness = entity.EntryBusiness;
                            if (basicInformation.ServiceFee != entity.EntryAmount && basicInformation.ServiceFee != 0)
                            {
                                str += " 【" + DateTime.Now + "|原服务费：" + basicInformation.ServiceFee + "|审核后变更" + entity.EntryAmount + "】";
                                basicInformation.ServiceFee = entity.EntryAmount;
                            }

                            basicInformation.ModifiedContents = str;

                            //查询该辆车(必须是安装单流转进来的数据)同一笔安装单下的其他设备并同步更新他的下次缴费时间跟最后入账时间
                            if (basicInformation.InstallId.IsNotBlank())
                            {
                                var queryList = queryBasicInformationList.Where(x => x.Id != basicInformation.Id && x.CarNum == basicInformation.CarNum && x.InstallId == basicInformation.InstallId).ToList();

                                foreach (var query in queryList)
                                {
                                    query.OldContent = "ThisTimePayDate：" + query.ThisTimePayDate + "|NextTimePayDate：" + query.NextTimePayDate + "|LastPayDate：" + query.LastPayDate
                                                  + "|MarketFee：" + query.MarketFee + "|EntryBusinessId：" + query.EntryBusinessId + "|EntryBusiness：" + query.EntryBusiness;

                                    if (entity.NextTimePayDate > query.NextTimePayDate)
                                    {
                                        var modifiedContents = "【" + DateTime.Now + "财务审核，同一笔安装单下其他设备入账同步更新缴费时间|原上次缴费时间：" + query.ThisTimePayDate + "|审核后变更" + entity.ThisTimePayDate + "|原下次缴费时间：" + query.NextTimePayDate + "|审核后变更" + entity.NextTimePayDate + "】";
                                        query.ThisTimePayDate = entity.ThisTimePayDate;
                                        query.NextTimePayDate = entity.NextTimePayDate;
                                        query.ModifiedContents += modifiedContents;
                                    }

                                    query.LastPayDate = entity.EntryDate;
                                    query.MarketFee = entity.MarketFee;
                                    query.EntryBusinessId = entity.EntryBusinessId;
                                    query.EntryBusiness = entity.EntryBusiness;
                                }
                            }
                        }

                        //查找该辆车的续费证明并标记为已回款
                        //条件为服务有效期开始，结束时间跟金额都必须相等
                        var gpsRenewalProve = gpsRenewalProveList.FirstOrDefault(x => !x.IsDeleted && x.BasicInformationId == entity.BasicInformationId && x.ServeValidStartDate == entity.ThisTimePayDate && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                        if (gpsRenewalProve != null)
                        {
                            gpsRenewalProve.PaymentState = "已回款";
                        }
                        #region 使用回款表后，需要删掉的
                        await _commissionService.AddCommissionOnServiceFeeRecords(entity);
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        //await _commissionService.AddServiceFeeCollectionCommission(entity);
                        #endregion
                    }

                    #region 使用回款表后，需要删掉的
                    var serviceFeeRecordsList = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //var serviceFeeRecordsList = _context.Collection.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    #endregion
                    var industryCustomerMessageList = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    foreach (var industryCustomerAccountId in industryCustomerAccountIds)
                    {
                        if (!string.IsNullOrWhiteSpace(industryCustomerAccountId))
                        {
                            var queryServiceFeeRecordsCount = serviceFeeRecordsList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId && x.CheckStatus != "已审核").Count();
                            var industryCustomerMessage = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId);
                            if (queryServiceFeeRecordsCount == 0) // 在服务费回款表数据中，该行业客户入账Id对应的都是已审核数据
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
        /// 批量更新服务费回款审核状态
        /// </summary>
        /// <param name="oldIds">服务费回款表Id</param>
        /// <param name="updater">更新人</param>
        /// <param name="updateTime">更新时间</param>
        private void BatchCheckServiceFeeRecords(IEnumerable<string> oldIds, string updater, DateTime updateTime)
        {
            if (oldIds.Any())
            {
                var serviceFeeRecordsList = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && oldIds.Contains(item.Id)).ToList();
                foreach (var serviceFeeRecords in serviceFeeRecordsList)
                {
                    serviceFeeRecords.CheckStatus = "已审核";
                    serviceFeeRecords.Updater = updater;
                    serviceFeeRecords.UpdateTime = updateTime;
                    serviceFeeRecords.ThisTimePayDate = serviceFeeRecords.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(serviceFeeRecords.BatchId, serviceFeeRecords.NextTimePayDate) : serviceFeeRecords.ThisTimePayDate;
                    serviceFeeRecords.Remarks = serviceFeeRecords.Remarks + " 【在" + serviceFeeRecords.UpdateTime + "时刻，" + serviceFeeRecords.Updater + "操作了审核】";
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
                ServiceFeeRecordsEntity entity = await CheckServiceFeeRecords(id, updater, updateTime);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //CollectionEntity entity = await CheckCollection(id, updater, updateTime);
                #endregion
                #region 使用回款表，经测试使用无Bug问题后，再删除
                //await CheckServiceFeeRecords(entity.OldId, updater, updateTime);
                #endregion
                var basicInformation = _context.BasicInformation.FirstOrDefault(u => !u.IsDeleted && u.Id == entity.BasicInformationId);
                if (null != basicInformation)
                {
                    basicInformation.SelfMadeNumber = entity.SelfMadeNumber;
                    basicInformation.CostomerUnit = entity.CostomerUnit;
                    basicInformation.EquipmentName = entity.EquipmentName;
                    basicInformation.InstallDate = entity.InstallDate;
                    basicInformation.DepartmentId = entity.DepartmentId;
                    basicInformation.DepartmentName = entity.DepartmentName;
                    basicInformation.BusinessId = entity.BusinessId;
                    basicInformation.Business = entity.Business;
                    basicInformation.FirstSignerId = entity.FirstSignerId;
                    basicInformation.FirstSigner = entity.FirstSigner;
                    basicInformation.FirstSigningTime = entity.FirstSigningTime;
                    //basicInformationEntity.NextTimePayDate = entity.NextTimePayDate;
                    var str = basicInformation.ModifiedContents;
                   /* if (basicInformation.CarNum != entity.CarNum)
                        str += " 【" + DateTime.Now + "|原车牌：" + basicInformation.CarNum + "|" + entity.Updater + "】";
                    if ((!basicInformation.MotorCade.IsBlank() && !entity.MotorCade.IsBlank()) && basicInformation.MotorCade != entity.MotorCade)
                        str += " 【" + DateTime.Now + "|原车队：" + basicInformation.MotorCade + "|" + entity.Updater + "】";
                    if (basicInformation.TerminalID != entity.TerminalID)
                        str += " 【" + DateTime.Now + "|原车载号：" + basicInformation.TerminalID + "|" + entity.Updater + "】";
                    basicInformation.CarNum = entity.CarNum;
                    basicInformation.CarNum_query = entity.CarNum_query;
                    basicInformation.TerminalID = entity.TerminalID;
                    basicInformation.MotorCade = entity.MotorCade;*/

                    basicInformation.OldContent = "ThisTimePayDate：" + basicInformation.ThisTimePayDate + "|NextTimePayDate：" + basicInformation.NextTimePayDate + "|LastPayDate：" + basicInformation.LastPayDate
                                               + "|MarketFee：" + basicInformation.MarketFee + "|EntryBusinessId：" + basicInformation.EntryBusinessId + "|EntryBusiness：" + basicInformation.EntryBusiness + "|ServiceFee：" + basicInformation.ServiceFee;

                    //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                    if (entity.NextTimePayDate > basicInformation.NextTimePayDate)
                    {
                        basicInformation.ThisTimePayDate = entity.ThisTimePayDate;
                        basicInformation.NextTimePayDate = entity.NextTimePayDate;
                    }
                    basicInformation.LastPayDate = entity.EntryDate;
                    basicInformation.MarketFee = entity.MarketFee;
                    basicInformation.EntryBusinessId = entity.EntryBusinessId;
                    basicInformation.EntryBusiness = entity.EntryBusiness;
                    if (basicInformation.ServiceFee != entity.EntryAmount && basicInformation.ServiceFee != 0)
                    {
                        str += " 【" + DateTime.Now + "|原服务费：" + basicInformation.ServiceFee + "|审核后变更" + entity.EntryAmount + "|" + entity.Updater + "】";
                        basicInformation.ServiceFee = entity.EntryAmount;
                    }

                    basicInformation.ModifiedContents = str;

                    //查询该辆车(必须是安装单流转进来的数据)同一笔安装单下的其他设备并同步更新他的下次缴费时间跟最后入账时间
                    if (basicInformation.InstallId.IsNotBlank())
                    {
                        var queryList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.Id != basicInformation.Id && x.CarNum == basicInformation.CarNum && x.InstallId == basicInformation.InstallId).ToListAsync();
                        foreach (var query in queryList)
                        {
                            query.OldContent = "ThisTimePayDate：" + query.ThisTimePayDate + "|NextTimePayDate：" + query.NextTimePayDate + "|LastPayDate：" + query.LastPayDate
                                                   + "|MarketFee：" + query.MarketFee + "|EntryBusinessId：" + query.EntryBusinessId + "|EntryBusiness：" + query.EntryBusiness;

                            //入账的下次缴费时间大于基础资料的下次缴费时间时才会更新基础资料的下次缴费时间
                            if (entity.NextTimePayDate > query.NextTimePayDate)
                            {
                                var modifiedContents = "【" + DateTime.Now + "财务审核，同一笔安装单下其他设备入账同步更新缴费时间|原上次缴费时间：" + query.ThisTimePayDate + "|审核后变更" + entity.ThisTimePayDate + "|原下次缴费时间：" + query.NextTimePayDate + "|审核后变更" + entity.NextTimePayDate + "】";
                                query.ThisTimePayDate = entity.ThisTimePayDate;
                                query.NextTimePayDate = entity.NextTimePayDate;
                                query.ModifiedContents += modifiedContents;
                            }
                            query.LastPayDate = entity.EntryDate;
                            query.MarketFee = entity.MarketFee;
                            query.EntryBusinessId = entity.EntryBusinessId;
                            query.EntryBusiness = entity.EntryBusiness;
                        }
                    }
                }

                //查找该辆车的续费证明并标记为已回款
                //条件为服务有效期开始，结束时间跟金额都必须相等
                var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "未回款" && x.BasicInformationId == entity.BasicInformationId && x.ServeValidStartDate == entity.ThisTimePayDate && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                if(gpsRenewalProve != null)
                {
                    gpsRenewalProve.PaymentState = "已回款";
                }

                if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                {
                    #region 使用回款表后，需要删掉的
                    var queryServiceFeeRecordsCount = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "已审核" && x.Id != entity.Id).Count();
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //var queryServiceFeeRecordsCount = _context.Collection.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "已审核" && x.Id != entity.Id).Count();
                    #endregion
                    var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                    if (queryServiceFeeRecordsCount == 0) // 在服务费回款表数据中，该行业客户入账Id对应的都是已审核数据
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
                await _commissionService.AddCommissionOnServiceFeeRecords(entity);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //await _commissionService.AddServiceFeeCollectionCommission(entity);
                #endregion

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 审核服务费回款数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="updater">操作人</param>
        /// <param name="updateTime">操作时间</param>
        /// <returns></returns>
        private async Task<ServiceFeeRecordsEntity> CheckServiceFeeRecords(string id, string updater, DateTime updateTime)
        {
            ServiceFeeRecordsEntity entity = new();
            if (!string.IsNullOrWhiteSpace(id))
            {
                entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
                entity.CheckStatus = "已审核";
                entity.Updater = updater;
                entity.UpdateTime = updateTime;
                entity.ThisTimePayDate = entity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(entity.BatchId, entity.NextTimePayDate) : entity.ThisTimePayDate;
                entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了审核】";
            }
            return entity;
        }

        /// <summary>
        /// 审核服务费回款数据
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
            collectionEntity.ThisTimePayDate = collectionEntity.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(collectionEntity.BatchId, collectionEntity.NextTimePayDate) : collectionEntity.ThisTimePayDate;
            collectionEntity.Remarks = collectionEntity.Remarks + " 【在" + collectionEntity.UpdateTime + "时刻，" + collectionEntity.Updater + "操作了审核】";

            return collectionEntity;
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
                var entities = _context.ServiceFeeRecords.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToList();
                if (null != entities && entities.Count > 0)
                {
                    var industryCustomerAccountIds = entities.Select(x => x.IndustryCustomerAccountId);
                    var basicInformationIdArray = entities.Select(x => x.BasicInformationId).ToArray();

                    //查找续费证明集合
                    var gpsRenewalProveList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "已回款" && basicInformationIdArray.Contains(x.BasicInformationId)).ToList();

                    var basicInformationList = await _context.BasicInformation.Where(item => !item.IsDeleted && basicInformationIdArray.Contains(item.Id)).ToListAsync();
                    var carNumArrays = basicInformationList.Select(x => x.CarNum);
                    var installIdArrays = basicInformationList.Select(x => x.InstallId);
                    var queryBasicInformationList = await _context.BasicInformation.Where(u => !u.IsDeleted && installIdArrays.Contains(u.InstallId) && carNumArrays.Contains(u.CarNum)).ToListAsync();
                    foreach (var entity in entities)
                    {
                        var basicInformation = basicInformationList.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                        if (null != basicInformation)
                        {
                            var queryList = queryBasicInformationList.Where(x => x.CarNum == basicInformation.CarNum && x.InstallId == basicInformation.InstallId).ToList();

                            foreach (var query in queryList)
                            {
                                if (query.OldContent != null)
                                {
                                    //恢复基础资料相关字段数据
                                    var arrs = query.OldContent.Split('|');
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
                                                query.ThisTimePayDate = Convert.ToDateTime(time);
                                            }
                                            else
                                            {
                                                query.ThisTimePayDate = new DateTime?();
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
                                                query.NextTimePayDate = Convert.ToDateTime(time);
                                            }
                                            else
                                            {
                                                query.NextTimePayDate = new DateTime?();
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
                                                query.LastPayDate = Convert.ToDateTime(time);
                                            }
                                            else
                                            {
                                                query.LastPayDate = new DateTime?();
                                            }
                                        }
                                        else if (item[0] == "MarketFee")
                                        {
                                            if (!string.IsNullOrEmpty(item[1]))
                                                query.MarketFee = Convert.ToDecimal(item[1]);
                                        }
                                        else if (item[0] == "EntryBusinessId")
                                        {
                                            if (!string.IsNullOrEmpty(item[1]))
                                                query.EntryBusinessId = item[1];
                                        }
                                        else if (item[0] == "EntryBusiness")
                                        {
                                            if (!string.IsNullOrEmpty(item[1]))
                                                query.EntryBusiness = item[1];
                                        }
                                        else if (item[0] == "ServiceFee")
                                        {
                                            if (!string.IsNullOrEmpty(item[1]))
                                            {
                                                // 尝试将字符串转换为 decimal
                                                if (decimal.TryParse(item[1], out decimal result))
                                                {
                                                    // 转换成功，输出结果
                                                    query.ServiceFee = result;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        //查找该辆车的续费证明并标记为未回款
                        //条件为服务有效期开始，结束时间跟金额都必须相等
                        var gpsRenewalProve = gpsRenewalProveList.FirstOrDefault(x => !x.IsDeleted && x.BasicInformationId == entity.BasicInformationId && x.ServeValidStartDate == entity.ThisTimePayDate && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                        if (gpsRenewalProve != null)
                        {
                            gpsRenewalProve.PaymentState = "未回款";
                        }

                        entity.CheckStatus = "未审核";
                        entity.Updater = updater;
                        entity.UpdateTime = DateTime.Now;
                        entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                        await _commissionService.DelCommissionOnServiceFeeRecords(entity);
                    }

                    var serviceFeeRecordsList = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    var industryCustomerMessageList = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && industryCustomerAccountIds.Contains(x.IndustryCustomerAccountId)).ToList();
                    foreach (var industryCustomerAccountId in industryCustomerAccountIds)
                    {
                        if (!string.IsNullOrWhiteSpace(industryCustomerAccountId))
                        {
                            var queryServiceFeeRecordsCount = serviceFeeRecordsList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId && x.CheckStatus != "未审核").Count();
                            var industryCustomerMessage = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == industryCustomerAccountId);
                            if (queryServiceFeeRecordsCount == 0) // 在服务费回款表数据中，该行业客户入账Id对应的都是未审核数据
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
                var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
                if (null != entity)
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

                    if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                    {
                        var queryServiceFeeRecordsCount = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
                        var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                        if (queryServiceFeeRecordsCount == 0) // 在服务费回款表数据中，该行业客户入账Id对应的都是未审核数据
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
                    var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && x.IsWrittenOff && x.PaymentState == "已回款" && x.BasicInformationId == entity.BasicInformationId && x.ServeValidStartDate == entity.ThisTimePayDate && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                    if (gpsRenewalProve != null)
                    {
                        gpsRenewalProve.PaymentState = "未回款";
                    }

                    await _commissionService.DelCommissionOnServiceFeeRecords(entity);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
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
            var updateTime = DateTime.Now;
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var serviceFeeRecordsEntity = _context.Collection.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                #endregion
                if (null != serviceFeeRecordsEntity) //取消服务费入账，需要逻辑删掉服务费收款记录数据
                {
                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //UpdataServiceFeeRecords(serviceFeeRecordsEntity.OldId, updater, updateTime);
                    #endregion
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
                    basicInformationIdEntity.UpdateTime = updateTime;

                    serviceFeeRecordsEntity.Remarks = serviceFeeRecordsEntity.Remarks + " 【在" + basicInformationIdEntity.UpdateTime + "时刻，" + basicInformationIdEntity.Updater + "操作了取消入账】";
                    serviceFeeRecordsEntity.IsDeleted = true;
                    serviceFeeRecordsEntity.Updater = updater;
                    serviceFeeRecordsEntity.UpdateTime = basicInformationIdEntity.UpdateTime;

                    var industryCustomerAccountDetails = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(x => x.Id == serviceFeeRecordsEntity.InstallId);
                    if (industryCustomerAccountDetails != null)
                    {
                        var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == industryCustomerAccountDetails.IndustryCustomerAccountId);
                        if (industryCustomerAccount != null)
                        {
                            industryCustomerAccountDetails.IsEntry = false;
                            industryCustomerAccountDetails.Updater = updater;
                            industryCustomerAccountDetails.UpdateTime = updateTime;

                            industryCustomerAccount.IsEntry = false;
                            industryCustomerAccount.CarCount += 1;
                            industryCustomerAccount.Money += industryCustomerAccountDetails.Money;
                            industryCustomerAccount.Updater = updater;
                            industryCustomerAccount.UpdateTime = updateTime;
                        }
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 更新服务费回款记录数据
        /// </summary>
        /// <param name="id">服务费回款记录id</param>
        /// <param name="updater">更新人</param>
        /// <param name="updateTime">更新时间</param>
        private void UpdataServiceFeeRecords(string id, string updater, DateTime updateTime)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && item.Id == id);
                if (serviceFeeRecordsEntity != null)
                {
                    serviceFeeRecordsEntity.Remarks = serviceFeeRecordsEntity.Remarks + " 【在" + updateTime + "时刻，" + updater + "操作了取消入账】";
                    serviceFeeRecordsEntity.IsDeleted = true;
                    serviceFeeRecordsEntity.Updater = updater;
                    serviceFeeRecordsEntity.UpdateTime = updateTime;
                }
            }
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
            var count = ids.Count();
            var singleMarketFee = marketFee / count;
            var entities = _context.ServiceFeeRecords.Where(item => ids.Contains(item.Id));
            entities.ToList().ForEach(item =>
            {
                item.MarketFee = singleMarketFee;
                item.Updater = updater;
                item.UpdateTime = DateTime.Now;
            });
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> CalculateSumByFilters(ServiceFeeRecordsFilters filters)
        {
            var resultStr = "";

            #region 使用回款表后，需要删掉的
            IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<ServiceFeeRecordsDto> query = QueryCollectionFilterData(filters);
            #endregion

            if (null != query && query.Any())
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

            #region 使用回款表后，需要删掉的
            IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<ServiceFeeRecordsDto> query = QueryCollectionFilterData(filters);
            #endregion

            var queryList = await query.ToListAsync();

            var abnormalCarSum = queryList.Where(x =>x.LastRecordedNextTimePayDate == null || !(x.LastRecordedNextTimePayDate != null && x.NextTimePayDate >= x.LastRecordedNextTimePayDate.Value.AddYears(1).AddDays(-1)  && x.NextTimePayDate <= x.LastRecordedNextTimePayDate.Value.AddYears(1).AddDays(1))).Count();
            var amountAbnormalCarSum = queryList.Where(x => x.EntryAmount != x.LastEntryAmount ).Count();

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
                LastEntryAmount = x.LastEntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                ThisTimePayDate = x.ThisTimePayDate,
                NextTimePayDate = x.NextTimePayDate,
                LastRecordedNextTimePayDate = x.LastRecordedNextTimePayDate,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                IsAbnormal = x.IsAbnormal,
                Remarks = x.Remarks,
                MarketFee = x.MarketFee,
                CheckStatus = x.CheckStatus,
                IsCanCancelEntry = x.IsCanCancelEntry,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                AbnormalCarSum= abnormalCarSum.ToString(),
                AmountAbnormalCarSum = amountAbnormalCarSum.ToString(),
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (string.IsNullOrEmpty(filters.sidx))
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

            var querySelectList = await querySelect.ToListAsync();
            var basicInformationIds = querySelectList.Select(x=>x.BasicInformationId).ToList();
            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIds.Contains(x.Id)).ToListAsync();

            if (basicInformationList.Count > 0)
            {
                foreach (var item in querySelectList)
                {
                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                    if (basicInformation != null)
                    {
                        item.IsCanCancelEntry = !string.IsNullOrEmpty(basicInformation.OldContent);
                    }
                }
            }

            return new PagedResult<ServiceFeeRecordsDto>
            {
                rows = querySelectList,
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

            #region 使用回款表后，需要删掉的
            IQueryable<ServiceFeeRecordsDto> query = QueryFilterData(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //IQueryable<ServiceFeeRecordsDto> query = QueryCollectionFilterData(filters);
            #endregion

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
            dt.Columns.Add("本次应缴费时间", typeof(string));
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
                row["本次应缴费时间"] = ve.ThisTimePayDate == null ? "" : Convert.ToDateTime(ve.ThisTimePayDate).ToString("yyyy-MM-dd");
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
                        where !s.IsDeleted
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
                            LastEntryAmount=s.LastEntryAmount,
                            EntryDate = s.EntryDate,
                            EntryType = s.EntryType,
                            CostType = s.CostType,
                            ThisTimePayDate = s.ThisTimePayDate,
                            NextTimePayDate = s.NextTimePayDate,
                            LastRecordedNextTimePayDate=s.LastRecordedNextTimePayDate,
                            PreferentialAmount = s.PreferentialAmount,
                            PreferentialMonths = s.PreferentialMonths,
                            IsAbnormal = s.IsAbnormal,
                            Remarks = s.Remarks,
                            MarketFee = s.MarketFee,
                            CheckStatus = s.CheckStatus,
                            IndustryCustomerAccountId = s.IndustryCustomerAccountId,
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
            if (filters.QueryAbnormalCarSum)
            {
                query = query.Where(x => x.LastRecordedNextTimePayDate == null || !(x.LastRecordedNextTimePayDate != null && x.NextTimePayDate >= x.LastRecordedNextTimePayDate.Value.AddYears(1).AddDays(-1) && x.NextTimePayDate <= x.LastRecordedNextTimePayDate.Value.AddYears(1).AddDays(1)));
            }
            if (filters.QueryAmountSearchAbnormalCarSum)
            {
                query = query.Where(x => x.EntryAmount != x.LastEntryAmount);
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
        private IQueryable<ServiceFeeRecordsDto> QueryCollectionFilterData(ServiceFeeRecordsFilters filters)
        {
            var query = from s in _context.Collection
                        where !s.IsDeleted && s.CostType == "服务费"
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
        /// 服务费回款取消审核页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceFeeRecordsUpdateDto> FindUpdateDtoAsync(string id)
        {
            #region 使用回款表后，需要删掉的
            var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>(entity);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var CollectionEntity = await _context.Collection.FirstOrDefaultAsync(item => item.Id == id);
            //var entity = _mapper.Map<CollectionEntity, ServiceFeeRecordsEntity>(CollectionEntity);
            //var dto = _mapper.Map<ServiceFeeRecordsEntity, ServiceFeeRecordsDto>(entity);
            #endregion
            var updatedto = _mapper.Map<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>(dto);
            if (null != updatedto)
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
                        else if (item[0] == "MarketFee")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                updatedto.OldMarketFee = Convert.ToDecimal(item[1]);
                        }
                        else if (item[0] == "EntryBusinessId")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                updatedto.OldEntryBusinessId = item[1];
                        }
                        else if (item[0] == "EntryBusiness")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                updatedto.OldEntryBusiness = item[1];
                        }
                        else if (item[0] == "ServiceFee")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                            {
                                // 尝试将字符串转换为 decimal
                                if (decimal.TryParse(item[1], out decimal result))
                                {
                                    // 转换成功，输出结果
                                    updatedto.OldServiceFee = result;
                                }
                            }
                        }
                    }
                }
            }

            return updatedto;
        }

        /// <summary>
        /// 取消审核
        /// </summary>
        /// <param name="dto">服务费回款更新Dto</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> BackCheckAsync(ServiceFeeRecordsUpdateDto dto, string updater)
        {
            var boolFlag = false;
            var updateTime = DateTime.Now;
            using (var transaction = _context.Database.BeginTransaction())
            {
                #region 使用回款表后，需要删掉的
                var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == dto.Id);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var entity = _context.Collection.FirstOrDefault(u => !u.IsDeleted && u.Id == dto.Id);
                #endregion
                if (null != entity)
                {
                    var basicInformation = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && entity.BasicInformationId == item.Id);
                    if (null != basicInformation)
                    {
                        var queryList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarNum == basicInformation.CarNum && x.InstallId == basicInformation.InstallId).ToListAsync();

                        foreach (var query in queryList)
                        {
                            query.ThisTimePayDate = dto.OldThisTimePayDate;
                            query.NextTimePayDate = dto.OldNextTimePayDate;
                            query.LastPayDate = dto.OldLastPayDate;
                            query.MarketFee = dto.OldMarketFee;
                            query.EntryBusiness = dto.OldEntryBusiness;
                            query.EntryBusinessId = dto.OldEntryBusinessId;
                            query.ServiceFee = dto.OldServiceFee;
                        }
                    }

                    //查找该辆车的续费证明并标记为未回款
                    //条件为服务有效期开始，结束时间跟金额都必须相等
                    var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && x.IsWrittenOff && x.PaymentState == "已回款" && x.BasicInformationId == entity.BasicInformationId && x.ServeValidStartDate == entity.ThisTimePayDate && x.ServeValidLastDate == entity.NextTimePayDate && x.Money == entity.EntryAmount);
                    if (gpsRenewalProve != null)
                    {
                        gpsRenewalProve.PaymentState = "未回款";
                    }

                    entity.CheckStatus = "未审核";
                    entity.Updater = updater;
                    entity.UpdateTime = updateTime;
                    entity.Remarks = entity.Remarks + " 【在" + entity.UpdateTime + "时刻，" + entity.Updater + "操作了取消审核】";

                    #region 使用回款表，经测试使用无Bug问题后，再删除
                    //UpdateServiceFeeRecordsCheckStatus(entity.OldId, updateTime, updater);
                    #endregion

                    if (!string.IsNullOrWhiteSpace(entity.IndustryCustomerAccountId))
                    {
                        #region 使用回款表后，需要删掉的
                        var queryServiceFeeRecordsCount = _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        //var queryServiceFeeRecordsCount = _context.Collection.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId && x.CheckStatus != "未审核" && x.Id != entity.Id).Count();
                        #endregion
                        var industryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == entity.IndustryCustomerAccountId);
                        if (queryServiceFeeRecordsCount == 0) // 在服务费回款表数据中，该行业客户入账Id对应的都是未审核数据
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

                    #region 使用回款表后，需要删掉的
                    await _commissionService.DelCommissionOnServiceFeeRecords(entity);
                    #endregion
                    #region 使用回款表后，需要走的逻辑
                    //await _commissionService.DelCollectionCommission(entity);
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
        /// <param name="serviceFeeRecordsId">服务费回款表Id</param>
        /// <param name="updateTime">更新时间</param>
        /// <param name="updater">更新人</param>
        public void UpdateServiceFeeRecordsCheckStatus(string serviceFeeRecordsId, DateTime updateTime, string updater)
        {
            if (!string.IsNullOrWhiteSpace(serviceFeeRecordsId))
            {
                var entity = _context.ServiceFeeRecords.FirstOrDefault(u => !u.IsDeleted && u.Id == serviceFeeRecordsId);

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
            var entity = await _context.ServiceFeeRecords.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == id);
            if (null != entity)
            {
                contrastEntryDataDto.EntryDate = entity.EntryDate != null ? Convert.ToDateTime(entity.EntryDate).ToString("yyyy-MM-dd") : "";
                contrastEntryDataDto.ThisTimePayDate = entity.ThisTimePayDate != null ? Convert.ToDateTime(entity.ThisTimePayDate).ToString("yyyy-MM-dd") : "";
                contrastEntryDataDto.IsSame = contrastEntryDataDto.EntryDate == contrastEntryDataDto.ThisTimePayDate;
            }

            return contrastEntryDataDto;
        }
    }
}
