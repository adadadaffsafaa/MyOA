using JC.Core.Interfaces.TechnicalServiceCommission;
using JC.Core.Models.Filters.TechnicalServiceCommission;
using JC.Core.Models.TechnicalServiceCommission;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.TechnicalServiceCommission
{
    /// <summary>
    /// 技服提成
    /// </summary>
    [Authorize]
    [Description("技服提成控制器")]
    public class TechnicalServiceCommissionController : Controller
    {
        private readonly IUserService _userService;
        private readonly ITechnicalServiceCommissionService _technicalServiceCommissionService;

        public TechnicalServiceCommissionController(IUserService userService, ITechnicalServiceCommissionService technicalServiceCommissionService)
        {
            _userService = userService;
            _technicalServiceCommissionService = technicalServiceCommissionService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("技服提成-列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-搜索页面")]
        public async Task<IActionResult> GetListWithPager(TechnicalServiceCommissionFilters filters)
        {
            filters.IsComputeCommission = 1;
            var result = await _technicalServiceCommissionService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 不计算提成列表页
        /// </summary>
        /// <returns></returns>
        [Description("技服提成-不计算提成列表页")]
        public IActionResult NotIsComputeCommissionIndex()
        {
            return View();
        }

        /// <summary>
        /// 不计算提成搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-不计算提成搜索页面")]
        public async Task<IActionResult> GetNotIsComputeCommissionListWithPager(TechnicalServiceCommissionFilters filters)
        {
            filters.IsComputeCommission = 0;
            var result = await _technicalServiceCommissionService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 恢复提成
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理GPS续费证明货运数据")]
        public async Task<IActionResult> RecoverCommissionData(TechnicalServiceCommissionFilters filters)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _technicalServiceCommissionService.RenewalCommissionDataAsync(filters, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-查看页面")]
        public IActionResult Select(string id)
        {
            TechnicalServiceCommissionDto technicalServiceCommissionDto = new();
            technicalServiceCommissionDto.Id = id;
            return View(technicalServiceCommissionDto);
        }

        /// <summary>
        /// 查看数据
        /// </summary>
        /// <param name="id">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-查看")]
        public async Task<IActionResult> SelectDate(String id)
        {
            var result = await _technicalServiceCommissionService.SelectDateAsync(id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-导出")]
        public async Task<IActionResult> ExportExcel(TechnicalServiceCommissionFilters filters)
        {
            filters.IsComputeCommission = 1;
            var result = await _technicalServiceCommissionService.ExportExcel(filters);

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
        /// 不计算提成导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("技服提成-导出")]
        public async Task<IActionResult> NotIsComputeCommissionExportExcel(TechnicalServiceCommissionFilters filters)
        {
            filters.IsComputeCommission = 0;
            var result = await _technicalServiceCommissionService.ExportExcel(filters);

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
        /// 设备提成-列表页
        /// </summary>
        /// <returns></returns>
        [Description("设备提成-列表页")]
        public IActionResult EquipmentCommission()
        {
            var userid = User.Identity.GetLoginUserId();
            var addEquipmentCommissionRight = _userService.HasRightAsync(userid, "/TechnicalServiceCommission/AddEquipmentCommission").Result;
            var editEquipmentCommissionRight = _userService.HasRightAsync(userid, "/TechnicalServiceCommission/EditEquipmentCommission").Result;
            var deleteEquipmentCommissionRight = _userService.HasRightAsync(userid, "/TechnicalServiceCommission/DeleteEquipmentCommission").Result;
            @ViewBag.AddEquipmentCommissionRight = addEquipmentCommissionRight;
            @ViewBag.EditEquipmentCommissionRight = editEquipmentCommissionRight;
            @ViewBag.DeleteEquipmentCommissionRight = deleteEquipmentCommissionRight;
            return View();
        }

        /// <summary>
        /// 设备提成-搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备提成-搜索页面")]
        public async Task<IActionResult> GetEquipmentCommissionDate(TechnicalServiceCommissionFilters filters)
        {
            var result = await _technicalServiceCommissionService.GetEquipmentCommissionDateAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备提成添加页面
        /// </summary>
        /// <returns></returns>
        [Description("设备提成添加页面")]
        public IActionResult AddEquipmentCommission()
        {
            return View(new TechnicalServiceCommissionDto());
        }

        /// <summary>
        /// 判断该设备名称是否已经存在表里面了
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("判断设备名称是否存在")]
        public async Task<IActionResult> IsExistEquipmentName(string equipmentName)
        {
            var result = await _technicalServiceCommissionService.IsExistEquipmentName(equipmentName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备提成添加操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备提成添加操作")]
        public async Task<IActionResult> AddEquipmentCommissionDate(TechnicalServiceCommissionFilters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _technicalServiceCommissionService.AddEquipmentCommissionDate(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备提成-删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备提成-删除操作")]
        public async Task<IActionResult> DeleteEquipmentCommission(String id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _technicalServiceCommissionService.DeleteAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备提成编辑页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("设备提成编辑页面")]
        public async Task<IActionResult> EditEquipmentCommission(string id)
        {
            var result = await _technicalServiceCommissionService.EditEquipmentCommission(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 设备提成编辑操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备提成编辑页面")]
        public async Task<IActionResult> EditEquipmentCommissionDate(TechnicalServiceCommissionFilters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _technicalServiceCommissionService.EditEquipmentCommissionDate(filters).ConfigureAwait(false);

            return Json(result);
        }
    }
}
