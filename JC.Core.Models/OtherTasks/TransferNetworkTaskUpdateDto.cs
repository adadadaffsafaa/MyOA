using JC.Core.Models.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.OtherTasks
{
    /// <summary>
    /// 转网任务更新DTO
    /// </summary>
    public class TransferNetworkTaskUpdateDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        [Required(ErrorMessage = "主键不能为空")]
        public string Id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string NewRemarks { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态")]
        public string ProcessState { get; set; }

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
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public string Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 附件列表
        /// </summary>
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();

        /// <summary>
        /// 历史处理情况列表
        /// </summary>
        public List<TransferNetworkTaskProcessHistoryDto> ProcessHistory { get; set; } = new List<TransferNetworkTaskProcessHistoryDto>();
    }
}

