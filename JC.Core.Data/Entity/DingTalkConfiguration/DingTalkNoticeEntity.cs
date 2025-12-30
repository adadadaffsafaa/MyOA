using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉通知表实体
    /// </summary>
    [Description("钉钉通知表实体")]
    public class DingTalkNoticeEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Description("内容")]
        public string Content { get; set; }

        /// <summary>
        /// 通知人
        /// </summary>
        [Description("通知人")]
        public string NoticeName { get; set; }

        /// <summary>
        /// 通知人Id
        /// </summary>
        [Description("通知人Id")]
        public string NoticeUserId { get; set; }

        /// <summary>
        /// 通知人钉钉Id
        /// </summary>
        [Description("通知人钉钉Id")]
        public string NoticeDUserId { get; set; }

        /// <summary>
        /// 通知时间
        /// </summary>
        [Description("通知时间")]
        public DateTime? NoticeTime { get; set; }

        /// <summary>
        /// 关联表id
        /// </summary>
        [Description("关联表id")]
        public string AssociationId { get; set; }

        /// <summary>
        /// 类型（0-安装、1-维护、2-入账、3-转网、4-续费证明、5、变更、6、一站式、7、定时）
        /// </summary>
        [Description("类型（0-安装、1-维护、2-入账、3-转网、4-续费证明、5-变更、6-一站式、7-定时、8-新装未回款销账审批、9-续费证明销账审批）")]
        public int Type { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        [Description("发送状态")]
        public string SendStatus { get; set; }
    }
}
