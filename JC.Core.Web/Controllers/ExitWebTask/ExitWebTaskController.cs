using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.ExitWebTask;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
            var importExcelRight = _userService.HasRightAsync(userid, "/ExitWebTask//ImportExcelRight").Result;

            @ViewBag.ImportExcelRight = importExcelRight;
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
            var result = await _exitWebTaskService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 退网任务数量
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-退网任务数量")]
        public async Task<IActionResult> GetExitWebTaskCount(ExitWebTaskFiters filters)
        {
            var result = await _exitWebTaskService.SearchExitWebTaskCountAsync(filters).ConfigureAwait(false);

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
        /// 选择任务类型
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-选择任务类型")]
        public IActionResult SelectTaskType(string[] ids)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = ids.Join(",");

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看退网,报停任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看退网,报停任务页面")]
        public IActionResult Select(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看恢复使用任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看恢复使用任务页面")]
        public IActionResult SelectRecoverUse(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看变更车牌任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看变更车牌任务页面")]
        public IActionResult SelectChangeCarNum(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看变更客户名称任务页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-查看变更客户名称任务页面")]
        public IActionResult SelectChangeCustomer(string batchPlaceOrderId)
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
        /// <param name="idArray">id数组</param>
        /// <param name="selectTaskType">选中的任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-返回选中车牌数据")]
        public async Task<IActionResult> GetCarNumDate(string[] idArray, string selectTaskType)
        {
            var result = await _exitWebTaskService.GetCarNumDateAsync(idArray, selectTaskType).ConfigureAwait(false);

            if (result.Contains("错误"))
            {
                result = result.Replace("错误", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = false, data = result });
            }
            else
            {
                return Json(new { success = true, data = result });
            }
        }

        /// <summary>
        /// 确认是否添加退网，报停任务页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否添加退网，报停任务页面")]
        public IActionResult AddExitTaskConfirm(string idArrayString, string carNumString, string selectTaskType)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;
            exitWebTaskDto.SelectTaskType = selectTaskType;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 确认是否恢复使用页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否恢复使用页面")]
        public async Task<IActionResult> AddRecoverUseConfirm(string idArrayString, string carNumString)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;
            var result = await _exitWebTaskService.IsVerifyExistIsSoldAsync(idArrayString).ConfigureAwait(false);
            exitWebTaskDto.IsExistSold = result;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 确认是否变更车牌页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否变更车牌页面")]
        public async Task<IActionResult> AddChangeCarNumConfirm(string idArrayString, string carNumString)
        {
            var result = await _exitWebTaskService.IsVerifyExistIndustryAsync(idArrayString).ConfigureAwait(false);

            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IsExistIndustry = result;
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 确认是否变更客户名称页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否变更客户名称页面")]
        public async Task<IActionResult> AddChangeCustomerConfirm(string idArrayString, string carNumString)
        {
            var result = await _exitWebTaskService.IsVerifyExistIndustryAsync(idArrayString).ConfigureAwait(false);
            
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IsExistIndustry = result;
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 确认是否个人转行业页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否个人转行业页面")]
        public IActionResult AddPrivateShiftIndustryConfirm(string idArrayString, string carNumString)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 确认是否行业转个人页面
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="carNumString">车牌号信息</param>
        /// 行业车转个人车，初始变更所属业务员为王艺颖，如需变更就在AddIndustryShiftPrivateConfirm.js文件更改
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-确认是否行业转个人页面")]
        public IActionResult AddIndustryShiftPrivateConfirm(string idArrayString, string carNumString)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.IdArrayString = idArrayString;
            exitWebTaskDto.CarNumString = carNumString;

            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 存储退网，报停，转卖任务数据
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储退网，报停，转卖任务数据")]
        public async Task<IActionResult> AddExitTask(string idArrayString, string remarks, string selectTaskType)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddExitTaskAsync(ids, remarks, selectTaskType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储转卖任务数据
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储转卖任务数据")]
        public async Task<IActionResult> AddCarNumSoldTask(string idArrayString, string remarks, string selectTaskType)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddCarNumSoldTaskAsync(ids, remarks, selectTaskType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储恢复使用任务数据
        /// </summary>
        /// <param name="allArray">变更的车辆数据</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储恢复使用任务数据")]
        public async Task<IActionResult> AddRecoverUseTask(string allArray, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType)
        {
            var userName = User.Identity.GetLoginUserName();

            var exitWebTaskDtoList = JsonConvert.DeserializeObject<List<ExitWebTaskDto>>(allArray);

            var result = await _exitWebTaskService.AddRecoverUseConfirmAsync(exitWebTaskDtoList, remarks, changeBelongingBusiness,changeBelongingBusinessId, changeCostomerUnit, changeCarType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储变更车牌任务数据
        /// </summary>
        /// <param name="allArray">变更的车辆数据</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储变更车牌任务数据")]
        public async Task<IActionResult> AddChangeCarNumTask(string allArray, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType)
        {
            //客户信息数组
            var exitWebTaskDtoList = JsonConvert.DeserializeObject<List<ExitWebTaskDto>>(allArray);

            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.AddChangeCarNumTaskAsync(exitWebTaskDtoList, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, changeCarType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储变更客户名称任务数据
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储变更客户名称任务数据")]
        public async Task<IActionResult> AddChangeCustomerTask(string idArrayString, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddChangeCustomerTaskAsync(ids, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, changeCarType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储个人转行业任务数据
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储个人转行业任务数据")]
        public async Task<IActionResult> AddPrivateShiftIndustryTask(string idArrayString, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddPrivateShiftIndustryTaskAsync(ids, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储行业车转个人车任务数据
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-存储行业车转个人车任务数据")]
        public async Task<IActionResult> AddIndustryShiftPrivateTask(string idArrayString, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit)
        {
            var userName = User.Identity.GetLoginUserName();

            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.AddIndustryShiftPrivateTaskAsync(ids, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, userName).ConfigureAwait(false);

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
            filters.IsHandlePage = true;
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
        /// 校验退网任务
        /// </summary>
        /// <param name="batchPlaceOrderId">任务id</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-退回操作")]
        public async Task<IActionResult> IsVerifyExitWebTask(string batchPlaceOrderId, string taskType)
        {
            var result = await _exitWebTaskService.IsVerifyExitWebTaskAsync(batchPlaceOrderId, taskType).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 退回操作
        /// </summary>
        /// <param name="batchPlaceOrderId">任务id</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-退回操作")]
        public IActionResult Bounced(string batchPlaceOrderId, string taskType)
        {
            ExitWebTaskDto result = new();
            result.BatchPlaceOrderId = batchPlaceOrderId;
            result.TaskType = taskType;
            return View(result);
        }

        /// <summary>
        /// 退回操作说明
        /// </summary>
        /// <param name="batchPlaceOrderId">任务批量id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="handleRemarks">退回说明</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-退回操作说明")]
        public async Task<IActionResult> BouncedExplain(string batchPlaceOrderId, string taskType, string handleRemarks)
        {
            var updater = User.Identity.GetLoginUserName();
            var updaterId = User.Identity.GetLoginUserId();
            var result = await _exitWebTaskService.BouncedExplainAsync(batchPlaceOrderId, taskType, handleRemarks, updater, updaterId).ConfigureAwait(false);
            return Json(result);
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
        /// 报停任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-报停任务处理页面")]
        public IActionResult TimeOutTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 恢复使用任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-恢复使用任务处理页面")]
        public IActionResult RecoverUseTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 变更车牌号任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-变更车牌号任务处理页面")]
        public IActionResult ChangeCarNumTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 变更客户名称任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-变更客户名称任务处理页面")]
        public IActionResult ChangeCustomerTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 个人车转行业车任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-个人车转行业车任务处理页面")]
        public IActionResult PrivateShiftIndustryTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 行业车转个人车任务处理页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-行业车转个人车任务处理页面")]
        public IActionResult IndustryShiftPrivateTaskDetailsHandle(string batchPlaceOrderId)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.BatchPlaceOrderId = batchPlaceOrderId;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 任务处理操作页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务-任务处理操作页面数据")]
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
        /// 批量处理报停任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理报停任务操作")]
        public async Task<IActionResult> BatchHandleTimeOutTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleTimeOutTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理恢复使用任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理恢复使用任务操作")]
        public async Task<IActionResult> BatchHandleRecoverUseTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleRecoverUseTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理变更车牌任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理变更车牌任务操作")]
        public async Task<IActionResult> BatchHandleChangeCarNumTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleChangeCarNumTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理变更客户名称任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理变更客户名称任务操作")]
        public async Task<IActionResult> BatchHandleChangeCustomerTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleChangeCustomerTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理个人车转行业车任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理个人车转行业车任务操作")]
        public async Task<IActionResult> BatchHandlePrivateShiftIndustryTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandlePrivateShiftIndustryTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量处理行业车转个人车任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量处理行业车转个人车任务操作")]
        public async Task<IActionResult> BatchHandleIndustryShiftPrivateTaskOperate(string[] ids)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.BatchHandleIndustryShiftPrivateTaskOperateAsync(ids, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量将客户转为意向客户
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量将客户转为意向客户")]
        public async Task<IActionResult> BatchCustomerTransferIntention(string[] ids, string taskType)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.BatchCustomerTransferIntentionAsync(ids, taskType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 批量更新退网任务修改金额状态
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-批量更新退网任务修改金额状态")]
        public async Task<IActionResult> BatchUpdateExitWebUpdateMoneyState(string[] ids)
        {
            var result = await _exitWebTaskService.BatchUpdateExitWebUpdateMoneyStateAsync(ids).ConfigureAwait(false);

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
        /// 处理报停任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理报停任务操作")]
        public async Task<IActionResult> HandleTimeOutTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleTimeOutTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理恢复使用任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理恢复使用任务操作")]
        public async Task<IActionResult> HandleRecoverUseTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleRecoverUseTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理变更车牌任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理变更车牌任务操作")]
        public async Task<IActionResult> HandleChangeCarNumTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleChangeCarNumTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理变更客户名称任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理变更客户名称任务操作")]
        public async Task<IActionResult> HandleChangeCustomerTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleChangeCustomerTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理个人车转行业车任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理个人车转行业车任务操作")]
        public async Task<IActionResult> HandlePrivateShiftIndustryTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandlePrivateShiftIndustryTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理行业车转个人车任务操作
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-处理行业车转个人车任务操作")]
        public async Task<IActionResult> HandleIndustryShiftPrivateTaskOperate(string id)
        {
            var userid = User.Identity.GetLoginUserId();

            var result = await _exitWebTaskService.HandleIndustryShiftPrivateTaskOperateAsync(id, userid).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 将客户转为意向客户
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-将客户转为意向客户")]
        public async Task<IActionResult> CustomerTransferIntention(string id, string taskType)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _exitWebTaskService.CustomerTransferIntentionAsync(id, taskType, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 更新退网任务修改金额状态
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务处理-更新退网任务修改金额状态")]
        public async Task<IActionResult> UpdateExitWebUpdateMoneyState(string id)
        {
            var result = await _exitWebTaskService.UpdateExitWebUpdateMoneyStateAsync(id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取客户名称数据列表
        /// </summary>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTypeListWithTypeCode(string typeGroupName)
        {
            var result = await _exitWebTaskService.GetTypeListWithTypeCode(typeGroupName);

            return Json(new { value = result });
        }

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="idArrayString">id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务下单-返回基础资料数据集合")]
        public async Task<IActionResult> GetBasicInformationDataList(string idArrayString)
        {
            var ids = idArrayString.Split(",");

            var result = await _exitWebTaskService.GetBasicInformationDataListAsync(ids).ConfigureAwait(false);

            return Json(result);
        }
    }
}
