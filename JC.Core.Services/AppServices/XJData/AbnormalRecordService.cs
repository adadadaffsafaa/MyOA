using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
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

namespace JC.Core.Services.AppServices.XJData
{
    public class AbnormalRecordService:IAbnormalRecordService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public AbnormalRecordService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="AbnormalRecord"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(AbnormalRecordAddDto abnormalrecord)
        {
            var entity = _mapper.Map<AbnormalRecordAddDto, AbnormalRecordEntity>(abnormalrecord);
            entity.Init();
            _context.AbnormalRecord.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(AbnormalRecordUpdateDto dto)
        {
            var entity = _context.AbnormalRecord.FirstOrDefault(u => u.Id == dto.Id);
            			entity.MaintainDataID=dto.MaintainDataID;
			entity.CarNum=dto.CarNum;
			entity.FaultType=dto.FaultType;
			entity.AbnormalType=dto.AbnormalType;
			entity.AbnormalSituation=dto.AbnormalSituation;
			entity.NexTimeOfAppointment=dto.NexTimeOfAppointment;
			entity.TechnicalProposal=dto.TechnicalProposal;
			entity.GPSAddress=dto.GPSAddress;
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
        public async Task<AbnormalRecordDto> FindAsync(string id)
        {
            var entity = await _context.AbnormalRecord.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<AbnormalRecordEntity, AbnormalRecordDto>(entity);
            return dto;
        }

        /// <summary>
        /// 查看异常记录
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AbnormalRecordDto> FindAsync_AbnormalRecord(string id)
        {
            var entity = await _context.AbnormalRecord.FirstOrDefaultAsync(u => !u.IsDeleted && u.MaintainDataID == id);
            var dto = _mapper.Map<AbnormalRecordEntity, AbnormalRecordDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.AbnormalRecord.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<AbnormalRecordDto>> SearchAsync(AbnormalRecordFilters filters)
        {
            if (filters == null)
                return new PagedResult<AbnormalRecordDto>(1, 0);

            var query = _context.AbnormalRecord.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.keywords) || x.FaultType.Contains(filters.keywords) || x.AbnormalSituation.Contains(filters.keywords) || x.TechnicalProposal.Contains(filters.keywords));
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new AbnormalRecordDto
            {
                MaintainDataID = x.MaintainDataID,
                CarNum = x.CarNum,
                FaultType = x.FaultType,
                AbnormalType = x.AbnormalType,
                AbnormalSituation = x.AbnormalSituation,
                NexTimeOfAppointment = x.NexTimeOfAppointment,
                TechnicalProposal = x.TechnicalProposal,
                GPSAddress = x.GPSAddress,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                ImgUrl = x.ImgUrl
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                querySelect = querySelect.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    querySelect = querySelect.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    querySelect = querySelect.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }
            querySelect = querySelect.Skip(skip).Take(filters.rows).ToList();
            return new PagedResult<AbnormalRecordDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }
    }
}
