using JC.Core.Data.Entity.Api.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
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
        Task<int> GetNotFinishInstallTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 超过一个月未完成安装任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetSurpassOneMonthNotFinishInstallTaskCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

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
        /// 获取安装任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="installTimeScope">安装任务状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</para
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetInstallList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, string installTimeScope, int pageIndex, int pageSize);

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
        /// 获取安装车辆列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</para
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetInstallCarList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取单个业务员安装车辆列表
        /// </summary>
        /// <param name="belongingBusinessId">业务员id</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</para
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetBusinessInstallCarList(string belongingBusinessId, string startDateStr, string endDateStr, string searchValue, int pageIndex, int pageSize);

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
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetSurpassHalfMonthNotFinishMaintenanceTaskCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取维护任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="maintenanceTimeScope">维护任务状态</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</para
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetMaintenanceList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, string searchValue, string maintenanceTimeScope, int pageIndex, int pageSize);

        /// <summary>
        /// 获取未完成常规任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetNotRoutineTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取已完成常规任务数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetFinishRoutineTaskCount(string[] belongingBusinessIdArray, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取常规任务列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员集合</param>
        /// <param name="routineTimeScope">常规任务状态</param>
        /// <param name="startDateStr">开始时间</param>
        /// <param name="endDateStr">结束时间</param>
        /// <param name="searchValue">前端搜索值</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppInstallManageDto>> GetRoutineList(string[] belongingBusinessIdArray, string routineTimeScope, string searchValue, string startDateStr, string endDateStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取小组各业务员的安装车辆数列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <returns></returns>
        Task<List<AppInstallManageDto>> GetBelongingBusinessInstallCarSumList(string[] belongingBusinessIdArray, string startDateStr, string endDateStr);

        /// <summary>
        /// 添加安装单-获取当前登录用户
        /// <param name="userId">用户id</param>
        /// </summary>
        Task<string> GetUsersName(string userId);

        /// <summary>
        /// 添加安装单,常规任务-获取所有用户信息
        /// </summary>
        Task<List<UserDto>> GetBusinessNameList();

        /// <summary>
        /// 添加安装单,常规任务-获取行业客户信息
        /// </summary>
        Task<List<BasicInformationDto>> GetIndustryCustomerUnitList();

        /// <summary>
        /// 添加安装单,常规任务-获取个人客户信息
        /// </summary>
        Task<List<BasicInformationDto>> GetPersonalCustomerUnitList();

        /// <summary>
        /// 添加安装单,常规任务-获取客户信息
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// </summary>
        Task<List<BasicInformationDto>> GetCustomerUnitList(string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 添加安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> AddInstallForm(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 添加维护单-查询异常车辆集合
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="customerUnit">客户名称</param>
        /// </summary>
        Task<List<MaintainDataDto>> GetCarNumList(string carNumStr, string customerUnit);

        /// <summary>
        /// 添加维护单-查询异常车辆的客户集合
        /// </summary>
        Task<List<MaintainDataDto>> GetCostomerNameList();

        /// <summary>
        /// 添加维护单-异常车牌号对应联系人的联系电话
        /// </summary>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <param name="thisContact">本次联系人</param>
        /// <returns></returns>
        Task<string> GetThisDriverTel(string carNumStr, string thisContact);

        /// <summary>
        /// 添加维护单-该车辆是否已经存在维护单了
        /// </summary>
        /// <param name="isCarSum">车牌类型（单条、批量）</param>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        Task<StatusDto> CarNumIsExistMainTainFormParams(string isCarSum, string carNumStr);

        /// <summary>
        /// 添加维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">api参数集</param>
        /// <returns></returns>
        Task<StatusDto> AddMainTainForm(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 添加维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">api参数集</param>
        /// <returns></returns>
        Task<bool> AddRoutineTask(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 查询安装单详情
        /// </summary>
        /// <param name="id">安装id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetInstallFromDetails(string id);

        /// <summary>
        /// 查询安装车辆详情
        /// </summary>
        /// <param name="id">安装id</param>
        /// <param name="carNumStr">车牌号字符串</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetInstallCarDetails(string id, string carNumStr);

        /// <summary>
        /// 查询维护单详情
        /// </summary>
        /// <param name="id">维护Id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetMaintenanceFromDetails(string id);

        /// <summary>
        /// 查询常规单详情
        /// </summary>
        /// <param name="id">维护Id</param>
        /// <returns></returns>
        Task<AppInstallManageDto> GetRoutineFromDetails(string id);

        /// <summary>
        /// 更新维护单
        /// </summary>
        /// <param name="apiInstallFormFilters">api参数集</param>
        /// <returns></returns>
        Task<bool> EditMainTainForm(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 更新安装单-获取字典列表(包括旧设备列表数量)
        /// </summary>
        /// <param name="typeGroupName">字典名称</param>
        /// <param name="id">安装id</param>
        /// <returns></returns>
        Task<List<AppInstallManageDto>> Search(string typeGroupName, string id);

        /// <summary>
        /// 更新安装单-获取上次入账车辆列表
        /// </summary>
        /// <param name="id">安装id</param>
        /// <returns></returns>
        Task<List<AppInstallManageDto>> GetOldCarMessageList(string id);

        /// <summary>
        /// 编辑安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> EditInstallForm(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 编辑常规单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> EditRoutineTask(ApiInstallFormFilters apiInstallFormFilters);

        /// <summary>
        /// 返回客户名称信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        Task<CustomerArchivesDto> GetCostomerNameAndContactTel(string customerUnit);

        /// <summary>
        /// 修复基础资料
        /// </summary>
        /// <returns></returns>
        Task<bool> RepairBasicInformation();
    }
}
