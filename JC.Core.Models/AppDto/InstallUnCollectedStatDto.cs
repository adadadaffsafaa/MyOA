using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    /// <summary>
    /// 安装未回款统计结果
    /// </summary>
    public class InstallUnCollectedStatDto
    {
        public decimal? TotalAmount { get; set; } // 所有未回款总金额
        public int TotalCarCount { get; set; }   // 所有未回款车辆数

        public decimal? LastOneToThreeMonthsAmount { get; set; }
        public int LastOneToThreeMonthsCarCount { get; set; }

        public decimal? MoreThanThreeToHalfYearAmount { get; set; }
        public int MoreThanThreeToHalfYearCarCount { get; set; }

        public decimal? MoreThanHalfYearAmount { get; set; }
        public int MoreThanHalfYearCarCount { get; set; }
    }
}
