using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.Finance
{
    /// <summary>
    /// 财务批量操作记录表
    /// </summary>
    public class FinanceBatchOperationRecordEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Description("创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        [Description("模块")]
        public string Modular { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        [Description("页面名称")]
        public string PageName { get; set; }

        /// <summary>
        /// 功能
        /// </summary>
        [Description("功能")]
        public string Function { get; set; }

        /// <summary>
        /// 批量Id集
        /// </summary>
        [Description("批量Id集")]
        public string BatchIds { get; set; }

        /// <summary>
        /// 批量编辑内容
        /// </summary>
        [Description("批量编辑内容")]
        public string BatchEditContent { get; set; }
    }
}
