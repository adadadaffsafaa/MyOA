using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Customer
{
    public class IndustryCustomerMessageFilters : BaseFilter
    {
        /// <summary>
        /// 行业客户单位
        /// </summary>
        public string CustomerUnit { get; set; }

        // <summary>
        /// 个人客户单位
        /// </summary>
        public string PersonalCostomerUnit { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 最早到期时间开始
        /// </summary>
        public DateTime? StartFirstExpireTime { get; set; }

        /// <summary>
        /// 最早到期时间截至
        /// </summary>
        public DateTime? EndFirstExpireTime { get; set; }

        /// <summary>
        /// 所属业务员Id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }
    }
}
