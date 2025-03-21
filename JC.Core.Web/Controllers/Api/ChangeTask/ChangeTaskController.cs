using JC.Core.Interfaces.Api.ChangeTask;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.ChangeTask
{
    /// <summary>
    /// 钉钉变更任务管理
    /// </summary>
    [IgnoreRightFilter]
    public class ChangeTaskController : Controller
    {
        private readonly IChangeTaskService _changeTaskService;
        private readonly IRoleService _roleService;

        public ChangeTaskController(IChangeTaskService changeTaskService, IRoleService roleService)
        {
            _changeTaskService = changeTaskService;
            _roleService = roleService;
        }

        /// <summary>
        /// 获取变更任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetChangeTaskCount([FromBody] ApiFilters apiFilters)
        {
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "查看个人车辆所有").ConfigureAwait(false);
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            apiFilters.IsPrivateCarFlag = isPrivateCarFlag;
            apiFilters.IsSuperAdminFlag = isSuperAdminFlag;

            var result = await _changeTaskService.GetChangeTaskCountAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetChangeTaskList([FromBody] ApiFilters apiFilters)
        {
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "查看个人车辆所有").ConfigureAwait(false);
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            apiFilters.IsPrivateCarFlag = isPrivateCarFlag;
            apiFilters.IsSuperAdminFlag = isSuperAdminFlag;

            var result = await _changeTaskService.GetChangeTaskListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取退回的变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAbnormalExitwebtaskList([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetAbnormalExitwebtaskListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 删除变更任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteChangeTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.DeleteChangeTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储变更车牌任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddChangCarNumTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddChangCarNumTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储变更客户名称任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddChangeCustomerTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddChangeCustomerTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储个人车转行业车任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddPrivateShiftIndustryTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddPrivateShiftIndustryTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储行业车转个人车任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddIndustryShiftPrivateTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddIndustryShiftPrivateTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储退网任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddExitWebTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddExitWebTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储转卖任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddCarNumSoldTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddCarNumSoldTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储报停任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddTimeOutTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddTimeOutTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储恢复使用任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddRecoverUseTask([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.AddRecoverUseTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取变更车牌任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetChangeCarNumTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetChangeCarNumTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取变更客户名称任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetChangeCustomerTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetChangeCustomerTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取个人车转行业车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPrivateShiftIndustryTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetPrivateShiftIndustryTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取行业车转个人车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIndustryShiftPrivateTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetIndustryShiftPrivateTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取退网任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExitWebTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetExitWebTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取报停任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTimeOutTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetTimeOutTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取转卖任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumSoldTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetCarNumSoldTaskDetailed(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取恢复使用任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRecoverUseTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _changeTaskService.GetRecoverUseTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取业务员集合
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBusinessList()
        {
            var result = await _changeTaskService.GetBusinessListAsync();

            return Json(result);
        }

        /// <summary>
        /// 获取车牌集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumList([FromBody] ApiFilters apiFilters)
        {
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "查看个人车辆所有").ConfigureAwait(false);
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            apiFilters.IsPrivateCarFlag = isPrivateCarFlag;
            apiFilters.IsSuperAdminFlag = isSuperAdminFlag;

            var result = await _changeTaskService.GetCarNumListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取客户名称集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetCustomerUnitList([FromBody] ApiFilters apiFilters)
        {
            var result = _changeTaskService.GetCustomerUnitList(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 验证该车辆是否存在待处理的任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> VerifyCarNumIsExistTask([FromBody] ApiFilters apiFilters)
        {
            var result =await _changeTaskService.VerifyCarNumIsExistTaskAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 返回业务员变更任务异常单量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAbnormalExitwebtaskCount([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _changeTaskService.GetAbnormalExitwebtaskCountAsync(apiFilters.UserId);

            return Json(proFessionalTitlesList);
        }
    }
}
