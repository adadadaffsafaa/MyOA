using JC.Core.Interfaces;
using JC.Core.Interfaces.Finance;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Interfaces.OneStop;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Finance
{
    /// <summary>
    /// 行业客户入账审核
    /// </summary>
    [Authorize]
    [Description("行业客户入账审核控制器")]
    public class IndustryCustomerRecordedAuditController : Controller
    {

        private readonly IIndustryCustomerRecordedAuditService _industryCustomerRecordedAuditService;
        private readonly IOneStopService _oneStopService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IFinanceExportRecordService _financeExportRecordService;

        public IndustryCustomerRecordedAuditController(IIndustryCustomerRecordedAuditService industryCustomerRecordedAuditService, IOneStopService oneStopService, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService, IFinanceExportRecordService financeExportRecordSvc)
        {
            _industryCustomerRecordedAuditService = industryCustomerRecordedAuditService;
            _oneStopService = oneStopService;
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
            _financeExportRecordService = financeExportRecordSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("行业客户入账审核-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var auditRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/Audit").Result;
            var cancelAuditRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/CancelAudit").Result;
            var bouncedRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/Bounced").Result;
            var exportRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/ExportExcel").Result;
            var batchCancelCheckRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecordedAudit/BatchCancelCheck").Result;
            @ViewBag.AuditRight = auditRight;
            @ViewBag.CancelAuditRight = cancelAuditRight;
            @ViewBag.BouncedRight = bouncedRight;
            @ViewBag.ExportRight = exportRight;
            @ViewBag.BatchCancelCheckRight = batchCancelCheckRight;
            return View();
        }

        /// <summary>
        /// 新装列表页
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器--列表页")]
        public async Task<IActionResult> InstallPaymentPage(RecordEntryDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var entry = _userService.HasRightAsync(userid, "/InstallPayment/Entry").Result;
            var selectRight = _userService.HasRightAsync(userid, "/InstallPayment/Select").Result;
            var editRight = _userService.HasRightAsync(userid, "/InstallPayment/Edit").Result;
            var checkRight = _userService.HasRightAsync(userid, "/InstallPayment/Check").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/InstallPayment/CancelCheck").Result;
            var batchCheckRight = _userService.HasRightAsync(userid, "/InstallPayment/BatchCheck").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/InstallPayment/ImportExcel").Result;
            var batchCancelCheck = _userService.HasRightAsync(userid, "/InstallPayment/BatchCancelCheck").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/InstallPayment/Delete").Result;
            var batchEdit = _userService.HasRightAsync(userid, "/InstallPayment/BatchEdit").Result;
            var batchMarketFee = _userService.HasRightAsync(userid, "/InstallPayment/BatchMarketFee").Result;
            @ViewBag.Entry = entry;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            @ViewBag.BatchCheckRight = batchCheckRight;
            @ViewBag.ImportExcel = ImportExcel;
            @ViewBag.BatchCancelCheck = batchCancelCheck;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.BatchEdit = batchEdit;
            @ViewBag.BatchMarketFee = batchMarketFee;

            var result = await _industryCustomerRecordedAuditService.GetInstallPaymentDataGenerateNumberIsError(dto.CarSum, dto.Id).ConfigureAwait(false);

            dto.DataGenerateNumberIsError = result;

            return View(dto);
        }

        /// <summary>
        /// 服务费列表页
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器--列表页")]
        public async Task<IActionResult> ServiceFeeRecordsPage(RecordEntryDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Select").Result;
            var batchRight = _userService.HasRightAsync(userid, "/BatchMarketFee/Batch").Result;
            var checkRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Check").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelCheck").Result;
            var batchCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchCheck").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/ServiceFeeRecords/ImportExcel").Result;
            var cancelEntry = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelEntry").Result;
            var batchCancelCheck = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchCancelCheck").Result;
            var batchEdit = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchEdit").Result;
            @ViewBag.CancelEntry = cancelEntry;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchRight = batchRight;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            @ViewBag.BatchCheckRight = batchCheckRight;
            @ViewBag.ImportExcel = ImportExcel;
            @ViewBag.BatchCancelCheck = batchCancelCheck;
            @ViewBag.BatchEdit = batchEdit;

            var result = await _industryCustomerRecordedAuditService.GetServiceFeeRecordsDataGenerateNumberIsError(dto.CarSum,dto.Id).ConfigureAwait(false);

            dto.DataGenerateNumberIsError = result;

            return View(dto);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerRecordedFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _industryCustomerRecordedAuditService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户入账审核-审核操作")]
        public async Task<IActionResult> Audit(string industryCustomerAccountId)
        {
            var updater= User.Identity.GetLoginUserName();
            
            var result = await _industryCustomerRecordedAuditService.AuditAsync(industryCustomerAccountId, updater).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户入账审核-取消审核操作")]
        public async Task<IActionResult> CancelAudit(string industryCustomerAccountId)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _industryCustomerRecordedAuditService.CancelAuditAsync(industryCustomerAccountId, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="gpsDataListStr">要审核的gps数据</param>
        /// <param name="oneStopDataListStr">要审核的一站式数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-批量审核")]
        public async Task<IActionResult> BatchAudit(string gpsDataListStr, string oneStopDataListStr)
        {
            var result = true;

            var updater = User.Identity.GetLoginUserName();

            if (gpsDataListStr != "[]") {
                //Gps信息数组
                var gpsDataList = JsonConvert.DeserializeObject<List<IndustryCustomerRecordedFilters>>(gpsDataListStr);

                result = await _industryCustomerRecordedAuditService.BatchAuditArray(gpsDataList, updater).ConfigureAwait(false);
            }

            if(oneStopDataListStr != "[]")
            {
                //一站式信息数组
                var oneStopDataList = JsonConvert.DeserializeObject<List<IndustryCustomerRecordedFilters>>(oneStopDataListStr);

                result = await _oneStopService.BatchAuditArray(oneStopDataList, updater).ConfigureAwait(false);
            }

            return Json(result);
        }

        /// <summary>
        /// 行业客户入账审核-退回操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        [Description("行业客户入账审核-退回操作")]
        public IActionResult Bounced(string id,string feeType, string industryCustomerAccountId)
        {
            IndustryCustomerMessageDto result = new();
            result.Id = id;
            result.FeeType = feeType;
            result.IndustryCustomerAccountId = industryCustomerAccountId;
            return View(result);
        }

        /// <summary>
        /// 行业客户入账审核-退回操作说明
        /// </summary>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户入账审核-退回操作说明")]
        public async Task<IActionResult> BouncedExplain(string auditStateRemarks,string industryCustomerAccountId)
        {
            var updater = User.Identity.GetLoginUserName();
            var result = await _industryCustomerRecordedAuditService.BouncedExplainAsync(auditStateRemarks, industryCustomerAccountId, updater).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<IActionResult> ExportExcel(IndustryCustomerRecordedFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _industryCustomerRecordedAuditService.ExportExcel(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "行业客户入账审核"
            };

            await _financeExportRecordService.AddAsync(dto);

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
        /// 查询当前登录业务员的所属业务员组id集合
        /// </summary>
        /// <param name="filters">行业客户记录过滤类</param>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters(IndustryCustomerRecordedFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return belongingbusinessIdArrayFilters;
        }
    }
}
