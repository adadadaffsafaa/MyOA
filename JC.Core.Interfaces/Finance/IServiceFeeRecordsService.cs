using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Finance;
using JC.Core.Models.Finance;

namespace JC.Core.Interfaces
{
    public interface IServiceFeeRecordsService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(ServiceFeeRecordsAddDto dto);

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<List<ServiceFeeRecordsEntity>> ServiceFeeRecordsList(IEnumerable<string> ids);

        /// <summary>
        /// 根据id集获取回款表数据
        /// </summary>
        /// <param name="ids">回款表id集</param>
        /// <returns></returns>
        Task<List<CollectionEntity>> ServiceFeeCollectionList(IEnumerable<string> ids);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(ServiceFeeRecordsUpdateDto dto);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        ServiceFeeRecordsUpdateDto BatchEdit(IEnumerable<string> ids);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchEditAsync(ServiceFeeRecordsUpdateDto dto);

        /// <summary>
        /// 更新市场费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateMarketFee(ServiceFeeRecordsUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<ServiceFeeRecordsDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> BatchCheckAsync(IEnumerable<string> ids, string updater);

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> CheckAsync(string id, string updater);

        /// <summary>
        /// 批量取消审核
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> BatchCancelCheckAsync(IEnumerable<string> ids, string updater);

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> CancelCheckAsync(string id, string updater);

        /// <summary>
        /// 单条取消入账
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> CancelEntryAsync(string id, string updater);
        
        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> CalculateSumByFilters(ServiceFeeRecordsFilters filters);

        /// <summary>
        /// 批量录入市场费
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="marketFee">批量市场费</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> BatchMarketFee(IEnumerable<string> ids,decimal marketFee, string updater);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<ServiceFeeRecordsDto>> SearchAsync(ServiceFeeRecordsFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel(ServiceFeeRecordsFilters filter);


        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<ServiceFeeRecordsUpdateDto> FindUpdateDtoAsync(string id);

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> BackCheckAsync(ServiceFeeRecordsUpdateDto dto, string updater);

        /// <summary>
        /// 入账日期和本次应缴费日期对比
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<ContrastEntryDataDto> EntryDateAndThisTimePayDateContrastAsync(string id);
    }
}