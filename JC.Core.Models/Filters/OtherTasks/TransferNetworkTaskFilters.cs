using System;

namespace JC.Core.Models.Filters.OtherTasks
{
    /// <summary>
    /// 转网任务查询过滤器
    /// </summary>
    public class TransferNetworkTaskFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 退回类型
        /// </summary>
        public string BackType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 退回备注
        /// </summary>
        public string BackRemarks { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public string ProcessState { get; set; }

        /// <summary>
        /// 提交状态
        /// </summary>
        public string SubmitStatus { get; set; }

        /// <summary>
        /// 资料完整性
        /// </summary>
        public string DataIntegrity { get; set; }

        /// <summary>
        /// 结果状态
        /// </summary>
        public string ResultStatus { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// 创建时间开始
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 创建时间结束
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 车牌/ID字符串
        /// </summary>
        public string Content { get; set; }
    }
}

