using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 联系电话实体
    /// </summary>
    [Description("联系电话实体")]
    public class CustomerarCarNumTelephoneEntity
    {

        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 1-客户名称、2-车牌号
        /// </summary>
        [Description("1-客户名称、2-车牌号")]
        public int Type { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        [Description("值")]
        public string Data { get; set; }

        /// <summary>
        /// 电话号码
        /// </summary>
        [Description("电话号码")]
        public string Telephone { get; set; }

    }
}
