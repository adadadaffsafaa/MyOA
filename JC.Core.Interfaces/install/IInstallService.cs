using JC.Core.Models.Install;
using JC.Core.Models.Filters.Install;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Data.Entity.XJData;

namespace JC.Core.Interfaces.Install
{
    public interface IInstallService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(InstallAddDto dto, string postData, List<CKSIMInfoAddDto> motorCadeInfos);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallUpdateDto dto);
      
        Task<bool> SelectProcessUpdateAsync(InstallCKSIMInfoDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool>ProcessAsync(InstallUpdateDto dto,string username);

        /// <summary>
        /// 计算计划/实际安装数量合计
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> CalculateSumByFilters(InstallFilters filters);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallDto> FindAsync(string id);

        /// <summary>
        /// 安装页面派单功能根据主键查询模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<InstallUpdateDto> FindAsynctoUpdateDto(string id);

        /// <summary>
        /// 协调审核
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="username">用户名</param>
        /// <returns></returns>
        Task<bool> ExamineAsync(InstallCKSIMInfoDto dto,string username);

        /// <summary>
        /// 更新客户档案
        /// </summary>
        /// <param name="dto">前端数据</param>
        /// <param name="username">用户名</param>
        /// <returns></returns>
        Task<bool> UpdateCustomerArchives(InstallCKSIMInfoDto dto, string username);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallCKSIMInfoDto> SelectProcessFindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids, string userName);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallDto>> SearchAsync(InstallFilters filters);

        PagedResult<InstallDto> SelectList(InstallFilters filters, IEnumerable<InstallDto> querySelect, List<InstallEntity> queryList);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallDto>> SearchAsyncKB(InstallFilters filters);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<List<CKSIMInfoDto>> FindcarAsync(string id);

        /// <summary>
        /// 补全车辆信息
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<int> CompletionCarInfo(CKSIMInfoUpdateDto dto);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> ExportExcel(InstallFilters filters);

        /// <summary>
        /// 初始化安装异常状态
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        Task<bool> InitInstallAbnormal(string id);

        /// <summary>
        /// 检查是否已存在车牌号和终端ID都相同的基础资料数据
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="equipmentID">终端ID</param>
        /// <returns></returns>
        Task<bool> CheckBasicInformation(string carNum ,string equipmentID);
    }
}