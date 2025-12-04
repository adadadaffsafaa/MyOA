using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 设备信息绑定控制器
    /// </summary>
    [Authorize]
    [Description("设备信息绑定控制器")]
    public class EquipmentMessageBindController : Controller
    {
        private readonly IUserService _userService;
        private readonly IEquipmentMessageBindService _equipmentMessageBindService;
        private readonly INetworkAccessProveEquipmentMessageService _networkAccessProveEquipmentMessageService;

        public EquipmentMessageBindController(IUserService userService, IEquipmentMessageBindService equipmentMessageBindService, INetworkAccessProveEquipmentMessageService networkAccessProveEquipmentMessageService)
        {
            _userService = userService;
            _equipmentMessageBindService = equipmentMessageBindService;
            _networkAccessProveEquipmentMessageService = networkAccessProveEquipmentMessageService;
        }

        /// <summary>
        /// 设备信息绑定-列表页
        /// </summary>
        /// <returns></returns>
        [Description("设备信息绑定-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/EquipmentMessageBind/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/EquipmentMessageBind/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/EquipmentMessageBind/Delete").Result;
            var viewRight = _userService.HasRightAsync(userid, "/EquipmentMessageBind/View").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.ViewRight = viewRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备信息绑定-搜索页面")]
        public async Task<IActionResult> GetListWithPager(EquipmentMessageBindFilters filters)
        {
            var result = await _equipmentMessageBindService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 添加页面
        /// </summary>
        /// <returns></returns>
        [Description("设备信息绑定-添加页面")]
        public IActionResult Add()
        {
            return View(new EquipmentMessageBindDto());
        }

        /// <summary>
        /// 设备信息绑定添加操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备信息绑定添加操作")]
        public async Task<IActionResult> AddEquipmentMessageBind(EquipmentMessageBindFilters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _equipmentMessageBindService.AddEquipmentMessageBind(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备信息绑定删除操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备信息绑定删除操作")]
        public async Task<IActionResult> Delete(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _equipmentMessageBindService.DeleteEquipmentMessageBind(id, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 修改设备信息绑定页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [Description("修改设备信息绑定页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _equipmentMessageBindService.GetEquipmentMessageBindData(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 设备信息绑定编辑操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备信息绑定编辑操作")]
        public async Task<IActionResult> EditEquipmentMessageBind(EquipmentMessageBindFilters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _equipmentMessageBindService.EditEquipmentMessageBind(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看设备信息绑定页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [Description("查看设备信息绑定页面")]
        public async Task<IActionResult> View(string id)
        {
            var result = await _equipmentMessageBindService.GetEquipmentMessageBindData(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 获取入网证明设备信息数据（用于下拉选择）
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        [Description("获取入网证明设备信息数据")]
        public async Task<ActionResult> GetNetworkAccessProveEquipmentMessageData(string q)
        {
            var filters = new NetworkAccessProveEquipmentMessageFiters();
            filters.page = 1;
            filters.rows = 100;
            if (!string.IsNullOrEmpty(q))
            {
                filters.EquipmentModel = q;
            }

            var result = await _networkAccessProveEquipmentMessageService.SearchAsync(filters).ConfigureAwait(false);
            var depts = new
            {
                results = result.rows.Select(x =>
                new {
                    Id = x.Id,
                    text = !string.IsNullOrEmpty(x.Batch) ? x.EquipmentModel + "(" + x.Batch + ")" : x.EquipmentModel,
                    equipmentModel = x.EquipmentModel,
                    manufacturer = x.Manufacturer,
                    batch = x.Batch,
                    gpsDeviceType = x.GpsDeviceType,
                    gpsDeviceMode = x.GpsDeviceMode
                })
            };
            return Json(depts);
        }

        /// <summary>
        /// 判断设备名称是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <param name="id">当前记录ID（编辑时使用，用于排除自身）</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("判断设备名称是否存在")]
        public async Task<IActionResult> IsEquipmentNameExists(string equipmentName, string id = null)
        {
            var result = await _equipmentMessageBindService.IsEquipmentNameAvailable(equipmentName, id).ConfigureAwait(false);
            // 返回false表示可以使用（不存在），true表示不能使用（已存在）
            return Json(!result);
        }
    }
}

