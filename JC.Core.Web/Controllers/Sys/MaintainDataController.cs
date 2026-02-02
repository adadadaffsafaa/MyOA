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
using JC.Core.Infrastructure;
using System.ComponentModel;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JC.Core.Data.Entity.XJData;
using JC.Core.Models.Sys;
//using Senparc.Weixin.MP.Sample.CommonService;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 维护数据
    /// </summary>
    [Authorize]
    public class MaintainDataController : Controller
    {
        private readonly IMaintainDataService _maintaindataService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;

        public MaintainDataController(IMaintainDataService maintaindataService, IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService)
        {
            _maintaindataService = maintaindataService;
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-首页")]
        public IActionResult Index()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "MaintainData", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "MaintainData", "Process");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "MaintainData", "MaintainData_DataLogIndex");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;

            //导出
            var recordurl3 = string.Format("/{0}/{1}", "MaintainData", "btnInpor");
            var ImportExcel = _userService.HasRightAsync(userid, recordurl3).Result;
            @ViewBag.ImportExcel = ImportExcel;

            //批量派单
            var recordurl4 = string.Format("/{0}/{1}", "MaintainData", "btnBatchSendOrders");
            var batchSendOrders = _userService.HasRightAsync(userid, recordurl4).Result;
            @ViewBag.BatchSendOrders = batchSendOrders;

            //批量结单
            var recordurl5 = string.Format("/{0}/{1}", "MaintainData", "btnBatchStatement");
            var batchStatement = _userService.HasRightAsync(userid, recordurl5).Result;
            @ViewBag.BatchStatement = batchStatement;

            //逻辑删除
            var recordurl6 = string.Format("/{0}/{1}", "MaintainData", "btnDel");
            var del = _userService.HasRightAsync(userid, recordurl6).Result;
            @ViewBag.DelRight = del;

            //添加按钮
            var recordurl7 = string.Format("/{0}/{1}", "MaintainData", "Add");
            var Add = _userService.HasRightAsync(userid, recordurl7).Result;
            @ViewBag.AddRight = Add;

            //业务添加按钮
            var recordurl8 = string.Format("/{0}/{1}", "MaintainData", "BusinessAdd");
            var BusinessAdd = _userService.HasRightAsync(userid, recordurl8).Result;
            @ViewBag.BusinessAddRight = BusinessAdd;

            return View();
        }

        /// <summary>
        /// 异常单首页
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-异常单首页")]
        public IActionResult AbnormalIndex()
        {
            //2020-6-8权限：查看、处理、操作记录若没有权限，则不用显示此列
            var userid = User.Identity.GetLoginUserId();
            //查看按钮
            var recordurl = string.Format("/{0}/{1}", "MaintainData", "Select");
            var Select = _userService.HasRightAsync(userid, recordurl).Result;
            @ViewBag.Select = Select;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "MaintainData", "Process");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.Edit = Edit;

            //操作记录
            var recordurl2 = string.Format("/{0}/{1}", "MaintainData", "MaintainData_DataLogIndex");
            var DataLog = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.DataLog = DataLog;

            //导出
            var recordurl3 = string.Format("/{0}/{1}", "MaintainData", "btnInpor");
            var ImportExcel = _userService.HasRightAsync(userid, recordurl3).Result;
            @ViewBag.ImportExcel = ImportExcel;

            //批量派单
            var recordurl4 = string.Format("/{0}/{1}", "MaintainData", "btnBatchSendOrders");
            var batchSendOrders = _userService.HasRightAsync(userid, recordurl4).Result;
            @ViewBag.BatchSendOrders = batchSendOrders;

            //批量结单
            var recordurl5 = string.Format("/{0}/{1}", "MaintainData", "btnBatchStatement");
            var batchStatement = _userService.HasRightAsync(userid, recordurl5).Result;
            @ViewBag.BatchStatement = batchStatement;

            //逻辑删除
            var recordurl6 = string.Format("/{0}/{1}", "MaintainData", "btnDel");
            var del = _userService.HasRightAsync(userid, recordurl6).Result;
            @ViewBag.DelRight = del;

            //添加按钮
            var recordurl7 = string.Format("/{0}/{1}", "MaintainData", "Add");
            var Add = _userService.HasRightAsync(userid, recordurl7).Result;
            @ViewBag.AddRight = Add;

            //业务添加按钮
            var recordurl8 = string.Format("/{0}/{1}", "MaintainData", "BusinessAdd");
            var BusinessAdd = _userService.HasRightAsync(userid, recordurl8).Result;
            @ViewBag.BusinessAddRight = BusinessAdd;

            return View();
        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-添加页面")]
        public IActionResult Add()
        {
            return View(new MaintainDataAddDto());
        }

        /// <summary>
        /// 业务添加
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-业务添加页面")]
        public IActionResult BusinessAdd()
        {
            return View(new MaintainDataAddDto());
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护跟进-查看页面")]
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _maintaindataService.FindAsyncselect(id);
            //var model = _mapper.Map<MaintainDataDto, MaintainDataDto>(maintaindata);
            if (dto.CarAbnormal_ID != null)
            {
                var entity = await _context.CarAbnormal.FirstOrDefaultAsync(u => u.Id == dto.CarAbnormal_ID);
                if (entity != null) { ViewBag.TerminalID = entity.TerminalID; }
            }
            if (dto.AbnormalTime != null)
            {
                TimeSpan span = DateTime.Now.Subtract(dto.AbnormalTime.Value);
                ViewBag.day = span.Days;//天
                ViewBag.hour = span.Hours;//时
                ViewBag.minutes = span.Minutes;//分
            }
            else
            {
                ViewBag.day = "0";//天
                ViewBag.hour = "0";//时
                ViewBag.minutes = "0";//分
            }

            ViewBag.EditID = dto.Id;   //ID
            return View(dto);
        }


        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护跟进-处理页面")]
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _maintaindataService.FindAsync(id);

            var model = _mapper.Map<MaintainDataDto, MaintainDataUpdateDto>(dto);

            if (dto.AbnormalTime != null)
            {
                TimeSpan span = DateTime.Now.Subtract(dto.AbnormalTime.Value);
                ViewBag.day = span.Days;//天
                ViewBag.hour = span.Hours;//时
                ViewBag.minutes = span.Minutes;//分
            }
            else
            {
                ViewBag.day = "0";//天
                ViewBag.hour = "0";//时
                ViewBag.minutes = "0";//分
            }
            if (model.ProcessMess != null)
            {
                model.ProcessMess = Convert.ToString(model.ProcessMess).Split("|")[1];
            }


            //当前登录人ID
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            ViewBag.EditID = model.Id;//删除用的ID
            return View(model);
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("维护跟进-处理操作")]
        public async Task<IActionResult> Process(MaintainDataUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _maintaindataService.UpdateAsync(dto);
                if(result)
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }


        /// <summary>
        /// 批量处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护跟进-批量处理页面")]
        public async Task<IActionResult> AllProcess(string id)
        {
            //      var dto = await _userService.FindAsync(id);
            //      var model = _mapper.Map<UserDto, UserUpdateDto>(dto);
            var xjcardata = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                LoginName = "hksstwl",
                Area = "洋浦",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                BossTel = "陈总18876994560",
                Bussiness = "李小毛",
                CarNum = "琼A6J234, 琼A6J235, 琼A6J236, 琼A6J237, 琼A6J238, 琼A6J239",
                FollowUp = "2019-06-05 10:12:00 车正常停-马静",
                Remarks = "",
            };

            var model = _mapper.Map<XJCarDataDto, XJCarDataDto>(xjcardata);

            ViewBag.EditID = model.Id;//删除用的ID
            return View(xjcardata);
        }

        /// <summary>
        /// 变更车队联系人
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> SetMotorCadeName(string id)
        {
            //      var dto = await _userService.FindAsync(id);
            //      var model = _mapper.Map<UserDto, UserUpdateDto>(dto);
            var xjcardata = new XJCarDataDto
            {
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
            };

            var model = _mapper.Map<XJCarDataDto, XJCarDataDto>(xjcardata);

            ViewBag.EditID = model.Id;//删除用的ID
            return View(xjcardata);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("维护跟进-添加操作")]
        public async Task<IActionResult> Add(MaintainDataAddDto dto)
        {

            var userid = User.Identity.GetLoginUserId();
            dto.UserID = userid;
            dto.Creator = User.Identity.GetLoginUserName(); ;
            if (ModelState.IsValid)
            {
                var result = await _maintaindataService.AddAsync(dto);

                if (result.IsNotBlank())

                    return Json(result);
                //return RedirectToAction("Index", "CloseWindows");
                //return RedirectToAction("Index");

            }
            return View(dto);
        }

        /// <summary>
        /// 业务添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("维护跟进-业务添加操作")]
        public async Task<IActionResult> BusinessAdd(MaintainDataAddDto dto)
        {

            dto.UserID = User.Identity.GetLoginUserId();
            dto.UserName = User.Identity.GetLoginUserName();
            var result = await _maintaindataService.BusinessAddAsync(dto);
            return Json(result);
        }

        /// <summary>
        /// 批量派单
        /// </summary>
        /// <param name="ids">维护车辆</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护跟进-批量派单")]
        public async Task<IActionResult> BatchSendOrders(string id)
        {
            var model = new MaintainDataUpdateDto();
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            model.Id = id;

            var result = await _maintaindataService.GetCarNumsByIds(id);
            if(null != result)
            {
                model = result;
            }

            return View(model);
        }

        /// <summary>
        /// 判断是否存在未完成或异常车辆
        /// </summary>
        /// <param name="ids">维护车辆</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护跟进-批量结单")]
        public async Task<IActionResult> IsOverExists(string id)
        {
            var result = await _maintaindataService.IsOverExistsAsync(id);
            
            return Json(result);
        }

        /// <summary>
        /// 批量结单
        /// </summary>
        /// <param name="ids">维护车辆</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护跟进-批量结单")]
        public async Task<IActionResult> BatchStatement(string id)
        {
            var model = new MaintainDataUpdateDto();
            var userid = User.Identity.GetLoginUserId();
            ViewBag.UserID = userid;
            model.Id = id;

            var result = await _maintaindataService.GetCarNumsByIds(id);
            if (null != result)
            {
                model = result;
            }

            return View(model);
        }

        /// <summary>
        /// 批量更新派单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护跟进-批量更新派单信息")]
        public async Task<IActionResult> UpdateBatchSendOrders(MaintainDataUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            dto.UserID = userid;

            if (ModelState.IsValid)
            {
                var flag = await _maintaindataService.UpdateOrdersInfoAsync(dto);
                if (flag)
                    return RedirectToAction("Index", "CloseWindows");
            }

            return View(dto);
        }

        /// <summary>
        /// 批量更新结单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("维护跟进-批量更新派单信息")]
        public async Task<IActionResult> UpdateBatchStatement(MaintainDataUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            dto.UserID = userid;

            if (ModelState.IsValid)
            {
                var flag = await _maintaindataService.UpdateStatementInfoAsync(dto);
                if (flag)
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
        [Description("维护跟进-编辑操作")]
        public async Task<IActionResult> Edit(MaintainDataUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _maintaindataService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        //public async Task<IActionResult> Delete([FromBody]List<string> ids)
        //{
        //    var result = new JsonResultModel<bool>();
        //    if (ids.AnyOne())
        //    {
        //        result.flag = await _userService.DeleteAsync(ids);
        //    }
        //    return Json(result);
        //}

        /// <summary>
        /// 删除(真实删除)
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("维护跟进-真实删除")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Delete(string id)
        {
            var result = new JsonResultModel<bool>();
            if (id.AnyOne())
            {
                result.flag = await _maintaindataService.DeleteAsync(id);
            }
            return Json(result.flag);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("维护跟进-删除")]
        public async Task<IActionResult> BtnDel([FromBody] MaintainDataDeleteRequest request)
        {
            var result = new JsonResultModel<bool>();
            if (request != null && request.Ids.AnyOne() && !string.IsNullOrWhiteSpace(request.DeleteReason))
            {
                result.flag = await _maintaindataService.DeleteAsync(request.Ids, User.Identity.Name, request.DeleteReason).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量删除(真实删除)
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("维护跟进-真实删除")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> DeleteIds(string ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _maintaindataService.DeleteByIdsAsync(ids);
            }
            return Json(result.flag);
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> ImportExcel1(MaintainDataFilters filter)
        {
            var data = await _maintaindataService.ImportExcel(filter);

            return Json(data);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(MaintainDataFilters filters)
        {
            var result = await _maintaindataService.SearchAsync(filters);


            //优化列表的是否安排维护字段
            foreach (var item in result.rows)
            {
                //是否安排维护人员/技服人员
                if (item.IsMaintain == null || item.IsMaintain == "" || item.IsMaintain == "null")//当未选择安排维护人员
                {
                    item.IsMaintainAndJF = "未安排/" + item.DutyMan;
                }
                else
                {
                    item.IsMaintainAndJF = item.IsMaintain + "/" + item.DutyMan;
                }

                //优化界面只显示一条最新跟进_______________________
                if (item.maintainMess != null && item.maintainMess != "")
                {
                    string[] strArr_FollowUp = item.maintainMess.Split("\r\n");
                    var strArray = strArr_FollowUp.Where(s => !string.IsNullOrEmpty(s)).ToArray();//去掉最后一个空元素
                    int length = strArray.Length;
                    string str = strArray[length - 1];
                    //将分割好的值赋值
                    item.maintainMess = str;
                }
                //_________________________________________________

            }

            return Json(result);
        }




        /// <summary>
        /// 查看车队联系人数据____________________________________
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护跟进-查看车队联系人")]
        public IActionResult SelectMotorCadeName(string id)
        {
            ViewBag.XJDataID = id;
            return View();
        }

        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_MotorCadeName(string id, XJDataFilters filters)
        {
            var xjcardata = new PagedResult<XJCarDataDto>();

            var testData = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                AbnormalTime = "",
                Q3maintain = "",
                Remarks = "",
            };
            var testData1 = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71dg",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董晓凤18876994560",
                AbnormalTime = "2019-10-05 12:00:00",
                Q3maintain = "马静",
                Remarks = "车队报变更电话",
            };
            xjcardata.rows.Add(testData);
            xjcardata.rows.Add(testData1);
            xjcardata.records = 2;
            xjcardata.page = 1;
            xjcardata.pagesize = 10;
            return Json(xjcardata);

        }


        /// <summary>
        /// 查看巡检车辆数据____________________________________
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("维护跟进-查看车辆巡检数据")]
        public IActionResult SelectSum(string id)
        {
            ViewBag.XJDataID = id;
            return View();
        }

        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_CarData(string id, XJDataFilters filters)
        {
            //var dto = await _xjdataService.FindAsync(id);
            var xjcardata = new PagedResult<XJCarDataDto>();

            //dto.Productiondatestring = dto.Productiondate.ToString("yyyy-MM-dd");
            //dto.Scrapdatestring = dto.Scrapdate != null ? Convert.ToDateTime(dto.Scrapdate).ToString("yyyy-MM-dd") : "";
            //dto.Testingdatestring = dto.Testingdate != null ? Convert.ToDateTime(dto.Testingdate).ToString("yyyy-MM-dd") : "";
            //dto.Nexttestingdatestring = dto.Nexttestingdate != null ? Convert.ToDateTime(dto.Nexttestingdate).ToString("yyyy-MM-dd") : "";
            //dto.Repairdatestring = dto.Repairdate != null ? Convert.ToDateTime(dto.Repairdate).ToString("yyyy-MM-dd") : "";
            //dto.Nextrepairdatestring = dto.Nextrepairdate != null ? Convert.ToDateTime(dto.Nextrepairdate).ToString("yyyy-MM-dd") : "";

            //ViewBag.Faceqname = dto.Faceqname;//车辆牌照
            //ViewBag.EditID = dto.Id;//删除用的ID
            //if (dto.Equipmentstatus == "报废")
            //{
            //    ViewBag.baofei = 1;
            //}
            //else
            //{
            //    ViewBag.baofei = 0;
            //}

            var testData = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71df",
                LoginName = "hksstwl",
                Area = "洋浦",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                CarNum = "琼A6J234",
                DriverTel = "董18876994560",
                NormalFlg = "是",
                AbnormalType = "不在线",
                AbnormalTime = "2019-10-05 12:00:00",
                AbnormalDate = "16天",
                FollowUp = "车正常停",
                Q3maintain = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",

                Remarks = "测试",
            };
            var testData1 = new XJCarDataDto
            {
                Id = "00d5aa4ef36c4a06879851775cbe71dg",
                LoginName = "hksstwl",
                Area = "洋浦",
                MotorCadeName = "海口速速通洋浦",
                MotorCadeTel = "董18876994560",
                CarNum = "琼A6J235",
                DriverTel = "",
                NormalFlg = "否",
                AbnormalType = "",
                AbnormalTime = "",
                AbnormalDate = "",
                FollowUp = "",
                Q3maintain = "1、2019-06-05 10:12:00 车正常停-马静；2、2019-06-05 10:12:00 车正常停-马静；3、2019-06-05 10:12:00 车正常停-马静",

                Remarks = "测试",
            };
            xjcardata.rows.Add(testData);
            xjcardata.rows.Add(testData1);
            xjcardata.records = 2;
            xjcardata.page = 1;
            xjcardata.pagesize = 10;
            return Json(xjcardata);

        }




        /// <summary>
        /// 查看功能：根据车牌号查出相应数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据车牌号查出相应数据")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Getcar(string CarNum)
        {
            var dto = await _maintaindataService.Getcar(CarNum);

            return Json(dto);
        }

        //根据车牌查看维护跟进表是否存在此车维护单
        [Description("根据车牌查看维护跟进表是否存在此车维护单")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetcarInNo(string CarNum)
        {
            var dto = _context.MaintainData.Where(x => !x.IsDeleted && x.CarNum == CarNum).ToList();

            var YN = 0;
            if (dto.Count() != 0)
            {
                YN = 1;
            }

            return Json(YN);
        }

        //根据车牌查看维护跟进表是否存在此车维护单
        [Description("根据车牌查看维护跟进表是否存在此车维护单")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> BusinessAddGetcarInNo(string carNum)
        {
            var result = await _maintaindataService.BusinessAddGetcarInNoaAsync(carNum).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看功能：计算异常时长
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("计算异常时长")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetAbnormalTime(DateTime AbnormalTime)
        {
            var aaa = "";
            if (AbnormalTime != null)
            {
                TimeSpan span = DateTime.Now.Subtract(AbnormalTime);


                ViewBag.day = span.Days;//天
                ViewBag.hour = span.Hours;//时
                ViewBag.minutes = span.Minutes;//分
                aaa = span.Days + "天" + span.Hours + "时" + span.Minutes + "分";
            }
            else
            {
                ViewBag.day = "0";//天
                ViewBag.hour = "0";//时
                ViewBag.minutes = "0";//分
                aaa = "";
            }

            return Json(aaa);
        }

        /// <summary>
        /// 根据id查询数据，获得json格式
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据维护数据表主键id查询数据")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetMaintainDta_ID(string id)
        {
            var dto = await _maintaindataService.FindAsync(id);

            var model = _mapper.Map<MaintainDataDto, MaintainDataUpdateDto>(dto);

            return Json(model.ISNYStatement);
        }

        /// <summary>
        /// 根据ids查询数据，获得json格式
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("根据维护数据表主键ids查询数据")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetMaintainDta_IDs(string ids)
        {
            MaintainDataUpdateDto model = null;
            var IdArrary = ids.Split(",");
            int i = 0;
            do
            {
                var dto = await _maintaindataService.FindAsync(IdArrary[i]);

                model = _mapper.Map<MaintainDataDto, MaintainDataUpdateDto>(dto);

                i++;
            } while (i < IdArrary.Length);
            

            return Json(model.ISNYStatement);
        }

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetCarnum(CarAbnormalFilters filters, string CarName)
        {
            filters.page = 1;
            filters.rows = 1000;
            filters.carNum = CarName;
            //filters.TypeGroupName = typeGroupName;
            var result = await _maintaindataService.SearchAsync_GetCar(filters);
            return Json(new { value = result.rows });
        }

        /// <summary>
        /// 账号名称
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GettroubleMess()
        {
            var result = await _maintaindataService.SearchtroubleMess();
            return Json(result);
        }

        /// <summary>
        /// 根据车牌校验此车是否已经存在维护单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据车牌校验此车是否已经存在维护单")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetMaintainDataCar(string CarNum)
        {
            var dto = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == CarNum);
            //标示变量
            var ISNOYES = 0;
            if (dto != null)
            {
                //已存在
                ISNOYES = 1;
            }
            else
            {
                //不存在
                ISNOYES = 0;
            }

            return Json(ISNOYES);
        }

        /// <summary>
        /// 根据车牌巡检车辆表中是否有此车
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据车牌巡检车辆表中是否有此车")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> Check_Car(string CarNum)
        {
            var dto = await _context.CarAbnormal.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == CarNum);
            //标识变量
            var ISNOYES = 0;
            if (dto != null)
            {
                //已存在
                ISNOYES = 1;
            }
            else
            {
                //不存在
                ISNOYES = 0;
            }

            return Json(ISNOYES);
        }

        /// <summary>
        /// 根据车牌查询车辆
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("根据车牌查询车辆")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetNumberDel(string CarNum)
        {
            var dto = await _context.MaintainData.FirstOrDefaultAsync(u => !u.IsDeleted && u.CarNum == CarNum);
            //标示变量
            var ISNYStatement = "";
            if (dto.ISNYStatement == "是")
            {
                //已结单
                ISNYStatement = "已结单";
            }
            else
            {
                //未结单
                ISNYStatement = "未结单";
            }

            return Json(ISNYStatement);
        }

        /// <summary>
        /// 删除(Add添加时结单)
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("维护跟进-Add添加时结单")]
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetNumber_Delete(string CarNum)
        {
            var Sel = await _context.MaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.CarNum == CarNum);
            MaintainDataEntity Delete_MaintainData = new MaintainDataEntity()
            {
                Id = Sel.Id
            };
            //根据id查出相对应需要删除的信息
            var entities = _context.MaintainData.Attach(Delete_MaintainData);
            //Remove()起到了标记当前对象为删除状态，可以删除
            _context.MaintainData.Remove(Delete_MaintainData);

            //提交：成功返回true，否则false
            var y = await _context.SaveChangesAsync() > 0;

            return Json(y);
        }

        /// <summary>
        /// 调用接口获取车辆信息【客户名称】【车队】【异常类型】【异常时间】【异常时长】
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> Getcarinfocarnum(string CarNum)
        {
            //创建返回的变量
            var str = "";

            //根据车牌获得终端信息
            var data1 = await _sysService.GetPageList(CarNum);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(data1);
            if (json1["data"].ToString() != "[]")
            {
                //获得车队名称
                var data3 = await _sysService.GetMotorCade(json1["data"][0]["MOTORCADE_ID"].ToString());
                JObject json3 = (JObject)JsonConvert.DeserializeObject(data3);

                //巡检用户
                string CostomerName = "";//客户名称
                var CUSTOMER_ID = json3["data"][0]["CUSTOMER_ID"].ToString();
                //根据车队获得客户名称
                var data4 = await _sysService.GetCustomer(CUSTOMER_ID);
                JObject json4 = (JObject)JsonConvert.DeserializeObject(data4);
                //客户名称
                CostomerName = json4["data"][0]["CUSTOMER_NAME"].ToString();

                //------------计算异常时间，异常时长----------------
                List<string> List = new List<string>();
                List.Add(json1["data"][0]["TERMINALS_ID"].ToString());
                //将集合转为Json格式
                String json = JsonConvert.SerializeObject(List);
                var rs_ZD = await _sysService.GetTerminalsInfo(json1["data"][0]["TERMINALS_ID"].ToString());
                JObject json_ZD = (JObject)JsonConvert.DeserializeObject(rs_ZD);
                var rs_ZDList = json_ZD["response"]["data"].ToList();

                //查询异常间隔时间表
                var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.Where(item => !item.IsDeleted).ToListAsync();
                var JGSJ = CarXJAbnormalTime_Data.FirstOrDefault().CarXJAbnormalTime;//异常时间
                var DW = CarXJAbnormalTime_Data.FirstOrDefault().Company;//单位

                //计算异常时间
                foreach (var item1 in rs_ZDList)
                {
                    var LOCATION_TIME = item1["LOCATION_TIME"];//位置
                    var STATE = item1["STATE"];//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01

                    //车百路终端最后一次传回的位置时间
                    var ssss = LOCATION_TIME.ToString();
                    var CBLLasTime = Convert.ToDateTime(ssss);
                    //当前时间
                    DateTime GetNowTime = DateTime.Now;
                    //目前已经离线的时长
                    System.TimeSpan T3 = GetNowTime - CBLLasTime;

                    string AbnormalType = "";  //异常类型
                    string YNAbnormal = "";    //是否异常
                    DateTime? AbnormalDate = null;//异常时间
                    double getMinute = 0;

                    if (DW == "分钟")
                    {
                        getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                        }
                        else
                        {
                            //在不离线的基础之上，判断是否不定位                                    
                            if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            {
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else //车辆正常时
                            {
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }
                    if (DW == "小时")
                    {
                        getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                        }
                        else
                        {
                            //在不离线的基础之上，判断是否不定位                                    
                            if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            {
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else  //车辆正常时
                            {
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }
                    if (DW == "天")
                    {
                        getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                        getMinute = Convert.ToInt32(getMinute);

                        //判断终端离线时间是否大于设置的异常间隔时间
                        if (getMinute > Convert.ToInt32(JGSJ))
                        {
                            AbnormalType = "离线";//当间隔大于设定时间时，为离线
                            YNAbnormal = "是";
                            AbnormalDate = CBLLasTime;
                        }
                        else
                        {
                            //在不离线的基础之上，判断是否不定位                                   
                            if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                            {
                                AbnormalType = "不定位";
                                YNAbnormal = "是";
                                AbnormalDate = CBLLasTime;
                            }
                            else  //车辆正常时
                            {
                                AbnormalType = "";//当为大于设定时间时，为离线
                                YNAbnormal = "否";
                                AbnormalDate = null;
                                getMinute = 0;
                            }
                        }
                    }

                    //拼接所需数据
                    str = json3["data"][0]["MOTORCADE_NAME"].ToString() + "|" + AbnormalType + "|" + AbnormalDate + "|" + getMinute + "|" + CostomerName;

                }
            }

            return Json(str);
        }

        /// <summary>
        /// 根据id查询维护单信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetIDToMaintainInfo(string id) {
            var MaintainInfo = await _context.MaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id); 
            return Json(MaintainInfo);
        }

        ///// <summary>
        ///// 发送   Send("oMxedjuKst8YuQ6m1LMBiIR85zE0", "吴俊博", "测试", "2021-09-27 16:48:48");
        ///// </summary>
        ///// <returns></returns>        
        //[AllowAnonymous]
        //public async Task<string> Send(string openid, string carORpeople, string title, string content, string endtime)
        //{
        //    var userid = User.Identity.GetLoginUserId();
        //    var templateMessageService = new TemplateMessageService();
        //    try
        //    {
        //        var remark = "";
        //        templateMessageService.RunWXTemplateWarning("", openid, carORpeople, title, content, endtime, remark, "", "hf/pages/index/index");
        //        //templateMessageService.RunWXTemplateWarning(AppId, openid, carORpeople, content, endtime, remark, WxOpenAppId, "");
        //        //templateMessageService.RunWXTemplateWarning(AppId, openid, carORpeople, content, endtime, remark, WxOpenAppId, "");

        //        return "发送成功";
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message.ToString();
        //    }

        //}

        //维护跟进操作日志模块
        #region 维护跟进操作日志

        /// <summary>
        /// 查看操作记录
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-查看操作记录")]
        public IActionResult MaintainData_DataLogIndex(string id)
        {
            ViewBag.id = id;
            return View();
        }

        /// <summary>
        /// 查看操作记录类型
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-查看操作记录类型")]
        public IActionResult MaintainData_DataLogIndexSelect(string id)
        {
            ViewBag.id = id;
            return View();
        }

        /// <summary>
        /// 查看操作记录类型详情
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-查看操作记录类型详情")]
        public IActionResult MaintainData_DataLogIndexSelectDetails(string id)
        {
            ViewBag.id = id;
            return View();
        }

        /// <summary>
        /// 搜索页面操作日志
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <param name="id">维护跟进id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_Operatelog(string id,DataLogFilters filters)
        {
            var OperatelogList = await _maintaindataService.SearchAsync_Operatelog(id, filters);
            return Json(OperatelogList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager_dataLog(string id, DataLogFilters filters)
        {
            var dataLogList = await _maintaindataService.SearchAsync_DataLog(id, filters);
            return Json(dataLogList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager_datalogitem(string id, DataLogFilters filters)
        {
            var datalogitemList = await _maintaindataService.SearchAsync_DataLogItem(id, filters);
            return Json(datalogitemList);
        }

        /// <summary>
        /// 异常结单操作
        /// </summary>
        [IgnoreRightFilter]
        [Description("异常结单操作")]
        public async Task<IActionResult> AbnormalISNYStatement(string id)
        {
            var userName = User.Identity.GetLoginUserName();
            var result = await _maintaindataService.AbnormalISNYStatementAsync(id, userName).ConfigureAwait(false);
            return Json(result);
        }

        #endregion

    }
}