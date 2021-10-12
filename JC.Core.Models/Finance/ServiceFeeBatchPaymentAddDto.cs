using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class ServiceFeeBatchPaymentAddDto
    {
        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal? ReceivableAmount { get; set; } = 0;

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; } = 0;

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        [Display(Name = "缴费方式")]
        public String PaymentMode { get; set; }

        /// <summary>
        /// 上次缴费时间(本次应缴费时间)
        /// </summary>
        [Display(Name = "上次缴费时间")]
        public DateTime? LastTimePayDate { get; set; }

        public string LastTimePayDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        public string NextTimePayDateStr { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数
        /// </summary>
        [Display(Name = "优惠月数")]
        public Int32 PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 基础资料挂账Id集
        /// </summary>
        [Display(Name = "基础资料挂账Id集")]
        public String BasicInformationIds { get; set; }

        /// <summary>
        /// 车牌号集
        /// </summary>
        [Display(Name = "车牌号集")]
        public String CarNums { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        [Display(Name = "安装业务员ID")]
        public String BusinessId { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        [Display(Name = "安装业务员")]
        public String Business { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        [Display(Name = "入账业务员ID")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员扩展
        /// </summary>
        [Display(Name = "安装业务员扩展")]
        public String EntryBusinessExt { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Display(Name = "市场费")]
        public decimal? MarketFee { get; set; } = 0;

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; }

        /// <summary>
        /// 基础资料挂账Id数组
        /// </summary>
        public string[] BasicInformationIdArray { get; set; }
    }
}