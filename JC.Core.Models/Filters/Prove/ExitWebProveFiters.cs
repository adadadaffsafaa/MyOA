using System;

namespace JC.Core.Models.Filters.Prove
{
    /// <summary>
    /// 退网证明查询过滤类
    /// </summary>
    public class ExitWebProveFiters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 主键id数组
        /// </summary>
        public string[] IdArray { get; set; }

        /// <summary>
        /// 主键id数组字符串
        /// </summary>
        public string IdArrayStr { get; set; }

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

        /// <summary>
        /// 填表人
        /// </summary>
        public string FillingName { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 车牌/ID字符串
        /// </summary>
        public string Content { get; set; }
    }
}
