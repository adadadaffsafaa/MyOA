using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure.Enums;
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
    /// 行业客户信息控制器
    /// </summary>
    [Authorize]
    [Description("行业客户信息控制器")]
    public class IndustryCustomerMessageController : Controller
    {
        private readonly IIndustryCustomerMessageService _industryCustomerMessageService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public IndustryCustomerMessageController(IIndustryCustomerMessageService industryCustomerMessageService, IUserService userService, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _industryCustomerMessageService = industryCustomerMessageService;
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
            var selectRight = _userService.HasRightAsync(userid, "/IndustryCustomerMessage/Select").Result;
            var typeSelectRight = _userService.HasRightAsync(userid, "/IndustryCustomerMessage/TypeSelect").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.TypeSelectRight = typeSelectRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(IndustryCustomerMessageFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            //获取到所属业务员组id
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await InitFilters().ConfigureAwait(false);

            //将获取到所属业务员组id赋值给所属业务员数组
            filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;
            if (filters.CarType == "个人车辆")
            {
                var result = await _industryCustomerMessageService.PersonalSearchAsync(filters).ConfigureAwait(false);
                return Json(result);
            }
            else
            {
                var result = await _industryCustomerMessageService.SearchAsync(filters).ConfigureAwait(false);
                return Json(result);
            }
        }

        /// <summary>
        /// 查看车辆明细数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-查看车辆明细数据")]
        public IActionResult GetBasicInformation(IndustryCustomerMessageEditFilters filters)
        {
            BatchFilters(filters);

            var result = _industryCustomerMessageService.FindAsync(filters);

            return Json(result);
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
        /// 生成付款申请
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-生成付款申请")]
        public IActionResult PayFiled(IndustryCustomerMessageDto Dto)
        {
            return View(Dto);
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
            //客户信息数组
            var customerArray = JsonConvert.DeserializeObject<List<IndustryCustomerMessageEntity>>(allArray);
            foreach (var item in customerArray)
            {
                item.Creator = User.Identity.GetLoginUserName();
                item.CreateDateTime = DateTime.Now;
                item.BasicinformationId = item.Id;
                item.Id = Guid.NewGuid().ToString("N");
                item.EntryAuditState = "未入账";
                item.DataSource = DataSourceType.PC;
                item.IndustryCustomerAccountId = industryCustomerAccountId;
            }
            var result = await _industryCustomerMessageService.StorageCustomerArray(customerArray).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 添加付款的车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-添加付款的车辆信息")]
        public async Task<IActionResult> AddSelectedCar(IndustryCustomerMessageEditFilters filters)
        {
            var result = await _industryCustomerMessageService.AddSelectedCar(filters, User.Identity.GetLoginUserName()).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="allArray">前端车辆信息数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-下载付款申请单")]
        public async Task<IActionResult> Download(string allArray, string costomerUnit, string industryCustomerAccountId, bool isDownloadSelfMadeNumber)
        {
            string fileName = $"付款申请单-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            //客户信息数组
            var CustomerArray = JsonConvert.DeserializeObject<List<IndustryCustomerMessageEntity>>(allArray);
            var result =await _industryCustomerMessageService.DownloadApplicationForm(CustomerArray, costomerUnit, fileName, industryCustomerAccountId, isDownloadSelfMadeNumber);
            return result ? Json(fileName) : Json("");
        }

        /// <summary>
        /// 导出车辆明细
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-导出车辆明细")]
        public async Task<IActionResult> ExportExcal(string costomerUnit,string carType,string feeType)
        {
            string fileName = $"车辆明细-{DateTime.Now:yyyyMMddHHmmssfff}.xlsx";
            var result =await _industryCustomerMessageService.ExportCarExcal(costomerUnit, fileName, carType, feeType);
            return result ? Json(fileName) : Json("");
        }

        /// <summary>
        /// 导出付款申请
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="isDownloadSelfMadeNumber">是否附带自编号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-导出付款申请")]
        public async Task<IActionResult> ExportPaymentRequestForm(string[] ids, string costomerUnit, string feeType, bool isDownloadSelfMadeNumber)
        {
            string fileName = $"付款申请明细-{Guid.NewGuid():N}.xlsx";
            var result =await _industryCustomerMessageService.ExportPaymentRequestForm(ids, costomerUnit, feeType, isDownloadSelfMadeNumber, fileName);
            return result ? Json(fileName) : Json("");
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-编辑操作")]
        public IActionResult EditPage(IndustryCustomerMessageEditFilters filters)
        {
            return View(filters);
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
            return View(filters);
        }

        /// <summary>
        /// 查看所有车辆生成付款申请
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="feeType">收款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看所有车辆付款申请")]
        public async Task<IActionResult> AllCarFiled(string costomerUnit, string feeType, string carType)
        {
            var result = await _industryCustomerMessageService.FindAllCar(costomerUnit, feeType, carType).ConfigureAwait(false);
            result.IndustryCustomerAccountId = Guid.NewGuid().ToString("N");
            result.BusinessContacts = User.Identity.GetLoginUserName();
            return View(result);
        }

        /// <summary>
        /// 查看所选车辆生成付款申请信息
        /// </summary>
        /// <param name="ids">付款申请的车辆id数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="feeType">收款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看所选车辆生成付款申请信息")]
        public async Task<IActionResult> GetSelectedCarFiled(string[] ids, string costomerUnit, string feeType, string carType)
        {
            var result = await _industryCustomerMessageService.FindSelectedCar(ids, costomerUnit, feeType,carType).ConfigureAwait(false);
            result.BusinessContacts = User.Identity.GetLoginUserName();
            result.IndustryCustomerAccountId = Guid.NewGuid().ToString("N");
            return Json(result);
        }

        /// <summary>
        /// 查看该客户下是否已存在付款申请单
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看该客户下是否已存在付款申请单")]
        public IActionResult ExistRequestList(string costomerUnit,string carType)
        {
            var result = _industryCustomerMessageService.GetExistRequestList(costomerUnit, carType);
            return Json(result);
        }

        /// <summary>
        /// 查看所选车辆生成付款申请页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("查看所选车辆生成付款申请页面")]
        public IActionResult SelectedCarFiled()
        {
            return View(new IndustryCustomerMessageAllCarFiledDto());
        }

        /// <summary>
        /// 编辑车辆付款申请页面信息"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("编辑车辆付款申请页面信息")]
        public IActionResult GetEdit(IndustryCustomerMessageEditFilters filters)
        {
            var result = _industryCustomerMessageService.FindEditCar(filters);
            return Json(result);
        }

        /// <summary>
        /// 编辑车辆付款申请页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("编辑车辆付款申请页面")]
        public IActionResult Edit()
        {
            return View(new IndustryCustomerMessageEditFilters());
        }

        /// <summary>
        /// 返回需要编辑车辆的信息
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("返回需要编辑车辆的信息")]
        public IActionResult GetEditCarFiled(IndustryCustomerMessageEditFilters filters)
        {
            return Json(filters);
        }

        /// <summary>
        /// 查看付款申请车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-查看付款申请车辆信息")]
        public async Task<IActionResult> GetCarFiled(IndustryCustomerMessageEditFilters filters)
        {
            var result = await _industryCustomerMessageService.FindFiledCar(filters).ConfigureAwait(false);
            foreach (var item in result)
            {
                item.BusinessContacts = User.Identity.GetLoginUserName();
            }
            return Json(result);
        }

        /// <summary>
        /// 查看车辆明细
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("行业客户信息-查看车辆明细")]
        public IActionResult Select(IndustryCustomerMessageEditFilters filters)
        {
            var result = _industryCustomerMessageService.GetCostomerUnit(filters);

            return View(result);
        }

        /// <summary>
        /// 选择收款类型
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("行业客户信息-选择收款类型")]
        public IActionResult TypeSelect(IndustryCustomerMessageEditFilters filters)
        {
            return View(filters);
        }

        /// <summary>
        /// 查询客户信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-查询客户信息")]
        public IActionResult GetCustomer(IndustryCustomerMessageEditFilters filters)
        {
            var result = _industryCustomerMessageService.GetCostomerUnit(filters);

            return Json(result);
        }

        /// <summary>
        /// 获取客户车辆数
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-获取客户车辆数")]
        public IActionResult GetCustomerVehicles(IndustryCustomerMessageEditFilters filters)
        {
            var result = _industryCustomerMessageService.GetCustomerVehicleCount(filters);

            return Json(result);
        }

        /// <summary>
        /// 生成入帐单车辆明细
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-生成入帐单车辆明细")]
        public IActionResult EntryFiling(IndustryCustomerMessageEditFilters filters)
        {
            return View(filters);
        }

        /// <summary>
        /// 生成付款申请车辆明细
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("行业客户信息-生成付款申请车辆明细")]
        public IActionResult PaymentRequest(IndustryCustomerMessageEditFilters filters)
        {
            return View(filters);
        }


        /// <summary>
        /// 过滤批量查询
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private static void BatchFilters(IndustryCustomerMessageEditFilters filters)
        {
            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchIndustryCustomerFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;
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
