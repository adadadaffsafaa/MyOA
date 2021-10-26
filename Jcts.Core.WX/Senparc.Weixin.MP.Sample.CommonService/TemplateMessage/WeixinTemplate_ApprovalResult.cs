using Senparc.Weixin.Entities.TemplateMessage;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.MP.Sample.CommonService.TemplateMessage
{
    public class WeixinTemplate_ApprovalResult: TemplateMessageBase
    {
        const string TEMPLATE_ID = "NiNTv5l_p5mgmMoEekosI8CkpPEIpC6-PJE9QHTpS3Y";//每个公众号都不同，需要根据实际情况修改
        public TemplateDataItem first { get; set; }
        public TemplateDataItem keyword1 { get; set; }
        public TemplateDataItem keyword2 { get; set; }

        public TemplateDataItem remark { get; set; }

        /// <summary>
        /// 审批结果通知
        /// </summary>
        /// <param name="approvalResult">审批结果</param>
        /// <param name="url"></param>
        /// <param name="strremark">备注内容</param>
        /// <param name="strfirst">提示内容</param>
        /// <param name="approvalType">审批类型</param>
        public WeixinTemplate_ApprovalResult(string approvalResult, string url, string strremark, string strfirst, string approvalType)
            : base(TEMPLATE_ID, url, "司机任务通知")
        {
            first = new TemplateDataItem(strfirst);
            keyword1 = new TemplateDataItem(approvalResult);
            keyword2 = new TemplateDataItem(approvalType);
            remark = new TemplateDataItem(strremark);
        }
    }
}
