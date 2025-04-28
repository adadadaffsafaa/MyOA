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
using JC.Core.Models.Enum;
using AlibabaCloud.OpenApiClient.Models;
using JC.Core.Models.Sys;
using Tea;
using Tea.Utils;

namespace JC.Core.Services.AppServices.SMS
{
    public class SmsTemplateService:ISmsTemplateService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public SmsTemplateService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="SmsTemplate"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(SmsTemplateAddDto smstemplate)
        {
            var entity = _mapper.Map<SmsTemplateAddDto, SmsTemplateEntity>(smstemplate);
            entity.Init();
            _context.SmsTemplate.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(SmsTemplateUpdateDto dto)
        {
            var entity = _context.SmsTemplate.FirstOrDefault(u => u.Id == dto.Id);
            			entity.Sign=dto.Sign;
			entity.Content=dto.Content;
            entity.TemplateCode=dto.TemplateCode;
            entity.TemplateParam=dto.TemplateParam;
            entity.UpdateTime = DateTime.Now;
			entity.IsDeleted=dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<SmsTemplateDto> FindAsync(string id)
        {
            var entity = await _context.SmsTemplate.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<SmsTemplateEntity, SmsTemplateDto>(entity);
            return dto;
        }

        /// <summary>
        /// 根据场景获取模板
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        public async Task<SmsTemplateDto> FindBySceneAsync(int scene)
        {
            var entity = await _context.SmsTemplate.FirstOrDefaultAsync(u => u.Scene == scene);
            var dto = _mapper.Map<SmsTemplateEntity, SmsTemplateDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.SmsTemplate.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<SmsTemplateDto>> SearchAsync(SmsTemplateFilters filters)
        {
            if (filters == null)
                return new PagedResult<SmsTemplateDto>(1, 0);

            var query = _context.SmsTemplate.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Content.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new SmsTemplateDto
                {
                    					Id=x.Id,
					Sign=x.Sign,
					Content=x.Content,
					Scene=(SMSScene)x.Scene,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted,
                    TemplateCode=x.TemplateCode,
                    TemplateParam=x.TemplateParam,

                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new SmsTemplateDto
                    {
                        					Id=x.Id,
					    Sign=x.Sign,
					    Content=x.Content,
					    Scene=(SMSScene)x.Scene,
					    CreateDateTime=x.CreateDateTime,
					    Creator=x.Creator,
					    Updater=x.Updater,
					    UpdateTime=x.UpdateTime,
					    IsDeleted=x.IsDeleted,
                        TemplateCode = x.TemplateCode,
                        TemplateParam = x.TemplateParam,

                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new SmsTemplateDto
                    {
                        					Id=x.Id,
					Sign=x.Sign,
					Content=x.Content,
					Scene=(SMSScene)x.Scene,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }

        /// <summary>
        /// 检测场景模板是否存在
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        public async Task<bool> ExistsSceneAsync(int scene)
        {
            var query = _context.SmsTemplate.Where(u => !u.IsDeleted && u.Scene == scene);
            return await query.AnyAsync();
        }


        /// <summary>
        /// 查询短信模板
        /// </summary>
        /// <param name="templateCode">模板代码</param>
        /// <returns></returns>
        public async Task<string> QuerySmsTemplateAsync(string templateCode)
        {

            var accessKeyId = (await _context.Type
                .Where(t => t.TypeGroup.TypeGroupCode == "ALISMS" && t.TypeName == "AccessKeyId")
                .Select(t => t.TypeCode)
                .FirstOrDefaultAsync())?.Trim();

            var accessKeySecret = (await _context.Type
                .Where(t => t.TypeGroup.TypeGroupCode == "ALISMS" && t.TypeName == "AccessKeySecret")
                .Select(t => t.TypeCode)
                .FirstOrDefaultAsync())?.Trim();

            if (string.IsNullOrEmpty(accessKeyId) || string.IsNullOrEmpty(accessKeySecret))
            {
                throw new Exception("未配置有效的阿里云短信AccessKey");
            }

            // 2. 配置客户端
            var config = new AlibabaCloud.OpenApiClient.Models.Config
            {
                AccessKeyId = accessKeyId,
                AccessKeySecret = accessKeySecret,
                Endpoint = "dysmsapi.aliyuncs.com",
                Protocol = "HTTPS"
            };

            var client = new AlibabaCloud.OpenApiClient.Client(config);

            // 3. 构造API参数
            var params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSmsTemplate",
                Version = "2017-05-25",
                Protocol = "HTTPS",
                Method = "POST",
                AuthType = "AK",
                Style = "RPC",
                Pathname = "/",
                ReqBodyType = "json",
                BodyType = "json"
            };

            var queries = new Dictionary<string, object> { { "TemplateCode", templateCode } };
            var runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            var request = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Query = AlibabaCloud.OpenApiUtil.Client.Query(queries) // 关键！确保参数编码
            };

            // 4. 调用API
            try
            {
                var resp = client.CallApi(params_, request, runtime);
                return AlibabaCloud.TeaUtil.Common.ToJSONString(resp);
            }
            catch (TeaException ex)
            {
                // 输出详细错误信息
                Console.WriteLine($"TeaException: Code={ex.Code}, Message={ex.Message}");
                //Console.WriteLine($"RequestId={ex.Data?.TryGetValue("requestid")}");
                throw;
            }
        }
    }
}
