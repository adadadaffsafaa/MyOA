using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.AppDto
{
    public class AppInstallAccountDto
    {
        public string BasicInformationId { get; set; }
        public string PaymentMode { get; set; }
        public DateTime? InstallDate { get; set; }
        public string BelongingBusinessId { get; set; }
        public decimal? NotReceivedAmount { get; set; }
    }

}
