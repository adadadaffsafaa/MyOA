using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Install
{
    /// <summary>
    /// 安装异常记录表Entity
    /// </summary>
    [Description("安装异常记录表")]
    public class InstallAbnormalRecordEntity : BaseEntity
    {
        /// <summary>
        /// CKSimInfo表id
        /// </summary>
        [Description("CKSimInfo表id")]
        public string CKSimInfoID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Description("异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常情况
        /// </summary>
        [Description("异常情况")]
        public string AbnormalSituation { get; set; }

        /// <summary>
        /// 下次预约时间
        /// </summary>
        [Description("下次预约时间")]
        public DateTime? NexTimeOfAppointment { get; set; }

        /// <summary>
        /// 技术建议(拍照)
        /// </summary>
        [Description("技术建议")]
        public string TechnicalProposal { get; set; }

        /// <summary>
        /// 定位地址
        /// </summary>
        [Description("定位地址")]
        public string GPSAddress { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        [Description("图片路径")]
        public string ImgUrl { get; set; }
    }
}
