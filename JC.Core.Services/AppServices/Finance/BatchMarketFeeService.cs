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

namespace JC.Core.Services.AppServices
{
    public class BatchMarketFeeService : IBatchMarketFeeService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public BatchMarketFeeService(MySQLContext context, IMapper mapper, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService)
        {
            _mapper = mapper;
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="BatchMarketFee"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(BatchMarketFeeAddDto batchmarketfee)
        {
            var entity = _mapper.Map<BatchMarketFeeAddDto, BatchMarketFeeEntity>(batchmarketfee);
            entity.Init();
            _context.BatchMarketFee.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(BatchMarketFeeUpdateDto dto)
        {
            var entity = _context.BatchMarketFee.FirstOrDefault(u => u.Id == dto.Id);
            entity.ServiceFeeRecordsIds = dto.ServiceFeeRecordsIds;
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
        public async Task<BatchMarketFeeDto> FindAsync(string id)
        {
            var entity = await _context.BatchMarketFee.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<BatchMarketFeeEntity, BatchMarketFeeDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.BatchMarketFee.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<BatchMarketFeeDto> BatchMarketFee(IEnumerable<string> ids)
        {
            BatchMarketFeeEntity ibp = new BatchMarketFeeEntity
            {
                ServiceFeeRecordsIds = String.Join(",", ids),
                MarketFee = 0,
                Remarks = "此次批量操作" + ids.Count() + "辆车;"
            };
            var dto = _mapper.Map<BatchMarketFeeEntity, BatchMarketFeeDto>(ibp);
            return dto;
        }

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<BatchMarketFeeDto> InstallBatchMarketFee(IEnumerable<string> ids)
        {
            BatchMarketFeeEntity ibp = new BatchMarketFeeEntity
            {
                InstallPaymentIds = String.Join(",", ids),
                MarketFee = 0,
                Remarks = "此次批量操作" + ids.Count() + "辆车;"
            };
            var dto = _mapper.Map<BatchMarketFeeEntity, BatchMarketFeeDto>(ibp);
            return dto;
        }

        /// <summary>
        /// 批量录入市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> BatchMarketFee(BatchMarketFeeAddDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                List<string> list = new List<string>(dto.ServiceFeeRecordsIds.Split(','));//按照逗号分隔成列表
                var count = list.Count();
                var singleMarketFee = dto.MarketFee / count;

                var entityId = await AddAsync(dto);
                if (!string.IsNullOrEmpty(entityId))
                {
                    var entities = _context.ServiceFeeRecords.Where(item => dto.ServiceFeeRecordsIds.Contains(item.Id));
                    entities.ToList().ForEach(item =>
                    {
                        item.MarketFee = singleMarketFee;
                        item.Updater = dto.Creator;
                        item.UpdateTime = DateTime.Now;
                        //获取本次应缴费时间，之所以这么写，是因为之前没有这个字段（ThisTimePayDate）
                        //DateTime? thisTimePayDate = item.ThisTimePayDate == null ? item.NextTimePayDate : item.ThisTimePayDate; 
                        item.ThisTimePayDate = item.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(item.BatchId, item.NextTimePayDate) : item.ThisTimePayDate;
                    });
                    //同步更新入账查询
                    BatchMarketFeePayment(dto, singleMarketFee);

                    boolFlag = await _context.SaveChangesAsync() > 0;
                }
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 更新服务费回款表时，同步更新入账查询内的数据
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="singleMarketFee"></param>
        public void BatchMarketFeePayment(BatchMarketFeeAddDto dto, decimal? singleMarketFee)
        {
            var entities = _context.ServiceFeeRecords.Where(item => dto.ServiceFeeRecordsIds.Contains(item.Id));
            entities.ToList().ForEach(item =>
            {
                item.MarketFee = singleMarketFee;
                item.Updater = dto.Creator;
                item.UpdateTime = DateTime.Now;
                //获取本次应缴费时间，之所以这么写，是因为之前没有这个字段（ThisTimePayDate）
                //DateTime? thisTimePayDate = item.ThisTimePayDate == null ? item.NextTimePayDate : item.ThisTimePayDate; 
                item.ThisTimePayDate = item.ThisTimePayDate == null ? _serviceFeeBatchPaymentService.GetLastTimePayDate(item.BatchId, item.NextTimePayDate) : item.ThisTimePayDate;
            });
        }

        /// <summary>
        /// 新装批量录入市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> InstallBatchMarketFee(BatchMarketFeeAddDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                List<string> list = new List<string>(dto.InstallPaymentIds.Split(','));//按照逗号分隔成列表
                var count = list.Count();
                var singleMarketFee = dto.MarketFee / count;

                var entityId = await AddAsync(dto);
                if (!string.IsNullOrEmpty(entityId))
                {
                    var entities = _context.InstallPayment.Where(item => dto.InstallPaymentIds.Contains(item.Id));
                    entities.ToList().ForEach(item =>
                    {
                        item.MarketFee = singleMarketFee;
                        item.Updater = dto.Creator;
                        item.UpdateTime = DateTime.Now;
                    });

                    //同步修改入账查询表
                    PaymentMarketFee(singleMarketFee,dto);

                    boolFlag = await _context.SaveChangesAsync() > 0;
                }
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 录入市场份时，同步修改入账查询表
        /// </summary>
        /// <param name="singleMarketFee"></param>
        /// <param name="dto"></param>
        public void PaymentMarketFee(decimal? singleMarketFee, BatchMarketFeeAddDto dto)
        {
            var entities = _context.Payment.Where(item => dto.InstallPaymentIds.Contains(item.OldId));
            entities.ToList().ForEach(item =>
            {
                item.MarketFee = singleMarketFee;
                item.Updater = dto.Creator;
                item.UpdateTime = DateTime.Now;
            });
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BatchMarketFeeDto>> SearchAsync(BatchMarketFeeFilters filters)
        {
            if (filters == null)
                return new PagedResult<BatchMarketFeeDto>(1, 0);

            var query = _context.BatchMarketFee.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new BatchMarketFeeDto
                {
                    ServiceFeeRecordsIds = x.ServiceFeeRecordsIds,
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
                    .Select(x => new BatchMarketFeeDto
                    {
                        ServiceFeeRecordsIds = x.ServiceFeeRecordsIds,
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
                    .Select(x => new BatchMarketFeeDto
                    {
                        ServiceFeeRecordsIds = x.ServiceFeeRecordsIds,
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
