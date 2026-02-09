using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JC.Core.Web.Controllers.AbnormalDaily
{
    /// <summary>
    /// 预警规则控制器
    /// </summary>
    [IgnoreRightFilter]
    public class WarningRuleController : Controller
    {
        private readonly IWarningRuleService _warningRuleService;

        public WarningRuleController(IWarningRuleService warningRuleService)
        {
            _warningRuleService = warningRuleService;
        }

        /// <summary>
        /// 预警规则列表页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Description("预警规则管理")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Description("添加预警规则")]
        public IActionResult Add()
        {
            return View(new WarningRuleAddDto());
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">规则ID</param>
        /// <returns></returns>
        [HttpGet]
        [Description("编辑预警规则")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _warningRuleService.GetByIdAsync(id);
            if (dto == null)
            {
                return RedirectToAction("Index");
            }

            var updateDto = new WarningRuleUpdateDto
            {
                Id = dto.Id,
                BizType = dto.BizType,
                DispatchStatus = dto.DispatchStatus,
                CustomerLevel = dto.CustomerLevel,
                CustomerType = dto.CustomerType,
                OverdueHours = dto.OverdueHours,
                WarningLevel = dto.WarningLevel,
                Priority = dto.Priority,
                IsEnabled = dto.IsEnabled
            };

            return View(updateDto);
        }

        /// <summary>
        /// 获取预警规则列表（分页）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("获取预警规则列表")]
        public async Task<IActionResult> GetListWithPager(WarningRuleFilters filters)
        {
            var result = await _warningRuleService.GetListAsync(filters ?? new WarningRuleFilters());
            return Json(result);
        }

        /// <summary>
        /// 添加预警规则
        /// </summary>
        /// <param name="dto">规则信息</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("添加预警规则")]
        public async Task<IActionResult> Add([FromBody] WarningRuleAddDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto
                {
                    Success = false,
                    Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                });
            }

            var result = await _warningRuleService.AddAsync(dto);
            return Json(result);
        }

        /// <summary>
        /// 更新预警规则
        /// </summary>
        /// <param name="dto">规则信息</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("更新预警规则")]
        public async Task<IActionResult> Update([FromBody] WarningRuleUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto
                {
                    Success = false,
                    Message = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                });
            }

            var result = await _warningRuleService.UpdateAsync(dto);
            return Json(result);
        }

        /// <summary>
        /// 删除预警规则
        /// </summary>
        /// <param name="id">规则ID</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("删除预警规则")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _warningRuleService.DeleteAsync(id);
            return Json(result);
        }

        /// <summary>
        /// 批量删除预警规则
        /// </summary>
        /// <param name="ids">规则ID数组</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Description("批量删除预警规则")]
        public async Task<IActionResult> BatchDelete([FromBody] string[] ids)
        {
            var result = await _warningRuleService.BatchDeleteAsync(ids);
            return Json(result);
        }
    }
}

