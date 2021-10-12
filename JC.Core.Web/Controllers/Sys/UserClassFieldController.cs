using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;

namespace JC.Core.Web.Sys.Controllers
{
    /// <summary>
    /// UserField
    /// </summary>
    [Authorize]
    public class UserClassFieldController : Controller
    {
        private readonly IUserClassFieldService _userClassFieldService;
        private readonly IMapper _mapper;

        public UserClassFieldController(IUserClassFieldService userClassFieldSvc, IMapper mapper)
        {
            _userClassFieldService = userClassFieldSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Add(string className)
        {
            @ViewBag.ClassName = className;
            return View(new UserClassFieldAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _userClassFieldService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<UserClassFieldDto, UserClassFieldUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserClassFieldAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _userClassFieldService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserClassFieldUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _userClassFieldService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 用户字段
        /// </summary>
        /// <param name="className">实体名称</param>
        /// <param name="entityFields">实体字段</param>
        /// <param name="entityFieldDescribes">实体字段描述</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> EditUserField(string className, string entityFields, string entityFieldDescribes)
        {
            var result = new JsonResultModel<bool>
            {
                flag = await _userClassFieldService.EditUserField(User.Identity.GetLoginUserId(), User.Identity.Name, className, entityFields, entityFieldDescribes).ConfigureAwait(false)
            };
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _userClassFieldService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(UserClassFieldFilters filters)
        {
            filters.UserId = User.Identity.GetLoginUserId();
            var result = await _userClassFieldService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}