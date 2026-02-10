namespace JC.Core.Models.Filters.AbnormalDaily
{
    /// <summary>
    /// 升级预警查询过滤器
    /// </summary>
    public class WarningUpgradeFilters : BaseFilter
    {
        /// <summary>
        /// 业务类型（Install / Maintain）
        /// </summary>
        public string BizType { get; set; }

        /// <summary>
        /// 旧预警级别
        /// </summary>
        public int? OldWarningLevel { get; set; }

        /// <summary>
        /// 新预警级别
        /// </summary>
        public int? NewWarningLevel { get; set; }

        /// <summary>
        /// 是否已推送
        /// </summary>
        public bool? IsPushed { get; set; }

        /// <summary>
        /// 升级类型（3To2：三级升二级，2To1：二级升一级）
        /// </summary>
        public string UpgradeType { get; set; }
    }
}

