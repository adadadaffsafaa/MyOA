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
using JC.Core.Data;
using System.Linq;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Interfaces.FinanceExportRecord;
using System.Text.RegularExpressions;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 新装挂账控制器
    /// </summary>
    [Authorize]
    [Description("新装挂账控制器")]
    public class InstallAccountController : Controller
    {
        private readonly IInstallAccountService _installAccountService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IFinanceExportRecordService _financeExportRecordService;

        public InstallAccountController(IInstallAccountService installAccountSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, MySQLContext context, IFinanceExportRecordService financeExportRecordSvc)
        {
            _installAccountService = installAccountSvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
            _context = context;
            _financeExportRecordService = financeExportRecordSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("新装挂账控制器--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var AddRight = _userService.HasRightAsync(userid, "/InstallAccount/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/InstallAccount/Edit").Result;
            var editMarketFee = _userService.HasRightAsync(userid, "/InstallAccount/EditMarketFee").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/InstallAccount/Delete").Result;
            var selectRight = _userService.HasRightAsync(userid, "/InstallAccount/Select").Result;
            var batchPaymentRight = _userService.HasRightAsync(userid, "/InstallBatchPayment/BatchPayment").Result;
            var dataLogRight = _userService.HasRightAsync(userid, "/InstallAccount/DataLog").Result;
            var entryRight = _userService.HasRightAsync(userid, "/InstallAccount/NewInstallEntry").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/InstallAccount/ImportExcel").Result;
            var removeAccountRight = _userService.HasRightAsync(userid, "/InstallAccount/RemoveAccount").Result;
            @ViewBag.AddRight = AddRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.EditMarketFee = editMarketFee;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchPaymentRight = batchPaymentRight;
            @ViewBag.DataLogRight = dataLogRight;
            @ViewBag.EntryRight = entryRight;
            @ViewBag.ImportExcel = ImportExcel;
            @ViewBag.RemoveAccountRight = removeAccountRight;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("新装挂账控制器--添加")]
        public IActionResult Add()
        {
            return View(new InstallAccountAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装挂账控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _installAccountService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallAccountDto, InstallAccountUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 编辑市场费
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装挂账控制器--编辑市场费")]
        public async Task<IActionResult> EditMarketFee(string id)
        {
            var dto = await _installAccountService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallAccountDto, InstallAccountUpdateDto>(dto);
            if (model.PaymentState == "部分回款" || model.PaymentState == "已回款")
                return Json("该挂账" + model.PaymentState + ",不能再编辑市场费，如果一定要编辑市场费，请先取消入账，再编辑市场费！");
            return View(model);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("新装挂账控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _installAccountService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallAccountDto, InstallAccountUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装挂账控制器--添加保存")]
        public async Task<IActionResult> Add(InstallAccountAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.Creator = User.Identity.Name;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _installAccountService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return Json(result);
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
        [Description("新装挂账控制器--编辑保存")]
        public async Task<IActionResult> Edit(InstallAccountUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _installAccountService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑市场费
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装挂账控制器--编辑市场费保存")]
        public async Task<IActionResult> EditMarketFee(InstallAccountUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _installAccountService.UpdateMarketFeeAsync(dto).ConfigureAwait(false);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("新装挂账控制器--删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installAccountService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 检测是否存在已回款数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装挂账控制器--检测是否存在已回款数据")]
        public async Task<IActionResult> IsAbsentStopCollectionData(string[] ids)
        {
            var result = await _installAccountService.IsAbsentStopCollectionDataAsync(ids).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 取消挂账
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装挂账控制器--取消挂账")]
        public async Task<IActionResult> RemoveAccount(string ids)
        {
            var result = await _installAccountService.GetCarMessageAsync(ids).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 取消挂账
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("新装挂账控制器--取消挂账")]
        public async Task<IActionResult> RemoveAccount(string ids, string remarks)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _installAccountService.RemoveAccountAsync(ids, userName, remarks).ConfigureAwait(false);
            
            return Json(result);
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装挂账控制器--计算金额合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] InstallAccountFilters filters)
        {
            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            await InitFilters(filters).ConfigureAwait(false);

            var result = await _installAccountService.CalculateSumByFilters(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 录入“市场费”后，提成要重新计算；提成金额=（入账金额-市场费 ）*原来公式
        /// </summary>
        /// <returns></returns>
        public decimal? GetCommission(InstallAccountUpdateDto dto)
        {
            //【待商讨后另计算提成...】
            var entities = _context.InstallAccount.Where(item => !item.IsDeleted && item.Id == dto.Id);
            return 1;
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装挂账控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(InstallAccountFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _installAccountService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(InstallAccountFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _installAccountService.ImportExcel(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "新装入账"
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
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(InstallAccountFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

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
    }
}