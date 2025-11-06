using System;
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
    }
}

