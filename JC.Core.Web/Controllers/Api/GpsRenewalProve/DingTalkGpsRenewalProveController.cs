using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.GpsRenewalProve
{
    /// <summary>
    /// 钉钉续费证明管理
    /// </summary>
    [IgnoreRightFilter]
    public class DingTalkGpsRenewalProveController : Controller
    {
        private readonly IDingTalkGpsRenewalProveService _dingTalkGpsRenewalProveService;
        private readonly IGpsRenewalProveService _gpsRenewalProveService;
        private readonly IRoleService _roleService;

        public DingTalkGpsRenewalProveController(IDingTalkGpsRenewalProveService dingTalkGpsRenewalProveService, IGpsRenewalProveService gpsRenewalProveService, IRoleService roleService)
        {
            _dingTalkGpsRenewalProveService = dingTalkGpsRenewalProveService;
            _gpsRenewalProveService = gpsRenewalProveService;
            _roleService = roleService;
        }

        /// <summary>
        /// 获取证明数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetProveCount([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            var result = await _dingTalkGpsRenewalProveService.GetProveCountAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="dto">要下单的gps续费证明数据</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> AddProveData([FromBody] GpsRenewalProveDto dto)
        {
            var result = await _dingTalkGpsRenewalProveService.AddProveDataAsync(dto).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GeneratedGpsRenewalProve([FromBody] ApiFilters filters)
        {
            var result = await _dingTalkGpsRenewalProveService.GeneratedGpsRenewalProveAsync(filters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 获取证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetProveDataList([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);

            var result = await _dingTalkGpsRenewalProveService.GetProveDataListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 导出证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportProveDataList([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);

            var result = await _dingTalkGpsRenewalProveService.ExportProveDataListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 查询证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SelectProveDataList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.SelectProveDataListAsync(apiFilters.CarNum);

            return Json(result);
        }

        /// <summary>
        /// 获取证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetGpsRenewalProveData([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetGpsRenewalProveDataAsync(apiFilters.Id);

            return Json(result);
        }

        /// <summary>
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditProveData([FromBody] GpsRenewalProveDto dto)
        {
            var result = await _dingTalkGpsRenewalProveService.EditProveDataAsync(dto);

            return Json(result);
        }

        /// <summary>
        /// 删除证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteGpsRenewalProve([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.DeleteGpsRenewalProveAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> InvalidatedProveData([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.InvalidatedProveDataAsync(apiFilters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回基础资料的车辆集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetBasicInformationCarDataList([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);

            var result = await _dingTalkGpsRenewalProveService.GetBasicInformationCarDataListAsync(apiFilters).ConfigureAwait(false);

            return Json(result);
        }

        /// <summary>
        /// 返回异常车辆数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetCarAbnormalData([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetCarAbnormalDataAsync(apiFilters).ConfigureAwait(false);

            return Json(result);
        }


        /// <summary>
        /// 校验基础资料数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> IsVerifyBasicInformation([FromBody] ApiFilters apiFilters)
        {
            var userId = apiFilters.UserId;
            bool isSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(userId, "超级管理员").ConfigureAwait(false);
            bool isIssuedAllRenewalProveFlag = await _roleService.IsPossessRoleNameAsync(userId, "开具所有续费证明").ConfigureAwait(false);

            var result = await _dingTalkGpsRenewalProveService.IsVerifyBasicInformationAsync(apiFilters.Id, isSuperAdminFlag, isIssuedAllRenewalProveFlag, userId).ConfigureAwait(false);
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
        /// 返回设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetEquipmentMessageDataList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetEquipmentMessageDataListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskCount([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskCountAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskList([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AgreeInvalidatedProve([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.AgreeInvalidatedProveAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> RefuseInvalidatedProve([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.RefuseInvalidatedProveAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 返回入账数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetGpsRenewalProveEntryData([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetGpsRenewalProveEntryDataAsync(apiFilters.Id, apiFilters.UserId).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 校验入账数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> IsVerifyEntryData([FromBody] ApiFilters apiFilters)
        {
            var result = await _gpsRenewalProveService.IsVerifyEntryDataAsync(apiFilters.Ids).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 返回批量入账数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetGpsRenewalProveBatchEntryData([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetGpsRenewalProveBatchEntryDataAsync(apiFilters.IdArrayString, apiFilters.UserId).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 入账GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EntryProveData([FromBody] GpsRenewalProveDto dto)
        {
            var result = await _dingTalkGpsRenewalProveService.EntryProveDataAsync(dto);

            return Json(result);
        }

        /// <summary>
        /// 批量入账GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> BatchEntryProveData([FromBody] GpsRenewalProveFiters filters)
        {
            var result = await _gpsRenewalProveService.CustomerEntryAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取登录用户所属小组名下各业务员证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessGpsRenewalProveList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _dingTalkGpsRenewalProveService.GetBelongingBusinessGpsRenewalProveListAsync(apiFilters.BelongingBusinessIdArray);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取该业务员已作废证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.GetInvalidatedProveListAsync(apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 导出该业务员已作废证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportInvalidatedProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.ExportInvalidatedProveListAsync(apiFilters.BelongingBusinessId);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 获取该业务员未回款证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotPaymentProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.GetNotPaymentProveListAsync(apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 获取该业务员已入账未回款证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetEntryNotPaymentProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.GetEntryNotPaymentProveListAsync(apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 导出该业务员未回款证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportNotPaymentProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.ExportNotPaymentProveListAsync(apiFilters.BelongingBusinessId);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 导出该业务员已入账未回款证明列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportEntryNotPaymentProveList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _dingTalkGpsRenewalProveService.ExportEntryNotPaymentProveListAsync(apiFilters.BelongingBusinessId);

            return Json(feeFollowListByCustomerUnit);
        }
    }
}
