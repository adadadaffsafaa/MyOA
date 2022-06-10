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
        /// 负责人
        /// </summary>
        [Description("负责人姓名")]
        [MaxLength(16)]
        public string Principal { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        [Description("负责人电话")]
        [MaxLength(16)]
        public string PrincipalPhone { get; set; }

        /// <summary>
        /// 负责人id
        /// </summary>
        [Description("负责人id")]
        [MaxLength(36)]
        public string PrincipalId { get; set; }

        /// <summary>
        /// 负责人职务
        /// </summary>
        [Description("负责人职务")]
        [MaxLength(36)]
        public string PrincipalDuty { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Description("第一签约人")]
        [MaxLength(16)]
        public string FirstSignatory { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Description("第一签约人Id")]
        [MaxLength(36)]
        public string FirstSignatoryId { get; set; }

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
        [MaxLength(16)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Description("变更内容")]
        public string ModifiedContents { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Description("第一签约时间")]
        public DateTime? FirstSignTime { get; set; }

    }
}