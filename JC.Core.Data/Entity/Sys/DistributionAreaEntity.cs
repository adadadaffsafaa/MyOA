/*******************************************************************************
* Copyright (C) Jcts.Com
* 
* Author: dj.wong
* Create Date: 09/04/2015 11:47:14
* Description: Automated building by service@Jcts.com 
* 
* Revision History:
* Date         Author               Description
*
*********************************************************************************/


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 区域分配
    /// </summary>
    [Description("区域分配")]
    public class DistributionAreaEntity : BaseEntity
    {      

        /// <summary>
        /// 行政区域名称
        /// </summary>
        [Description("行政区域名称")]
        public string AreaName { get; set; }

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
        /// 车队列表
        /// </summary>
        public virtual IList<MotorCadeInfoEntity> MotorCadeInfos { get; set; }

        /// <summary>
        /// 区域车辆总数
        /// </summary>
        [NotMapped]
        public int CarSum { get; set; }

        /// <summary>
        /// 区域用户数
        /// </summary>
        [NotMapped]
        public int AreUser { get; set; }
    }
}
