namespace JC.Core.Models.Filters.Api
{
    /// <summary>
    /// API参数集
    /// </summary>
    public class ApiFilters : BaseFilter
    {
        /// <summary>
        /// 所属业务员Id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 日期字符串(只含年月)
        /// </summary>
        public string DateStr { get; set; }

        /// <summary>
        /// 费用类型（安装费或服务费）
        /// </summary>
        public string CostType { get; set; }

        /// <summary>
        /// 时间类型（近三月、超三月、本月、已到期）
        /// </summary>
        public string DateType { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 前端传过来的搜索值
        /// </summary>
        public string SearchValue { get; set; }

        /// <summary>
        /// 跟进的类型(全部，超三个月，超三个月VIP，预约已到期，预约即将到期)
        /// </summary>
        public string FollowUpTimeScope { get; set; }

        /// <summary>
        /// 客户的类型（行业，意向）
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// 客户档案id
        /// </summary>
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 跟进人Id
        /// </summary>
        public string FollowUpPersonId { get; set; }

        /// <summary>
        /// 拜访对像（职称）
        /// </summary>
        public string ProFessionalTitles { get; set; }

        /// <summary>
        /// 客户联系人
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 客户联系电话
        /// </summary>
        public string ContactNumber { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        public string FollowUpType { get; set; }

        /// <summary>
        /// 上次跟进时间
        /// </summary>
        public string LastFollowUpDate { get; set; }

        /// <summary>
        /// 下次跟进时间
        /// </summary>
        public string NextFollowUpDate { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 跟进描述
        /// </summary>
        public string FollowUpDescription { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        public string Typegroupname { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

    }
}
