using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.XJData;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.XJData;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.XJData;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class APPHistoryMaintainDataController : Controller
    {
        private readonly IHistoryMaintainDataService _HistoryMaintainDataService;
        private readonly IXJUserService _XJUserService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly ISysService _sysService;

        public APPHistoryMaintainDataController(IHistoryMaintainDataService HistoryMaintainDataService, IXJUserService XJUserService, IMapper mapper, MySQLContext context, ISysService sysService)
        {
            _HistoryMaintainDataService = HistoryMaintainDataService;
            _XJUserService = XJUserService;
            _mapper = mapper;
            _context = context;
            _sysService = sysService;
        }

        #region---F7移动端：【历史维护任务】模块---

        //--------------下拉框数据加载---------------
        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务-客户查询")]
        public async Task<IActionResult> GetXJUser()
        {
            try
            {
                List<AppSelectDto> List = new List<AppSelectDto>();
                //车百路：获取客户列表接口
                var CBLXJUserList = await _sysService.GetXJUserList();
                JObject json = (JObject)JsonConvert.DeserializeObject(CBLXJUserList);
                var XJuser = json["data"].ToList();
                foreach (var item in XJuser)
                {
                    AppSelectDto ddr = new AppSelectDto()
                    {
                        id = item["CUSTOMER_ID"].ToString(),
                        Value = item["CUSTOMER_NAME"].ToString(),
                    };
                    List.Add(ddr);
                }
                return Json(List);
            }
            catch (Exception e)
            {

                throw;
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务-车队查询")]
        public async Task<IActionResult> GetMotorcadeinfo()
        {
            try
            {
                List<AppSelectDto> List = new List<AppSelectDto>();
                //车百路：获取车队列表
                var CBLMotorcadeInfoList_ = await _sysService.GetMotorcadeInfoList();
                JObject json = (JObject)JsonConvert.DeserializeObject(CBLMotorcadeInfoList_);
                var MotorcadeinfoList = json["data"].ToList();
                foreach (var item in MotorcadeinfoList)
                {
                    AppSelectDto ddr = new AppSelectDto()
                    {
                        id = item["MOTORCADE_ID"].ToString(),
                        Value = item["MOTORCADE_NAME"].ToString(),
                    };
                    List.Add(ddr);

                }
                return Json(List);
            }
            catch (Exception e)
            {

                throw;
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务-车辆查询")]
        public async Task<IActionResult> GetCarinfo()
        {
            try
            {
                List<AppSelectDto> List = new List<AppSelectDto>();
                var CBLCarList_ = await _sysService.GetCarList();
                JObject json = (JObject)JsonConvert.DeserializeObject(CBLCarList_);
                var CarList = json["data"].ToList();
                foreach (var item in CarList)
                {
                    AppSelectDto ddr = new AppSelectDto()
                    {
                        id = item["TERMINALS_ID"].ToString(),
                        Value = item["DISPLAY_NAME"].ToString(),
                    };
                    List.Add(ddr);
                }
                return Json(List);
            }
            catch (Exception e)
            {

                throw;
            }
        }


        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务-根据【客户】查询车队")]
        public async Task<IActionResult> GetMotoecadeIndoID(string id)
        {
            
                //var dddddd = await _sysService.GetCBLUsers(id);

                List<AppSelectDto> List = new List<AppSelectDto>();
                //车百路：获取车队列表
                var CBLMotorcadeInfoList_ = await _sysService.GetIDMotorcadeInfoList(id);
                JObject json = (JObject)JsonConvert.DeserializeObject(CBLMotorcadeInfoList_);
                var MotorcadeinfoList = json["data"].ToList();
                //循环遍历
                //foreach (var item in MotorcadeinfoList)
                //{
                //    //当参数客户CUSTOMER_ID与车队的CUSTOMER_ID相同时，加进列表list
                //    if (id == item["MOTORCADE_NAME"].ToString())
                //    {
                //        AppSelectDto ddr = new AppSelectDto()
                //        {
                //            id = item["MOTORCADE_ID"].ToString(),
                //            Value = item["MOTORCADE_NAME"].ToString(),
                //        };
                //        List.Add(ddr);
                //    }
                //}
                return Json(List);
      
        }

        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务-根据【车队获得车辆终端】")]
        public async Task<IActionResult> GetCarID(string id)
        {
            try
            {
                List<AppSelectDto> List = new List<AppSelectDto>();
                //车百路：获取车队列表
                var CBLCarList_ = await _sysService.GetCarList();
                JObject json = (JObject)JsonConvert.DeserializeObject(CBLCarList_);
                var CarList = json["data"].ToList();
                //循环遍历
                foreach (var item in CarList)
                {
                    //当参数客户CUSTOMER_ID与车队的CUSTOMER_ID相同时，加进列表list
                    if (id == item["MOTORCADE_ID"].ToString())
                    {
                        AppSelectDto ddr = new AppSelectDto()
                        {
                            id = item["TERMINALS_ID"].ToString(),
                            Value = item["DISPLAY_NAME"].ToString(),
                        };
                        List.Add(ddr);
                    }
                }
                return Json(List);
            }
            catch (Exception e)
            {

                return Json(null);
            }
        }



        //根据条件获取维护数据列表
        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(string id, string timeStart, string timeEnd, string CostomerName, string MotorcadeName, string CarNum)
        {

            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            //获取客户
            var CostomerName_ = "";
            var  CostomerInfo = await _sysService.GetCustomer(CostomerName);
            JObject json = (JObject)JsonConvert.DeserializeObject(CostomerInfo);
            var CostomerNameList = json["data"].ToList();
            foreach (var item in CostomerNameList)
            {
                CostomerName_ = item["CUSTOMER_NAME"].ToString();
            }
            var query = _context.HistoryMaintainData.Where(u => !u.IsDeleted);
            //判断管理员权限
            if (user.RealName == "超级管理员")
            {

            }
            else
            {
                query = _context.HistoryMaintainData.Where(u => !u.IsDeleted && (u.DutyMan == user.RealName || u.WorkMan == user.RealName || u.WorkMan1 == user.RealName));
            }


            //当维护日期不为空时

            if (timeStart != "null")
            {
                DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime = long.Parse(timeStart + "0000000");
                TimeSpan toNow = new TimeSpan(lTime);
                DateTime targetDt_Start = dtStart.Add(toNow);

                query = query.Where(x => x.MaintainDate >= Convert.ToDateTime(targetDt_Start));
            }
            if (timeEnd != "null")
            {
                DateTime dtStart_ = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
                long lTime_ = long.Parse(timeEnd + "0000000");
                TimeSpan toNow_ = new TimeSpan(lTime_);
                DateTime targetDt_End = dtStart_.Add(toNow_);

                query = query.Where(x => x.MaintainDate <= Convert.ToDateTime(targetDt_End));
            }

            //客户
            if (CostomerName != "null")
            {
                query = query.Where(x => x.CostomerName == CostomerName_);
            }

            //车队
            if (MotorcadeName != "null")
            {
                query = query.Where(x => x.MotorCadeName == MotorcadeName);
            }

            //车辆
            if (CarNum != "null")
            {
                query = query.Where(x => x.CarNum == CarNum);
            }

            var queryList = query.OrderBy(x => x.MaintainDate).ToList();

            List<MaintainDataDto> List = new List<MaintainDataDto>();
            foreach (var item in queryList)
            {
                MaintainDataDto str = new MaintainDataDto()
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    MaintainDateString = Convert.ToDateTime(item.MaintainDate).ToString("yyyy-MM-dd"),
                };
                List.Add(str);
            }
            //List.OrderBy(x => x.MaintainDate);


            return Json(List);
        }

        /// <summary>
        /// 历史维护任务详情
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-历史维护任务详情")]
        public async Task<IActionResult> GetID_SelectHitoryMaintainData(string id)
        {
            var HistoryMaintainDataEntityDto = await _context.HistoryMaintainData.FirstOrDefaultAsync(m => !m.IsDeleted && m.Id == id);

            var dto = _mapper.Map<HistoryMaintainDataEntity, HistoryMaintainDataDto>(HistoryMaintainDataEntityDto);
            if (dto.MaintainDate != null)
            {
                dto.MaintainDateString = Convert.ToDateTime(dto.MaintainDate).ToString("yyyy-MM-dd");
            }

            if (dto.ProcessMess != null && dto.Recorder != null && dto.RecorderTime != null)
                HistoryMaintainDataEntityDto.ProcessMess = Convert.ToString(HistoryMaintainDataEntityDto.ProcessMess).Split("  |  ")[1];

            return Json(dto);
        }

        #endregion


    }
}
