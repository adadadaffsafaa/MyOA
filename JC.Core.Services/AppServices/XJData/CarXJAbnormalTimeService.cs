using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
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

namespace JC.Core.Services.AppServices.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间
    /// </summary>
    public class CarXJAbnormalTimeService : ICarXJAbnormalTimeService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public CarXJAbnormalTimeService(MySQLContext context,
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
        public async Task<PagedResult<CarXJAbnormalTimeDto>> SearchAsync(CarXJAbnormalTimeFilters filters)
        {
            if (filters == null)
                return new PagedResult<CarXJAbnormalTimeDto>(1, 0);

            //查出admCar表数据
            var query = _context.CarXJAbnormalTime.Where(item => !item.IsDeleted);

            //SimID
            if (filters.Company.IsNotBlank())
            {
                query = query.Where(x => x.Company.Contains(filters.Company.Trim()));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
            .Select(x => new CarXJAbnormalTimeDto
            {
                //前台显示的数据
                Id = x.Id,
                CarXJAbnormalTime = x.CarXJAbnormalTime,
                Company = x.Company

            }).PagingAsync(filters.page, filters.rows);

        }


        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">车辆巡检设置异常时间模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CarXJAbnormalTimeAddDto dto)
        {
            var entity = _mapper.Map<CarXJAbnormalTimeAddDto, CarXJAbnormalTimeEntity>(dto);

            //初始化实体
            entity.Init();

            //DbSet:添加到实体
            _context.CarXJAbnormalTime.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CarXJAbnormalTimeDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<CarXJAbnormalTimeEntity, CarXJAbnormalTimeDto>(entity);

            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CarXJAbnormalTimeUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(u => u.Id == dto.Id);

            entity.CarXJAbnormalTime = dto.CarXJAbnormalTime;
            entity.Company = dto.Company;

            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }


    }
}
