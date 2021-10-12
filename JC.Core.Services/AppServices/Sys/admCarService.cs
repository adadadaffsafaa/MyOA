using AutoMapper;
using JC.Core.Data.Entity.Sys;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters.Sys;
using JC.Core.Models.Sys;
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

namespace JC.Core.Services.AppServices.Sys
{
    /// <summary>
    /// 
    /// </summary>
    public class admCarService : IadmCarService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public admCarService(MySQLContext context,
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
        public async Task<PagedResult<admCarDto>> SearchAsync(admCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<admCarDto>(1, 0);

            //查出admCar表数据
            var query = _context.admCar.Where(item => !item.IsDeleted);

            //SimID
            if (filters.SimID.IsNotBlank())
            {
                query = query.Where(x => x.SimID.Contains(filters.SimID.Trim()));
            }

            //微信昵称
            if (filters.WXName.IsNotBlank())
            {
                query = query.Where(x => x.WXName.Contains(filters.WXName.Trim()));
            }

            //车队
            if (filters.MotorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.MotorCadeName.Trim()));
            }

            //车牌号
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum.Trim()));
            }

            if (filters.UserName.IsNotBlank())
            {
                query = query.Where(x => x.UserName.Contains(filters.UserName.Trim()));
            }

            //审核状态
            if (filters.AuditStatus.IsNotBlank())
            {
                query = query.Where(x => x.AuditStatus.Contains(filters.AuditStatus.Trim()));
            }

            if (filters.OpenID.IsNotBlank())
            {
                query = query.Where(x => x.OpenID.Contains(filters.OpenID));
            }


            return await query.OrderByDescending(x => x.CreateDateTime)
            .Select(x => new admCarDto
            {
                //前台显示的数据
                Id = x.Id,
                SimID = x.SimID,
                WXName = x.WXName,
                MotorCadeName = x.MotorCadeName,
                CarNum = x.CarNum,
                OpenID = x.OpenID,
                AuditStatus = x.AuditStatus,
                Mobile=x.Mobile,
                UserName=x.UserName,
                CreateDateTime = x.CreateDateTime

            }).PagingAsync(filters.page, filters.rows);

        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">车辆巡检设置异常时间模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(admCarAddDto dto)
        {
            var entity = _mapper.Map<admCarAddDto, admCarEntity>(dto);

            //初始化实体
            entity.Init();

            //DbSet:添加到实体
            _context.admCar.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<admCarDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.admCar.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<admCarEntity, admCarDto>(entity);

            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(admCarUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.admCar.FirstOrDefaultAsync(u => u.Id == dto.Id);

            entity.SimID = dto.SimID;
            entity.WXName = dto.WXName;
            entity.OpenID = dto.OpenID;
            entity.MotorCadeName = dto.MotorCadeName;
            entity.CarNum = dto.CarNum;
            entity.AuditStatus = dto.AuditStatus;
            entity.LRTime = dto.LRTime;


            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据id更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync_UpdateId(string id)
        {
            //根据id查出相应的数据
            var entity = await _context.admCar.FirstOrDefaultAsync(u => u.Id == id);

            
            entity.AuditStatus = "已审核";
            
            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }

        /// 根据id删除：车辆审核
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.admCar.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索：获取微信昵称
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<admCarDto>> SearchAsync_WXName(admCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<admCarDto>();

            var dbSet = _context.admCar;
            var query = dbSet.Where(item => !item.IsDeleted);
            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.WXName.Contains(filters.keywords));

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new admCarDto
                {
                    Id = item.Id,
                    SimID = item.SimID,
                    WXName = item.WXName,
                    MotorCadeName = item.MotorCadeName,
                    CarNum = item.CarNum,
                    AuditStatus = item.AuditStatus,
                    LRTime = item.LRTime
                }).PagingAsync(filters.page, filters.rows);
        }

    }
}
