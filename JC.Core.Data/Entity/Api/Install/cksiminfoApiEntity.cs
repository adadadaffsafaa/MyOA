using System;

namespace JC.Core.Data.Entity.Install
{
    public class CKSIMInfoApiEntity
    {
        /// <summary>
        /// id
        /// </summary>
        public int id { get; set; }

        /// <summary>
		/// 旧车牌
		/// </summary>
        public String usedcar { get; set; }

        /// <summary>
		/// 车牌
		/// </summary>
        public String carnum { get; set; }

        /// <summary>
		/// 车主认证电话
		/// </summary>
        public String ownerphone { get; set; }

        /// <summary>
		/// 车架号
		/// </summary>
        public String framenumber { get; set; }

        /// <summary>
		/// 设备ID
		/// </summary>
        public String equipmentid { get; set; }

        /// <summary>
		/// 车辆资料是否齐全
		/// </summary>
        public String carInfoiscomplete { get; set; }

        /// <summary>
		/// 货运资料是否备齐
		/// </summary>
        public String zlsfbq { get; set; }

        /// <summary>
        /// 主键ID
        /// </summary>
        public String entityid { get; set; }

        /// <summary>
        /// sort
        /// </summary>
        public int sort { get; set; }

        /// <summary>
        /// 派单-安装时间
        /// </summary>
        public DateTime? installtime { get; set; }
    }
}
