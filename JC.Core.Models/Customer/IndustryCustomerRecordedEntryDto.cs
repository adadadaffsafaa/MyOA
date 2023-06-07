using JC.Core.Data.Entity.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class IndustryCustomerRecordedEntryDto
    {
        // <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        [Display(Name = "客户单位")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        [Display(Name = "所属集团")]
        public String MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CustomerType { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        [Display(Name = "车辆数")]
        public int CarCount { get; set; }

        /// <summary>
        /// 费用类别
        /// </summary>
        [Display(Name = "费用类型")]
        public String FeeType { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public String BusinessContacts { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        /// [Display(Name = "应收金额")]
        public decimal ReceivablesMoney { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal EntryMoney { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public String EntryTime { get; set; }

        /// <summary>
        /// 入账时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "入账时间字符串")]
        public String EntryTimeStr { get; set; }

        /// <summary>
        /// 入账表ID
        /// </summary>
        [Display(Name = "入账表Id")]
        public String IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        [Display(Name = "入账业务员Id")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员拓展
        /// </summary>
        [Display(Name = "入账业务员拓展")]
        public String EntryBusinessExt { get; set; }

        /// <summary>
        /// 已收金额
        /// </summary>
        [Display(Name = "已收金额")]
        public decimal ReceivedMoney { get; set; }

        /// <summary>
        /// 待收金额
        /// </summary>
        [Display(Name = "待收金额")]
        public decimal NotReceivedMoney { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 入账备注
        /// </summary>
        [Display(Name = "入账备注")]
        public String EntryRemarks { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        [Display(Name = "实际收款人")]
        public String RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人扩展
        /// </summary>
        [Display(Name = "实际收款人扩展")]
        public String RealityCollectionPeopleExt { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        [Display(Name = "实际收款人Id")]
        public String RealityCollectionPeopleId { get; set; }
    }
}
