using System;

namespace JC.Core.Infrastructure.Utilities
{
    public class DateTimeHelper
    {
        /// <summary>
        /// Unix起始时间
        /// </summary>
        public static readonly DateTimeOffset BaseTime = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

        /// <summary>
        /// 获取Unix时间戳
        /// </summary>
        /// <param name="dateTime">dateTime</param>
        /// <returns></returns>
        public static long GetUnixDateTime(DateTimeOffset dateTime)
        {
            return (long)(dateTime - BaseTime).TotalSeconds;
        }

        /// <summary>
        /// 获取Unix时间戳
        /// </summary>
        /// <param name="dateTime">dateTime</param>
        /// <returns></returns>
        public static long GetUnixDateTime(DateTime dateTime)
        {
            return (long)(dateTime.ToUniversalTime() - BaseTime).TotalSeconds;
        }
    }
}
