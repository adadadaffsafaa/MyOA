using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 客户档案控制器
    /// </summary>
    [Authorize]
    [Description("客户档案控制器")]
    public class CustomerArchivesController : Controller
    {
        private readonly ICustomerArchivesService _customerarchivesService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly ICustomerArcovenantService _customerArcovenantService;

        public CustomerArchivesController(ICustomerArchivesService customerArchivesService, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, ICustomerArcovenantService customerArcovenantService)
        {
            _customerarchivesService = customerArchivesService;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
            _customerArcovenantService = customerArcovenantService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/CustomerArchives/Add").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/CustomerArchives/Delete").Result;
            var editRight = _userService.HasRightAsync(userid, "/CustomerArchives/Edit").Result;
            var partFieldEditRight = _userService.HasRightAsync(userid, "/CustomerArchives/PartFieldEdit").Result;
            var selectRight = _userService.HasRightAsync(userid, "/CustomerArchives/Select").Result;
            var batchEditRight = _userService.HasRightAsync(userid, "/CustomerArchives/BatchEdit").Result;
            var exportRight = _userService.HasRightAsync(userid, "/CustomerArchives/Export").Result;

            @ViewBag.EditRight = editRight;
            @ViewBag.PartFieldEditRight = partFieldEditRight;
            @ViewBag.AddRight = addRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchEditRight = batchEditRight;
            @ViewBag.ExportRight = exportRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-搜索页面")]
        public async Task<IActionResult> GetListWithPager(CustomerArchivesFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _customerarchivesService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-批量查询")]
        public IActionResult BatchQuery()
        {
            CustomerArchivesDto dto = new();
            dto.Field = "客户名称";
            dto.Separator = ",";

            return View(dto);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-导出")]
        public async Task<IActionResult> Export(CustomerArchivesFilters filters)
        {

            var result = await _customerarchivesService.ExportAsync(filters).ConfigureAwait(false);

            if (result.Contains("导出成功"))
            {
                var usl = result.Replace("导出成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("数据档案-添加")]
        public IActionResult Add()
        {
            return View(new CustomerArchivesAddDto());
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("客户档案控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var userId = User.Identity.GetLoginUserId();

            var dto = await _customerarchivesService.FindAsync(id,userId).ConfigureAwait(false);
            if (null != dto)
            {
                dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
                dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
                dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            }
            return View(dto);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [RequestSizeLimit(104857600)]
        [Description("客户档案--添加保存")]
        public async Task<IActionResult> Add(CustomerArchivesAddDto dto)
        {
            dto.Creator = User.Identity.GetLoginUserName();
            if (ModelState.IsValid)
            {
                var files = Request.Form.Files;
                var result = await _customerarchivesService.AddWithFilesAsync(dto, files).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("客户档案控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _customerarchivesService.DeleteAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var userId = User.Identity.GetLoginUserId();
            var entity = await _customerarchivesService.FindAsync(id,userId).ConfigureAwait(false);
            var dto = _mapper.Map<CustomerArchivesDto, CustomerArchivesUpdateDto>(entity);
            dto.FirstSignerExt = dto.FirstSigner;
            dto.BelongingBusinessExt = dto.BelongingBusiness;
            dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
            dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
            dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            return View(dto);
        }

        /// <summary>
        /// 部分字段编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> PartFieldEdit(string id)
        {
            var userId = User.Identity.GetLoginUserId();
            var entity = await _customerarchivesService.FindAsync(id, userId).ConfigureAwait(false);
            var dto = _mapper.Map<CustomerArchivesDto, CustomerArchivesUpdateDto>(entity);
            dto.FirstSignerExt = dto.FirstSigner;
            dto.BelongingBusinessExt = dto.BelongingBusiness;
            dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
            dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
            dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            return View(dto);
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult BatchEdit()
        {
            return View(new CustomerArchivesUpdateDto());
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案-编辑保存")]
        public async Task<IActionResult> Edit(CustomerArchivesUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.BelongingBusiness = dto.BelongingBusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.FirstSigningTime = dto.FirstSigningTime == null ? (string.IsNullOrWhiteSpace(dto.FirstSigningTimeStr) ? null : Convert.ToDateTime(dto.FirstSigningTimeStr)) : dto.FirstSigningTime;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _customerarchivesService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 部分字段编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案-部分字段编辑保存")]
        public async Task<IActionResult> PartFieldEdit(CustomerArchivesUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _customerarchivesService.PartFieldEditAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("客户档案-批量编辑保存")]
        public async Task<IActionResult> BatchEditData(CustomerArchivesUpdateDto dto)
        {
            dto.IdArray = JsonConvert.DeserializeObject<List<string>>(dto.IdArrayStr);
            dto.Updater = User.Identity.Name;

            var result = await _customerarchivesService.BatchEditDataAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 客户单位查重
        /// </summary>
        /// <param name="CustomerUnit">公司名称</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyCustomerUnit(string CustomerUnit)
        {
            var isExists = await _customerarchivesService.VerifyCustomerUnitAsync(CustomerUnit.Replace(" ", "")).ConfigureAwait(false);
            return isExists ? Json("该客户全称已存在") : Json(data: true);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(CustomerArchivesFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;
        }

        /// <summary>
        /// 查看客户档案页面
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="isSelectExpirat">是否查询欠款</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectCustomerArchivesDetailPage(string customerUnit)
        {
            CustomerArchivesDto customerArchivesDto = new();
            customerArchivesDto.CustomerUnit = customerUnit;

            return View(customerArchivesDto);
        }

        /// <summary>
        /// 查看基础资料页面
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="isSelectExpirat">是否查询欠款</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectBasicInformationPage(string customerUnit, bool isSelectExpirat)
        {
            CustomerArchivesDto customerArchivesDto = new();
            customerArchivesDto.CustomerUnit = customerUnit;
            customerArchivesDto.IsSelectExpirat = isSelectExpirat;

            return View(customerArchivesDto);
        }

        /// <summary>
        /// 查看安装费欠款页面
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectInstallExpirationCarDetailPage(string customerUnit)
        {
            CustomerArchivesDto customerArchivesDto = new();
            customerArchivesDto.CustomerUnit = customerUnit;

            return View(customerArchivesDto);
        }

        /// <summary>
        /// 查询基础资料列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectBasicInformationList(BasicInformationFilters filters)
        {
            var result = await _customerarchivesService.SelectBasicInformationList(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出基础资料excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ImportBasicInformationExcel(BasicInformationFilters filters)
        {
            var result = await _customerarchivesService.ImportBasicInformationExcel(filters);
            if (result.Contains("导出成功"))
            {
                var usl = result.Replace("导出成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }

        }

        /// <summary>
        /// 查询新装未回款列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectInstallExpirationCarDetailList(InstallAccountFilters filters)
        {
            var result = await _customerarchivesService.SelectInstallExpirationCarDetailList(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出新装未回款车辆明细excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ImportInstallExpirationCarDetailExcel(InstallAccountFilters filters)
        {
            var result = await _customerarchivesService.ImportExcelInstallExpirationCarDetail(filters);
            if (result.Contains("导出成功"))
            {
                var usl = result.Replace("导出成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }

        }

        /// <summary>
        /// 查看合同列表页面
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-查看合同列表")]
        public async Task<IActionResult> ViewContracts(string customerArchivesId)
        {
            // 获取客户档案信息
            var customerArchives = await _customerarchivesService.FindAsync(customerArchivesId, User.Identity.GetLoginUserId());
            if (customerArchives == null)
            {
                return NotFound("客户档案不存在");
            }

            var dto = new CustomerArchivesDto
            {
                Id = customerArchivesId,
                CustomerUnit = customerArchives.CustomerUnit,
                Creator = User.Identity.GetLoginUserName()
            };

            return View(dto);
        }

        /// <summary>
        /// 获取合同列表数据
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-获取合同列表数据")]
        public async Task<IActionResult> GetContractList(CustomerArcovenantFilters filters)
        {
            var result = await _customerArcovenantService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 附件管理页面
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-附件管理页面")]
        public async Task<IActionResult> AttachmentPage(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound("客户档案ID不能为空");
            }

            var userId = User.Identity.GetLoginUserId();
            var dto = await _customerarchivesService.FindAsync(id, userId).ConfigureAwait(false);
            if (dto == null)
            {
                return NotFound("客户档案不存在");
            }

            ViewBag.CustomerArchivesId = id;
            ViewBag.ExistingAttachments = dto.Enclosure ?? "[]";

            return View();
        }

        /// <summary>
        /// 保存附件
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [RequestSizeLimit(104857600)]
        [Description("客户档案-保存附件")]
        public async Task<IActionResult> SaveAttachments(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "客户档案ID不能为空" });
            }

            try
            {
                var files = Request.Form.Files;
                var existingAttachmentsJson = Request.Form["existingAttachments"].FirstOrDefault();
                var result = await _customerarchivesService.SaveAttachmentsAsync(id, files, existingAttachmentsJson).ConfigureAwait(false);
                return Json(new { success = result, message = result ? "保存成功" : "保存失败" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "保存失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 下载所有附件（压缩包）
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-下载所有附件")]
        public async Task<IActionResult> DownloadAllFiles(string id)
        {
            try
            {
                var (fileBytes, fileName) = await _customerarchivesService.DownloadAllFilesAsync(id).ConfigureAwait(false);
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 下载合同（单个文件直下，多个文件打包为zip）
        /// </summary>
        /// <param name="id">合同ID</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        [Description("客户档案-下载合同")]
        public async Task<IActionResult> DownloadContract(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound("参数无效");
            }

            var contract = await _customerArcovenantService.FindAsync(id).ConfigureAwait(false);
            if (contract == null)
            {
                return NotFound("合同不存在");
            }

            var attachments = contract.Attachments ?? new List<AttachmentDto>();
            if (attachments.Count == 0)
            {
                return NotFound("未找到合同附件");
            }

            // 单文件：直接返回
            if (attachments.Count == 1)
            {
                var att = attachments[0];
                var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", att.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (!System.IO.File.Exists(physicalPath))
                {
                    return NotFound("附件文件不存在");
                }

                var contentType = GetContentTypeByExtension(att.FileType);
                var downloadName = string.IsNullOrWhiteSpace(att.FileName) ? (contract.CovenantName + att.FileType) : att.FileName;
                var fileBytes = await System.IO.File.ReadAllBytesAsync(physicalPath).ConfigureAwait(false);
                return File(fileBytes, contentType, downloadName);
            }

            // 多文件：打包Zip返回
            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var att in attachments)
                    {
                        var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", att.FilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (!System.IO.File.Exists(physicalPath))
                        {
                            continue;
                        }
                        var entryName = string.IsNullOrWhiteSpace(att.FileName) ? (Guid.NewGuid().ToString("N") + att.FileType) : att.FileName;
                        var entry = archive.CreateEntry(entryName, CompressionLevel.Fastest);
                        using var entryStream = entry.Open();
                        using var fileStream = System.IO.File.OpenRead(physicalPath);
                        await fileStream.CopyToAsync(entryStream).ConfigureAwait(false);
                    }
                }

                memoryStream.Position = 0;
                var zipName = $"{contract.CovenantName ?? "合同附件"}.zip";
                return File(memoryStream.ToArray(), "application/zip", zipName);
            }
        }

        private static string GetContentTypeByExtension(string extension)
        {
            switch ((extension ?? string.Empty).ToLowerInvariant())
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                default: return "application/octet-stream";
            }
        }

        /// <summary>
        /// 上传合同页面
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-上传合同页面")]
        public async Task<IActionResult> UploadContract(string customerArchivesId)
        {
            // 获取客户档案信息
            var customerArchives = await _customerarchivesService.FindAsync(customerArchivesId, User.Identity.GetLoginUserId());
            if (customerArchives == null)
            {
                return NotFound("客户档案不存在");
            }

            var dto = new CustomerArcovenantAddDto
            {
                CustomerArchivesId = customerArchivesId,
                CustomerUnit = customerArchives.CustomerUnit
            };

            return View(dto);
        }

        /// <summary>
        /// 保存合同
        /// </summary>
        /// <param name="dto">合同信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-保存合同")]
        public async Task<IActionResult> SaveContract(CustomerArcovenantAddDto dto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    dto.Creator = User.Identity.GetLoginUserName();

                    // 处理上传的文件
                    var files = Request.Form.Files;
                    if (files != null && files.Count > 0)
                    {
                        var attachments = new List<AttachmentDto>();
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "Contracts");
                        
                        // 确保上传目录存在
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }
                        
                        foreach (var file in files)
                        {
                            // 验证文件类型
                            var allowedExtensions = new List<string> {
                                ".pdf", ".doc", ".docx",
                                ".jpg", ".jpeg", ".png", ".gif", ".bmp",
                                ".xlsx", ".xls"
                            };
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                            
                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                return Json(new { success = false, message = "只支持PDF、Word文档格式" });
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
                                FilePath = $"/UploadFile/Contracts/{fileName}",
                                FileSize = file.Length,
                                FileType = fileExtension,
                                UploadTime = DateTime.Now
                            });
                        }
                        
                        dto.Attachments = attachments;
                    }
                    
                    var result = await _customerArcovenantService.AddAsync(dto);
                    if (!string.IsNullOrEmpty(result))
                    {
                        return Json(new { success = true, message = "合同保存成功" });
                    }
                }
                
                return Json(new { success = false, message = "合同保存失败" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"保存失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除合同
        /// </summary>
        /// <param name="ids">合同ID列表</param>
        /// <returns></returns>
        [Description("客户档案-删除合同")]
        public async Task<IActionResult> DeleteContract([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _customerArcovenantService.DeleteAsync(ids, User.Identity.Name);
            }
            return Json(result);
        }
    }
}