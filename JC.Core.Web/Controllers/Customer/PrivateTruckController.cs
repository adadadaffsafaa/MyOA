using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    public class PrivateTruckController : Controller
    {
        private readonly IBasicInformationService _basicInformationService;
        private readonly IUserService _userService;
        private readonly IPrivateTruckService _privateTruckService;
        private readonly IMapper _mapper;

        public PrivateTruckController(IMapper mapper, IUserService userService, IPrivateTruckService privateTruckService)
        {
            _userService = userService;
            _privateTruckService = privateTruckService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("客户档案-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var editRight = _userService.HasRightAsync(userid, "/CustomerArchives/Edit").Result;

            @ViewBag.EditRight = editRight;

            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("客户档案-搜索页面")]
        public async Task<IActionResult> GetListWithPager(PrivateTruckFilters filters)
        {
            var result = await _privateTruckService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 跟进
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var entity = await _privateTruckService.FindAsync(id).ConfigureAwait(false);
            var dto = _mapper.Map<BasicInformationDto, BasicInformationUpdateDto>(entity);
            return View(dto);
        }

    }
}
