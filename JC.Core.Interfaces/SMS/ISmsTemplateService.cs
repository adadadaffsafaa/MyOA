using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.SMS
{
    public interface ISmsTemplateService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(SmsTemplateAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(SmsTemplateUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<SmsTemplateDto> FindAsync(string id);

        /// <summary>
        /// 根据场景获取模板
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        Task<SmsTemplateDto> FindBySceneAsync(int scene);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<SmsTemplateDto>> SearchAsync(SmsTemplateFilters filters);

        /// <summary>
        /// 检测场景模板是否存在
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        Task<bool> ExistsSceneAsync(int scene);

        /// <summary>
        /// 查询短信模板
        /// </summary>
        /// <param name="templateCode">模板代码</param>
        /// <returns></returns>
        Task<string> QuerySmsTemplateAsync(string templateCode);
    }
}