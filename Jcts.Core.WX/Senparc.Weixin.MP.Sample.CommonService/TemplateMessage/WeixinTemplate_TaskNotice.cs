using Senparc.Weixin.Entities.TemplateMessage;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Senparc.Weixin.MP.Sample.CommonService.TemplateMessage
{
    public class WeixinTemplate_TaskNotice : TemplateMessageBase
    {
        const string TEMPLATE_ID = "XnS-FaATDvRe-dBM8eYwsVPgxoF1hSnn0KAvgWSe2J8";//每个公众号都不同，需要根据实际情况修改
        public TemplateDataItem first { get; set; }
        public TemplateDataItem keyword1 { get; set; }
        public TemplateDataItem keyword2 { get; set; }

        public TemplateDataItem remark { get; set; }
        public WeixinTemplate_TaskNotice(string tasktype, string url, string carnum, string strfirst, string strremark)
            : base(TEMPLATE_ID, url, "工作提醒")
        {
            first = new TemplateDataItem(strfirst);
            keyword1 = new TemplateDataItem(carnum);
            keyword2 = new TemplateDataItem(tasktype);
            remark = new TemplateDataItem(strremark);
        }
    }
}
