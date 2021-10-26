using Senparc.Weixin.Entities.TemplateMessage;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.MP.Sample.CommonService.TemplateMessage
{
    public class WeixinTemplate_PlanNotice: TemplateMessageBase
    {
        const string TEMPLATE_ID = "WlFBjIxgCmruOchuXY-de4yTCGhZB7DIGXbfq3OTX80";//每个公众号都不同，需要根据实际情况修改
        public TemplateDataItem first { get; set; }
        public TemplateDataItem keyword1 { get; set; }
        public TemplateDataItem keyword2 { get; set; }

        public TemplateDataItem remark { get; set; }
        public WeixinTemplate_PlanNotice(string waybillnum, string url, string strremark, string strfirst,string cjsj)
            : base(TEMPLATE_ID, url, "司机任务通知")
        {
            first = new TemplateDataItem(strfirst);
            keyword1 = new TemplateDataItem(waybillnum);
            keyword2 = new TemplateDataItem(cjsj);
            remark = new TemplateDataItem(strremark);
        }
    }
}
