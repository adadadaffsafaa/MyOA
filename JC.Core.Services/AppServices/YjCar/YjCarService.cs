using AutoMapper;
using JC.Core.Interfaces.YjCar;
using JC.Core.Models.YjCar;
using JC.Core.Models.Filters.YjCar;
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
using System.Data;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices.YjCar
{
    public class YjCarService : IYjCarService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public YjCarService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="YjCar"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(YjCarAddDto yjcar)
        {
            var entity = _mapper.Map<YjCarAddDto, YjCarEntity>(yjcar);
            entity.Init();
            _context.YjCar.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(YjCarDto dto)
        {
            var entity = _context.YjCar.FirstOrDefault(u => u.Id == dto.Id);
            _context.Entry(entity).State = EntityState.Modified;
            entity.DrivePhoneNum = dto.DrivePhoneNum;
            entity.TankLong = dto.TankLong;
            entity.TankWide = dto.TankWide;
            entity.TankHigh = dto.TankHigh;
            //entity.IsNeedle = true;
            entity.CustomerType = dto.CustomerType;
            entity.CustomerLevel = dto.CustomerLevel;
            entity.Region = dto.Region;
            entity.MotorcadeContacts = dto.MotorcadeContacts;
            entity.BoosPhoneNum = dto.BoosPhoneNum;
            entity.Business = dto.Business;
            entity.CommunicateDays = dto.CommunicateDays;
            entity.MaintainDays = dto.MaintainDays;
            if (dto.IsPumpCarstring == "是")
                entity.IsPumpCar = true;
            else
                entity.IsPumpCar = false;

            entity.IsNeedle = dto.IsNeedle;
            entity.Remarks = dto.Remarks;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<YjCarDto> FindAsync(string id)
        {
            var entity = await _context.YjCar.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<YjCarEntity, YjCarDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.YjCar.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<YjCarDto>> SearchAsync(YjCarFilters filters)
        {
            if (filters == null)
                return new PagedResult<YjCarDto>(1, 0);
            var yjUserquery = _context.XJUser.Where(x => !x.IsDeleted && x.Typenum == 1);
            string[] Ids = yjUserquery.Select(x => x.Id).ToArray();

            var query = _context.YjCar.Where(item => !item.IsDeleted && Ids.Contains(item.UserId)); //&& item.UserId != null && item.UserId != ""

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorcadeName.Contains(filters.motorcadename));
            }
            if (filters.simid.IsNotBlank())
            {
                query = query.Where(x => x.SimId.Contains(filters.simid));
            }

            var queryList = await query
                .Select(x => new YjCarDto
                {
                    TerminalId = x.TerminalId,
                    CarNum = x.CarNum,
                    SelfMadeNumber = x.SelfMadeNumber,
                    DrivePhoneNum = x.DrivePhoneNum,
                    TankLong = x.TankLong,
                    TankWide = x.TankWide,
                    TankHigh = x.TankHigh,
                    IsNeedle = x.IsNeedle,
                    OilNeedleHigh = x.OilNeedleHigh,
                    Lasttime = x.Lasttime,
                    IsPumpCar = x.IsPumpCar,
                    Account = x.Account,
                    MotorcadeName = x.MotorcadeName,
                    YjCarnumber = x.YjCarnumber,
                    CustomerType = x.CustomerType,
                    CustomerLevel = x.CustomerLevel,
                    Region = x.Region,
                    MotorcadeContacts = x.MotorcadeContacts,
                    BoosPhoneNum = x.BoosPhoneNum,
                    Business = x.Business,
                    CommunicateDays = x.CommunicateDays,
                    MaintainDays = x.MaintainDays,
                    Remarks = x.Remarks,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted,
                    SimId = x.SimId
                }).ToListAsync();

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryList = queryList.OrderByDescending(x => x.CreateDateTime).ToList();
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }

            return new PagedResult<YjCarDto>
            {
                rows = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList(),
                records = queryList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(YjCarFilters filters)
        {
            var query = _context.YjCar.Where(item => !item.IsDeleted && item.IsNeedle); 

            if (filters.carnum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carnum));
            }
            if (filters.motorcadename.IsNotBlank())
            {
                query = query.Where(x => x.MotorcadeName.Contains(filters.motorcadename));
            }
            if (filters.simid.IsNotBlank())
            {
                query = query.Where(x => x.SimId.Contains(filters.simid));
            }


            DataTable dt = new DataTable();
            dt.Columns.Add("设备ID", typeof(string));
            dt.Columns.Add("车牌号",typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("司机电话", typeof(string));
            dt.Columns.Add("上次油检时间", typeof(string));
            dt.Columns.Add("是否有油针", typeof(string));
            dt.Columns.Add("是否是泵车", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("所属区域", typeof(string));
            dt.Columns.Add("车队联系人", typeof(string));
            dt.Columns.Add("老板电话", typeof(string));
            dt.Columns.Add("业务负责人", typeof(string));

            dt.Columns.Add("备注", typeof(string));

            foreach (YjCarEntity ve in query)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["设备ID"] = ve.SimId;
                dataRow["车牌号"] = ve.CarNum;
                dataRow["自编号"] = ve.SelfMadeNumber;
                dataRow["司机电话"] = ve.DrivePhoneNum;
                dataRow["上次油检时间"] = ve.Lasttime.ToString("yyyy-MM-dd hh:mm:ss");
                dataRow["是否有油针"] = ve.IsNeedle == true ? "是" : "否";
                dataRow["是否是泵车"] = ve.IsPumpCar == true ? "是" : "否";
                dataRow["车队名称"] = ve.MotorcadeName;
                dataRow["客户类型"] = ve.CustomerType;
                dataRow["客户级别"] = ve.CustomerLevel;
                dataRow["所属区域"] = ve.Region;
                dataRow["车队联系人"] = ve.MotorcadeContacts;
                dataRow["老板电话"] = ve.BoosPhoneNum;
                dataRow["业务负责人"] = ve.Business;
                dataRow["备注"] = ve.Remarks;

                dt.Rows.Add(dataRow);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "油检车辆资料.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "油检车辆资料";//title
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
