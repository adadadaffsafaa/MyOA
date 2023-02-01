using System;
using System.Collections;
using System.Text;

namespace JC.Core.Infrastructure.Utilities
{
    public class ASCIISort : IComparer
    {
        /// <summary>
        /// 创建新的ASCIISort实例
        /// </summary>
        /// <returns></returns>
        public static ASCIISort Create()
        {
            return new ASCIISort();
        }

        public int Compare(object x, object y)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(x.ToString());
            byte[] bytes2 = Encoding.ASCII.GetBytes(y.ToString());
            int num = bytes.Length;
            int num2 = bytes2.Length;
            int num3 = Math.Min(num, num2);
            for (int i = 0; i < num3; i++)
            {
                byte b = bytes[i];
                byte b2 = bytes2[i];
                if (b > b2)
                {
                    return 1;
                }

                if (b < b2)
                {
                    return -1;
                }
            }

            if (num == num2)
            {
                return 0;
            }

            if (num > num2)
            {
                return 1;
            }

            return -1;
        }
    }
}
