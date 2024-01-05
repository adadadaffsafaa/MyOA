using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Data.Entity;
using Microsoft.AspNetCore.Http;

namespace JC.Core.Interfaces
{
    public interface IBasicInformationService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(BasicInformationAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(BasicInformationUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindAsync(string id);

        /// <summary>
        /// 根据车牌号查询模型
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindByCarNumAsync(string carNum);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids, string updater);

        /// <summary>
        /// 是否存在已挂账数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> IsHasAccountedAsync(IEnumerable<string> ids);

        /// <summary>
        /// 批量获取数据
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<List<BasicInformationEntity>> BasicInformationList(IEnumerable<string> ids);

        /// <summary>
        /// 添加带参数
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        BasicInformationUpdateDto BatchEdit(IEnumerable<string> ids);

        /// <summary>
        /// 补充车主联系电话
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="ownerPhone">联系电话</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddOwnersPhoneAsync(string[] ids, string ownerPhone,string userName);

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchUpdateAsync(BasicInformationUpdateDto dto);

        /// <summary>
        /// 根据客户单位名称获取上条数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="costomerUnit">客户单位名称</param>
        /// <returns></returns>
        Task<BasicInformationDto> FindLastByCostomerUnitAsync(string id, string costomerUnit);

        /// <summary>
        /// 检测是否存在车载号
        /// </summary>
        /// <param name="basicinformationId">基础资料表ID，可以为空</param>
        /// <param name="terminalID">车载号</param>
        /// <returns></returns>
        Task<bool> ExistsTerminalIDAsync(string basicinformationId, string terminalID);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> SearchAsync(BasicInformationFilters filters);

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> CalculateSumByFilters(BasicInformationFilters filters);

        /// <summary>
        /// 返回个人车辆数据集合
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetPersonalCarDataListAsync(BasicInformationFilters filters);

        /// <summary>
        /// 分页搜索异常数据
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<AbnormalPaymentDto>> SearchAbnormalAsync(AbnormalFilters filters);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> ImportExcel(BasicInformationFilters filter);

        /// <summary>
        /// 导出excel-服务费入账
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel_FWFRZ(BasicInformationFilters filter);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ImportExcel_Abnormal(AbnormalFilters filter);


        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        Task<string> UploadFiles(IFormFile files, string username);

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
        /// 单条取消审核
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> CancelCheckAsync(string id, string updater);

        /// <summary>
        /// 是否收费
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> ChargeAsync(BasicInformationUpdateDto dto);
    }
}