using JC.Core.Interfaces.Finance;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class BasicInformationApiController : Controller
    {
        private readonly IBasicInformationApiService _basicInfomationApiService;
        public BasicInformationApiController(IBasicInformationApiService basicInfomationApiService)
        {
            _basicInfomationApiService = basicInfomationApiService;
        }

        /// <summary>
        /// 获取服务费小组次月到期和已到期汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-获取服务费小组次月到期和已到期汇总数据")]
        public async Task<IActionResult> GetGroupServiceFeeSummaryDate(string groupMembers)
        {
            string str = await _basicInfomationApiService.GetGroupServiceFeeSummaryDateAsync(groupMembers).ConfigureAwait(false);
            return Json(str);
        }

        /// <summary>
        /// 获取小组服务费次月到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组服务费次月到期行业客户列表")]
        public async Task<IActionResult> PostGroupNextMonthExpireIndustryCustomersList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupNextMonthExpireIndustryCustomersListAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组次月到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组次月到期行业费用列表")]
        public async Task<IActionResult> PostGroupNextMonthExpireIndustryCostList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupNextMonthExpireIndustryCostListAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组次月到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组次月到期货车列表")]
        public async Task<IActionResult> PostGroupNextMonthExpireTrucksCountList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupNextMonthExpireTrucksCountListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组次月到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组次月到期货车列表")]
        public async Task<IActionResult> PostGroupNextMonthExpireTrucksCostList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupNextMonthExpireTrucksCostListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组已到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组已到期行业客户列表")]
        public async Task<IActionResult> PostGroupExpireIndustryCustomersList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupExpireIndustryCustomersListAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组已到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组已到期行业客户列表")]
        public async Task<IActionResult> PostGroupExpireIndustryCostLis(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupExpireIndustryCostLisAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组已到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组已到期货车列表")]
        public async Task<IActionResult> PostGroupExpireTrucksCountList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupExpireTrucksCountListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组已到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组已到期货车列表")]
        public async Task<IActionResult> PostGroupExpireTrucksCostList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupExpireTrucksCostListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取当前入账业务员次月到期数、已到期服务费
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App- 获取当前入账业务员次月到期数、已到期服务费")]
        public async Task<IActionResult> GetEntryBusinessServiceFee(string entryBusiness)
        {
            string str = await _basicInfomationApiService.GetEntryBusinessServiceFeeAsync(entryBusiness).ConfigureAwait(false);
            return Json(str);
        }

        /// <summary>
        /// 获取当前组入账业务员次月到期数、已到期服务费数据
        /// </summary>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App- 获取当前组入账业务员次月到期数、已到期服务费数据")]
        public async Task<IActionResult> PostGroupEntryBusinessServiceFeeList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostGroupEntryBusinessServiceFeeListAsync(groupMembers, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取当前入账业务员次月到期、已到期服务费数据
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前入账业务员次月到期、已到期服务费数据")]
        public async Task<IActionResult> PostEntryBusinessServiceFeeList(string entryBusiness, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _basicInfomationApiService.PostEntryBusinessServiceFeeListAsync(entryBusiness, pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据id查询判断是否存在基础资料实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-根据id查询判断是否存在基础资料实体")]
        public async Task<IActionResult> IsExistBasicInformation(string Id)
        {
            return Json(await _basicInfomationApiService.IsExistBasicInformationAsync(Id).ConfigureAwait(false));
        }

        /// <summary>
        /// 根据id获取基础资料实体数据
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取基础资料实体数据")]
        public async Task<IActionResult> GetBasicInformationEntity(string Id)
        {
            var result = await _basicInfomationApiService.GetBasicInformationEntityAsync(Id).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取在基础资料表中不存在的车牌号
        /// </summary>
        /// <param name="carnumstr">逗号拼接的车牌号字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpGet]
        [Description("App-获取在基础资料表中不存在的车牌号")]
        public async Task<IActionResult> GetNoExistCarNums(string carnumstr)
        {
            var result = await _basicInfomationApiService.GetNoExistCarNums(carnumstr).ConfigureAwait(false);
            return Json(result);
        }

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
        [IgnoreRightFilter]
        [HttpPost]
        [Description("App-提交服务费数据到新OA数据库")]
        public async Task<IActionResult> PostServiceFeeData(string id, string custfinaClassToJson, string costomerunit, string collectiontype, string collectionAmount, string entryType, string entryDate, string entryBusiness)
        {
            return Json(await _basicInfomationApiService.PostServiceFeeData(id, custfinaClassToJson, costomerunit, collectiontype, collectionAmount, entryType, entryDate, entryBusiness).ConfigureAwait(false));
        }

        /// <summary>
        /// 删除提交到新OA数据库的服务费数据
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="operate">操作人</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpPost]
        [Description("App-删除提交到新OA数据库的服务费数据")]
        public async Task<IActionResult> DelServiceFeeData(string id,string operate)
        {
            return Json(await _basicInfomationApiService.DelServiceFeeData(id, operate).ConfigureAwait(false));
        }
    }
}
