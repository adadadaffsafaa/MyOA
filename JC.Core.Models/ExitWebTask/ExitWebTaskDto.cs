using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.ExitWebTask
{
    /// <summary>
    /// 退网任务Dto
    /// </summary>
    public class ExitWebTaskDto
    {
        /// <summary>
        /// 主键id
        /// </summary>
        [Display(Name = "主键id")]
        public string Id { get; set; }

        /// <summary>
        /// 主键数组字符串
        /// </summary>
        [Display(Name = "主键数组字符串")]
        public string IdArrayString { get; set; }

        /// <summary>
        /// 是否存在行业车
        /// </summary>
        [Display(Name = "是否存在行业车")]
        public bool IsExistIndustry { get; set; }

        /// <summary>
        /// 是否存在转网车
        /// </summary>
        [Display(Name = "是否存在转网车")]
        public bool IsExistSold { get; set; }

        /// <summary>
        /// 车牌信息字符串
        /// </summary>
        [Display(Name = "车牌信息字符串")]
        public string CarNumString { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name ="客户单位")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name ="客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name ="所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Display(Name ="所属业务员Id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 变更后的所属业务员
        /// </summary>
        [Display(Name = "变更后的所属业务员")]
        public string ChangeBelongingBusiness { get; set; }

        /// <summary>
        /// 变更后的所属业务员扩展
        /// </summary>
        [Display(Name = "变更后的所属业务员扩展")]
        public string ChangeBelongingBusinessExt { get; set; }

        /// <summary>
        /// 变更后的所属业务员Id
        /// </summary>
        [Display(Name = "变更后的所属业务员Id")]
        public string ChangeBelongingBusinessId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string Creator { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public int CarSum { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name ="车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 变更后的车牌号
        /// </summary>
        [Display(Name = "变更后的车牌号")]
        public string ChangeCarNum { get; set; }

        /// <summary>
        /// 变更后的客户名称
        /// </summary>
        [Display(Name = "变更后的客户名称")]
        public string ChangeCostomerUnit { get; set; }

        /// <summary>
        /// 变更后的客户单位名称Id
        /// </summary>
        [Display(Name = "变更后的客户单位名称Id")]
        public String ChangeCostomerunitId { get; set; }

        /// <summary>
        /// 变更后的客户单位名称拓展筛选
        /// </summary>
        [Display(Name = "变更后的客户单位名称拓展筛选")]
        public String ChangeCostomerunitExt { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name ="车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Display(Name ="车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 变更后车辆类型
        /// </summary>
        [Display(Name = "变更后车辆类型")]
        public string ChangeCarType { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public string UseState { get; set; }

        /// <summary>
        /// 下单状态
        /// </summary>
        [Display(Name = "下单状态")]
        public string PlaceOrderState { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [Display(Name = "任务类型")]
        public string TaskType { get; set; }

        /// <summary>
        ///处理状态（已处理、未处理）
        /// </summary>
        [Display(Name = "处理状态（已处理、未处理）")]
        public string HandleState { get; set; }

        /// <summary>
        ///退网任务更新金额处理状态（已处理、未处理）
        /// </summary>
        [Display(Name = "退网任务更新金额处理状态（已处理、未处理）")]
        public string ExitWebUpdateMoneyState { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Display(Name ="处理时间")]
        public DateTime? HandleTime { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Display(Name ="处理人")]
        public string HandleName { get; set; }

        /// <summary>
        /// 处理人Id
        /// </summary>
        [Display(Name ="处理人Id")]
        public string HandleNameId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name ="备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 处理备注
        /// </summary>
        [Display(Name = "处理备注")]
        public string HandleRemarks { get; set; }

        /// <summary>
        /// 批量下单id
        /// </summary>
        [Display(Name ="批量下单id")]
        public string BatchPlaceOrderId { get; set; }

        /// <summary>
        /// 基础资料id
        /// </summary>
        [Display(Name = "基础资料id")]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        [Display(Name = "任务类型")]
        public string SelectTaskType { get; set; }

        /// <summary>
        /// 车辆信息字符串
        /// </summary>
        [Display(Name = "车辆信息字符串")]
        public string CarMessageShowStr { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string Owners { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string OwnersContact { get; set; }

        /// <summary>
        /// 已处理任务数量
        /// </summary>
        [Display(Name = "已处理任务数量")]
        public int AllHandleStateCount { get; set; }

        /// <summary>
        /// 退回任务数量
        /// </summary>
        [Display(Name = "退回任务数量")]
        public int AllHandleStateBouncedCount { get; set; }

        /// <summary>
        /// 待处理任务数量
        /// </summary>
        [Display(Name = "待处理任务数量")]
        public int AllAwaitHandleStateCount { get; set; }
    }
}
