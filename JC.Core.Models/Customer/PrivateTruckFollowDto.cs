using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class PrivateTruckFollowDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 批量跟进id数组
        /// </summary>
        [Display(Name = "批量跟进id数组")]
        public String[] BatchFollowIdArrays { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 批量跟进车牌号
        /// </summary>
        [Display(Name = "跟进车牌号")]
        public string BatchFollowCarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }

        /// <summary>
        /// 批量跟进车载号
        /// </summary>
        [Display(Name = "跟进车载号")]
        public string BatchFollowTerminalID { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Display(Name = "车主联系方式")]
        public string ContactMode { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "下次缴费时间字符串")]
        public String NextTimePayDateStr { get; set; }

        /// <summary>
        /// 下次跟进时间
        /// </summary>
        [Display(Name = "下次跟进时间")]
        public DateTime? NextFollowTime { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public DateTime? AbnormalDate { get; set; }

        /// <summary>
        /// 下次跟进时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "下次跟进时间字符串")]
        public String NextFollowTimeStr { get; set; }

        /// <summary>
        /// 最后开证明时间
        /// </summary>
        [Display(Name = "最后开证明时间")]
        public DateTime? EndCertifyTime { get; set; }

        /// <summary>
        /// 最后开证明时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "最后开证明时间字符串")]
        public String EndCertifyTimeStr { get; set; }

        /// <summary>
        /// 最近三次跟进记录
        /// </summary>
        [Display(Name = "最近三次跟进记录")]
        public string FollowRecord { get; set; }

        /// <summary>
        /// 所有跟进记录
        /// </summary>
        [Display(Name = "所有跟进记录")]
        public string AllFollowRecord { get; set; }

        /// <summary>
        /// 最后入账时间
        /// </summary>
        [Display(Name = "最后入账时间")]
        public DateTime? LastPayDate { get; set; }

        /// <summary>
        /// 最后入账时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "最后入账时间字符串")]
        public String LastPayDateStr { get; set; }

        /// <summary>
        /// 行驶证到期时间
        /// </summary>
        [Display(Name = "行驶证到期时间")]
        public DateTime? LicenseExpirationTime { get; set; }

        /// <summary>
        /// 行驶证到期时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "行驶证到期时间字符串")]
        public String LicenseExpirationTimeStr { get; set; }

        /// <summary>
        /// 使用状态（在网、退网、暂停、退网）
        /// </summary>
        [Display(Name = "使用状态（在网、退网、暂停、报废）")]
        [MaxLength(36)]
        public string UseState { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Display(Name = "本次跟进情况")]
        public String FollowCondition { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        [Display(Name = "跟进类型")]
        public String FollowUpType { get; set; }

        /// <summary>
        /// 跟进人
        /// </summary>
        [Display(Name = "跟进人")]
        public String Creator { get; set; }

        /// <summary>
        /// 跟进时间
        /// </summary>
        [Display(Name = "跟进时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 跟进内容
        /// </summary>
        [Display(Name = "跟进内容")]
        public String ModifiedContent { get; set; }

        /// <summary>
        /// 基础资料id
        /// </summary>
        [Display(Name = "基础资料id")]
        public String BasicInformationId { get; set; }

        /// <summary>
        /// 转入公司
        /// </summary>
        [Display(Name = "转入公司")]
        public String MoveCompany { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        [MaxLength(20)]
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        [Display(Name = "用户名称")]
        public String UserName { get; set; }

    }
}
