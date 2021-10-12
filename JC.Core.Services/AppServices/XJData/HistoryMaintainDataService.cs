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
using System.IO;
using HanSa.Core.Infrastructure.Utilities;
using System.Data;
using Jcts.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices.XJData
{
    public class HistoryMaintainDataService : IHistoryMaintainDataService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public HistoryMaintainDataService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="HistoryMaintainData"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(HistoryMaintainDataAddDto historymaintaindata)
        {
            var entity = _mapper.Map<HistoryMaintainDataAddDto, HistoryMaintainDataEntity>(historymaintaindata);
            entity.Init();
            _context.HistoryMaintainData.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(HistoryMaintainDataUpdateDto dto)
        {
            var entity = _context.HistoryMaintainData.FirstOrDefault(u => u.Id == dto.Id);
            entity.CostomerName = dto.CostomerName;
            entity.CostomerType = dto.CostomerType;
            entity.Area = dto.Area;
            entity.MotorCadeName = dto.MotorCadeName;
            entity.MotorCadeTel = dto.MotorCadeTel;
            entity.BossTel = dto.BossTel;
            entity.Bussiness = dto.Bussiness;
            entity.CarNum = dto.CarNum;
            entity.CarNumber = dto.CarNumber;
            entity.DriverTel = dto.DriverTel;
            entity.AbnormalType = dto.AbnormalType;
            entity.AbnormalTime = dto.AbnormalTime;
            entity.MaintainDate = dto.MaintainDate;
            entity.MaintainMatter = dto.MaintainMatter;
            entity.troubleMess = dto.troubleMess;
            entity.maintainMess = dto.maintainMess;
            entity.ProcessMess = dto.ProcessMess;
            entity.DutyMan = dto.DutyMan;
            entity.WorkMan = dto.WorkMan;
            entity.WorkMan1 = dto.WorkMan1;
            entity.IsSign = dto.IsSign;
            entity.Remarks = dto.Remarks;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<HistoryMaintainDataDto> FindAsync(string id)
        {
            var entity = await _context.HistoryMaintainData.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<HistoryMaintainDataEntity, HistoryMaintainDataDto>(entity);
            dto.MaintainDateString = entity.MaintainDate != null ? Convert.ToDateTime(entity.MaintainDate).ToString("yyyy-MM-dd") : "";
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.HistoryMaintainData.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<HistoryMaintainDataDto>> SearchAsync(HistoryMaintainDataFilters filters)
        {
            if (filters == null)
                return new PagedResult<HistoryMaintainDataDto>(1, 0);

            var query = _context.HistoryMaintainData.Where(item => !item.IsDeleted);

            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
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

            if (filters.area.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.area);
                query = query.Where(x => x.Area.Contains(type_areaName.AreaName));
            }
            if (filters.workMan.IsNotBlank())
            {
                var type_Users = await _context.Users.FirstOrDefaultAsync(m => m.Id == filters.workMan);
                query = query.Where(x => x.WorkMan.Contains(type_Users.RealName)|| x.WorkMan1.Contains(type_Users.RealName) || x.DutyMan.Contains(type_Users.RealName));
            }
            
            if (filters.maintainDate != null)
            {

                query = query.Where(x => x.MaintainDate>= filters.maintainDate);
            }
            if (filters.maintainDate_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.maintainDate_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.MaintainDate <= aa);
            }
            //异常类型
            if (filters.AbnormalType.IsNotBlank())
            {
                query = query.Where(x => x.AbnormalType.Contains(filters.AbnormalType));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new HistoryMaintainDataDto
                {
                    CostomerName = x.CostomerName,
                    CostomerType = x.CostomerType,
                    Area = x.Area,
                    MotorCadeName = x.MotorCadeName,
                    MotorCadeTel = x.MotorCadeTel,
                    BossTel = x.BossTel,
                    Bussiness = x.Bussiness,
                    CarNum = x.CarNum,
                    CarNumber = x.CarNumber,
                    DriverTel = x.DriverTel,
                    CostomerLevel = x.CostomerLevel,
                    AbnormalType = x.AbnormalType,

                    AbnormalTimeString = (x.AbnormalTime != null) ? Convert.ToDateTime(x.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss") : "",
                    MaintainDateString = (x.MaintainDate != null) ? Convert.ToDateTime(x.MaintainDate).ToString("yyyy-MM-dd") : "",

                    MaintainDate = x.MaintainDate,
                    MaintainMatter = x.MaintainMatter,
                    troubleMess = x.troubleMess,
                    maintainMess = x.maintainMess,
                    ProcessMess = x.ProcessMess,
                    DutyMan = x.DutyMan,
                    WorkMan = x.WorkMan,
                    WorkMan1 = x.WorkMan1,
                    IsSign = x.IsSign,
                    Remarks = x.Remarks,
                    Id = x.Id


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new HistoryMaintainDataDto
                    {
                        CostomerName = x.CostomerName,
                        CostomerType = x.CostomerType,
                        Area = x.Area,
                        MotorCadeName = x.MotorCadeName,
                        MotorCadeTel = x.MotorCadeTel,
                        BossTel = x.BossTel,
                        Bussiness = x.Bussiness,
                        CarNum = x.CarNum,
                        CarNumber = x.CarNumber,
                        DriverTel = x.DriverTel,
                        AbnormalType = x.AbnormalType,
                        AbnormalTime = x.AbnormalTime,
                        //MaintainDate=x.MaintainDate,
                        AbnormalTimeString = (x.AbnormalTime != null) ? Convert.ToDateTime(x.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss") : "",
                        MaintainDateString = (x.MaintainDate != null) ? Convert.ToDateTime(x.MaintainDate).ToString("yyyy-MM-dd") : "",
                        MaintainMatter = x.MaintainMatter,
                        troubleMess = x.troubleMess,
                        maintainMess = x.maintainMess,
                        ProcessMess = x.ProcessMess,
                        DutyMan = x.DutyMan,
                        WorkMan = x.WorkMan,
                        WorkMan1 = x.WorkMan1,
                        IsSign = x.IsSign,
                        Remarks = x.Remarks,

                        Id = x.Id



                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new HistoryMaintainDataDto
                    {
                        CostomerName = x.CostomerName,
                        CostomerType = x.CostomerType,
                        Area = x.Area,
                        MotorCadeName = x.MotorCadeName,
                        MotorCadeTel = x.MotorCadeTel,
                        BossTel = x.BossTel,
                        Bussiness = x.Bussiness,
                        CarNum = x.CarNum,
                        CarNumber = x.CarNumber,
                        DriverTel = x.DriverTel,
                        AbnormalType = x.AbnormalType,
                        AbnormalTime = x.AbnormalTime,
                        //MaintainDate=x.MaintainDate,
                        AbnormalTimeString = (x.AbnormalTime != null) ? Convert.ToDateTime(x.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss") : "",
                        MaintainDateString = (x.MaintainDate != null) ? Convert.ToDateTime(x.MaintainDate).ToString("yyyy-MM-dd") : "",
                        MaintainMatter = x.MaintainMatter,
                        troubleMess = x.troubleMess,
                        maintainMess = x.maintainMess,
                        ProcessMess = x.ProcessMess,
                        DutyMan = x.DutyMan,
                        WorkMan = x.WorkMan,
                        WorkMan1 = x.WorkMan1,
                        IsSign = x.IsSign,
                        Remarks = x.Remarks,
                        Id = x.Id,



                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(HistoryMaintainDataFilters filters)
        {
          
            var query = _context.HistoryMaintainData.Where(item => !item.IsDeleted);
            query = query.OrderBy(x => x.MaintainDate);

            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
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

            if (filters.area.IsNotBlank())
            {
                var type_areaName = await _context.DistributionArea.FirstOrDefaultAsync(m => m.Id == filters.area);
                query = query.Where(x => x.Area.Contains(type_areaName.AreaName));
            }
            if (filters.workMan.IsNotBlank())
            {
                var type_Users = await _context.Users.FirstOrDefaultAsync(m => m.Id == filters.workMan);
                query = query.Where(x => x.WorkMan.Contains(type_Users.RealName) || x.WorkMan1.Contains(type_Users.RealName) || x.DutyMan.Contains(type_Users.RealName));
            }

            if (filters.maintainDate != null)
            {

                query = query.Where(x => x.MaintainDate >= filters.maintainDate);
            }
            if (filters.maintainDate_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.maintainDate_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.MaintainDate <= aa);
            }
            //异常类型
            if (filters.AbnormalType.IsNotBlank())
            {
                query = query.Where(x => x.AbnormalType.Contains(filters.AbnormalType));
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("维护区域", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("异常时间", typeof(string));
            dt.Columns.Add("故障描述", typeof(string));
            dt.Columns.Add("维护日期", typeof(string));
            dt.Columns.Add("维护跟进情况", typeof(string));
            dt.Columns.Add("处理情况", typeof(string));
            dt.Columns.Add("责任人", typeof(string));
            dt.Columns.Add("技服A", typeof(string));
            dt.Columns.Add("技服B", typeof(string));
            dt.Columns.Add("是否签名", typeof(string));
            dt.Columns.Add("备注", typeof(string));



            foreach (HistoryMaintainDataEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["维护区域"] = ve.Area;
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CostomerType;
                row["车队名称"] = ve.MotorCadeName;
                row["车牌号"] = ve.CarNum;
                row["自编号"] = ve.CarNumber;
                row["异常类型"] = ve.AbnormalType;
                if (ve.AbnormalTime != null)
                    row["异常时间"] = ve.AbnormalTime.Value.ToString("yyyy-MM-dd");
                else
                    row["异常时间"] = "";
             
                row["故障描述"] = ve.troubleMess;
                if (ve.MaintainDate != null)
                    row["维护日期"] = ve.MaintainDate.Value.ToString("yyyy-MM-dd");
                else
                    row["维护日期"] = "";

                row["维护跟进情况"] = ve.maintainMess;
                row["处理情况"] = ve.ProcessMess;
                row["责任人"] = ve.DutyMan;
                row["技服A"] = ve.WorkMan;
                row["技服B"] = ve.WorkMan1;
                row["是否签名"] = ve.IsSign;
                row["备注"] = ve.Remarks;
              
              

                //var query1 = _context.CarParameter.Where(x => !x.IsDeleted && x.CarInfoID == ve.Id);//查出数据
                //foreach (var item in query1)
                //{
                //    row["车辆出厂日期"] = item.FactoryDate;
                //}

                //var query2 = _context.GPSInfo.Where(x => !x.IsDeleted);//查出数据
                //foreach (var item2 in query2)
                //{
                //    row["GPS安装时间"] = item2.GSPInstallTime;
                //}


                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "历史维护资料.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "历史维护资料";//title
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
