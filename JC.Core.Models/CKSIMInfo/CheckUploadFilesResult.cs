using System.Collections.Generic;

namespace JC.Core.Models.CKSIMInfo
{
    /// <summary>
    /// 校验导入文件结果
    /// </summary>
    public class CheckUploadFilesResult
    {
        /// <summary>
        /// 是否成功（没有重复ID）
        /// </summary>
        public bool Success { get; set; } = true;

        /// <summary>
        /// 错误信息（如果有重复ID）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Excel表格中重复的ID列表
        /// </summary>
        public List<string> DuplicateIds { get; set; } = new List<string>();

        /// <summary>
        /// 在basicinformation表中已存在的ID列表
        /// </summary>
        public List<string> ExistingIds { get; set; } = new List<string>();
    }
}

