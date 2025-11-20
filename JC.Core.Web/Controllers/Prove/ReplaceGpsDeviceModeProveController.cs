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
	/// 更换卫星定位装置模式证明控制器
	/// </summary>
	[Authorize]
	[Description("更换卫星定位装置模式证明控制器")]
	public class ReplaceGpsDeviceModeProveController : Controller
	{
		private readonly IUserService _userService;
		private readonly IReplaceGpsDeviceModeProveService _service;
		private readonly IRoleService _roleService;

		public ReplaceGpsDeviceModeProveController(IUserService userService, IReplaceGpsDeviceModeProveService service, IRoleService roleService)
		{
			_userService = userService;
			_service = service;
			_roleService = roleService;
		}

		[Description("更换证明-列表页")]
		public IActionResult Index()
		{
			var userid = User.Identity.GetLoginUserId();
			ViewBag.AddRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Add").Result;
			ViewBag.EditRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Edit").Result;
			ViewBag.AuditRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Audit").Result;
			ViewBag.DeleteRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Delete").Result;
			ViewBag.InvalidatedRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Invalidated").Result;
			ViewBag.PrintedRight = _userService.HasRightAsync(userid, "/ReplaceGpsDeviceModeProve/Printed").Result;
			return View();
		}

		[IgnoreRightFilter]
		[Description("更换证明-搜索页面")]
		public async Task<IActionResult> GetListWithPager(ReplaceGpsDeviceModeProveFiters filters)
		{
			var result = await _service.SearchAsync(filters).ConfigureAwait(false);
			return Json(result);
		}

		[Description("更换证明-添加页面")]
		public IActionResult Add()
		{
			ReplaceGpsDeviceModeProveDto dto = new()
			{
				ElectronicSealUse = "使用",
				ReplaceDate = DateTime.Now,
				FillingName = User.Identity.GetLoginUserName()
			};
			return View(dto);
		}

		[IgnoreRightFilter]
		[Description("添加操作")]
		public async Task<IActionResult> AddDate(ReplaceGpsDeviceModeProveDto dto)
		{
			dto.Creator = User.Identity.GetLoginUserName();
			var result = await _service.AddDateAsync(dto).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("更换证明-查看详情页面")]
		public async Task<IActionResult> SelectDetail(string id)
		{
			var result = await _service.GetDataByIdAsync(id).ConfigureAwait(false);
			return View(result);
		}

		[IgnoreRightFilter]
		[Description("更换证明-编辑页面")]
		public async Task<IActionResult> Edit(string id)
		{
			var result = await _service.GetDataByIdAsync(id).ConfigureAwait(false);
			return View(result);
		}

		[IgnoreRightFilter]
		[Description("编辑操作")]
		public async Task<IActionResult> EditDate(ReplaceGpsDeviceModeProveDto dto)
		{
			dto.Updater = User.Identity.GetLoginUserName();
			var result = await _service.EditDateAsync(dto).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("删除操作")]
		public async Task<IActionResult> Delete(string id)
		{
			var result = await _service.DeleteAsync(id, User.Identity.GetLoginUserName()).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("作废操作")]
		public async Task<IActionResult> Invalidated(string id, string invalidatedRemarks)
		{
			var result = await _service.InvalidatedAsync(id, invalidatedRemarks, User.Identity.GetLoginUserName()).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("审核操作")]
		public async Task<IActionResult> Audit(string id)
		{
			var result = await _service.AuditAsync(id, User.Identity.GetLoginUserName()).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("取消审核操作")]
		public async Task<IActionResult> CancelAudit(string id)
		{
			var userName = User.Identity.GetLoginUserName();
			var result = await _service.CancelAuditAsync(id, userName).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("退回操作")]
		public async Task<IActionResult> ReturnProve(string id, string auditRemarks)
		{
			var result = await _service.ReturnProveAsync(id, auditRemarks, User.Identity.GetLoginUserName()).ConfigureAwait(false);
			return Json(result);
		}

		[IgnoreRightFilter]
		[Description("更换证明-下载证明页面")]
		public async Task<IActionResult> DownloadProve(string id)
		{
			var result = await _service.GetDataByIdAsync(id).ConfigureAwait(false);
			return View(result);
		}

		[IgnoreRightFilter]
		[Description("更换证明-下载选中文件")]
		public async Task<IActionResult> DownloadSelectedFiles(string id, string fileFields)
		{
			try
			{
				var (fileBytes, fileName) = await _service.DownloadSelectedFilesAsync(id, fileFields);
				return File(fileBytes, "application/zip", fileName);
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "下载失败: " + ex.Message });
			}
		}

		[IgnoreRightFilter]
		[Description("更换证明-打印证明页面")]
		public async Task<IActionResult> PrintedProve(string id)
		{
			var result = await _service.GetDataByIdAsync(id).ConfigureAwait(false);
			return View(result);
		}

		[IgnoreRightFilter]
		[Description("保存打印状态")]
		public async Task<IActionResult> SavePrintFiles(string id)
		{
			var result = await _service.SavePrintFilesAsync(id, User.Identity.GetLoginUserName()).ConfigureAwait(false);
			return Json(result);
		}
	}
}


