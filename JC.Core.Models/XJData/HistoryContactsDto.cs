using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 联系人历史
    /// </summary>
    public class HistoryContactsDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Display(Name = "名称")]
        public string Name { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string Tel { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [Display(Name = "变更时间")]
        public DateTime? NowTime { get; set; }

        public string NowTimeString { get; set; }

        /// <summary>
        /// 变更原因
        /// </summary>
        [Display(Name = "变更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 变更人
        /// </summary>
        [Display(Name = "变更人")]
        public string AlteredPerson { get; set; }

        /// <summary>
        /// 车队id
        /// </summary>
        [Display(Name = "车队id")]
        public string MOtorCadeInfoID { get; set; }

        /// <summary>
        /// 巡检用户id
        /// </summary>
        [Display(Name = "巡检用户id")]
        public string XJUserID { get; set; }

        /// <summary>
        /// 车辆id
        /// </summary>
        [Display(Name = "车辆id")]
        public string CarInfoID { get; set; }

        /// <summary>
        /// 标识类型
        /// </summary>
        [Display(Name = "标识类型")]
        public string IdentificationType { get; set; }
    }
}
