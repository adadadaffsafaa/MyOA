using AutoMapper;
using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Finance;
using JC.Core.Models.Finance.FinancialVehicleManagement;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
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
        private readonly IFinancialVehicleManagementBatchEditService _financialVehicleManagementBatchEditService;
        private readonly IUserService _userService;

        public FinancialVehicleManagementController(IFinancialVehicleManagementBatchEditService financialVehicleManagementBatchEditService, IUserService userService)
        {
            _financialVehicleManagementBatchEditService = financialVehicleManagementBatchEditService;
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
            return await _financialVehicleManagementBatchEditService.BatchEditAsync(dto);
        }
    }
}
