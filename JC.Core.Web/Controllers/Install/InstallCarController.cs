using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel;
using JC.Core.Data;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 安装车辆数据
    /// </summary>
    [Authorize]
    public class InstallCarController : Controller
    {
       
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly IInstallCarService _installCarService;

        public InstallCarController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, IInstallCarService installCarSvc)
        {
           
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _installCarService = installCarSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("历史车辆-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 详情审核页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-详情页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _installCarService.SelectProcessFindAsync(id);

            //var model = _mapper.Map<InstallDto, InstallUpdateDto>(dto);

            return View(dto);


        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(CKSIMInfoFilters filters)
        {
            var result = await _installCarService.SearchAsync(filters);
            //if (result.rows.Count != 0)
            //{
            //    for (var i = 0; i < result.rows.Count; i++)
            //    {
            //        var entity =  _context.Install.FirstOrDefault(u => u.Id == result.rows[i].InstallID);
            //        if (entity!=null)
            //        {
            //            result.rows[i].Bussiness = entity.Bussiness;
            //            result.rows[i].CostomerName = entity.CostomerName;
            //        }


            //    }
            //}


            return Json(result);

        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel(CKSIMInfoFilters filter)
        {
            var result = await _installCarService.ImportExcelcar(filter);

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