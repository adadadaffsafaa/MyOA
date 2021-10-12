using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 历史巡检数据UpdateDto
    /// </summary>
    public class HistoryXJDataUpdateDto
    {

        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号")]
        public string LoginName { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string abnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public string AbnormalTime { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public string AbnormalDate { get; set; }

        /// <summary>
        /// 巡检时间
        /// </summary>
        [Display(Name = "巡检时间")]
        public string XJDate { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 沟通情况
        /// </summary>
        [Display(Name = "沟通情况")]
        public string connectMess { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string ContactMan { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string ContactTel { get; set; }



        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeName { get; set; }




        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 所属巡检区域
        /// </summary>
        [Display(Name = "所属巡检区域")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 巡检人
        /// </summary>
        [Display(Name = "巡检人")]
        public string XJMan { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 车队表ID
        /// </summary>
        [Display(Name = "车队表ID")]
        public string MtorCadeInfo_ID { get; set; }

        /// <summary>
        /// XJData表ID
        /// </summary>
        [Display(Name = "XJData表ID")]
        public string XJData_ID { get; set; }

        /// <summary>
        /// 车辆异常表ID
        /// </summary>
        [Display(Name = "车辆异常表ID")]
        public string CarAbnormal_ID { get; set; }

    }
}
