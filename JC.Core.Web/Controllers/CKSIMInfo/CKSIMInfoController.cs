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
            var userName = User.Identity.GetLoginUserName();
            dto.Updater = userName;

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

                //符合这三个条件说明已经添加数据到基础资料，需要更新基础资料数据跟新装挂账数据
                //在更新数据时候记录下来更新的数据，以便排查
                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.CKSIMInfoId == dto.Id);
                if(basicInformation != null)
                {
                    if (basicInformation.FrameNumber != dto.FrameNumber)
                    {
                        basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将车架号由" + basicInformation.FrameNumber + "变更为" + dto.FrameNumber + "\n" + basicInformation.Remarks;
                        basicInformation.FrameNumber = dto.FrameNumber;
                    }
                    if (basicInformation.SimID != dto.SimNumber)
                    {
                        basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将Sim卡号由" + basicInformation.SimID + "变更为" + dto.SimNumber + "\n" + basicInformation.Remarks;
                        basicInformation.SimID = dto.SimNumber;
                    }
                    if (basicInformation.CarNum != dto.CarNum)
                    {
                        basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将车牌号由" + basicInformation.CarNum + "变更为" + dto.CarNum + "\n" + basicInformation.Remarks;
                        basicInformation.CarNum = dto.CarNum;
                    }
                    if (basicInformation.TerminalID != dto.EquipmentID)
                    {
                        basicInformation.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将车载号由" + basicInformation.TerminalID + "变更为" + dto.EquipmentID + "\n" + basicInformation.Remarks;
                        basicInformation.TerminalID = dto.EquipmentID;
                    }

                    var installAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.BasicInformationId == basicInformation.Id);
                    if(installAccount != null)
                    {
                        if(installAccount.CarNum != dto.CarNum)
                        {
                            installAccount.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将车牌号由" + installAccount.CarNum + "变更为" + dto.CarNum + "\n" + installAccount.Remarks;
                            installAccount.CarNum = dto.CarNum;
                        }
                        if (installAccount.TerminalID != dto.EquipmentID)
                        {
                            installAccount.Remarks = " 【在" + DateTime.Now + "时刻，" + userName + "编辑了安装单车辆信息，系统同步更新了数据，将车载号由" + installAccount.TerminalID + "变更为" + dto.EquipmentID + "\n" + installAccount.Remarks;
                            installAccount.TerminalID = dto.EquipmentID;
                        }
                    }
                }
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
        /// 校验导入的ID是否已存在于basicinformation的TerminalID，以及Excel表格本身是否有重复的ID
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> CheckUploadFiles(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            foreach (var f in file)
            {
                var result = await _cksiminfoService.CheckUploadFiles(f);
                return Json(result);
            }
            return Json(new CheckUploadFilesResult());
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <param name="id"></param>
        /// <param name="importAll">是否导入全部（包含已存在的ID），true=导入全部，false=仅导入未存在的ID</param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> UploadFiles(List<IFormFile> files, string id, bool importAll = false)
        {
            var file = Request.Form.Files;
            var username = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _cksiminfoService.UploadFiles(f, id, username, importAll);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 校验设备ID是否已存在于基础资料的TerminalID
        /// </summary>
        /// <param name="equipmentId">设备ID</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> CheckEquipmentId(string equipmentId)
        {
            if (equipmentId.IsBlank() || equipmentId.Length < 11)
            {
                return Json(new { exists = false });
            }

            var exists = await _context.BasicInformation
                .AnyAsync(x => !x.IsDeleted && x.TerminalID == equipmentId);

            return Json(new { exists });
        }

    }
}