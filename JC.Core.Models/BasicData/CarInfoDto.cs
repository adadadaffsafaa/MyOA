
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 车辆资料模型
    /// </summary>
    public class CarInfoDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }


        /// <summary>
        /// 终端ID
        /// </summary>
        [Display(Name = "终端ID")]
        public string TerminalID { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Display(Name = "Sim卡号"), Required(ErrorMessage = "Sim卡号不能为空")]
        public string SimID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号"), Required(ErrorMessage = "车牌号不能为空")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 所属车队名称
        /// </summary>
        public string MotorCadeInfoName { get; set; }

        /// <summary>
        /// 所属车队ID
        /// </summary>
        public string MotorCadeInfoId { get; set; }

        /// <summary>
        /// 车百路平台车辆ID
        /// </summary>
        public string CBLId { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 车队区域
        /// </summary>
        public string MotorCadeArea { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 司机联系电话
        /// </summary>
        public string DriverTel { get; set; }

        /// <summary>
        /// 司机电话变更原因
        /// </summary>
        [Display(Name = "司机电话更原因")]
        public string ReasonChange { get; set; }

        public string XJUserId { get; set; }

        public string CBLAccount { get; set; }

        public string CBLAccountId { get; set; }

        public string MotorCadeId { get; set; }

        public string CBLMotorId { get; set; }

        public string CBLMotorName { get; set; }

    }
}
