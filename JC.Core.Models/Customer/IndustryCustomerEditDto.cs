using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class IndustryCustomerEditDto
    {

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "车载号")]
        public string TerminalID { get; set; }


        /// <summary>
        /// 车队名
        /// </summary>
        [Display (Name = "车队名")]
        public string MotorCade { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        [Display(Name ="服务起始时间")]
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        [Display(Name = "服务截至时间")]
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 服务起始时间(yyyy-MM-dd)
        /// </summary>
        [Display(Name = "服务起始时间拓展")]
        public string ServiceBeginTimeEx { get; set; }

        /// <summary>
        /// 服务截至时间(yyyy-MM-dd)
        /// </summary>
        [Display(Name = "服务截至时间拓展")]
        public string ServiceEndTimeEx { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        [Display(Name = "月份")]
        public int Month { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display (Name ="服务费/年")]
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
        public decimal? Money { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// ID组
        /// </summary>
        [Display(Name = "ID组")]
        public string Ids { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; }
    
        /// <summary>
        /// 序号
        /// </summary>
        public int SerialNumber { get; set; }
    }
}
