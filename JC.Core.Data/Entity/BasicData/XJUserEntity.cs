using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("巡检用户信息")]
    /// <summary>
    /// 巡检用户实体
    /// </summary>
    public class XJUserEntity : BaseEntity
    {
        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string UserType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Description("车百路账号")]
        public string CBLAccount { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Description("老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 老板电话变更原因
        /// </summary>
        [Description("老板电话变更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 用户类型（油检用户==1,巡检用户==0）
        /// </summary>
        [Description("用户类型")]
        public int Typenum { get; set; }


        /// <summary>
        /// 沟通天数
        /// </summary>
        [Description("沟通天数")]
        public int CommunicateDays { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        [Description("维护天数")]
        public int MaintainDays { get; set; }

        /// <summary>
        /// 巡检模式
        /// </summary>
        [Description("巡检模式")]
        public string XJModel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public CostomerTypeEntity CostomerType { get; set; }

        /// <summary>
        /// 客户级别ID
        /// </summary>
        public string CostomerTypeId { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string CostomerTypeName { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 车队列表
        /// </summary>
        public virtual IList<MotorCadeInfoEntity> MotorCadeInfos { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 车百路Id
        /// </summary>
        public string CBLId { get; set; }
    }
}
