using System;

namespace JC.Core.Models.Filters
{
    public class IndustryCustomerEditFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 下次缴费时间开始
        /// </summary>
        public DateTime? StartNextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间截至
        /// </summary>
        public DateTime? EndNextTimePayDate { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 是否批量查询
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 主键组
        /// </summary>
        public string Ids { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public int Money { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        public int CarCount { get; set; }

        /// <summary>
        /// 存储编辑数据
        /// </summary>
        public string BusinessContacts { get; set; }
    }
}
