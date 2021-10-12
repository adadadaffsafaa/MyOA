using System.ComponentModel;

namespace JC.Core.Models.Enum
{
    /// <summary>
    /// 菜单类型
    /// </summary>
    public enum CustomerType : byte
    {
        /// <summary>
        /// 混凝土
        /// </summary>
        [Description("混凝土")]
        cement = 1,

        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        Personal = 2,

        /// <summary>
        /// 出租
        /// </summary>
        [Description("出租")]
        Taxi = 3,

        /// <summary>
        /// 公交
        /// </summary>
        [Description("公交")]
        Bus = 4
    }
}
