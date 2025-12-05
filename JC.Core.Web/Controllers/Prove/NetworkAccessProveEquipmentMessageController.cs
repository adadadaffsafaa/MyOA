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
    /// 入账证明设备信息控制器
    /// </summary>
    [Authorize]
    [Description("入账证明设备信息控制器")]
    public class NetworkAccessProveEquipmentMessageController : Controller
    {
        private readonly IUserService _userService;
        private readonly INetworkAccessProveEquipmentMessageService _networkAccessProveEquipmentMessageService;

        public NetworkAccessProveEquipmentMessageController(IUserService userService, INetworkAccessProveEquipmentMessageService networkAccessProveEquipmentMessageService)
        {
            _userService = userService;
            _networkAccessProveEquipmentMessageService = networkAccessProveEquipmentMessageService;
        }

        /// <summary>
        /// 入账证明设备信息-列表页
        /// </summary>
        /// <returns></returns>
        [Description("入账证明设备信息-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addEquipmentRight = _userService.HasRightAsync(userid, "/NetworkAccessProveEquipmentMessage/AddEquipment").Result;
            var editEquipmentRight = _userService.HasRightAsync(userid, "/NetworkAccessProveEquipmentMessage/EditEquipment").Result;
            var deleteEquipmentRight = _userService.HasRightAsync(userid, "/NetworkAccessProveEquipmentMessage/DeleteEquipment").Result;
            @ViewBag.AddEquipmentRight = addEquipmentRight;
            @ViewBag.EditEquipmentRight = editEquipmentRight;
            @ViewBag.DeleteEquipmentRight = deleteEquipmentRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账证明设备信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(NetworkAccessProveEquipmentMessageFiters filters)
        {

            var result = await _networkAccessProveEquipmentMessageService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 添加页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("入账证明设备信息-添加页面")]
        public IActionResult AddEquipment()
        {
            return View(new NetworkAccessProveEquipmentMessageDto());
        }

        /// <summary>
        /// 判断该设备型号是否已经存在表里面了
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <param name="equipmentModel">设备型号</param>
        /// <param name="manufacturer">生产厂家</param>
        /// <param name="batch">批次</param>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("判断设备名称是否存在")]
        public async Task<IActionResult> IsExistEquipmentModel(string equipmentName, string equipmentModel, string manufacturer, string batch, string id = null)
        {
            var result = await _networkAccessProveEquipmentMessageService.IsExistEquipmentModel(equipmentName, equipmentModel, manufacturer, batch, id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备添加操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备添加操作")]
        public async Task<IActionResult> AddEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveEquipmentMessageService.AddEquipmentDate(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 设备删除操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备添加操作")]
        public async Task<IActionResult> DeleteEquipment(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveEquipmentMessageService.DeleteEquipment(id, userName).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 修改设备页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [Description("修改设备页面")]
        public async Task<IActionResult> EditEquipment(string id)
        {
            var result = await _networkAccessProveEquipmentMessageService.GetEquipmentData(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 设备编辑操作
        /// </summary>
        /// <param name="filters">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("设备添加操作")]
        public async Task<IActionResult> EditEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveEquipmentMessageService.EditEquipmentDate(filters).ConfigureAwait(false);

            return Json(result);
        }
    }
}
