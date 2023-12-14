using JC.Core.Data;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Models;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.ExitWebTask;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.ExitWebTask
{
    public class ExitWebTaskUpdateMoneyHandleService : IExitWebTaskUpdateMoneyHandleService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public ExitWebTaskUpdateMoneyHandleService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> SearchAsync(ExitWebTaskFiters filters)
        {
            var query = QueryFilterData(filters);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from q in query
                                   select new ExitWebTaskDto
                                   {
                                       Id = q.Id,
                                       CarNum = q.CarNum,
                                       TerminalID = q.TerminalID,
                                       ExitWebUpdateMoneyState = q.ExitWebUpdateMoneyState,
                                       CostomerUnit = q.CostomerUnit,
                                       CostomerType =q.CostomerType,
                                       BelongingBusiness = q.BelongingBusiness,

                                   }).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<ExitWebTaskDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }


        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<BasicInformationUpdateDto> GetBasicInformationDataAsync(string id)
        {
            var query = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            BasicInformationUpdateDto dto = new();

            if (query != null)
            {
                dto.Id = query.Id;
                dto.CostomerUnit = query.CostomerUnit;
                dto.CostomerType = query.CostomerType;
                dto.CarNum = query.CarNum;
                dto.TerminalID = query.TerminalID;
                dto.ThisTimePayDateStr = query.ThisTimePayDate?.ToString("yyyy-MM-dd");
                dto.NextTimePayDateStr = query.NextTimePayDate?.ToString("yyyy-MM-dd");
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.PaymentMode = query.PaymentMode;
                dto.ServiceFeeUnit = query.ServiceFeeUnit;
                dto.ServiceFee = query.ServiceFee;
                dto.InstallFee = query.InstallFee;
            }

            return dto;
        }

        /// <summary>
        /// 编辑基础资料数据
        /// </summary>
        /// <param name="dto">编辑的数据</param>
        /// <returns></returns>
        public async Task<bool> UpdateBasicInformationDataAsync(BasicInformationUpdateDto dto)
        {
            var query = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);

            if(query != null)
            {
                var str = "";
                if (query.ServiceFee != dto.ServiceFee)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原服务费：" + query.ServiceFee + "|新服务费：" + dto.ServiceFee + "】" + "\n";
                    query.ServiceFee = dto.ServiceFee;
                }
                if (query.InstallFee != dto.InstallFee)
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater + "|原安装费：" + query.InstallFee + "|新安装费：" + dto.InstallFee + "】" + "\n";
                    query.InstallFee = dto.InstallFee;
                }
                if (dto.Remarks.IsNotBlank())
                {
                    str += " 【" + DateTime.Now + "|" + dto.Updater +"操作了退网任务处理更新金额操作，并备注了："+ dto.Remarks+ "】" + "\n";
                }
                query.Remarks = str + query.Remarks;
                query.Updater = dto.Updater;
                query.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 编辑退网任务
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<bool> UpdateExitWebTaskAsync(string id)
        {
            var query = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(query != null)
            {
                query.ExitWebUpdateMoneyState = "已处理";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetBasicInformationDataListAsync(ExitWebTaskFiters filters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarNum == filters.CarNum);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from q in query
                                   select new BasicInformationDto
                                   {
                                       Id = q.Id,
                                       CarNum = q.CarNum,
                                       TerminalID = q.TerminalID,
                                       CostomerUnit = q.CostomerUnit,
                                       CostomerType = q.CostomerType,
                                       BelongingBusiness = q.BelongingBusiness,
                                       NextTimePayDate = q.NextTimePayDate,
                                       ServiceFee = q.ServiceFee,
                                       InstallFee = q.InstallFee,
                                       UseState = q.UseState
                                   }).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<BasicInformationDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 查询过滤（对退网任务数据进行查询过滤）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private IQueryable<ExitWebTaskEntity> QueryFilterData(ExitWebTaskFiters filters)
        {
            var query = _context.ExitWebTask.Where(x => !x.IsDeleted && x.ExitWebUpdateMoneyState != "无需处理");

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit == filters.CostomerUnit);
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.ExitWebUpdateMoneyState.IsNotBlank() && filters.ExitWebUpdateMoneyState != "全部")
            {
                query = query.Where(x => x.ExitWebUpdateMoneyState == filters.ExitWebUpdateMoneyState);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }

            return query;
        }
    }
}
