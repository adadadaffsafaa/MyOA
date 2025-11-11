using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class CustomerArchivesUpdateDto
    {
        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        [Remote("VerifyCustomerUnit", "CustomerArchives", ErrorMessage = "客户单位已经存在")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public string MemberShipGroup { get; set; }

        /// <summary>
        /// Id数组
        /// </summary>
        [Display(Name = "Id数组")]
        public List<string> IdArray { get; set; }

        /// <summary>
        /// Id数组字符串
        /// </summary>
        [Display(Name = "Id数组字符串")]
        public string IdArrayStr { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 客户类型扩展
        /// </summary>
        [Display(Name = "客户类型扩展")]
        public string CustomerTypeExt { get; set; }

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
        [Display(Name = "第一签约日期字符串")]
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
        /// </summary>
        [Display(Name = "是否意向")]
        public bool IsIntention { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public int CustomerLevel { get; set; }

        /// <summary>
        /// 是否意向字符串
        /// </summary>
        [Display(Name = "是否意向字符串")]
        public string IsIntentionStr { get; set; }

        /// <summary>
        /// 客户级别字符串
        /// </summary>
        [Display(Name = "客户级别字符串")]
        public string CustomerLevelStr { get; set; }

        /// <summary>
        /// 下次跟进提醒期限
        /// </summary>
        [Display(Name = "下次跟进提醒期限")]
        public int NextFollowRemindTerm { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Display(Name = "部门名称")]
        public string Department { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [Display(Name = "地址")]
        public string Address { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [Display(Name = "附件")]
        public string Enclosure { get; set; }


    }
}