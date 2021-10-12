using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel;
using JC.Core.Data;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters.Install;
using JC.Core.Interfaces.Install;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 安装数据
    /// </summary>
    [Authorize]
    public class PlatformController : Controller
    {
       
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
     
        private readonly IPlatformService _platformService;

        public PlatformController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, IPlatformService platformService)
        {
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _platformService = platformService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("安装数据-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            return View(new InstallDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _platformService.CKFindAsync(id);

            return View(dto);
        }

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装-编辑操作")]
        public async Task<IActionResult> Edit(CKSIMInfoUpdateDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            dto.PtOperator = username;
            if (ModelState.IsValid)
            {
                var result = await _platformService.CKUpdateAsync(dto);

                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 车辆处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装跟进-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _platformService.FindAsynccar(id);

            ////当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            //ViewBag.UserID = userid;
            ViewBag.EditID = dto.Id;//删除用的ID
            return View(dto);
        }

        /// <summary>
        /// 车辆处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装-编辑操作")]
        public async Task<IActionResult> Process(InstallCKSIMInfoDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            dto.PtOperator = username;
            if (ModelState.IsValid)
            {
                var result = await _platformService.UpdateAsynccar(dto);

                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 按任务显示
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string id, InstallFilters filters)
        {
            var result = await _platformService.SearchAsync(filters);

            return Json(result);
        }

        /// <summary>
        /// 按车辆显示
        /// </summary>
        /// <param name="id"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_car(string id, CKSIMInfoFilters filters)
        {
            var result = await _platformService.SearchAsync_car(filters);

            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_process(CKSIMInfoFilters filters, string id)
        {
            var result = await _platformService.ProcessSearchAsync(filters, id);
            return Json(result);
        }
    }
}