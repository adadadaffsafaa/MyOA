using JC.Core.Interfaces;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 入网证明处理控制器
    /// </summary>
    [Authorize]
    [Description("入网证明处理控制器")]
    public class SelectNetworkAccessProveController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly ISelectNetworkAccessProveService _selectNetworkAccessProveService;

        public SelectNetworkAccessProveController(IUserService userService, IRoleService roleService, IUsersGroupRelationService usersGroupRelationService, ISelectNetworkAccessProveService selectNetworkAccessProveService)
        {
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
            _selectNetworkAccessProveService = selectNetworkAccessProveService;
        }

        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var editRight = _userService.HasRightAsync(userid, "/SelectNetworkAccessProve/Edit").Result;
            var selectRight = _userService.HasRightAsync(userid, "/SelectNetworkAccessProve/Select").Result;
            var scrapRight = _userService.HasRightAsync(userid, "/SelectNetworkAccessProve/Scrap").Result;
            var proveNumberScrapOrderRight = _userService.HasRightAsync(userid, "/SelectNetworkAccessProve/ProveNumberScrapOrder").Result;
            var exportRight = _userService.HasRightAsync(userid, "/SelectNetworkAccessProve/Export").Result;
            @ViewBag.EditRight = editRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.ScrapRight = scrapRight;
            @ViewBag.ProveNumberScrapOrderRight = proveNumberScrapOrderRight;
            @ViewBag.ExportRight = exportRight;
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
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _selectNetworkAccessProveService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-导出")]
        public async Task<IActionResult> Export(NetworkAccessProveFiters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _selectNetworkAccessProveService.ExportAsync(filters).ConfigureAwait(false);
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
        /// 证明报废
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-证明报废")]
        public async Task<IActionResult> ScrapNetworkAccessProve(NetworkAccessProveFiters filters)
        {
            var result = false;
            var userName = User.Identity.GetLoginUserName();

            if (filters.NetworkAccessProveType == "GPS入网证明")
            {
                result = await _selectNetworkAccessProveService.ScrapGPSNetworkAccessProveAsync(filters.Id,filters.Remarks, userName).ConfigureAwait(false);
            }
            else if(filters.NetworkAccessProveType == "智能视频入网证明")
            {
                result = await _selectNetworkAccessProveService.ScrapIntelligentVideoNetworkAccessProveAsync(filters.Id, filters.Remarks, userName).ConfigureAwait(false);
            }

            return Json(result);
        }

        /// <summary>
        /// 编辑GPS证明
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-编辑GPS证明")]
        public async Task<IActionResult> EditGPSNetworkAccessProve(NetworkAccessProveFiters filters)
        {
            var result = await _selectNetworkAccessProveService.GetGPSNetworkAccessProve(filters.Id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 编辑智能视频证明
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-编辑智能视频证明")]
        public async Task<IActionResult> EditIntelligentNetworkAccessProve(NetworkAccessProveFiters filters)
        {
            var result = await _selectNetworkAccessProveService.GetIntelligentVideoNetworkAccessProve(filters.Id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 编辑GPS入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS入网证明数据")]
        public async Task<IActionResult> EditGPSNetworkAccessProveData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _selectNetworkAccessProveService.EditGPSNetworkAccessProveDataAsync(data, id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 编辑智能视频入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑智能视频入网证明数据")]
        public async Task<IActionResult> EditIntelligentNetworkAccessProveData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _selectNetworkAccessProveService.EditIntelligentNetworkAccessProveDataAsync(data, id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查看GPS证明
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-查看GPS证明")]
        public async Task<IActionResult> SelectGPSNetworkAccessProve(NetworkAccessProveFiters filters)
        {
            var result = await _selectNetworkAccessProveService.GetGPSNetworkAccessProve(filters.Id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 查看智能视频证明
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-查看GPS证明")]
        public async Task<IActionResult> SelectIntelligentVideoNetworkAccessProve(NetworkAccessProveFiters filters)
        {
            var result = await _selectNetworkAccessProveService.GetIntelligentVideoNetworkAccessProve(filters.Id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 证明编号报废
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-证明编号报废")]
        public IActionResult ProveNumberScrap()
        {
            return View(new NetworkAccessProveDto());
        }

        /// <summary>
        /// 证明编号作废下单
        /// </summary>
        /// <param name="field">类型</param>
        /// <param name="separator">分隔符</param>
        /// <param name="content">内容</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS入网证明数据")]
        public async Task<IActionResult> ProveNumberScrapOrder(string field, string separator, string content)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _selectNetworkAccessProveService.ProveNumberScrapOrderAsync(field, separator, content, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 基础资料车辆信息
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetCarNumData(string q)
        {
            var result = await _selectNetworkAccessProveService.GetCarNumData(q);
            var depts = new
            {
                results = result.Select(x => new { Id = x.Id, text = x.CarNumAndTerminalID, carNum = x.CarNum, networkAccessDate = x.NetworkAccessDate, equipmentName = x.EquipmentName, simCardNumber = x.SimCardNumber, frameNumber = x.FrameNumber, terminalID = x.TerminalID })
            };
            return Json(depts);
        }

        /// <summary>
        /// 查询当前登录业务员的所属业务员组id集合
        /// </summary>
        /// <param name="filters">行业客户记录过滤类</param>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters(NetworkAccessProveFiters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看入网证明所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return belongingbusinessIdArrayFilters;
        }
    }
}
