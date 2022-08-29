namespace JC.Core.Models.Filters
{
    public class IndustryCustomerAccountFilters : BaseFilter
    {
        /// <summary>
        /// 客户单位Id
        /// </summary>
        public string CustomerUnitId { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 所属业务员数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 入账表ID
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal? Money { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        public string BusinessContacts { get; set; }
    }
}
