using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 新装入账Api实体
    /// </summary>
    [Description("新装入账Api实体")]
    public class InstallAccountApiEntity : BaseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public string createdatetimestr { get; set; }

        /// <summary>
        /// 基础资料表Id
        /// </summary>
        public string basicInformationid { get; set; }

        /// <summary>
        /// 新装表Id
        /// </summary>
        public string installid { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        public string costomerunit { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        public string motorcade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carnum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string selfmadenumber { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        public string terminalid { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string equipmentname { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        public string departmentid { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string departmentname { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        public string businessid { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        public string business { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        public string entrybusinessid { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string entrybusiness { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        public string firstsignerid { get; set; }

        /// <summary>
        /// 第一签约人（业务员）
        /// </summary>
        public string firstsigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        public string firstsigningtimestr { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public string installdatestr { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        public string paymentmode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        public decimal? installfee { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public decimal? servicefee { get; set; }

        /// <summary>
        /// 应收金额（安装费）
        /// </summary>
        public decimal? receivableamount { get; set; }

        /// <summary>
        /// 已收金额
        /// </summary>
        public decimal? receivedamount { get; set; }

        /// <summary>
        /// 未收金额（应收金额）
        /// </summary>
        public decimal? notreceivedamount { get; set; }

        /// <summary>
        /// 回款状态(未回款、部分回款、已回款)
        /// </summary>
        public string paymentstate { get; set; }
    }
}
