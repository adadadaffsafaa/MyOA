using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.CBLModel
{
    public class UserSubmit
    {
        /// <summary>
        /// 当前页码
        /// </summary>
        public int page { get; set; }

        /// <summary>
        /// 列表行数
        /// </summary>
        public int rp { get; set; }

        /// <summary>
        /// 列表行数
        /// </summary>
        public int rows { get; set; }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string sortname { get; set; }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string sort { get; set; }

        /// <summary>
        /// 排序方式（ASC或DESC)
        /// </summary>
        public string sortorder { get; set; }

        /// <summary>
        /// 排序方式
        /// </summary>
        public string order { get; set; }

        public string query { get; set; }

        public string pagin { get; set; }

        public string companyId { get; set; }

        public string vehiIDNO  { get; set; }

        public string filterRules { get; set; }

        public string keyValue { get; set; }

        /// <summary>
        /// 页面大小
        /// </summary>
        public int pageSize { get; set; }
    }
}
