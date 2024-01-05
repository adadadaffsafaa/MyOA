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
using JC.Core.Data.Entity;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.FinanceExportRecord;
using Microsoft.AspNetCore.Http;
using JC.Core.Interfaces.FinanceOtherTask;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 基础资料控制器
    /// </summary>
    [Authorize]
    [Description("基础资料控制器")]
    public class BasicInformationController : Controller
    {
        private readonly IBasicInformationService _basicinformationService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IFinanceExportRecordService _financeExportRecordService;
        private readonly IFinanceOtherTaskService _financeOtherTaskService;

        public BasicInformationController(IFinanceOtherTaskService financeOtherTaskSvc, IBasicInformationService basicinformationSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, MySQLContext context, IFinanceExportRecordService financeExportRecordSvc)
        {
            _basicinformationService = basicinformationSvc;
            _usersGroupRelationService = usersGroupRelationService;
            _userService = userService;
            _roleService = roleService;
            _mapper = mapper;
            _context = context;
            _financeExportRecordService = financeExportRecordSvc;
            _financeOtherTaskService = financeOtherTaskSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/BasicInformation/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/BasicInformation/Edit").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/BasicInformation/Delete").Result;
            var selectRight = _userService.HasRightAsync(userid, "/BasicInformation/Select").Result;
            var batchAccountRight = _userService.HasRightAsync(userid, "/InstallBatchAccount/BatchAccount").Result;
            var dataLogRight = _userService.HasRightAsync(userid, "/BasicInformation/DataLog").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/BasicInformation/ImportExcel").Result;
            var ExportExcel = _userService.HasRightAsync(userid, "/BasicInformation/ExportExcel").Result;
            var checkRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Check").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelCheck").Result;
            var batchCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchCheck").Result;
            var batchEdit = _userService.HasRightAsync(userid, "/BasicInformation/BatchEdit").Result;
            var chargeRight = _userService.HasRightAsync(userid, "/BasicInformation/Charge").Result;
            var addOwnersPhoneRight = _userService.HasRightAsync(userid, "/BasicInformation/AddOwnersPhone").Result;

            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.DeleteRight = deleteRight;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchAccountRight = batchAccountRight;
            @ViewBag.DataLogRight = dataLogRight;
            @ViewBag.ImportExcel = ImportExcel;
            @ViewBag.ExportExcel = ExportExcel;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            @ViewBag.BatchCheckRight = batchCheckRight;
            @ViewBag.BatchEdit = batchEdit;
            @ViewBag.ChargeRight = chargeRight;
            @ViewBag.AddOwnersPhoneRight = addOwnersPhoneRight;

            return View();
        }

        /// <summary>
        /// 个人车辆数据列表页
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-个人车辆数据列表页")]
        public IActionResult PersonalCarDataIndex()
        {
            return View();
        }

        /// <summary>
        /// 返回个人车辆数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("基础资料控制器-返回个人车辆数据集合")]
        public async Task<IActionResult> GetPersonalCarDataList(BasicInformationFilters filters)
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

            var result = await _basicinformationService.GetPersonalCarDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 服务费记账
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-服务费记账")]
        public IActionResult BookingIndex()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/BasicInformation/Select").Result;
            var batchPaymentRight = _userService.HasRightAsync(userid, "/ServiceFeeBatchPayment/BatchPayment").Result;
            var ImportExcel_FWFRZ = _userService.HasRightAsync(userid, "/BasicInformation/ImportExcel_FWFRZ").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelCheck").Result;
            var checkRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Check").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchPaymentRight = batchPaymentRight;
            @ViewBag.ImportExcel_FWFRZ = ImportExcel_FWFRZ;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            return View();
        }

        /// <summary>
        /// 异常数据
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-异常数据")]
        public IActionResult AbnormalIndex()
        {
            var userid = User.Identity.GetLoginUserId();
            var ImportExcel_Abnormal = _userService.HasRightAsync(userid, "/BasicInformation/ImportExcel_Abnormal").Result;

            @ViewBag.ImportExcel_Abnormal = ImportExcel_Abnormal;

            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-添加")]
        public IActionResult Add()
        {
            return View(new BasicInformationAddDto());
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-批量查询")]
        [IgnoreRightFilter]
        public IActionResult BatchQuery()
        {
            BatchQueryEntity batchQuery = new();
            return View(batchQuery);
        }

        /// <summary>
        /// 添加编辑
        /// </summary>
        /// <returns></returns>
        [Description("新装回款记录控制器--添加编辑")]
        [IgnoreRightFilter]
        public IActionResult AddEdit()
        {
            BasicInformationUpdateDto basicInformationUpdateDto = new();
            //判断当前岗位是否是平台岗位
            basicInformationUpdateDto.IsPlatFormHillock = false;
            string userId = User.Identity.GetLoginUserId();
            var queryRoles =  _context.Roles.Where(x => !x.IsDeleted && x.Name == "平台岗专员").Select(x => x.Id).FirstOrDefault();
            var queryUserRolesArray =  _context.UserRoles.Where(x => !x.IsDeleted && x.UserId == userId).Select(x => x.RoleId).ToArray();
            if (queryUserRolesArray.Contains(queryRoles))
            {
                basicInformationUpdateDto.IsPlatFormHillock = true;
            }

            return View(basicInformationUpdateDto);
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
                var basicinformationList = await _basicinformationService.BasicInformationList(ids).ConfigureAwait(false);
                if (null != basicinformationList && basicinformationList.Count > 0)
                {
                    if (basicinformationList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = _basicinformationService.BatchEdit(ids);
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
        public async Task<IActionResult> SaveBatchEdit(BasicInformationUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = new JsonResultModel<bool>();
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                result.flag = await _basicinformationService.BatchUpdateAsync(dto).ConfigureAwait(false);
                if (result.flag)
                    return Json(result.flag);
            }
            return View(dto);
        }

        /// <summary>
        /// 补充车主联系电话
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-补充车主联系电话")]
        public async Task<IActionResult> AddOwnersPhone(string[] ids, string ownerPhone)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _basicinformationService.AddOwnersPhoneAsync(ids, ownerPhone, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("基础资料控制器-编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            //判断当前岗位是否是平台岗位
            bool isPlatFormHillock = false;
            string userId = User.Identity.GetLoginUserId();
            var queryRoles =await _context.Roles.Where(x => !x.IsDeleted && x.Name == "平台岗专员").Select(x => x.Id).FirstOrDefaultAsync();
            var queryUserRolesArray = await _context.UserRoles.Where(x => !x.IsDeleted && x.UserId == userId).Select(x=>x.RoleId).ToArrayAsync();
            if (queryUserRolesArray.Contains(queryRoles))
            {
                isPlatFormHillock = true;
            }

            var dto = await _basicinformationService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.BelongingBusinessExt = model.BelongingBusiness;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.LastPayDateStr = model.LastPayDate == null ? "" : Convert.ToDateTime(model.LastPayDate).ToString("yyyy-MM-dd");
                model.UseStateDateStr = model.UseStateDate == null ? "" : Convert.ToDateTime(model.UseStateDate).ToString("yyyy-MM-dd");
                model.IsPlatFormHillock = isPlatFormHillock;
            }
            return View(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("基础资料控制器-编辑")]
        public async Task<IActionResult> EditCheck(string id)
        {
            var dto = await _basicinformationService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.BelongingBusinessExt = model.BelongingBusiness;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.LastPayDateStr = model.LastPayDate == null ? "" : Convert.ToDateTime(model.LastPayDate).ToString("yyyy-MM-dd");
                model.UseStateDateStr = model.UseStateDate == null ? "" : Convert.ToDateTime(model.UseStateDate).ToString("yyyy-MM-dd");
            }
            @ViewBag.CheckRight = true;
            return View(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [Description("基础资料控制器--编辑")]
        public async Task<IActionResult> ShowEdit(string carNum , string OtherTaskid)
        {
            var dto = await _basicinformationService.FindByCarNumAsync(carNum).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.BelongingBusinessExt = model.BelongingBusiness;
                model.OtherTaskId = OtherTaskid;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.LastPayDateStr = model.LastPayDate == null ? "" : Convert.ToDateTime(model.LastPayDate).ToString("yyyy-MM-dd");
                model.UseStateDateStr = model.UseStateDate == null ? "" : Convert.ToDateTime(model.UseStateDate).ToString("yyyy-MM-dd");
                return View(model);
            }
            return RedirectToAction("Index", "CloseWindows");


        }
        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [Description("基础资料控制器--查看")]
        public async Task<IActionResult> SelectBasics(string carNum)
        {
            var dto = await _basicinformationService.FindByCarNumAsync(carNum).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);
            if (null != model)
            {
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.BelongingBusinessExt = model.BelongingBusiness;
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.LastPayDateStr = model.LastPayDate == null ? "" : Convert.ToDateTime(model.LastPayDate).ToString("yyyy-MM-dd");
                model.UseStateDateStr = model.UseStateDate == null ? "" : Convert.ToDateTime(model.UseStateDate).ToString("yyyy-MM-dd");
                return View(model);
            }

            return RedirectToAction("Index", "CloseWindows");
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _basicinformationService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);
            if (null != model)
            {
                model.IsRead = true;
                //await _basicinformationService.UpdateAsync(model).ConfigureAwait(false);
                model.DepartmentNameExt = model.DepartmentName;
                model.BusinessExt = model.Business;
                model.FirstSignerExt = model.FirstSigner;
                model.BelongingBusinessExt = model.BelongingBusiness;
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
        /// 根据客户单位名称获取上条数据
        /// </summary>
        /// <param name="id">表Id</param>
        /// <param name="costomerUnit">客户单位名称</param>
        /// <returns></returns>
        [Description("基础资料控制器-根据客户单位名称获取上条数据")]
        [IgnoreRightFilter]
        public async Task<IActionResult> FindLastByCostomerUnit(string id, string costomerUnit)
        {
            var result = await _basicinformationService.FindLastByCostomerUnitAsync(id, costomerUnit).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("基础资料控制器-添加保存")]
        public async Task<IActionResult> Add(BasicInformationAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.EntryBusinessId = dto.BusinessId;
                dto.EntryBusiness = dto.BusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.BelongingBusiness = dto.BelongingBusinessExt;
                dto.Creator = User.Identity.Name;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                //去掉客户名称中的空格、回车、tab以及空行
                dto.CostomerUnit = dto.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                var result = await _basicinformationService.AddAsync(dto).ConfigureAwait(false);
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
        [Description("基础资料控制器-编辑保存")]
        public async Task<IActionResult> Edit(BasicInformationUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.EntryBusinessId = dto.BusinessId;
                dto.EntryBusiness = dto.BusinessExt;
                //dto.EntryBusiness = dto.EntryBusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.BelongingBusiness = dto.BelongingBusinessExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                dto.IsRead = true;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _basicinformationService.UpdateAsync(dto).ConfigureAwait(false);
                if (dto.OtherTaskId != null)
                {
                    bool v = await _financeOtherTaskService.HandleAsync(dto.OtherTaskId, User.Identity.Name).ConfigureAwait(false);
                }              
                if (result)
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
        [Description("基础资料控制器-编辑保存")]
        public async Task<IActionResult> EditCheck(BasicInformationUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.DepartmentName = dto.DepartmentNameExt;
                dto.Business = dto.BusinessExt;
                dto.EntryBusinessId = dto.BusinessId;
                dto.EntryBusiness = dto.BusinessExt;
                //dto.EntryBusiness = dto.EntryBusinessExt;
                dto.FirstSigner = dto.FirstSignerExt;
                dto.BelongingBusiness = dto.BelongingBusinessExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                dto.IsRead = true;
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _basicinformationService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("基础资料控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _basicinformationService.DeleteAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 验证车载号是否重复
        /// </summary>
        /// <param name="terminalID">车载号</param>
        /// <param name="Id">基础资料表Id</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyTerminalID(string terminalID, string Id = null)
        {
            var isExists = await _basicinformationService.ExistsTerminalIDAsync(Id, terminalID).ConfigureAwait(false);
            return isExists ? Json("车载号已存在") : Json(data: true);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("基础资料控制器-搜索页面")]
        public async Task<IActionResult> GetListWithPager(BasicInformationFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _basicinformationService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("基础资料控制器--计算金额合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] BasicInformationFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _basicinformationService.CalculateSumByFilters(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 搜索异常页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("基础资料控制器-搜索异常页面")]
        public async Task<IActionResult> GetAbnormalListWithPager(AbnormalFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BusinessIdArrayFilters businessIdArrayFilters = await FiltersClassAssignment.SetBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);
            if (null != businessIdArrayFilters)
                filters.BusinessIdArray = businessIdArrayFilters.BusinessIdArray;

            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;

            var result = await _basicinformationService.SearchAbnormalAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(BasicInformationFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _basicinformationService.ImportExcel(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "基础资料"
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
        /// 导出excel-服务费入账
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel_FWFRZ(BasicInformationFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var data = await _basicinformationService.ImportExcel_FWFRZ(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "服务费入账"
            };

            await _financeExportRecordService.AddAsync(dto);

            return Json(data);
        }

        /// <summary>
        /// 导出excel-异常数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel_Abnormal(AbnormalFilters filters)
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

            var data = await _basicinformationService.ImportExcel_Abnormal(filters);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new FinanceExportRecordAddDto()
            {
                Creator = User.Identity.Name,
                ExportNameType = "异常数据"
            };
            var result = await _financeExportRecordService.AddAsync(dto);

            return Json(data);
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> UploadFiles(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            var username = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _basicinformationService.UploadFiles(f, username);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-批量审核")]
        public async Task<IActionResult> BatchCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                var basicinformationList = await _basicinformationService.BasicInformationList(ids).ConfigureAwait(false);
                if ( null != basicinformationList && basicinformationList.Count > 0 )
                {
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.InstallationMode)).AnyOne())
                        return Json("安装模式不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.CarType)).AnyOne())
                        return Json("车类型不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.CarNum) && string.IsNullOrEmpty(a.TerminalID)).AnyOne())
                        return Json("车牌号和车载号必须填一个");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.CostomerUnit)).AnyOne())
                        return Json("客户单位名称不能为空");
                    if (basicinformationList.Where(a => a.InstallDate == null).AnyOne())
                        return Json("安装日期不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.DepartmentName)).AnyOne())
                        return Json("部门不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.Business)).AnyOne())
                        return Json("安装业务员不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.FirstSigner)).AnyOne())
                        return Json("第一签约人不能为空");
                    if (basicinformationList.Where(a => a.FirstSigningTime == null).AnyOne())
                        return Json("第一签约时间不能为空");
                    if (basicinformationList.Where(a => a.ServiceFee == null || a.ServiceFee == 0).AnyOne())
                        return Json("服务费不能为空或0");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.ServiceFeeUnit)).AnyOne())
                        return Json("服务费单位不能为空");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.PaymentMode)).AnyOne())
                        return Json("缴费方式不能为空");
                    if (basicinformationList.Where(a => a.InstallFee == null || a.InstallFee == 0).AnyOne())
                        return Json("安装费不能为空或0");
                    if (basicinformationList.Where(a => a.NextTimePayDate == null).AnyOne())
                        return Json("下次缴费时间不能为空");
                }

                result.flag = await _basicinformationService.BatchCheckAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-单条审核")]
        public async Task<IActionResult> Check([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _basicinformationService.CheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-单条取消审核")]
        public async Task<IActionResult> CancelCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _basicinformationService.CancelCheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(BasicInformationFilters filters)
        {
            string userId = User.Identity.GetLoginUserId();

            bool flag = await _roleService.IsPossessRoleNameAsync(userId, "查看财务所有").ConfigureAwait(false);
            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(userId, "查看个人车辆所有").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, userId, flag, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                filters.BelongingBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;
        }

        /// <summary>
        /// 是否收费
        /// </summary>
        /// <returns></returns>
        [Description("基础资料控制器-收费")]
        public async Task<IActionResult> Charge(string id)
        {
            var dto = await _basicinformationService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(dto);

            return View(model);
        }

        /// <summary>
        /// 是否收费
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("基础资料控制器-收费保存")]
        public async Task<IActionResult> Charge(BasicInformationUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                var result = await _basicinformationService.ChargeAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }
    }
}