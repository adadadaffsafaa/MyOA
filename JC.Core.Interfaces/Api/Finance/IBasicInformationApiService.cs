using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Api.Finance;
using JC.Core.Infrastructure;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance
{
    public interface IBasicInformationApiService
    {
        /// <summary>
        /// 获取服务费小组次月到期和已到期汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        Task<string> GetGroupServiceFeeSummaryDateAsync(string groupMembers);

        /// <summary>
        /// 获取小组服务费次月到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireIndustryCustomersListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组次月到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireIndustryCostListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组次月到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireTrucksCountListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组次月到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireTrucksCostListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组已到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireIndustryCustomersListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组已到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireIndustryCostLisAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组已到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireTrucksCountListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取小组已到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireTrucksCostListAsync(string groupMembers, string carType, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前入账业务员次月到期数、已到期服务费
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <returns></returns>
        Task<string> GetEntryBusinessServiceFeeAsync(string entryBusiness);

        /// <summary>
        /// 获取当前组入账业务员次月到期数、已到期服务费数据
        /// </summary>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ServiceFeeCollectEntity>> PostGroupEntryBusinessServiceFeeListAsync(string groupMembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前入账业务员次月到期、已到期服务费数据
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationApiEntity>> PostEntryBusinessServiceFeeListAsync(string entryBusiness, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 根据id查询判断是否存在基础资料实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        Task<bool> IsExistBasicInformationAsync(string Id);

        /// <summary>
        /// 根据id获取基础资料实体数据
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        Task<BasicInformationApiEntity> GetBasicInformationEntityAsync(string Id);

        /// <summary>
        /// 获取在基础资料表中不存在的车牌号
        /// </summary>
        /// <param name="carnumstr">逗号拼接的车牌号字符串</param>
        /// <returns></returns>
        Task<string> GetNoExistCarNums(string carnumstr);

        /// <summary>
        /// 提交服务费数据到新OA数据库
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="custfinaClassToJson">封装的Json数据</param>
        /// <param name="costomerunit">客户名称</param>
        /// <param name="collectiontype">收款项目</param>
        /// <param name="collectionAmount">收款金额</param>
        /// <param name="entryType">收款方式</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="entryBusiness">入账业务员</param>
        /// <returns></returns>
        Task<bool> PostServiceFeeData(string id, string custfinaClassToJson, string costomerunit, string collectiontype, string collectionAmount, string entryType, string entryDate, string entryBusiness);

        /// <summary>
        /// 删除提交到新OA数据库的服务费数据
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="operate">操作人</param>
        /// <returns></returns>
        Task<bool> DelServiceFeeData(string id, string operate);
    }
}
