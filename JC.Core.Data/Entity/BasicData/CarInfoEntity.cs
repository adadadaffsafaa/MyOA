using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("车辆信息")]
    /// <summary>
    /// 车辆信息实体
    /// </summary>
    public class CarInfoEntity : BaseEntity
    {
        /// <summary>
        /// 终端ID
        /// </summary>
        [Description("终端ID")]
        public string TerminalID { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string SimID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string CarNumber { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 所属车队
        /// </summary>
        public MotorCadeInfoEntity MotorCadeInfo { get; set; }

        /// <summary>
        /// 所属车队ID
        /// </summary>
        public string MotorCadeInfoId { get; set; }

        /// <summary>
        /// 车百路平台车辆ID
        /// </summary>
        public string CBLId { get; set; }

        /// <summary>
        /// 司机联系电话
        /// </summary>
        [Description("司机联系电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 司机电话变更原因
        /// </summary>
        [Description("司机电话变更原因")]
        public string ReasonChange { get; set; }
    }
}
