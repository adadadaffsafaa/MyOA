using System;

namespace JC.Core.Models.Filters
{
    public class SelectEntryFilters : BaseFilter
    {

        /// <summary>
        /// 基础资料ID
        /// </summary>
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        ///车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 业务员Id数组
        /// </summary>
        public string[] BusinessIdArray { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 车票/ID字符串
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? StartEntryDate { get; set; }

        /// <summary>
        /// 入账日期
        /// </summary>
        public DateTime? EndEntryDate { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }
    }
}
