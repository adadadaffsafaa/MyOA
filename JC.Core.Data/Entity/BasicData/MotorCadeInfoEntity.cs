using JC.Core.Data.Entity.XJData;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("车队信息")]
    /// <summary>
    /// 车队信息实体
    /// </summary>
    public class MotorCadeInfoEntity : BaseEntity
    {

        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string CBLId { get; set; }
        /// <summary>
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Description("车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 车队联系人电话变更原因
        /// </summary>
        [Description("车队联系人电话变更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 车队区域实体
        /// </summary>
        [Description("车队区域实体")]
        public DistributionAreaEntity DistributionArea { get; set; }


        /// <summary>
        /// 车队区域
        /// </summary>
        [Description("车队区域")]
        public string MotorCadeArea { get; set; }

        /// <summary>
        /// 车队区域ID
        /// </summary>
        [Description("车队区域ID")]
        public string MotorCadeAreaId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 巡检用户
        /// </summary>
        public XJUserEntity XJUser { get; set; }

        /// <summary>
        /// 巡检用户ID
        /// </summary>
        public string XJUserId { get; set; }

        /// <summary>
        /// 车辆列表
        /// </summary>
        public virtual IList<CarInfoEntity> CarInfos { get; set; }

        /// <summary>
        /// 车辆异常列表
        /// </summary>
        public virtual IList<CarAbnormalEntity> CarAbnormal { get; set; }

        /// <summary>
        /// 车数量
        /// </summary>
        public int CarNum { get; set; }

        /// <summary>
        /// 是否巡检
        /// </summary>
        public string IsXJ { get; set; }


    }
}
