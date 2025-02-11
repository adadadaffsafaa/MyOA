using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using System;
using JC.Core.Data;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    [Authorize]
    public class TypeController : Controller
    {
        private readonly ITypeService _TypeService;
        private readonly ITypeGroupService _typeGroupService;
        private readonly IMapper _mapper;
        public TypeDto  TypeGroupid;

        public TypeController(ITypeService _TypeSvc, IMapper mapper, ITypeGroupService typeGroupService)
        {
            _TypeService = _TypeSvc;
            _mapper = mapper;
            _typeGroupService = typeGroupService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index(string id,string name)
        {
            ViewBag.Id = id;
            ViewBag.Name = name;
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
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _TypeService.FindAsync(id);
            ViewBag.typeid = model.TypeCode;
            ViewBag.typename = model.TypeName;
            return RedirectToAction("Index");
            //return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TypeDto dto)
        {
            ViewBag.Ida = dto.TypeGroupId; 
                var result = await _TypeService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index",new {id=dto.TypeGroupId,name = dto.TypeGroupName});
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Edit(TypeDto dto)
        {
                var result = await _TypeService.UpdateAsync(dto, User.Identity.Name);
                if (result)
                    return RedirectToAction("Index", new { id = dto.TypeGroupId, name = dto.TypeGroupName });
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]IEnumerable<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _TypeService.DeleteAsync(ids, User.Identity.Name);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string id, TypeFilters filters)
        {
            var result = await _TypeService.ViewSeaechAsync(id, filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(TypeFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _TypeService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetType(string q,string id)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
                keywords = q
            };
            var result = await _TypeService.Search(filter,id);
            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(depts);
        }

        /// <summary>
        /// 根据字典类型获取字典数据列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTypeListWithTypeCode(TypeFilters filters, string typeGroupCode, string typeGroupName)
        {
            filters.page = 1;
            filters.rows = 100;
            filters.TypeGroupCode = typeGroupCode;
            filters.TypeGroupName = typeGroupName;
            if (filters.TypeGroupCode == "EntryType")
            {
                filters.sidx = "TypeCode";
            }
            var result = await _TypeService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }

    }
}