using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Customer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.Cost
{
    public interface ICostService
    {
        /// <summary>
        /// 获取选定月份近三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetLastThreeMonthsInstallUnCollectedCarCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetLastThreeMonthsInstallUnCollectedAmountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetMoreThanThreeMonthsInstallUnCollectedCarCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsInstallUnCollectedAmountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取安装未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsNoFollowInstallUnCollectedCountAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取安装未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsNoFollowInstallUnPrivateCarCountAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取服务未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsNoFollowServiceUnCollectedCountAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取服务未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsNoFollowServiceUnPrivateCarCountAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费到期客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetThisMonthCustomerCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费到期车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetThisMonthCaNumCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费到期总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetThisMonthServiceFeeAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月内服务费到期客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetLastThreeMonthsCustomerCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月内服务费到期车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetLastThreeMonthsCarNumCountAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月内到期服务费总额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetLastThreeMonthsServiceFeeAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取当前服务费已到期的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetExpireCustomerCountAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取当前服务费已到期的车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetExpireCarNumCountssAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取当前服务费已到期的总金额
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetExpireServiceFeeAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取登录用户所属小组名下该月的入账总金额
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetRecordedAmountAsync(string startDateStr, string endDateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取登录用户所属小组名下各业务该月的入账金额列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<List<RecordEntryFoundationDto>> GetbelongingBusinessIdRecordedAmountListAsync(string startDateStr, string endDateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取用户该月的入账客户列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> GetbelongingBusinessIdRecordedCustomerListAsync(string startDateStr, string endDateStr, string belongingBusinessId,string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取用户该月的个人货车入账客户列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> GetbelongingBusinessIdPersonalRecordedCustomerListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取用户该月的一站式入账车辆列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> GetBelongingBusinessIdOneStopCarListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取用户该月的保险入账车辆列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> GetBelongingBusinessIdInSuranceCarListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户该批次的车辆明细列表
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryDetailedDto>> GetRecordedCustomerDetailedListAsync(string entryAuditState, string industryCustomerAccountId, string costomerUnit,string costType, int pageIndex, int pageSize);

        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期客户数和安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取该业务员所有的服务费超期数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeDataByBelongingBusinessIdAsync(string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员所有的安装费超期数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireInstallFeeDataByBelongingBusinessIdAsync(string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员所属小组成员的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateType">时间类型（近三月、超三月、本月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationListAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string dateType, string searchValue,int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员所属小组成员的个人车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateType">时间类型（近三月、超三月、本月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetPrivateCarInformationListAsync(string dateStr, string[] belongingBusinessIdArray, string belongingBusinessId, string costType, string dateType, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationInThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 根据Id获取基础资料数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetBasicInformationByIdAsync(string id);

        /// <summary>
        /// 根据Id获取新装挂账数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetInstallAccountByIdAsync(string id);

        /// <summary>
        /// 获取该业务员小组的服务费车辆信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetServiceFeeBasicInformationByCustomerUnitAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationByCustomerUnitAsync(string dateStr, string costomerUnit, string[] belongingBusinessIdArray, string belongingBusinessId, string dateType, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">客户单位</param>
        /// <param name="belongingBusinessId">所属业务员id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationByCustomerUnitAsync(string costomerUnit, string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员小组的安装费车辆挂账信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetInstallFeeInstallAccountByCustomerUnitAsync(string dateStr,string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取安装费车辆挂账信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetInstallAccountFeeDataAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType);

        /// <summary>
        /// 获取服务费车辆挂账信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetServiceFeeExpirationDataAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType);

        /// <summary>
        /// 获取该业务员费用已跟进的客户列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetFeeFollowListByCustomerUnitAsync(string dateStr, string belongingBusinessId, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该业务员已跟进个人车辆列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetPrivateCarFollowListAsync(string dateStr, string belongingBusinessId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该客户名下未回款挂账明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">客户单位</param> 
        /// <param name="BelongingBusinessIdArray">所属业务员Id集合</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInstallAccountByCustomerUnitAsync(string dateStr, string costomerUnit, string[] BelongingBusinessIdArray, string belongingBusinessId, string dateType, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆数据
        /// </summary>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetVehicleListAsync(string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取近三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 获取超三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 获取本月服务费超期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 获取服务费已超期的车辆信息
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationAsync(string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize);

        /// <summary>
        /// 获取选定日期安装未回款近三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取选定日期安装未回款超三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize);


        /// <summary>
        /// 获取选定日期该月服务费到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationByCustomerAsync(string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 根据传入ID获取该安装未回款的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetExpireInstallFeeCarDetailAsync(string id);

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetExpireServiceFeeCarDetailAsync(string id);

        /// <summary>
        /// 获取该客户名下新装入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireInstallFeeCarDetailWithinThisCustomerAsync(string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarDetailWithinThisCustomerAsync(string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下近三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarNumberWithinThreeMonthsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下超三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCarNumberThreeMonthsAgoByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下该月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireTotalServiceFreeCurrentMothsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下近三月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCustomerNumberAfterThreeMonthsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下截止当前时间，服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarCostInformationDto>> GetExpireCustomerNumberByCustomerAsync(string costomerUnit, int pageIndex, int pageSize);
    }
}
