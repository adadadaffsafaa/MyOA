using JC.Core.Data;
using JC.Core.Interfaces;
using JC.Core.Interfaces.OneStop;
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
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.OneStop
{
    /// <summary>
    /// 一站式服务
    /// </summary>
    [Authorize]
    [Description("一站式服务控制器")]
    public class OneStopController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IOneStopService _oneStopService;

        public OneStopController(IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService, IOneStopService oneStopService)
        {
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
            _oneStopService = oneStopService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账审核-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/OneStop/Select").Result;
            var editRight = _userService.HasRightAsync(userid, "/OneStop/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/OneStop/Delete").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务-搜索页面")]
        public async Task<IActionResult> GetListWithPager(OneStopFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _oneStopService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查询即将到期的数量
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务-查询即将到期的数量")]
        public async Task<IActionResult> GetWillExpireSum()
        {
            OneStopFilters filters = new();

            await InitFilters(filters).ConfigureAwait(false);

            var result = await _oneStopService.GetWillExpireSum(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 选择一站式类型
        /// </summary>
        /// <returns></returns>
        [Description("一站式服务-选择服务类型")]
        public IActionResult OneStopType()
        {
            return View(new OneStopDto());
        }

        /// <summary>
        /// 选择一站式批量入账类型
        /// </summary>
        /// <returns></returns>
        [Description("一站式服务-选择批量入账服务类型")]
        public IActionResult OneStopBatchRecordedType()
        {
            return View(new OneStopDto());
        }

        /// <summary>
        /// 一站式服务从业资格证入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务从业资格证入账页面")]
        public IActionResult OneStopQualificationEntry()
        {
            OneStopQualificationDto oneStopQualificationDto = new();

            oneStopQualificationDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            return View(oneStopQualificationDto);
        }

        /// <summary>
        /// 查看一站式服务从业资格证入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务从业资格证入账详情页面")]
        public async Task<IActionResult> SelectOneStopQualificationEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopQualificationEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务从业资格证入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务从业资格证入账操作")]
        public async Task<IActionResult> OneStopQualificationEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopQualificationEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务从业资格证入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务从业资格证入账重新入账页面")]
        public async Task<IActionResult> OneStopQualificationEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopQualificationEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务从业资格证入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务从业资格证入账重新入账操作")]
        public async Task<IActionResult> OneStopQualificationEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopQualificationEntryEdit(filters).ConfigureAwait(false);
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
            oneStopInSuranceDto.InSuranceExpireDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopInSuranceDto);
        }

        /// <summary>
        /// 查看一站式服务保险入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务保险入账详情页面")]
        public async Task<IActionResult> SelectOneStopInSuranceEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopInSuranceEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务保险入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险入账操作")]
        public async Task<IActionResult> OneStopInSuranceEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopInSuranceEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务保险入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险入账重新入账页面")]
        public async Task<IActionResult> OneStopInSuranceEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopInSuranceEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务保险入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险入账重新入账操作")]
        public async Task<IActionResult> OneStopInSuranceEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopInSuranceEntryEdit(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务年检入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务年检入账页面")]
        public IActionResult OneStopAnnualDetectionEntry()
        {
            OneStopAnnualDetectionDto oneStopAnnualDetectionDto = new();

            oneStopAnnualDetectionDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopAnnualDetectionDto.AnnualDetectionDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopAnnualDetectionDto);
        }

        /// <summary>
        /// 查看一站式服务年检入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务年检入账详情页面")]
        public async Task<IActionResult> SelectOneStopAnnualDetectionEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopAnnualDetectionEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务年检入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年检入账操作")]
        public async Task<IActionResult> OneStopAnnualDetectionEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualDetectionEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务年检入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务年检入账重新入账页面")]
        public async Task<IActionResult> OneStopAnnualDetectionEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopAnnualDetectionEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务年检入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年检入账重新入账操作")]
        public async Task<IActionResult> OneStopAnnualDetectionEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualDetectionEntryEdit(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务工商营业执照入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务工商营业执照入账页面")]
        public IActionResult OneStopBusinessLicenseEntry()
        {
            OneStopBusinessLicenseDto oneStopBusinessLicenseDto = new();

            oneStopBusinessLicenseDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            return View(oneStopBusinessLicenseDto);
        }

        /// <summary>
        /// 查看一站式服务工商营业执照入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务工商营业执照入账详情页面")]
        public async Task<IActionResult> SelectOneStopBusinessLicenseEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopBusinessLicenseEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务工商营业执照入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务工商营业执照入账操作")]
        public async Task<IActionResult> OneStopBusinessLicenseEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopBusinessLicenseEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务工商营业执照入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务工商营业执照入账重新入账页面")]
        public async Task<IActionResult> OneStopBusinessLicenseEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopBusinessLicenseEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }


        /// <summary>
        /// 一站式服务工商营业执照入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务工商营业执照入账操作")]
        public async Task<IActionResult> OneStopBusinessLicenseEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopBusinessLicenseEntryEdit(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务过户入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务过户入账页面")]
        public IActionResult OneStopTransferEntry()
        {
            OneStopTransferDto oneStopTransferDto = new();

            oneStopTransferDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopTransferDto.AnnualAuditDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopTransferDto);
        }

        /// <summary>
        /// 查看一站式服务过户入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务过户入账详情页面")]
        public async Task<IActionResult> SelectOneStopTransferEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopTransferEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务过户入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务过户入账操作")]
        public async Task<IActionResult> OneStopTransferEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopTransferEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查看一站式服务过户入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务过户入账重新入账页面")]
        public async Task<IActionResult> OneStopTransferEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopTransferEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务过户入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务过户入账重新入账操作")]
        public async Task<IActionResult> OneStopTransferEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopTransferEntryEdit(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务年审入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务年审入账页面")]
        public IActionResult OneStopAnnualAuditEntry()
        {
            OneStopAnnualAuditDto oneStopAnnualAuditDto = new();

            oneStopAnnualAuditDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopAnnualAuditDto.AnnualAuditDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopAnnualAuditDto);
        }

        /// <summary>
        /// 查看一站式服务年审入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务年审入账详情页面")]
        public async Task<IActionResult> SelectOneStopAnnualAuditEntryDetail(string id)
        {
            var result = await _oneStopService.SelectOneStopAnnualAuditEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务年审入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年审入账操作")]
        public async Task<IActionResult> OneStopAnnualAuditEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualAuditEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 查看一站式服务年审入账重新入账页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看一站式服务年审入账重新入账页面")]
        public async Task<IActionResult> OneStopAnnualAuditEntryEdit(string id)
        {
            var result = await _oneStopService.SelectOneStopAnnualAuditEntryDetail(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 一站式服务年审入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年审入账重新入账操作")]
        public async Task<IActionResult> OneStopAnnualAuditEntryEdit(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualAuditEntryEdit(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务保险批量入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务保险批量入账页面")]
        public IActionResult OneStopInSuranceBatchEntry()
        {
            OneStopInSuranceDto oneStopInSuranceDto = new();

            oneStopInSuranceDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopInSuranceDto.InSuranceExpireDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopInSuranceDto);
        }

        /// <summary>
        /// 一站式服务保险批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险批量入账操作")]
        public async Task<IActionResult> OneStopInSuranceBatchEntry(OneStopFilters filters)
        {
            filters.CarMessageArray = JsonConvert.DeserializeObject<List<string>>(filters.CarMessageArrayStr);
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopInSuranceBatchEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务年审批量入账页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("一站式服务年审批量入账页面")]
        public IActionResult OneStopAnnualAuditBatchEntry()
        {
            OneStopAnnualAuditDto oneStopAnnualAuditDto = new();

            oneStopAnnualAuditDto.PurchaseDateStr = DateTime.Now.ToString("yyyy-MM-dd");
            oneStopAnnualAuditDto.AnnualAuditDateStr = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd");
            return View(oneStopAnnualAuditDto);
        }

        /// <summary>
        /// 一站式服务年审批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年审入账操作")]
        public async Task<IActionResult> OneStopAnnualAuditBatchEntry(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualAuditBatchEntry(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="serviceTypes">服务类型</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年审入账删除操作")]
        public async Task<IActionResult> OneStopDelete(string id, string serviceTypes)
        {
            string userId = User.Identity.GetLoginUserId();

            var result = await _oneStopService.OneStopDelete(id, serviceTypes, userId).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据类型获取数据列表(车牌号或者车载号)
        /// </summary>
        /// <param name="typeGroupCode">类型</param>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTypeListWithTypeCode(string typeGroupCode, string typeGroupName)
        {
            var result = await _oneStopService.GetTypeListWithTypeCode(typeGroupCode, typeGroupName);

            return Json(new { value = result });
        }

        /// <summary>
        /// 行业客户入账审核-审核一站式操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-审核一站式操作")]
        public async Task<IActionResult> Audit(string id,string feeType)
        {
            var updater = User.Identity.GetLoginUserName();

            var result = await _oneStopService.AuditAsync(id, feeType, updater).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-取消审核一站式操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-取消审核一站式操作")]
        public async Task<IActionResult> CancelAudit(string id, string feeType)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _oneStopService.CancelAuditAsync(id, feeType, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-一站式退回操作说明
        /// </summary>
        /// <param name="id">入账id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-退回操作说明")]
        public async Task<IActionResult> BouncedExplain(string id, string feeType, string auditStateRemarks)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _oneStopService.BouncedExplainAsync(id, feeType, auditStateRemarks, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务-查询批量重新入账选择的数据类型是否相同
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="serviceTypes">一站式类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-查询批量重新入账选择的数据类型是否相同")]
        public async Task<IActionResult> GetSelectIsTypeEqual(string[] ids, string serviceTypes)
        {
            var result = await _oneStopService.GetSelectIsTypeEqualAsync(ids, serviceTypes).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务-保险批量重新入账页面
        /// </summary>
        /// <param name="ids">id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-保险批量重新入账页面")]
        public async Task<IActionResult> OneStopInSuranceEntryBatchEdit(string ids)
        {
            var result = await _oneStopService.OneStopInSuranceEntryBatchEditAsync(ids).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 一站式服务保险入账批量重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务保险入账批量重新入账操作")]
        public async Task<IActionResult> OneStopInSuranceEntryBatchEditOperate(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopInSuranceEntryBatchEditOperate(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 一站式服务-年审批量重新入账页面
        /// </summary>
        /// <param name="ids">id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-年审批量重新入账页面")]
        public async Task<IActionResult> OneStopAnnualAuditEntryBatchEdit(string ids)
        {
            var result = await _oneStopService.OneStopAnnualAuditEntryBatchEditAsync(ids).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 一站式服务年审入账批量重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("一站式服务年审入账批量重新入账操作")]
        public async Task<IActionResult> OneStopAnnualAuditEntryBatchEditOperate(OneStopFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            filters.UserId = userId;

            var result = await _oneStopService.OneStopAnnualAuditEntryBatchEditOperate(filters).ConfigureAwait(false);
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

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "超级管理员").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return belongingbusinessIdArrayFilters;
        }
    }
}
