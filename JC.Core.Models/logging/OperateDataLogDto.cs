using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.logging
{
    /// <summary>
    /// 实体操作日志明细
    /// </summary>
    [Description("系统-模块数据日志明细信息")]
    public class OperateDataLogDto
    {

        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 操作人真实姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        public String CreateDateTimeString { get; set; }


        /// <summary>
        /// 获取或设置 执行的功能名称
        /// </summary>
        [StringLength(100)]
        public string FunctionName { get; set; }

        /// <summary>
        /// 获取或设置 操作类型
        /// </summary>
        [Description("操作类型")]
        public OperatingType OperateType { get; set; }




    }
}
