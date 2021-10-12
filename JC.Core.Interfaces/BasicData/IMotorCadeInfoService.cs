using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.BasicData;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 车队资料
    /// </summary>
    public interface IMotorCadeInfoService
    {

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> AddAsync(MotorCadeInfoAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> UpdateAsync(MotorCadeInfoUpdateDto dto);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<MotorCadeInfoDto> FindAsync(string id);

        /// <summary>
        /// 根据车百路车队ID查找车队
        /// </summary>
        /// <param name="cblId"></param>
        /// <returns></returns>
        Task<MotorCadeInfoDto> FindByCBLId(string cblId);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<MotorCadeInfoDto>> SearchAsync(MotorCadeInfoFilters filters);

        /// <summary>
        /// 获取用户下车队的所有区域
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<string> GetMotorCadeArea(string xjuserId);

        /// <summary>
        /// 获取用户下车队的油检车辆总数量
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        Task<int> GetCarSum(string xjuserId);

        /// <summary>
        /// 获取用户下车队的车辆总数量
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        Task<int> GetOilCarSum(string xjuserId);

        /// <summary>
        /// 根据用户获取车队名称
        /// </summary>
        /// <param name="xjuserId"></param>
        /// <returns></returns>
        Task<string> GetMotorCadeInfo(string xjuserId);

        /// <summary>
        /// 根据巡检区域获取车辆总数
        /// </summary>
        /// <param name="xjAre"></param>
        /// <returns></returns>
        Task<int> GetCarSumByAre(string xjAre);

        /// <summary>
        /// 根据巡检区域获取车辆总数
        /// </summary>
        /// <param name="xjAre"></param>
        /// <returns></returns>
        Task<int> GetAreUserSumByAre(string xjAre);

        /// <summary>
        /// 校验账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<bool> ExistsMotorCadeNameAsync(string motorCodeName);

    }
}
