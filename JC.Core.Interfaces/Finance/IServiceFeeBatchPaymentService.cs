using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace JC.Core.Interfaces
{
    public interface IServiceFeeBatchPaymentService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(ServiceFeeBatchPaymentAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(ServiceFeeBatchPaymentUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<ServiceFeeBatchPaymentDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        ServiceFeeBatchPaymentAddDto BatchPayment(IEnumerable<string> ids);

        /// <summary>
        /// 批量回款
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        Task<bool> BatchPaymentAsync(ServiceFeeBatchPaymentAddDto dto, string creator);

        /// <summary>
        /// 返回本次应缴费时间
        /// </summary>
        /// <param name="id">服务费批量收款记录表中的ID</param>
        /// <param name="dateTime">传入一个时间，如果在服务费批量收款记录表中没有找到本次应缴费时间，则返回这个值</param>
        /// <returns></returns>
        DateTime? GetLastTimePayDate(string id, DateTime? dateTime);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<ServiceFeeBatchPaymentDto>> SearchAsync(ServiceFeeBatchPaymentFilters filters);

        /// <summary>
        /// 计算应收金额
        /// 如果服务费单位为空，应收金额为0
        /// 如果缴费方式为空，应收金额为0
        /// </summary>
        /// <param name="serviceFee">服务费</param>
        /// <param name="serviceFeeUnit">服务费单位（月/年）</param>
        /// <param name="paymentMode">缴费方式</param>
        /// <returns></returns>
        decimal? CalculateReceivableAmount(decimal? serviceFee, string serviceFeeUnit, string paymentMode);

        /// <summary>
        /// 计算下次缴费时间
        /// 如果缴费方式为空，下次缴费时间为空
        /// 如果下次缴费时间为空，则不更新下次缴费时间
        /// </summary>
        /// <param name="paymentMode">缴费方式</param>
        /// <param name="nextTimePayDate">开始服务时间</param>
        /// <param name="preferentialMonths">优惠月数</param>
        /// <returns></returns>
        DateTime? CalculateNextTimePayDate(string paymentMode, DateTime? nextTimePayDate, int preferentialMonths);
    }
}