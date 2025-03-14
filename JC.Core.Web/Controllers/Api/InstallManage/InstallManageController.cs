using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.InstallManage
{
    /// <summary>
    /// 钉钉安装管理
    /// </summary>
    [IgnoreRightFilter]
    public class InstallManageController : Controller
    {
        private readonly IInstallManageService _installManageService;
        private readonly ITypeGroupService _typeGroupService;

        public InstallManageController(IInstallManageService installManageService, ITypeGroupService typeGroupService)
        {
            _installManageService = installManageService;
            _typeGroupService = typeGroupService;
        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetNotFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过一个月未完成安装任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassOneMonthNotFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetSurpassOneMonthNotFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取安装任务列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallList(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr,apiInstallFormFilters.SearchValue,apiInstallFormFilters.InstallTimeScope, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallCarSumTotal([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallCarSumTotal(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取安装车辆列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallCarList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallCarList(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.SearchValue, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取单个业务员安装车辆列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBusinessInstallCarList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetBusinessInstallCarList(apiInstallFormFilters.BelongingBusinessId, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.SearchValue, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotFinishMaintenanceTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetNotFinishMaintenanceTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassHalfMonthNotFinishMaintenanceTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetSurpassHalfMonthNotFinishMaintenanceTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取维护任务列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMaintenanceList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetMaintenanceList(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.SearchValue,apiInstallFormFilters.MaintenanceTimeScope, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取未完成的常规任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotRoutineTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetNotRoutineTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取已完成的常规任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFinishRoutineTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetFinishRoutineTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取常规任务列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRoutineList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetRoutineList(apiInstallFormFilters.BelongingBusinessIdArray,apiInstallFormFilters.RoutineTimeScope,apiInstallFormFilters.SearchValue, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取小组各业务员的安装车辆数列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessInstallCarSumList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetBelongingBusinessInstallCarSumList(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr);

            return Json(count);
        }

        /// <summary>
        /// 添加安装单-获取用户名称
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetUsersName([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetUsersName(apiInstallFormFilters.UserId);

            return Json(count);
        }


        /// <summary>
        /// 添加安装单,常规任务-获取所有用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBusinessNameList()
        {
            var count = await _installManageService.GetBusinessNameList();

            return Json(count);
        }

        /// <summary>
        /// 添加安装单-获取行业客户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIndustryCustomerUnitList()
        {
            var count = await _installManageService.GetIndustryCustomerUnitList();

            return Json(count);
        }

        /// <summary>
        /// 添加安装单-获取个人客户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPersonalCustomerUnitList()
        {
            var count = await _installManageService.GetPersonalCustomerUnitList();

            return Json(count);
        }

        /// <summary>
        /// 添加安装单-获取客户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitList([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetCustomerUnitList(apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 添加安装单数据
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddInstallForm([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.AddInstallForm(apiInstallFormFilters);

            return Json(count);
        }

        /// <summary>
        /// 添加维护单-查询异常车辆集合
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetCarNumList(apiInstallFormFilters.CarNumStr,apiInstallFormFilters.CustomerUnit);

            return Json(count);
        }

        /// <summary>
        /// 添加维护单-查询异常车辆的客户集合
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCostomerNameList()
        {
            var count = await _installManageService.GetCostomerNameList();

            return Json(count);
        }

        /// <summary>
        /// 添加维护单-异常车牌号对应联系人的联系电话
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetThisDriverTel([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetThisDriverTel(apiInstallFormFilters.CarNumStr, apiInstallFormFilters.ThisContact);

            return Json(count);
        }

        /// <summary>
        /// 添加维护单-该车辆是否已经存在维护单了
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CarNumIsExistMainTainFormParams([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.CarNumIsExistMainTainFormParams(apiInstallFormFilters.IsCarSum, apiInstallFormFilters.CarNumStr);

            return Json(count);
        }

        /// <summary>
        /// 添加维护单数据
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddMainTainForm([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.AddMainTainForm(apiInstallFormFilters);

            return Json(count);
        }

        /// <summary>
        /// 添加常规任务数据
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddRoutineTask([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.AddRoutineTask(apiInstallFormFilters);

            return Json(count);
        }

        /// <summary>
        /// 查询安装单详情
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallFromDetails([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallFromDetails(apiInstallFormFilters.Id);

            return Json(count);
        }

        /// <summary>
        /// 查询安装车辆详情
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallCarDetails([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallCarDetails(apiInstallFormFilters.Id,apiInstallFormFilters.CarNumStr);

            return Json(count);
        }

        /// <summary>
        /// 查询维护单详情
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMaintenanceFromDetails([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetMaintenanceFromDetails(apiInstallFormFilters.Id);

            return Json(count);
        }

        /// <summary>
        /// 更新维护单数据
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditMainTainForm([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.EditMainTainForm(apiInstallFormFilters);

            return Json(count);
        }

        /// <summary>
        /// 更新安装单-获取字典列表(包括旧设备列表数量)
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetTypes([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var result = await _installManageService.Search(apiInstallFormFilters.TypeGroupName, apiInstallFormFilters.Id);
            return Json(result);
        }

        /// <summary>
        /// 更新安装单-获取上次入账车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetOldCarMessageList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var result = await _installManageService.GetOldCarMessageList(apiInstallFormFilters.Id);
            return Json(result);
        }

        /// <summary>
        /// 编辑安装单数据
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditInstallForm([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.EditInstallForm(apiInstallFormFilters);

            return Json(count);
        }

        /// <summary>
        /// 查询常规单详情
        /// </summary>
        /// <param name="apiInstallFormFilters">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRoutineFromDetails([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetRoutineFromDetails(apiInstallFormFilters.Id);

            return Json(count);
        }

        /// <summary>
        /// 编辑常规单数据
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditRoutineTask([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.EditRoutineTask(apiInstallFormFilters);

            return Json(count);
        }


        /// <summary>
        /// 返回客户负责人以及电话信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCostomerNameAndContactTel([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _installManageService.GetCostomerNameAndContactTel(apiFilters.CustomerUnit);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 修复基础资料
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> RepairBasicInformation()
        {
            var count = await _installManageService.RepairBasicInformation();

            return Json(count);
        }
    }
}
