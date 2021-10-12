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
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 用户登录日志实体
    /// </summary>
    [Description("用户登录日志实体")]

    public class LoginLogEntity : BaseEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Description("用户ID")]
        public string UserId { get; set; }

        /// <summary>
        /// 登录账号
        /// </summary>
        [Description("登录账号")]
        public string LoginName { get; set; }

        /// <summary>
        /// 登录IP地址
        /// </summary>
        [Description("登录IP地址")]
        public string IP { get; set; }

        /// <summary>
        /// 登录结果信息
        /// </summary>
        [Description("登录结果信息")]
        public string Message { get; set; }
    }
}
