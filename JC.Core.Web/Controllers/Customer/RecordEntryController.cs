using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Models.Filters;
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
        private readonly IRecordEntryService _recordEntryService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public RecordEntryController(IMapper mapper, IRecordEntryService recordEntrySvc, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _mapper = mapper;
            _recordEntryService = recordEntrySvc;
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
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters(filters).ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            #region 使用回款表后，需要删掉的
            var result = await _recordEntryService.CustomerSearchAsync(filters).ConfigureAwait(false);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var result = await _recordEntryService.SearchCollectionDataByCustomerAsync(filters).ConfigureAwait(false);
            #endregion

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
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters(filters).ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            string userId = User.Identity.GetLoginUserId();
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            #region 使用回款表后，需要删掉的
            var result = await _recordEntryService.VehicleSearchAsync(filters).ConfigureAwait(false);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var result = await _recordEntryService.SearchCollectionDataByVehicleAsync(filters).ConfigureAwait(false);
            #endregion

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
            #region 使用回款表后，需要删掉的
            var entity = await _recordEntryService.DetailedAsync(filters).ConfigureAwait(false);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var entity = await _recordEntryService.CollectionDetailedAsync(filters).ConfigureAwait(false);
            #endregion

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
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters(filters).ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            string userId = User.Identity.GetLoginUserId();
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            #region 使用回款表后，需要删掉的
            var carNum = await _recordEntryService.TruckCategoryCount(filters);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var carNum = await _recordEntryService.VehicleCategoryCountStr(filters);
            #endregion
            return Json(carNum);
        }

        /// <summary>
        /// 查询当前登录业务员的所属业务员组id
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters(RecordEntryFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);
            
            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);
            
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            return belongingbusinessIdArrayFilters;
        }
    }
}
