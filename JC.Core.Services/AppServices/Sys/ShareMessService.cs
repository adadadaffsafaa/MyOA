using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using JC.Core.Data.Entity.Sys;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 技术心得
    /// </summary>
    public class ShareMessService : IShareMessService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public ShareMessService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ShareMessDto>> SearchAsync(ShareMessFilters filters)
        {
            if (filters == null)
                return new PagedResult<ShareMessDto>();

            var dbSet = _context.ShareMess;
            var query = dbSet.Where(item => !item.IsDeleted);

            //    if (filters.keywords.IsNotBlank())
            //         query = query.Where(item => item.AreaName.Contains(filters.keywords));
            if (filters.TroubleMess.IsNotBlank())
            {
                query = query.Where(item => item.troubleMess.Contains(filters.TroubleMess));
            }

            if (filters.ShareMan.IsNotBlank())
            {
                query = query.Where(item => item.shareMan.Contains(filters.ShareMan));
            }
            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new ShareMessDto
                {
                    Id = item.Id,
                    TroubleMess = item.troubleMess,
                    ShareMess = item.shareMess,
                    ShareMan = item.shareMan,
                    ShareDate = item.shareDate

                }).PagingAsync(filters.page, filters.rows);
        }

        //查看功能：根据ID查出相应数据
        public async Task<ShareMessDto> SearchAsyncShareMess(string id)
        {
            var entity = await _context.ShareMess.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ShareMessEntity, ShareMessDto>(entity);

            var type_User = await _context.Users.FirstOrDefaultAsync(m => m.Id == dto.ShareMan);//分享人
            if (type_User != null) { dto.ShareMan = type_User.RealName; }

            return dto;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">技术心得模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(ShareMessAddDto dto)
        {
            var entity = _mapper.Map<ShareMessAddDto, ShareMessEntity>(dto);
            var type_User = await _context.Users.FirstOrDefaultAsync(m => m.Id == dto.ShareMan);//分享人
            if (type_User != null) { entity.shareMan = type_User.RealName; }

            entity.UserId = dto.ShareMan;
            //初始化实体
            entity.Init();

            //DbSet:添加到实体
            _context.ShareMess.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<ShareMessDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.ShareMess.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ShareMessEntity, ShareMessDto>(entity);
            if (dto != null)
            {
                //dto.starttimestring = dto.starttime.ToString("yyyy-MM-dd");
                //dto.endingtimestring = dto.endingtime.ToString("yyyy-MM-dd");
            }
            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ShareMessUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.ShareMess.FirstOrDefaultAsync(u => u.Id == dto.Id);

            var type_User = await _context.Users.FirstOrDefaultAsync(m => m.Id == dto.ShareMan);//分享人
            if (type_User != null) { entity.shareMan = type_User.RealName; }
            entity.troubleMess = dto.TroubleMess;
            entity.shareMess = dto.ShareMess;
            entity.shareDate = dto.ShareDate;

            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.ShareMess;
            var entities = dbSet.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
