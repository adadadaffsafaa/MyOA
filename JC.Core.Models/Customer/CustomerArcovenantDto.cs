using System;
using System.Collections.Generic;

namespace JC.Core.Models.Customer
{
    /// <summary>
    /// 客户合同DTO
    /// </summary>
    public class CustomerArcovenantDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 客户档案ID
        /// </summary>
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 合同名称
        /// </summary>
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
        /// 附件（文本或序列化的附件信息）
        /// </summary>
        public string Enclosure { get; set; }

        /// <summary>
        /// 附件列表
        /// </summary>
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateDateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updater { get; set; }
    }

    /// <summary>
    /// 附件DTO
    /// </summary>
    public class AttachmentDto
    {
        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime UploadTime { get; set; }
    }
}
