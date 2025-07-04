using JC.Core.Data.Entity.Customer;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 行业客户入账控制器
    /// </summary>
    [Authorize]
    [Description("行业客户入账控制器")]
    public class IndustryCustomerRecordedController : Controller
    {
        private readonly IIndustryCustomerRecordedService _industryCustomerRecordedService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public IndustryCustomerRecordedController(IIndustryCustomerRecordedService industryCustomerRecordedService, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _industryCustomerRecordedService = industryCustomerRecordedService;
            _userService = userService;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("行业客户信息-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecorded/Select").Result;
            var entryRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecorded/Entry").Result;
            var cancelEntryRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecorded/CancelEntry").Result;
            var editFiledRight = _userService.HasRightAsync(userid, "/IndustryCustomerRecorded/EditFiled").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.EntryRight = entryRight;
            @ViewBag.CancelEntryRight = cancelEntryRight;
            @ViewBag.EditFiledRight = editFiledRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerRecordedFilters filters)
        {
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters().ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            string userId = User.Identity.GetLoginUserId();
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            var result = await _industryCustomerRecordedService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ExportExcel(IndustryCustomerRecordedFilters filters)
        {
            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters().ConfigureAwait(false);
            string userId = User.Identity.GetLoginUserId();
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            var result = await _industryCustomerRecordedService.ExportExcel(filters);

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
        /// 查看付款申请
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户信息-查看付款申请")]
        public IActionResult Select(string id)
        {
            var result = _industryCustomerRecordedService.SearchPaymentFiled(id);
            return View(result);
        }

        /// <summary>
        /// 查询付款信息车辆信息
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-查询付款信息车辆信息")]
        public IActionResult GetListSelect(string industryCustomerAccountId)
        {
            var result = _industryCustomerRecordedService.GetPaymentFiledList(industryCustomerAccountId);
            return Json(result);
        }

        [IgnoreRightFilter]
        [Description("添加付款车辆信息页面")]
        public IActionResult Add(IndustryCustomerMessageEditFilters dto)
        {
            var result = _industryCustomerRecordedService.GetAdd(dto);

            return View(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户信息-编辑")]
        public IActionResult EditFiled(string id)
        {
            var result = _industryCustomerRecordedService.SearchEditFiled(id);
            result.BusinessContacts = User.Identity.GetLoginUserName();
            return View(result);
        }

        /// <summary>
        /// 编辑车辆付款申请页面"
        /// </summary>
        /// <param name="dto">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("编辑车辆付款申请页面")]
        public IActionResult Edit(IndustryCustomerRecordedEditFiledDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// 返回编辑付款申请页面的信息
        /// </summary>
        /// <param name="dto">前端参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("返回编辑付款申请页面的信息")]
        public IActionResult GetEdit(IndustryCustomerRecordedEditFiledDto dto)
        {
            return Json(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户入账-删除")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _industryCustomerRecordedService.DeleteEntry(id, User.Identity.Name);
            return Json(result);
        }

        /// <summary>
        /// 入账
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [Description("行业客户信息-入账")]
        public IActionResult Entry(string id)
        {
            var result = _industryCustomerRecordedService.SearchRecorded(id);
            result.EntryTime = DateTime.Now.ToString("yyyy-MM-dd");
            result.EntryBusiness = User.Identity.GetLoginUserName();
            result.EntryBusinessId = User.Identity.GetLoginUserId();
            result.RealityCollectionPeople = User.Identity.GetLoginUserName();
            result.RealityCollectionPeopleId = User.Identity.GetLoginUserId();
            return View(result);
        }

        /// <summary>
        /// 取消入账
        /// </summary>
        /// <param name="industryCustomerAccountId">行业入账id</param>
        /// <returns></returns>
        [Description("行业客户信息-取消入账")]
        public async Task<IActionResult> CancelEntry(string industryCustomerAccountId)
        {
            string updater = User.Identity.GetLoginUserName();
            var result = await _industryCustomerRecordedService.CancelEntry(industryCustomerAccountId, updater);
            return Json(result);
        }

        /// <summary>
        /// 返回付款申请的车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("行业客户信息-返回付款申请的车辆信息")]
        [IgnoreRightFilter]
        public IActionResult GetCarFiled(IndustryCustomerMessageEditFilters filters)
        {
            var result = _industryCustomerRecordedService.FindFiledCar(filters);
            foreach (var item in result)
            {
                item.BusinessContacts = User.Identity.GetLoginUserName();
            }
            return Json(result);
        }

        /// <summary>
        /// 生成付款申请
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-生成付款申请")]
        public IActionResult PayFiled()
        {
            return View();
        }

        /// <summary>
        /// 接收前端数组
        /// </summary>
        /// <param name="allArray">前端车辆信息数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-接收前端数组")]
        public async Task<IActionResult> Array(string allArray, string industryCustomerAccountId)
        {
            var result = true;
            if (allArray != "null")
            {
                //客户信息数组
                var customerArray = JsonConvert.DeserializeObject<List<IndustryCustomerMessageEntity>>(allArray);

                foreach (var item in customerArray)
                {
                    item.Creator = User.Identity.GetLoginUserName();
                }
                result = await _industryCustomerRecordedService.StorageCustomerArray(customerArray, industryCustomerAccountId);
            }
            return Json(result);
        }

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="allArray">前端车辆信息数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-下载付款申请单")]
        public IActionResult Download(string allArray, string industryCustomerAccountId, bool isDownloadSelfMadeNumber)
        {
            string fileName = $"付款申请单-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            List<IndustryCustomerMessageEntity> customerArray = null;
            if (allArray != null)
            {
                customerArray = JsonConvert.DeserializeObject<List<IndustryCustomerMessageEntity>>(allArray);
            }
            var result = _industryCustomerRecordedService.DownloadApplicationForm(customerArray, industryCustomerAccountId, fileName, isDownloadSelfMadeNumber);
            return result ? Json(fileName) : Json("");
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-批量查询")]
        public IActionResult BatchQuery()
        {
            return View(new IndustryCustomerMessageEditFilters());
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-编辑操作")]
        public async Task<IActionResult> EditPage(IndustryCustomerMessageEditFilters filters)
        {
            var result = await _industryCustomerRecordedService.FindReviseCar(filters).ConfigureAwait(false);
            return View(result);
        }

        /// <summary>
        /// 批量编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-批量编辑操作")]
        public IActionResult AllEditPage(IndustryCustomerMessageEditFilters filters)
        {
            /* var result = await _industryCustomerMessageService.FindAllReviseCar(filters).ConfigureAwait(false);*/
            return View(filters);
        }

        /// <summary>
        /// 预览
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-预览")]
        public IActionResult Preview(IndustryCustomerMessageEditFilters filters)
        {
            return View(filters);
        }

        /// <summary>
        /// 确认客户信息入账
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-确认客户信息入账")]
        public async Task<IActionResult> CustomerEntry(IndustryCustomerRecordedFilters filters)
        {
            var loginUserName = User.Identity.GetLoginUserName();
            filters.Updater = loginUserName;
            filters.Creator = loginUserName;
            var result = await _industryCustomerRecordedService.StorageCustomerEntryMessage(filters);
            return Json(result);
        }

        /// <summary>
        /// 查询行业客户入账明细集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-查询行业客户入账明细集合")]
        public async Task<IActionResult> GetRecordedDetailsList(IndustryCustomerRecordedFilters filters)
        {
            var result = await _industryCustomerRecordedService.GetRecordedDetailsList(filters);
            return Json(result);
        }

        /// <summary>
        /// 查询当前登录业务员的所属业务员组id
        /// </summary>
        /// <returns></returns>
        private async Task<BelongingBusinessIdArrayFilters> InitFilters()
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            return belongingbusinessIdArrayFilters;
        }
    }
}
