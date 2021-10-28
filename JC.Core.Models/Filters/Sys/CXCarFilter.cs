
using JC.Core.Models.Enum;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class CXCarFilter : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 字典编码
        /// </summary>
        public string TypeGroupCode { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        public string TypeGroupName { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string SelfNumber { get; set; }

        /// <summary>
        /// SIMID
        /// </summary>
        public string SimId { get; set; }

        /// <summary>
        /// TerminalId
        /// </summary>
        public string TerminalId { get; set; }
    }
}

