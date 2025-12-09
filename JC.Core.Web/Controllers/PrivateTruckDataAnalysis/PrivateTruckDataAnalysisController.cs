using JC.Core.Interfaces.PrivateTruckDataAnalysis;
using JC.Core.Models;
using JC.Core.Models.Filters.PrivateTruckDataAnalysis;
using JC.Core.Models.PrivateTruckDataAnalysis;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.PrivateTruckDataAnalysis
{
    /// <summary>
    /// 个人货车数据分析控制器
    /// </summary>
    public class PrivateTruckDataAnalysisController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IPrivateTruckDataAnalysisService _privateTruckDataAnalysisService;

        public PrivateTruckDataAnalysisController(IUserService userService,IRoleService roleService, IPrivateTruckDataAnalysisService privateTruckDataAnalysisService)
        {
            _userService = userService;
            _roleService = roleService;
            _privateTruckDataAnalysisService = privateTruckDataAnalysisService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("个人货车数据分析控制器-列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-搜索页面")]
        public async Task<IActionResult> GetListWithPager(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取个人跟进指定类型数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取个人跟进指定类型数量")]
        public async Task<IActionResult> GetPrivateFollowTypeCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetPrivateFollowTypeCount(filters.Type, filters.DateStart, filters.DateEnd, filters.FollowUserId).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取个人跟进历史数量"
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取个人跟进历史数量")]
        public async Task<IActionResult> GetPrivateFollowHistoryCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetPrivateFollowHistoryCountAsync(filters.FollowUserId).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 获取基础资料指定类型数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取基础资料指定类型数量")]
        public async Task<IActionResult> GetBasicInformationTypeCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetBasicInformationTypeCountAsync(filters.Type,filters.DateStart,filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取入账的数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取入账的数量")]
        public async Task<IActionResult> GetRecordEntryFoundationCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetRecordEntryFoundationCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式保险数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式保险数量")]
        public async Task<IActionResult> GetOneStopInSuranceCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopInSuranceCountAsync( filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式过户数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式过户数量")]
        public async Task<IActionResult> GetOneStopTransferCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopTransferCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式年检数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式年检数量")]
        public async Task<IActionResult> GetOneStopAnnualDetectionCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopAnnualDetectionCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式年审数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式年审数量")]
        public async Task<IActionResult> GetOneStopAnnualAuditCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopAnnualAuditCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式从业资格证数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式从业资格证数量")]
        public async Task<IActionResult> GetOneStopQualificationCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopQualificationCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取一站式工商营业执照数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取一站式工商营业执照数量")]
        public async Task<IActionResult> GetOneStopBusinessLicenseCount(PrivateTruckDataAnalysisFilters filters)
        {

            var result = await _privateTruckDataAnalysisService.GetOneStopBusinessLicenseCountAsync(filters.DateStart, filters.DateEnd).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 待跟进统计页面
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-待跟进统计页面")]
        public IActionResult AwaitFollowUpStatsPage(int month,int year = 0)
        {
            PrivateTruckDataAnalysisDto privateTruckDataAnalysisDto = new();
            privateTruckDataAnalysisDto.Month = month;
            privateTruckDataAnalysisDto.Year = year == 0 ? DateTime.Now.Year : year;

            return View(privateTruckDataAnalysisDto);
        }

        /// <summary>
        /// 获取下次缴费时间指定月份即将到期的数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取下次缴费时间指定月份即将到期的数量")]
        public async Task<IActionResult> GetBasicInformationNextTimePayDateMonthCount(int month,int year)
        {

            var result = await _privateTruckDataAnalysisService.GetBasicInformationNextTimePayDateMonthCountAsync(month,year).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取下次跟进时间指定月份即将到期的数量"
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-获取下次跟进时间时间指定月份即将到期的数量")]
        public async Task<IActionResult> GetBasicInformationNextFollowTimeCount(int month,int year)
        {

            var result = await _privateTruckDataAnalysisService.GetBasicInformationNextFollowTimeCountAsync(month,year).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 待跟进明细页面
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-待跟进明细页面")]
        public IActionResult AwaitFollowUpDetailsPage(int month, int frontFewYear,bool isOnNextTimePayDate,int year)
        {
            PrivateTruckDataAnalysisDto privateTruckDataAnalysisDto = new();
            privateTruckDataAnalysisDto.Month = month;
            privateTruckDataAnalysisDto.FrontFewYear = frontFewYear;
            privateTruckDataAnalysisDto.IsOnNextTimePayDate = isOnNextTimePayDate;
            privateTruckDataAnalysisDto.Year = year == 0 ? DateTime.Now.Year : year;

            return View(privateTruckDataAnalysisDto);
        }

        /// <summary>
        /// 已跟进明细页面
        /// </summary>
        /// <param name="month">月份</param>
        /// <param name="followUpType">跟进类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-已跟进明细页面")]
        public IActionResult AlreadyFollowUpPage(int month, string followUpType, string timeType, DateTime? dateEnd, DateTime? dateStart, string followUserId,int year)
        {
            PrivateTruckDataAnalysisDto privateTruckDataAnalysisDto = new();
            privateTruckDataAnalysisDto.Month = month;
            privateTruckDataAnalysisDto.OldFollowUpType = followUpType;
            privateTruckDataAnalysisDto.TimeType = timeType;
            privateTruckDataAnalysisDto.DateStart = dateEnd;
            privateTruckDataAnalysisDto.DateEnd = dateStart;
            privateTruckDataAnalysisDto.FollowUserId = followUserId;
            privateTruckDataAnalysisDto.Year = year == 0 ? DateTime.Now.Year : year;

            return View(privateTruckDataAnalysisDto);
        }

        /// <summary>
        /// 返回待跟进明细数据
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-返回待跟进明细数据")]
        public async Task<IActionResult> GetAwaitFollowUpDetailsDate(PrivateTruckDataAnalysisFilters filters)
        {
            var result = await _privateTruckDataAnalysisService.GetAwaitFollowUpDetailsDateAsync(filters).ConfigureAwait(false);

            return Json(result);

        }

        /// <summary>
        /// 返回已跟进明细数据
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-返回待跟进明细数据")]
        public async Task<IActionResult> GetAlreadyFollowUpDetailsDate(PrivateTruckDataAnalysisFilters filters)
        {
            var result = await _privateTruckDataAnalysisService.GetAlreadyFollowUpDetailsDateAsync(filters).ConfigureAwait(false);

            return Json(result);

        }

        /// <summary>
        /// 查看历史
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-查看历史页面")]
        public async Task<IActionResult> History(string id)
        {
            var entity = await _privateTruckDataAnalysisService.FindAsync(id).ConfigureAwait(false);
            
            return View(entity);
        }

        /// <summary>
        /// 跟进
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-跟进页面")]
        public async Task<IActionResult> Follow(string id)
        {
            var entity = await _privateTruckDataAnalysisService.FindAsync(id).ConfigureAwait(false);
            
            return View(entity);
        }

        /// <summary>
        /// 确认跟进
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("个人货车数据分析控制器-存储跟进记录")]
        public async Task<IActionResult> Follow(PrivateTruckFollowDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.Name;
                dto.UserName = User.Identity.GetLoginUserName();
                dto.UpdateTime = DateTime.Now;
                var result = await _privateTruckDataAnalysisService.FollowAsync(dto).ConfigureAwait(false);
                if (result)
                    return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 批量跟进
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-批量跟进")]
        public IActionResult BatchFollow()
        {
            return View(new PrivateTruckFollowDto());
        }


        /// <summary>
        /// 返回批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-查询批量跟进车辆信息")]
        public async Task<IActionResult> GetBatchFollowFiled(string[] batchFollowIdArrays)
        {
            var entity = await _privateTruckDataAnalysisService.FindBatchFollowAsync(batchFollowIdArrays).ConfigureAwait(false);
            return Json(entity);
        }

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("个人货车-存储批量跟进数据")]
        public async Task<IActionResult> StorageBatchFollowData(PrivateTruckFollowDto dto)
        {
            dto.Updater = User.Identity.Name;
            dto.UserName = User.Identity.GetLoginUserName();
            dto.UpdateTime = DateTime.Now;
            var result = await _privateTruckDataAnalysisService.StorageBatchFollowData(dto).ConfigureAwait(false);
            return Json(result);
        }
    }
}
