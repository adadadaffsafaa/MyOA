
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 维护数据模型
    /// </summary>
    public class MaintainSelectDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Area { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Display(Name = "车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Bussiness { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        [Display(Name = "司机电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public string AbnormalTime { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public string MaintainDate { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Display(Name = "维护注意事项")]
        public string MaintainMatter { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 维护跟进情况
        /// </summary>
        [Display(Name = "维护跟进情况")]
        public string maintainMess { get; set; }

        /// <summary>
        /// 处理情况
        /// </summary>
        [Display(Name = "处理情况")]
        public string ProcessMess { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Display(Name = "责任人")]
        public string DutyMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public string WorkMan1 { get; set; }

        /// <summary>
        /// 是否签名
        /// </summary>
        [Display(Name = "是否签名")]
        public string IsSign { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

    }
}
