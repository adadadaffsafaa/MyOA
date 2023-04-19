using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Customer
{
    public class IndustryCustomerMessageEditDto
    {
        //---------------行业客户信息编辑Dto--------------
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 主键数组
        /// </summary>
        [Display(Name = "主键数组")]
        public String[] IdArray { get; set; }

        /// <summary>
        /// 所选车辆主键数组
        /// </summary>
        [Display(Name = "所选车辆主键数组")]
        public String[] SelectedIdArray { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public String CarType { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        [Display(Name = "车队名")]
        public String MotorCade { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Display(Name = "服务起始时间")]
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        [Display(Name = "服务截至时间")]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        [Display(Name = "月份")]
        public String Month { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费/年")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 设备费/套(安装费)
        /// </summary>
        [Display(Name = "设备费/套")]
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        [Display(Name = "金额")]
        public decimal Money { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        [Display(Name = "服务类型")]
        public String FeeType { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public int CarCount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 状态  
        /// </summary>
        [Display(Name = "状态")]
        public String State { get; set; }

        /// <summary>
        /// 所属业务员id  
        /// </summary>
        [Display(Name = "所属业务员id")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属集团 
        /// </summary>
        [Display(Name = "所属集团 ")]
        public String MemberShipGroup { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CostomerType { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人id
        /// </summary>
        [Display(Name = "第一签约人id")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 所属人
        /// </summary>
        [Display(Name = "所属人")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public String UseState { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal ReceivablesMoney { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        [Display(Name = "业务联系人")]
        public String BusinessContacts { get; set; }

        /// <summary>
        /// 新装表id
        /// </summary>
        [Display(Name = "新装表id")]
        public String InstallAccountId { get; set; }

        /// <summary>
        /// ID组
        /// </summary>
        [Display(Name = "ID组")]
        public String Ids { get; set; }

        /// <summary>
        /// 车牌号
        /// 对 CarNum 作特殊处理，便于查询过滤
        /// 例如：CarNum 值为：吉AY6251（01号），处理后 CarNum_query 值为：吉AY6251
        /// </summary>
        [Display(Name = "用于查询过滤车牌号")]
        public String CarNum_query { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        [Display(Name = "优惠月数")]
        public int PreferentialMonths { get; set; } = 0;

    }
}
