using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Api
{
    public class ApiInstallFormFilters : BaseFilter
    {
        /// <summary>
        /// 所属业务员Id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 开始日期字符串(只含年月)
        /// </summary>
        public string StartDateStr { get; set; }


        /// <summary>
        /// 结束日期字符串(只含年月)
        /// </summary>
        public string EndDateStr { get; set; }
    }
}
