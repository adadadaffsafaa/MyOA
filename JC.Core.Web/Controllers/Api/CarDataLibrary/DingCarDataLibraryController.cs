using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Filters.CarDataLibrary;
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
        /// <param name="file">文件</param>
        /// <param name="id">id</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string id, [FromForm] string userId)
        {
           
            var result = await _carDataLibraryService.UploadFileAsync(file, id, userId);

            return Json(result);
        }

        /// <summary>
        /// 新增车辆资料
        /// </summary>
        /// <param name="files">文件</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="remarks">备注</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        [HttpPost]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> AddCarDataLibrar(
            [FromForm] List<IFormFile> files, 
            [FromForm] string carNum, 
            [FromForm] string carType, 
            [FromForm] string customerUnit, 
            [FromForm] string contactNumber,
            [FromForm] string remarks, 
            [FromForm] string userId)
        {
            var result = await _carDataLibraryService.AddCarDataLibrarAsync(files, carNum, carType, customerUnit, contactNumber, remarks, userId);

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
            var result = await _carDataLibraryService.DeleteFileAsync(apiFilters.FilePath, apiFilters.Id, apiFilters.UserId);

            return Json(result);
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBasicInformationCarNum([FromBody] ApiFilters apiFilters)
        {
            CarDataLibraryFilters filters = new()
            {
                page = apiFilters.page,
                rows = apiFilters.rows,
                CarNum = apiFilters.CarNum
            };
           
            var result = await _carDataLibraryService.GetBasicInformationCarNumAsync(filters);
            return Json(result.rows);
        }
    }
}
