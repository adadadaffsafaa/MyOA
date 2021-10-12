using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 入账数据记录表
    /// </summary>
    [Description("入账数据记录表实体")] 
    public class CustfinaRecordsEntity : BaseEntity
    {
        /// <summary>
        /// 客户管理系统入账单Id
        /// </summary>
        [Description("客户管理系统入账单Id")]
        public int CustfinaId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 收款项目
        /// </summary>
        [Description("收款项目")]
        public string CollectionType { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        [Description("收款金额")]
        public decimal CollectionAmount { get; set; }

        /// <summary>
        /// 收款方式
        /// </summary>
        [Description("收款方式")]
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Description("入账时间")]
        public DateTime EntryDate { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Description("入账业务员")]
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 封装的入账单Json数据
        /// </summary>
        [Description("封装的入账单Json数据")]
        public string CustfinaData { get; set; }

        /// <summary>
        /// 新装回款或是服务费回款数据ID集
        /// </summary>
        [Description("新装回款或是服务费回款数据ID集")]
        public string ServiceFeeIds { get; set; }
    }
}
