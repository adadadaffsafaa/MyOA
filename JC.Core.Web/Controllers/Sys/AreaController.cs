using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Extentions;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace JC.Core.Web.Controllers
{
    [OperateLogFilter]
    [Description("省市区管理")]
    public class AreaController : Controller
    {
        private readonly IAreaService _areaService;

        public AreaController(IAreaService areaService)
        {
            _areaService = areaService;
        }

        [Description("省市区管理-首页")]
        public ActionResult Index()
        {
            _areaService.UpdatePathCodes();
            return View();
        }

        [Description("省市区管理- 子类添加")]
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="id">父页面ID</param>
        /// <returns></returns>
        public async Task<ActionResult> Add(string id)
        {
            var parentDepartment = await _areaService.Find(id);
            var model = new AreaDto
            {
                ParentId = id
            };
            if (parentDepartment != null)
            {
                model.ParentName = parentDepartment.Name;
            }
            return View(model);
        }

        [Description("省市区管理-添加")]
        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Add(AreaDto model)
        {
            if (ModelState.IsValid)
            {
                var id = await _areaService.Add(model);
                if (id.IsNotBlank())
                {
                    return PartialView("CloseLayerPartial");
                }
            }
            return View(model);
        }

        [Description("省市区管理-编辑")]
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Edit(string id)
        {
            var model = await _areaService.Find(id);
            return View(model);
        }

        [Description("省市区管理-编辑")]
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Edit(AreaDto model)
        {
            if (ModelState.IsValid)
            {
                var success = await _areaService.Update(model);
                if (success)
                {
                    return PartialView("CloseLayerPartial");
                }
            }
            return View(model);
        }

        [Description("省市区管理-删除")]
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            var success = await _areaService.Delete(new List<string> { id });
            return Json(success);
        }

        [Description("省市区管理-获取树")]
        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, IgnoreRightFilter]
        public async Task<ActionResult> GetTrees(TreeFilter model)
        {
            var pages = await _areaService.FindByParentId(model.id);
            return Json(pages);
        }

        [Description("省市区管理-判断是否存在")]
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<ActionResult> Exists(string Id, string Name)
        {
            var exists = await _areaService.IsExists(Id, Name);
            return Json(!exists);
        }

    }
}