using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 联系人历史Entity
    /// </summary>
    [Description("历史联系人信息")]
    public class HistoryContactsEntity : BaseEntity
    {
        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称")]
        public string Name { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string Tel { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [Description("变更时间")]
        public DateTime? NowTime { get; set; }

        /// <summary>
        /// 变更原因
        /// </summary>
        [Description("变更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 变更人
        /// </summary>
        [Description("变更人")]
        public string AlteredPerson { get; set; }

        /// <summary>
        /// 车队id
        /// </summary>
        [Description("车队id")]
        public string MOtorCadeInfoID { get; set; }

        /// <summary>
        /// 巡检用户id
        /// </summary>
        [Description("巡检用户id")]
        public string XJUserID { get; set; }

        /// <summary>
        /// 车辆id
        /// </summary>
        [Description("车辆id")]
        public string CarInfoID { get; set; }

        /// <summary>
        /// 标识类型
        /// </summary>
        [Description("标识类型")]
        public string IdentificationType { get; set; }
    }
}
