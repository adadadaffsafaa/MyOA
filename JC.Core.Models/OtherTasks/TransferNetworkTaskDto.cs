using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.OtherTasks
{
    /// <summary>
    /// 转网任务DTO
    /// </summary>
    public class TransferNetworkTaskDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Ids { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Display(Name = "处理时间")]
        public DateTime? ProcessTime { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Display(Name = "处理人")]
        public string ProcessName { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态")]
        public string ProcessState { get; set; }

        /// <summary>
        /// 提交状态：（未提交，已提交）
        /// </summary>
        [Display(Name = "提交状态：（未提交，已提交）")]
        public string SubmitStatus { get; set; }

        /// <summary>
        /// 资料完整性（完整，不完整）
        /// </summary>
        [Display(Name = "资料完整性（完整，不完整）")]
        public string DataIntegrity { get; set; }

        /// <summary>
        /// 结果状态：(待处理,待补充,已补充、待处理,退回,完成)
        /// </summary>
        [Display(Name = "结果状态：(待处理,待补充,已补充、待处理,退回,完成)")]
        public string ResultStatus { get; set; }

        /// <summary>
        /// 退回类型
        /// </summary>
        [Display(Name = "退回类型")]
        public string BackType { get; set; }

        /// <summary>
        /// 退回备注
        /// </summary>
        [Display(Name = "退回备注")]
        public string BackRemarks { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public string Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 历史处理情况列表
        /// </summary>
        public List<TransferNetworkTaskProcessHistoryDto> ProcessHistory { get; set; } = new List<TransferNetworkTaskProcessHistoryDto>();

        /// <summary>
        /// 车类型（来自车辆资料库）
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 客户名称（来自车辆资料库）
        /// </summary>
        [Display(Name = "客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 联系方式（来自车辆资料库）
        /// </summary>
        [Display(Name = "联系方式")]
        public string ContactNumber { get; set; }
    }
}

