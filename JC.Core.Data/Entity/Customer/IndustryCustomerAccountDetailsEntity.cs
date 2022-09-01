using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 行业客户入账表
    /// </summary>
    [Description("行业客户入账明细表实体")]
    public class IndustryCustomerAccountDetailsEntity : BaseEntity
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        [MaxLength(20)]
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Description("车载号")]
        [MaxLength(36)]
        public string TerminalID { get; set; }


        /// <summary>
        /// 车队名
        /// </summary>
        [Description("车队名")]
        [MaxLength(50)]
        public string MotorCade { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Description("服务起始时间")]
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        [Description("服务截至时间")]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        [Description("月份")]
        [MaxLength(11)]
        public int Month { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Description("服务费")]
        [MaxLength(10)]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 设备费/套(安装费)
        /// </summary>
        [Description("设备费")]
        [MaxLength(10)]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Description("金额")]
        [MaxLength(10)]
        public decimal? Money { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 入账表ID
        /// </summary>
        [Description("入账表ID")]
        [MaxLength(36)]
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 基础资料表ID
        /// </summary>
        [Description("入账表ID")]
        [MaxLength(36)]
        public string BasicInformationId { get; set; }

        /// <summary>
        /// 是否入账
        /// </summary>
        public bool IsEntry { get; set; }
    }
}