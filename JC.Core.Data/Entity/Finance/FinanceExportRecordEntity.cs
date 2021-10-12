using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.Finance
{
    /// <summary>
    /// 财务模块导出记录表
    /// </summary>
    [Description("财务模块导出记录")]
    public class FinanceExportRecordEntity : BaseEntity
    {
        /// <summary>
        /// 导出模块名称
        /// </summary>
        [Description("导出模块名称")]
        public string ExportNameType { get; set; }

    }
}
