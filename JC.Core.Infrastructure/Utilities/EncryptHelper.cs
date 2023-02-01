using System;
using System.Security.Cryptography;
using System.Text;

namespace JC.Core.Infrastructure.Utilities
{
    public class EncryptHelper
    {
        /// <summary>
        /// 采用SHA-1算法加密字符串（小写）
        /// </summary>
        /// <param name="encypStr">需要加密的字符串</param>
        /// <returns></returns>
        public static string GetSha1(string encypStr)
        {
            byte[] array = SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(encypStr));
            StringBuilder stringBuilder = new();
            byte[] array2 = array;
            foreach (byte b in array2)
            {
                stringBuilder.AppendFormat("{0:x2}", b);
            }

            return GetSha1(encypStr, toUpper: false);
        }

        /// <summary>
        /// 采用SHA-1算法加密字符串（默认大写）
        /// </summary>
        /// <param name="encypStr">需要加密的字符串</param>
        /// <param name="toUpper">是否返回大写结果，true：大写，false：小写</param>
        /// <param name="encoding">编码</param>
        /// <returns></returns>
        public static string GetSha1(string encypStr, bool toUpper = true, Encoding encoding = null)
        {
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }

            byte[] array = SHA1.Create().ComputeHash(encoding.GetBytes(encypStr));
            StringBuilder stringBuilder = new StringBuilder();
            byte[] array2 = array;
            foreach (byte b in array2)
            {
                stringBuilder.AppendFormat("{0:x2}", b);
            }

            if (!toUpper)
            {
                return stringBuilder.ToString();
            }

            return stringBuilder.ToString().ToUpper();
        }

        /// <summary>
        /// 获取大写的MD5签名结果
        /// </summary>
        /// <param name="encypStr">需要加密的字符串</param>
        /// <param name="charset">编码</param>
        /// <returns></returns>
        public static string GetMD5(string encypStr, string charset = "utf-8")
        {
            charset = (charset ?? "utf-8");
            try
            {
                return GetMD5(encypStr, Encoding.GetEncoding(charset));
            }
            catch
            {
                return GetMD5("utf-8", Encoding.GetEncoding(charset));
            }
        }

        /// <summary>
        /// 获取大写的MD5签名结果
        /// </summary>
        /// <param name="encypStr">需要加密的字符串</param>
        /// <param name="encoding">编码</param>
        /// <returns></returns>
        public static string GetMD5(string encypStr, Encoding encoding)
        {
            MD5 mD = MD5.Create();
            byte[] bytes;
            try
            {
                bytes = encoding.GetBytes(encypStr);
            }
            catch
            {
                bytes = Encoding.GetEncoding("utf-8").GetBytes(encypStr);
            }

            return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToUpper();
        }
    }
}
