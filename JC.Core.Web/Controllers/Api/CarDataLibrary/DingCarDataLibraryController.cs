using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.CarDataLibrary
{
    [IgnoreRightFilter]
    public class DingCarDataLibraryController : Controller
    {
        private readonly ICarDataLibraryService _carDataLibraryService;

        public DingCarDataLibraryController( ICarDataLibraryService carDataLibraryService)
        {
            _carDataLibraryService = carDataLibraryService;
        }

        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumList([FromBody] ApiFilters apiFilters)
        {
            var carNumList = await _carDataLibraryService.GetCarNumListAsync(apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(carNumList);
        }

        /// <summary>
        /// 根据id查询车辆资料
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDataLibraryById([FromBody] ApiFilters apiFilters)
        {
            var dto = await _carDataLibraryService.FindAsync(apiFilters.Id);

            return Json(dto);
        }

        /// <summary>
        /// 根据id上传车辆资料
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string id)
        {
           
            var result = await _carDataLibraryService.UploadFileAsync(file, id);

            return Json(result);
        }

        /// <summary>
        /// 根据id删除车辆资料
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteFile([FromBody] ApiFilters apiFilters)
        {
            var result = await _carDataLibraryService.DeleteFileAsync(apiFilters.FilePath, apiFilters.Id);

            return Json(result);
        }
    }
}
