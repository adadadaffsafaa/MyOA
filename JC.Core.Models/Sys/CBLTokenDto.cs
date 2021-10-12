using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Sys
{
    /// <summary>
    /// 车百路Token
    /// </summary>
    public class CBLTokenDto
    {
        /// <summary>
        /// token
        /// </summary>
        public string access_token { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string token_type { get; set; }

        /// <summary>
        /// 有效时长
        /// </summary>
        public int expires_in { get; set; }

        /// <summary>
        /// 有效时长
        /// </summary>
        public int apiexpires_in { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 返回数据集合
        /// </summary>
        public response response { get; set; }

        /// <summary>
        /// Api
        /// </summary>
        public response UrlApi { get; set; }


    }

    public class response
    {
        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string token { get; set; }

        /// <summary>
        /// 有效时长
        /// </summary>
        public double expires_in { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string token_type { get; set; }
    }
}
