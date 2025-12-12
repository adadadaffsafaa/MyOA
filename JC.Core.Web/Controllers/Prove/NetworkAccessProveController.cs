using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// 入网证明控制器
    /// </summary>
    [Authorize]
    [Description("入网证明控制器")]
    public class NetworkAccessProveController : Controller
    {
        private readonly IUserService _userService;
        private readonly INetworkAccessProveService _networkAccessProveService;

        public NetworkAccessProveController(IUserService userService, INetworkAccessProveService networkAccessProveService)
        {
            _userService = userService;
            _networkAccessProveService = networkAccessProveService;
        }

        /// <summary>
        /// 入网证明-列表页
        /// </summary>
        /// <returns></returns>
        [Description("入网证明-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var selectRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/Select").Result;
            var addRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/Add").Result;
            var notFullAddRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/NotFullAdd").Result;
            var blankAddRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/BlankAdd").Result;
            var editRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/Edit").Result;
            var blankEditRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/BlankEdit").Result;
            var blankDeleteRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/BlankDelete").Result;
            var deleteRight = _userService.HasRightAsync(userid, "/NetworkAccessProve/Delete").Result;
            @ViewBag.SelectRight = selectRight;
            @ViewBag.AddRight = addRight;
            @ViewBag.NotFullAddRight = notFullAddRight;
            @ViewBag.BlankAddRight = blankAddRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.BlankDeleteRight = blankDeleteRight;
            @ViewBag.BlankEditRight = blankEditRight;
            @ViewBag.DeleteRight = deleteRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-搜索页面")]
        public async Task<IActionResult> GetListWithPager(NetworkAccessProveFiters filters)
        {
            var result = await _networkAccessProveService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 入网证明-下单
        /// </summary>
        /// <returns></returns>
        [Description("入网证明-下单")]
        public IActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// 入网证明-GPS空白档下单
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS空白档下单")]
        public IActionResult BlankGPSAdd()
        {
            NetworkAccessProveDto dto = new();
            dto.PrintedExt = User.Identity.GetLoginUserName();
            return View(dto);
        }

        /// <summary>
        /// 入网证明-智能空白档下单
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-智能空白档下单")]
        public IActionResult BlankIntelligentAdd()
        {
            NetworkAccessProveDto dto = new();
            dto.PrintedExt = User.Identity.GetLoginUserName();
            return View(dto);
        }

        /// <summary>
        /// 存储GPS空白档数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-存储GPS空白档数据")]
        public async Task<IActionResult> StorageBlankGPSData(string dataStr)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.StorageBlankGPSDataAsync(data, userName).ConfigureAwait(false);
            return Json(result);
        }


        /// <summary>
        /// 存储智能空白档数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-存储GPS空白档数据")]
        public async Task<IActionResult> StorageBlankIntelligentData(string dataStr)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.StorageBlankIntelligentDataAsync(data, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 编辑GPS空白档页面
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS空白档页面")]
        public IActionResult EditBlankGPSPage(NetworkAccessProveDto dto)
        {
            dto.VehicleTerminalModelExt = dto.VehicleTerminalModel != "null" ? dto.VehicleTerminalModel : null;
            dto.BelongingBusinessExt = dto.BelongingBusiness != "null" ? dto.BelongingBusiness : null;
            dto.PrintedExt = dto.Printed != "null" ? dto.Printed : null;

            return View(dto);
        }

        /// <summary>
        /// 编辑GPS空白档数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS空白档数据")]
        public async Task<IActionResult> EditBlankGPSNetworkAccessProveData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.EditBlankGPSNetworkAccessProveDataAsync(id, data, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-返回基础资料数据")]
        public async Task<IActionResult> GetBasicInformation(NetworkAccessProveFiters filters)
        {
            BatchQueryFilters batchQueryFilters = new()
            {
                Field = filters.Field,
                Separator = filters.Separator,
                Content = filters.Content
            };

            FiltersClassAssignment.BatchQueryFilters(batchQueryFilters);

            filters.CarNumArray = batchQueryFilters.CarNumArray;
            filters.TerminalIDArray = batchQueryFilters.TerminalIDArray;


            var result = await _networkAccessProveService.GetBasicInformationAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 入网证明-选择入网证明类型
        /// </summary>
        /// <param name="idArray">主键id数组</param>
        /// <param name="boolFull">是否完整</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-选择入网证明类型")]
        public IActionResult NetworkAccessProveType(string[] idArray, bool boolFull)
        {
            NetworkAccessProveDto dto = new();
            if (idArray != null)
            {
                dto.IdArrayStr = idArray.Join(",");
            }
            dto.BoolFull = boolFull;

            return View(dto);
        }

        /// <summary>
        /// 入网证明-GPS入网证明
        /// </summary>
        /// <param name="idArrayStr">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS入网证明")]
        public IActionResult GPSNetworkAccessProve(string idArrayStr)
        {
            NetworkAccessProveDto dto = new();
            dto.IdArrayStr = idArrayStr;

            return View(dto);
        }

        /// <summary>
        /// 入网证明-智能视频入网证明
        /// </summary>
        /// <param name="idArrayStr">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-智能视频入网证明")]
        public IActionResult IntelligentVideoNetworkAccessProve(string idArrayStr)
        {
            NetworkAccessProveDto dto = new();
            dto.IdArrayStr = idArrayStr;

            return View(dto);
        }

        /// <summary>
        /// 入网证明-GPS跟智能视频入网证明
        /// </summary>
        /// <param name="idArrayStr">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS跟智能视频入网证明")]
        public IActionResult GPSAndIntelligentVideoNetworkAccessProve(string idArrayStr)
        {
            NetworkAccessProveDto dto = new();
            dto.IdArrayStr = idArrayStr;

            return View(dto);
        }

        /// <summary>
        /// 返回要开GPS入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-返回要开GPS入网证明的车辆集合")]
        public async Task<IActionResult> GetGPSNetworkAccessProveCarDataList(string idArrayStr)
        {

            var result = await _networkAccessProveService.GetGPSNetworkAccessProveCarDataListAsync(idArrayStr).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回要开智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-返回要开智能视频入网证明的车辆集合")]
        public async Task<IActionResult> GetIntelligentVideoNetworkAccessProveDataList(string idArrayStr)
        {

            var result = await _networkAccessProveService.GetIntelligentVideoNetworkAccessProveDataListAsync(idArrayStr).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回要开Gps跟智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明设备信息-返回要开GPS跟智能视频入网证明的车辆集合")]
        public async Task<IActionResult> GetAndIntelligentVideoGPSNetworkAccessProveCarDataList(string idArrayStr)
        {

            var result = await _networkAccessProveService.GetAndIntelligentVideoGPSNetworkAccessProveCarDataListAsync(idArrayStr).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 入网证明-批量查询页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-批量查询页面")]
        public IActionResult BatchQuery()
        {
            return View(new NetworkAccessProveDto());
        }

        /// <summary>
        /// GPS入网证明编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS入网证明编辑页面")]
        public IActionResult EditGPSPage(NetworkAccessProveDto dto)
        {
            dto.VehicleTerminalModelExt = dto.VehicleTerminalModel != "null" ? dto.VehicleTerminalModel : null;
            dto.CarTypeExt = dto.CarType != "null" ? dto.CarType : null;
            dto.BelongingBusinessExt = dto.BelongingBusiness != "null" ? dto.BelongingBusiness : null;
            return View(dto);
        }

        /// <summary>
        /// GPS入网证明批量编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS入网证明批量编辑页面")]
        public IActionResult BatchEditGPSPage(NetworkAccessProveDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// 智能视频入网证明编辑页面
        /// </summary>
        /// <param name="dto">要编辑的智能视频入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-智能视频入网证明编辑页面")]
        public IActionResult EditIntelligentVideoPage(NetworkAccessProveDto dto)
        {
            dto.MonitoringDeviceModelExt = dto.MonitoringDeviceModel != "null" ? dto.MonitoringDeviceModel : null;
            dto.BelongingBusinessExt = dto.BelongingBusiness != "null" ? dto.BelongingBusiness : null;
            return View(dto);
        }

        /// <summary>
        /// 智能视频入网证明批量编辑页面
        /// </summary>
        /// <param name="dto">要编辑的智能视频入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-智能视频入网证明批量编辑页面")]
        public IActionResult BatchEditIntelligentVideoPage(NetworkAccessProveDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// GPS跟智能视频入网证明编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS跟智能视频入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS跟智能视频入网证明编辑页面")]
        public IActionResult EditGPSAndIntelligentVideoPage(NetworkAccessProveDto dto)
        {
            dto.VehicleTerminalModelExt = dto.VehicleTerminalModel != "null" ? dto.VehicleTerminalModel : null;
            dto.CarTypeExt = dto.CarType != "null" ? dto.CarType : null;
            dto.BelongingBusinessExt = dto.BelongingBusiness != "null" ? dto.BelongingBusiness : null;
            return View(dto);
        }

        /// <summary>
        /// GPS跟智能视频入网证明批量编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS跟智能视频入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-GPS入网证明批量编辑页面")]
        public IActionResult BatchEditGPSAndIntelligentVideoPage(NetworkAccessProveDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// 存储要开GPS入网证明的数据
        /// </summary>
        /// <param name="gpsNetworkAccessProveData">要下单的gps入网证明数据集合</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-存储要开GPS入网证明的数据")]
        public async Task<IActionResult> GPSNetworkAccessProvePlaceAnOrder(string gpsNetworkAccessProveData)
        {
            var gpsNetworkAccessProveDataList = JsonConvert.DeserializeObject<List<NetworkAccessProveDto>>(gpsNetworkAccessProveData);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.GPSNetworkAccessProvePlaceAnOrderAsync(gpsNetworkAccessProveDataList, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储要开智能视频入网证明的数据
        /// </summary>
        /// <param name="intelligentVideoNetworkAccessProveData">要下单的智能视频入网证明数据集合</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-存储要开智能视频入网证明的数据")]
        public async Task<IActionResult> IntelligentVideoNetworkAccessProvePlaceAnOrder(string intelligentVideoNetworkAccessProveData)
        {
            var intelligentVideoNetworkAccessProveDataList = JsonConvert.DeserializeObject<List<NetworkAccessProveDto>>(intelligentVideoNetworkAccessProveData);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.IntelligentVideoNetworkAccessProvePlaceAnOrderAsync(intelligentVideoNetworkAccessProveDataList, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 存储要开GPS跟智能视频入网证明的数据
        /// </summary>
        /// <param name="gpsAndIntelligentVideoNetworkAccessProveData">要下单的gps跟智能视频入网证明数据集合</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-存储要开GPS入网证明的数据")]
        public async Task<IActionResult> GPSAndIntelligentVideoNetworkAccessProvePlaceAnOrder(string gpsAndIntelligentVideoNetworkAccessProveData)
        {
            var gpsAndIntelligentVideoNetworkAccessProveDataList = JsonConvert.DeserializeObject<List<NetworkAccessProveDto>>(gpsAndIntelligentVideoNetworkAccessProveData);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.GPSAndIntelligentVideoNetworkAccessProvePlaceAnOrderAsync(gpsAndIntelligentVideoNetworkAccessProveDataList, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑GPS入网证明页面
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要编辑数据的批量下单id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS入网证明页面")]
        public IActionResult EditGPSNetworkAccessProve(string batchPlaceAnOrderId)
        {
            NetworkAccessProveDto dto= new();
            dto.BatchPlaceAnOrderId = batchPlaceAnOrderId;

            return View(dto);
        }

        /// <summary>
        /// 编辑智能视频入网证明页面
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要编辑数据的批量下单id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑智能视频入网证明页面")]
        public IActionResult EditIntelligentVideoNetworkAccessProve(string batchPlaceAnOrderId)
        {
            NetworkAccessProveDto dto = new();
            dto.BatchPlaceAnOrderId = batchPlaceAnOrderId;

            return View(dto);
        }

        /// <summary>
        /// 返回GPS入网证明数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-返回GPS入网证明数据集合")]
        public async Task<IActionResult> GetGPSNetworkAccessProveList(NetworkAccessProveFiters filters)
        {
            var result = await _networkAccessProveService.GetGPSNetworkAccessProveListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回智能视频入网证明数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-返回智能视频入网证明数据集合")]
        public async Task<IActionResult> GetIntelligentVideoNetworkAccessProveList(NetworkAccessProveFiters filters)
        {
            var result = await _networkAccessProveService.GetIntelligentVideoNetworkAccessProveListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-返回GPS入网证明数据")]
        public async Task<IActionResult> GetGPSNetworkAccessProve(string id)
        {
            var result = await _networkAccessProveService.GetGPSNetworkAccessProveAsync(id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回智能视频入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-返回智能视频入网证明数据")]
        public async Task<IActionResult> GetIntelligentVideoNetworkAccessProve(string id)
        {
            var result = await _networkAccessProveService.GetIntelligentVideoNetworkAccessProveAsync(id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑GPS入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑GPS入网证明数据")]
        public async Task<IActionResult> EditGPSNetworkAccessProveData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.EditGPSNetworkAccessProveDataAsync(data, id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 编辑智能视频入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-编辑智能视频入网证明数据")]
        public async Task<IActionResult> EditIntelligentVideoNetworkAccessProveData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.EditIntelligentVideoNetworkAccessProveDataAsync(data, id, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 批量编辑GPS入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="idsArray">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-批量编辑GPS入网证明数据")]
        public async Task<IActionResult> BatchEditGPSNetworkAccessProveData(string dataStr, string[] idsArray)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.BatchEditGPSNetworkAccessProveDataAsync(data, idsArray, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 批量编辑智能视频入网证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="idsArray">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-批量编辑智能视频入网证明数据")]
        public async Task<IActionResult> BatchEditIntelligentVideoNetworkAccessProveData(string dataStr, string[] idsArray)
        {
            var data = JsonConvert.DeserializeObject<NetworkAccessProveDto>(dataStr);

            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.BatchEditIntelligentVideoNetworkAccessProveDataAsync(data, idsArray, userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-删除GPS入网证明数据")]
        public async Task<IActionResult> DeleteGPSNetworkAccessProveData(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.DeleteGPSNetworkAccessProveAsync(id, "",  userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除智能视频入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-删除智能视频入网证明数据")]
        public async Task<IActionResult> DeleteIntelligentVideoNetworkAccessProveData(string id)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _networkAccessProveService.DeleteIntelligentVideoNetworkAccessProveAsync(id, "", userName).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 删除入网证明的数据
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要删除的数据的批量下单id</param>
        /// <param name="networkAccessProveType">要删除的证明类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-删除入网证明的数据")]
        public async Task<IActionResult> DeleteNetworkAccessProve(string batchPlaceAnOrderId,string networkAccessProveType)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = false;

            if (networkAccessProveType == "GPS入网证明")
            {
                result = await _networkAccessProveService.DeleteGPSNetworkAccessProveAsync("", batchPlaceAnOrderId, userName).ConfigureAwait(false);
            }
            else if (networkAccessProveType == "智能视频入网证明")
            {
                result = await _networkAccessProveService.DeleteIntelligentVideoNetworkAccessProveAsync("", batchPlaceAnOrderId, userName).ConfigureAwait(false);
            }

            return Json(result);
        }

        /// <summary>
        /// 所选GPS证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-所选GPS证明里是否存在不是已下单未处理的数据")]
        public async Task<IActionResult> GPSProveIsNotProcessedData(string[] idsArray)
        {

            var result = await _networkAccessProveService.GPSProveIsNotProcessedDataAsync(idsArray).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 所选智能视频证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-所选GPS证明里是否存在不是已下单未处理的数据")]
        public async Task<IActionResult> IntelligentVideoProveIsNotProcessedData(string[] idsArray)
        {

            var result = await _networkAccessProveService.IntelligentVideoProveIsNotProcessedDataAsync(idsArray).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// Gps入网证明导入数据
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GPSNetworkAccessUploadData(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            var userName = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _networkAccessProveService.GPSNetworkAccessUploadDataAsync(f, userName);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 智能视频入网证明导入数据
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> IntelligentVideoNetworkAccessUploadData(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            var userName = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _networkAccessProveService.IntelligentVideoNetworkAccessUploadDataAsync(f, userName);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// Gps跟智能视频入网证明导入数据
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GPSAndIntelligentVideoNetworkAccessUploadData(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            var userName = User.Identity.GetLoginUserName();
            foreach (var f in file)
            {
                var flg = await _networkAccessProveService.GPSAndIntelligentVideoNetworkAccessUploadDataAsync(f, userName);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 下载GPS入网证明电子档
        /// </summary>
        [HttpGet, IgnoreRightFilter]
        [Description("入网证明-GPS入网证明下载")]
        public async Task<IActionResult> DownloadGPSProve(string batchPlaceAnOrderId, string ids, string downloadType)
        {
            try
            {
                var idArray = ids.IsNotBlank() ? ids.Split(",", StringSplitOptions.RemoveEmptyEntries) : null;
                var (fileBytes, fileName, contentType) = await _networkAccessProveService.DownloadGPSProveAsync(batchPlaceAnOrderId, idArray, downloadType);
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"下载失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 下载智能视频入网证明电子档
        /// </summary>
        [HttpGet, IgnoreRightFilter]
        [Description("入网证明-GPS入网证明下载")]
        public async Task<IActionResult> DownloadIntelligentProve(string batchPlaceAnOrderId, string ids, string downloadType)
        {
            try
            {
                var idArray = ids.IsNotBlank() ? ids.Split(",", StringSplitOptions.RemoveEmptyEntries) : null;
                var (fileBytes, fileName, contentType) = await _networkAccessProveService.DownloadIntelligentProveAsync(batchPlaceAnOrderId, idArray, downloadType);
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"下载失败：{ex.Message}" });
            }
        }

        /// <summary>
        /// 入网证明设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        [HttpGet, IgnoreRightFilter]
        public async Task<ActionResult> GetNetworkAccessProveEquipmentMessageData(string q)
        {
            var result = await _networkAccessProveService.GetNetworkAccessProveEquipmentMessageDataAsync( q);
            var depts = new
            {
                results = result.Select(x =>
                new { 
                    Id = x.Id, 
                    text = x.EquipmentModelAndBatch, 
                    equipmentModel = x.EquipmentModel, 
                    manufacturer = x.Manufacturer, 
                    batch = x.Batch, 
                    gpsDeviceType = x.GpsDeviceType, 
                    gpsDeviceMode = x.GpsDeviceMode 
                })
            };
            return Json(depts);
        }
    }
}
