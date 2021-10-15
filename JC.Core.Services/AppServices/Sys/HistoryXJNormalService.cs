using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Filters;
using JC.Core.Models.XJData;
using Jcts.Core.Infrastructure.Utilities;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    public class HistoryXJNormalService : IHistoryXJNormalService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        public HistoryXJNormalService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }
        public async Task<PagedResult<HistoryXJNormalDto>> SearchAsync(HistoryXJNormalFilters filters)
        {
            if (filters == null)
                return new PagedResult<HistoryXJNormalDto>();

            var dbSet = _context.HistoryXJNormal;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.motorCadeInfoName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeInfoName.Contains(filters.motorCadeInfoName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerLevel.IsNotBlank())
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.costomerLevel);
                query = query.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }

            if (filters.costomerType != null)
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.Account != null)
            {
                query = query.Where(x => x.Account== filters.Account);
            }
            if (filters.xjDateTime_start != null)
            {

                query = query.Where(x => x.XJDateTime >= filters.xjDateTime_start);
            }
            if (filters.xjDateTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.xjDateTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.XJDateTime <= aa);
            }
            if (filters.xjPerson != null)
            {
                query = query.Where(x => x.XJPerson == filters.xjPerson);
            }

            var queryList = query.ToList();
            var querySelect = queryList.Select(item => new HistoryXJNormalDto
            {
                Id = Guid.Parse(item.Id),
                CostomerName = item.CostomerName,
                CostomerLevel = item.CostomerLevel,
                CostomerType = item.CostomerType,
                MotorCadeInfoName = item.MotorCadeInfoName,
                Account = item.Account,
                CarsCount = item.CarsCount,
                XJDateTime = item.XJDateTime,
                XJAreaName = item.XJAreaName,
                XJPerson = item.XJPerson,
                XJSituation = item.XJSituation,
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                querySelect = querySelect.OrderByDescending(x => x.XJDateTime);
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
            return new PagedResult<HistoryXJNormalDto>
            {
                rows = querySelect.ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };

        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ExportExcel(HistoryXJNormalFilters filters)
        {
            var dbSet = _context.HistoryXJNormal;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.motorCadeInfoName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeInfoName.Contains(filters.motorCadeInfoName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerLevel.IsNotBlank())
            {
                var type_costomerLevel = await _context.CostomerType.FirstOrDefaultAsync(m => m.Id == filters.costomerLevel);
                query = query.Where(x => x.CostomerLevel.Contains(type_costomerLevel.CostomerType));
            }

            if (filters.costomerType != null)
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.Account != null)
            {
                query = query.Where(x => x.Account == filters.Account);
            }
            if (filters.xjDateTime_start != null)
            {

                query = query.Where(x => x.XJDateTime >= filters.xjDateTime_start);
            }
            if (filters.xjDateTime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.xjDateTime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.XJDateTime <= aa);
            }
            if (filters.xjPerson != null)
            {
                query = query.Where(x => x.XJPerson == filters.xjPerson);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(x => x.XJDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
                else
                {
                    query = query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)));
                }
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("账号名称", typeof(string));
            dt.Columns.Add("总车辆数", typeof(string));
            dt.Columns.Add("巡检情况", typeof(string));
            dt.Columns.Add("巡检区域", typeof(string));
            dt.Columns.Add("巡检时间", typeof(string));
            dt.Columns.Add("巡检人", typeof(string));

            foreach (HistoryXJNormalEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CostomerType;
                row["车队名称"] = ve.MotorCadeInfoName;
                row["账号名称"] = ve.Account;
                row["总车辆数"] = ve.CarsCount;
                row["巡检情况"] = ve.XJSituation;
                row["巡检区域"] = ve.XJAreaName;
                row["巡检时间"] = ve.XJDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["巡检人"] = ve.XJPerson;

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "历史正常巡检记录.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "历史正常巡检记录";//title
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
