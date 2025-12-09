using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.PrivateTruckDataAnalysis
{
    public class PrivateTruckDataAnalysisFilters : BaseFilter
    {
        /// <summary>
        /// 时间类型
        /// </summary>
        public string TimeType { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        public string FollowUpType { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        public string OldFollowUpType { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 跟进业务员id
        /// </summary>
        public string? FollowUserId { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? DateStart { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? DateEnd { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// 前几年
        /// </summary>
        public int FrontFewYear { get; set; }

        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 是否点击待跟进
        /// </summary>
        public bool IsOnNextTimePayDate { get; set; }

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
        /// 车辆状态
        /// </summary>
        public string CarState { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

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
        /// 跟进时间（开始）
        /// </summary>
        public DateTime? CreateDateTimeStart { get; set; }

        /// <summary>
        /// 跟进时间（截止）
        /// </summary>
        public DateTime? CreateDateTimeEnd { get; set; }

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
