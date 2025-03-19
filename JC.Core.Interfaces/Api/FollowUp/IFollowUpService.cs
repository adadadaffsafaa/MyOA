using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.FollowUp
{
    public interface IFollowUpService
    {
        /// <summary>
        /// 获取行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取预约到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetReservationExpireIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取预约即将到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetReservationWillExpireIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取预约到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetReservationExpireIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取预约即将到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<int> GetReservationWillExpireIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取业务员跟进客户的数量集合
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<List<AppCustomerFollowUpDto>> GetBelongingBusinessFollowUpCustomerCountList(string dateStr, string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 获取小组业务员下指定类型的客户数据列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="followUpTimeScope">跟进类型</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerFollowUpDto>> GetCustomerDataList(string[] belongingBusinessIdArray,string customerType,string followUpTimeScope,string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取单个业务员下指定类型待跟进跟预约已到期的客户数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateStr">时间字符串</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="customerType">客户的类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerFollowUpDto>> GetAllAwaitCustomerDataList( string belongingBusinessId, string dateStr, string searchValue,string customerType, int pageIndex, int pageSize);

        /// <summary>
        /// 获取单个业务员下所有已跟进的客户数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateStr">时间字符串</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerFollowUpDto>> GetAllAlreadyCustomerDataList(string belongingBusinessId, string dateStr, string searchValue, string customerType, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户名下职称列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        Task<List<string>> GetProFessionalTitlesList(string customerArchivesId);

        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="isIntentionStr">是否意向</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<List<AppCustomerFollowUpDto>> GetCustomerUnitList(string[] belongingBusinessIdArray, string searchValue, string isIntentionStr, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户联系人列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <param name="proFessionalTitles">职称</param>
        /// <returns></returns>
        Task<List<AppCustomerFollowUpDto>> GetCustomerContactList(string customerArchivesId,string proFessionalTitles);

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <returns></returns>
        Task<List<UserDto>> GetUsersListAsync();

        /// <summary>
        /// 添加客户跟进记录
        /// </summary>
        /// <param name="apiFilters">api参数集</param>
        /// <returns></returns>
        Task<bool> AddFollowUpRecord(ApiFilters apiFilters);

        /// <summary>
        /// 添加个人车辆跟进记录
        /// </summary>
        /// <param name="apiFilters">api参数集</param>
        /// <returns></returns>
        Task<bool> AddPrivateFollowUpRecord(ApiFilters apiFilters);

        /// <summary>
        /// 获取跟进记录列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <param name="belongingBusinessId">所属业务员id</param>
        /// <param name="followUpMode">跟进模式</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerFollowUpDto>> GetFollowupList(string customerArchivesId, string belongingBusinessId, string followUpMode, int pageIndex, int pageSize);

        /// <summary>
        /// 获取客户档案数据
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        Task<CustomerArchivesDto> GetCustomerArchives(string customerArchivesId);

        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerFollowUpDto>> GetCarMessage(string customerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 获取回款记录列表
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<RecordEntryIndustryDto>> GetCollectMoneyRecordingList(string customerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 添加客户
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        Task<bool> AddCustomerArchives(ApiFilters apiFilters);

        /// <summary>
        /// 返回该客户名称是否已经存在客户档案里面了
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        Task<bool> GetIsAlreadyAlreadyCustomerUnit(string customerUnit);

        /// <summary>
        /// 根据id返回基础资料数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<AppCustomerFollowUpDto> GetBasicInformationDataByIdAsync(string id);
    }
}
