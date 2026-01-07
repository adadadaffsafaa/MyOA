using AutoMapper;
using JC.Core.Data;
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
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.IO.Compression;
using System.Threading.Tasks;
using JC.Core.Services.AppServices.Workflow;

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
        private readonly MySQLContext _context;
        private readonly WorkflowGatewayClient _workflowClient;
        private readonly IHttpClientFactory _httpClientFactory;

        public CarDataLibraryController(
            ICarDataLibraryService carDataLibraryService,
            IMapper mapper,
            IUserService userService,
            MySQLContext context,
            WorkflowGatewayClient workflowClient,
            IHttpClientFactory httpClientFactory)
        {
            _carDataLibraryService = carDataLibraryService;
            _mapper = mapper;
            _userService = userService;
            _context = context;
            _workflowClient = workflowClient;
            _httpClientFactory = httpClientFactory;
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
        /// 根据客户档案ID获取客户公共附件
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-获取客户公共附件")]
        public async Task<IActionResult> GetCustomerArchiveEnclosure(string customerArchivesId)
        {
            if (string.IsNullOrEmpty(customerArchivesId))
            {
                return Json(new { success = false, message = "客户档案ID不能为空" });
            }

            try
            {
                var customerArchive = await _context.CustomerArchives
                    .Where(x => x.Id == customerArchivesId && !x.IsDeleted)
                    .FirstOrDefaultAsync();

                if (customerArchive == null)
                {
                    return Json(new { success = false, message = "客户档案不存在" });
                }

                var enclosure = customerArchive.Enclosure;
                var attachments = new List<AttachmentDto>();

                if (!string.IsNullOrEmpty(enclosure))
                {
                    try
                    {
                        attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                        if (attachments == null)
                        {
                            attachments = new List<AttachmentDto>();
                        }
                        else
                        {
                            // 如果文件大小为0或缺失，从文件系统读取实际大小
                            foreach (var attachment in attachments)
                            {
                                if (attachment.FileSize == 0 && !string.IsNullOrEmpty(attachment.FilePath))
                                {
                                    try
                                    {
                                        var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                                        if (System.IO.File.Exists(physicalPath))
                                        {
                                            var fileInfo = new FileInfo(physicalPath);
                                            attachment.FileSize = fileInfo.Length;
                                        }
                                    }
                                    catch
                                    {
                                        // 如果读取失败，保持原值
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        attachments = new List<AttachmentDto>();
                    }
                }

                return Json(new { success = true, data = attachments });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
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
                CustomerUnit = dto.CustomerUnit,
                CarType = string.IsNullOrEmpty(dto.CarType) ? "个人车" : dto.CarType,
                Enclosure = dto.Enclosure,
                Remarks = dto.Remarks,
                ContactNumber = dto.ContactNumber
            };
            
            // 如果是行业车，需要获取客户档案ID和附件信息
            string customerArchiveEnclosure = null;
            if (updateDto.CarType == "行业车" && !string.IsNullOrEmpty(updateDto.CustomerUnit))
            {
                var customerArchive = await _context.CustomerArchives
                    .Where(x => x.CustomerUnit == updateDto.CustomerUnit && !x.IsDeleted)
                    .FirstOrDefaultAsync();
                if (customerArchive != null)
                {
                    updateDto.CustomerArchivesId = customerArchive.Id;
                    var enclosure = customerArchive.Enclosure;
                    
                    // 如果Enclosure不为空，解析并修复FileSize为0的情况
                    if (!string.IsNullOrEmpty(enclosure))
                    {
                        try
                        {
                            var attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                            if (attachments != null)
                            {
                                // 如果文件大小为0或缺失，从文件系统读取实际大小
                                foreach (var attachment in attachments)
                                {
                                    if (attachment.FileSize == 0 && !string.IsNullOrEmpty(attachment.FilePath))
                                    {
                                        try
                                        {
                                            var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                                            if (System.IO.File.Exists(physicalPath))
                                            {
                                                var fileInfo = new FileInfo(physicalPath);
                                                attachment.FileSize = fileInfo.Length;
                                            }
                                        }
                                        catch
                                        {
                                            // 如果读取失败，保持原值
                                        }
                                    }
                                }
                                // 重新序列化为JSON
                                customerArchiveEnclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachments);
                            }
                            else
                            {
                                customerArchiveEnclosure = enclosure;
                            }
                        }
                        catch
                        {
                            customerArchiveEnclosure = enclosure;
                        }
                    }
                }
            }

            ViewBag.CustomerArchiveEnclosure = customerArchiveEnclosure;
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
                var existingCustomerArchiveAttachmentsJson = Request.Form["existingCustomerArchiveAttachments"].FirstOrDefault();
                var creator = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.SaveAddWithFilesAsync(dto, files, existingCustomerArchiveAttachmentsJson, creator);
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
                var existingCustomerArchiveAttachmentsJson = Request.Form["existingCustomerArchiveAttachments"].FirstOrDefault();
                var updater = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.SaveEditWithFilesAsync(dto, files, existingAttachmentsJson, existingCustomerArchiveAttachmentsJson, updater);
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
        /// <param name="ids">车辆资料ID列表，用逗号分隔（支持GET和POST）</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("车辆资料库-批量下载文件")]
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> BatchDownloadFiles(string ids)
        {
            try
            {
                // 支持POST请求（从FormData获取）
                if (string.IsNullOrEmpty(ids) && Request.Method == "POST")
                {
                    ids = Request.Form["ids"].ToString();
                }

                if (string.IsNullOrEmpty(ids))
                {
                    return Json(new { success = false, message = "请选择至少一个车辆资料" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (idList.Count == 0)
                {
                    return Json(new { success = false, message = "请选择至少一个车辆资料" });
                }

                // 对于大文件，使用流式下载
                var (tempFilePath, fileName) = await _carDataLibraryService.BatchDownloadFilesAsStreamAsync(idList);
                
                try
                {
                    // 使用流式返回，避免将整个文件加载到内存
                    var fileStream = new FileStream(tempFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.DeleteOnClose | FileOptions.Asynchronous);
                    return File(fileStream, "application/zip", fileName);
                }
                catch
                {
                    // 如果流式返回失败，尝试清理临时文件
                    try
                    {
                        if (System.IO.File.Exists(tempFilePath))
                        {
                            System.IO.File.Delete(tempFilePath);
                        }
                    }
                    catch { }
                    throw;
                }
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

                // 获取车牌号映射信息（如果前端传递了）
                Dictionary<string, string> carNumMapping = null;
                if (Request.Form.ContainsKey("carNumMapping"))
                {
                    var mappingJson = Request.Form["carNumMapping"].ToString();
                    if (!string.IsNullOrEmpty(mappingJson))
                    {
                        try
                        {
                            carNumMapping = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(mappingJson);
                        }
                        catch
                        {
                            // 如果解析失败，忽略映射信息
                        }
                    }
                }

                // 获取联系电话映射信息（如果前端传递了）
                Dictionary<string, string> contactNumberMapping = null;
                if (Request.Form.ContainsKey("contactNumberMapping"))
                {
                    var contactMappingJson = Request.Form["contactNumberMapping"].ToString();
                    if (!string.IsNullOrEmpty(contactMappingJson))
                    {
                        try
                        {
                            contactNumberMapping = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(contactMappingJson);
                        }
                        catch
                        {
                            // 如果解析失败，忽略映射信息
                        }
                    }
                }

                // 获取车类型、客户名称等信息
                var carType = Request.Form.ContainsKey("CarType") ? Request.Form["CarType"].ToString() : "个人车";
                var customerUnit = Request.Form.ContainsKey("CustomerUnit") ? Request.Form["CustomerUnit"].ToString() : "";
                var customerArchivesId = Request.Form.ContainsKey("CustomerArchivesId") ? Request.Form["CustomerArchivesId"].ToString() : "";

                // 获取客户公共附件文件
                var customerArchiveFiles = Request.Form.Files.Where(f => f.Name == "customerArchiveFiles").ToList();

                // 获取已存在的客户公共附件信息
                List<AttachmentDto> existingCustomerArchiveAttachments = null;
                if (Request.Form.ContainsKey("existingCustomerArchiveAttachments"))
                {
                    var attachmentsJson = Request.Form["existingCustomerArchiveAttachments"].ToString();
                    if (!string.IsNullOrEmpty(attachmentsJson))
                    {
                        try
                        {
                            existingCustomerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(attachmentsJson);
                        }
                        catch
                        {
                            // 如果解析失败，忽略
                        }
                    }
                }

                var creator = User.Identity.GetLoginUserName();
                var result = await _carDataLibraryService.BatchSaveAddWithFilesAsync(
                    files, 
                    creator, 
                    carNumMapping,
                    contactNumberMapping,
                    carType,
                    customerUnit,
                    customerArchivesId,
                    customerArchiveFiles,
                    existingCustomerArchiveAttachments);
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
        /// 钉盘资料查询页面
        /// </summary>
        [IgnoreRightFilter]
        [Description("车辆资料库-钉盘资料查询页面")]
        public IActionResult DingpanQuery()
        {
            return View();
        }

        /// <summary>
        /// 查询钉盘资料
        /// </summary>
        [IgnoreRightFilter]
        [HttpGet]
        [Description("车辆资料库-查询钉盘资料")]
        public async Task<IActionResult> QueryDingpanFiles(string plateKey)
        {
            if (string.IsNullOrWhiteSpace(plateKey))
            {
                return Json(new { success = false, message = "车牌号不能为空" });
            }

            try
            {
                var trimmedKey = plateKey.Trim();
                var resp = await _workflowClient.GetPlateFilesAsync(trimmedKey);
                if (resp == null || resp.Result == null)
                {
                    return Json(new { success = false, message = "未获取到钉盘数据" });
                }

                var items = resp.Result.Items ?? new List<DingpanFileItem>();
                foreach (var item in items)
                {
                    item.IsImage = IsImageFile(item.FileName);
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        plateKey = resp.Result.PlateKey,
                        total = resp.Result.Total,
                        items
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "查询失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 批量下载钉盘资料为压缩包
        /// </summary>
        [IgnoreRightFilter]
        [HttpGet]
        [Description("车辆资料库-下载钉盘资料压缩包")]
        public async Task<IActionResult> DownloadDingpanZip(string plateKey)
        {
            if (string.IsNullOrWhiteSpace(plateKey))
            {
                return Json(new { success = false, message = "车牌号不能为空" });
            }

            try
            {
                var trimmedKey = plateKey.Trim();
                var resp = await _workflowClient.GetPlateFilesAsync(trimmedKey);
                var items = resp?.Result?.Items;
                if (items == null || items.Count == 0)
                {
                    return Json(new { success = false, message = "未查询到可下载的文件" });
                }

                using var memory = new MemoryStream();
                using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, true))
                {
                    var client = _httpClientFactory.CreateClient();
                    foreach (var item in items)
                    {
                        if (string.IsNullOrWhiteSpace(item.Url) || string.IsNullOrWhiteSpace(item.FileName))
                        {
                            continue;
                        }

                        var entry = archive.CreateEntry(item.FileName, CompressionLevel.Fastest);
                        await using var entryStream = entry.Open();

                        try
                        {
                            await using var remoteStream = await client.GetStreamAsync(item.Url);
                            await remoteStream.CopyToAsync(entryStream);
                        }
                        catch
                        {
                            // 下载失败则跳过当前文件，继续后续文件
                        }
                    }
                }

                memory.Position = 0;
                var zipName = $"{plateKey}.zip";
                return File(memory.ToArray(), "application/zip", zipName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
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

        private static bool IsImageFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".bmp" || ext == ".webp";
        }
    }
}
