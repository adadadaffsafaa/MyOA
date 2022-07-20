using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Jcts.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class IndustryCustomerService : IIndustryCustomerService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public IndustryCustomerService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerDto>> SearchAsync(IndustryCustomerFilters filters)
        {
            IQueryable<CustomerArchivesEntity> query = QueryCustomerArchives(filters);

            var basicInformation =  _context.BasicInformation.Where(x => !x.IsDeleted).OrderBy(a => a.NextTimePayDate);

            var querySelect = await query.Select(x => new IndustryCustomerDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerType = x.CustomerType,
                CarCount = basicInformation.Where(item => item.CostomerUnit == x.CustomerUnit).Count(),
                FirstExpireTime = basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit) == null ? null : basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate,
                MemberShipGroup = x.MemberShipGroup,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            }).PagingAsync(filters.page, filters.rows);

            foreach (var industryCustomer in querySelect.rows)
            {
                if (industryCustomer.CarCount == 0)
                {
                    industryCustomer.State = "";
                }
                else
                {
                    industryCustomer.State = (industryCustomer.FirstExpireTime < DateTime.Now || industryCustomer.FirstExpireTime == null) ? "已过期" : industryCustomer.FirstExpireTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
                }
            }

            return new PagedResult<IndustryCustomerDto>
            {
                rows =  querySelect.rows,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 根据客户单位分页搜索基础资料
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> FindBasicInformation(IndustryCustomerEditFilters filters, string customerUnit)
        {
            var query = QueryBasicInformation(filters, customerUnit);

            var num = 1;

            var querySelect = await query.Select(a => new BasicInformationDto
            {
                CarNum = a.CarNum,
                SelfMadeNumber = a.SelfMadeNumber,
                TerminalID = a.TerminalID,
                NextTimePayDate = a.NextTimePayDate,
                LastPayDate = a.LastPayDate,
                UseState = a.UseState,
                Id = a.Id,
            }).PagingAsync(filters.page, filters.rows);

            foreach(var basicInformation in querySelect.rows)
            {
                basicInformation.SerialNumber = num + filters.rows * (filters.page -1);
                num++;
            }

            return new PagedResult<BasicInformationDto>
            {
                rows = querySelect.rows,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 全部车辆付款申请
        /// </summary>
        /// <param name="CustomerUnit"></param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> FindAllCar(string CustomerUnit)
        {
            var entity = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == CustomerUnit);
            var dto = _mapper.Map<CustomerArchivesEntity, IndustryCustomerCarPayDto>(entity);
            dto.CarCount = _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerUnit == CustomerUnit).Count();
            return dto;

        }

        /// <summary>
        /// 所选车辆付款申请
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public IndustryCustomerCarPayDto BatchCar(string ids)
        {
            var entities = _context.BasicInformation.Where(item => ids.Contains(item.Id));
            var entity = entities.FirstOrDefault(x => !x.IsDeleted);
            var customerArchives = _context.CustomerArchives.FirstOrDefault(a => a.CustomerUnit == entity.CostomerUnit);
            var carCount = entities.Count();
            var carNums = String.Join(",", entities.Select(b => b.CarNum).ToArray());
            IndustryCustomerCarPayDto dto = new IndustryCustomerCarPayDto
            {
                Ids = ids,
                SelectCar = carNums,
                CarCount = carCount,
                CustomerUnit = customerArchives.CustomerUnit,
                CustomerType = customerArchives.CustomerType,
                MemberShipGroup = customerArchives.MemberShipGroup,
            };
            return dto;
        }

        /// <summary>
        /// 根据主键搜索
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(x => _context.CustomerArchives.FirstOrDefault(a => a.Id == id).CustomerUnit == x.CostomerUnit);
            var dto = _mapper.Map<BasicInformationEntity,BasicInformationDto>(entity);
            dto.CarCount = _context.BasicInformation.Where(item => item.CostomerUnit == dto.CostomerUnit).Count().ToString();
            return dto;
        }

        /// <summary>
        /// 车辆明细条件过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IQueryable<BasicInformationEntity> QueryBasicInformation(IndustryCustomerEditFilters filters, string customerUnit)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(a => a.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(a => a.TerminalID == filters.TerminalID);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate > filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate < DateTime.Parse(filters.EndNextTimePayDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            if (null != filters.CarNumArray)
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }
            if (null != filters.TerminalIDArray)
            {
                query = query.Where(x =>x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }

            return query;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public bool ExportExcel(IndustryCustomerEditFilters filters)
        {
            var query = QueryBasicInformation(filters, filters.CustomerUnit);

            var num = 1;
            
            DataTable dt = new DataTable();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("最后缴费时间", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));

            foreach (BasicInformationEntity ve in query)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["序号"] = num;
                dataRow["车牌号"] = ve.CarNum;
                dataRow["自编号"] = ve.SelfMadeNumber;
                dataRow["车载号"] = ve.TerminalID;
                dataRow["下次缴费时间"] = ve.NextTimePayDate;
                dataRow["最后缴费时间"] = ve.LastPayDate;
                dataRow["使用状态"] = ve.UseState;
                //dataRow["开始安装时间"] = Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd hh:mm:ss");
                num++;
                dt.Rows.Add(dataRow);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "车辆明细.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "车辆明细";//title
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

        /// <summary>
        /// 条件过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<CustomerArchivesEntity> QueryCustomerArchives(IndustryCustomerFilters filters)
        {
            var query = _context.CustomerArchives.Where(x => !x.IsDeleted);
            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted).OrderBy(a => a.NextTimePayDate);

            if (filters.CustomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnit.Contains(filters.CustomerUnit));
            }
            if (filters.State != null || filters.StartFirstExpireTime != null || filters.EndFirstExpireTime != null)
            {
                query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit) != null);
                if (filters.State == "已到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate < DateTime.Now 
                    || basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate == null);
                }
                else if (filters.State == "近三月到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate < DateTime.Now.AddMonths(3)
                    && basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate > DateTime.Now);
                }
                else if (filters.State == "未到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate > DateTime.Now.AddMonths(3));
                }
                if (filters.StartFirstExpireTime != null)
                {
                    query = query.Where(x => basicInformation.OrderBy(x => x.NextTimePayDate).FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate.Value > filters.StartFirstExpireTime);
                }
                if (filters.EndFirstExpireTime != null)
                {
                    query = query.Where(x => basicInformation.OrderBy(x => x.NextTimePayDate).FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate.Value < DateTime.Parse(filters.EndFirstExpireTime.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
                }
            }
            return query;
        }
    }
}
