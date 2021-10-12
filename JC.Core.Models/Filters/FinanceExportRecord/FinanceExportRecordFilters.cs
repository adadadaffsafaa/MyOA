using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.FinanceExportRecord
{
    public class FinanceExportRecordFilters :BaseFilter
    {
        /// <summary>
        /// 导出模块名称
        /// </summary>
        public string ExportNameType { get; set; }

    }
}
