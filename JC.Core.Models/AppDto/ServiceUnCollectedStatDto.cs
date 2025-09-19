using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    /// <summary>
    /// 服务到期未回款统计结果
    /// </summary>
    public class ServiceUnCollectedStatDto
    {
        public decimal? TotalAmount { get; set; } 
        public int TotalCostomerUnitCount { get; set; } 

        public decimal? ThisMonthAmount { get; set; }
        public int ThisMonthCostomerUnitCount { get; set; }

        public decimal? MoreThanThreeToHalfYearAmount { get; set; }
        public int MoreThanThreeToHalfYearCostomerUnitCount { get; set; }

        public decimal? MoreThanHalfYearAmount { get; set; }
        public int MoreThanHalfYearCostomerUnitCount { get; set; }
    }
}
