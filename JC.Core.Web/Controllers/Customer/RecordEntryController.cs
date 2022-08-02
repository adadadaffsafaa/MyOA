using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.Filters.Customer;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 入账查询控制器
    /// </summary>
    [Description("入账记录查询控制器")]
    [Authorize]
    public class RecordEntryController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IRecordEntryService _RecordEntryService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public RecordEntryController(IMapper mapper, IRecordEntryService RecordEntrySvc, IFinanceExportRecordService financeexportrecordSvc, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _mapper = mapper;
            _RecordEntryService = RecordEntrySvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("入账记录查询控制器-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var industryRight = _userService.HasRightAsync(userid, "/RecordEntry/Industry").Result;
            var personalRight = _userService.HasRightAsync(userid, "/RecordEntry/Personal").Result;

            @ViewBag.IndustryRight = industryRight;
            @ViewBag.PersonalRight = personalRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账记录查询控制器-按客户搜索页面")]
        public async Task<IActionResult> GetListWithPager(RecordEntryFilters filters)
        {
            var result = await _RecordEntryService.CustomerSearchAsync(filters).ConfigureAwait(false);

                return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账记录查询控制器-按车辆显示页面")]
        public async Task<IActionResult> GetListVehicle(RecordEntryFilters filters)
        {
            var result = await _RecordEntryService.VehicleSearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        // <summary>
        /// 车辆明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账记录查询控制器-查看车辆明细页面")]
        public async Task<IActionResult> Detailed(VehicleDetailedFilters filters)
        {
            var entity = await _RecordEntryService.FindAsync(filters).ConfigureAwait(false);

            return Json(entity);
        }

        /// <summary>
        /// 各类模块数量
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账记录查询控制器-查看模块数量")]
        public async Task<IActionResult> Quantity(RecordEntryFilters filters)
        {
            var carNum = await _RecordEntryService.TruckCategoryCount(filters);
            return Json(carNum);
        }
    }
}
