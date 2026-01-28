using System;
using System.Collections.Generic;

namespace JC.Core.Models.Filters
{
    /// <summary>
    /// 菜单搜索过滤器
    /// </summary>
    public class MaintainDataFilters : BaseFilter
    {
        /// <summary>
        /// 是否异常结算
        /// </summary>
        public string abnormalISNYStatement { get; set; }

        /// <summary>
        /// 维护单类型
        /// </summary>
        public string maintainType { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string motorCadeName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string costomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomerType { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string area { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xJAreaName { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        public string isMaintain { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        public string isOver { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 截止维护日期
        /// </summary>
        public DateTime? MaintainDate_end { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        public string WorkMan { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string Recorder { get; set; }

        /// <summary>
        /// 起始日期-下单
        /// </summary>
        public DateTime? RecorderTime_start { get; set; }

        /// <summary>
        /// 截止日期-下单
        /// </summary>
        public DateTime? RecorderTime_end { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        public string ThisDriverTel { get; set; }

        /// <summary>
        /// 第三方监控id
        /// </summary>
        public string ThirdPartyMonitorId { get; set; }

        /// <summary>
        /// 第三方监控id集合
        /// </summary>
        public List<string> ThirdPartyMonitorIdList { get; set; }

        /// <summary>
        /// 登录账号
        /// </summary>
        public string LoginName { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        public string Keys { get; set; }
    }
}

