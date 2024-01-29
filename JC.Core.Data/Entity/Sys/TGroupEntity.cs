using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 组实体
    /// </summary>
    [Description("组实体")]
    public class TGroupEntity : BaseEntity
    {
        /// <summary>
        /// 组名称
        /// </summary>
        [Description("组名称")]
        [MaxLength(50),Required]
        public string GroupName { get; set; }

        /// <summary>
        /// 父组Id
        /// </summary>
        [Description("父组Id")]
        [MaxLength(36)]
        public string ParentGroupId { get; set; }

        /// <summary>
        /// 父组名称
        /// </summary>
        [Description("父组名称")]
        [MaxLength(50)]
        public string ParentGroupName { get; set; }

        /// <summary>
        /// 组描述
        /// </summary>
        [Description("组描述")]
        public string Description { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Description("部门名称")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 组长
        /// </summary>
        [Description("组长")]
        public string TeamLeader { get; set; }

        /// <summary>
        /// 组长id
        /// </summary>
        [Description("组长Id")]
        public string TeamLeaderId { get; set; }
    }
}
