using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Data.Entity;
using System;
using JC.Core.Data.Entity.Finance;

namespace JC.Core.Interfaces
{
    public interface ICommissionService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CommissionAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CommissionUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CommissionDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 设置提成状态为已提成
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> SetCommissionAsync(IEnumerable<string> ids);

        /// <summary>
        /// 设置提成状态为未提成
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> SetNoCommissionAsync(IEnumerable<string> ids);

        /// <summary>
        /// 导出提成
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        bool Export(CommissionFilters filter);

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> CalculateSumByFilters(CommissionFilters filters);

        /// <summary>
        /// 更新提成金额
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> UpdateCommissionAmount(CommissionUpdateDto dto, string updater);

        /// <summary>
        /// 计算扣款金额
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<decimal?> CalculateDeductionAmount(CommissionFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CommissionDto>> SearchAsync(CommissionFilters filters);

        /// <summary>
        /// 新装回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        Task AddCommissionOnInstallPayment(InstallPaymentEntity entity);

        /// <summary>
        /// 新装回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">回款表实体</param>
        Task AddInstallCollectionCommission(CollectionEntity entity);

        /// <summary>
        /// 新装回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">新装回款表实体</param>
        /// <returns></returns>
        Task DelCommissionOnInstallPayment(InstallPaymentEntity entity);

        /// <summary>
        /// 新装回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">回款表实体</param>
        /// <returns></returns>
        Task DelInstallCollectionCommission(CollectionEntity entity);

        /// <summary>
        /// 根据回款表数据，逻辑删除提成表数据
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="entity">回款表实体</param>
        /// <returns></returns>
        Task DelCommissionByCostTypeAndCollection(string costType, CollectionEntity entity);

        /// <summary>
        /// 服务费回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        Task AddCommissionOnServiceFeeRecords(ServiceFeeRecordsEntity entity);

        /// <summary>
        /// 服务费回款审核后，生成提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        Task AddServiceFeeCollectionCommission(CollectionEntity entity);

        /// <summary>
        /// 服务费回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">服务费收款记录表实体</param>
        /// <returns></returns>
        Task DelCommissionOnServiceFeeRecords(ServiceFeeRecordsEntity entity);

        /// <summary>
        /// 回款取消审核后，逻辑删除提成数据
        /// </summary>
        /// <param name="entity">回款数据实体</param>
        /// <returns></returns>
        Task DelCollectionCommission(CollectionEntity entity);

        /// <summary>
        /// 新装入账计算提成点数
        /// </summary>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        decimal? CalculateCommissionPointOnInstallAccount(DateTime? firstSigningTime, DateTime? installDate);

        /// <summary>
        /// 新装入账计算扣款
        /// 应回款时间为安装日期后三个月；每超一个月扣提成10%，直到扣完为止
        /// 即从第四个月开始扣款
        /// </summary>
        /// <param name="commissionAmount">提成金额</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        decimal? CalculateDeductionAmountOnInstallAccount(decimal? commissionAmount, DateTime? entryDate, DateTime? installDate);

        /// <summary>
        /// 新装入账
        /// 根据扣款规则，返回扣款原因
        /// </summary>
        /// <param name="entryDate">入账时间</param>
        /// <param name="installDate">安装日期</param>
        /// <returns></returns>
        string GetDeductionReasonOnInstallAccount(DateTime? entryDate, DateTime? installDate);

        /// <summary>
        /// 计算提成点数
        /// </summary>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <returns></returns>
        decimal? CalculateCommissionPointOnServiceFeeRecords(DateTime? firstSigningTime, DateTime? thisTimePayDate);

        /// <summary>
        /// 计算服务费的扣款金额
        /// 如果是第一年(第一签约时间年份和本次应缴费时间年份是同一年),本次应缴费时间为第一签约时间
        /// </summary>
        /// <param name="commissionAmount">提成金额</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <returns></returns>
        decimal? CalculateDeductionAmountOnServiceFeeRecords(decimal? commissionAmount, DateTime? entryDate, DateTime? firstSigningTime, DateTime? thisTimePayDate);

        /// <summary>
        /// 根据扣款规则，返回服务费扣款原因
        /// 如果是第一年(第一签约时间年份和本次应缴费时间年份是同一年),本次应缴费时间为第一签约时间
        /// </summary>
        /// <param name="entryDate">入账时间</param>
        /// <param name="firstSigningTime">第一签约时间</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <returns></returns>
        string GetDeductionReasonOnServiceFeeRecords(DateTime? entryDate, DateTime? firstSigningTime, DateTime? thisTimePayDate);
    }
}