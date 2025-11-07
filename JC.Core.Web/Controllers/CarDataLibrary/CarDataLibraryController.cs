using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.CarDataLibrary;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库控制器
    /// </summary>
    [Authorize]
    [Description("车辆资料库控制器")]
    public class CarDataLibraryController : Controller
    {
        private readonly ICarDataLibraryService _carDataLibraryService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public CarDataLibraryController(ICarDataLibraryService carDataLibraryService, IMapper mapper, IUserService userService)
        {
            _carDataLibraryService = carDataLibraryService;
            _mapper = mapper;
            _userService = userService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("车辆资料库-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/CarDataLibrary/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/CarDataLibrary/Edit").Result;

            @ViewBag.EditRight = editRight;
            @ViewBag.AddRight = addRight;

            return View();
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-分页查询")]
        public async Task<IActionResult> GetListWithPager(CarDataLibraryFilters filters)
        {
            try
            {
                InitFilters(filters);

                var result = await _carDataLibraryService.SearchAsync(filters);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 新增页面
        /// </summary>
        /// <returns></returns>
        [Description("车辆资料库-新增页面")]
        public IActionResult Add()
        {
            var dto = new CarDataLibraryAddDto();
            return View(dto);
        }

        /// <summary>
        /// 批量上传页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-批量上传页面")]
        public IActionResult BatchUpload()
        {
            return View();
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        [Description("车辆资料库-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _carDataLibraryService.FindAsync(id);
            if (dto == null)
            {
                return NotFound("车辆资料不存在");
            }

            var updateDto = new CarDataLibraryUpdateDto
            {
                Id = dto.Id,
                CarNum = dto.CarNum,
                Enclosure = dto.Enclosure,
                Remarks = dto.Remarks
            };

            return View(updateDto);
        }

        /// <summary>
        /// 保存新增
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [RequestSizeLimit(104857600)]
        [Description("车辆资料库-保存新增")]
        public async Task<IActionResult> SaveAdd(CarDataLibraryAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var files = Request.Form.Files;
                var creator = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.SaveAddWithFilesAsync(dto, files, creator);
                return Json(result);
            }

            return Json(new StatusDto { Success = false, Message = "模型验证失败" });
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [RequestSizeLimit(104857600)]
        [Description("车辆资料库-保存编辑")]
        public async Task<IActionResult> SaveEdit(CarDataLibraryUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var files = Request.Form.Files;
                var existingAttachmentsJson = Request.Form["existingAttachments"].FirstOrDefault();
                var updater = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.SaveEditWithFilesAsync(dto, files, existingAttachmentsJson, updater);
                return Json(result);
            }

            return Json(new StatusDto { Success = false, Message = "模型验证失败" });
        }

        /// <summary>
        /// 验证车牌号是否存在
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-验证车牌号是否存在")]
        public async Task<IActionResult> ExistsByCarNum(string carNum)
        {
            var result = await _carDataLibraryService.ExistsByCarNumAsync(carNum, null);
            if (result)
            {
                return Json(new StatusDto { Success = true, Message = "保存成功" });
            }

            return Json(new StatusDto { Success = false, Message = "保存失败" });
        }

        /// <summary>
        /// 下载全部文件（压缩包）
        /// </summary>
        /// <param name="id">车辆资料ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-下载全部文件")]
        public async Task<IActionResult> DownloadAllFiles(string id)
        {
            try
            {
                var (fileBytes, fileName) = await _carDataLibraryService.DownloadAllFilesAsync(id);
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 批量下载多个车辆的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">车辆资料ID列表，用逗号分隔</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-批量下载文件")]
        public async Task<IActionResult> BatchDownloadFiles(string ids)
        {
            try
            {
                if (string.IsNullOrEmpty(ids))
                {
                    return Json(new { success = false, message = "请选择至少一个车辆资料" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (idList.Count == 0)
                {
                    return Json(new { success = false, message = "请选择至少一个车辆资料" });
                }

                var (fileBytes, fileName) = await _carDataLibraryService.BatchDownloadFilesAsync(idList);
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 批量保存新增（根据二级文件夹名称作为车牌号）
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [RequestSizeLimit(1048576000)] // 1GB限制
        [Description("车辆资料库-批量保存新增")]
        public async Task<IActionResult> BatchSaveAdd()
        {
            try
            {
                var files = Request.Form.Files;
                if (files == null || files.Count == 0)
                {
                    return Json(new StatusDto { Success = false, Message = "请选择文件夹" });
                }

                var creator = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.BatchSaveAddWithFilesAsync(files, creator);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = "批量上传失败: " + ex.Message });
            }
        }


        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetBasicInformationCarNum(CarDataLibraryFilters filters, string CarName)
        {
            filters.page = 1;
            filters.rows = 50;
            filters.CarNum = CarName;
            var result = await _carDataLibraryService.GetBasicInformationCarNumAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 初始化查询参数类
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private static void InitFilters(CarDataLibraryFilters filters)
        {
            if (!string.IsNullOrEmpty(filters.Separator) && !string.IsNullOrEmpty(filters.Content))
            {
                var field = filters.Field;
                var separator = filters.Separator;
                var content = filters.Content;
                if (field == "车牌")
                {
                    content = content.Substring(1, content.Length - 1);
                    string[] sArray = content.Split(separator);
                    filters.CarNumArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.CarNumArray[i] = separator + sArray[i];
                    }
                }
                else
                {
                    int n = Convert.ToInt32(separator);
                    if (n > 0)
                        filters.TerminalIDArray = (string[])StringExtension.GetSeparateSubString(content, n).ToArray(typeof(string));
                }
            }
        }
    }
}
