using AutoMapper;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Code.Code;
using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Interfaces.Install;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Services.AppServices.Logging.ESContext;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using JctsSafe.Core.Infrastructure.Utilities;
using JctsSafe.Core.Models.Sys;
using log4net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 首页
    /// </summary>
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly IMenuService _menuService;
        private readonly IHostingEnvironment _hostEnvironment;
        private readonly ICodeGenertor _codeGenertor;
        private readonly ESUserContext _esUserContext;
        private readonly IInstallService _InstallService;
        private readonly ICKSIMInfoService _cksiminfoService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(HomeController).Name);
        private readonly IPlatformService _platformService;
        private readonly IDataCacheService _dataCacheService;

        public HomeController(IMapper mapper, MySQLContext context, IUserService userSvr, IMenuService menuService, IHostingEnvironment hostEnvironment, ICodeGenertor codeGenertor, ESUserContext esUserContext, IInstallService _InstallSvc, ICKSIMInfoService cksiminfoSvc, IPlatformService platformService, IDataCacheService dataCacheService)
        {
            _mapper = mapper;
            _context = context;
            _userService = userSvr;
            _menuService = menuService;
            _hostEnvironment = hostEnvironment;
            _codeGenertor = codeGenertor;
            _esUserContext = esUserContext;
            _InstallService = _InstallSvc;
            _cksiminfoService = cksiminfoSvc;
            _platformService = platformService;
            _dataCacheService = dataCacheService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var userid = User.Identity.GetLoginUserId();
            if (userid.IsBlank())
            {
                return RedirectToAction("Login");
            }
            var myMenus = await _menuService.GetMyMenusAsync(User.Identity.GetLoginUserId());
            ViewBag.Menus = myMenus;
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Main()
        {
            //_codeGenertor.GenerateSingle<FaultDescriptionEntity, string>();//代码生成器专用1
            //_codeGenertor.GenerateSingle<SMSDataEntity2, string>();//代码生成器专用2
            // _codeGenertor.GenerateSingle<RoutineTaskEntity, string>();//代码生成器专用3
            //log.Info("进入首页");

            var userid = User.Identity.GetLoginUserId();
            if (userid.IsBlank())
            {
                return RedirectToAction("Login");
            }

            var userName = User.Identity.GetLoginUserName();
            var orgName = User.Identity.GetLoginUserOrgName();
            var orgId = User.Identity.GetLoginUserOrgId();
            var myMenus = await _menuService.GetMyMenusAsync(User.Identity.GetLoginUserId());
            ViewBag.Menus = myMenus;
            ViewBag.UserName = userName;
            ViewBag.OrgId = orgId;
            ViewBag.OrgName = orgName;
            return View();

        }

        [AllowAnonymous]
        public IActionResult Home()
        {
            //将首页进行权限控制,在菜单处进行权限配置
            var userid = User.Identity.GetLoginUserId();
            if (userid.IsBlank())
            {
                return RedirectToAction("Login");
            }

            //-----------------首页模块授权-----------
            //维护模块
            var recordurl = string.Format("/{0}/{1}", "Home", "MaintainModular");
            var WH = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.MaintainModular = WH.ToString(); ;

            //安装模块
            var recordur2 = string.Format("/{0}/{1}", "Home", "InstallModular");
            var AZ = _userService.HasRightAsync(userid, recordur2).Result;
            @ViewBag.InstallModular = AZ.ToString();

            return View();
        }

        /// <summary>
        /// 欢迎页面
        /// </summary>
        /// <returns></returns>
        public IActionResult Welcome()
        {
            return View();
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        public IActionResult Login()
        {
            var model = new LoginDto
            {
                ReturnUrl = Request.Query["ReturnUrl"]
            };
            if (RequestExtensions.IsMobileBrowser(HttpContext.Request))
            {
                return RedirectToAction("Login", "Login", new { area = "Wap" });
            }
            else
            {
                return View(model);
            }
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model, [FromServices] IHostingEnvironment environment)
        {
            if (!ModelState.IsValid) return View(model);

            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();

            //var localIpAddress = connection.LocalIpAddress;    //本地IP地址
            //var localPort = connection.LocalPort;              //本地IP端口
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            //var remotePort = connection.RemotePort;            //本地IP端口

            model.LoginIP = remoteIpAddress.ToString();
            //查询数据库
            var loginDto = await _userService.LoginAsync(model);
            if (loginDto.LoginSuccess)
            {
                var authenType = CookieAuthenticationDefaults.AuthenticationScheme;
                var identity = new ClaimsIdentity(authenType);
                identity.AddClaim(new Claim(ClaimTypes.Name, loginDto.User.LoginName));
                identity.AddClaim(new Claim("UserName", loginDto.User.RealName));
                identity.AddClaim(new Claim("LoginUserId", loginDto.User.Id));
                //判断用户是否与部门有关联
                if (!string.IsNullOrEmpty(loginDto.User.DepartmentId))
                {
                    identity.AddClaim(new Claim("OrgId", loginDto.User.DepartmentId));
                    identity.AddClaim(new Claim("OrgName", loginDto.User.DepartmentName));
                }
                var properties = new AuthenticationProperties() { IsPersistent = true };
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(authenType, principal, properties);
                model.ReturnUrl = model.ReturnUrl.IsNotBlank() ? model.ReturnUrl : "/";
                return Redirect(model.ReturnUrl);
            }
            ModelState.AddModelError(loginDto.Result == LoginResult.AccountNotExists ? "LoginName" : "Password",
                loginDto.Message);
            return View(model);
        }

        /// <summary>
        /// 退出登录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task<IActionResult> Logout(string returnUrl = "/")
        {
            // 从当前票据读取 id_token（依赖 SaveTokens=true）
            var auth = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var idToken = auth?.Properties?.GetTokenValue("id_token");

            if (idToken != null)
            {
                // 构造 “绝对”回跳
                string absoluteReturnUrl;
                if (Uri.TryCreate(returnUrl, UriKind.Absolute, out _))
                    absoluteReturnUrl = returnUrl;
                else
                    absoluteReturnUrl = new Uri(new Uri($"{Request.Scheme}://{Request.Host}"), returnUrl).ToString();

                // 清 Session & 本地 Cookie
                HttpContext.Session?.Clear();
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                // 触发 OIDC 登出，带上 id_token 给事件去拼 logout 参数
                var props = new AuthenticationProperties { RedirectUri = absoluteReturnUrl };
                if (!string.IsNullOrEmpty(idToken))
                    props.StoreTokens(new[] { new AuthenticationToken { Name = "id_token", Value = idToken } });

                return SignOut(props, OpenIdConnectDefaults.AuthenticationScheme);
            }
            else
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login");
            }
        }

        [HttpGet, AllowAnonymous]
        public IActionResult SignoutCallbackOidc()
        {
            // Keycloak 前端登出回调，可回首页或登录页
            return RedirectToAction("Login");
        }

        /// <summary>
        /// 错误页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }

        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> OnPostUpload([FromServices] IHostingEnvironment environment)
        {
            List<TmpUrl> list = new List<TmpUrl>();
            var files = Request.Form.Files;
            string webRootPath = environment.WebRootPath;
            string contentRootPath = environment.ContentRootPath;
            foreach (var formFile in files)
            {
                if (formFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + "_" + formFile.FileName;
                    bool exists = Directory.Exists(environment.WebRootPath + "/images/upload/" + DateTime.Now.ToString("yyyyMMdd"));
                    if (!exists)
                    {
                        Directory.CreateDirectory(environment.WebRootPath + "/images/upload/" + DateTime.Now.ToString("yyyyMMdd"));
                    }
                    var path = Path.Combine(environment.WebRootPath + "/images/upload/" + DateTime.Now.ToString("yyyyMMdd"), fileName);
                    using (var stream = new FileStream(path, FileMode.CreateNew))
                    {
                        await formFile.CopyToAsync(stream);
                        TmpUrl tu = new TmpUrl();
                        tu.url = @"/images/upload/" + DateTime.Now.ToString("yyyyMMdd") + "/" + fileName;
                        tu.filename = fileName;
                        list.Add(tu);
                    }
                }
            }

            return new JsonResult(list);

        }


        #region 数据看板数据来源
        /// <summary>
        /// 协调-看板数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("协调-看板数据")]
        public async Task<IActionResult> GetInstallData()
        {
            //取cookie中存放的区域
            var XJAreaNameVar = Request.Cookies["XJAreaNameVar"];
            var userid = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == userid);

            var xJAreaName = "";
            //默认以账号关联区域为主
            if (entity.XJArea.IsNotBlank())
            {
                xJAreaName = entity.XJArea; //账号若关联巡检区域则只显示该区域内车辆
            }
            //cookie巡检区域不为空时
            if (XJAreaNameVar.IsNotBlank())
            {
                if (XJAreaNameVar == "全部")
                {
                    xJAreaName = null;
                }
                else
                {
                    xJAreaName = XJAreaNameVar;
                }
            }

            var InstallData = _context.Install.Where(x => !x.IsDeleted).ToList();
            var CKSIMInfoData = _context.CKSIMInfo.Where(x => !x.IsDeleted).ToList();
            if (xJAreaName != "")
            {
                InstallData = InstallData.Where(x => x.xJAreaName == xJAreaName).ToList();
            }

            List<string> list = new List<string>();

            //------------------------协调-----------------------
            //未阅数ps：过滤条件：查阅显示为“未阅”
            var WYS = InstallData.Where(x => !x.IsDeleted && x.YNConsult == "未阅").ToList();
            //未安排数ps：过滤条件：是否安排安装“否”并是否需要技术到现场为“是”
            var WAPS = InstallData.Where(x => !x.IsDeleted && x.IsdistributeLeaflets == "否" && x.YNTechnologyScene == true).ToList();
            //数量异常数ps：过滤条件：数量是否异常为“是”
            var SLYCS = InstallData.Where(x => !x.IsDeleted && x.NumberYNAbnormal == "数量异常").ToList();

            var A = WYS.Count + "|" + WAPS.Count + "|" + SLYCS.Count;
            list.Add(A);

            //-----------------------仓库-----------------------
            //未备货数ps：过滤条件：备货情况为“未备货”并“是否需要仓库备货”为“是”
            var WBHS = InstallData.Where(x => !x.IsDeleted && x.IsStock == "未备货").ToList();
            //未备齐数ps：过滤条件：备货情况为“未备齐”并“是否需要仓库备货”为“是”
            var WBQS = InstallData.Where(x => !x.IsDeleted && x.IsStock == "未备齐").ToList();

            var B = WBHS.Count + "|" + WBQS.Count;
            list.Add(B);

            //-----------------------平台-----------------------
            CKSIMInfoFilters filters = new CKSIMInfoFilters();
            filters.ynPlatform = "否";
            filters.page = 1;
            filters.rows = 100000;
            filters.sord = "asc";

            var WSPTS = await _platformService.SearchAsyncKB(filters).ConfigureAwait(false);

            CKSIMInfoFilters filters_ = new CKSIMInfoFilters();
            filters_.YNPlatformNameHY = false;
            filters_.YNPlatformNameHYText = "未上货运";
            filters_.page = 1;
            filters_.rows = 100000;
            filters_.sord = "asc";
            var WSHYS = await _platformService.SearchAsyncKB(filters_).ConfigureAwait(false);

            var C = WSPTS.rows.Count + "|" + WSHYS.rows.Count;
            list.Add(C);

            return Json(list);
        }

        #endregion

        [HttpPost]
        [IgnoreRightFilter]
        public string GetCacheData(string key)
        {
            var data = _dataCacheService.GetDataCache(key);
            var rsObj = new { data };
            string rs = JsonHelper.GetJson(rsObj);
            return rs;
        }
    }
}