using AutoMapper;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Models.FinanceExportRecord;
using JC.Core.Models.Filters.FinanceExportRecord;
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
using JC.Core.Data.Entity.Finance;
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices.FinanceExportRecord
{
    public class FinanceExportRecordService : IFinanceExportRecordService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public FinanceExportRecordService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="FinanceExportRecord"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(FinanceExportRecordAddDto financeexportrecord)
        {
            var entity = _mapper.Map<FinanceExportRecordAddDto, FinanceExportRecordEntity>(financeexportrecord);
            entity.Init();
            _context.FinanceExportRecord.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(FinanceExportRecordUpdateDto dto)
        {
            var entity = _context.FinanceExportRecord.FirstOrDefault(u => u.Id == dto.Id);
            entity.ExportNameType = dto.ExportNameType;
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
        public async Task<FinanceExportRecordDto> FindAsync(string id)
        {
            var entity = await _context.FinanceExportRecord.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<FinanceExportRecordEntity, FinanceExportRecordDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.FinanceExportRecord.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<FinanceExportRecordDto>> SearchAsync(FinanceExportRecordFilters filters)
        {
            if (filters == null)
                return new PagedResult<FinanceExportRecordDto>(1, 0);

            var query = _context.FinanceExportRecord.Where(item => !item.IsDeleted);

            if (filters.ExportNameType.IsNotBlank())
            {
                query = query.Where(x => x.ExportNameType == filters.ExportNameType);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new FinanceExportRecordDto
                {
                    Id = x.Id,
                    ExportNameType = x.ExportNameType,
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
                    .Select(x => new FinanceExportRecordDto
                    {
                        Id = x.Id,
                        ExportNameType = x.ExportNameType,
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
                    .Select(x => new FinanceExportRecordDto
                    {
                        Id = x.Id,
                        ExportNameType = x.ExportNameType,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(FinanceExportRecordFilters filters)
        {

            var query = _context.FinanceExportRecord.Where(item => !item.IsDeleted);
            
            if (filters.ExportNameType.IsNotBlank())
            {
                query = query.Where(x => x.ExportNameType == filters.ExportNameType);
            }

            query = query.OrderByDescending(x => x.CreateDateTime);
            //if (filters.maintainDate_end != null)
            //{
            //    DateTime aa = new DateTime();
            //    aa = DateTime.Parse(filters.maintainDate_end.ToString());
            //    aa = aa.AddHours(23);
            //    aa = aa.AddMinutes(59);
            //    aa = aa.AddSeconds(59);

            //    query = query.Where(x => x.MaintainDate <= aa);
            //}

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("导出模块名称", typeof(string));
            dt.Columns.Add("操作人", typeof(string));
            dt.Columns.Add("导出时间", typeof(string));

            foreach (FinanceExportRecordEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["导出模块名称"] = ve.ExportNameType;
                row["操作人"] = ve.Creator;
                if (ve.CreateDateTime != null)
                    row["导出时间"] = ve.CreateDateTime;
                else
                    row["导出时间"] = "";

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务导出记录.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "财务导出记录";//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            int count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

            if (count == 0 || count == -1)
            {
                return false;
            }
            else
            {
                return true;

            }
        }

    }
}
