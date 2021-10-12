using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Http;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace JC.Core.Web.CKSIMInfo.Controllers
{
    /// <summary>
    /// CKSIMInfo
    /// </summary>
    [Authorize]
    public class CKSIMInfoController : Controller
    {
        private readonly ICKSIMInfoService _cksiminfoService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public CKSIMInfoController(ICKSIMInfoService cksiminfoSvc, IMapper mapper, MySQLContext context)
        {
            _cksiminfoService = cksiminfoSvc;
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add(string id)
        {

            CKSIMInfoAddDto dto = new CKSIMInfoAddDto();
             dto.InstallID = id;//新装主表ID
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _cksiminfoService.FindAsync(id);
            var model = _mapper.Map<CKSIMInfoDto, CKSIMInfoUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 编辑车辆信息页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装编辑-编辑车辆信息页面")]
        public async Task<IActionResult> EditCKSimCarInfo(string id)
        {
            var dto = await _cksiminfoService.FindAsync(id);
            var InstallDto = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.InstallID);
            var model = _mapper.Map<CKSIMInfoDto, CKSIMInfoUpdateDto>(dto);

            model.PlatformName = InstallDto.PlatformName;//平台名称
            model.YNTechnologyScene = InstallDto.YNTechnologyScene;//是否需要技术到现场

            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CKSIMInfoAddDto dto)
        {
            var username = User.Identity.GetLoginUserName();
            dto.CkOperator = username;
            dto.Creator = username;
            if (ModelState.IsValid)
            {
                var result = await _cksiminfoService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CKSIMInfoUpdateDto dto)
        {

            if (ModelState.IsValid)
            {
                var result = await _cksiminfoService.UpdateAsync(dto);
               
                if (result)
                   //return RedirectToAction("Process","StoreHouse", new { id = dto.InstallID });
                return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑车辆信息页面-操作
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [Description("安装编辑-编辑车辆信息页面-操作")]
        public async Task<IActionResult> EditCKSimCarInfo(CKSIMInfoUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserName = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            dto.Updater = UserName.RealName;

            var Entity = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            Entity.UsedCar = dto.UsedCar;
            Entity.CarNum = dto.CarNum;
            Entity.FrameNumber = dto.FrameNumber;
            Entity.SimNumber = dto.SimNumber;
            Entity.EquipmentID = dto.EquipmentID;
            Entity.CarInfoISComplete = dto.CarInfoISComplete;//车辆资料是否齐全
            Entity.ZLSFBQ = dto.ZLSFBQ;//货运资料是否齐全
            Entity.OwnerPhone = dto.OwnerPhone;//车主实名认证电话
            Entity.Enclosure = dto.Enclosure;//图片附件
            var InstallEntity = await _context.Install.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Entity.InstallID);

            if (InstallEntity.OnThePlatform == "是" && InstallEntity.YNTechnologyScene == false && Entity.CarInfoISComplete == true)
            {
                Entity.XTYNExamine = "已审核";//已审核
            }
            else
            {
                Entity.XTYNExamine = "未审核";//未审核
            }



            var d = await _context.SaveChangesAsync();

            return Json(d);
        }



        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _cksiminfoService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(CKSIMInfoFilters filters,string id)
        {
            var result = await _cksiminfoService.SearchAsync(filters,id);
            return Json(result);
        }


        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> UploadFiles(List<IFormFile> files,string id)
        {
            var file = Request.Form.Files;
            var username = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _cksiminfoService.UploadFiles(f, id, username);
                return Json(flg);
            }
            return Json("导入失败");
        }

    }
}