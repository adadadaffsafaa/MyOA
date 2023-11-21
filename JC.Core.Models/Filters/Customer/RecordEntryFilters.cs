using System;
using System.ComponentModel;

namespace JC.Core.Models.Filters.Customer
{
    public class RecordEntryFilters : BaseFilter
    {
        /// <summary>
        /// 单位名称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人货车】
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? StartEntryDate { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? EndEntryDate { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 入账业务员id
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }
    }
}
