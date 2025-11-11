using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 客户档案表
    /// </summary>
    [Description("客户档案表实体")]
    public class CustomerArchivesEntity : BaseEntity
    {
        /// <summary>
        /// 客户单位
        /// </summary>
        [MaxLength(60)]
        [Description("客户单位")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Description("所属集团")]
        [MaxLength(60)]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        [MaxLength(20)]
        public string CustomerType { get; set; }

        /// <summary>
        /// 负责人姓名
        /// </summary>
        [Description("负责人姓名")]
        [MaxLength(20)]
        public string Principal { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        [Description("负责人电话")]
        [MaxLength(20)]
        public string PrincipalPhone { get; set; }

        /// <summary>
        /// 负责人职务
        /// </summary>
        [Description("负责人职务")]
        [MaxLength(20)]
        public string PrincipalDuty { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Description("第一签约人Id")]
        [MaxLength(36)]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Description("第一签约人")]
        [MaxLength(20)]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Description("所属业务员Id")]
        [MaxLength(36)]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Description("所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Description("地址")]
        public string Address { get; set; }

        /// <summary>
        /// 原始表Id
        /// </summary>
        [Description("原始表Id")]
        public int OriginalTableId { get; set; }

        /// <summary>
        /// 是否意向
        /// 0为行业客户，1为意向客户
        /// </summary>
        [Description("是否意向")]
        public bool IsIntention { get; set; }

        /// <summary>
        /// 客户级别
        /// 0为普通客户，1为VIP客户
        /// </summary>
        [Description("客户级别")]
        [MaxLength(2)]
        public int CustomerLevel { get; set; }

        /// <summary>
        /// 合同开始时间
        /// </summary>
        [Description("合同开始时间")]
        public DateTime? ContractStartDate { get; set; }

        /// <summary>
        /// 合同到期时间
        /// </summary>
        [Description("合同到期时间")]
        public DateTime? ContractExpireDate { get; set; }

        /// <summary>
        /// 下次跟进提醒期限
        /// </summary>
        [Description("下次跟进提醒期限")]
        [MaxLength(2)]
        public int NextFollowRemindTerm { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}