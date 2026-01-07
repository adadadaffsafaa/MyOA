using System;
using System.Collections.Generic;

namespace JC.Core.Models.CarDataLibrary
{
    /// <summary>
    /// 钉盘查询接口返回的文件项
    /// </summary>
    public class DingpanFileItem
    {
        public string Bucket { get; set; } = string.Empty;
        public string ObjectName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// 服务器侧补充：是否为图片类型
        /// </summary>
        public bool IsImage { get; set; }
    }

    /// <summary>
    /// 钉盘查询接口 result 部分
    /// </summary>
    public class DingpanFileResult
    {
        public string PlateKey { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public List<DingpanFileItem> Items { get; set; } = new();
    }

    /// <summary>
    /// 钉盘查询接口完整返回
    /// </summary>
    public class DingpanFileResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public int Code { get; set; }
        public DingpanFileResult? Result { get; set; }
        public long Timestamp { get; set; }
    }
}


