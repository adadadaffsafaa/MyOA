using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.NetworkTask
{
    /// <summary>
    /// 
    /// </summary>
    [IgnoreRightFilter]
    public class NetworkTaskApiController : Controller
    {
        private readonly ITransferNetworkTaskService _transferNetworkTaskService;

        public NetworkTaskApiController(ITransferNetworkTaskService transferNetworkTaskService)
        {
            _transferNetworkTaskService = transferNetworkTaskService;
        }

        /// <summary>
        /// 获取任务数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _transferNetworkTaskService.GetTaskCountAsync(apiFilters.UserId);

            return Json(count);
        }

        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTaskList([FromBody] ApiFilters apiFilters)
        {
            var taskList = await _transferNetworkTaskService.GetTaskListAsync(apiFilters);

            return Json(taskList);
        }
    }
}
