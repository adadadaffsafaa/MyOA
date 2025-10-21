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
            var addRight = _userService.HasRightAsync(userid, "/CustomerArchives/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/CustomerArchives/Edit").Result;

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

            // 反序列化Enclosure字段，填充Attachments列表
            if (!string.IsNullOrEmpty(dto.Enclosure))
            {
                try
                {
                    updateDto.Attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                }
                catch
                {
                    updateDto.Attachments = new List<AttachmentDto>();
                }
            }

            return View(updateDto);
        }

        /// <summary>
        /// 保存新增
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-保存新增")]
        public async Task<IActionResult> SaveAdd(CarDataLibraryAddDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // 处理上传的文件
                    var files = Request.Form.Files;
                    if (files != null && files.Count > 0)
                    {
                        var attachments = new List<AttachmentDto>();
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CarDataLibrary");

                        // 确保上传目录存在
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        foreach (var file in files)
                        {
                            // 验证文件类型
                            var allowedExtensions = new List<string> {
                                ".jpg", ".jpeg", ".png", ".gif", ".bmp",
                            };
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                return Json(new { success = false, message = "只支持图片(JPG/PNG/GIF/BMP）格式" });
                            }


                            // 生成唯一文件名
                            var fileName = $"{Guid.NewGuid()}{fileExtension}";
                            var filePath = Path.Combine(uploadPath, fileName);

                            // 保存文件
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // 添加到附件列表
                            attachments.Add(new AttachmentDto
                            {
                                FileName = file.FileName,
                                FilePath = $"/UploadFile/CarDataLibrary/{fileName}",
                                FileSize = file.Length,
                                FileType = fileExtension,
                                UploadTime = DateTime.Now
                            });
                        }

                        dto.Attachments = attachments;
                    }
                    else
                    {
                        return Json(new StatusDto { Success = false, Message = "请选择附件" });
                    }

                    dto.Creator = User.Identity.GetLoginUserName();
                    var result = await _carDataLibraryService.AddAsync(dto);
                    if (!string.IsNullOrEmpty(result))
                    {
                        return Json(new StatusDto { Success = true, Message = "保存成功" });
                    }
                }

                return Json(new StatusDto { Success = false, Message = "保存失败" });
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 保存编辑
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-保存编辑")]
        public async Task<IActionResult> SaveEdit(CarDataLibraryUpdateDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var allAttachments = new List<AttachmentDto>();
                    
                    // 处理保留的已存在附件
                    var existingAttachmentsJson = Request.Form["existingAttachments"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(existingAttachmentsJson))
                    {
                        try
                        {
                            var existingAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingAttachmentsJson);
                            if (existingAttachments != null)
                            {
                                allAttachments.AddRange(existingAttachments);
                            }
                        }
                        catch (Exception ex)
                        {
                            return Json(new StatusDto { Success = false, Message = "处理已存在附件失败: " + ex.Message });
                        }
                    }

                    // 处理新上传的文件
                    var files = Request.Form.Files;
                    if (files != null && files.Count > 0)
                    {
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CarDataLibrary");

                        // 确保上传目录存在
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        foreach (var file in files)
                        {
                            // 验证文件类型
                            var allowedExtensions = new List<string> {
                                ".jpg", ".jpeg", ".png", ".gif", ".bmp",
                            };
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                return Json(new { success = false, message = "只支持图片(JPG/PNG/GIF/BMP）格式" });
                            }

                            // 生成唯一文件名
                            var fileName = $"{Guid.NewGuid()}{fileExtension}";
                            var filePath = Path.Combine(uploadPath, fileName);

                            // 保存文件
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // 添加到附件列表
                            allAttachments.Add(new AttachmentDto
                            {
                                FileName = file.FileName,
                                FilePath = $"/UploadFile/CarDataLibrary/{fileName}",
                                FileSize = file.Length,
                                FileType = fileExtension,
                                UploadTime = DateTime.Now
                            });
                        }
                    }

                    // 将附件列表序列化为JSON存储到Enclosure字段
                    dto.Attachments = allAttachments;
                    dto.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(allAttachments);

                    dto.Updater = User.Identity.GetLoginUserName();
                    dto.UpdateTime = DateTime.Now;
                    var result = await _carDataLibraryService.UpdateAsync(dto);
                    if (result)
                    {
                        return Json(new StatusDto { Success = true, Message = "保存成功" });
                    }
                }

                return Json(new StatusDto { Success = false, Message = "保存失败" });
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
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
                // 获取车辆资料信息
                var dto = await _carDataLibraryService.FindAsync(id);
                if (dto == null)
                {
                    return NotFound("车辆资料不存在");
                }

                // 解析附件信息
                var attachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(dto.Enclosure))
                {
                    try
                    {
                        attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                    }
                    catch
                    {
                        attachments = new List<AttachmentDto>();
                    }
                }

                if (attachments == null || attachments.Count == 0)
                {
                    return NotFound("没有附件可下载");
                }

                // 创建临时压缩包
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip");
                
                using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                {
                    foreach (var attachment in attachments)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));
                        
                        if (System.IO.File.Exists(filePath))
                        {
                            var entry = zipFile.CreateEntry(attachment.FileName);
                            using (var entryStream = entry.Open())
                            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                            {
                                await fileStream.CopyToAsync(entryStream);
                            }
                        }
                    }
                }

                // 返回文件
                var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                var fileName = $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip";
                
                // 清理临时文件
                System.IO.File.Delete(tempZipPath);
                
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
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
    }
}
