using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.ExitWebTask;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.ExitWebTask
{
    public class ExitWebTaskController : Controller
    {
        private readonly IExitWebTaskService _exitWebTaskService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public ExitWebTaskController(IUserService userService, IExitWebTaskService exitWebTaskSvc, IMapper mapper, IRoleService roleService)
        {
            _userService = userService;
            _exitWebTaskService = exitWebTaskSvc;
            _mapper = mapper;
            _roleService = roleService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("退网任务下单-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/ExitWebTask/Select").Result;
            var addRight = _userService.HasRightAsync(userid, "/ExitWebTask/Add").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/ExitWebTask/Delete").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.AddRight = addRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-搜索页面")]
        public async Task<IActionResult> GetListWithPager(ExitWebTaskFiters filters)
        {
            filters.UserId = User.Identity.GetLoginUserId();

            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "查看个人车辆所有").ConfigureAwait(false);
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;
            filters.IsSuperAdminFlag = isSuperAdminFlag;

            var result = await _exitWebTaskService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 添加退网任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-添加退网任务页面")]
        public IActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// 添加退网任务页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-添加退网任务页面数据")]
        public async Task<IActionResult> AddData(ExitWebTaskFiters filters)
        {
            BatchFilters(filters);

            filters.UserId = User.Identity.GetLoginUserId();

            bool isPrivateCarFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "查看个人车辆所有").ConfigureAwait(false);
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员").ConfigureAwait(false);
            filters.IsPrivateCarFlag = isPrivateCarFlag;
            filters.IsSuperAdminFlag = isSuperAdminFlag;

            var result = await _exitWebTaskService.AddDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看退网任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看退网任务页面")]
        public IActionResult Select(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看退网任务页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看退网任务页面数据")]
        public async Task<IActionResult> SelectData(ExitWebTaskFiters filters)
        {

            var result = await _exitWebTaskService.SelectDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回选中车牌数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-返回选中车牌数据")]
        public async Task<IActionResult> GetCarNumDate(string[] ids)
        {

            var result = await _exitWebTaskService.GetCarNumDateAsync(ids).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 确认是否添加退网任务页面
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否添加退网任务页面")]
        public IActionResult AddExitTaskConfirm(string[] ids, string carNumString)
        {

            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = ids.Join(",");
            exitWebTaskDto.CarNumString = carNumString;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 存储退网任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储退网任务数据")]
        public async Task<IActionResult> AddExitTask(string idArrayString, string remarks)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddExitTaskAsync(ids, remarks, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 删除退网任务数据
        /// </summary>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-删除退网任务数据")]
        public async Task<IActionResult> DeleteExitTask(string batchPlaceOrderId)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.DeleteExitTaskAsync(batchPlaceOrderId, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 过滤批量查询
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [Description("退网任务下单-过滤批量查询车牌号跟车载号")]
        private static void BatchFilters(ExitWebTaskFiters filters)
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
        /// 退网任务处理首页页面
        /// </summary>
        /// <returns></returns>
        [Description("退网任务处理-退完任务处理首页页面")]
        public IActionResult ExitWebTaskHandleIndex( )
        {
            var userid = User.Identity.GetLoginUserId();
            var handleRight = _userService.HasRightAsync(userid, "/ExitWebTask/Handle").Result;
            var selectHandleRight = _userService.HasRightAsync(userid, "/ExitWebTask//ExitWebTaskHandleSelect").Result;
            var importExcelRight = _userService.HasRightAsync(userid, "/ExitWebTask//ImportExcelRight").Result;
            @ViewBag.HandleRight = handleRight;
            @ViewBag.SelectHandleRight = selectHandleRight;
            @ViewBag.ImportExcelRight = importExcelRight;
            return View();
        }

        /// <summary>
        /// 退网任务处理首页分页搜索
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-退网任务处理首页分页搜索")]
        public async Task<IActionResult> ExitWebTaskHandleGetListWithPager(ExitWebTaskFiters filters)
        {

            var result = await _exitWebTaskService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ImportExcel(ExitWebTaskFiters filters)
        {

            var result = await _exitWebTaskService.ImportExcelAsync(filters);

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
        /// 退网任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-退网任务处理页面")]
        public IActionResult ExitWebTaskDetailsHandle(string batchPlaceOrderId)
        {

            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 退网任务处理操作页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务-添加页面数据")]
        public async Task<IActionResult> ExitWebTaskDetailsHandleData(ExitWebTaskFiters filters)
        {

            var result = await _exitWebTaskService.ExitWebTaskDetailsHandleDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查询所选批量处理的车辆中是否有已处理的车
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-查询所选批量处理的车辆中是否有已处理的车")]
        public async Task<IActionResult> IsHandleExitWebTask(string[] ids)
        {

            var result = await _exitWebTaskService.IsHandleExitWebTaskAsync(ids).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理退网任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理退网任务操作")]
        public async Task<IActionResult> BatchHandleExitWebTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleExitWebTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量将客户转为意向客户
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量将客户转为意向客户")]
        public async Task<IActionResult> BatchCustomerTransferIntention(string[] ids)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.BatchCustomerTransferIntentionAsync(ids, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理退网任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理退网任务操作")]
        public async Task<IActionResult> HandleExitWebTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleExitWebTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 将客户转为意向客户
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-将客户转为意向客户")]
        public async Task<IActionResult> CustomerTransferIntention(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.CustomerTransferIntentionAsync(id, userName).ConfigureAwait(false);

            return Json(result);
        }
    }
}
