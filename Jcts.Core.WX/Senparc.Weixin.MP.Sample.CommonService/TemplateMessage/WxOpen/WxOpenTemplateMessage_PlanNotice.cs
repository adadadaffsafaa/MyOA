using Senparc.Weixin.Entities.TemplateMessage;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.MP.Sample.CommonService.TemplateMessage.WxOpen
{
    public class WxOpenTemplateMessage_PlanNotice: TemplateMessageBase
    {

        public TemplateDataItem keyword1 { get; set; }
        public TemplateDataItem keyword2 { get; set; }
        public TemplateDataItem keyword3 { get; set; }
        public TemplateDataItem keyword4 { get; set; }
        public TemplateDataItem keyword5 { get; set; }

        public WxOpenTemplateMessage_PlanNotice(string waybillnum,string yzsj,string planTime,string customer,string remark,string url,
            //根据实际的“模板ID”进行修改
            string templateId = "0in71vbaCzhSWb51-QIkdXhRBIChYuvsnmtBeAT_QXA") 
            : base(templateId, url, "运单分配通知")
        {
            keyword1 = new TemplateDataItem(waybillnum);
            keyword2 = new TemplateDataItem(yzsj);
            keyword3 = new TemplateDataItem(planTime);
            keyword4 = new TemplateDataItem(customer);
            keyword5 = new TemplateDataItem(remark);
        }
    }
}
