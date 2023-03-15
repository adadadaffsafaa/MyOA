using JC.Core.Data.Entity.Api.Install;
using JC.Core.Models;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.InstallManage
{
    public interface IInstallManageService
    {
        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetNotFinishInstallTaskCount(string[] belongingBusinessIdArray,string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 超过一个月未完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetSurpassOneMonthNotFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetInstallCarSumTotal(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetSurpassHalfMonthNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取小组各业务员的安装车辆数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <returns></returns>
        Task<List<InstallGroupInfoApi>> GetBelongingBusinessInstallCarSumList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr);

        /// <summary>
        /// 获取所有用户信息
        /// </summary>
        Task<List<UserDto>> GetBusinessNameList();

        /// <summary>
        /// 获取所有客户信息
        /// </summary>
        Task<List<CustomerArchivesDto>> GetCustomerUnitList();

        /// <summary>
        /// 添加安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> AddInstallForm(ApiInstallFormFilters apiInstallFormFilters);
    }
}
