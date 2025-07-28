using AutoMapper;
using JC.Core.Data.Entity.SMS;
using JC.Core.Interfaces.SMS;
using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Ocsp;
using NPOI.XWPF.UserModel;
using JC.Core.Models.Enum;
using Nest;
using JC.CoreInterfaces;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http.Headers;

namespace JC.Core.Services.AppServices.SMS
{
    public class SMSDataService:ISMSDataService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISmsTemplateService _smsTemplateService;
        private readonly ITypeService _typeService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public SMSDataService(MySQLContext context, IMapper mapper, ISmsTemplateService smsTemplateService,ITypeService typeService)
        {
            _mapper = mapper;
            _context = context;
            _smsTemplateService = smsTemplateService;
            _typeService = typeService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="SMSData"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(SMSDataAddDto smsdata)
        {
            var entity = _mapper.Map<SMSDataAddDto, SMSDataEntity>(smsdata);
            entity.Init();
            _context.SMSData.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(SMSDataUpdateDto dto)
        {
            var entity = _context.SMSData.FirstOrDefault(u => u.Id == dto.Id);
            			entity.Content=dto.Content;
			entity.Phone=dto.Phone;
			entity.CreateDateTime=dto.CreateDateTime;
			entity.Creator=dto.Creator;
			entity.Updater=dto.Updater;
			entity.UpdateTime=dto.UpdateTime;
			entity.IsDeleted=dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<SMSDataDto> FindAsync(string id)
        {
            var entity = await _context.SMSData.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<SMSDataEntity, SMSDataDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.SMSData.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<SMSDataDto>> SearchAsync(SMSDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<SMSDataDto>(1, 0);

            var query = _context.SMSData.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new SMSDataDto
                {
                    					Id=x.Id,
					Content=x.Content,
					Phone=x.Phone,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted,
                    ErrorMsg=x.ErrorMsg,
                    Scenes = (SMSScene)x.Scene,
                    Status = (SMSStatus) x.Status


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new SMSDataDto
                    {
                        					Id=x.Id,
					Content=x.Content,
					Phone=x.Phone,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted,
                        ErrorMsg = x.ErrorMsg,
                        Scenes = (SMSScene)x.Scene,
                        Status = (SMSStatus)x.Status


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new SMSDataDto
                    {
                        					Id=x.Id,
					Content=x.Content,
					Phone=x.Phone,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted,
                        ErrorMsg = x.ErrorMsg,
                        Scenes = (SMSScene)x.Scene,
                        Status = (SMSStatus)x.Status


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


        /// <summary>
        /// 发送短信
        /// </summary>
        /// <param name="smsDto"></param>
        /// <returns></returns>
        public async Task<string> SendSMSAsync(SMSDataAddDto smsDto)
        {
            var accessKeyId = await _typeService.GetTypeFormCode("AccessKeyId", "ALISMS");

            var accessKeySecret = await _typeService.GetTypeFormCode("AccessKeySecret", "ALISMS");

            AlibabaCloud.OpenApiClient.Models.Config config = new AlibabaCloud.OpenApiClient.Models.Config
            {
                AccessKeyId = accessKeyId.TypeCode,
                AccessKeySecret = accessKeySecret.TypeCode
            };
            config.Endpoint = "dysmsapi.aliyuncs.com";
            AlibabaCloud.OpenApiClient.Client client = new AlibabaCloud.OpenApiClient.Client(config);

            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                // 接口名称
                Action = "SendSms",
                // 接口版本
                Version = "2017-05-25",
                // 接口协议
                Protocol = "HTTPS",
                // 接口 HTTP 方法
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                // 接口 PATH
                Pathname = "/",
                // 接口请求体内容格式
                ReqBodyType = "json",
                // 接口响应体内容格式
                BodyType = "json",
            };

            // query params
            Dictionary<string, object> queries = new Dictionary<string, object>() { };
            queries["PhoneNumbers"] = smsDto.Phone;
            queries["SignName"] = smsDto.Sign;
            queries["TemplateCode"] = smsDto.TemplateCode;
            queries["TemplateParam"] = smsDto.TemplateParam;

            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest request = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(queries),
            };

            object resp = client.CallApi(params_, request, runtime);
            return AlibabaCloud.TeaUtil.Common.ToJSONString(resp);
        }

        /// <summary>
        /// 系统自动发送短信
        /// </summary>
        /// <param name="smsDto"></param>
        /// <returns></returns>
        public async Task<string> AutomaticSendSMSAsync(SMSDataAddDto smsDto)
        {
            var accessKeyId = await _typeService.GetTypeFormCode("AccessKeyId", "ALISMS");

            var accessKeySecret = await _typeService.GetTypeFormCode("AccessKeySecret", "ALISMS");

            AlibabaCloud.OpenApiClient.Models.Config config = new AlibabaCloud.OpenApiClient.Models.Config
            {
                AccessKeyId = accessKeyId.TypeCode,
                AccessKeySecret = accessKeySecret.TypeCode
            };
            config.Endpoint = "dysmsapi.aliyuncs.com";
            AlibabaCloud.OpenApiClient.Client client = new AlibabaCloud.OpenApiClient.Client(config);

            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                // 接口名称
                Action = "SendSms",
                // 接口版本
                Version = "2017-05-25",
                // 接口协议
                Protocol = "HTTPS",
                // 接口 HTTP 方法
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                // 接口 PATH
                Pathname = "/",
                // 接口请求体内容格式
                ReqBodyType = "json",
                // 接口响应体内容格式
                BodyType = "json",
            };

            // query params
            Dictionary<string, object> queries = new Dictionary<string, object>() { };
            queries["PhoneNumbers"] = smsDto.Phone;
            queries["SignName"] = smsDto.Sign;
            queries["TemplateCode"] = smsDto.TemplateCode;
            queries["TemplateParam"] = smsDto.TemplateParamJson;

            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest request = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(queries),
            };

            object resp = client.CallApi(params_, request, runtime);
            var sendSms = AlibabaCloud.TeaUtil.Common.ToJSONString(resp);

            // 反序列化JSON响应
            SmsApiResponseDto smsResponse = JsonConvert.DeserializeObject<SmsApiResponseDto>(sendSms);
            SMSDataAddDto sMSDataAddDto = new();
            sMSDataAddDto.Creator = smsDto.Creator;
            sMSDataAddDto.Content = smsDto.Content;
            sMSDataAddDto.Phone = smsDto.Phone;
            if (smsResponse.Body.Message.Equals("OK"))
            {
                sMSDataAddDto.Status = SMSStatus.发送成功;
            }
            else
            {
                sMSDataAddDto.Status = SMSStatus.发送失败;
            }

            sMSDataAddDto.UpdateTime = DateTime.Now;
            sMSDataAddDto.ErrorMsg = smsResponse.Body.Message;
            sMSDataAddDto.BizId = smsResponse.Body.BizId;

            var entity = _mapper.Map<SMSDataAddDto, SMSDataEntity>(sMSDataAddDto);
            entity.Init();
            _context.SMSData.Add(entity);

            return sendSms;
        }

        // 定义响应模型类
        public class SmsApiResponseDto
        {
            [JsonProperty("body")]
            public ResponseBodyDto Body { get; set; }

            [JsonProperty("headers")]
            public ResponseHeadersDto Headers { get; set; }

            [JsonProperty("statusCode")]
            public int StatusCode { get; set; }
        }

        public class ResponseBodyDto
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

        public class ResponseHeadersDto
        {
            // 根据实际需要定义headers字段
        }
    }
}