using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Finance.FinancialVehicleManagement
{
    public class FinancialVehicleManagementUpdateDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Display(Name = "客户单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CostomerType { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        [Remote("VerifyTerminalID", "BasicInformation", ErrorMessage = "车载号已经存在", AdditionalFields = "Id")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 第二车牌号
        /// </summary>
        [Display(Name = "第二车牌号")]
        public String SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "第一签约时间字符串")]
        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Display(Name = "第一签约人ID")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人扩展
        /// </summary>
        [Display(Name = "第一签约人扩展")]
        public String FirstSignerExt { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        [Display(Name = "所属业务员ID")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员扩展
        /// </summary>
        [Display(Name = "所属业务员扩展")]
        public String BelongingBusinessExt { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Display(Name = "变更内容")]
        public String ModifiedContents { get; set; }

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
    }
}
