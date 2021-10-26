//DPBMARK_FILE MiniProgram

using Senparc.CO2NET.Cache;
using Senparc.Weixin.MP.AdvancedAPIs.TemplateMessage;
using Senparc.Weixin.MP.Sample.CommonService.TemplateMessage;
using Senparc.Weixin.MP.Sample.CommonService.TemplateMessage.WxOpen;
using Senparc.Weixin.TenPay.V3;
using Senparc.Weixin.WxOpen.Containers;
using System;

namespace Senparc.Weixin.MP.Sample.CommonService
{
    public class TemplateMessageService
    {
        public void RunTemplatePlan(string wxOpenAppId,string openId, string waybillnum, string yzsj, string planTime, string customer, string remark)
        {
            var data = new WxOpenTemplateMessage_PlanNotice(waybillnum, yzsj, planTime, customer, remark, "hf/pages/index/index");
            var dats= Senparc.Weixin.WxOpen.AdvancedAPIs
                .Template.TemplateApi
                .SendTemplateMessage(
                    wxOpenAppId, openId, data.TemplateId, data, "waybill", "pages/index/index", "运单计划", "#fff00");

        }
        
        /// <summary>
        /// 运单计划通知
        /// </summary>
        /// <param name="wxAppId"></param>
        /// <param name="opendId"></param>
        /// <param name="waybillnum"></param>
        /// <param name="first"></param>
        /// <param name="cjsj"></param>
        /// <param name="remark"></param>
        /// <param name="wxOpenAppId"></param>
        /// <param name="pagepath"></param>
        public void RunWXTemplatePlan(string wxAppId,string opendId, string waybillnum,string first,string cjsj,string remark,string wxOpenAppId,string pagepath)
        {
            var data = new WeixinTemplate_PlanNotice(waybillnum, "", remark, first, cjsj);
            TempleteModel_MiniProgram miniProgram = new TempleteModel_MiniProgram();
            miniProgram.appid = wxOpenAppId;
            miniProgram.pagepath = pagepath;
            var dats = Senparc.Weixin.MP.AdvancedAPIs
                .TemplateApi
                .SendTemplateMessage(
                wxAppId, opendId, data.TemplateId, "", data, miniProgram);
            Console.WriteLine("错误" + dats.errmsg);
        }

        /// <summary>
        /// 提醒通知
        /// </summary>
        /// <param name="wxAppId"></param>
        /// <param name="opendId"></param>
        /// <param name="carnum"></param>
        /// <param name="first"></param>
        /// <param name="cjsj"></param>
        /// <param name="remark"></param>
        /// <param name="wxOpenAppId"></param>
        /// <param name="pagepath"></param>
        public void RunWXTemplateWarning(string wxAppId, string opendId, string carnum, string first, string cjsj, string remark, string wxOpenAppId, string pagepath, string v)
        {
            var data = new WeixinTemplate_TaskNotice(remark, "", carnum, first, cjsj);
            TempleteModel_MiniProgram miniProgram = new TempleteModel_MiniProgram();
            miniProgram.appid = wxOpenAppId;
            miniProgram.pagepath = pagepath;
            var dats = Senparc.Weixin.MP.AdvancedAPIs
                .TemplateApi
                .SendTemplateMessage(
                wxAppId, opendId, data.TemplateId, "", data, miniProgram);
            Console.WriteLine("错误" + dats.errmsg);
        }

