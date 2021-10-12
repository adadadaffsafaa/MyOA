using JC.Core.Data.Entity.XJData;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 巡检数据Entity
    /// </summary>
    [Description("巡检数据")]
    public class XJDataEntity : BaseEntity
    {
        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string CBLId { get; set; }

        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string MotorCadeid { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Description("车百路账号")]
        public string LoginName { get; set; }

        /// <summary>
        /// 上次协调巡检时间
        /// </summary>
        [Description("上次协调巡检时间")]
        public string XJDate { get; set; }

        /// <summary>
        /// 沟通时间
        /// </summary>
        [Description("沟通时间")]
        public DateTime? Gttime { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        public string Area { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Description("老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 所属巡检区域
        /// </summary>
        [Description("所属巡检区域")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 所属技服区域
        /// </summary>
        [Description("所属技服区域")]
        public string JFAreaName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        //______________________巡检用户字段_______________________
        /// <summary>
        /// 车百路账号
        /// </summary>
        [Description("车百路账号")]
        public string CBLAccount { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string UserType { get; set; }
        //______________________车队字段_______________________
        /// <summary>
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 需要维护车辆数
        /// </summary>
        /// [Description("需要维护车辆数")]
        public int CarNum { get; set; }

        //__________________计算车辆正常异常字段____________________
        /// <summary>
        /// 总车辆数
        /// </summary>
        [Description("总车辆数")]
        public string SumNum { get; set; }

        /// <summary>
        /// 正常车辆数
        /// </summary>
        [Description("正常车辆数")]
        public string NormalNum { get; set; }

        /// <summary>
        /// 异常车辆数
        /// </summary>
        [Description("异常车辆数")]
        public string AbnormalNum { get; set; }

        /// <summary>
        /// 已处理车辆数
        /// </summary>
        [Description("未处理车辆数")]
        public string ProcessNum { get; set; }

        /// <summary>
        /// 未维护车辆数
        /// </summary>
        [Description("未维护车辆数")]
        public string NomaintainNum { get; set; }

        /// <summary>
        /// 是否超期
        /// </summary>
        [Description("是否超期")]
        public string OverdueState { get; set; }


        //_______________________关联表_________________________
        /// <summary>
        /// 关联车辆异常表：一对多双向关联：子
        /// </summary>
        [Description("此巡检数据下的异常车辆")]
        public virtual IList<CarAbnormalEntity> CarAbnormal { get; set; }

    }
}
