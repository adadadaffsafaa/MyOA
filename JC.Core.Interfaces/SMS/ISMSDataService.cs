using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.SMS
{
    public interface ISMSDataService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(SMSDataAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(SMSDataUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<SMSDataDto> FindAsync(string id);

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
        Task<PagedResult<SMSDataDto>> SearchAsync(SMSDataFilters filters);

        /// <summary>
        /// 发送短信
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> SendSMSAsync(SMSDataAddDto smsDto);

        /// <summary>
        /// 系统自动发送短信
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> AutomaticSendSMSAsync(SMSDataAddDto smsDto);
    }
}