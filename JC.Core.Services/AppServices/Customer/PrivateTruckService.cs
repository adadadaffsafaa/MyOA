using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class PrivateTruckService : IPrivateTruckService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public PrivateTruckService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 查看列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> SearchAsync(PrivateTruckFilters filters, bool power)
        {
            IQueryable<BasicInformationEntity> query = QueryCustomerArchives(filters,power);

            var privateTruckChangeContent = _context.PrivateTruckChangeContent;
            
            List<BasicInformationEntity> basicInformationEntities = query.ToList();
            for (int i = 0; i < basicInformationEntities.Count; i++)
            {
                var modifiedContents = (from tg in query
                         join t in privateTruckChangeContent on tg.Id equals t.BasicInformationId
                         where !tg.IsDeleted && t.BasicInformationId == basicInformationEntities[i].Id
                         select t).OrderByDescending(c => c.CreateDateTime);
                basicInformationEntities[i].ModifiedContents = (from t in modifiedContents select t.ModifiedContent).Skip(0).Take(3).Join("") ?? "";
            }

            var querySelect = basicInformationEntities.Select(x => new BasicInformationDto
            {
                  UseState = x.UseState,
                LastPayDate = x.LastPayDate,
                NextTimePayDate = x.NextTimePayDate,
                CostomerType = x.CostomerType,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ContactMode = x.ContactMode,
                FollowState = x.UseState == "在网" ?(DateTime.Now > x.NextFollowTime ?  "未超期" : "超期") : x.UseState,
                FollowRecord = x.ModifiedContents,
                FollowRecordEx = x.ModifiedContents.Length > 10 ? x.ModifiedContents.Substring(0, 10) + "..." : x.ModifiedContents,
                EndCertifyTime = x.EndCertifyTime,
                EndFollowTime = x.EndFollowTime,
                Id = x.Id,
            });
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            querySelect = querySelect.Skip(skip).Take(filters.rows);

            return new PagedResult<BasicInformationDto>
            {
                rows = querySelect.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PrivateTruckFollowDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<BasicInformationEntity, PrivateTruckFollowDto>(entity);
            var privateTruckChangeContent = _context.PrivateTruckChangeContent.Where(a => a.BasicInformationId == id).OrderByDescending(x =>x.CreateDateTime);

            var privateTruckChangeContents = privateTruckChangeContent.Skip(0).Take(3).ToArray();
            privateTruckChangeContents.ForEach (item =>
            {
                dto.FollowRecord += item.ModifiedContent;
            });

            privateTruckChangeContent.ForEach(a =>
            {
                dto.AllFollowRecord += a.ModifiedContent;
            });

            return dto;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryCustomerArchives(PrivateTruckFilters filters, bool power)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted && item.CarType == "个人货车");

            if (filters.Filter.IsNotBlank())
            {
                if(filters.Filter == "0")
                {
                  query = query.Where(x => (x.NextFollowTime <= DateTime.Now || x.NextFollowTime == null) && x.UseState == "在网");
                }
                else if (filters.Filter == "1")
                {
                    query = query.Where(x => x.NextTimePayDate > DateTime.Now && x.NextTimePayDate < DateTime.Now.AddMonths(3) && x.UseState == "在网");
                }
                else if (filters.Filter == "2")
                {
                    query = query.Where(x => x.NextTimePayDate < DateTime.Now && x.UseState == "在网");
                }
                else if (filters.Filter == "3")
                {
                    query = query.Where(x => x.UseState == "退网");
                }
            }
            if (power == true)
            {
                if (filters.CarNum.IsNotBlank())
                {
                    query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
                }
            }
            else
            {
                if (filters.CarNum.IsNotBlank())
                {
                    query = query.Where(x => x.CarNum != null && x.CarNum == filters.CarNum);
                }
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID == filters.TerminalID);
            }
            if (filters.ContactMode.IsNotBlank())
            {
                query = query.Where(x => x.ContactMode == filters.ContactMode);
            }
            if (filters.FollowState.IsNotBlank())
            {
                if(filters.FollowState == "超期")
                {
                    query = query.Where(x => (x.NextFollowTime <= DateTime.Now || x.NextFollowTime == null) && x.UseState == "在网");
                }
                else if(filters.FollowState == "未超期")
                {
                    query = query.Where(x => x.NextFollowTime > DateTime.Now && x.UseState == "在网");
                }
            }
            if (power == false)
            {
                if (filters.ContactMode.IsBlank() && filters.TerminalID.IsBlank() && filters.CarNum.IsBlank())
                {
                    query = query.Where(x => x.Id == null);
                }
            }
            return query;
        }

        /// <summary>
        /// 跟进储存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(PrivateTruckFollowDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (dto.FollowCondition != null)
                {
                    string modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + "" + dto.FollowCondition + Environment.NewLine;
                    List<PrivateTruckChangeContentEntity> privatetruckchangecontentEntities = new();
                    PrivateTruckChangeContentEntity privatetruckchangecontentEntity = new()
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        Creator = dto.Updater,
                        CreateDateTime = DateTime.Now,
                        BasicInformationId = dto.Id,
                        ModifiedContent = modifiedContent
                    };
                    _context.PrivateTruckChangeContent.Add(privatetruckchangecontentEntity);
                }

                var basicInformation = _context.BasicInformation.FirstOrDefault(x => x.Id == dto.Id);

                basicInformation.ContactMode = dto.ContactMode;
                basicInformation.NextFollowTime = dto.NextFollowTime;
                basicInformation.UseState = dto.UseState;
                basicInformation.Updater = dto.Updater;
                basicInformation.UpdateTime = DateTime.Now;
                basicInformation.EndFollowTime = DateTime.Now;
                basicInformation.MoveCompany = dto.MoveCompany;

                _context.BasicInformation.Update(basicInformation);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 各类个人货车各类状态数量
        /// </summary>
        /// <returns></returns>
        public string TruckCount()
        {
            var allTruck = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人货车");
            var allTruckCount = allTruck.Count();
            var exceed = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人货车" && (x.NextFollowTime <= DateTime.Now || x.NextFollowTime == null));
            var exceedCount = exceed.Count();
            var willThreeMonth = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人货车" && x.NextTimePayDate > DateTime.Now && x.NextTimePayDate < DateTime.Now.AddMonths(3));
            var willThreeMonthCount = willThreeMonth.Count();
            var expire = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人货车" && x.NextTimePayDate < DateTime.Now);
            var expireCount = expire.Count();
            var quit = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人货车" && x.UseState == "退网");
            var quitCount = quit.Count();

            return allTruckCount.ToString() + ";" + exceedCount.ToString() + ";" + willThreeMonthCount.ToString() + ";"+ expireCount.ToString() + ";" + quitCount.ToString();
        }
    }
}