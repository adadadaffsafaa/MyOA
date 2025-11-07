using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.OtherTasks
{
    /// <summary>
    /// 转网任务处理DTO
    /// </summary>
    public class TransferNetworkTaskProcessDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 用户备注
        /// </summary>
        [Display(Name = "用户备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 提交状态：（未提交，已提交）
        /// </summary>
        [Display(Name = "提交状态")]
        public string SubmitStatus { get; set; } = "已提交";

        /// <summary>
        /// 资料完整性（完整，不完整）
        /// </summary>
        [Display(Name = "资料完整性")]
        public string DataIntegrity { get; set; } = "完整";

        /// <summary>
        /// 结果状态：(待补充，退回，完成)
        /// </summary>
        [Display(Name = "结果状态")]
        public string ResultStatus { get; set; } = "完成";

        /// <summary>
        /// 处理备注
        /// </summary>
        [Display(Name = "处理备注")]
        public string ProcessRemarks { get; set; }

        /// <summary>
        /// 历史处理情况列表
        /// </summary>
        public List<TransferNetworkTaskProcessHistoryDto> ProcessHistory { get; set; } = new List<TransferNetworkTaskProcessHistoryDto>();
    }

    /// <summary>
    /// 转网任务处理历史DTO
    /// </summary>
    public class TransferNetworkTaskProcessHistoryDto
    {
        /// <summary>
        /// 操作人
        /// </summary>
        public string Processor { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime ProcessTime { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public string ActionType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}

