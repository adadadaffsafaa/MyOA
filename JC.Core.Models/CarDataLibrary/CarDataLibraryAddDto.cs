using JC.Core.Models.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库新增DTO
    /// </summary>
    public class CarDataLibraryAddDto
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        [Required(ErrorMessage = "车牌号不能为空")]
        public string CarNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 车类型（行业车、个人车）
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 客户档案ID（行业车时使用）
        /// </summary>
        [Display(Name = "客户档案ID")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [Display(Name = "附件")]
        public string Enclosure { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string Creator { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// 附件列表
        /// </summary>
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
