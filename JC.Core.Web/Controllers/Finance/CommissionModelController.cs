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
using JC.CoreInterfaces;
using System.ComponentModel;
using System;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 提成模式控制器
    /// </summary>
    [Authorize]
    [Description("提成模式控制器")]
    public class CommissionModelController : Controller
    {
        private readonly ICommissionModelService _commissionmodelService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public CommissionModelController(ICommissionModelService commissionmodelSvc, IUserService userService, IMapper mapper)
        {
            _commissionmodelService = commissionmodelSvc;
            _userService = userService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("提成模式控制器--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/CommissionModel/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/CommissionModel/Edit").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("提成模式控制器--添加")]
        public IActionResult Add()
        {
            return View(new CommissionModelAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("提成模式控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _commissionmodelService.FindAsync(id).ConfigureAwait(false);
            CommissionModelUpdateDto model = new CommissionModelUpdateDto
            {
                Id = dto.Id,
                Model = dto.Model,
                CreateDateTime = dto.CreateDateTime,
                Creator = dto.Creator,
                Updater = dto.Updater,
                UpdateTime = dto.UpdateTime,
                IsDeleted = dto.IsDeleted
            };
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("提成模式控制器--添加保存")]
        public async Task<IActionResult> Add(CommissionModelAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Creator = User.Identity.Name;
                var result = await _commissionmodelService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return Json(result);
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
        [Description("提成模式控制器--编辑保存")]
        public async Task<IActionResult> Edit(CommissionModelUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _commissionmodelService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("提成模式控制器--删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _commissionmodelService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("提成模式控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(CommissionModelFilters filters)
        {
            var result = await _commissionmodelService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}