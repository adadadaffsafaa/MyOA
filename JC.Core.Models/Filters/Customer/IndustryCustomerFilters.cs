using System;

namespace JC.Core.Models.Filters
{
    public class IndustryCustomerFilters : BaseFilter
    {
        /// <summary>
        /// 客户单位Id
        /// </summary>
        public string CustomerUnitId { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 最早到期时间开始
        /// </summary>
        public DateTime? StartFirstExpireTime { get; set; }

        /// <summary>
        /// 最早到期时间截至
        /// </summary>
        public DateTime? EndFirstExpireTime { get; set; }

        /// <summary>
        /// 所属业务员数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }
    }
}
