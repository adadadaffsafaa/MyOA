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
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Prove
{
    /// <summary>
    /// GPS续费证明控制器
    /// </summary>
    [Authorize]
    [Description("GPS续费证明控制器")]
    public class GpsRenewalProveController : Controller
    {
        private readonly IUserService _userService;
        private readonly IGpsRenewalProveService _gpsRenewalProveService;
        private readonly IRoleService _roleService;

        public GpsRenewalProveController(IUserService userService, IGpsRenewalProveService gpsRenewalProveService, IRoleService roleService)
        {
            _userService = userService;
            _gpsRenewalProveService = gpsRenewalProveService;
            _roleService = roleService;
        }

        /// <summary>
        /// GPS续费证明-列表页
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-列表页")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            var addRight = _userService.HasRightAsync(userid, "/GpsRenewalProve/Add").Result;
            var editRight = _userService.HasRightAsync(userid, "/GpsRenewalProve/Edit").Result;
            var editBelongingBusinessRight = _userService.HasRightAsync(userid, "/GpsRenewalProve/BelongingBusinessEdit").Result;
            @ViewBag.AddRight = addRight;
            @ViewBag.EditRight = editRight;
            @ViewBag.EditBelongingBusinessRight = editBelongingBusinessRight;
            return View();
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-搜索页面")]
        public async Task<IActionResult> GetListWithPager(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();
            filters.UserId = User.Identity.GetLoginUserId();
            filters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员").ConfigureAwait(false);
           
            var result = await _gpsRenewalProveService.SearchAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明-下单
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-下单")]
        public IActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// GPS续费证明下单
        /// </summary>
        /// <param name="idArrayStr">主键id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-GPS续费证明下单")]
        public IActionResult GpsRenewalProveAdd(string idArrayStr)
        {
            GpsRenewalProveDto dto = new();
            dto.IdArrayStr = idArrayStr;
            dto.BelongingBusiness = User.Identity.GetLoginUserName();
            dto.BelongingBusinessId = User.Identity.GetLoginUserId();

            return View(dto);
        }

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-返回基础资料数据")]
        public async Task<IActionResult> GetBasicInformation(GpsRenewalProveFiters filters)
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


            var result = await _gpsRenewalProveService.GetBasicInformationAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 校验基础资料数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验基础资料数据")]
        public async Task<IActionResult> IsVerifyBasicInformation(string[] ids)
        {
            var userId = User.Identity.GetLoginUserId();
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(userId, "超级管理员").ConfigureAwait(false);
            bool isIssuedAllRenewalProveFlag = await _roleService.IsPossessRoleNameAsync(userId, "开具所有续费证明").ConfigureAwait(false);

            var result = await _gpsRenewalProveService.IsVerifyBasicInformationAsync(ids, isSuperAdminFlag, isIssuedAllRenewalProveFlag, userId).ConfigureAwait(false);
            if (result.Contains("成功"))
            {
                return Json(new { success = true, message = "" });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 返回要开GPS续费证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-返回要开GPS入网证明的车辆集合")]
        public async Task<IActionResult> GetGpsRenewalProveCarDataList(string idArrayStr)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveCarDataListAsync(idArrayStr).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回GPS续费证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-返回GPS续费证明数据")]
        public async Task<IActionResult> GetGpsRenewalProve(string id)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveDataAsync(id).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-GPS入网证明编辑页面")]
        public IActionResult EditGPSRenewalPage(GpsRenewalProveDto dto)
        {
            dto.VehicleTerminalModelExt = dto.VehicleTerminalModel != "null" ? dto.VehicleTerminalModel : null;
            dto.BelongingBusinessExt = dto.BelongingBusiness != "null" ? dto.BelongingBusiness : null;
            dto.LastOnlineDateStr = dto.LastOnlineDate?.ToString("yyyy-MM-dd");
            dto.ServeValidStartDateStr = dto.ServeValidStartDate?.ToString("yyyy-MM-dd");
            dto.ServeValidLastDateStr = dto.ServeValidLastDate?.ToString("yyyy-MM-dd");
            return View(dto);
        }

        /// <summary>
        /// GPS续费证明批量编辑页面
        /// </summary>
        /// <param name="dto">要编辑的GPS入网证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-GPS续费证明批量编辑页面")]
        public IActionResult BatchEditGPSRenewalPage(GpsRenewalProveDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// GPS续费证明-批量查询页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-批量查询页面")]
        public IActionResult BatchQuery()
        {
            return View(new GpsRenewalProveDto());
        }

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="gpsRenewalProveAddData">要下单的gps续费证明数据集合</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-存储要开GPS续费证明的数据")]
        public async Task<IActionResult> GpsRenewalProvePlaceAnOrder(string gpsRenewalProveAddData, string belongingBusiness, string belongingBusinessId)
        {
            var gpsRenewalProveAddDataList = JsonConvert.DeserializeObject<List<GpsRenewalProveDto>>(gpsRenewalProveAddData);

            var userName = User.Identity.GetLoginUserName();

            var userId = User.Identity.GetLoginUserId();

            var result = await _gpsRenewalProveService.GpsRenewalProvePlaceAnOrderAsync(gpsRenewalProveAddDataList, belongingBusiness, belongingBusinessId, userName, userId).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 查看GPS续费证明页面
        /// </summary>
        /// <param name="dto">前端传递参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-查看GPS续费证明页面")]
        public IActionResult Select(GpsRenewalProveDto dto)
        {
            return View(dto);
        }

        /// <summary>
        /// 查看GPS续费证明详情页面
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-查看GPS续费证明页面")]
        public async Task<IActionResult> SelectDetail(string id)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveDataAsync(id).ConfigureAwait(false);

            return View(result);
        }

        /// <summary>
        /// 编辑GPS续费证明页面
        /// </summary>
        /// <param name="dto">前端传递参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-编辑GPS续费证明页面")]
        public IActionResult Edit(GpsRenewalProveDto dto)
        {
            return View(dto);
        }


        /// <summary>
        /// 编辑GPS续费证明所属业务员页面
        /// </summary>
        /// <returns></returns>
        [Description("编辑GPS续费证明所属业务员页面")]
        public async Task<IActionResult> EditBelongingBusiness(GpsRenewalProveDto dto)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveDataByBatchPlaceAnOrderIdAsync(dto.BatchPlaceAnOrderId).ConfigureAwait(false);
            dto.BelongingBusiness = result.BelongingBusiness;
            dto.BelongingBusinessId = result.BelongingBusinessId;
            return View(dto);
        }

        /// <summary>
        /// 删除GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-删除GPS续费证明数据")]
        public async Task<IActionResult> DeleteGpsRenewalProveData(GpsRenewalProveDto dto)
        {
            dto.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.DeleteGpsRenewalProveDataAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 校验续费证明数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="operateType">操作类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验续费证明数据")]
        public async Task<IActionResult> IsVerifyGpsRenewalProve(string[] ids,string operateType)
        {
            var result = await _gpsRenewalProveService.IsVerifyGpsRenewalProveAsync(ids, operateType).ConfigureAwait(false);
            if (result.Contains("成功"))
            {
                return Json(new { success = true, message = "" });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 校验入账数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验续费证明数据")]
        public async Task<IActionResult> IsVerifyEntryData(string[] ids)
        {
            var result = await _gpsRenewalProveService.IsVerifyEntryDataAsync(ids).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 校验核销回款数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验续费证明数据")]
        public async Task<IActionResult> IsVerifyWriteOffData(string[] ids)
        {
            var result = await _gpsRenewalProveService.IsVerifyWriteOffDataAsync(ids).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回GPS续费证明数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-返回GPS续费证明数据集合")]
        public async Task<IActionResult> GetGpsRenewalProveList(GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-编辑GPS续费证明数据")]
        public async Task<IActionResult> EditGPSRenewalPageData(string dataStr, string id)
        {
            var data = JsonConvert.DeserializeObject<GpsRenewalProveDto>(dataStr);
            data.Id = id;

            data.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.EditGPSRenewalPageDataAsync(data).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 批量编辑GPS续费证明数据
        /// </summary>
        /// <param name="dataStr">更新的数据</param>
        /// <param name="idsArray">主键id数组</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-批量编辑GPS续费证明数据")]
        public async Task<IActionResult> BatchEditGpsRenewalProveData(string dataStr, string[] idsArray)
        {
            var data = JsonConvert.DeserializeObject<GpsRenewalProveDto>(dataStr);
            data.IdArray = idsArray;
            data.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.BatchEditGpsRenewalProveDataAsync(data).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-GPS续费证明生成电子档")]
        public async Task<IActionResult> GeneratedGpsRenewalProve(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.GeneratedGpsRenewalProveAsync(filters).ConfigureAwait(false);
            if (result.Contains("成功"))
            {
                return Json(new { success = true, message = "" });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 批量下载电子档
        /// </summary>
        /// <param name="dto">查询过滤</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-批量下载电子档")]
        public async Task<IActionResult> BatchDownload(GpsRenewalProveDto dto)
        {
            dto.UserName = User.Identity.GetLoginUserName();
            var result = await _gpsRenewalProveService.BatchDownloadAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回证明电子档地址
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="type">电子档类型 （image为图片，pdf为PDF文档）</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-返回证明电子档地址")]
        public async Task<IActionResult> GetProveUrlAddress(string id, string type)
        {
            var result = await _gpsRenewalProveService.GetProveUrlAddressAsync(id, type).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-申请作废GPS续费证明数据")]
        public async Task<IActionResult> InvalidatedGpsRenewalProveData(GpsRenewalProveDto dto)
        {
            dto.UserName = User.Identity.GetLoginUserName();
            dto.UserId = User.Identity.GetLoginUserId();

            var result = await _gpsRenewalProveService.InvalidatedGpsRenewalProveDataAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明处理货运页面
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-处理货运页面")]
        public IActionResult GpsRenewalProveHandleFreight()
        {
            var userid = User.Identity.GetLoginUserId();
            var handleRight = _userService.HasRightAsync(userid, "/GpsRenewalProveHandleFreight/Handle").Result;
            @ViewBag.HandleRight = handleRight;
            return View();
        }

        /// <summary>
        /// 处理货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理货运页面数据")]
        public async Task<IActionResult> GpsRenewalProveHandleFreightDataList(GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.GpsRenewalProveHandleFreightDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明缺资料页面
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-缺资料页面")]
        public IActionResult GpsRenewalProveMissingData()
        {
            return View();
        }

        /// <summary>
        /// 缺资料页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-缺资料页面")]
        public async Task<IActionResult> GpsRenewalProveMissingDataList(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();
            filters.UserId = User.Identity.GetLoginUserId();
            filters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(filters.UserId, "超级管理员").ConfigureAwait(false);

            var result = await _gpsRenewalProveService.GpsRenewalProveMissingDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 处理GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理GPS续费证明货运数据")]
        public async Task<IActionResult> HandleGpsRenewalProveFreightData(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.HandleGpsRenewalProveFreightDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 补充GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理GPS续费证明货运数据")]
        public async Task<IActionResult> SupplementGpsRenewalProveData(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.SupplementGpsRenewalProveDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明还原货运页面
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-处理货运页面")]
        public IActionResult GpsRenewalProveRevertFreight()
        {
            var userid = User.Identity.GetLoginUserId();
            var handleRight = _userService.HasRightAsync(userid, "/GpsRenewalProveRevertFreight/Handle").Result;
            @ViewBag.HandleRight = handleRight;
            return View();
        }

        /// <summary>
        /// 还原货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理货运页面数据")]
        public async Task<IActionResult> GpsRenewalProveRevertFreightDataList(GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.GpsRenewalProveRevertFreightDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 还原GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-处理GPS续费证明货运数据")]
        public async Task<IActionResult> RenewalGpsRenewalProveFreightData(GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.RenewalGpsRenewalProveFreightDataAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 打印GPS续费证明页面
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-打印GPS续费证明页面")]
        public IActionResult PrintGpsRenewalProveFreight()
        {
            var userid = User.Identity.GetLoginUserId();
            var printRight = _userService.HasRightAsync(userid, "/PrintGpsRenewalProve/Print").Result;
            @ViewBag.PrintRight = printRight;
            return View();
        }

        /// <summary>
        /// 打印GPS续费证明页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-打印GPS续费证明页面数据")]
        public async Task<IActionResult> PrintGpsRenewalProveDataList(GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.PrintGpsRenewalProveDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 打印续费证明
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="printType">打印类型（0->续费证明,1->主动安全续费证明）</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("入网证明-打印续费证明")]
        public async Task<IActionResult> PrintGpsRenewalProve(string id, string printType)
        {

            var userName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.PrintGpsRenewalProve(id, printType, userName).ConfigureAwait(false);

            if (result.Contains("存储成功"))
            {
                var usl = result.Replace("存储成功", "");
                // 返回成功响应，包括打印文件的URL
                return Json(new { success = true, fileUrl = usl });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// GPS续费证明查询页面
        /// </summary>
        /// <returns></returns>
        [Description("GPS续费证明-GPS续费证明查询页面")]
        public IActionResult GpsRenewalProveSelect()
        {
            var userid = User.Identity.GetLoginUserId();
            var entryRight = _userService.HasRightAsync(userid, "/GpsRenewalProveSelect/Entry").Result;
            var writeOffRight = _userService.HasRightAsync(userid, "/GpsRenewalProveSelect/WriteOff").Result;
            var exportRight = _userService.HasRightAsync(userid, "/GpsRenewalProveSelect/Export").Result;
            var uploadRight = _userService.HasRightAsync(userid, "/GpsRenewalProveSelect/Upload").Result;
            var batchEditProveRight = _userService.HasRightAsync(userid, "/GpsRenewalProveSelect/BatchEditProve").Result;
            @ViewBag.EntryRight = entryRight;
            @ViewBag.WriteOffRight = writeOffRight;
            @ViewBag.ExportRight = exportRight;
            @ViewBag.UploadRight = uploadRight;
            @ViewBag.BatchEditProveRight = batchEditProveRight;
            return View();
        }

        /// <summary>
        /// GPS续费证明查询页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-GPS续费证明查询页面数据")]
        public async Task<IActionResult> GpsRenewalProveSelectDataList(GpsRenewalProveFiters filters)
        {
            InitFilters(filters);

            var result = await _gpsRenewalProveService.GpsRenewalProveSelectDataListAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 入账页面
        /// </summary>
        /// <param name="idsArrayStr">id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-入账页面")]
        public async Task<IActionResult> Entry(string idsArrayStr)
        {
            var result = await _gpsRenewalProveService.GetGpsRenewalProveEntryDataAsync(idsArrayStr).ConfigureAwait(false);
            result.EntryTime = DateTime.Now.ToString("yyyy-MM-dd");
            result.EntryBusiness = User.Identity.GetLoginUserName();
            result.EntryBusinessId = User.Identity.GetLoginUserId();
            result.RealityCollectionPeople = User.Identity.GetLoginUserName();
            result.RealityCollectionPeopleId = User.Identity.GetLoginUserId();
            return View(result);
        }

        /// <summary>
        /// 批量修改证明页面
        /// </summary>
        /// <param name="idsArrayStr">id数组字符串</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-批量修改证明页面")]
        public IActionResult BatchEditProve(string idsArrayStr)
        {
            GpsRenewalProveDto result = new();
            result.IdArrayStr = idsArrayStr;
            return View(result);
        }

        /// <summary>
        /// 入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-入账操作")]
        public async Task<IActionResult> CustomerEntry(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();
            var result = await _gpsRenewalProveService.CustomerEntryAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 更改所属业务员操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-入账操作")]
        public async Task<IActionResult> EditBelongingBusinessOperate(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();
            var result = await _gpsRenewalProveService.EditBelongingBusinessOperateAsync(filters).ConfigureAwait(false);
            if (result.Contains("成功"))
            {
                return Json(new { success = true, message = "" });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 批量编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-批量编辑操纵")]
        public async Task<IActionResult> BatchEditProveStorage(GpsRenewalProveFiters filters)
        {
            filters.UserName = User.Identity.GetLoginUserName();
            var result = await _gpsRenewalProveService.BatchEditProveStorageAsync(filters).ConfigureAwait(false);
            if (result.Contains("成功"))
            {
                return Json(new { success = true, message = "" });
            }
            else
            {
                return Json(new { success = false, message = result });
            }
        }

        /// <summary>
        /// 核销回款续费证明数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="invalidatedRemarks">核销理由</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验续费证明数据")]
        public async Task<IActionResult> WriteOffGpsRenewalProveData(string[] ids, string invalidatedRemarks)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.WriteOffGpsRenewalProveDataAsync(ids, invalidatedRemarks, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 添加备注
        /// </summary>
        /// <param name="id">主键id数组</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-校验续费证明数据")]
        public async Task<IActionResult> AddRemarks(string id, string remarks)
        {
            var userName = User.Identity.GetLoginUserName();

            var result = await _gpsRenewalProveService.AddRemarksAsync(id, remarks, userName).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("GPS续费证明-导出")]
        public async Task<IActionResult> Export(GpsRenewalProveFiters filters)
        {
            InitFilters(filters);

            var result = await _gpsRenewalProveService.ExportAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> UploadFiles(List<IFormFile> files)
        {
            var file = Request.Form.Files;
            foreach (var f in file)
            {
                var flg = await _gpsRenewalProveService.UploadFiles(f);
                return Json(flg);
            }
            return Json("导入失败");
        }

        /// <summary>
        /// 初始化查询参数类
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        private static void InitFilters(GpsRenewalProveFiters filters)
        {
            if (!string.IsNullOrEmpty(filters.Separator) && !string.IsNullOrEmpty(filters.Content))
            {
                var field = filters.Field;
                var separator = filters.Separator;
                var content = filters.Content;
                if (field == "车牌")
                {
                    content = content.Substring(1, content.Length - 1);
                    string[] sArray = content.Split(separator);
                    filters.CarNumArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.CarNumArray[i] = separator + sArray[i];
                    }
                }
                else
                {
                    int n = Convert.ToInt32(separator);
                    if (n > 0)
                        filters.TerminalIDArray = (string[])StringExtension.GetSeparateSubString(content, n).ToArray(typeof(string));
                }
            }
        }
    }
}
