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
    /// 服务费收款记录控制器
    /// </summary>
    [Authorize]
    [Description("服务费收款记录控制器")]
    public class ServiceFeeRecordsController : Controller
    {
        private readonly IServiceFeeRecordsService _serviceFeeRecordsService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly IFinanceExportRecordService _financeExportRecordService;
        private readonly ICollectionService _collectionService;

        public ServiceFeeRecordsController(IServiceFeeRecordsService serviceFeeRecordsSvc, IUsersGroupRelationService usersGroupRelationService, IUserService userService, IRoleService roleService, IMapper mapper, IFinanceExportRecordService financeExportRecordSvc, ICollectionService collectionService)
        {
            _serviceFeeRecordsService = serviceFeeRecordsSvc;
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
        [Description("服务费收款记录控制器--列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Select").Result;
            var batchRight = _userService.HasRightAsync(userid, "/BatchMarketFee/Batch").Result;
            var checkRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/Check").Result;
            var cancelCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelCheck").Result;
            var batchCheckRight = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchCheck").Result;
            var ImportExcel = _userService.HasRightAsync(userid, "/ServiceFeeRecords/ImportExcel").Result;
            var cancelEntry = _userService.HasRightAsync(userid, "/ServiceFeeRecords/CancelEntry").Result;
            var batchCancelCheck = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchCancelCheck").Result;
            var batchEdit = _userService.HasRightAsync(userid, "/ServiceFeeRecords/BatchEdit").Result;
            var syncData = _userService.HasRightAsync(userid, "/ServiceFeeRecords/SyncServiceFeeRecordsDataToCollection").Result;
            @ViewBag.CancelEntry = cancelEntry;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.BatchRight = batchRight;
            @ViewBag.CheckRight = checkRight;
            @ViewBag.CancelCheckRight = cancelCheckRight;
            @ViewBag.BatchCheckRight = batchCheckRight;
            @ViewBag.ImportExcel = ImportExcel;
            @ViewBag.BatchCancelCheck = batchCancelCheck;
            @ViewBag.BatchEdit = batchEdit;
            @ViewBag.SyncData = syncData;
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器--添加")]
        public IActionResult Add()
        {
            return View(new ServiceFeeRecordsAddDto());
        }

        /// <summary>
        /// 添加编辑
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器--添加编辑")]
        [IgnoreRightFilter]
        public IActionResult AddEdit()
        {
            return View(new ServiceFeeRecordsUpdateDto());
        }

        /// <summary>
        /// 批量编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("服务费收款记录控制器--批量编辑保存")]
        [IgnoreRightFilter]
        public async Task<IActionResult> SaveBatchEdit(ServiceFeeRecordsUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = new JsonResultModel<bool>();
                dto.EntryBusiness = dto.EntryBusinessExt;
                dto.Updater = User.Identity.Name;
                dto.UpdateTime = DateTime.Now;
                result.flag = await _serviceFeeRecordsService.BatchEditAsync(dto).ConfigureAwait(false);
                if (result.flag)
                    return Json(result.flag);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <returns></returns>
        [Description("服务费回款记录控制器-批量编辑")]
        [IgnoreRightFilter]
        public async Task<IActionResult> BatchEdit([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeRecordsList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeCollectionList(ids).ConfigureAwait(false);
                #endregion

                if (null != serviceFeeRecordsList && serviceFeeRecordsList.Count > 0)
                {
                    if (serviceFeeRecordsList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = _serviceFeeRecordsService.BatchEdit(ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 编辑市场费页面
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器--编辑市场费页面")]
        [IgnoreRightFilter]
        public async Task<IActionResult> ShowMarketFee(string id)
        {
            var dto = await _serviceFeeRecordsService.FindAsync(id).ConfigureAwait(false);
            if (null != dto)
            {
                if (dto.CheckStatus == "已审核")
                {
                    return Json("已审核的数据不能再编辑市场费");
                }
            }
            var model = _mapper.Map<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 编辑市场费
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器--编辑市场费")]
        [IgnoreRightFilter]
        public async Task<IActionResult> UpdateMarketFee(ServiceFeeRecordsUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _serviceFeeRecordsService.UpdateMarketFee(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量录入市场费
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("服务费收款记录控制器-批量录入市场费")]
        public async Task<IActionResult> Entry([FromBody] List<string> ids,decimal marketFee)
        {
            if (ids.AnyOne())
            {
                var result = await _serviceFeeRecordsService.BatchMarketFee(ids, marketFee, User.Identity.Name).ConfigureAwait(false);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("服务费收款记录控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _serviceFeeRecordsService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>(dto);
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
        /// 查看
        /// </summary>
        /// <returns></returns>
        [Description("新装回款控制器-查看")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _serviceFeeRecordsService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<ServiceFeeRecordsDto, ServiceFeeRecordsUpdateDto>(dto);
            if (null != model)
            {
                model.InstallDateStr = model.InstallDate == null ? "" : Convert.ToDateTime(model.InstallDate).ToString("yyyy-MM-dd");
                model.FirstSigningTimeStr = model.FirstSigningTime == null ? "" : Convert.ToDateTime(model.FirstSigningTime).ToString("yyyy-MM-dd");
                model.NextTimePayDateStr = model.NextTimePayDate == null ? "" : Convert.ToDateTime(model.NextTimePayDate).ToString("yyyy-MM-dd");
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" : Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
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
        [Description("服务费收款记录控制器--添加保存")]
        public async Task<IActionResult> Add(ServiceFeeRecordsAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.CarNum_query = dto.CarNum == null ? "" : Regex.Replace(dto.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", "");
                var result = await _serviceFeeRecordsService.AddAsync(dto).ConfigureAwait(false);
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
        [Description("服务费收款记录控制器--编辑保存")]
        public async Task<IActionResult> Edit(ServiceFeeRecordsUpdateDto dto)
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
                var result = await _serviceFeeRecordsService.UpdateAsync(dto).ConfigureAwait(false);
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
        [Description("服务费收款记录控制器--删除")]
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _serviceFeeRecordsService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器-批量审核")]
        public async Task<IActionResult> BatchCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeRecordsList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeCollectionList(ids).ConfigureAwait(false);
                #endregion
                if (null != serviceFeeRecordsList && serviceFeeRecordsList.Count > 0)
                {
                    if (serviceFeeRecordsList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                result.flag = await _serviceFeeRecordsService.BatchCheckAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条审核
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器-单条审核")]
        public async Task<IActionResult> Check([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _serviceFeeRecordsService.CheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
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
                var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeRecordsList(ids).ConfigureAwait(false);
                if (null != serviceFeeRecordsList && serviceFeeRecordsList.Count > 0)
                {
                    if (serviceFeeRecordsList.Where(x => x.CheckStatus == "未审核").AnyOne())
                    {
                        return Json("存在未审核的数据");
                    }
                }

                result.flag = await _serviceFeeRecordsService.BatchCancelCheckAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器-单条取消审核")]
        public async Task<IActionResult> CancelCheck([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _serviceFeeRecordsService.CancelCheckAsync(ids[0], User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 单条取消入账
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("服务费回款控制器-单条取消入账")]
        public async Task<IActionResult> CancelEntry([FromBody] string id)
        {
            var result = new JsonResultModel<bool>();
            if (id != null)
            {
                result.flag = await _serviceFeeRecordsService.CancelEntryAsync(id, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 计算金额合计
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("服务费收款记录控制器--计算金额合计")]
        public async Task<IActionResult> CalculateSumByFilters([FromBody] ServiceFeeRecordsFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _serviceFeeRecordsService.CalculateSumByFilters(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("服务费收款记录控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(ServiceFeeRecordsFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _serviceFeeRecordsService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(ServiceFeeRecordsFilters filters)
        {
            await InitFilters(filters).ConfigureAwait(false);

            var data = await _serviceFeeRecordsService.ImportExcel(filters).ConfigureAwait(false);

            //往财务导出记录表添加记录
            FinanceExportRecordAddDto dto = new()
            {
                Creator = User.Identity.Name,
                ExportNameType = "服务费回款查询"
            };

            await _financeExportRecordService.AddAsync(dto).ConfigureAwait(false);

            return Json(data);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private async Task InitFilters(ServiceFeeRecordsFilters filters)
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
        }

        /// <summary>
        /// 单条取消审核
        /// </summary>
        /// <returns></returns>
        [Description("服务费收款记录控制器-单条取消审核查询")]
        public async Task<IActionResult> BackCheck(string id)
        {
            var model = await _serviceFeeRecordsService.FindUpdateDtoAsync(id).ConfigureAwait(false);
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
                model.ThisTimePayDateStr = model.ThisTimePayDate == null ? "" :  Convert.ToDateTime(model.ThisTimePayDate).ToString("yyyy-MM-dd");
                model.OldThisTimePayDateStr = model.OldThisTimePayDate == null ? "" : Convert.ToDateTime(model.OldThisTimePayDate).ToString("yyyy-MM-dd");
                model.OldNextTimePayDateStr = model.OldNextTimePayDate == null ? "" : Convert.ToDateTime(model.OldNextTimePayDate).ToString("yyyy-MM-dd");
                model.OldLastPayDateStr = model.OldLastPayDate == null ? "" : Convert.ToDateTime(model.OldLastPayDate).ToString("yyyy-MM-dd");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("服务费收款记录控制器--单条取消审核")]
        public async Task<IActionResult> BackCheck(ServiceFeeRecordsUpdateDto dto)
        {
            var result = new JsonResultModel<bool>();
            if (ModelState.IsValid)
            {
                result.flag = await _serviceFeeRecordsService.BackCheckAsync(dto, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("on");
        }

        /// <summary>
        /// 同步服务费收款记录表数据到回款表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SyncServiceFeeRecordsDataToCollection()
        {
            var result = new JsonResultModel<bool>
            {
                flag = await _collectionService.SyncServiceFeeRecordsDataToCollection()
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
            var result = await _serviceFeeRecordsService.EntryDateAndThisTimePayDateContrastAsync(id);

            return Json(result);
        }
    }
}