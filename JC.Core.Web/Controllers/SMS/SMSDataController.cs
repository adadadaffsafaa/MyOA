using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.SMS;
using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using System.ComponentModel;
using JC.Core.Models.Enum;
using Newtonsoft.Json;
using JC.CoreInterfaces;

namespace JC.Core.Web.SMS.Controllers
{
    /// <summary>
    /// SMSData
    /// </summary>
    [Authorize]
    [Description("测试控制器")]
    public class SMSDataController : Controller
    {
        private readonly ISMSDataService _smsdataService;
        private readonly IMapper _mapper;
        private readonly ITypeService _typeService;

        public SMSDataController(ISMSDataService smsdataSvc, IMapper mapper, ITypeService typeService)
        {
            _smsdataService = smsdataSvc;
            _mapper = mapper;
            _typeService = typeService;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("测试实体-首页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("测试实体-添加页面")]
        public async Task<IActionResult> Add()
        {
            var hotline = await _typeService.GetTypeFormCode("phone", "Hotline");
            SMSDataAddDto smsDataAddDto = new SMSDataAddDto();
            smsDataAddDto.hotline = hotline.TypeCode;
            return View(smsDataAddDto);
        }

        /// <summary>
        /// 发送短信
        /// </summary>
        /// <returns></returns>
        [Description("短模模块-发送短信")]
        public async Task<IActionResult> SendSMS(string carnum, string phone)
        {
            SMSDataAddDto smsdto = new SMSDataAddDto();
            var hotline = await _typeService.GetTypeFormCode("phone", "Hotline");
            var personPhone = await _typeService.GetTypeFormCode("personPhone", "Hotline"); //个人货车客服电话
            smsdto.hotline = hotline.TypeCode;
            smsdto.personPhone = personPhone.TypeCode;
            SMSDataAddDto smsDataAddDto = new SMSDataAddDto();
            if (!string.IsNullOrEmpty(carnum))
            {
                smsdto.carnum = carnum;
            }

            if (!string.IsNullOrEmpty(phone))
            {
                smsdto.Phone = phone;
            }
            return View(smsdto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("测试实体-编辑页面")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _smsdataService.FindAsync(id);
            var model = _mapper.Map<SMSDataDto, SMSDataUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("测试实体-添加操作")]
        public async Task<IActionResult> Add(SMSDataAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Creator = User.Identity.GetLoginUserName();
                List<SMSDataAddDto> smsDatas = new List<SMSDataAddDto>();

                //发送短信
                // 1. 解析前端提交的TemplateParam
                var paramDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(dto.TemplateParam);
                // 2. 获取所有表单字段（动态参数的键值对已包含在TemplateParam中）
                var form = await Request.ReadFormAsync();

                // 3. 动态更新参数值（示例）
                foreach (var key in paramDict.Keys.ToList())
                {
                    // 从表单中获取用户输入的值
                    var submittedValue = form[key].FirstOrDefault();

                    // 优先使用用户输入的值，若未输入则保留原始值
                    if (!string.IsNullOrWhiteSpace(submittedValue))
                    {
                        paramDict[key] = submittedValue;
                    }
                }

                // 4. 重新序列化更新后的参数
                dto.TemplateParam = JsonConvert.SerializeObject(paramDict);

                //5.发送短信
                var sendSms = await _smsdataService.SendSMSAsync(dto);

                // 反序列化JSON响应
                SmsApiResponse smsResponse = JsonConvert.DeserializeObject<SmsApiResponse>(sendSms);

                if (smsResponse.Body.Message.Equals("OK"))
                {
                    dto.Status = SMSStatus.发送成功;
                }
                else
                {
                    dto.Status = SMSStatus.发送失败;
                }

                // 解析模板参数
                var templateParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(dto.TemplateParam);

                // 动态替换短信内容
                string finalContent = ReplaceTemplatePlaceholders(dto.Content, templateParams);

                // 更新最终内容到DTO
                dto.Content = finalContent;


                dto.UpdateTime = DateTime.Now;
                dto.ErrorMsg = smsResponse.Body.Message;
                dto.BizId = smsResponse.Body.BizId;
                var result = await _smsdataService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }



        /// <summary>
        /// 发送短信
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("短模模块-发送短信")]
        public async Task<IActionResult> SendSMS(SMSDataAddDto dto)
        {
            var result = new JsonResultModel<SmsApiResponse>();
            if (ModelState.IsValid)
            {
                try
                {
                    dto.Creator = User.Identity.GetLoginUserName();
                    List<SMSDataAddDto> smsDatas = new List<SMSDataAddDto>();

                    //发送短信
                    // 1. 解析前端提交的TemplateParam
                    var paramDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(dto.TemplateParam);
                    // 2. 获取所有表单字段（动态参数的键值对已包含在TemplateParam中）
                    var form = await Request.ReadFormAsync();

                    // 3. 动态更新参数值（示例）
                    foreach (var key in paramDict.Keys.ToList())
                    {
                        // 从表单中获取用户输入的值
                        var submittedValue = form[key].FirstOrDefault();

                        // 优先使用用户输入的值，若未输入则保留原始值
                        if (!string.IsNullOrWhiteSpace(submittedValue))
                        {
                            paramDict[key] = submittedValue;
                        }
                    }

                    // 4. 重新序列化更新后的参数
                    dto.TemplateParam = JsonConvert.SerializeObject(paramDict);

                    //5.发送短信
                    var sendSms = await _smsdataService.SendSMSAsync(dto);

                    // 反序列化JSON响应
                    SmsApiResponse smsResponse = JsonConvert.DeserializeObject<SmsApiResponse>(sendSms);

                    if (smsResponse.Body.Message.Equals("OK"))
                    {
                        dto.Status = SMSStatus.发送成功;
                    }
                    else
                    {
                        dto.Status = SMSStatus.发送失败;
                    }

                    // 解析模板参数
                    var templateParams = JsonConvert.DeserializeObject<Dictionary<string, string>>(dto.TemplateParam);

                    // 动态替换短信内容
                    string finalContent = ReplaceTemplatePlaceholders(dto.Content, templateParams);

                    // 更新最终内容到DTO
                    dto.Content = finalContent;


                    dto.UpdateTime = DateTime.Now;
                    dto.ErrorMsg = smsResponse.Body.Message;
                    dto.BizId = smsResponse.Body.BizId;
                    var sendResult = await _smsdataService.AddAsync(dto);
                    result.data = smsResponse;
                    result.flag = smsResponse.Body.Message.Equals("OK");
                    return Json(result);
                }
                catch (Exception ex)
                {
                    result.flag = false;
                    result.data = new SmsApiResponse { Body = new ResponseBody { Message = ex.Message } };
                }
            }
            else
            {
                result.flag = false;
                result.data = new SmsApiResponse { Body = new ResponseBody { Message = "表单验证失败" } };
            }
            return Json(result);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("测试实体-编辑更新操作")]
        public async Task<IActionResult> Edit(SMSDataUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _smsdataService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [Description("测试实体-删除操作")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _smsdataService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(SMSDataFilters filters)
        {
            var result = await _smsdataService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 替换短信内容
        /// </summary>
        /// <param name="template"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        private string ReplaceTemplatePlaceholders(string template, Dictionary<string, string> parameters)
        {
            foreach (var param in parameters)
            {
                template = template.Replace($"${{{param.Key}}}", param.Value);
            }
            return template;
        }
    }


    // 定义响应模型类
    public class SmsApiResponse
    {
        [JsonProperty("body")]
        public ResponseBody Body { get; set; }

        [JsonProperty("headers")]
        public ResponseHeaders Headers { get; set; }

        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }
    }

    public class ResponseBody
    {
        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("RequestId")]
        public string RequestId { get; set; }

        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("BizId")]
        public string BizId { get; set; }
    }

    public class ResponseHeaders
    {
        // 根据实际需要定义headers字段
    }
}