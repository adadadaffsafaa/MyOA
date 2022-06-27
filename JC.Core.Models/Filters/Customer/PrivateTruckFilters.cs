using System;

namespace JC.Core.Models.Filters
{
    public class PrivateTruckFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        public string ContactMode { get; set; }

        /// <summary>
        /// 跟进状态
        /// </summary>
        public string FollowState { get; set; }

        /// <summary>
        /// 过滤条件
        /// </summary>
        public string Filter { get; set; }
    }
}
