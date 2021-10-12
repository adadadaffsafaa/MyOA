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
    /// 维护数据
    /// </summary>
    [Authorize]
    public class MaintainSelectController : Controller
    {
        private readonly IMaintainSelectService _maintainselectService;
        private readonly IMapper _mapper;

        public MaintainSelectController(IMaintainSelectService maintainselectService, IMapper mapper)
        {
            _maintainselectService = maintainselectService;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 查看功能：根据ID查出相应数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("查看维护信息")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Select(string id)
        {
            var maintaindata  = new MaintainSelectDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                Area = "洋浦",
                CostomerName = "海南佳创天狮",
                CostomerType = "新客户",
                MotorCadeName = "海口速速通洋浦",
                CarNum = "琼A6J234",
                CarNumber = "L20",
                Bussiness="李小毛",
                AbnormalType = "不在线",
                AbnormalTime = "2019-10-05 12:00:00",
                MaintainDate = "2019-10-15",
                troubleMess = "车正常停",
                MaintainMatter = "维护时提前给车队打电话",
                maintainMess = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",
                ProcessMess = "更换设备",
                DutyMan = "林先业",
                WorkMan = "石军",
                WorkMan1 = "符诺",
                IsSign = "是",
                Remarks = "测试",

            };
            var model = _mapper.Map<MaintainSelectDto, MaintainSelectDto>(maintaindata);

            ViewBag.EditID = model.Id;//删除用的ID
            return View(maintaindata);
        }


        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(MaintainSelectFilters filters)
        {
            //var result = await _xjuserService.SearchAsync(filters);
            var maintaindata = new PagedResult<MaintainSelectDto>();

            var testData = new MaintainSelectDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                Area = "洋浦",
                CostomerName = "海南佳创天狮",
                CostomerType = "新客户",
                MotorCadeName = "海口速速通洋浦",
                CarNum = "琼A6J234",
                CarNumber = "L20",
                AbnormalType = "不在线",
                AbnormalTime = "2019-10-05 12:00:00",
                MaintainDate = "2019-10-15",
                troubleMess = "车正常停",
                maintainMess = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",
                DutyMan = "林先业",
                WorkMan = "石军",
                WorkMan1 = "符诺",
                IsSign = "是",
                Remarks = "测试",

            };
            var testData1 = new MaintainSelectDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71dg",
                Area = "海口",
                CostomerName = "海南佳创天狮",
                CostomerType = "新客户",
                MotorCadeName = "散装白车队",
                CarNum = "琼A6J235",
                CarNumber = "L21",
                AbnormalType = "不在线",
                AbnormalTime = "2019-10-05 12:00:00",
                MaintainDate = "2019-10-15",
                troubleMess = "车正常停",
                maintainMess = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",
                DutyMan = "林先业",
                WorkMan = "石军",
                WorkMan1 = "符诺",
                IsSign = "是",
                Remarks = "测试",
            };

            maintaindata.rows.Add(testData);
            maintaindata.rows.Add(testData1);

            maintaindata.records = 2;
            maintaindata.page = 1;
            maintaindata.pagesize = 10;

            return Json(maintaindata);
        }


    }
}