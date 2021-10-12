using AutoMapper;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.XJData;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Data;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.XJData
{
    /// <summary>
    /// 联系人历史-控制器
    /// </summary>
    [Description("历史联系人控制器")]
    public class HistoryContactsController : Controller
    {
        private readonly IHistoryContactsService _HistoryContactsService;
        private readonly ICarAbnormalService _CarAbnormalService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;
        public HistoryContactsController(IHistoryContactsService HistoryContactsSvc, ICarAbnormalService _CarAbnormalSvc, IMapper mapper, IUserService userSvc, MySQLContext context)
        {
            _HistoryContactsService = HistoryContactsSvc;
            _CarAbnormalService = _CarAbnormalSvc;
            _mapper = mapper;
            _userService = userSvc;
            _context = context;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("历史联系人-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加-页面
        /// </summary>
        /// <returns></returns>
        [Description("历史联系人-添加页面")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public IActionResult Add()
        {
            return View(new HistoryContactsAddDto());
        }

        /// <summary>
        /// 编辑-页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("历史联系人-编辑页面")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Edit(string id)
        {
            //查表数据
            var dto = await _HistoryContactsService.FindAsync(id);
            var model = _mapper.Map<HistoryContactsDto, HistoryContactsUpdateDto>(dto);

            ViewBag.EditID = model.Id;//删除用的ID

        

            return View(model);
        }

    }
}
