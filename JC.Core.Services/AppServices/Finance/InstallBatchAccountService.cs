using AutoMapper;
using JC.Core.Data.Entity;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using JC.Core.Infrastructure.Enums;

namespace JC.Core.Services.AppServices
{
    public class InstallBatchAccountService : IInstallBatchAccountService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public InstallBatchAccountService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="InstallBatchAccount"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(InstallBatchAccountAddDto installbatchaccount)
        {
            var entity = _mapper.Map<InstallBatchAccountAddDto, InstallBatchAccountEntity>(installbatchaccount);
            _context.InstallBatchAccount.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(InstallBatchAccountUpdateDto dto)
        {
            var entity = _context.InstallBatchAccount.FirstOrDefault(u => u.Id == dto.Id);
            entity.BasicInformationIds = dto.BasicInformationIds;
            entity.CarNums = dto.CarNums;
            entity.BusinessId = dto.BusinessId;
            entity.Business = dto.Business;
            entity.EntryBusinessId = dto.EntryBusinessId;
            entity.EntryBusiness = dto.EntryBusiness;
            entity.MarketFee = dto.MarketFee;
            entity.Remarks = dto.Remarks;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<InstallBatchAccountDto> FindAsync(string id)
        {
            var entity = await _context.InstallBatchAccount.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<InstallBatchAccountEntity, InstallBatchAccountDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.InstallBatchAccount.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量挂账
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        public async Task<bool> BatchAccountAsync(IEnumerable<string> ids, string creator)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entities = _context.BasicInformation.Where(item => ids.Contains(item.Id));
                entities.ForEach(item => item.IsOnAccount = true);
                boolFlag = await _context.SaveChangesAsync() > 0;
                if (boolFlag && entities.Count() > 0)
                {
                    InstallBatchAccountAddDto installbatchaccount = new InstallBatchAccountAddDto
                    {
                        Creator = creator,
                        BasicInformationIds = String.Join(",", entities.Select(b => b.Id).ToArray()),
                        CarNums = String.Join(",", entities.Select(b => b.CarNum).ToArray())
                    };
                    var entityId = await AddAsync(installbatchaccount);

                    if (!string.IsNullOrEmpty(entityId))
                    {
                        foreach (var item in entities)
                        {
                            _context.InstallAccount.Add(new InstallAccountEntity
                            {
                                Id = Guid.NewGuid().ToString("N"),
                                CreateDateTime = DateTime.Now,
                                Creator = creator,
                                IsDeleted = false,
                                CarType = item.CarType,
                                UseState = item.UseState,
                                BasicInformationId = item.Id,
                                InstallId = item.InstallId,
                                BatchId = installbatchaccount.Id,
                                CostomerUnit = item.CostomerUnit,
                                MotorCade = item.MotorCade,
                                CarNum = item.CarNum,
                                CarNum_query = item.CarNum == null ? "" : Regex.Replace(item.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                                SelfMadeNumber = item.SelfMadeNumber,
                                TerminalID = item.TerminalID,
                                EquipmentName = item.EquipmentName,
                                DepartmentId = item.DepartmentId,
                                DepartmentName = item.DepartmentName,
                                BusinessId = item.BusinessId,
                                Business = item.Business,
                                BelongingBusiness = item.BelongingBusiness,
                                BelongingBusinessId = item.BelongingBusinessId,
                                EntryBusinessId = item.EntryBusinessId,
                                EntryBusiness = item.EntryBusiness,
                                FirstSignerId = item.FirstSignerId,
                                FirstSigner = item.FirstSigner,
                                FirstSigningTime = item.FirstSigningTime,
                                InstallDate = item.InstallDate,
                                PaymentMode = item.PaymentMode,
                                InstallFee = item.InstallFee,
                                ServiceFee = item.ServiceFee,
                                ReceivableAmount = item.InstallFee,
                                MarketFee = item.MarketFee,
                                NotReceivedAmount = item.InstallFee,
                                DataSource= DataSourceType.PC,//数据来源：PC端

                            });
                        }

                        boolFlag = await _context.SaveChangesAsync() > 0;
                    }
                }

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallBatchAccountDto>> SearchAsync(InstallBatchAccountFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallBatchAccountDto>(1, 0);

            var query = _context.InstallBatchAccount.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new InstallBatchAccountDto
                {
                    BasicInformationIds = x.BasicInformationIds,
                    CarNums = x.CarNums,
                    BusinessId = x.BusinessId,
                    Business = x.Business,
                    EntryBusinessId = x.EntryBusinessId,
                    EntryBusiness = x.EntryBusiness,
                    MarketFee = x.MarketFee,
                    Remarks = x.Remarks,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallBatchAccountDto
                    {
                        BasicInformationIds = x.BasicInformationIds,
                        CarNums = x.CarNums,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        MarketFee = x.MarketFee,
                        Remarks = x.Remarks,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new InstallBatchAccountDto
                    {
                        BasicInformationIds = x.BasicInformationIds,
                        CarNums = x.CarNums,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        EntryBusiness = x.EntryBusiness,
                        MarketFee = x.MarketFee,
                        Remarks = x.Remarks,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
    }
}
