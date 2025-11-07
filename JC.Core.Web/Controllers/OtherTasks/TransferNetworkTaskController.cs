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

        public TransferNetworkTaskController(ITransferNetworkTaskService transferNetworkTaskService, IMapper mapper, IUserService userService)
        {
            _transferNetworkTaskService = transferNetworkTaskService;
            _mapper = mapper;
            _userService = userService;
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
            var editRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Edit").Result;
            var processRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Process").Result;
            var backRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Back").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/TransferNetworkTask/Delete").Result;

            @ViewBag.EditRight = editRight;
            @ViewBag.AddRight = addRight;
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
                var files = Request.Form.Files;
                var creator = User.Identity.GetLoginUserName();
                var carDataLibraryAttachmentsJson = Request.Form["carDataLibraryAttachments"].FirstOrDefault();
                var result = await _transferNetworkTaskService.SaveAddWithFilesAsync(dto, files, creator, carDataLibraryAttachmentsJson);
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
                var files = Request.Form.Files;
                var existingAttachmentsJson = Request.Form["existingAttachments"].FirstOrDefault();
                var updater = User.Identity.GetLoginUserName();
                var result = await _transferNetworkTaskService.SaveEditWithFilesAsync(dto, files, existingAttachmentsJson, updater);
                return Json(result);
            }

            return Json(new StatusDto { Success = false, Message = "模型验证失败" });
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
        /// <param name="ids">转网任务ID列表，用逗号分隔</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("转网任务-批量下载文件")]
        public async Task<IActionResult> BatchDownloadFiles(string ids)
        {
            try
            {
                if (string.IsNullOrEmpty(ids))
                {
                    return Json(new { success = false, message = "请选择至少一个转网任务" });
                }

                var idList = ids.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (idList.Count == 0)
                {
                    return Json(new { success = false, message = "请选择至少一个转网任务" });
                }

                var (fileBytes, fileName) = await _transferNetworkTaskService.BatchDownloadFilesAsync(idList);
                return File(fileBytes, "application/zip", fileName);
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

