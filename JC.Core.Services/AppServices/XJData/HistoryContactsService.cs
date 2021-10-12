using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using Microsoft.AspNetCore.Hosting;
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
    /// 联系人历史-接口实现
    /// </summary>
    public class HistoryContactsService : IHistoryContactsService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private static IHostingEnvironment _environment;

        public HistoryContactsService(MySQLContext context,
          IMapper mapper, IHostingEnvironment iEnvironment)
        {
            _mapper = mapper;
            _context = context;
            _environment = iEnvironment;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<HistoryContactsDto>> SearchAsync(string id, string simID, string Type, HistoryContactsFilters filters,string CarNum)
        {
            if (filters == null)
                return new PagedResult<HistoryContactsDto>(1, 0);
            var query = _context.HistoryContacts.Where(item => !item.IsDeleted);
            //查出AnnualPlan表数据
            if (Type == "车队")
            {
                query = query.Where(x => x.MOtorCadeInfoID == id && x.IdentificationType == Type);
            }
            if (Type == "老板")
            {
                //根据车队查出巡检用户
                var query_MotorCadeInfo = _context.MotorCadeInfo.Where(item => !item.IsDeleted && item.Id == id);
                var query_XJUser = _context.XJUser.Where(item => !item.IsDeleted && item.Id == query_MotorCadeInfo.FirstOrDefault().XJUserId);
                query = query.Where(x => x.XJUserID == query_XJUser.FirstOrDefault().Id && x.IdentificationType == Type);
            }
            if (Type == "司机")
            {
                var query_CarInfo = _context.CarInfo.Where(item => !item.IsDeleted && item.CarNum == CarNum);
                query = query.Where(x => x.MOtorCadeInfoID == id && x.IdentificationType == Type && x.CarInfoID == query_CarInfo.FirstOrDefault().Id);
            }



            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new HistoryContactsDto
                {
                    //前台显示的数据
                    Id = x.Id,
                    Name = x.Name,
                    Tel = x.Tel,
                    NowTimeString = (x.NowTime != null)?Convert.ToDateTime(x.NowTime).ToString("yyyy-MM-dd"):"",
                    ReasonChange = x.ReasonChange,
                    AlteredPerson = x.AlteredPerson

                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => HttpUitls.GetPropertyValue(x, filters.sidx))
                    .Select(x => new HistoryContactsDto
                    {
                        //前台显示的数据
                        Id = x.Id,
                        Name = x.Name,
                        Tel = x.Tel,
                        NowTimeString = (x.NowTime != null) ? Convert.ToDateTime(x.NowTime).ToString("yyyy-MM-dd") : "",
                        ReasonChange = x.ReasonChange,
                        AlteredPerson = x.AlteredPerson

                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => HttpUitls.GetPropertyValue(x, filters.sidx))
                    .Select(x => new HistoryContactsDto
                    {
                        //前台显示的数据
                        Id = x.Id,
                        Name = x.Name,
                        Tel = x.Tel,
                        NowTimeString = (x.NowTime != null) ? Convert.ToDateTime(x.NowTime).ToString("yyyy-MM-dd") : "",
                        ReasonChange = x.ReasonChange,
                        AlteredPerson = x.AlteredPerson

                    }).PagingAsync(filters.page, filters.rows);
                }
            }
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">添加历史联系人模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(HistoryContactsAddDto dto)
        {
            var entity = _mapper.Map<HistoryContactsAddDto, HistoryContactsEntity>(dto);

            //初始化实体
            entity.Init();

            //DbSet:添加到实体
            _context.HistoryContacts.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<HistoryContactsDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.HistoryContacts.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<HistoryContactsEntity, HistoryContactsDto>(entity);


            return dto;
        }

        /// <summary>
        /// 更新：
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(HistoryContactsUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.HistoryContacts.FirstOrDefaultAsync(u => u.Id == dto.Id);
            entity.Name = dto.Name;
            entity.Tel = dto.Tel;
            entity.NowTime = dto.NowTime;
            entity.AlteredPerson = dto.AlteredPerson;

            if (dto.IdentificationType == "车队")
            {
                entity.MOtorCadeInfoID = dto.MOtorCadeInfoID;
            }
            if (dto.IdentificationType == "老板")
            {
                entity.XJUserID = dto.XJUserID;
            }
            if (dto.IdentificationType == "司机")
            {
                entity.CarInfoID = dto.CarInfoID;
            }

            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }


    }
}
