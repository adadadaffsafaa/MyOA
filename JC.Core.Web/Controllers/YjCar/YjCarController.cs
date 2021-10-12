using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.YjCar;
using JC.Core.Models.YjCar;
using JC.Core.Models.Filters.YjCar;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using System.ComponentModel;

namespace JC.Core.Web.YjCar.Controllers
{
    /// <summary>
    /// YjCar
    /// </summary>
    [Authorize]
    public class YjCarController : Controller
    {
        private readonly IYjCarService _yjcarService;
        private readonly IMapper _mapper;

        public YjCarController(IYjCarService yjcarSvc, IMapper mapper)
        {
            _yjcarService = yjcarSvc;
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
        public IActionResult Add()
        {
            return View(new YjCarDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _yjcarService.FindAsync(id);
            //var model = _mapper.Map<YjCarDto, YjCarUpdateDto>(dto);
            if (dto.IsPumpCar==true)
            {
                dto.IsPumpCarstring = "是";
            }
            else
            {
                dto.IsPumpCarstring = "否";

            }


            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(YjCarAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _yjcarService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 查看油检车辆
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看油检车辆")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _yjcarService.FindAsync(id);
            if (dto.IsPumpCar == true)
            {
                dto.IsPumpCarstring = "是";
            }
            else
            {
                dto.IsPumpCarstring = "否";
            }
            if (dto.IsNeedle == true)
            {
                dto.IsNeedlestring = "是";
            }
            else
            {
                dto.IsNeedlestring = "否";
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
        public async Task<IActionResult> Edit(YjCarDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _yjcarService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _yjcarService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(YjCarFilters filters)
        {
            var result = await _yjcarService.SearchAsync(filters);
            return Json(result);
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(YjCarFilters filter)
        {
            var data = await _yjcarService.ImportExcel(filter);

            return Json(data);
        }

    }
}