using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 历史正常巡检记录表
    /// </summary>
    [Description("历史正常巡检记录表")]
    public class HistoryXJNormalEntity : BaseEntity
    {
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
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string MotorCadeInfoName { get; set; }

        /// <summary>
        /// 账号名称
        /// </summary>
        [Description("账号名称")]
        public string Account { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Description("车辆总数")]
        public string CarsCount { get; set; }

        /// <summary>
        /// 巡检情况
        /// </summary>
        [Description("巡检情况")]
        public string XJSituation { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        [Description("巡检区域")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 巡检时间
        /// </summary>
        [Description("巡检时间")]
        public DateTime XJDateTime { get; set; }

        /// <summary>
        /// 巡检人
        /// </summary>
        [Description("巡检人")]
        public string XJPerson { get; set; }

       
    }
}
