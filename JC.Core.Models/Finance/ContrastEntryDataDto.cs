using System;

namespace JC.Core.Models.Finance
{
    /// <summary>
    /// 对比入账数据Dto
    /// </summary>
    public class ContrastEntryDataDto
    {
        /// <summary>
        /// 入账日期
        /// </summary>
        public String EntryDate { get; set; }

        /// <summary>
        /// 本次应缴费日期
        /// </summary>
        public String ThisTimePayDate { get; set; }

        /// <summary>
        /// 是否相同的，默认不相同
        /// </summary>
        public Boolean IsSame { get; set; } = false;
    }
}
