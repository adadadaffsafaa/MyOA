using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// GPS续费证明接口
    /// </summary>
    public interface IGpsRenewalProveService
    {
        /// <summary>
        /// GPS续费证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> SearchAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetBasicInformationAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 校验基础资料
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="isSuperAdminFlag">是否拥有超级管理员角色</param>
        /// <param name="isIssuedAllRenewalProveFlag">是否拥有开具所有续费证明角色</param>
        /// <param name="userId">当前登录人</param>
        /// <returns></returns>
        Task<string> IsVerifyBasicInformationAsync(string[] ids, bool isSuperAdminFlag, bool isIssuedAllRenewalProveFlag, string userId);

        /// <summary>
        /// 返回要开GPS续费证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        Task<List<GpsRenewalProveDto>> GetGpsRenewalProveCarDataListAsync(string idArrayStr);

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="gpsRenewalProveAddDataList">要下单的gps续费证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <param name="userId">操作人Id</param>
        /// <returns></returns>
        Task<bool> GpsRenewalProvePlaceAnOrderAsync(List<GpsRenewalProveDto> gpsRenewalProveAddDataList, string belongingBusiness, string belongingBusinessId, string userName, string userId);

        /// <summary>
        /// 返回GPS续费证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetGpsRenewalProveDataAsync(string id);


        /// <summary>
        /// 根据批量id返回GPS续费证明数据
        /// </summary>
        /// <param name="batchPlaceAnOrderId">批量id</param>
        /// <returns></returns>
        Task<GpsRenewalProveEntity> GetGpsRenewalProveDataByBatchPlaceAnOrderIdAsync(string batchPlaceAnOrderId);

        /// <summary>
        /// 删除GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询过滤</param>
        /// <returns></returns>
        Task<bool> DeleteGpsRenewalProveDataAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// 校验续费证明数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="operateType">操作类型</param>
        /// <returns></returns>
        Task<string> IsVerifyGpsRenewalProveAsync(string[] ids, string operateType);

        /// <summary>
        /// 校验入账数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        Task<StatusDto> IsVerifyEntryDataAsync(string[] ids);

        /// <summary>
        /// 校验核销回款数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        Task<StatusDto> IsVerifyWriteOffDataAsync(string[] ids);

        /// <summary>
        /// 返回GPS续费证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetGpsRenewalProveListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <returns></returns>
        Task<bool> EditGPSRenewalPageDataAsync(GpsRenewalProveDto data);

        /// <summary>
        /// 批量编辑GPS续费证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <returns></returns>
        Task<bool> BatchEditGpsRenewalProveDataAsync(GpsRenewalProveDto data);

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<string> GeneratedGpsRenewalProveAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 批量下载电子档
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> BatchDownloadAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// 返回证明电子档地址
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="type">电子档类型 （image为图片，pdf为PDF文档）</param>
        /// <returns></returns>
        Task<string> GetProveUrlAddressAsync(string id, string type);

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询过滤</param>
        /// <returns></returns>
        Task<bool> InvalidatedGpsRenewalProveDataAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// 处理货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveHandleFreightDataListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 缺资料页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveMissingDataListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 处理GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<bool> HandleGpsRenewalProveFreightDataAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 补充GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<bool> SupplementGpsRenewalProveDataAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 还原货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveRevertFreightDataListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 还原GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<bool> RenewalGpsRenewalProveFreightDataAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 打印GPS续费证明页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> PrintGpsRenewalProveDataListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 打印续费证明
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="printType">打印类型（0->续费证明,1->主动安全续费证明）</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> PrintGpsRenewalProve(string id, string printType, string userName);

        /// <summary>
        /// GPS续费证明查询页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveSelectDataListAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 返回GPS续费证明入账数据
        /// </summary>
        /// <param name="idsArrayStr">id数组字符串</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetGpsRenewalProveEntryDataAsync(string idsArrayStr);

        /// <summary>
        /// 入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> CustomerEntryAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 更改所属业务员操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> EditBelongingBusinessOperateAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 批量编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> BatchEditProveStorageAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 核销回款操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userName">操作人</param>
        /// <param name="invalidatedRemarks">核销理由</param>
        /// <returns></returns>
        Task<bool> WriteOffGpsRenewalProveDataAsync(string[] ids, string invalidatedRemarks, string userName);

        /// <summary>
        /// 添加备注
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        Task<bool> AddRemarksAsync(string id, string remarks, string userName);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> ExportAsync(GpsRenewalProveFiters filters);

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        Task<StatusDto> UploadFiles(IFormFile files);
    }
}
