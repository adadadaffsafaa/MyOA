namespace JC.Core.Data.Entity.Api.Install
{
    public class CarInfoApiEntity
    {
        /// <summary>
        /// id
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        public string Costomerunit { get; set; }


        /// <summary>
        /// 业务负责人
        /// </summary>
        public string bussiness { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string carnum { get; set; }

        /// <summary>
        /// 第二车牌
        /// </summary>
        public string secondcarnum { get; set; }

        /// <summary>
		/// 旧车牌
		/// </summary>
        public string usedcar { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string selfnumbering { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string equipmentid { get; set; }

        /// <summary>
        /// sim卡号
        /// </summary>
        public string simnumber { get; set; }

        /// <summary>
		/// 车主认证电话
		/// </summary>
        public string ownerphone { get; set; }

        /// <summary>
		/// 车架号
		/// </summary>
        public string framenumber { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        public string ynplatformnamehy { get; set; }

        /// <summary>
		/// 车辆资料是否齐全
		/// </summary>
        public string carInfoiscomplete { get; set; }

        /// <summary>
		/// 货运资料是否备齐
		/// </summary>
        public string zlsfbq { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        public string xmperson { get; set; }

        /// <summary>
        /// 协调是否派单
        /// </summary>
        public string xtyndistributeleaflets { get; set; }

        /// <summary>
        /// 派单协调
        /// </summary>
        public string pdcoordinate { get; set; }

        /// <summary>
        /// 协调派单时间
        /// </summary>
        public string xtdistributeleafletstimestring { get; set; }

        /// <summary>
        /// 派单-安装区域
        /// </summary>
        public string installlevelregion { get; set; }

        /// <summary>
        /// 派单-安装级别
        /// </summary>
        public string installlevel { get; set; }

        /// <summary>
        /// 派单-安装时间
        /// </summary>
        public string installtimestring { get; set; }

        /// <summary>
        /// 安装人
        /// </summary>
        public string installerspeople { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        public string technicalservice { get; set; }

        /// <summary>
        /// 技术是否结单(已结单/未结单)
        /// </summary>
        public string jsyncomplete { get; set; }

        /// <summary>
        /// 技服的完成状态
        /// </summary>
        public string jfsfwcaz { get; set; }

        /// <summary>
        /// 技服完成日期
        /// </summary>
        public string jfcompletetimestring { get; set; }

        /// <summary>
        /// 协调是否审核
        /// </summary>
        public string xtynexamine { get; set; }

        /// <summary>
        /// 审核协调
        /// </summary>
        public string shcoordinate { get; set; }

        /// <summary>
        /// 审核完成日期
        /// </summary>
        public string shcompletetimestring { get; set; }

        /// <summary>
        /// sort
        /// </summary>
        public int sort { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public string createdatetimestring { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        public string enclosure { get; set; }
    }
}
