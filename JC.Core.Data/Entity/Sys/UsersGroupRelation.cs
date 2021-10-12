using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 用户组实体
    /// </summary>
    [Description("用户组实体")]
    public class UsersGroupRelationEntity : BaseEntity
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        [Description("用户Id")]
        [MaxLength(36), Required]
        public string UsersId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        [Description("用户名称")]
        [MaxLength(50), Required]
        public string UsersName { get; set; }

        /// <summary>
        /// 组Id
        /// </summary>
        [Description("组Id")]
        [MaxLength(36), Required]
        public string GroupId { get; set; }

        /// <summary>
        /// 组名称
        /// </summary>
        [Description("组名称")]
        [MaxLength(50), Required]
        public string GroupName { get; set; }
    }
}
