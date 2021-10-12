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
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.FinanceExportRecord;
using System;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 提成控制器
    /// </summary>
    [Authorize]
    [Description("提成控制器")]
    public class CommissionController : Controller
    {
        private readonly ICommissionService _commissionService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly IFinanceExportRecordService _financeexportrecordService;

        public CommissionController(ICommissionService commissionSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, IFinanceExportRecordService financeexportrecordSvc)
        {
            _commissionService = commissionSvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
            _financeexportrecordService = financeexportrecordSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("提成控制器-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var setCommissionRight = _userService.HasRightAsync(userid, "/Commission/SetCommission").Result;
            var setNoCommissionRight = _userService.HasRightAsync(userid, "/Commission/SetNoCommission").Result;
            var exportRight = _userService.HasRightAsync(userid, "/Commission/Export").Result;
            var edit = _userService.HasRightAsync(userid, "/Commission/Edit").Result;
            @ViewBag.SetCommissionRight = setCommissionRight;
            @ViewBag.SetNoCommissionRight = setNoCommissionRight;
            @ViewBag.Edit = edit;
            return View();
        }

        /// <summary>
        /// 设置提成状态为已提成
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("提成控制器-设置提成状态为已提成")]
        public async Task<IActionResult> SetCommission([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _commissionService.SetCommissionAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 设置提成状态为未提成
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("提成控制器-设置提成状态为未提成")]
        public async Task<IActionResult> SetNoCommission([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _commissionService.SetNoCommissionAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 导出提成
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<IActionResult> Export(CommissionFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BusinessIdArrayFilters businessIdArrayFilters = await FiltersClassAssignment.SetBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != businessIdArrayFilters)
                filters.BusinessIdArray = businessIdArrayFilters.BusinessIdArray;

            BatchQueryFilters batchQueryFilters = new BatchQueryFilters
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content

            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            var data = _commissionService.Export(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new FinanceExportRecordAddDto()
            {
                Creator = User.Identity.Name,
                ExportNameType = "提成"
            };
            var result = await _financeexportrecordService.AddAsync(dto);

            return Json(data);
        }

        /// <summary>
        /// 编辑提成金额页面
        /// </summary>
        /// <returns></returns>
        [Description("提成控制器--编辑提成金额页面")]
        [IgnoreRightFilter]
        public async Task<IActionResult> ShowCommissionAmount(string id)
        {
            var dto = await _commissionService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<CommissionDto, CommissionUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 编辑提成金额
        /// </summary>
        /// <returns></returns>
        [Description("提成控制器--编辑提成金额")]
        [IgnoreRightFilter]
        public async Task<IActionResult> UpdateCommissionAmount(CommissionUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _commissionService.UpdateCommissionAmount(dto, User.Identity.Name).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("提成控制器-添加")]
        public IActionResult Add()
        {
            return View(new CommissionAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("提成控制器-编辑")]
        [IgnoreRightFilter]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _commissionService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<CommissionDto, CommissionUpdateDto>(dto);
            if (null != model)
            {
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ReceivablesTimeStr = model.ReceivablesTime == null ? "" : Convert.ToDateTime(model.ReceivablesTime).ToString("yyyy-MM-dd");
                model.CollectionDateStr = model.CollectionDate == null ? "" : Convert.ToDateTime(model.CollectionDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("提成控制器-添加保存")]
        public async Task<IActionResult> Add(CommissionAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _commissionService.AddAsync(dto).ConfigureAwait(false);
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
        [Description("提成控制器-编辑保存")]
        public async Task<IActionResult> Edit(CommissionUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _commissionService.UpdateAsync(dto).ConfigureAwait(false);
                return result ? Json("ok") : Json("no");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("提成控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _commissionService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 计算扣款金额
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("提成控制器--计算扣款金额")]
        public async Task<IActionResult> CalculateDeductionAmount([FromBody] CommissionFilters filters)
        {
            decimal? deductionAmount = await _commissionService.CalculateDeductionAmount(filters).ConfigureAwait(false);
            return Json(deductionAmount);
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("提成控制器--计算金额合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] CommissionFilters filters)
        {

            BatchQueryFilters batchQueryFilters = new BatchQueryFilters
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
           
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            var result = await _commissionService.CalculateSumByFilters(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("提成控制器-搜索页面")]
        public async Task<IActionResult> GetListWithPager(CommissionFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BusinessIdArrayFilters businessIdArrayFilters = await FiltersClassAssignment.SetBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != businessIdArrayFilters)
                filters.BusinessIdArray = businessIdArrayFilters.BusinessIdArray;

            BatchQueryFilters batchQueryFilters = new BatchQueryFilters
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content

            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            var result = await _commissionService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}