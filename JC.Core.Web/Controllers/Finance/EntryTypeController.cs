using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Finance
{
    public class EntryTypeController : Controller
    {
        private readonly ITypeService _typeService;
        private readonly IUserService _userService;

        public EntryTypeController(ITypeService typeSvc, IUserService userService)
        {
            _typeService = typeSvc;
            _userService = userService;
        }
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/EntryType/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/EntryType/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/EntryType/Delete").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new TypeDto());
        }

        /// <summary>
        /// 添加-保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TypeDto dto)
        {
            var result = await _typeService.AddAsync(dto).ConfigureAwait(false);
            return result.IsNotBlank() ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 编辑入账方式
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _typeService.FindAsync(id).ConfigureAwait(false);
            return View(model);
        }

        /// <summary>
        /// 编辑-保存
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edits(TypeDto dto)
        {
            var result = await _typeService.UpdateAsync(dto, User.Identity.Name).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody] IEnumerable<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _typeService.DeleteAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(TypeFilters filters)
        {
            var result = await _typeService.SearchEntryTypeAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}