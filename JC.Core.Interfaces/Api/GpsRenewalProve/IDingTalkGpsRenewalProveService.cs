using JC.Core.Infrastructure;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Prove;
using JC.Core.Models.XJData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.GpsRenewalProve
{
    public interface IDingTalkGpsRenewalProveService
    {
        /// <summary>
        /// 获取证明数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<GpsRenewalProveStatDto> GetProveCountAsync(ApiFilters apiFilters);

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="dto">要下单的gps续费证明数据</param>
        /// <returns></returns>
        Task<StatusDto> AddProveDataAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> GeneratedGpsRenewalProveAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetProveDataListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 导出证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> ExportProveDataListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 查询证明数据集合
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<GpsRenewalProveDto>> SelectProveDataListAsync(string carNum);

        /// <summary>
        /// 返回GPS续费证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetGpsRenewalProveDataAsync(string id);

        /// <summary>
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        Task<bool> EditProveDataAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// 删除证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> DeleteGpsRenewalProveAsync(ApiFilters apiFilters);

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="apiFilters">查询过滤</param>
        /// <returns></returns>
        Task<StatusDto> InvalidatedProveDataAsync(ApiFilters apiFilters);

        /// <summary>
        /// 返回基础资料的车辆集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<GpsRenewalProveDto>> GetBasicInformationCarDataListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 返回异常车辆数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<CarAbnormalDto> GetCarAbnormalDataAsync(ApiFilters apiFilters);

        /// <summary>
        /// 校验基础资料
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="isSuperAdminFlag">是否拥有超级管理员角色</param>
        /// <param name="isIssuedAllRenewalProveFlag">是否拥有开具所有续费证明角色</param>
        /// <param name="userId">当前登录人</param>
        /// <returns></returns>
        Task<string> IsVerifyBasicInformationAsync(string id, bool isSuperAdminFlag, bool isIssuedAllRenewalProveFlag, string userId);

        /// <summary>
        /// 返回设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<GpsRenewalProveDto>> GetEquipmentMessageDataListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetInvalidatedTaskCountAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedTaskListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetInvalidatedTaskDetailedAsync(ApiFilters apiFilters);

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> AgreeInvalidatedProveAsync(ApiFilters apiFilters);

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<bool> RefuseInvalidatedProveAsync(ApiFilters apiFilters);

        /// <summary>
        /// 返回GPS续费证明入账数据
        /// </summary>
        /// <param name="idArrayString">id</param>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetGpsRenewalProveEntryDataAsync(string idArrayString, string userId);

        /// <summary>
        /// 入账GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        Task<StatusDto> EntryProveDataAsync(GpsRenewalProveDto dto);

        /// <summary>
        /// 返回GPS续费证明批量入账数据
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<GpsRenewalProveDto> GetGpsRenewalProveBatchEntryDataAsync(string id, string userId);

        /// <summary>
        /// 获取登录用户所属小组名下各业务证明列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<List<GpsRenewalProveDto>> GetBelongingBusinessGpsRenewalProveListAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取该业务员已作废证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedProveListAsync(string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 导出该业务员已作废证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <returns></returns>
        Task<StatusDto> ExportInvalidatedProveListAsync(string belongingBusinessId);

        /// <summary>
        /// 获取该业务员未回款证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetNotPaymentProveListAsync(string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员已入账未回款证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<GpsRenewalProveDto>> GetEntryNotPaymentProveListAsync(string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 导出该业务员未回款证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <returns></returns>
        Task<StatusDto> ExportNotPaymentProveListAsync(string belongingBusinessId);

        /// <summary>
        /// 导出该业务员已入账未回款证明列表
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <returns></returns>
        Task<StatusDto> ExportEntryNotPaymentProveListAsync(string belongingBusinessId);

    }
}
