using JC.Core.Interfaces;
using JC.Core.Interfaces.InSurance;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 保险
    /// </summary>
    [Authorize]
    [Description("保险")]
    public class InSuranceController : Controller 
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IInSuranceService _inSuranceService;

        public InSuranceController(IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService, IInSuranceService inSuranceService)
        {
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
            _inSuranceService = inSuranceService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("保险-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/InSurance/Select").Result;
            var editRight = _userService.HasRightAsync(userid, "/InSurance/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/InSurance/Delete").Result;
            var entryRight = _userService.HasRightAsync(userid, "/InSurance/Entry").Result;
            var addFinanceSpendingRemarksRight = _userService.HasRightAsync(userid, "/InSurance/AddFinanceSpendingRemarks").Result;
            var exportRight = _userService.HasRightAsync(userid, "/InSurance/Export").Result;
            @ViewBag.EntryRight = entryRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.AddFinanceSpendingRemarksRight = addFinanceSpendingRemarksRight;
            @ViewBag.exportRight = exportRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("保险-搜索页面")]
        public async Task<IActionResult> GetListWithPager(OneStopFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _inSuranceService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<IActionResult> ExportExcel(OneStopFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _inSuranceService.ExportExcel(filters);

            if (result.Contains("导出成功"))
            {
                var usl = result.Replace("导出成功", "");
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 查询即将到期的数量
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("保险-查询即将到期的数量")]
        public async Task<IActionResult> GetWillExpireSum()
        {
            OneStopFilters filters = new();

            await InitFilters(filters).ConfigureAwait(false);

            var result = await _inSuranceService.GetWillExpireSum(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 添加财务支出备注页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("保险-添加财务支出备注页面")]
        public async Task<IActionResult> AddFinanceSpendingRemarks(string id)
        {
            var result = await _inSuranceService.SelectOneStopInSuranceEntryDetail(id).ConfigureAwait(false);
            result.FinanceSpendingRemarks = "";
            return View(result);
        }

        /// <summary>
        /// 添加财务支出备注操作说明
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="financeSpendingRemarks">财务支出备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("保险-添加财务支出备注操作说明")]
        public async Task<IActionResult> AddFinanceSpendingRemarksExplain(string id, string financeSpendingRemarks)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _inSuranceService.AddFinanceSpendingRemarksExplainAsync(id, financeSpendingRemarks, updater).ConfigureAwait(false);
            return Json(result);
        }


        /// <summary>
        /// 一站式服务保险入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险入账页面")]
        public IActionResult OneStopInSuranceEntry()
        {
            OneStopInSuranceDto oneStopInSuranceDto = new();

            oneStopInSuranceDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopInSuranceDto.InSuranceExpireDateStr = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
            oneStopInSuranceDto.RemindDeadline = 45;
            return View(oneStopInSuranceDto);
        }

        /// <summary>
        /// 一站式保险导入excel校验格式
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("一站式保险导入excel校验格式")]
        public async Task<IActionResult> UploadFilesCheck()
        {
            var file = Request.Form.Files;
            foreach (var f in file)
            {
                var flg = await _inSuranceService.UploadFilesCheck(f);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 返回一站式保险导入excel数据
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限
        [Description("返回一站式保险导入excel数据")]
        public IActionResult GteUploadFilesData()
        {
            var file = Request.Form.Files;
            foreach (var f in file)
            {
                var flg = _inSuranceService.GteUploadFilesData(f);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 保存一站式保险导入excel数据
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限
        [Description("保存一站式保险导入excel数据")]
        public async Task<IActionResult> SaveUploadFilesData()
        {
            //获取前端传过来的保险表id
            var oneStopinSuranceId = "";
            if (Request.Form.TryGetValue("保险表id", out var id)) //该方法是获取指定key的值，第一个参数是key的名字，第二个参数out是必带 跟着的参数是要接受key值的变量
            {
                oneStopinSuranceId = id;
            }
            if (oneStopinSuranceId == "")
            {
                return Json("保险id为空，请联系管理员");
            }

            var file = Request.Form.Files;

            string userName = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _inSuranceService.SaveUploadFilesData(f, oneStopinSuranceId, userName).ConfigureAwait(false);
                return Json(flg);
            }

            return Json("导入失败");
        }

        /// <summary>
        /// 一站式服务保险入账操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险入账操作")]
        public async Task<IActionResult> OneStopInSuranceEntry(OneStopFilters filters)
        {
            string userName = User.Identity.GetLoginUserName();
            filters.UserName = userName;

            var oneStopinSurancePurchaseTypesDtoList = JsonConvert.DeserializeObject<List<OneStopinSurancePurchaseTypesDto>>(filters.UploadFilesDataStr);
            filters.OneStopinSurancePurchaseTypesDtoList = oneStopinSurancePurchaseTypesDtoList;

            var result = await _inSuranceService.OneStopInSuranceEntryAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务保险重新入账操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险重新入账操作")]
        public async Task<IActionResult> OneStopInSuranceEntryEdit(OneStopFilters filters)
        {
            string userName = User.Identity.GetLoginUserName();
            filters.UserName = userName;

            var result = await _inSuranceService.OneStopInSuranceEntryEditAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务保险入账详情页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险入账详情页面")]
        public async Task<IActionResult> SelectOneStopInSuranceEntryDetail(string id)
        {
            var result = await _inSuranceService.SelectOneStopInSuranceEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务保险重新入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险重新入账页面")]
        public async Task<IActionResult> OneStopInSuranceEntryEdit(string id)
        {
            var result = await _inSuranceService.SelectOneStopInSuranceEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务保险车牌号编辑页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险车牌号编辑页面")]
        public IActionResult OneStopinSuranceCarNumEdit(string id, string carNum)
        {
            OneStopinSurancePurchaseTypesDto dto = new();
            dto.Id = id;
            dto.CarNum = carNum;

            return View(dto);
        }

        /// <summary>
        /// 一站式服务保险车牌号编辑操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险车牌号编辑操作")]
        public async Task<IActionResult> OneStopinSuranceCarNumEdit(OneStopFilters filters)
        {
            string userName = User.Identity.GetLoginUserName();
            filters.UserName = userName;

            var result = await _inSuranceService.OneStopinSuranceCarNumEditAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 一站式服务保险类型编辑页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险类型编辑页面")]
        public async Task<IActionResult> OneStopinSuranceTypeDataEdit(string id)
        {
            var result = await _inSuranceService.GetOneStopinSuranceTypeDataEditAsync(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务保险类型编辑操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险类型编辑操作")]
        public async Task<IActionResult> OneStopinSuranceTypeDataEdit(OneStopFilters filters)
        {
            string userName = User.Identity.GetLoginUserName();
            filters.UserName = userName;

            var result = await _inSuranceService.OneStopinSuranceTypeDataEditAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 删除一站式服务保险单操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("删除一站式服务保险单操作")]
        public async Task<IActionResult> InSuranceDelete(string id)
        {
            string userName = User.Identity.GetLoginUserName();

            var result = await _inSuranceService.InSuranceDeleteAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除一站式服务保险车辆操作
        /// </summary>
        /// <param name="oneStopinSuranceId">主键id</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("删除一站式服务保险车辆操作")]
        public async Task<IActionResult> DelOneStopinSuranceCarData(string oneStopinSuranceId, string carNum)
        {
            string userName = User.Identity.GetLoginUserName();

            var result = await _inSuranceService.DelOneStopinSuranceCarDataAsync(oneStopinSuranceId, carNum, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除一站式服务保险类型操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("删除一站式服务保险类型操作")]
        public async Task<IActionResult> DelOneStopinSuranceTypeData(string id)
        {
            string userName = User.Identity.GetLoginUserName();

            var result = await _inSuranceService.DelOneStopinSuranceTypeDataAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 返回一站式保险车辆数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("返回一站式保险车辆数据")]
        public async Task<IActionResult> GteOneStopinSuranceCarData(OneStopFilters filters)
        {

            var result = await _inSuranceService.GteOneStopinSuranceCarDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回一站式保险类型数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("返回一站式保险类型数据")]
        public async Task<IActionResult> GteOneStopinSuranceTypeData(OneStopFilters filters)
        {

            var result = await _inSuranceService.GteOneStopinSuranceTypeDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查询当前登录业务员的所属业务员组id集合
        /// </summary>
        /// <param name="filters">行业客户记录过滤类</param>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看保险所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return belongingbusinessIdArrayFilters;
        }
    }
}
