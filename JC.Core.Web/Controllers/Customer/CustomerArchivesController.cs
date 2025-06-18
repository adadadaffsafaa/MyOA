using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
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
    /// 客户档案控制器
    /// </summary>
    [Authorize]
    [Description("客户档案控制器")]
    public class CustomerArchivesController : Controller
    {
        private readonly ICustomerArchivesService _customerarchivesService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;

        public CustomerArchivesController(ICustomerArchivesService customerArchivesService, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper)
        {
            _customerarchivesService = customerArchivesService;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/CustomerArchives/Add").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/CustomerArchives/Delete").Result;
            var editRight = _userService.HasRightAsync(userid, "/CustomerArchives/Edit").Result;
            var partFieldEditRight = _userService.HasRightAsync(userid, "/CustomerArchives/PartFieldEdit").Result;
            var selectRight = _userService.HasRightAsync(userid, "/CustomerArchives/Select").Result;
            var batchEditRight = _userService.HasRightAsync(userid, "/CustomerArchives/BatchEdit").Result;
            var exportRight = _userService.HasRightAsync(userid, "/CustomerArchives/Export").Result;

            @ViewBag.EditRight = editRight;
            @ViewBag.PartFieldEditRight = partFieldEditRight;
            @ViewBag.AddRight = addRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchEditRight = batchEditRight;
            @ViewBag.ExportRight = exportRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-搜索页面")]
        public async Task<IActionResult> GetListWithPager(CustomerArchivesFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _customerarchivesService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-批量查询")]
        public IActionResult BatchQuery()
        {
            CustomerArchivesDto dto = new();
            dto.Field = "客户名称";
            dto.Separator = ",";

            return View(dto);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-导出")]
        public async Task<IActionResult> Export(CustomerArchivesFilters filters)
        {

            var result = await _customerarchivesService.ExportAsync(filters).ConfigureAwait(false);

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
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("数据档案-添加")]
        public IActionResult Add()
        {
            return View(new CustomerArchivesAddDto());
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("客户档案控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var userId = User.Identity.GetLoginUserId();

            var dto = await _customerarchivesService.FindAsync(id,userId).ConfigureAwait(false);
            if (null != dto)
            {
                dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
                dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
                dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            }
            return View(dto);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案--添加保存")]
        public async Task<IActionResult> Add(CustomerArchivesAddDto dto)
        {
            dto.Creator = User.Identity.GetLoginUserName();
            if (ModelState.IsValid)
            {
                var result = await _customerarchivesService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("客户档案控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _customerarchivesService.DeleteAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var userId = User.Identity.GetLoginUserId();
            var entity = await _customerarchivesService.FindAsync(id,userId).ConfigureAwait(false);
            var dto = _mapper.Map<CustomerArchivesDto, CustomerArchivesUpdateDto>(entity);
            dto.FirstSignerExt = dto.FirstSigner;
            dto.BelongingBusinessExt = dto.BelongingBusiness;
            dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
            dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
            dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            return View(dto);
        }

        /// <summary>
        /// 部分字段编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> PartFieldEdit(string id)
        {
            var userId = User.Identity.GetLoginUserId();
            var entity = await _customerarchivesService.FindAsync(id, userId).ConfigureAwait(false);
            var dto = _mapper.Map<CustomerArchivesDto, CustomerArchivesUpdateDto>(entity);
            dto.FirstSignerExt = dto.FirstSigner;
            dto.BelongingBusinessExt = dto.BelongingBusiness;
            dto.FirstSigningTimeStr = dto.FirstSigningTime == null ? "" : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
            dto.ContractStartDateStr = dto.ContractStartDate == null ? "" : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
            dto.ContractExpireDateStr = dto.ContractExpireDate == null ? "" : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
            return View(dto);
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult BatchEdit()
        {
            return View(new CustomerArchivesUpdateDto());
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案-编辑保存")]
        public async Task<IActionResult> Edit(CustomerArchivesUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.BelongingBusiness = dto.BelongingBusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.FirstSigningTime = dto.FirstSigningTime == null ? (string.IsNullOrWhiteSpace(dto.FirstSigningTimeStr) ? null : Convert.ToDateTime(dto.FirstSigningTimeStr)) : dto.FirstSigningTime;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _customerarchivesService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 部分字段编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("客户档案-部分字段编辑保存")]
        public async Task<IActionResult> PartFieldEdit(CustomerArchivesUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _customerarchivesService.PartFieldEditAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("客户档案-批量编辑保存")]
        public async Task<IActionResult> BatchEditData(CustomerArchivesUpdateDto dto)
        {
            dto.IdArray = JsonConvert.DeserializeObject<List<string>>(dto.IdArrayStr);
            dto.Updater = User.Identity.Name;

            var result = await _customerarchivesService.BatchEditDataAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 客户单位查重
        /// </summary>
        /// <param name="CustomerUnit">公司名称</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyCustomerUnit(string CustomerUnit)
        {
            var isExists = await _customerarchivesService.VerifyCustomerUnitAsync(CustomerUnit.Replace(" ", "")).ConfigureAwait(false);
            return isExists ? Json("该客户全称已存在") : Json(data: true);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(CustomerArchivesFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;
        }

        /// <summary>
        /// 查看基础资料页面
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="isSelectExpirat">是否查询欠款</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectBasicInformationPage(string customerUnit, bool isSelectExpirat)
        {
            CustomerArchivesDto customerArchivesDto = new();
            customerArchivesDto.CustomerUnit = customerUnit;
            customerArchivesDto.IsSelectExpirat = isSelectExpirat;

            return View(customerArchivesDto);
        }

        /// <summary>
        /// 查看安装费欠款页面
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult SelectInstallExpirationCarDetailPage(string customerUnit)
        {
            CustomerArchivesDto customerArchivesDto = new();
            customerArchivesDto.CustomerUnit = customerUnit;

            return View(customerArchivesDto);
        }

        /// <summary>
        /// 查询基础资料列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectBasicInformationList(BasicInformationFilters filters)
        {
            var result = await _customerarchivesService.SelectBasicInformationList(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出基础资料excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ImportBasicInformationExcel(BasicInformationFilters filters)
        {
            var result = await _customerarchivesService.ImportBasicInformationExcel(filters);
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
        /// 查询新装未回款列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> SelectInstallExpirationCarDetailList(InstallAccountFilters filters)
        {
            var result = await _customerarchivesService.SelectInstallExpirationCarDetailList(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出新装未回款车辆明细excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ImportInstallExpirationCarDetailExcel(InstallAccountFilters filters)
        {
            var result = await _customerarchivesService.ImportExcelInstallExpirationCarDetail(filters);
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
    }
}