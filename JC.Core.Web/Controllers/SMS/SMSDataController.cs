using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.SMS;
using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using System.ComponentModel;

namespace JC.Core.Web.SMS.Controllers
{
    /// <summary>
    /// SMSData
    /// </summary>
    [Authorize]
    [Description("测试控制器")]
    public class SMSDataController : Controller
    {
        private readonly ISMSDataService _smsdataService;
        private readonly IMapper _mapper;

        public SMSDataController(ISMSDataService smsdataSvc, IMapper mapper)
        {
            _smsdataService = smsdataSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("测试实体-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("测试实体-添加页面")]
        public IActionResult Add()
        {
            return View(new SMSDataAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("测试实体-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _smsdataService.FindAsync(id);
            var model = _mapper.Map<SMSDataDto, SMSDataUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("测试实体-添加操作")]
        public async Task<IActionResult> Add(SMSDataAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _smsdataService.AddAsync(dto);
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
        [Description("测试实体-编辑更新操作")]
        public async Task<IActionResult> Edit(SMSDataUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _smsdataService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("测试实体-删除操作")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _smsdataService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(SMSDataFilters filters)
        {
            var result = await _smsdataService.SearchAsync(filters);
            return Json(result);
        }

    }
}