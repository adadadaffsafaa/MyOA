using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 退网证明控制器
    /// </summary>
    [Authorize]
    [Description("退网证明控制器")]
    public class ExitWebProveController : Controller
    {
        private readonly IUserService _userService;
        private readonly IExitWebProveService _exitWebProveService;
        private readonly IRoleService _roleService;

        public ExitWebProveController(IUserService userService, IExitWebProveService exitWebProveService, IRoleService roleService)
        {
            _userService = userService;
            _exitWebProveService = exitWebProveService;
            _roleService = roleService;
        }

        /// <summary>
        /// 退网证明-列表页
        /// </summary>
        /// <returns></returns>
        [Description("退网证明-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/ExitWebProve/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/ExitWebProve/Edit").Result;
            var auditRight = _userService.HasRightAsync(userid, "/ExitWebProve/Audit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/ExitWebProve/Delete").Result;
            var invalidatedRight = _userService.HasRightAsync(userid, "/ExitWebProve/Invalidated").Result;
            var printedRight = _userService.HasRightAsync(userid, "/ExitWebProve/Printed").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.AuditRight = auditRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.InvalidatedRight = invalidatedRight;
            @ViewBag.PrintedRight = printedRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-搜索页面")]
        public async Task<IActionResult> GetListWithPager(ExitWebProveFiters filters)
        {
            InitFilters(filters);

            var result = await _exitWebProveService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 下单页面
        /// <returns></returns>
        [Description("退网证明-下单页面")]
        public IActionResult Add()
        {
            ExitWebProveDto dto = new()
            {
                FillingName = User.Identity.GetLoginUserName(),
                ElectronicSealUse = "使用"
            };
            return View(dto);
        }

        /// <summary>
        /// 下单操作
        /// </summary>
        /// <param name="dto">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("下单操作")]
        public async Task<IActionResult> AddDate(ExitWebProveDto dto)
        {
            dto.Creator = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.AddDateAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看详情页面
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-查看详情页面")]
        public async Task<IActionResult> SelectDetail(string id)
        {
            var result = await _exitWebProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }


        /// <summary>
        /// 编辑页面
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _exitWebProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="dto">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("下单操作")]
        public async Task<IActionResult> EditDate(ExitWebProveDto dto)
        {
            dto.Updater = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.EditDateAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("删除操作")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.DeleteAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 保存打印信息
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("保存打印信息")]
        public async Task<IActionResult> SavePrintFiles(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.SavePrintFilesAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 作废操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="invalidatedRemarks">作废备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("作废操作")]
        public async Task<IActionResult> Invalidated(string id, string invalidatedRemarks)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.InvalidatedAsync(id, invalidatedRemarks, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("审核操作")]
        public async Task<IActionResult> Audit(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.AuditAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 取消审核操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("取消审核操作")]
        public async Task<IActionResult> CancelAudit(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _exitWebProveService.CancelAuditAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 退回操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="auditRemarks">审核备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退回操作")]
        public async Task<IActionResult> ReturnProve(string id, string auditRemarks)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebProveService.ReturnProveAsync(id, auditRemarks, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取退网车辆
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetExitWebCarNum(ExitWebProveFiters filters, string CarName)
        {
            filters.page = 1;
            filters.rows = 50;
            filters.CarNum = CarName;
            var result = await _exitWebProveService.GetExitWebCarNumAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取退网车辆数据
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetExitWebCarNumDate(string id)
        {
            var result = await _exitWebProveService.GetExitWebCarNumDateAsync(id);
            return Json(result);
        }

        /// <summary>
        /// 下载证明页面
        /// </summary>
        /// <param name="id">证明ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-下载证明页面")]
        public async Task<IActionResult> DownloadProve(string id)
        {
            var result = await _exitWebProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 下载选中的文件
        /// </summary>
        /// <param name="id">证明ID</param>
        /// <param name="fileFields">选中的文件字段，逗号分隔</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-下载选中文件")]
        public async Task<IActionResult> DownloadSelectedFiles(string id, string fileFields)
        {
            try
            {
                var (fileBytes, fileName) = await _exitWebProveService.DownloadSelectedFilesAsync(id, fileFields);
                return File(fileBytes, "application/zip", fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "下载失败: " + ex.Message });
            }
        }

        /// <summary>
        /// 打印证明页面
        /// </summary>
        /// <param name="id">证明ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网证明-打印证明页面")]
        public async Task<IActionResult> PrintedProve(string id)
        {
            var result = await _exitWebProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 初始化查询参数类
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private static void InitFilters(ExitWebProveFiters filters)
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
