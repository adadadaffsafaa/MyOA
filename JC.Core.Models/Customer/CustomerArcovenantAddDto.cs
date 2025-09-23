using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Customer
{
    /// <summary>
    /// 客户合同添加DTO
    /// </summary>
    public class CustomerArcovenantAddDto
    {
        /// <summary>
        /// 客户档案ID
        /// </summary>
        [Required(ErrorMessage = "客户档案ID不能为空")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Required(ErrorMessage = "客户名称不能为空")]
        [MaxLength(60, ErrorMessage = "客户名称长度不能超过60个字符")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 合同名称
        /// </summary>
        [Required(ErrorMessage = "合同名称不能为空")]
        [MaxLength(255, ErrorMessage = "合同名称长度不能超过255个字符")]
        public string CovenantName { get; set; }

        /// <summary>
        /// 合同开始时间
        /// </summary>
        public DateTime? CovenantStartDate { get; set; }

        /// <summary>
        /// 合同截至时间
        /// </summary>
        public DateTime? CovenantExpireDate { get; set; }


        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; } = false;

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; } = Guid.NewGuid().ToString("N");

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
        /// 附件列表
        /// </summary>
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
