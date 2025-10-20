using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    public class GpsRenewalProveStatDto
    {
        [Display(Name = "全部证明数量")]
        public int RenewalProveCount { get; set; }

        [Display(Name = "作废证明数量")]
        public int InvalidatedProveCount { get; set; }

        [Display(Name = "未回款证明数量")]
        public int WaitCount { get; set; }

        [Display(Name = "已入账未回款证明数量")]
        public int EntryWaitCount { get; set; }

        [Display(Name = "近一月未回款证明数量")]
        public int NearOneMonthWaitCount { get; set; }

        [Display(Name = "超一月未回款证明数量")]
        public int ExceedOneMonthWaitCount { get; set; }

        [Display(Name = "超三月未回款证明数量")]
        public int ExceedThreeMonthWaitCount { get; set; }

        [Display(Name = "已回款证明数量")]
        public int PaymentAlreadyCount { get; set; }

        [Display(Name = "货运待处理证明数量")]
        public int FreightWaitDisposeCount { get; set; }

        [Display(Name = "货运已处理证明数量")]
        public int FreightAlreadyDisposeCount { get; set; }
    }
}
