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

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 菜单
    /// </summary>
    [Authorize]
    public class DataLogItemController : Controller
    {
        private readonly IDataLogItemService _datalogitemService;
        private readonly IMapper _mapper;

        public DataLogItemController(IDataLogItemService _dataitemLogSvc, IMapper mapper)
        {
            _datalogitemService = _dataitemLogSvc;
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
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(DataLogItemFilters filters)
        {
            var result = await _datalogitemService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithKeywords(DataLogItemFilters filters)
        {
            filters.page = 1;
            filters.rows = 10;
            //filters.ExcludeType = MenuType.Action; 
            var result = await _datalogitemService.SearchAsync(filters);
            return Json(new {value = result.rows});
        }
    }
}