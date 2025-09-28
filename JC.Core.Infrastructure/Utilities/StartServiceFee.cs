using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure.Utilities
{
    public class StartServiceFee
    {

        // 计算开始收款时间
        public static DateTime GetStartServiceFeeDate(DateTime installDate, string paymentMode)
        {
            int yearsToAdd = 1; // 默认1年

            switch (paymentMode)
            {
                case "月付":
                case "季度付":
                case "半年付":
                case "年付":
                    yearsToAdd = 1;
                    break;
                case "2年付":
                    yearsToAdd = 2;
                    break;
                case "3年付":
                    yearsToAdd = 3;
                    break;
                case "4年付":
                    yearsToAdd = 4;
                    break;
                case "5年付":
                    yearsToAdd = 5;
                    break;
            }

            return installDate.AddYears(yearsToAdd);
        }
    }
}
