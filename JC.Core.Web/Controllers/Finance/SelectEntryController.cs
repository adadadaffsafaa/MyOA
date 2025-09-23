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
using JC.Core.Models.Finance;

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
        private readonly ISelectEntryService _selectEntryService;
        private readonly IFinanceExportRecordService _financeExportRecordService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public SelectEntryController(IMapper mapper, ISelectEntryService selectEntrySvc, IFinanceExportRecordService financeExportRecordSvc, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _mapper = mapper;
            _selectEntryService = selectEntrySvc;
            _financeExportRecordService = financeExportRecordSvc;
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
            var importExcel = _userService.HasRightAsync(userid, "/SelectEntry/ImportExcel").Result;

            @ViewBag.Select = Select;
            @ViewBag.ImportExcel = importExcel;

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
            await InitFilters(filters).ConfigureAwait(false);
            #region 使用回款表后，需要删掉的
            var result = await _selectEntryService.SearchAsync(filters).ConfigureAwait(false);
            #endregion
            #region 使用回款表后，需要走的逻辑
            //var result = await _selectEntryService.SearchEntryDataAsync(filters).ConfigureAwait(false);
            #endregion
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
            await InitFilters(filters).ConfigureAwait(false);

            string fileName = $"入账查询-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            #region 使用回款表后，需要删掉的
            var result = await _selectEntryService.ImportExcel(filters, fileName, User.Identity.Name);
            #endregion
            #region 使用回款表后，需要走的逻辑
            // var result = await _selectEntryService.ExportExcel(filters, fileName, User.Identity.Name);
            #endregion

            if (result)
            {
                //往财务导出记录表添加记录
                FinanceExportRecordAddDto dto = new()
                {
                    Creator = User.Identity.Name,
                    ExportNameType = "入账查询"
                };

                await _financeExportRecordService.AddAsync(dto);
            }

            return result ? Json(fileName) : Json("");
        }


        /// <summary>
        /// 查看历史入账页面
        /// </summary>
        /// <param name="basicInformationId">基础资料id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectHistoryEntryRecordPage(string basicInformationId)
        {
            SelectEntryDto dto = new();
            dto.BasicInformationId = basicInformationId;

            return View(dto);
        }

        /// <summary>
        /// 初始化查询参数类
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private async Task InitFilters(SelectEntryFilters filters)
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