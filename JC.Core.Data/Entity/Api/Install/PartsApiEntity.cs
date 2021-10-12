using System;

namespace JC.Core.Data.Entity.Install
{
    public class PartsApiEntity
    {
        /// <summary>
		/// 配件类型
		/// </summary>
        public String partstype { get; set; }

        /// <summary>
        /// id
        /// </summary>
        public int id { get; set; }

        /// <summary>
		/// 配件名称
		/// </summary>
        public String partsname { get; set; }

        /// <summary>
		/// 配件数量
		/// </summary>
        public String partsnum { get; set; }

        /// <summary>
        /// sort
        /// </summary>
        public int sort { get; set; }
    }
}