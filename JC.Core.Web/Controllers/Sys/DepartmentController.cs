using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Extentions;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 部门管理
    /// </summary>
    [OperateLogFilter]
    [Description("部门管理")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [DisplayName("部门管理-首页")]
        [Description("部门管理-首页")]
        public ActionResult Index()
        {
            return View();
        }

        [Description("部门管理-添加")]
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="id">父页面ID</param>
        /// <returns></returns>
        public async Task<ActionResult> Add(string id)
        {
            var parentDepartment = await _departmentService.Find(id);
            var model = new DepartmentDto
            {
                ParentId = id
            };
            if (parentDepartment != null)
            {
                model.ParentName = parentDepartment.FullName;
            }
            return View(model);
        }

        [IgnoreRightFilter]
        public async Task<ActionResult> GetOrg(string id)
        {
            var department = await _departmentService.Find(id);
            return Json(department);
        }

        [Description("部门管理-添加")]
        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Add(DepartmentDto model)
        {
            if (ModelState.IsValid)
            {
                var departmentId = await _departmentService.Add(model);
                if (departmentId.IsNotBlank())
                {
                    return PartialView("CloseLayerPartial");
                }
            }
            return View(model);
        }
        [DisplayName("部门管理-编辑")]
        [Description("部门管理-编辑")]
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Edit(string id)
        {
            var model = await _departmentService.Find(id);
            return View(model);
        }

        [Description("部门管理-编辑")]
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Edit(DepartmentDto model)
        {
            if (ModelState.IsValid)
            {
                var success = await _departmentService.Update(model);
                if (success)
                {
                    return PartialView("CloseLayerPartial");
                }
            }
            return View(model);
        }

        [Description("部门管理-删除")]
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            var success = await _departmentService.Delete(new List<string> { id });
            return Json(success);
        }

        [Description("部门管理-获取树")]
        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost, IgnoreRightFilter]
        public async Task<ActionResult> GetTrees(TreeFilter model)
        {
            var pages = await _departmentService.FindByParentId(model.id);
            return Json(pages);
        }

        [Description("部门管理-获取树")]
        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetDepartments(string q)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
                keywords = q
            };
            var result = await _departmentService.Search(filter);
            var depts = new
            {
                results = result.rows.Select(x => new {id = x.Id, text = x.FullName})
            };
            return Json(depts);
        }

        /// <summary>
        /// 查看部门
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据人员查找属于部门")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> SelectDepartment(string DepartmentID)
        {
            var dto = await _departmentService.SearchAsyncDepartment(DepartmentID);

            return Json(dto);
        }
    }
}