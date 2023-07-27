using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.Harmonize
{
    /// <summary>
    /// 钉钉协调管理
    /// </summary>
    [IgnoreRightFilter]
    public class HarmonizeController : Controller
    {
        private readonly IHarmonizeService _iHarmonizeService;

        public HarmonizeController(IHarmonizeService iHarmonizeService)
        {
            _iHarmonizeService = iHarmonizeService;
        }

        /// <summary>
        /// 获取当天安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayInstallNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayInstallNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取当天维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayMainTainNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayMaintenanceNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取历史安装单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryInstallNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryInstallNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取当天安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayInstallFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayInstallFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取历史安装单已派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryInstallFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryInstallFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取安装单异常的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallAbnormalCount()
        {
            var count = await _iHarmonizeService.GetInstallAbnormalCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取协调安装单的集合
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHarmonizeInstallList([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetHarmonizeInstallListAsync(api.SearchValue, api.TimeScope, api.DispatchScope, api.AbnormalScope, api.page, api.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取车辆异常记录
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAbnormalRecord([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetAbnormalRecordAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 如果岗位是协调则将状态更改为已阅
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UpdateInstallYnConsultState([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.UpdateInstallYnConsultStateAsync(api.UserId, api.Id);

            return Json(count);
        }

        /// <summary>
        /// 解锁编辑
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UnlockInstallUpdateState([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.UnlockInstallUpdateStateAsync(api.UserId, api.Id);

            return Json(count);
        }

        /// <summary>
        /// 获取协调安装单车辆派单的集合
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHarmonizeInstallCarDispatchList([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetHarmonizeInstallCarDispatchListAsync(api.Id, api.SearchValue, api.page, api.rows);

            return Json(count);
        }

        /// <summary>
        /// 删除车辆
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteCar([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.DeleteCarAsync(api.Id, api.UserId);

            return Json(count);
        }

        /// <summary>
        /// 添加车辆派单
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddCarDispatch([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.AddCarDispatchAsync(api);

            return Json(count);
        }

        /// <summary>
        /// 编辑车辆派单
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        public async Task<IActionResult> EditCarDispatch([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.EditCarDispatchAsync(api);

            return Json(count);
        }

        /// <summary>
        /// 审核车辆
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        public async Task<IActionResult> CarToExamine([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.CarToExamineAsync(api);

            return Json(count);
        }

        /// <summary>
        /// 查询是否存在基础资料
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        public async Task<IActionResult> IsRepeatBasicInformation([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.IsRepeatBasicInformationAsync(api.CarNumStr, api.EquipmentIdStr);

            return Json(count);
        }

        /// <summary>
        /// 查询车辆派单信息
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDispatchData([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetCarDispatchDataAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 获取历史维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryMainTainNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryMaintenanceNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取当天维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayMainTainFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayMaintenanceFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取历史维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryMainTainFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryMaintenanceFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取维护单异常的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainAbnormalCount()
        {
            var count = await _iHarmonizeService.GetMaintenanceAbnormalCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取维护单的集合
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMaintenanceList([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMaintenanceListAsync(api.SearchValue, api.TimeScope, api.DispatchScope, api.page, api.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetWorkManList()
        {
            var result = await _iHarmonizeService.GetWorkManListAsync();

            return Json(result);
        }

        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainFromDetails([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMaintenanceFromDetailsAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 返回异常单详情
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainAbnormalDetails([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMainTainAbnormalDetailsAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 维护单派单
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> MainTainDispatch([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.MainTainFormDispatchAsync(api);

            return Json(count);
        }
    }
}
