using System;

namespace JC.Core.Models.Filters.Prove
{
    /// <summary>
    /// 维修证明查询过滤类
    /// </summary>
    public class MaintainProveFiters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 车主
        /// </summary>
        public string CarOwner { get; set; }

        /// <summary>
        /// 打印处理状态
        /// </summary>
        public string PrintedHandleState { get; set; }

        /// <summary>
        /// 作废状态
        /// </summary>
        public string IsInvalidatedStr { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public string AuditState { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// 下单日期开始
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 下单日期结束
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        public string ProveNumber { get; set; }

        /// <summary>
        /// 是否拥有超级管理员角色
        /// </summary>
        public bool IsSuperAdminFlag { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 证明备注
        /// </summary>
        public string ProveRemarks { get; set; }

        /// <summary>
        /// 作废备注
        /// </summary>
        public string InvalidatedRemarks { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string LicensePlateColor { get; set; }
    }
}

