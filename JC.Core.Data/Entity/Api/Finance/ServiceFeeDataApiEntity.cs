using System;

namespace JC.Core.Data.Entity.Api.Finance
{
    public class ServiceFeeDataApiEntity
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string MotorCade { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string CarNumber { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 服务截止时间
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public string Month { get; set; }

        /// <summary>
        /// 单月收款：元/月
        /// </summary>
        public decimal UnitPayment { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal Money { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
