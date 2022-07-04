using System;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using System.ComponentModel;
using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.FinanceExportRecord;
using JC.CoreInterfaces;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 入账查询控制器
    /// </summary>
    [Description("入账查询控制器")]
    [Authorize]
    public class SelectEntryController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ISelectEntryService _SelectEntryService;
        private readonly IFinanceExportRecordService _financeexportrecordService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public SelectEntryController(IMapper mapper, ISelectEntryService SelectEntrySvc, IFinanceExportRecordService financeexportrecordSvc, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _mapper = mapper;
            _SelectEntryService = SelectEntrySvc;
            _financeexportrecordService = financeexportrecordSvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("入账查询控制器-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var Select = _userService.HasRightAsync(userid, "/SelectEntry/Select").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/SelectEntry/ImportExcel").Result;

            @ViewBag.Select = Select;
            @ViewBag.ImportExcel = ImportExcel;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入账查询控制器-搜索页面")]
        public async Task<IActionResult> GetListWithPager(SelectEntryFilters filters)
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
            var result = await _SelectEntryService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(SelectEntryFilters filters)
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
            string fileName = $"入账查询-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";

            var result = await _SelectEntryService.ImportExcel(filters, fileName, User.Identity.Name);

            if (result)
            {
                //往财务导出记录表添加记录
                FinanceExportRecordAddDto dto = new()
                {
                    Creator = User.Identity.Name,
                    ExportNameType = "入账查询"
                };

                await _financeexportrecordService.AddAsync(dto);
            }

            return result ? Json(fileName) : Json("");
        }
    }
}