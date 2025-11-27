using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Models.Enum
{

    /// <summary>
    /// 是否状态
    /// </summary>
    public enum IsNot
    {
        /// <summary>
        /// 否
        /// </summary>
        [Description("否")]
        否 =0,

        /// <summary>
        /// 是
        /// </summary>
        [Description("是")]
        是 =1
    }


    /// <summary>
    /// 短信场景
    /// </summary>
    public enum SMSScene
    {
        /// <summary>
        /// 设备故障短信提醒（常规）
        /// </summary>
        [Description("设备故障短信提醒（常规）")]
        设备故障短信提醒常规 =1,


        /// <summary>
        /// 设备长期不在线短信提醒
        /// </summary>
        [Description("设备长期不在线短信提醒")]
        设备长期不在线短信提醒 = 2,

        /// <summary>
        /// 服务费到期短信提醒
        /// </summary>
        [Description("服务费到期短信提醒")]
        服务费到期短信提醒 = 3,

        /// <summary>
        /// 服务费超期短信提醒
        /// </summary>
        [Description("服务费超期短信提醒")]
        服务费超期短信提醒 = 4,

        /// <summary>
        /// 违规行为（超速、疲劳报警）短信提醒
        /// </summary>
        [Description("违规行为（超速、疲劳报警）短信提醒")]
        违规行为超速疲劳报警短信提醒 = 5,

        /// <summary>
        /// 个人车主车辆服务到期通知
        /// </summary>
        [Description("个人车主车辆服务到期通知")]
        个人车主车辆服务到期通知 = 6,

        /// <summary>
        /// 司机疲劳驾驶提醒
        /// </summary>
        [Description("司机疲劳驾驶提醒")]
        司机疲劳驾驶提醒 = 7,

        /// <summary>
        /// 车辆超速提醒
        /// </summary>
        [Description("车辆超速提醒")]
        车辆超速提醒 = 8,

        /// <summary>
        /// 升级单北斗
        /// </summary>
        [Description("升级单北斗")]
        升级单北斗 = 9,

        /// <summary>
        /// 车辆不在线提醒
        /// </summary>
        [Description("车辆不在线提醒")]
        车辆不在线提醒 = 10,

        /// <summary>
        /// 自定义短信
        /// </summary>
        [Description("自定义短信")]
        自定义短信 = 99,
    }

    /// <summary>
    /// 短信发送状态
    /// </summary>
    public enum SMSStatus
    {
        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        待审核 = -1,

        /// <summary>
        /// 等待发送
        /// </summary>
        [Description("等待发送")]
        等待发送 =0,

        /// <summary>
        /// 发送成功
        /// </summary>
        [Description("发送成功")]
        发送成功 =1,

        /// <summary>
        /// 发送失败
        /// </summary>
        [Description("发送失败")]
        发送失败 =2
    }

    

    /// <summary>
    /// 系统角色
    /// </summary>
    public enum Roles
    {
        /// <summary>
        /// 超级管理员
        /// </summary>
        [Description("超级管理员")]
        超级管理员 =0,

    }

    public enum UserStatus
    {
        /// <summary>
        /// 未激活
        /// </summary>
        [Description("未激活")]
        未激活 = 0,

        /// <summary>
        /// 激活
        /// </summary>
        [Description("激活")]
        激活 = 1,

        /// <summary>
        /// 锁定
        /// </summary>
        [Description("锁定")]
        锁定 = 2
    }
}
