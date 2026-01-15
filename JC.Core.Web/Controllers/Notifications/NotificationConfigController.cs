using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using JC.Core.Models.Enum;

namespace JC.Core.Web.Controllers.Notifications
{
    /// <summary>
    /// 通知提醒配置控制器
    /// </summary>
    [Authorize]
    [Description("通知提醒配置控制器")]
    public class NotificationConfigController : Controller
    {
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IMapper _mapper;

        public NotificationConfigController(INotificationConfigService notificationConfigService, IMapper mapper)
        {
            _notificationConfigService = notificationConfigService;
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
            return View(new NotificationConfigAddDto());
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _notificationConfigService.FindAsync(id);
            if (dto == null)
            {
                return NotFound();
            }

            var updateDto = _mapper.Map<NotificationConfigUpdateDto>(dto);
            updateDto.UserIds = dto.Users?.Select(u => u.UserId).ToList() ?? new List<string>();

            return View(updateDto);
        }

        /// <summary>
        /// 添加通知配置
        /// </summary>
        /// <param name="dto">通知配置添加DTO</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Add([FromBody] NotificationConfigAddDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto { Success = false, Message = "数据验证失败" });
            }

            try
            {
                var creator = User.Identity.Name;
                var id = await _notificationConfigService.AddAsync(dto, creator);
                return Json(new StatusDto { Success = true, Message = "添加成功", Data = id });
            }
            catch (System.Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = $"添加失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 更新通知配置
        /// </summary>
        /// <param name="dto">通知配置更新DTO</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Update([FromBody] NotificationConfigUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return Json(new StatusDto { Success = false, Message = "数据验证失败" });
            }

            try
            {
                var updater = User.Identity.Name;
                var result = await _notificationConfigService.UpdateAsync(dto, updater);
                return Json(new StatusDto { Success = result, Message = result ? "更新成功" : "更新失败" });
            }
            catch (System.Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = $"更新失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除通知配置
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
                result.flag = await _notificationConfigService.DeleteAsync(ids).ConfigureAwait(false);
                return Json(result);
            }

            return Json(result);
        }

        /// <summary>
        /// 根据ID获取通知配置
        /// </summary>
        /// <param name="id">配置ID</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> Get(string id)
        {
            var dto = await _notificationConfigService.FindAsync(id);
            if (dto == null)
            {
                return Json(new StatusDto { Success = false, Message = "数据不存在" });
            }

            return Json(new StatusDto { Success = true, DataList = dto });
        }

        /// <summary>
        /// 分页搜索通知配置
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Search( NotificationConfigFilters filters)
        {
            if (filters == null)
            {
                filters = new NotificationConfigFilters { page = 1, rows = 10 };
            }

            var result = await _notificationConfigService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索在职用户（用于配置中选择用户）- POST方式
        /// </summary>
        /// <param name="filters">搜索过滤器</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> SearchActiveUsers([FromBody] UserSearchFilters filters)
        {
            if (filters == null)
            {
                filters = new UserSearchFilters { page = 1, rows = 20 };
            }

            var result = await _notificationConfigService.SearchActiveUsersAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索在职用户（用于select2）- GET方式
        /// </summary>
        /// <param name="keyword">搜索关键字</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> SearchActiveUsersForSelect2(string keyword)
        {
            var filters = new UserSearchFilters 
            { 
                UserName = keyword ?? "",
                page = 1, 
                rows = 50 
            };

            var result = await _notificationConfigService.SearchActiveUsersAsync(filters);
            
            // 转换为select2需要的格式
            var items = result.rows?.Select(x => new
            {
                id = x.UserId,
                text = $"{x.UserRealName}{(string.IsNullOrWhiteSpace(x.LoginName) ? "" : $" ({x.LoginName})")}{(string.IsNullOrWhiteSpace(x.DepartmentName) ? "" : $" - {x.DepartmentName}")}",
                realName = x.UserRealName,
                loginName = x.LoginName,
                departmentName = x.DepartmentName
            }).ToArray() ?? new object[0];

            return Json(items);
        }
    }
}

