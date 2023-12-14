using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Models;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.ExitWebTask;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.ExitWebTask
{
    public class ExitWebTaskUpdateMoneyHandleController : Controller
    {
        private readonly IExitWebTaskUpdateMoneyHandleService _exitWebTaskUpdateMoneyHandleService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;

        public ExitWebTaskUpdateMoneyHandleController(IUserService userService, IExitWebTaskUpdateMoneyHandleService exitWebTaskUpdateMoneyHandleService,IRoleService roleService)
        {
            _userService = userService;
            _exitWebTaskUpdateMoneyHandleService = exitWebTaskUpdateMoneyHandleService;
            _roleService = roleService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("退网任务更新金额处理-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var handleRight = _userService.HasRightAsync(userid, "/ExitWebTaskUpdateMoneyHandle/Handle").Result;
            @ViewBag.HandleRight = handleRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-搜索页面")]
        public async Task<IActionResult> GetListWithPager(ExitWebTaskFiters filters)
        {
            var result = await _exitWebTaskUpdateMoneyHandleService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理页面
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-处理页面")]
        public IActionResult Handle(string carNum, string id)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.CarNum = carNum;
            exitWebTaskDto.Id = id;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 查看页面
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-查看页面")]
        public IActionResult Select(string carNum)
        {
            ExitWebTaskDto exitWebTaskDto = new();
            exitWebTaskDto.CarNum = carNum;
            return View(exitWebTaskDto);
        }

        /// <summary>
        /// 编辑页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _exitWebTaskUpdateMoneyHandleService.GetBasicInformationDataAsync(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 编辑退网任务
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-编辑退网任务")]
        public async Task<IActionResult> UpdateExitWebTask(string id)
        {
            var result = await _exitWebTaskUpdateMoneyHandleService.UpdateExitWebTaskAsync(id).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 编辑基础资料
        /// </summary>
        /// <param name="dto">要编辑的数据</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-编辑基础资料")]
        public async Task<IActionResult> EditBasicInformation(BasicInformationUpdateDto dto)
        {
            var userName = User.Identity.GetLoginUserName();
            dto.Updater = userName;

            var result = await _exitWebTaskUpdateMoneyHandleService.UpdateBasicInformationDataAsync(dto).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("退网任务更新金额处理-返回基础资料数据集合")]
        public async Task<IActionResult> GetBasicInformationDataList(ExitWebTaskFiters filters)
        {

            var result = await _exitWebTaskUpdateMoneyHandleService.GetBasicInformationDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }
    }
}
