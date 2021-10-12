using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.FinanceOtherTask;
using JC.Core.Models.FinanceOtherTask;
using JC.Core.Models.Filters.FinanceOtherTask;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using JC.Core.Models.Entity;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.CoreInterfaces;
using JC.Core.Interfaces;
using System.ComponentModel;
using System;

namespace JC.Core.Web.FinanceOtherTask.Controllers
{
    /// <summary>
    /// 其他任务控制器
    /// </summary>
    [Authorize]
    [Description("其他任务控制器")]
    public class FinanceOtherTaskController : Controller
    {
        private readonly IFinanceOtherTaskService _financeothertaskService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly IFinanceExportRecordService _financeexportrecordService;


        public FinanceOtherTaskController(IFinanceOtherTaskService financeothertaskSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, IFinanceExportRecordService financeexportrecordSvc)
        {
            _financeothertaskService = financeothertaskSvc;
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
        [Description("其他任务控制器--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/FinanceOtherTask/Select").Result;
            var handleRight = _userService.HasRightAsync(userid, "/FinanceOtherTask/Handle").Result;
            var cancelHandleRight = _userService.HasRightAsync(userid, "/FinanceOtherTask/CancelHandle").Result;
            var dataLogRight = _userService.HasRightAsync(userid, "/FinanceOtherTask/DataLog").Result;
            var importExcelRight = _userService.HasRightAsync(userid, "/FinanceOtherTask/ImportExcel").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.HandleRight = handleRight;
            @ViewBag.CancelHandleRight = cancelHandleRight;
            @ViewBag.DataLogRight = dataLogRight;
            @ViewBag.ImportExcelRight = importExcelRight;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("其他任务控制器--添加")]
        public IActionResult Add()
        {
            return View(new FinanceOtherTaskAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("其他任务控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _financeothertaskService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<FinanceOtherTaskDto, FinanceOtherTaskUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("其他任务控制器--添加保存")]
        public async Task<IActionResult> Add(FinanceOtherTaskAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _financeothertaskService.AddAsync(dto).ConfigureAwait(false);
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
        [Description("其他任务控制器--编辑保存")]
        public async Task<IActionResult> Edit(FinanceOtherTaskUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _financeothertaskService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("其他任务控制器--删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _financeothertaskService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("其他任务控制器-查看")]
        public async Task<IActionResult> Select(string id,string IsHide)
        {
            var dto = await _financeothertaskService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<FinanceOtherTaskDto, FinanceOtherTaskUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.IsHide = IsHide;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.LastPayDateStr = model.LastPayDate == null ? "" : Convert.ToDateTime(model.LastPayDate).ToString("yyyy-MM-dd");
                model.UseStateDateStr = model.UseStateDate == null ? "" : Convert.ToDateTime(model.UseStateDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <returns></returns>
        [Description("其他任务控制器-处理")]
        public async Task<IActionResult> Handle([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _financeothertaskService.HandleAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 取消处理
        /// </summary>
        /// <returns></returns>
        [Description("其他任务控制器-取消处理")]
        public async Task<IActionResult> CancelHandle([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _financeothertaskService.CancelHandleAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("其他任务控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(FinanceOtherTaskFilters filters)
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
            var result = await _financeothertaskService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(FinanceOtherTaskFilters filters)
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

            var data = await _financeothertaskService.ImportExcel(filters).ConfigureAwait(false);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new FinanceExportRecordAddDto()
            {
                Creator = User.Identity.Name,
                ExportNameType = "其他任务"
            };
            var result = await _financeexportrecordService.AddAsync(dto).ConfigureAwait(false);

            return Json(data);
        }
    }
}