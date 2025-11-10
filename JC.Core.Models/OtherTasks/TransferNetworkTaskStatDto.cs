

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.OtherTasks
{
    public class TransferNetworkTaskStatDto
    {
        [Display(Name = "总任务数")]
        public int TotalTaskCount { get; set; } 

        [Display(Name = "退回任务数")]
        public int ExitTaskCount { get; set; }

        [Display(Name = "待提交（平台）")]
        public int WaitSubmitPlatformCount { get; set; }

        [Display(Name = "已提交（平台）")]
        public int AlreadySubmitPlatformCount { get; set; }

        [Display(Name = "待补充")]
        public int WaitSupplementCount { get; set; }

        [Display(Name = "已补充，待处理")]
        public int AlreadySupplementCount { get; set; }

        [Display(Name = "已完成")]
        public int AlreadyFinishCount { get; set; }
    }
}
