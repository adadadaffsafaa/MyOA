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
        /// null值表示：全部  
        /// "0"值表示：超期未跟进  
        /// "1"值表示：近三月到期  
        /// "2"值表示：退网
        /// </summary>
        public string Filter { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// 默认是普通物流货运车
        /// </summary>
        public string CostomerType { get; set; } = "普通物流货运车";

        /// <summary>
        /// 跟进情况
        /// </summary>
        public string FollowRecord { get; set; }

        /// <summary>
        /// 下次缴费时间（开始）
        /// </summary>
        public DateTime? NextTimePayDateStart { get; set; }

        /// <summary>
        /// 下次缴费时间（截止）
        /// </summary>
        public DateTime? NextTimePayDateEnd { get; set; }

        /// <summary>
        /// 最后跟进时间（开始）
        /// </summary>
        public DateTime? EndFollowTimeStart { get; set; }

        /// <summary>
        /// 最后跟进时间（截止）
        /// </summary>
        public DateTime? EndFollowTimeEnd { get; set; }

        /// <summary>
        /// 下次跟进时间（开始）
        /// </summary>
        public DateTime? NextFollowTimeStart { get; set; }

        /// <summary>
        /// 下次跟进时间（截止）
        /// </summary>
        public DateTime? NextFollowTimeEnd { get; set; }

        /// <summary>
        /// 行驶证到期时间（开始）
        /// </summary>
        public DateTime? LicenseExpirationTimeStart { get; set; }

        /// <summary>
        /// 行驶证到期时间（截止）
        /// </summary>
        public DateTime? LicenseExpirationTimeEnd { get; set; }
    }
}
