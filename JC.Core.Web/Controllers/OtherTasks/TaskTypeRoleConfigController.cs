using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using JC.Core.Models.Enum;

namespace JC.Core.Web.Controllers.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置控制器
    /// </summary>
    [Authorize]
    [Description("任务类型角色配置控制器")]
    public class TaskTypeRoleConfigController : Controller
    {
        private readonly ITaskTypeRoleConfigService _taskTypeRoleConfigService;
        private readonly IMapper _mapper;

        public TaskTypeRoleConfigController(ITaskTypeRoleConfigService taskTypeRoleConfigService, IMapper mapper)
        {
            _taskTypeRoleConfigService = taskTypeRoleConfigService;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Add()
        {
            return View(new TaskTypeRoleConfigAddDto());
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _taskTypeRoleConfigService.FindAsync(id);
            if (dto == null)
            {
                return NotFound();
            }

            var updateDto = _mapper.Map<TaskTypeRoleConfigUpdateDto>(dto);
            return View(updateDto);
        }

        /// <summary>
        /// 添加任务类型角色配置
        /// </summary>
        /// <param name="dto">任务类型角色配置添加DTO</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Add([FromBody] TaskTypeRoleConfigAddDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto { Success = false, Message = "数据验证失败" });
            }

            try
            {
                var creator = User.Identity.Name;
                var id = await _taskTypeRoleConfigService.AddAsync(dto, creator);
                return Json(new StatusDto { Success = true, Message = "添加成功", Data = id });
            }
            catch (System.Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = $"添加失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 更新任务类型角色配置
        /// </summary>
        /// <param name="dto">任务类型角色配置更新DTO</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Update([FromBody] TaskTypeRoleConfigUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto { Success = false, Message = "数据验证失败" });
            }

            try
            {
                var updater = User.Identity.Name;
                var result = await _taskTypeRoleConfigService.UpdateAsync(dto, updater);
                return Json(new StatusDto { Success = result, Message = result ? "更新成功" : "更新失败" });
            }
            catch (System.Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = $"更新失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除任务类型角色配置
        /// </summary>
        /// <param name="ids">配置ID列表</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Delete([FromBody] IEnumerable<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.Any())
            {
                result.flag = await _taskTypeRoleConfigService.DeleteAsync(ids).ConfigureAwait(false);
                return Json(result);
            }

            return Json(result);
        }

        /// <summary>
        /// 根据ID获取任务类型角色配置
        /// </summary>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> Get(string id)
        {
            var dto = await _taskTypeRoleConfigService.FindAsync(id);
            if (dto == null)
            {
                return Json(new StatusDto { Success = false, Message = "数据不存在" });
            }

            return Json(new StatusDto { Success = true, DataList = dto });
        }

        /// <summary>
        /// 分页搜索任务类型角色配置
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Search(TaskTypeRoleConfigFilters filters)
        {
            if (filters == null)
            {
                filters = new TaskTypeRoleConfigFilters { page = 1, rows = 10 };
            }

            var result = await _taskTypeRoleConfigService.SearchAsync(filters);
            return Json(result);
        }
    }
}

