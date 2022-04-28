using JC.Core.Interfaces.Finance.FinancialVehicleManagement;
using JC.Core.Models.Finance.FinancialVehicleManagement;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Finance
{
    /// <summary>
    /// 财务车辆档案管理控制器
    /// </summary>
    [Authorize]
    [Description("财务车辆档案管理控制器")]
    public class FinancialVehicleManagementController : Controller
    {
        private readonly IFinancialVehicleManagementService _financialVehicleManagementService;
        private readonly IUserService _userService;

        public FinancialVehicleManagementController(IFinancialVehicleManagementService financialVehicleManagementService, IUserService userService)
        {
            _financialVehicleManagementService = financialVehicleManagementService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            @ViewBag.BatchEditRight = _userService.HasRightAsync(userid, "/FinancialVehicleManagement/BatchEdit").Result;
            @ViewBag.EditRight = _userService.HasRightAsync(userid, "/FinancialVehicleManagement/Edit").Result;
            @ViewBag.DeleteRight = _userService.HasRightAsync(userid, "/FinancialVehicleManagement/Delete").Result;
            @ViewBag.ChangeBusinessRight = _userService.HasRightAsync(userid, "/FinancialVehicleManagement/ChangeBusiness").Result;

            return View();
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <returns></returns>
        [Description("财务车辆档案管理控制器-批量编辑")]
        public IActionResult BatchEdit()
        {
            return View(new FinancialVehicleManagementBatchEditDto());
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款记录控制器--批量编辑保存")]
        [IgnoreRightFilter]
        public async Task<bool> SaveBatchEdit(FinancialVehicleManagementBatchEditDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UpdateTime = DateTime.Now;
            return await _financialVehicleManagementService.BatchEditAsync(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("基础资料控制器-编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _financialVehicleManagementService.UpdateInfoShowAsync(id);

            return View(model);
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款记录控制器--编辑保存")]
        [IgnoreRightFilter]
        public async Task<bool> SaveEdit(FinancialVehicleManagementUpdateDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UpdateTime = DateTime.Now;
            return await _financialVehicleManagementService.UpdateAsync(dto);
        }

        /// <summary>
        /// 变更业务员
        /// </summary>
        /// <returns></returns>
        [Description("财务车辆档案管理控制器-变更业务员")]
        public IActionResult ChangeBusiness()
        {
            return View(new FinancialVehicleManagementChangeBusinessDto());
        }

        /// <summary>
        /// 变更业务员保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款记录控制器--变更业务员保存")]
        [IgnoreRightFilter]
        public async Task<bool> SaveChangeBusiness(FinancialVehicleManagementChangeBusinessDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UpdateTime = DateTime.Now;
            return await _financialVehicleManagementService.ChangeBusinessAsync(dto);
        }
    }
}
