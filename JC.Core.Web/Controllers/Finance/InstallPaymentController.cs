using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using System.ComponentModel;
using JC.CoreInterfaces;
using System;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Interfaces.FinanceExportRecord;
using System.Linq;
using System.Text.RegularExpressions;
using JC.Core.Interfaces.Finance;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 新装回款控制器
    /// </summary>
    [Authorize]
    [Description("新装回款控制器")]
    public class InstallPaymentController : Controller
    {
        private readonly IInstallPaymentService _installPaymentService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly IFinanceExportRecordService _financeExportRecordService;
        private readonly ICollectionService _collectionService;

        public InstallPaymentController(IInstallPaymentService installPaymentSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, IFinanceExportRecordService financeExportRecordSvc, ICollectionService collectionService)
        {
            _installPaymentService = installPaymentSvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
            _financeExportRecordService = financeExportRecordSvc;
            _collectionService = collectionService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var entry = _userService.HasRightAsync(userid, "/InstallPayment/Entry").Result;
            var selectRight = _userService.HasRightAsync(userid, "/InstallPayment/Select").Result;
            var editRight = _userService.HasRightAsync(userid, "/InstallPayment/Edit").Result;
            var checkRight = _userService.HasRightAsync(userid, "/InstallPayment/Check").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/InstallPayment/CancelCheck").Result;
            var batchCheckRight = _userService.HasRightAsync(userid, "/InstallPayment/BatchCheck").Result;
            var importExcel = _userService.HasRightAsync(userid, "/InstallPayment/ImportExcel").Result;
            var batchCancelCheck = _userService.HasRightAsync(userid, "/InstallPayment/BatchCancelCheck").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/InstallPayment/Delete").Result;
            var batchEdit = _userService.HasRightAsync(userid, "/InstallPayment/BatchEdit").Result;
            var batchMarketFee = _userService.HasRightAsync(userid, "/InstallPayment/BatchMarketFee").Result;
            var syncData = _userService.HasRightAsync(userid, "/InstallPayment/SyncInstallPaymentDataToCollection").Result;
            @ViewBag.Entry = entry;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            @ViewBag.BatchCheckRight = batchCheckRight;
            @ViewBag.ImportExcel = importExcel;
            @ViewBag.BatchCancelCheck = batchCancelCheck;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.BatchEdit = batchEdit;
            @ViewBag.BatchMarketFee = batchMarketFee;
            @ViewBag.SyncData = syncData;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器--添加")]
        public IActionResult Add()
        {
            return View(new InstallPaymentAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装回款控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _installPaymentService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallPaymentDto, InstallPaymentUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.EntryBusinessExt = model.EntryBusiness;
                model.FirstSignerExt = model.FirstSigner;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.EntryDateStr = model.EntryDate == null ? "" : Convert.ToDateTime(model.EntryDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 添加编辑
        /// </summary>
        /// <returns></returns>
        [Description("新装回款记录控制器--添加编辑")]
        [IgnoreRightFilter]
        public IActionResult AddEdit()
        {
            return View(new InstallPaymentUpdateDto());
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <returns></returns>
        [Description("新装回款记录控制器-批量编辑")]
        [IgnoreRightFilter]
        public async Task<IActionResult> BatchEdit([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var installPaymentList = await _installPaymentService.InstallPaymentList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var installPaymentList = await _installPaymentService.InstallCollectionList(ids).ConfigureAwait(false);
                #endregion
                if (null != installPaymentList && installPaymentList.Count > 0)
                {
                    if (installPaymentList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = _installPaymentService.BatchEdit(ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款记录控制器--批量编辑保存")]
        [IgnoreRightFilter]
        public async Task<IActionResult> SaveBatchEdit(InstallPaymentUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = new JsonResultModel<bool>();
                dto.EntryBusiness = dto.EntryBusinessExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                result.flag = await _installPaymentService.BatchEditAsync(dto).ConfigureAwait(false);
                if (result.flag)
                    return Json(result.flag);
            }
            return View(dto);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _installPaymentService.FindAsync(id).ConfigureAwait(false);

            var model = _mapper.Map<InstallPaymentDto, InstallPaymentUpdateDto>(dto);
            if (null != model)
            {
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.EntryDateStr = model.EntryDate == null ? "" : Convert.ToDateTime(model.EntryDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款控制器--添加保存")]
        public async Task<IActionResult> Add(InstallPaymentAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _installPaymentService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款控制器--编辑保存")]
        public async Task<IActionResult> Edit(InstallPaymentUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.EntryBusiness = dto.EntryBusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _installPaymentService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 单条取消入账
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("新装回款控制器-单条取消入账")]
        public async Task<IActionResult> CancelEntry([FromBody] string id)
        {
            var result = new JsonResultModel<bool>();
            if (id != null)
            {
                result.flag = await _installPaymentService.CancelEntryAsync(id, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("新装回款控制器--删除")]
        [IgnoreRightFilter]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installPaymentService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-批量审核")]
        public async Task<IActionResult> BatchCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var installPaymentList = await _installPaymentService.InstallPaymentList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var installPaymentList = await _installPaymentService.InstallCollectionList(ids).ConfigureAwait(false);
                #endregion
                if (null != installPaymentList && installPaymentList.Count > 0)
                {
                    if (installPaymentList.Where(x => x.CheckStatus == "已审核").AnyOne())
                        return Json("存在已审核的数据");
                    if (installPaymentList.Where(x => string.IsNullOrEmpty(x.CostomerUnit)).AnyOne())
                        return Json("客户单位名称不能为空");
                    if (installPaymentList.Where(x => string.IsNullOrEmpty(x.CarNum)).AnyOne())
                        return Json("车牌号不能为空");
                    if (installPaymentList.Where(x => string.IsNullOrEmpty(x.Business)).AnyOne())
                        return Json("安装业务员不能为空");
                    if (installPaymentList.Where(x => string.IsNullOrEmpty(x.EntryBusiness)).AnyOne())
                        return Json("入账业务员不能为空");
                    if (installPaymentList.Where(x => string.IsNullOrEmpty(x.DepartmentName)).AnyOne())
                        return Json("部门不能为空");
                    if (installPaymentList.Where(x => x.FirstSigningTime == null).AnyOne())
                        return Json("第一签约时间不能为空");
                    if (installPaymentList.Where(x => x.InstallDate == null).AnyOne())
                        return Json("安装日期不能为空");
                    if (installPaymentList.Where(x => x.InstallFee == null).AnyOne())
                        return Json("安装费不能为空");
                    if (installPaymentList.Where(x => x.NextTimePayDate == null).AnyOne())
                        return Json("下次缴费时间不能为空");
                    if (installPaymentList.Where(x => x.EntryAmount == 0).AnyOne())
                        return Json("入账金额不能为空");
                    if (installPaymentList.Where(x => x.EntryDate == null).AnyOne())
                        return Json("入账时间不能为空");

                }
                result.flag = await _installPaymentService.BatchCheckAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-单条审核")]
        public async Task<IActionResult> Check([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installPaymentService.CheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 批量取消审核
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-批量取消审核")]
        [IgnoreRightFilter]
        public async Task<IActionResult> BatchCancelCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                var installpaymentList = await _installPaymentService.InstallPaymentList(ids).ConfigureAwait(false);
                if (null != installpaymentList && installpaymentList.Count > 0)
                {
                    if (installpaymentList.Where(x => x.CheckStatus != "已审核").AnyOne())
                    {
                        return Json("存在未审核的数据");
                    }
                }

                result.flag = await _installPaymentService.BatchCancelCheckAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-单条取消审核")]
        public async Task<IActionResult> CancelCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installPaymentService.CancelCheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装回款控制器--计算金额合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] InstallPaymentFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _installPaymentService.CalculateSumByFilters(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装回款控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(InstallPaymentFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _installPaymentService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(InstallPaymentFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var data = await _installPaymentService.ImportExcel(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "新装回款查询"
            };

            await _financeExportRecordService.AddAsync(dto);

            return Json(data);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(InstallPaymentFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            if (!flag)
            {
                if (groupId == null)
                {
                    string[] userIdArr = new string[1];
                    userIdArr[0] = userId;
                    filters.BusinessIdArray = userIdArr;
                }
                else
                {
                    filters.BusinessIdArray = await _userService.FindGroupUsersByUserId(userId).ConfigureAwait(false);
                }
            }

            if (!string.IsNullOrEmpty(filters.Separator) && !string.IsNullOrEmpty(filters.Content))
            {
                var field = filters.Field;
                var separator = filters.Separator;
                var content = filters.Content;
                if (field == "车牌")
                {
                    content = content.Substring(1, content.Length - 1);
                    string[] sArray = content.Split(separator);
                    filters.CarNumArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.CarNumArray[i] = separator + sArray[i];
                    }
                }
                else
                {
                    int n = Convert.ToInt32(separator);
                    if (n > 0)
                        filters.TerminalIDArray = (string[])StringExtension.GetSeparateSubString(content, n).ToArray(typeof(string));
                }
            }
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-单条取消审核查询")]
        public async Task<IActionResult> BackCheck(string id)
        {
            var model = await _installPaymentService.FindUpdateDtoAsync(id).ConfigureAwait(false);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.EntryBusinessExt = model.EntryBusiness;
                model.FirstSignerExt = model.FirstSigner;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.EntryDateStr = model.EntryDate == null ? "" : Convert.ToDateTime(model.EntryDate).ToString("yyyy-MM-dd");
                model.OldNextTimePayDateStr = model.OldNextTimePayDate == null ? "" : Convert.ToDateTime(model.OldNextTimePayDate).ToString("yyyy-MM-dd");
                model.OldLastPayDateStr = model.OldLastPayDate == null ? "" : Convert.ToDateTime(model.OldLastPayDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装回款控制器--单条取消审核")]
        public async Task<IActionResult> BackCheck(InstallPaymentUpdateDto dto)
        {
            var result = new JsonResultModel<bool>();
            if (ModelState.IsValid)
            {
                result.flag = await _installPaymentService.BackCheckAsync(dto, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("on");
        }

        /// <summary>
        /// 同步新装回款表数据到回款表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SyncInstallPaymentDataToCollection()
        {
            var result = new JsonResultModel<bool>
            {
                flag = await _collectionService.SyncInstallPaymentDataToCollection()
            };
            return result.flag ? Json("ok") : Json("on");
        }

        /// <summary>
        /// 入账日期和本次应缴费日期对比
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("服务费收款记录控制器--入账日期和本次应缴费日期对比")]
        public async Task<IActionResult> EntryDateAndThisTimePayDateContrast([FromBody] string id)
        {
            var result = await _installPaymentService.EntryDateAndThisTimePayDateContrastAsync(id);

            return Json(result);
        }
    }
}