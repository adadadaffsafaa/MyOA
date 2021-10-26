using Senparc.Weixin.Entities.TemplateMessage;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.MP.Sample.CommonService.TemplateMessage
{
    public class WeixinTemplate_ApprovalNotice: TemplateMessageBase
    {
        const string TEMPLATE_ID = "g_EocOYoHFmhWHq7KzN-oQEo0tfXKeehyC6HNq_2pZ8";//每个公众号都不同，需要根据实际情况修改
        public TemplateDataItem first { get; set; }
        public TemplateDataItem keyword1 { get; set; }
        public TemplateDataItem keyword2 { get; set; }
        public TemplateDataItem keyword3 { get; set; }
        public TemplateDataItem keyword4 { get; set; }

        public TemplateDataItem remark { get; set; }

        /// <summary>
        /// 流程待审批提醒	
        /// </summary>
        /// <param name="approvalNumber">编号</param>
        /// <param name="userName">发起人</param>
        /// <param name="approvalType">流程类别</param>
        /// <param name="url"></param>
        /// <param name="strremark">备注内容</param>
        /// <param name="strfirst">提示内容</param>
        /// <param name="cjsj">发起时间</param>
        public WeixinTemplate_ApprovalNotice(string approvalNumber,string userName,string approvalType, string url, string strremark, string strfirst, string cjsj)
            : base(TEMPLATE_ID, url, "司机任务通知")
        {
            first = new TemplateDataItem(strfirst);
            keyword1 = new TemplateDataItem(approvalNumber);
            keyword2 = new TemplateDataItem(userName);
            keyword3 = new TemplateDataItem(cjsj);
            keyword4 = new TemplateDataItem(approvalType);
            remark = new TemplateDataItem(strremark);
        }
    }
}
