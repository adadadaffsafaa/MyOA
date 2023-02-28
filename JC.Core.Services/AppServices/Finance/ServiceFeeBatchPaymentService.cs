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
using JC.Core.Data.Entity.Finance;

namespace JC.Core.Services.AppServices
{
    public class ServiceFeeBatchPaymentService : IServiceFeeBatchPaymentService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public ServiceFeeBatchPaymentService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="ServiceFeeBatchPayment"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(ServiceFeeBatchPaymentAddDto servicefeebatchpayment)
        {
            var entity = _mapper.Map<ServiceFeeBatchPaymentAddDto, ServiceFeeBatchPaymentEntity>(servicefeebatchpayment);
            _context.ServiceFeeBatchPayment.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ServiceFeeBatchPaymentUpdateDto dto)
        {
            var entity = _context.ServiceFeeBatchPayment.FirstOrDefault(u => u.Id == dto.Id);
            entity.ReceivableAmount = dto.ReceivableAmount;
            entity.EntryAmount = dto.EntryAmount;
            entity.EntryDate = dto.EntryDate;
            entity.EntryType = dto.EntryType;
            entity.PaymentMode = dto.PaymentMode;
            entity.LastTimePayDate = dto.LastTimePayDate;
            entity.NextTimePayDate = dto.NextTimePayDate;
            entity.PreferentialAmount = dto.PreferentialAmount;
            entity.PreferentialMonths = dto.PreferentialMonths;
            entity.BasicInformationIds = dto.BasicInformationIds;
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
        public async Task<ServiceFeeBatchPaymentDto> FindAsync(string id)
        {
            var entity = await _context.ServiceFeeBatchPayment.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ServiceFeeBatchPaymentEntity, ServiceFeeBatchPaymentDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.ServiceFeeBatchPayment.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public ServiceFeeBatchPaymentAddDto BatchPayment(IEnumerable<string> ids)
        {
            var entities = _context.BasicInformation.Where(item => ids.Contains(item.Id));
            var entity = entities.FirstOrDefault();
            var receivableAmount = ReceivableAmount(entities.ToList());
            var nextTimePayDate = CalculateNextTimePayDate(entity.PaymentMode, entity.NextTimePayDate, 0);
            ServiceFeeBatchPaymentAddDto serviceFeeBatchPaymentAddDto = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                PaymentMode = entity.PaymentMode,
                LastTimePayDate = entity.NextTimePayDate,
                LastTimePayDateStr = entity.NextTimePayDate == null ? "" : Convert.ToDateTime(entity.NextTimePayDate).ToString("yyyy-MM-dd"),
                NextTimePayDate = nextTimePayDate,
                NextTimePayDateStr = nextTimePayDate == null ? "" : Convert.ToDateTime(nextTimePayDate).ToString("yyyy-MM-dd"),
                BasicInformationIds = string.Join(",", ids),
                CarNums = string.Join(",", entities.Select(b => b.CarNum).ToArray()),
                ReceivableAmount = receivableAmount,
                Remarks = "此次批量操作" + ids.Count() + "辆车，合计应收金额为" + string.Format("{0:N2}", receivableAmount) + ";",
                BusinessId = entities.FirstOrDefault().BusinessId,
                Business = entities.FirstOrDefault().Business,
            };

            return serviceFeeBatchPaymentAddDto;
        }

        /// <summary>
        /// 应收款
        /// </summary>
        /// <param name="entities">基础资料列表</param>
        /// <returns></returns>
        public decimal? ReceivableAmount(List<BasicInformationEntity> entities)
        {
            decimal? receivableAmountSum = 0;
            foreach (var item in entities)
            {
                receivableAmountSum += CalculateReceivableAmount(item.ServiceFee, item.ServiceFeeUnit, item.PaymentMode);
            }
            return receivableAmountSum;
        }

        /// <summary>
        /// 计算应收金额
        /// 如果服务费单位为空，应收金额为0
        /// 如果缴费方式为空，应收金额为0
        /// </summary>
        /// <param name="serviceFee">服务费</param>
        /// <param name="serviceFeeUnit">服务费单位（月/年）</param>
        /// <param name="paymentMode">缴费方式</param>
        /// <returns></returns>
        public decimal? CalculateReceivableAmount(decimal? serviceFee, string serviceFeeUnit, string paymentMode)
        {
            decimal? receivableAmount = 0;
            if (serviceFee == 0)
                return 0;

            if (string.IsNullOrEmpty(serviceFeeUnit))
                return 0;

            if (string.IsNullOrEmpty(paymentMode))
                return 0;

            if (serviceFeeUnit == "月")
            {
                if (paymentMode == "月付")
                    receivableAmount = serviceFee;
                else if (paymentMode == "季度付")
                    receivableAmount = 3 * serviceFee;
                else if (paymentMode == "半年付")
                    receivableAmount = 6 * serviceFee;
                else if (paymentMode == "年付")
                    receivableAmount = 12 * serviceFee;
                else if (paymentMode == "2年付")
                    receivableAmount = 24 * serviceFee;
                else if (paymentMode == "3年付")
                    receivableAmount = 36 * serviceFee;
                else if (paymentMode == "4年付")
                    receivableAmount = 48 * serviceFee;
                else if (paymentMode == "5年付")
                    receivableAmount = 60 * serviceFee;
            }
            else if (serviceFeeUnit == "年")
            {
                if (paymentMode == "年付")
                    receivableAmount = serviceFee;
                else if (paymentMode == "2年付")
                    receivableAmount = 2 * serviceFee;
                else if (paymentMode == "3年付")
                    receivableAmount = 3 * serviceFee;
                else if (paymentMode == "4年付")
                    receivableAmount = 4 * serviceFee;
                else if (paymentMode == "5年付")
                    receivableAmount = 5 * serviceFee;
            }

            return receivableAmount;
        }

        /// <summary>
        /// 计算下次缴费时间
        /// 如果缴费方式为空，下次缴费时间为空
        /// 如果下次缴费时间为空，则不更新下次缴费时间
        /// </summary>
        /// <param name="paymentMode">缴费方式</param>
        /// <param name="nextTimePayDate">开始服务时间</param>
        /// <param name="preferentialMonths">优惠月数</param>
        /// <returns></returns>
        public DateTime? CalculateNextTimePayDate(string paymentMode, DateTime? nextTimePayDate, int preferentialMonths)
        {
            DateTime? _nextTimePayDate = null;
            if (!string.IsNullOrEmpty(paymentMode) && null != nextTimePayDate)
            {
                var month = 1;
                var day = 1;
                var date = Convert.ToDateTime(nextTimePayDate);
                if (paymentMode == "月付")
                {
                    date = date.AddMonths(1);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "季度付")
                {
                    date = date.AddMonths(3);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "半年付")
                {
                    date = date.AddMonths(6);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "年付")
                {
                    date = date.AddYears(1);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "2年付")
                {
                    date = date.AddYears(2);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "3年付")
                {
                    date = date.AddYears(3);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "4年付")
                {
                    date = date.AddYears(4);
                    month = date.Month;
                    day = date.Day;
                }
                else if (paymentMode == "5年付")
                {
                    date = date.AddYears(5);
                    month = date.Month;
                    day = date.Day;
                }

                if (preferentialMonths > 0)
                    _nextTimePayDate = Convert.ToDateTime(date.Year + "-" + month.ToString().PadLeft(2, '0') + "-" + day.ToString().PadLeft(2, '0')).AddMonths(preferentialMonths);
                else
                    _nextTimePayDate = Convert.ToDateTime(date.Year + "-" + month.ToString().PadLeft(2, '0') + "-" + day.ToString().PadLeft(2, '0'));
            }

            return _nextTimePayDate;
        }

        /// <summary>
        /// 批量回款
        /// 2021年06月03日之前，每辆车的收款金额的计算方法是：
        /// A车（实际应收服务费1000元）、B车（实际应收服务费1000元）、C车（实际应收服务费1000元）
        /// 将这3辆车批量入账，批量入账金额如果是2500元  
        /// 收款金额 先给A车1000元、剩下的再给B车1000元、再剩下的给C车500元 
        /// 
        /// 2021年06月03日之后，每辆车的收款金额的计算方法是：批量入账金额的平均值
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        public async Task<bool> BatchPaymentAsync(ServiceFeeBatchPaymentAddDto dto, string creator)
        {
            var boolFlag = false;
            var entryAmount = dto.EntryAmount; //服务费批量入账金额
            var isAbnormal = false;
            string str = "";
            int count = 0;
            decimal? discountAmount = 0; //批量优惠金额合计
            decimal? receivableAmount = 0; //批量应收金额
            decimal? realityEntryAmount = 0; //实际入账金额
            DateTime? nextTimePayDate = CalculateNextTimePayDate(dto.PaymentMode, dto.LastTimePayDate, dto.PreferentialMonths);
            using (var transaction = _context.Database.BeginTransaction())
            {
                var singleMarketFee = EachMarketFee(dto); //单辆车的市场费
                realityEntryAmount = EveryCarServiceFee(dto); //实际入账金额，即为该笔入账的平均值
                count = dto.BasicInformationIdArray.Length;
                discountAmount = dto.PreferentialAmount * count; //单辆车优惠金额 * 车辆数
                receivableAmount = discountAmount + dto.EntryAmount; //理想状态应收 = 批量优惠金额合计 + 入账金额
                if (dto.ReceivableAmount != receivableAmount)
                {
                    str += "【应收金额是" + dto.ReceivableAmount + "，录入的入账金额是" + dto.EntryAmount + "，录入的优惠金额合计是" + discountAmount + "】";
                }

                if (nextTimePayDate != dto.NextTimePayDate)
                {
                    isAbnormal = true;
                    str += "【下次缴费时间应该是" + Convert.ToDateTime(nextTimePayDate).ToString("yyyy-MM-dd") + "，录入的下次缴费时间是" + Convert.ToDateTime(dto.NextTimePayDate).ToString("yyyy-MM-dd") + "】";
                }

                var basicInformations = _context.BasicInformation.Where(item => !item.IsDeleted && dto.BasicInformationIdArray.Contains(item.Id));

                if (basicInformations.Count() > 0)
                {
                    dto.Creator = creator;
                    var entityId = await AddAsync(dto);

                    if (!string.IsNullOrEmpty(entityId))
                    {
                        foreach (var basicInformation in basicInformations)
                        {
                            var singleReceivableAmount = CalculateReceivableAmount(basicInformation.ServiceFee, basicInformation.ServiceFeeUnit, basicInformation.PaymentMode) - dto.PreferentialAmount;//该车还应收金额
                            var serviceFeeRecordsId = Guid.NewGuid().ToString("N");
                            #region 使用回款表，经测试使用无Bug问题后，再删除
                            AddServiceFeeRecords(dto, basicInformation, serviceFeeRecordsId, creator, entityId, singleReceivableAmount, realityEntryAmount, isAbnormal, str, singleMarketFee);
                            #endregion
                            #region 使用回款表后，需要走的逻辑
                            //AddCollection(dto, basicInformation, serviceFeeRecordsId, creator, entityId, singleReceivableAmount, realityEntryAmount, isAbnormal, str, singleMarketFee);
                            #endregion
                        }

                        boolFlag = await _context.SaveChangesAsync() > 0;
                    }
                }

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 添加服务费收款记录数据
        /// </summary>
        /// <param name="dto">服务费批量收款dto模型</param>
        /// <param name="basicInformation">基础资料</param>
        /// <param name="serviceFeeRecordsId">服务费收款表id</param>
        /// <param name="creator">创建人</param>
        /// <param name="batchId">批量id</param>
        /// <param name="singleReceivableAmount">应收金额</param>
        /// <param name="realityEntryAmount">入账金额</param>
        /// <param name="isAbnormal">是否异常</param>
        /// <param name="str">备注信息</param>
        /// <param name="singleMarketFee">市场费</param>
        private void AddServiceFeeRecords(ServiceFeeBatchPaymentAddDto dto, BasicInformationEntity basicInformation, string serviceFeeRecordsId, string creator, string batchId, decimal? singleReceivableAmount, decimal? realityEntryAmount, bool isAbnormal, string str, decimal? singleMarketFee)
        {
            _context.ServiceFeeRecords.Add(new ServiceFeeRecordsEntity
            {
                Id = serviceFeeRecordsId,
                CreateDateTime = DateTime.Now,
                Creator = creator,
                IsDeleted = false,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                BatchId = batchId,
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = basicInformation.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = basicInformation.MotorCade,
                CarNum = basicInformation.CarNum,
                CarNum_query = basicInformation.CarNum_query,
                SelfMadeNumber = basicInformation.SelfMadeNumber,
                TerminalID = basicInformation.TerminalID,
                EquipmentName = basicInformation.EquipmentName,
                DepartmentId = basicInformation.DepartmentId,
                DepartmentName = basicInformation.DepartmentName,
                BusinessId = basicInformation.BusinessId,
                Business = basicInformation.Business,
                FirstSignerId = basicInformation.FirstSignerId,
                FirstSigner = basicInformation.FirstSigner,
                FirstSigningTime = basicInformation.FirstSigningTime,
                InstallDate = basicInformation.InstallDate,
                ReceivableAmount = singleReceivableAmount + dto.PreferentialAmount,
                EntryAmount = realityEntryAmount,
                EntryDate = dto.EntryDate,
                EntryType = dto.EntryType,
                ThisTimePayDate = dto.LastTimePayDate,
                NextTimePayDate = dto.NextTimePayDate,
                CostType = "服务费",
                PreferentialAmount = dto.PreferentialAmount,
                PreferentialMonths = dto.PreferentialMonths,
                IsAbnormal = isAbnormal,
                Remarks = dto.Remarks + str + " 【" + dto.CarNums + "】",
                MarketFee = singleMarketFee,
                EntryBusinessId = dto.EntryBusinessId,
                EntryBusiness = dto.EntryBusinessExt,
            });
        }

        /// <summary>
        /// 添加回款表数据
        /// </summary>
        /// <param name="dto">服务费批量收款dto模型</param>
        /// <param name="basicInformation">基础资料</param>
        /// <param name="serviceFeeRecordsId">服务费收款表id</param>
        /// <param name="creator">创建人</param>
        /// <param name="batchId">批量id</param>
        /// <param name="singleReceivableAmount">应收金额</param>
        /// <param name="realityEntryAmount">入账金额</param>
        /// <param name="isAbnormal">是否异常</param>
        /// <param name="str">备注信息</param>
        /// <param name="singleMarketFee">市场费</param>
        public void AddCollection(ServiceFeeBatchPaymentAddDto dto, BasicInformationEntity basicInformation, string serviceFeeRecordsId, string creator, string batchId, decimal? singleReceivableAmount, decimal? realityEntryAmount, bool isAbnormal, string str, decimal? singleMarketFee)
        {
            _context.Collection.Add(new CollectionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                OldId = serviceFeeRecordsId,
                CreateDateTime = DateTime.Now,
                Creator = creator,
                IsDeleted = false,
                BasicInformationId = basicInformation.Id,
                InstallId = basicInformation.InstallId,
                BatchId = batchId,
                CostomerUnit = basicInformation.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = basicInformation.MotorCade,
                CarNum = basicInformation.CarNum,
                CarNum_query = basicInformation.CarNum_query,
                SelfMadeNumber = basicInformation.SelfMadeNumber,
                TerminalID = basicInformation.TerminalID,
                EquipmentName = basicInformation.EquipmentName,
                DepartmentId = basicInformation.DepartmentId,
                DepartmentName = basicInformation.DepartmentName,
                BusinessId = basicInformation.BusinessId,
                Business = basicInformation.Business,
                FirstSignerId = basicInformation.FirstSignerId,
                FirstSigner = basicInformation.FirstSigner,
                FirstSigningTime = basicInformation.FirstSigningTime,
                InstallDate = basicInformation.InstallDate,
                ReceivableAmount = singleReceivableAmount + dto.PreferentialAmount,
                EntryAmount = realityEntryAmount,
                EntryDate = dto.EntryDate,
                EntryType = dto.EntryType,
                ThisTimePayDate = dto.LastTimePayDate,
                NextTimePayDate = dto.NextTimePayDate,
                CostType = "服务费",
                PreferentialAmount = dto.PreferentialAmount,
                PreferentialMonths = dto.PreferentialMonths,
                IsAbnormal = isAbnormal,
                Remarks = dto.Remarks + str + " 【" + dto.CarNums + "】",
                MarketFee = singleMarketFee,
                EntryBusinessId = dto.EntryBusinessId,
                EntryBusiness = dto.EntryBusinessExt,
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness,
                CarType = basicInformation.CarType,
                CostomerType = basicInformation.CostomerType,
            });
        }

        /// <summary>
        /// 计算：录入的市场费平均分配到每台车
        /// </summary>
        /// <returns></returns>
        public static decimal? EachMarketFee(ServiceFeeBatchPaymentAddDto dto)
        {
            if (dto.MarketFee == null)
                return 0;
            //每台车平均市场费 = 市场费总数/车辆数
            var everyCarMarketFee = dto.MarketFee / dto.BasicInformationIdArray.Length;
            everyCarMarketFee = everyCarMarketFee < 0 ? 0 : everyCarMarketFee;
            return Math.Round(Convert.ToDecimal(everyCarMarketFee), 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 录入的服务费平均分配到每台车
        /// </summary>
        /// <returns></returns>
        public static decimal? EveryCarServiceFee(ServiceFeeBatchPaymentAddDto dto)
        {
            if (dto.EntryAmount == null)
                return 0;
            //每台车服务费 = 服务费总数/车辆数
            var everyCarServiceFee = dto.EntryAmount / dto.BasicInformationIdArray.Length;
            everyCarServiceFee = everyCarServiceFee < 0 ? 0 : everyCarServiceFee;
            return Math.Round(Convert.ToDecimal(everyCarServiceFee), 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 返回本次应缴费时间
        /// </summary>
        /// <param name="id">服务费批量收款记录表中的ID</param>
        /// <param name="dateTime">传入一个时间，如果在服务费批量收款记录表中没有找到本次应缴费时间，则返回这个值</param>
        /// <returns></returns>
        public DateTime? GetLastTimePayDate(string id, DateTime? dateTime)
        {
            DateTime? lastTimePayDate = null;
            var serviceFeeBatchPayment = _context.ServiceFeeBatchPayment.FirstOrDefault(u => u.Id == id);
            if (null != serviceFeeBatchPayment)
                lastTimePayDate = serviceFeeBatchPayment.LastTimePayDate;
            else
                lastTimePayDate = dateTime;

            return lastTimePayDate;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ServiceFeeBatchPaymentDto>> SearchAsync(ServiceFeeBatchPaymentFilters filters)
        {
            if (filters == null)
                return new PagedResult<ServiceFeeBatchPaymentDto>(1, 0);

            var query = _context.ServiceFeeBatchPayment.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new ServiceFeeBatchPaymentDto
                {
                    ReceivableAmount = x.ReceivableAmount,
                    EntryAmount = x.EntryAmount,
                    EntryDate = x.EntryDate,
                    EntryType = x.EntryType,
                    PaymentMode = x.PaymentMode,
                    LastTimePayDate = x.LastTimePayDate,
                    NextTimePayDate = x.NextTimePayDate,
                    PreferentialAmount = x.PreferentialAmount,
                    PreferentialMonths = x.PreferentialMonths,
                    BasicInformationIds = x.BasicInformationIds,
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
                    .Select(x => new ServiceFeeBatchPaymentDto
                    {
                        ReceivableAmount = x.ReceivableAmount,
                        EntryAmount = x.EntryAmount,
                        EntryDate = x.EntryDate,
                        EntryType = x.EntryType,
                        PaymentMode = x.PaymentMode,
                        LastTimePayDate = x.LastTimePayDate,
                        NextTimePayDate = x.NextTimePayDate,
                        PreferentialAmount = x.PreferentialAmount,
                        PreferentialMonths = x.PreferentialMonths,
                        BasicInformationIds = x.BasicInformationIds,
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
                    .Select(x => new ServiceFeeBatchPaymentDto
                    {
                        ReceivableAmount = x.ReceivableAmount,
                        EntryAmount = x.EntryAmount,
                        EntryDate = x.EntryDate,
                        EntryType = x.EntryType,
                        PaymentMode = x.PaymentMode,
                        LastTimePayDate = x.LastTimePayDate,
                        NextTimePayDate = x.NextTimePayDate,
                        PreferentialAmount = x.PreferentialAmount,
                        PreferentialMonths = x.PreferentialMonths,
                        BasicInformationIds = x.BasicInformationIds,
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
