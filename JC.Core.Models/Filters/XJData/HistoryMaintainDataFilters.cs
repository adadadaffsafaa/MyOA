using JC.Core.Models.Filters;
using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.XJData
{
    public class HistoryMaintainDataFilters :BaseFilter
    {

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carNum { get; set; }

        /// <summary>
        /// 车牌号集合
        /// </summary>
        public List<string> carNumList { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        public string motorCadeName { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        public string costomerLevel { get; set; }


        /// <summary>
        /// 维护区域
        /// </summary>
        public string area { get; set; }


        /// <summary>
        /// 技服
        /// </summary>
        public string workMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        public string khAutograph { get; set; }



        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? maintainDate { get; set; }

        /// <summary>
        /// 巡检时间开始
        /// </summary>
        public DateTime? maintainDate_end { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }


        /// <summary>
        /// 创建时间开始
        /// </summary>
        public DateTime? CreateDateStartTime { get; set; }

        /// <summary>
        /// 创建时间结束
        /// </summary>
        public DateTime? CreateDateEndTime { get; set; }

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
