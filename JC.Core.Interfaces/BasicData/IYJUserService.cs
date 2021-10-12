using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.BasicData;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.YjCar;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 油检用户
    /// </summary>
    public interface IYJUserService
    {    
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> AddAsync(XJUserAddDto dto);

        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> AddCarAsync(YjCarDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(XJUserUpdateDto dto);

        /// <summary>
        /// 添加油检车辆
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> AddcarsAsync(YjCarDto dto,string motorCadeArea);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<bool> DeleteCarsAsync(List<YjCarDto> cars,string userid);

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
        Task<XJUserDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<XJUserDto>> SearchAsync(XJUserFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<YjCarDto>> SearchAsynccar(string cdid,XJUserFilters filters);

        /// <summary>
        /// 校验账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<bool> ExistsAccountAsync(string account);

        /// <summary>
        /// 移除油检车辆
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> Removecars(string id);

        /// <summary>
        /// 根据区域获取用户数
        /// </summary>
        /// <returns></returns>
        Task<List<DistributionAreaEntity>> GetAreUser();

        /// <summary>
        /// 根据id或车牌获取车辆资料
        /// </summary>
        /// <returns></returns>
        Task<string> Getcarinfo(string val);

        /// <summary>
        /// 根据用户账号查用户信息
        /// </summary>
        /// <param name="cblAccount"></param>
        /// <returns></returns>
        Task<XJUserDto> FindByCBLAccount(string cblAccount);

    }
}
