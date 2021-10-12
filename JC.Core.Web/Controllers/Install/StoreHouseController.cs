using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using System;
using HanSa.Core.Models.Sys;
using JC.Core.Infrastructure;
using System.ComponentModel;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.logging;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Interfaces.Install;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.Install;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 安装数据
    /// </summary>
    [Authorize]
    public class StoreHouseController : Controller
    {

        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly IStoreHouseService _storeHouseService;
        private readonly ICKSIMInfoService _cksiminfoService;

        public StoreHouseController(IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService, IStoreHouseService storeHouseService, ICKSIMInfoService cksiminfoSvc)
        {

            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _storeHouseService = storeHouseService;
            _cksiminfoService = cksiminfoSvc;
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
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装跟进-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _storeHouseService.FindAsync(id);

            ////当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            //ViewBag.UserID = userid;
            ViewBag.EditID = dto.Id;//删除用的ID
            return View(dto);

        }

        /// <summary>
        /// 仓库处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("安装跟进-仓库操作处理")]
        public async Task<IActionResult> Process(InstallUpdateDto dto)
        {
            var username = User.Identity.GetLoginUserName();

            var EntityInstall = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);

            //操作人
            EntityInstall.Updater = username;
            //操作时间
            EntityInstall.UpdateTime = DateTime.Now;

            //只修改备货状态
            EntityInstall.IsStock = dto.IsStock;

            var str = await _context.SaveChangesAsync() > 0;


            return RedirectToAction("Index", "CloseWindows");
        }



        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string id, InstallFilters filters)
        {
            var result = await _storeHouseService.SearchAsync(filters);

            foreach (var item_ in result.rows)
            {
                //-------读取配件表为查询数据来源------
                var partsSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.PartsType == "设备").ToList();
                var SBName = "";
                var SBNum = "";
                foreach (var item in partsSB)
                {
                    SBName += item.PartsName + ",";
                    SBNum += item.PartsNum + ",";
                }
                item_.Equipment = SBName;
                item_.EquipmentNumber = SBNum;

                var partsCGPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.PartsType == "常规配件").ToList();
                var CGPJName = "";
                var CGPJNum = "";
                foreach (var item in partsCGPJ)
                {
                    CGPJName += item.PartsName + ",";
                    CGPJNum += item.PartsNum + ",";
                }
                item_.RegularAccessories = CGPJName;
                item_.RegularAccessoriesNumber = CGPJNum;

                var partsSXTPJ = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.PartsType == "摄像头配件").ToList();
                var SXTPJName = "";
                var SXTPJNum = "";
                foreach (var item in partsSXTPJ)
                {
                    SXTPJName += item.PartsName + ",";
                    SXTPJNum += item.PartsNum + ",";
                }
                item_.CameraAccessories = SXTPJName;
                item_.CameraAccessoriesNumber = SXTPJNum;

                var partsCCSB = _context.parts.Where(x => !x.IsDeleted && x.InstallID == item_.Id && x.PartsType == "存储配件").ToList();
                var CCPJName = "";
                var CCPJNum = "";
                foreach (var item in partsSXTPJ)
                {
                    CCPJName += item.PartsName + ",";
                    CCPJNum += item.PartsNum + ",";
                }
                item_.StorageAccessories = CCPJName;
                item_.StorageAccessoriesNumber = CCPJNum;
            }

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
            var result = await _cksiminfoService.SearchAsync(filters, id);
            return Json(result);
        }


        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _cksiminfoService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("安装单跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _storeHouseService.SelectFindAsync(id);

            return View(dto);
        }


    }
}