
using JC.Core.Infrastructure.Enums;
using System.ComponentModel;


namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 客户联系表实体
    /// </summary>
    [Description("客户联系表实体")]
    public class CustomerContactEntity : BaseEntity
    {
        /// <summary>
        /// 客户档案id
        /// </summary>
        [Description("客户档案id")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        ///  职称
        /// </summary>
        [Description("职称")]
        public string ProFessionalTitles { get; set; }

        /// <summary>
        ///  联系人
        /// </summary>
        [Description("联系人")]
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }


    }
}
