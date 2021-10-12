using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 记录自动创建挂账数据
    /// 客户管理系统-入账时，如果收款项目是有设备费的添加新装入账记录，此时，如果没有挂账数据，则会自动创建挂账数据
    /// 这里记录对应的客户管理系统入账单Id和自动创建的新装挂账Id
    /// </summary>
    public class InstallAccountRecordsEntity : BaseEntity
    {
        /// <summary>
        /// 客户管理系统入账单Id
        /// </summary>
        [Description("客户管理系统入账单Id")]
        [MaxLength(36)]
        public int CustfinaId { get; set; }

        /// <summary>
        /// 新装挂账Id
        /// </summary>
        [Description("新装挂账Id")]
        [MaxLength(36)]
        public string InstallAccountId { get; set; }
    }
}
