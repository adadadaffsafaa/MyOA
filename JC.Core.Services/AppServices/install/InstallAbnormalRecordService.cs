using AutoMapper;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.install;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.Install;
using JctsSafe.Core.Infrastructure.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.install
{
    public class InstallAbnormalRecordService:IInstallAbnormalRecordService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallAbnormalRecordService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }
        public async Task<PagedResult<InstallAbnormalRecordDto>> SearchAsync(InstallAbnormalRecordFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallAbnormalRecordDto>(1, 0);

            var query = _context.InstallAbnormalRecord.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(x => new InstallAbnormalRecordDto
            {
                CKSimInfoID = x.CKSimInfoID,
                CarNum = x.CarNum,
                Costomerunit = _context.Install.FirstOrDefault(item=> !item.IsDeleted && item.Id == _context.CKSIMInfo.FirstOrDefault(u=> !u.IsDeleted && u.Id== x.CKSimInfoID).InstallID).Costomerunit,
                Bussiness = _context.Install.FirstOrDefault(item => !item.IsDeleted && item.Id == _context.CKSIMInfo.FirstOrDefault(u => !u.IsDeleted && u.Id == x.CKSimInfoID).InstallID).Bussiness,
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
            return new PagedResult<InstallAbnormalRecordDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }
    }
}
