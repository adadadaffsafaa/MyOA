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
using System.Text.RegularExpressions;
using JC.Core.Data.Entity.Finance;

namespace JC.Core.Services.AppServices
{
    public class InstallBatchPaymentService : IInstallBatchPaymentService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallBatchPaymentService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="InstallBatchPayment"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallBatchPaymentAddDto installbatchpayment)
        {
            var entity = _mapper.Map<InstallBatchPaymentAddDto, InstallBatchPaymentEntity>(installbatchpayment);
            _context.InstallBatchPayment.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallBatchPaymentUpdateDto dto)
        {
            var entity = _context.InstallBatchPayment.FirstOrDefault(u => u.Id == dto.Id);
            entity.ReceivableAmount = dto.ReceivableAmount;
            entity.EntryAmount = dto.EntryAmount;
            entity.EntryDate = dto.EntryDate;
            entity.EntryType = dto.EntryType;
            entity.PreferentialAmount = dto.PreferentialAmount;
            entity.InstallAccountIds = dto.InstallAccountIds;
            entity.CarNums = dto.CarNums;
            entity.BusinessId = dto.BusinessId;
            entity.Business = dto.Business;
            entity.EntryBusinessId = dto.EntryBusinessId;
            entity.EntryBusiness = dto.EntryBusiness;
            entity.MarketFee = dto.MarketFee;
            entity.Remarks = dto.Remarks;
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
        public async Task<InstallBatchPaymentDto> FindAsync(string id)
        {
            var entity = await _context.InstallBatchPayment.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallBatchPaymentEntity, InstallBatchPaymentDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.InstallBatchPayment.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 是否存在已回款数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> IsHasPaymentedAsync(IEnumerable<string> ids)
        {
            var query = _context.InstallAccount.Where(u => !u.IsDeleted && ids.Contains(u.Id) && u.PaymentState == "已回款");
            return await query.AnyAsync();
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public InstallBatchPaymentDto BatchPayment(IEnumerable<string> ids)
        {
            var nextTimePayDateStr = "";
            var entities = _context.InstallAccount.Where(item => ids.Contains(item.Id));
            var entity = _context.BasicInformation.FirstOrDefault(x => x.Id.Contains(entities.FirstOrDefault().BasicInformationId));
            if (null != entity) 
               nextTimePayDateStr = entity.NextTimePayDate == null ? "" : Convert.ToDateTime(entity.NextTimePayDate).AddYears(1).ToString("yyyy-MM-dd"); //新装单，下次缴费时间往后延一年
            
            var receivableAmount = entities.Select(b => b.NotReceivedAmount).Sum();
            InstallBatchPaymentEntity ibp = new InstallBatchPaymentEntity
            {
                InstallAccountIds = String.Join(",", ids),
                CarNums = String.Join(",", entities.Select(b => b.CarNum).ToArray()),
                ReceivableAmount = receivableAmount,
                Remarks = "此次批量操作" + ids.Count() + "辆车，合计应收金额为" + String.Format("{0:N2}", receivableAmount) + ";",
                BusinessId = entities.FirstOrDefault().BusinessId,
                Business = entities.FirstOrDefault().Business,
            };
            var dto = _mapper.Map<InstallBatchPaymentEntity, InstallBatchPaymentDto>(ibp);
            dto.NextTimePayDateStr = nextTimePayDateStr;
            return dto;
        }

        /// <summary>
        /// 新装单条入账
        /// 这里会记录每笔回款的提成（这里会做配置，是否需要回完款再算提成）2021年06月30日后该笔入账审核后，才会生成提成。
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> EntryAsync(InstallBatchPaymentAddDto dto)
        {
            var boolFlag = false;
            DateTime? firstSigningTime = null; //第一签约时间
            decimal? realityEntryAmount = 0; //实际入账金额
            using (var transaction = _context.Database.BeginTransaction())
            {
                var singleMarketFee = EachMarketFee(dto);
                var entity = _context.InstallAccount.FirstOrDefault(item => !item.IsDeleted && dto.InstallAccountIdArray.Contains(item.Id));
                if (null != entity)
                {
                    var entityId = await AddAsync(dto);

                    var basicInformation = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && item.Id == entity.BasicInformationId);
                    if (null != basicInformation)
                    {
                        firstSigningTime = basicInformation.FirstSigningTime;
                    }

                    if (!string.IsNullOrEmpty(entityId))
                    {
                        var receivedAmount = entity.ReceivedAmount == null ? 0 : entity.ReceivedAmount; //该车已收金额
                        //这里的未收金额应该等于这笔挂账的未收金额减去当前录入的优惠金额
                        var notReceivedAmount = entity.NotReceivedAmount - dto.PreferentialAmount; //该车还应收金额
                        notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;
                        realityEntryAmount = dto.EntryAmount > notReceivedAmount ? notReceivedAmount : dto.EntryAmount; //该车最终入账金额
                        realityEntryAmount = realityEntryAmount < 0 ? 0 : realityEntryAmount;

                        receivedAmount += realityEntryAmount;
                        notReceivedAmount -= realityEntryAmount;
                        notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;

                        if (notReceivedAmount == 0)
                        {
                            entity.PaymentState = "已回款";
                        }
                        else if (receivedAmount > 0 && notReceivedAmount > 0)
                        {
                            entity.PaymentState = "部分回款";
                        }
                        else if (receivedAmount == 0)
                        {
                            entity.PaymentState = "未回款";
                        }

                        entity.ReceivedAmount = receivedAmount;
                        entity.NotReceivedAmount = notReceivedAmount;

                        entity.MarketFee = singleMarketFee;
                        entity.BusinessId = dto.BusinessId;
                        entity.Business = dto.Business;
                        entity.EntryBusinessId = dto.EntryBusinessId;
                        entity.EntryBusiness = dto.EntryBusiness;

                        var installPaymentId = Guid.NewGuid().ToString("N");

                        #region 使用回款表后，需要删掉的
                        AddInstallPayment(dto, installPaymentId, firstSigningTime, realityEntryAmount, singleMarketFee, entity, entityId);
                        #endregion
                        #region 使用回款表后，需要走的逻辑
                        // AddCollection(dto, installPaymentId, firstSigningTime, realityEntryAmount, singleMarketFee, entity, entityId, basicInformation);
                        #endregion
                        boolFlag = await _context.SaveChangesAsync() > 0;
                    }
                }

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 填充新装回款对象数据
        /// </summary>
        /// <param name="dto">安装批量回款添加dto</param>
        /// <param name="installPaymentId">新装回款表Id</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="realityEntryAmount">入账金额</param>
        /// <param name="singleMarketFee">市场费</param>
        /// <param name="entity">新装挂账实体数据</param>
        /// <param name="entityId">安装批量回款表Id</param>
        private void AddInstallPayment(InstallBatchPaymentAddDto dto, string installPaymentId, DateTime? firstSigningTime, decimal? realityEntryAmount, decimal? singleMarketFee, InstallAccountEntity entity, string entityId)
        {
            _context.InstallPayment.Add(new InstallPaymentEntity
            {
                Id = installPaymentId,
                CreateDateTime = DateTime.Now,
                Creator = dto.Creator,
                IsDeleted = false,
                InstallAccountId = entity.Id,
                BasicInformationId = entity.BasicInformationId,
                InstallId = entity.InstallId,
                BatchId = entityId,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = entity.MotorCade,
                CarNum = entity.CarNum,
                CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                SelfMadeNumber = entity.SelfMadeNumber,
                TerminalID = entity.TerminalID,
                EquipmentName = entity.EquipmentName,
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.DepartmentName,
                BusinessId = entity.BusinessId,
                Business = entity.Business,
                EntryBusinessId = dto.EntryBusinessId,
                EntryBusiness = dto.EntryBusiness,
                FirstSignerId = entity.FirstSignerId,
                FirstSigner = entity.FirstSigner,
                FirstSigningTime = firstSigningTime,
                InstallDate = entity.InstallDate,
                InstallFee = entity.InstallFee,
                NextTimePayDate = dto.NextTimePayDate,
                EntryAmount = realityEntryAmount,
                EntryDate = dto.EntryDate,
                EntryType = dto.EntryType,
                CostType = "安装费",
                CheckStatus = "未审核",
                MarketFee = singleMarketFee,
                PreferentialAmount = dto.PreferentialAmount,
                Remarks = dto.Remarks + " 【" + dto.CarNums + "】",
            });
        }

        /// <summary>
        /// 填充回款对象数据
        /// </summary>
        /// <param name="dto">安装批量回款添加dto</param>
        /// <param name="installPaymentId">新装回款表Id</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="realityEntryAmount">入账金额</param>
        /// <param name="singleMarketFee">市场费</param>
        /// <param name="entity">新装挂账实体数据</param>
        /// <param name="entityId">安装批量回款表Id</param>
        /// <param name="basicInformation">基础资料表实体</param>
        public void AddCollection(InstallBatchPaymentAddDto dto, string installPaymentId, DateTime? firstSigningTime, decimal? realityEntryAmount, decimal? singleMarketFee, InstallAccountEntity entity, string entityId, BasicInformationEntity basicInformation)
        {
            _context.Collection.Add(new CollectionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                OldId = installPaymentId,
                CreateDateTime = DateTime.Now,
                Creator = dto.Creator,
                IsDeleted = false,
                InstallAccountId = entity.Id,
                BasicInformationId = entity.BasicInformationId,
                InstallId = entity.InstallId,
                BatchId = entityId,
                CostomerUnit = entity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = entity.MotorCade,
                CarNum = entity.CarNum,
                CarNum_query = entity.CarNum == null ? "" : Regex.Replace(entity.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                SelfMadeNumber = entity.SelfMadeNumber,
                TerminalID = entity.TerminalID,
                EquipmentName = entity.EquipmentName,
                DepartmentId = entity.DepartmentId,
                DepartmentName = entity.DepartmentName,
                BusinessId = entity.BusinessId,
                Business = entity.Business,
                EntryBusinessId = dto.EntryBusinessId,
                EntryBusiness = dto.EntryBusiness,
                FirstSignerId = entity.FirstSignerId,
                FirstSigner = entity.FirstSigner,
                FirstSigningTime = firstSigningTime,
                InstallDate = entity.InstallDate,
                InstallFee = entity.InstallFee,
                NextTimePayDate = dto.NextTimePayDate,
                EntryAmount = realityEntryAmount,
                EntryDate = dto.EntryDate,
                EntryType = dto.EntryType,
                CostType = "安装费",
                CheckStatus = "未审核",
                MarketFee = singleMarketFee,
                PreferentialAmount = dto.PreferentialAmount,
                Remarks = dto.Remarks + " 【" + dto.CarNums + "】",
                BelongingBusinessId = basicInformation?.BelongingBusinessId,
                BelongingBusiness = basicInformation?.BelongingBusiness,
                CarType = basicInformation?.CarType,
                CostomerType = basicInformation?.CostomerType,
            });
        }

        /// <summary>
        /// 批量回款
        /// 这里记录每辆车的回款
        /// 这里会记录每笔回款的提成（这里会做配置，是否需要回完款再算提成）
        /// 需要的注意的是：这里的批量回款金额，会直接平均分配到每辆车上。
        /// 余数将直接加在最后一辆车上。
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> BatchPaymentAsync(InstallBatchPaymentAddDto dto)
        {
            var boolFlag = false;
            DateTime? firstSigningTime = null; //第一签约时间
            var entryAmount = dto.EntryAmount; //录入的批量金额
            decimal? realityEntryAmount = 0; //实际入账金额
            
            using (var transaction = _context.Database.BeginTransaction())
            {
                var singleMarketFee = EachMarketFee(dto);
                var installAccountEntities = _context.InstallAccount.Where(item => !item.IsDeleted && dto.InstallAccountIdArray.Contains(item.Id));
                if (installAccountEntities.Any())
                {
                    var basicInformationIdArray = installAccountEntities.Select(b => b.BasicInformationId).ToArray();
                    var basicInformationEntities = await _context.BasicInformation.Where(item => !item.IsDeleted && basicInformationIdArray.Contains(item.Id)).ToListAsync();
                    var entityId = await AddAsync(dto);
                    var i = 0;
                    var num = installAccountEntities.Count();
                    realityEntryAmount = entryAmount / dto.InstallAccountIdArray.Length;
                    realityEntryAmount = Math.Floor((decimal)realityEntryAmount);
                    if (!string.IsNullOrEmpty(entityId))
                    {
                        foreach (var item in installAccountEntities)
                        {
                            var receivedAmount = item.ReceivedAmount == null ? 0 : item.ReceivedAmount; //该车已收金额
                            //这里的未收金额应该等于这笔挂账的未收金额减去当前录入的优惠金额
                            var notReceivedAmount = item.NotReceivedAmount - dto.PreferentialAmount; //该车还应收金额
                            notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;

                            if (i == num -1)
                            {
                                realityEntryAmount += entryAmount % dto.InstallAccountIdArray.Length;
                            }

                            receivedAmount += realityEntryAmount;
                            notReceivedAmount -= realityEntryAmount;
                            notReceivedAmount = notReceivedAmount < 0 ? 0 : notReceivedAmount;

                            if (notReceivedAmount == 0)
                            {
                                item.PaymentState = "已回款";
                            }
                            else if (receivedAmount > 0 && notReceivedAmount > 0)
                            {
                                item.PaymentState = "部分回款";
                            }
                            else if (receivedAmount == 0)
                            {
                                item.PaymentState = "未回款";
                            }

                            item.ReceivedAmount = receivedAmount;
                            item.NotReceivedAmount = notReceivedAmount;

                            item.MarketFee = singleMarketFee;
                            item.BusinessId = dto.BusinessId;
                            item.Business = dto.Business;
                            item.EntryBusinessId = dto.EntryBusinessId;
                            item.EntryBusiness = dto.EntryBusiness;
                           
                            var basicInformation = basicInformationEntities.Where(a => a.Id == item.BasicInformationId).FirstOrDefault();
                            if (null != basicInformation)
                            {
                                firstSigningTime = basicInformation.FirstSigningTime;
                            }

                            var installPaymentId = Guid.NewGuid().ToString("N");
                            #region 使用回款表后，需要删掉的
                            AddInstallPayment(dto, installPaymentId, firstSigningTime, realityEntryAmount, singleMarketFee, item, entityId);
                            #endregion
                            #region 使用回款表后，需要走的逻辑
                            // AddCollection(dto, installPaymentId, firstSigningTime, realityEntryAmount, singleMarketFee, item, entityId, basicInformation);
                            #endregion
                            i++;
                        }

                        boolFlag = await _context.SaveChangesAsync() > 0;
                    }
                }

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 计算：录入的市场费平均分配到每台车
        /// </summary>
        /// <returns></returns>
        public decimal? EachMarketFee(InstallBatchPaymentAddDto dto)
        {
            if (dto.MarketFee == null)
                return 0;
            //每台车平均市场费 = 市场费总数/车辆数
            var EveryCarMarketFee = dto.MarketFee / dto.InstallAccountIdArray.Count();
            return EveryCarMarketFee;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallBatchPaymentDto>> SearchAsync(InstallBatchPaymentFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallBatchPaymentDto>(1, 0);

            var query = _context.InstallBatchPayment.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new InstallBatchPaymentDto
                {
                    ReceivableAmount = x.ReceivableAmount,
                    EntryAmount = x.EntryAmount,
                    EntryDate = x.EntryDate,
                    EntryType = x.EntryType,
                    PreferentialAmount = x.PreferentialAmount,
                    InstallAccountIds = x.InstallAccountIds,
                    CarNums = x.CarNums,
                    BusinessId = x.BusinessId,
                    Business = x.Business,
                    EntryBusinessId = x.EntryBusinessId,
                    EntryBusiness = x.EntryBusiness,
                    MarketFee = x.MarketFee,
                    Remarks = x.Remarks,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallBatchPaymentDto
                    {
                        ReceivableAmount = x.ReceivableAmount,
                        EntryAmount = x.EntryAmount,
                        EntryDate = x.EntryDate,
                        EntryType = x.EntryType,
                        PreferentialAmount = x.PreferentialAmount,
                        InstallAccountIds = x.InstallAccountIds,
                        CarNums = x.CarNums,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        MarketFee = x.MarketFee,
                        Remarks = x.Remarks,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallBatchPaymentDto
                    {
                        ReceivableAmount = x.ReceivableAmount,
                        EntryAmount = x.EntryAmount,
                        EntryDate = x.EntryDate,
                        EntryType = x.EntryType,
                        PreferentialAmount = x.PreferentialAmount,
                        InstallAccountIds = x.InstallAccountIds,
                        CarNums = x.CarNums,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        MarketFee = x.MarketFee,
                        Remarks = x.Remarks,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
            }
        }
    }
}
