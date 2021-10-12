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
using JC.Core.Models.BasicData;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 车辆资料
    /// </summary>
    public class CarInfoService : ICarInfoService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public CarInfoService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CarInfoAddDto dto)
        {
            var entity = _mapper.Map<CarInfoAddDto, CarInfoEntity>(dto);
            entity.Init();
            var dbSet = _context.CarInfo;
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CarInfoUpdateDto dto)
        {
            var dbSet = _context.CarInfo;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.CarNum = dto.CarNum;
            entity.CarNumber = dto.CarNumber;
            entity.SimID = dto.SimID;
            entity.Remarks = dto.Remarks;
            entity.DriverTel = dto.DriverTel;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CarInfoDto> FindAsync(string id)
        {
            var dbSet = _context.CarInfo;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == id);
            var dto = _mapper.Map<CarInfoEntity, CarInfoDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.CarInfo;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var CostomerTypeEntity in entities)
            {
       //         CostomerTypeEntity.IsDeleted = true;
                dbSet.Remove(CostomerTypeEntity);
            }
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CarInfoDto>> SearchAsync(CarInfoFilters filters)
        {
            if (filters == null)
                return new PagedResult<CarInfoDto>();

            var dbSet = _context.CarInfo;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.CarNum.Contains(filters.keywords));

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(item => item.CarNum.Contains(filters.CarNum));
            }

            if (filters.MotorCadeName.IsNotBlank())
            {
                query = query.Where(item => item.MotorCadeInfo.MotorCadeName.Contains(filters.MotorCadeName));
            }

            if (filters.CostomerName.IsNotBlank())
            {
                query = query.Where(item => item.MotorCadeInfo.XJUser.CostomerName.Contains(filters.CostomerName));
            }

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new CarInfoDto
                {
                    Id = item.Id,
                    CarNum=item.CarNum,
                    CarNumber=item.CarNumber,
                    SimID=item.SimID,
                    TerminalID=item.TerminalID,
                    CostomerName = item.MotorCadeInfo.XJUser.CostomerName, 
                    MotorCadeInfoName=item.MotorCadeInfo.MotorCadeName,
                    MotorCadeTel=item.MotorCadeInfo.MotorCadeTel,
                    BossTel = item.MotorCadeInfo.XJUser.BossTel,
                    Business = item.MotorCadeInfo.XJUser.Business,
                    DriverTel=item.DriverTel,
                    Remarks = item.Remarks,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 校验车牌号
        /// </summary>
        /// <param name="carNum"></param>
        /// <returns></returns>
        public async Task<bool> ExistsCarNumAsync(string carNum)
        {
            var query = _context.CarInfo.Where(x => !x.IsDeleted && x.CarNum == carNum);
            return await query.AnyAsync();
        }
    }
}
