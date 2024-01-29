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
using System.ComponentModel;
using System;
using log4net;
using JC.Core.Infrastructure.Utilities;
using Microsoft.Extensions.Caching.Memory;
using JC.CoreInterfaces.Logging;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// Group
    /// </summary>
    [Authorize]
    [Description("分组管理控制器")]
    public class TGroupController : Controller
    {
        private readonly ITGroupService _groupService;
        private readonly IMapper _mapper;
        private IMemoryCache _cache;
        private IDataLogCache _dataCache;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(TGroupController).Name);

        public TGroupController(ITGroupService groupSvc, IMapper mapper)
        {
            _groupService = groupSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("分组管理-列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加显示页面
        /// </summary>
        /// <returns></returns>
        [Description("分组管理-添加显示页面")]
        public IActionResult Add()
        {
            return View(new TGroupAddDto());
        }

        /// <summary>
        /// 编辑显示页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("分组管理-编辑显示页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _groupService.FindAsync(id);
            var model = _mapper.Map<TGroupDto, TGroupUpdateDto>(dto);
            model.DepartmentNameExt = model.DepartmentName;
            model.TeamLeaderExt = model.TeamLeader;
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [Description("分组管理-添加保存")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TGroupAddDto dto)
        {
            if (ModelState.IsValid)
            {
                bool flag = false;
                string result = null;
                if (!string.IsNullOrEmpty(dto.GroupName))
                {
                    flag = await _groupService.FindByGroupNameAsync("", dto.GroupName);
                }

                if (!flag)
                {
                    dto.Creator = User.Identity.Name;
                    result = await _groupService.AddAsync(dto);
                }

                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("分组管理-编辑保存")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TGroupUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                bool flag = false;
                bool result = false;
                if (!string.IsNullOrEmpty(dto.GroupName))
                {
                    flag = await _groupService.FindByGroupNameAsync(dto.Id, dto.GroupName);
                }

                if (!flag)
                {
                    dto.Updater = User.Identity.Name;
                    dto.UpdateTime = DateTime.Now;
                    result = await _groupService.UpdateAsync(dto);
                    if (result)
                    {
                        //List<string> aa = MemoryCacheHelper.GetCacheKeys();
                        //log.Info("test");
                        return RedirectToAction("Index");
                    }
                }
            }
            return View(dto);
        }

        /// <summary>
        /// 验证组名是否重复
        /// </summary>
        /// <param name="groupName">组名</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyGroupName(string groupName)
        {
            var isExists = await _groupService.FindByGroupNameAsync(null, groupName);
            return isExists ? Json("组名已存在") : Json(data: true);
        }

        /// <summary>
        /// 根据主键和组名查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="groupName">组名</param>
        /// <returns></returns>
        [Description("分组管理-根据主键和组名查询模型")]
        [IgnoreRightFilter]
        public async Task<IActionResult> FindByGroupNameAsync(string groupName, string id = "")
        {
            var result = new JsonResultModel<bool>();
            if (!string.IsNullOrEmpty(groupName))
            {
                result.flag = await _groupService.FindByGroupNameAsync(id, groupName);
            }
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("分组管理-删除")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _groupService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("分组管理-搜索页面")]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(TGroupFilters filters)
        {
            var result = await _groupService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 父组查询
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("分组管理-父组查询")]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(TGroupFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            var result = await _groupService.SearchAsync(filters);
            return Json(new { value = result.rows });
        }
    }
}