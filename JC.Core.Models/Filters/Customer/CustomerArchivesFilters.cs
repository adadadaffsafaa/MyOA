using System;

namespace JC.Core.Models.Filters
{
    public class CustomerArchivesFilters : BaseFilter
    {
        /// <summary>
        /// 类型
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
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 客户分类
        /// </summary>
        public string IsIntention { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string CustomerLevel { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        public string FirstSignerId { get; set; }
        
        /// <summary>
        /// 第一签约时间开始
        /// </summary>
        public DateTime? StartFirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间截至
        /// </summary>
        public DateTime? EndFirstSigningTime { get; set; }

        /// <summary>
        /// 合同时间开始
        /// </summary>
        public DateTime? ContractStartDate { get; set; }

        /// <summary>
        /// 合同时间截至
        /// </summary>
        public DateTime? ContractExpireDate { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }
    }
}