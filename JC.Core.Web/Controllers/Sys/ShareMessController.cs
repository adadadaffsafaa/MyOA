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

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 技术心得
    /// </summary>
    [Description("技术心得控制器")]
    [Authorize]
    public class ShareMessController : Controller
    {
        private readonly IShareMessService _shareMessService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public ShareMessController(IShareMessService shareMessService, IMapper mapper, IUserService userSvc)
        {
            _shareMessService = shareMessService;
            _mapper = mapper;
            _userService = userSvc;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("技术心得-首页")]
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "ShareMess", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "ShareMess", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "ShareMess", "ShareMess_DataLog");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;
            return View();
        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(ShareMessFilters filters)
        {
            //var shareMess = new PagedResult<ShareMessDto>();

            //var testData = new ShareMessDto
            //{
            //    Id = "00d5aa4ef36c4a06879851775cbe71df",
            //    TroubleMess = "不在线",
            //    ShareMess = "检查SIM卡及车上电源",
            //    ShareMan = "林先业",
            //    ShareDate = "2019-11-12"
            //};
            //var testData1 = new ShareMessDto
            //{
            //    Id = "00d5aa4ef36c4a06879851775cbe71df",
            //    TroubleMess = "经常不定位",
            //    ShareMess = "检查gps天线，将天线移到车外",
            //    ShareMan = "林先业",
            //    ShareDate = "2019-11-12"
            //};

            //shareMess.rows.Add(testData);
            //shareMess.rows.Add(testData1);

            //shareMess.records = 2;
            //shareMess.page = 1;
            //shareMess.pagesize = 10;

            var shareMess = await _shareMessService.SearchAsync(filters);

            return Json(shareMess);
        }

        /// <summary>
        /// 查看功能：根据ID查出相应数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("技术心得-查看技术心得页面")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> SelectShareMess(string id)
        {
            //查表数据
            var dto = await _shareMessService.SearchAsyncShareMess(id);

            return View(dto);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("技术心得-添加页面")]
        public IActionResult Add()
        {
            return View(new ShareMessAddDto());
        }

        /// <summary>
        /// 添加:操作
        /// </summary>
        /// <returns></returns>
        [Description("技术心得-添加操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        public async Task<IActionResult> Add(ShareMessAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _shareMessService.AddAsync(dto);
                ViewBag.AddID = result;
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("技术心得-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _shareMessService.FindAsync(id);
            var model = _mapper.Map<ShareMessDto, ShareMessUpdateDto>(dto);

            return View(model);
        }

        /// <summary>
        /// 编辑-实现更新
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Description("技术心得-编辑更新操作")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ShareMessUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _shareMessService.UpdateAsync(dto);
                ViewBag.EditID = dto.Id;

                return RedirectToAction("Index");
                //return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("技术心得-删除操作")]
        public async Task<IActionResult> Delete([FromBody]IEnumerable<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _shareMessService.DeleteAsync(ids);
            }
            return Json(result);
        }

    }
}