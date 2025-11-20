using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 维修证明控制器
    /// </summary>
    [Authorize]
    [Description("维修证明控制器")]
    public class MaintainProveController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMaintainProveService _maintainProveService;
        private readonly IRoleService _roleService;

        public MaintainProveController(IUserService userService, IMaintainProveService maintainProveService, IRoleService roleService)
        {
            _userService = userService;
            _maintainProveService = maintainProveService;
            _roleService = roleService;
        }

        /// <summary>
        /// 维修证明-列表页
        /// </summary>
        [Description("维修证明-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/MaintainProve/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/MaintainProve/Edit").Result;
            var auditRight = _userService.HasRightAsync(userid, "/MaintainProve/Audit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/MaintainProve/Delete").Result;
            var invalidatedRight = _userService.HasRightAsync(userid, "/MaintainProve/Invalidated").Result;
            var printedRight = _userService.HasRightAsync(userid, "/MaintainProve/Printed").Result;
            
            ViewBag.AddRight = addRight;
            ViewBag.EditRight = editRight;
            ViewBag.AuditRight = auditRight;
            ViewBag.DeleteRight = deleteRight;
            ViewBag.InvalidatedRight = invalidatedRight;
            ViewBag.PrintedRight = printedRight;
            
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        [IgnoreRightFilter]
        [Description("维修证明-搜索页面")]
        public async Task<IActionResult> GetListWithPager(MaintainProveFiters filters)
        {
            var result = await _maintainProveService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 添加页面
        /// </summary>
        [Description("维修证明-添加页面")]
        public IActionResult Add()
        {
            MaintainProveDto dto = new()
            {
                WorkManDriverTel = "0898-66669549",
                HandleDate = DateTime.Now,
                ElectronicSealUse = "使用"
            };
            return View(dto);
        }

        /// <summary>
        /// 添加操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("添加操作")]
        public async Task<IActionResult> AddDate(MaintainProveDto dto)
        {
            dto.Creator = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.AddDateAsync(dto).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查看详情页面
        /// </summary>
        [IgnoreRightFilter]
        [Description("维修证明-查看详情页面")]
        public async Task<IActionResult> SelectDetail(string id)
        {
            var result = await _maintainProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        [IgnoreRightFilter]
        [Description("维修证明-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _maintainProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("编辑操作")]
        public async Task<IActionResult> EditDate(MaintainProveDto dto)
        {
            dto.Updater = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.EditDateAsync(dto).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("删除操作")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.DeleteAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 保存打印信息
        /// </summary>
        [IgnoreRightFilter]
        [Description("保存打印信息")]
        public async Task<IActionResult> SavePrintFiles(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.SavePrintFilesAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 作废操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("作废操作")]
        public async Task<IActionResult> Invalidated(string id, string invalidatedRemarks)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.InvalidatedAsync(id, invalidatedRemarks, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 审核操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("审核操作")]
        public async Task<IActionResult> Audit(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.AuditAsync(id, userName).ConfigureAwait(false);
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
            var result = await _maintainProveService.CancelAuditAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 退回操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("退回操作")]
        public async Task<IActionResult> ReturnProve(string id, string auditRemarks)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintainProveService.ReturnProveAsync(id, auditRemarks, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取维护车辆
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMaintainCarNum(MaintainProveFiters filters, string CarName)
        {
            filters.page = 1;
            filters.rows = 50;
            filters.CarNum = CarName;
            var result = await _maintainProveService.GetMaintainCarNumAsync(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 获取维护车辆数据
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetMaintainCarNumDate(string id)
        {
            var result = await _maintainProveService.GetMaintainCarNumDateAsync(id);
            return Json(result);
        }

        /// <summary>
        /// 下载证明页面
        /// </summary>
        [IgnoreRightFilter]
        [Description("维修证明-下载证明页面")]
        public async Task<IActionResult> DownloadProve(string id)
        {
            var result = await _maintainProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 下载选中的文件
        /// </summary>
        [IgnoreRightFilter]
        [Description("维修证明-下载选中文件")]
        public async Task<IActionResult> DownloadSelectedFiles(string id, string fileFields)
        {
            try
            {
                var (fileBytes, fileName) = await _maintainProveService.DownloadSelectedFilesAsync(id, fileFields);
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
        [IgnoreRightFilter]
        [Description("维修证明-打印证明页面")]
        public async Task<IActionResult> PrintedProve(string id)
        {
            var result = await _maintainProveService.GetDataByIdAsync(id).ConfigureAwait(false);
            return View(result);
        }
    }
}

