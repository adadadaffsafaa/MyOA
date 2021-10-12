namespace JC.Core.Models.Filters
{
    public class AbnormalFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 业务员ID
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }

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
    }
}
