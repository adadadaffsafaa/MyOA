using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.ExitWebTask;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.ExitWebTask
{
    /// <summary>
    /// 退网任务接口
    /// </summary>
    public interface IExitWebTaskService
    {

        /// <summary>
        /// 退网任务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> SearchAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 退网任务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<ExitWebTaskDto> SearchExitWebTaskCountAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 退网任务添加页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> AddDataAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 退网任务查看页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> SelectDataAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 返回选中车牌数据
        /// </summary>
        /// <param name="idArray">id数组</param>
        /// <param name="selectTaskType">选中的任务类型</param>
        /// <returns></returns>
        Task<string> GetCarNumDateAsync(string[] idArray, string selectTaskType);

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        Task<List<ExitWebTaskDto>> GetBasicInformationDataListAsync(string[] ids);

        /// <summary>
        /// 校验基础资料是否存在行业车
        /// </summary>
        /// <param name="idArrayString">主键id数组字符串</param>
        /// <returns></returns>
        Task<bool> IsVerifyExistIndustryAsync(string idArrayString);

        /// <summary>
        /// 校验基础资料是否存在转网车
        /// </summary>
        /// <param name="idArrayString">主键id数组字符串</param>
        /// <returns></returns>
        Task<bool> IsVerifyExistIsSoldAsync(string idArrayString);

        /// <summary>
        /// 存储退网，报停，转卖任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddExitTaskAsync(string[] ids, string remarks, string selectTaskType, string userName);

        /// <summary>
        /// 存储转卖任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddCarNumSoldTaskAsync(string[] ids, string remarks, string selectTaskType, string userName);

        /// <summary>
        /// 存储恢复使用任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车类型</param>
        /// <param name="owners">车主</param>
        /// <param name="ownersContact">车主联系方式</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddRecoverUseConfirmAsync(List<ExitWebTaskDto> exitWebTaskDtoList, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string owners, string ownersContact, string userName);

        /// <summary>
        /// 存储变更车牌任务数据
        /// </summary>
        /// <param name="exitWebTaskDtoList">变更的车辆数据</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddChangeCarNumTaskAsync(List<ExitWebTaskDto> exitWebTaskDtoList, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string userName);

        /// <summary>
        /// 存储变更客户名称任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddChangeCustomerTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string userName);

        /// <summary>
        /// 存储个人转行业任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddPrivateShiftIndustryTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string userName);

        /// <summary>
        /// 存储行业车转个人车任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> AddIndustryShiftPrivateTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string userName);

        /// <summary>
        /// 删除退网任务数据
        /// </summary>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteExitTaskAsync(string batchPlaceOrderId, string userName);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> ImportExcelAsync(ExitWebTaskFiters filter);

        /// <summary>
        /// 校验续费证明数据
        /// </summary>
        /// <param name="batchPlaceOrderId">任务批量id</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        Task<StatusDto> IsVerifyExitWebTaskAsync(string batchPlaceOrderId, string taskType);

        /// <summary>
        /// 退回操作说明
        /// </summary>
        /// <param name="batchPlaceOrderId">任务批量id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="handleRemarks">退回说明</param>
        /// <param name="updater">操作人</param>
        /// <param name="updaterId">操作人id</param>
        /// <returns></returns>
        Task<bool> BouncedExplainAsync(string batchPlaceOrderId, string taskType, string handleRemarks, string updater, string updaterId);

        /// <summary>
        /// 任务处理操作页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> ExitWebTaskDetailsHandleDataAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 查询所选批量处理的车辆中是否有已处理的车
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        Task<bool> IsHandleExitWebTaskAsync(string[] ids);

        /// <summary>
        /// 批量处理退网任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleExitWebTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理报停任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleTimeOutTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理恢复使用任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleRecoverUseTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理变更车牌任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleChangeCarNumTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理变更客户名称任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleChangeCustomerTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理个人车转行业车任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandlePrivateShiftIndustryTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量处理行业车转个人车任务操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> BatchHandleIndustryShiftPrivateTaskOperateAsync(string[] ids, string userid);

        /// <summary>
        /// 批量将客户转为意向客户
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> BatchCustomerTransferIntentionAsync(string[] ids, string taskType, string userName);

        /// <summary>
        /// 批量更新退网任务修改金额状态
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        Task<bool> BatchUpdateExitWebUpdateMoneyStateAsync(string[] ids);

        /// <summary>
        /// 处理退网任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleExitWebTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理报停任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleTimeOutTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理恢复使用任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleRecoverUseTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理变更车牌任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleChangeCarNumTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理变更客户名称任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleChangeCustomerTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理个人车转行业车任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandlePrivateShiftIndustryTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 处理行业车转个人车任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        Task<bool> HandleIndustryShiftPrivateTaskOperateAsync(string id, string userid);

        /// <summary>
        /// 将客户转为意向客户
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> CustomerTransferIntentionAsync(string id, string taskType, string userName);

        /// <summary>
        /// 更新退网任务修改金额状态
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<bool> UpdateExitWebUpdateMoneyStateAsync(string id);


        /// <summary>
        /// 获取客户名称数据列表
        /// </summary>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        Task<List<TypeDto>> GetTypeListWithTypeCode(string typeGroupName);
    }
}
