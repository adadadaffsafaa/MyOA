using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models;
using JC.Core.Models.OtherTasks;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Models.Enum;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.Customer;
using System.IO;

namespace JC.Core.Web.Controllers.OtherTasks
{
    /// <summary>
    /// 转网任务控制器
    /// </summary>
    [Authorize]
    [Description("转网任务控制器")]
    public class TransferNetworkTaskController : Controller
    {
        private readonly ITransferNetworkTaskService _transferNetworkTaskService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;

        public TransferNetworkTaskController(ITransferNetworkTaskService transferNetworkTaskService, IMapper mapper, IUserService userService, MySQLContext context)
        {
            _transferNetworkTaskService = transferNetworkTaskService;
            _mapper = mapper;
            _userService = userService;
            _context = context;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("转网任务-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Add").Result;
            var batchAddRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/BatchAdd").Result;
            var editRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Edit").Result;
            var processRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Process").Result;
            var backRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Back").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Delete").Result;

            @ViewBag.EditRight = editRight;
            @ViewBag.AddRight = addRight;
            @ViewBag.BatchAddRight = batchAddRight;
            @ViewBag.ProcessRight = processRight;
            @ViewBag.BackRight = backRight;
            @ViewBag.DeleteRight = deleteRight;

            return View();
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-分页查询")]
        public async Task<IActionResult> GetListWithPager(TransferNetworkTaskFilters filters)
        {
            try
            {
                InitFilters(filters);

                var result = await _transferNetworkTaskService.SearchAsync(filters);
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
        [Description("转网任务-新增页面")]
        public IActionResult Add()
        {
            var dto = new TransferNetworkTaskAddDto();
            return View(dto);
        }

        /// <summary>
        /// 批量下单页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量下单页面")]
        public IActionResult BatchAdd()
        {
            return View();
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        [Description("转网任务-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _transferNetworkTaskService.FindAsync(id);
            if (dto == null)
            {
                return NotFound("转网任务不存在");
            }

            var updateDto = new TransferNetworkTaskUpdateDto
            {
                Id = dto.Id,
                CarNum = dto.CarNum,
                Remarks = dto.Remarks,
                ProcessState = dto.ProcessState,
                BackRemarks = dto.BackRemarks,
                BackType = dto.BackType,
                ProcessHistory = dto.ProcessHistory
            };

            return View(updateDto);
        }

        /// <summary>
        /// 查看详情页面
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-查看详情页面")]
        public async Task<IActionResult> SelectDetail(string id)
        {
            var dto = await _transferNetworkTaskService.FindAsync(id);
            if (dto == null)
            {
                return NotFound("转网任务不存在");
            }

            return View(dto);
        }

        /// <summary>
        /// 保存新增
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-保存新增")]
        public async Task<IActionResult> SaveAdd(TransferNetworkTaskAddDto dto)
        {
            if (ModelState.IsValid)
            {
                // 客户公共附件相关（参照车辆资料库 SaveAdd）
                var carType = Request.Form.ContainsKey("CarType") ? Request.Form["CarType"].ToString() : "个人车";
                var customerUnit = Request.Form.ContainsKey("CustomerUnit") ? Request.Form["CustomerUnit"].ToString() : "";
                var customerArchivesId = Request.Form.ContainsKey("CustomerArchivesId") ? Request.Form["CustomerArchivesId"].ToString() : "";
                var customerArchiveFiles = Request.Form.Files.Where(f => f.Name == "customerArchiveFiles").ToList();
                var existingCustomerArchiveAttachmentsJson = Request.Form["existingCustomerArchiveAttachments"].FirstOrDefault();
                
                // 排除客户公共附件，只保留真正的附件文件
                var files = Request.Form.Files.Where(f => f.Name == "files").ToList();
                
                var creator = User.Identity.GetLoginUserName();
                var carDataLibraryAttachmentsJson = Request.Form["carDataLibraryAttachments"].FirstOrDefault();
                var result = await _transferNetworkTaskService.SaveAddWithFilesAsync(dto, files, creator, carDataLibraryAttachmentsJson, carType, customerUnit, customerArchivesId, customerArchiveFiles, existingCustomerArchiveAttachmentsJson);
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
        [Description("转网任务-保存编辑")]
        public async Task<IActionResult> SaveEdit(TransferNetworkTaskUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                // 客户公共附件相关（参照车辆资料库 SaveAdd）
                var carType = Request.Form.ContainsKey("CarType") ? Request.Form["CarType"].ToString() : "个人车";
                var customerUnit = Request.Form.ContainsKey("CustomerUnit") ? Request.Form["CustomerUnit"].ToString() : "";
                var customerArchivesId = Request.Form.ContainsKey("CustomerArchivesId") ? Request.Form["CustomerArchivesId"].ToString() : "";
                var customerArchiveFiles = Request.Form.Files.Where(f => f.Name == "customerArchiveFiles").ToList();
                var existingCustomerArchiveAttachmentsJson = Request.Form["existingCustomerArchiveAttachments"].FirstOrDefault();
                
                // 排除客户公共附件，只保留真正的附件文件
                var files = Request.Form.Files.Where(f => f.Name == "files").ToList();
                
                var existingAttachmentsJson = Request.Form["existingAttachments"].FirstOrDefault();
                var updater = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.SaveEditWithFilesAsync(dto, files, existingAttachmentsJson, updater, carType, customerUnit, customerArchivesId, customerArchiveFiles, existingCustomerArchiveAttachmentsJson);
                return Json(result);
            }

            return Json(new StatusDto { Success = false, Message = "模型验证失败" });
        }

        /// <summary>
        /// 根据车牌号获取车辆基础信息（车类型、客户名称、联系方式、客户档案及其公共附件）
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-获取车辆基础信息")]
        public async Task<IActionResult> GetCarInfo(string carNum)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carNum))
                {
                    return Json(new { success = false, message = "车牌号不能为空" });
                }

                // 清理车牌号
                carNum = CleanCarNumForController(carNum);

                // 读取车辆资料
                var car = await _context.CarDataLibrary
                    .Where(x => !x.IsDeleted && x.CarNum == carNum)
                    .FirstOrDefaultAsync();

                if (car == null)
                {
                    return Json(new { success = true, data = new { carType = "个人车" } });
                }

                string customerArchivesId = null;
                List<AttachmentDto> customerArchiveAttachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(car.CustomerUnit) && car.CarType == "行业车")
                {
                    var archive = await _context.CustomerArchives
                        .Where(x => !x.IsDeleted && x.CustomerUnit == car.CustomerUnit)
                        .FirstOrDefaultAsync();
                    if (archive != null)
                    {
                        customerArchivesId = archive.Id;
                        if (!string.IsNullOrEmpty(archive.Enclosure))
                        {
                            try
                            {
                                customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(archive.Enclosure) ?? new List<AttachmentDto>();
                            }
                            catch
                            {
                                customerArchiveAttachments = new List<AttachmentDto>();
                            }
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        carType = string.IsNullOrEmpty(car.CarType) ? "个人车" : car.CarType,
                        customerUnit = car.CustomerUnit,
                        contactNumber = car.ContactNumber,
                        customerArchivesId = customerArchivesId,
                        customerArchiveAttachments = customerArchiveAttachments
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 清理车牌号（与服务端逻辑保持一致的轻量版本）
        /// </summary>
        private static string CleanCarNumForController(string carNum)
        {
            if (string.IsNullOrEmpty(carNum)) return carNum;
            var cleaned = carNum.Replace(" ", "").Replace("\t", "");
            var invalidChars = new[] { "<", ">", ":", "\"", "/", "\\", "|", "?", "*" };
            foreach (var ch in invalidChars)
            {
                cleaned = cleaned.Replace(ch, "");
            }
            return cleaned;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-删除")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var updater = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.DeleteAsync(id, updater);
                if (result)
                {
                    return Json(new StatusDto { Success = true, Message = "删除成功" });
                }
                return Json(new StatusDto { Success = false, Message = "删除失败" });
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 处理任务页面
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        [Description("转网任务-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _transferNetworkTaskService.GetProcessDtoAsync(id);
            if (dto == null)
            {
                return NotFound("转网任务不存在");
            }
            return View(dto);
        }

        /// <summary>
        /// 保存处理结果
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="submitStatus">提交状态</param>
        /// <param name="dataIntegrity">资料完整性</param>
        /// <param name="resultStatus">结果状态</param>
        /// <param name="processRemarks">处理备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-保存处理结果")]
        public async Task<IActionResult> SaveProcess(string id, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks)
        {
            try
            {
                var processor = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.SaveProcessAsync(id, submitStatus, dataIntegrity, resultStatus, processRemarks, processor);
                if (result)
                {
                    return Json(new StatusDto { Success = true, Message = "提交成功" });
                }
                return Json(new StatusDto { Success = false, Message = "提交失败" });
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 批量处理页面
        /// </summary>
        /// <returns></returns>
        [Description("转网任务-批量处理页面")]
        [IgnoreRightFilter]
        public IActionResult BatchProcess(string ids)
        {
            TransferNetworkTaskDto dto = new()
            {
                Ids = ids
            };
            return View(dto);
        }

        /// <summary>
        /// 批量保存处理结果
        /// </summary>
        /// <param name="ids">任务ID列表（逗号分隔）</param>
        /// <param name="submitStatus">提交状态</param>
        /// <param name="dataIntegrity">资料完整性</param>
        /// <param name="resultStatus">结果状态</param>
        /// <param name="processRemarks">处理备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量保存处理结果")]
        public async Task<IActionResult> BatchSaveProcess(string ids, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks)
        {
            try
            {
                if (string.IsNullOrEmpty(ids))
                {
                    return Json(new StatusDto { Success = false, Message = "请选择至少一个转网任务" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var processor = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.BatchSaveProcessAsync(idList, submitStatus, dataIntegrity, resultStatus, processRemarks, processor);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 退回任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="backType">退回类型</param>
        /// <param name="backRemarks">退回原因</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-退回")]
        public async Task<IActionResult> Back(string id, string backType, string backRemarks)
        {
            try
            {
                var processName = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.BackAsync(id, processName, backType, backRemarks);
                if (result)
                {
                    return Json(new StatusDto { Success = true, Message = "退回成功" });
                }
                return Json(new StatusDto { Success = false, Message = "退回失败" });
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 获取车牌号（从CarDataLibrary）
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-获取车牌号")]
        public async Task<IActionResult> GetCarNumList(TransferNetworkTaskFilters filters, string CarName)
        {
            filters.page = 1;
            filters.rows = 50;
            var result = await _transferNetworkTaskService.GetCarNumListAsync(CarName, filters.page, filters.rows);
            return Json(new { value = result });
        }

        /// <summary>
        /// 根据车类型和客户名称获取车辆列表（用于批量下单）
        /// </summary>
        /// <param name="search">搜索关键字</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="page">页码</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-根据条件获取车辆列表")]
        public async Task<IActionResult> GetCarNumsByFilter(string search, string carType, string customerUnit, int page = 1)
        {
            try
            {
                var result = await _transferNetworkTaskService.GetCarNumsByFilterAsync(search, carType, customerUnit, page, 20);
                return Json(new { value = result.Items, total = result.TotalCount });
            }
            catch (Exception ex)
            {
                return Json(new { value = new List<object>(), total = 0 });
            }
        }

        /// <summary>
        /// 验证车牌号是否符合处理条件
        /// </summary>
        /// <param name="ids">id集合</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-验证车牌号是否符合处理条件")]
        public async Task<IActionResult> ValidateBatchProcessCarNum(string ids)
        {
            try
            {
                if (string.IsNullOrEmpty(ids))
                {
                    return Json(new StatusDto { Success = false, Message = "请选择至少一个转网任务" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

                var result = await _transferNetworkTaskService.ValidateBatchProcessCarNum(idList);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"验证失败: {ex.Message}" });
            }
        }

        /// <summary>
        /// 验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-验证车牌号")]
        public async Task<IActionResult> ValidateCarNum(string carNum, string carType, string customerUnit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carNum))
                {
                    return Json(new { success = false, message = "车牌号不能为空" });
                }

                var result = await _transferNetworkTaskService.ValidateCarNumAsync(carNum, carType, customerUnit);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"验证失败: {ex.Message}" });
            }
        }

        /// <summary>
        /// 批量验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNumsJson">车牌号列表JSON</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量验证车牌号")]
        [HttpPost]
        public async Task<IActionResult> BatchValidateCarNums(string carNumsJson, string carType, string customerUnit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carNumsJson))
                {
                    return Json(new { success = false, message = "车牌号列表不能为空" });
                }

                List<string> carNums;
                try
                {
                    carNums = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(carNumsJson);
                }
                catch
                {
                    return Json(new { success = false, message = "车牌号列表格式错误" });
                }

                if (carNums == null || carNums.Count == 0)
                {
                    return Json(new { success = false, message = "车牌号列表不能为空" });
                }

                var result = await _transferNetworkTaskService.BatchValidateCarNumsAsync(carNums, carType, customerUnit);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"批量验证失败: {ex.Message}" });
            }
        }

        /// <summary>
        /// 批量保存新增
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量保存新增")]
        public async Task<IActionResult> BatchSaveAdd()
        {
            try
            {
                var carType = Request.Form.ContainsKey("CarType") ? Request.Form["CarType"].ToString() : "个人车";
                var customerUnit = Request.Form.ContainsKey("CustomerUnit") ? Request.Form["CustomerUnit"].ToString() : "";
                var contactNumber = Request.Form.ContainsKey("ContactNumber") ? Request.Form["ContactNumber"].ToString() : "";
                var remarks = Request.Form.ContainsKey("Remarks") ? Request.Form["Remarks"].ToString() : "";
                var customerArchivesId = Request.Form.ContainsKey("CustomerArchivesId") ? Request.Form["CustomerArchivesId"].ToString() : "";
                var carNumsJson = Request.Form["CarNums"].FirstOrDefault();

                // 客户公共附件相关
                var customerArchiveFiles = Request.Form.Files.Where(f => f.Name == "customerArchiveFiles").ToList();
                var existingCustomerArchiveAttachmentsJson = Request.Form["existingCustomerArchiveAttachments"].FirstOrDefault();

                if (string.IsNullOrEmpty(carNumsJson))
                {
                    return Json(new StatusDto { Success = false, Message = "请至少选择一辆车" });
                }

                List<string> carNums;
                try
                {
                    carNums = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(carNumsJson);
                }
                catch
                {
                    return Json(new StatusDto { Success = false, Message = "车辆列表格式错误" });
                }

                if (carNums == null || carNums.Count == 0)
                {
                    return Json(new StatusDto { Success = false, Message = "请至少选择一辆车" });
                }

                var creator = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.BatchSaveAddAsync(carNums, carType, customerUnit, contactNumber, remarks, customerArchivesId, customerArchiveFiles, existingCustomerArchiveAttachmentsJson, creator);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new StatusDto { Success = false, Message = $"批量下单失败: {ex.Message}" });
            }
        }

        /// <summary>
        /// 根据车牌号获取CarDataLibrary的附件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-获取车辆资料库附件")]
        public async Task<IActionResult> GetCarDataLibraryAttachments(string carNum)
        {
            try
            {
                var attachments = await _transferNetworkTaskService.GetCarDataLibraryAttachmentsAsync(carNum);
                return Json(new { success = true, data = attachments });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// 下载全部文件（压缩包）
        /// </summary>
        /// <param name="id">转网任务ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-下载全部文件")]
        public async Task<IActionResult> DownloadAllFiles(string id)
        {
            try
            {
                var (fileBytes, fileName) = await _transferNetworkTaskService.DownloadAllFilesAsync(id);
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 批量下载多个任务的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">转网任务ID列表，用逗号分隔（支持GET和POST）</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量下载文件")]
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
                    return Json(new { success = false, message = "请选择至少一个转网任务" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (idList.Count == 0)
                {
                    return Json(new { success = false, message = "请选择至少一个转网任务" });
                }

                // 对于大文件，使用流式下载
                var (tempFilePath, fileName) = await _transferNetworkTaskService.BatchDownloadFilesAsStreamAsync(idList);
                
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
        /// 初始化查询参数类
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private static void InitFilters(TransferNetworkTaskFilters filters)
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

