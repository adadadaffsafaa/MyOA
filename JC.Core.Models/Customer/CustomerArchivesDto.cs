using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class CustomerArchivesDto
    {
        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        public string Field { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        public string Content { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        [Display(Name = "分隔符")]
        public string Separator { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Display(Name = "负责人姓名")]
        public string Principal { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        [Display(Name = "负责人电话")]
        public string PrincipalPhone { get; set; }

        /// <summary>
        /// 负责人职务
        /// </summary>
        [Display(Name = "负责人职务")]
        public string PrincipalDuty { get; set; }

        /// <summary>
        /// 第一签约人Id
        /// </summary>
        [Display(Name = "第一签约人Id")]
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人拓展
        /// </summary>
        [Display(Name = "第一签约人拓展")]
        public string FirstSignerExt { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        [Display(Name = "所属业务员Id")]
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员拓展
        /// </summary>
        [Display(Name = "所属业务员拓展")]
        public string BelongingBusinessExt { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Display(Name = "变更内容")]
        public string ModifiedContents { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "第一签约时间字符串")]
        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 合同开始时间
        /// </summary>
        [Display(Name = "合同开始时间")]
        public DateTime? ContractStartDate { get; set; }

        /// <summary>
        /// 合同开始时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "合同开始时间字符串")]
        public String ContractStartDateStr { get; set; }

        /// <summary>
        /// 合同结束时间
        /// </summary>
        [Display(Name = "合同结束时间")]
        public DateTime? ContractExpireDate { get; set; }

        /// <summary>
        /// 合同结束时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "合同结束时间字符串")]
        public String ContractExpireDateStr { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Display(Name = "地址")]
        public string Address { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; } = false;

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 是否意向
        /// 0为行业客户，1为意向客户
        /// </summary>
        [Display(Name = "是否意向")]
        public bool IsIntention { get; set; }

        /// <summary>
        /// 是否意向字符串
        /// </summary>
        [Display(Name = "是否意向字符串")]
        public string IsIntentionStr { get; set; }

        /// <summary>
        /// 客户级别
        /// 0为普通客户，1为VIP客户
        /// </summary>
        [Display(Name = "客户级别")]
        public int CustomerLevel { get; set; }

        /// <summary>
        /// 客户级别字符串
        /// </summary>
        [Display(Name = "客户级别字符串")]
        public string CustomerLevelStr { get; set; }

        /// <summary>
        /// 下次跟进提醒期限
        /// </summary>
        [Display(Name = "下次跟进提醒期限")]
        public int NextFollowRemindTerm { get; set; } = 5;

        /// <summary>
        /// 部门名称
        /// </summary>
        [Display(Name = "部门名称")]
        public string Department { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public string CarSum { get; set; }

        /// <summary>
        /// 安装欠款
        /// </summary>
        [Display(Name = "安装欠款")]
        public decimal? InstallExpirationFee { get; set; }

        /// <summary>
        /// 服务欠款
        /// </summary>
        [Display(Name = "服务欠款")]
        public decimal? ServiceExpirationFee { get; set; }

        /// <summary>
        /// 总欠款
        /// </summary>
        [Display(Name = "总欠款")]
        public decimal? AllExpiratFee { get; set; }

        /// <summary>
        /// 总回款
        /// </summary>
        [Display(Name = "总回款")]
        public decimal? AllPaymentFee { get; set; }

        /// <summary>
        /// 车辆数组字符串
        /// </summary>
        [Display(Name = "车辆数组字符串")]
        public string CarNumArrayStr { get; set; }

        /// <summary>
        /// 跟进时间
        /// </summary>
        [Display(Name = "跟进时间")]
        public DateTime FollowUpDate;

        /// <summary>
        /// 是否查询欠款
        /// </summary>
        [Display(Name = "是否查询欠款")]
        public bool IsSelectExpirat;

        /// <summary>
        /// 合同数量
        /// </summary>
        [Display(Name = "合同数量")]
        public int ArcovenantNum;

        /// <summary>
        /// 附件
        /// </summary>
        [Display(Name = "附件")]
        public string Enclosure { get; set; }

    }
}
