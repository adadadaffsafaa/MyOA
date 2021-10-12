using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    public class CommissionModelEntity : BaseEntity
    {
        /// <summary>
        /// 提成模式
        /// </summary>
        [Description("提成模式")]
        [MaxLength(36)]
        public string Model { get; set; }
    }
}
