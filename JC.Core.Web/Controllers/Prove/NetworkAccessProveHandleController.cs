using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 入网证明处理控制器
    /// </summary>
    [Authorize]
    [Description("入网证明处理控制器")]
    public class NetworkAccessProveHandleController : Controller
    {
        private readonly IUserService _userService;
        private readonly INetworkAccessProveHandleService _networkAccessProveHandleService;

        public NetworkAccessProveHandleController(IUserService userService, INetworkAccessProveHandleService networkAccessProveHandleService)
        {
            _userService = userService;
            _networkAccessProveHandleService = networkAccessProveHandleService;
        }

        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var handleRight = _userService.HasRightAsync(userid, "/NetworkAccessProveHandle/Handle").Result;
            var unlockRight = _userService.HasRightAsync(userid, "/NetworkAccessProveHandle/Unlock").Result;
            @ViewBag.HandleRight = handleRight;
            @ViewBag.UnlockRight = unlockRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(NetworkAccessProveFiters filters)
        {
            var result = await _networkAccessProveHandleService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理GPS入网证明页面
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要编辑数据的批量下单id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-处理GPS入网证明页面")]
        public IActionResult HandleGPSNetworkAccessProve(string batchPlaceAnOrderId)
        {
            NetworkAccessProveDto dto = new();
            dto.BatchPlaceAnOrderId = batchPlaceAnOrderId;

            return View(dto);
        }

        /// <summary>
        /// 处理智能视频入网证明页面
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要编辑数据的批量下单id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-处理智能视频入网证明页面")]
        public IActionResult HandleIntelligentVideoNetworkAccessProve(string batchPlaceAnOrderId)
        {
            NetworkAccessProveDto dto = new();
            dto.BatchPlaceAnOrderId = batchPlaceAnOrderId;

            return View(dto);
        }

        /// <summary>
        /// 解锁入网证明的数据
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要删除的数据的批量下单id</param>
        /// <param name="networkAccessProveType">要删除的证明类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-解锁入网证明的数据")]
        public async Task<IActionResult> UnlockNetworkAccessProve(string batchPlaceAnOrderId, string networkAccessProveType)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = false;

            if (networkAccessProveType == "GPS入网证明")
            {
                result = await _networkAccessProveHandleService.UnlockGPSNetworkAccessProveAsync("", null, batchPlaceAnOrderId, userName).ConfigureAwait(false);
            }
            else if (networkAccessProveType == "智能视频入网证明")
            {
                result = await _networkAccessProveHandleService.UnlockIntelligentVideoNetworkAccessProveAsync("", null, batchPlaceAnOrderId, userName).ConfigureAwait(false);
            }

            return Json(result);
        }

        /// <summary>
        /// 解锁GPS入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-解锁GPS入网证明的数据")]
        public async Task<IActionResult> UnlockGPSNetworkAccessProve(string id)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.UnlockGPSNetworkAccessProveAsync(id, null, "", userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 解锁智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-解锁智能视频入网证明的数据")]
        public async Task<IActionResult> UnlockIntelligentVideoNetworkAccessProve(string id)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.UnlockIntelligentVideoNetworkAccessProveAsync(id, null, "", userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量解锁GPS入网证明的数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-批量解锁GPS入网证明的数据")]
        public async Task<IActionResult> BatchUnlockGPSNetworkAccessProve(string[] ids)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.UnlockGPSNetworkAccessProveAsync("", ids, "", userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量解锁智能视频入网证明的数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-批量解锁智能视频入网证明的数据")]
        public async Task<IActionResult> BatchUnlockIntelligentVideoNetworkAccessProve(string[] ids)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.UnlockIntelligentVideoNetworkAccessProveAsync("", ids, "", userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 打印GPS入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-打印GPS入网证明的数据")]
        public async Task<IActionResult> PrintGPSNetworkAccessProve(string id, string proveNumber)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.PrintGPSNetworkAccessProveAsync(id, proveNumber, userName).ConfigureAwait(false);
            if (result.Contains("存储成功"))
            {
                var usl = result.Replace("存储成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 打印智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-打印智能视频入网证明的数据")]
        public async Task<IActionResult> PrintIntelligentVideoNetworkAccessProve(string id, string proveNumber)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.PrintIntelligentVideoNetworkAccessProveAsync(id, proveNumber, userName).ConfigureAwait(false);

            if (result.Contains("存储成功"))
            {
                var usl = result.Replace("存储成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 编辑GPS证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS证明编号")]
        public async Task<IActionResult> EditGPSProveNumberModel(string id, string proveNumber)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.EditGPSProveNumberModelAsync(id, proveNumber, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑智能视频证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑智能视频证明编号")]
        public async Task<IActionResult> EditIntelligentVideoProveNumberModel(string id, string proveNumber)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveHandleService.EditIntelligentVideoProveNumberModelAsync(id, proveNumber, userName).ConfigureAwait(false);

            return Json(result);
        }
    }
}
