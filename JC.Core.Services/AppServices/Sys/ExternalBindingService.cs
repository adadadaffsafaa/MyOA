using AutoMapper;
using AutoMapper.QueryableExtensions;
using JC.Core.Data;
using JC.Core.Data.Entity.Sys;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Sys;
using JC.Core.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Sys
{
    /// <summary>
    /// 外部账号绑定服务（Keycloak 等）
    /// </summary>
    public class ExternalBindingService : IExternalBindingService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        public ExternalBindingService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ExtUserBindingDto> FindByProviderSubjectAsync(string provider, string subject)
        {
            if (string.IsNullOrWhiteSpace(provider) || string.IsNullOrWhiteSpace(subject))
                return null;

            return await _context.ExtUserBindings
                .AsNoTracking()
                .Where(x => x.Provider == provider && x.Subject == subject)
                .ProjectTo<ExtUserBindingDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<ExtUserBindingDto> FindByLocalUserIdAsync(string localUserId)
        {
            return await _context.ExtUserBindings
                .AsNoTracking()
                .Where(x => x.LocalUserId == localUserId)
                .ProjectTo<ExtUserBindingDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<ExtUserBindingDto> CreateAsync(string provider, string subject, string localUserId, string username, string email)
        {
            // 幂等：已存在直接返回
            var existed = await _context.ExtUserBindings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Provider == provider && x.Subject == subject);
            if (existed != null)
                return _mapper.Map<ExtUserBindingDto>(existed);

            var entity = new ExtUserBindingEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                Provider = provider,
                Subject = subject,
                LocalUserId = localUserId,
                Username = username,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                CreateDateTime = DateTime.UtcNow,
                IsDeleted=false
            };

            _context.ExtUserBindings.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<ExtUserBindingDto>(entity);
        }

        /// <summary>
        /// 更新最近登录时间（主键版）
        /// </summary>
        public async Task<bool> TouchLoginAsync(string id)
        {
            // 直接更新，避免将实体加载进内存
            var entity = await _context.ExtUserBindings.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return false;

            entity.LastLoginAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 更新最近登录时间（provider+subject 版）
        /// </summary>
        public async Task<bool> TouchLoginAsync(string provider, string subject)
        {
            var entity = await _context.ExtUserBindings
                .FirstOrDefaultAsync(x => x.Provider == provider && x.Subject == subject);

            if (entity == null) return false;

            entity.LastLoginAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UnbindAsync(string provider, string subject)
        {
            var entity = await _context.ExtUserBindings
                .FirstOrDefaultAsync(x => x.Provider == provider && x.Subject == subject);

            if (entity == null) return false;

            _context.ExtUserBindings.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