        /// <summary>
        /// 审批结果通知
        /// </summary>
        /// <param name="wxAppId"></param>
        /// <param name="openId"></param>
        /// <param name="approvalResult"></param>
        /// <param name="url"></param>
        /// <param name="strremark"></param>
        /// <param name="strfirst"></param>
        /// <param name="approvalType"></param>
        /// <param name="wxOpenAppId"></param>
        /// <param name="pagepath"></param>
        public void RunWXTemplateApprovalResult(string wxAppId,string openId, string approvalResult, string url, string strremark, string strfirst, string approvalType, string wxOpenAppId, string pagepath)
        {
            var data = new WeixinTemplate_ApprovalResult(approvalResult, url, strremark, strfirst, approvalType);
            TempleteModel_MiniProgram miniProgram = new TempleteModel_MiniProgram();
            miniProgram.appid = wxOpenAppId;
            miniProgram.pagepath = pagepath;
            var dats = Senparc.Weixin.MP.AdvancedAPIs
                .TemplateApi
                .SendTemplateMessage(
                wxAppId, openId, data.TemplateId, "", data, miniProgram);
            Console.WriteLine("错误" + dats.errmsg);
        }
        /// <summary>
        /// 审批工作提醒
        /// </summary>
        /// <param name="wxAppId"></param>
        /// <param name="openId"></param>
        /// <param name="approvalResult"></param>
        /// <param name="url"></param>
        /// <param name="strremark"></param>
        /// <param name="strfirst"></param>
        /// <param name="approvalType"></param>
        /// <param name="wxOpenAppId"></param>
        /// <param name="pagepath"></param>
        public void RunWXTemplateApprovalNotice(string wxAppId, string openId, string approvalNumber, string userName, string approvalType, string url, string strremark, string strfirst, string cjsj, string wxOpenAppId, string pagepath)
        {
            var data = new WeixinTemplate_ApprovalNotice(approvalNumber,userName,approvalType,url,strremark,strfirst,cjsj);
            TempleteModel_MiniProgram miniProgram = new TempleteModel_MiniProgram();
            miniProgram.appid = wxOpenAppId;
            miniProgram.pagepath = pagepath;
            var dats = Senparc.Weixin.MP.AdvancedAPIs
                .TemplateApi
                .SendTemplateMessage(
                wxAppId, openId, data.TemplateId, "", data, miniProgram);
            Console.WriteLine("错误" + dats.errmsg);
        }

        public SessionBag RunTemplateTest(string wxOpenAppId, string sessionId, string formId)
        {

            var sessionBag = SessionContainer.GetSession(sessionId);
            var openId = sessionBag != null ? sessionBag.OpenId : "用户未正确登陆";

            string title = null;
            decimal price = 1;//单位：分，实际使用过程中，通过数据库获取订单并读取
            string productName = null;
            string orderNumber = null;

            if (formId.StartsWith("prepay_id="))
            {
                formId = formId.Replace("prepay_id=", "");
                title = "这是来自小程序支付的模板消息（仅测试接收，数据不一定真实）";

                var cacheStrategy = CacheStrategyFactory.GetObjectCacheStrategyInstance();
                var unifiedorderRequestData = cacheStrategy.Get<TenPayV3UnifiedorderRequestData>($"WxOpenUnifiedorderRequestData-{openId}");//获取订单请求信息缓存
                var unifedorderResult = cacheStrategy.Get<UnifiedorderResult>($"WxOpenUnifiedorderResultData-{openId}");//获取订单信息缓存

                if (unifedorderResult != null && formId == unifedorderResult.prepay_id)
                {
                    price = unifiedorderRequestData.TotalFee;
                    productName = unifiedorderRequestData.Body + "/缓存获取 prepay_id 成功";
                    orderNumber = unifiedorderRequestData.OutTradeNo;
                }
                else
                {
                    productName = "缓存获取 prepay_id 失败";
                    orderNumber = "1234567890";
                }
                productName += " | 注意：这条消息是从小程序发起的！仅作为UI上支付成功的演示！不能确定支付真实成功！ | prepay_id：" + unifedorderResult.prepay_id;
            }
            else
            {
                title = "在线购买（仅测试小程序接收模板消息，数据不一定真实）";
                productName = "商品名称-模板消息测试";
                orderNumber = "9876543210";
            }

            var data = new WxOpenTemplateMessage_PaySuccessNotice(title, DateTime.Now, productName, orderNumber, price,
                            "400-031-8816", "https://sdk.senparc.weixin.com");

            Senparc.Weixin.WxOpen.AdvancedAPIs
                .Template.TemplateApi
                .SendTemplateMessage(
                    wxOpenAppId, openId, data.TemplateId, data, formId, "pages/index/index", "图书", "#fff00");

            return sessionBag;

        }
    }
}