using System;


namespace JC.Core.Models.Filters
{
    public class CustomerArchivesFilters : BaseFilter
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        public string MemberShipGroup { get; set; }
    }
}