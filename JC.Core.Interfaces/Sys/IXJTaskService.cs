using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.XJData;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.XJData;
using Hangfire;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 巡检数据-接口
    /// </summary>
    public interface IXJTaskService
    {

        //     Task<string> AddAsync(DistributionAreaAddDto dto);

        //      Task<bool> UpdateAsync(DistributionAreaDto dto);

        //       Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<XJDataDto>> SearchAsync(XJDataFilters filters);

        /// <summary>
        /// 显示以账号名称为主的列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<XJDataDto>> SearchAsync_GrounpBy(XJDataFilters filters);

        /// <summary>
        /// 从巡检列表点击查看进入账号下所有车辆列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarAbnormalDto>> SearchAsync_GrounpByData(CarAbnormalFilters filters, string[] strArr);

        /// <summary>
        /// 添加XJDate巡检数据信息
        /// </summary>
        /// <param name="dto">添加巡检数据模型</param>
        /// <returns></returns>
        Task<string> AddAsync(XJDataAddDto dto);

        /// <summary>
        /// 更新XJDate巡检数据信息
        /// </summary>
        /// <param name="dto">更新巡检数据模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(XJDataUpdateDto dto);

        //根据巡检用户更新所有巡检数据及车队，车辆

        Task<bool> Oilcheck();

        //油检任务
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //[AutomaticRetry(Attempts = 0)]
        Task<bool> OilUpdateAsync_XJData();

        //油检任务
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //[AutomaticRetry(Attempts = 0)]
        Task<bool> OilUpdateAsync_XJDatab();

        //油检任务
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //[AutomaticRetry(Attempts = 0)]
        Task<bool> OilUpdateAsync_XJDatac();

        //油检任务
        //[DisableConcurrentExecution(timeoutInSeconds: 3 * 60)]
        //[AutomaticRetry(Attempts = 0)]
        Task<bool> OilUpdateAsync_XJDatad();

        /// <summary>
        /// 根据id删除：XJDate巡检数据信息
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string id);


        /// <summary>
        /// 客户级别
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<List<CostomerTypeDto>> SearchcostomerLevel(BaseFilter filters, string name);

        /// <summary>
        /// 区域
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<List<TypeDto>> SearchareaName(BaseFilter filters, string name);

        /// <summary>
        /// 巡检区域
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<List<DistributionAreaDto>> SearchxJAreaName(BaseFilter filters, string name);


        /// <summary>
        /// 账号名称
        /// </summary>
        /// <returns></returns>
        Task<List<XJUserDto>> SearchloginName();

        /// <summary>
        /// 车队名称
        /// </summary>
        /// <returns></returns>
        Task<List<MotorCadeInfoDto>> SearchmotorCadeName();

        /// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        Task<List<XJUserDto>> SearchcostomerName();

        /// <summary>
        /// 车辆名称
        /// </summary>
        /// <returns></returns>
        Task<List<CarAbnormalDto>> SearchcarNum(string ID);

        /// <summary>
        /// 车辆名称Y
        /// </summary>
        /// <returns></returns>
        Task<List<CarAbnormalDto>> SearchcarNumY(string ID);

    }
}
