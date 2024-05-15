using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using JC.Core.Models.XJData;
using JC.Core.Data.Entity.XJData;
using System.IO;
using Jcts.Core.Infrastructure.Utilities;
using System.Data;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 历史巡检数据
    /// </summary>
    public class XJDataSelectService : IXJDataSelectService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public XJDataSelectService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<HistoryXJDataDto>> SearchAsync(XJDataSelectFilters filters)
        {
            if (filters == null)
                return new PagedResult<HistoryXJDataDto>();

            var dbSet = _context.HistoryXJData;
            var query = dbSet.Where(item => !item.IsDeleted);
            
            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.carNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));           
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
          
            if (filters.xJAreaName.IsNotBlank())
            {
                //var type_xJAreaName = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.xJAreaName);
                //query = query.Where(x => x.XJAreaName.Contains(type_xJAreaName.TypeName));
                query = query.Where(x => x.XJAreaName.Contains(filters.xJAreaName));
            }
      
            if (filters.abnormalType.IsNotBlank())
            {
               
                query = query.Where(x => x.abnormalType.Contains(filters.abnormalType));
            }
            if (filters.xJDate != null)
            {
               
                query = query.Where(x => DateTime.Parse(x.XJDate) >= filters.xJDate);
            }
            if (filters.xJDate_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.xJDate_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => DateTime.Parse(x.XJDate) <= aa);
            }

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new HistoryXJDataDto
                {
                    Id = item.Id,
                    abnormalType = item.abnormalType,
                    CostomerName = item.CostomerName,
                    CostomerLevel = item.CostomerLevel,
                    CostomerType = item.CostomerType,
                    MotorCadeName = item.MotorCadeName,
                    CarNum = item.CarNum,
                    CarNumber = item.CarNumber,
                    AbnormalTime = Convert.ToDateTime(item.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss"),
                    AbnormalDate = item.AbnormalDate,
                    XJDate = Convert.ToDateTime(item.XJDate).ToString("yyyy-MM-dd HH:mm:ss"),
                    troubleMess = item.troubleMess,
                    connectMess = item.connectMess,
                    ContactMan = item.ContactMan,
                    ContactTel = item.ContactTel,
                    XJAreaName = item.XJAreaName,
                    XJMan = item.XJMan,
                    Remarks = item.Remarks,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">年度计划模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(HistoryXJDataAddDto dto)
        {
            var entity = _mapper.Map<HistoryXJDataAddDto, HistoryXJDataEntity>(dto);

            //DbSet:添加到实体
            _context.HistoryXJData.Add(entity);
            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<HistoryXJDataDto> FindAsync(string id)
        {
            //根据id查出需要修改的数据
            var entity = await _context.HistoryXJData.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<HistoryXJDataEntity, HistoryXJDataDto>(entity);
            dto.AbnormalTime =Convert.ToDateTime(dto.AbnormalTime).ToString("yyyy-MM-dd HH:mm:ss");
            dto.XJDate = Convert.ToDateTime(dto.XJDate).ToString("yyyy-MM-dd HH:mm:ss");
            if(null != dto.connectMess)
            {
                string[] arr = dto.connectMess.Split('|');
                arr[0] = Convert.ToDateTime(arr[0]).ToString("yyyy-MM-dd HH:mm:ss");
                string connectmess = arr.Join("|");
                dto.connectMess = connectmess;
            }

            return dto;
        }

        /// <summary>
        /// 更新： 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(HistoryXJDataUpdateDto dto)
        {
            //根据id查出相应的数据
            var entity = await _context.HistoryXJData.FirstOrDefaultAsync(u => u.Id == dto.Id);
            entity.abnormalType = dto.abnormalType;//异常类型
            entity.CostomerName = dto.CostomerName;//客户名称
            entity.CostomerLevel = dto.CostomerLevel;//客户级别
            entity.CostomerType = dto.CostomerType;//客户类型
            entity.MotorCadeName = dto.MotorCadeName;//车队名称
            entity.CarNum = dto.CarNum;//车牌号
            entity.CarNumber = dto.CarNumber;//自编号
            entity.AbnormalTime = dto.AbnormalTime;//异常时间
            entity.AbnormalDate = dto.AbnormalDate;//异常时长
            entity.XJDate = dto.XJDate;//巡检时间
            entity.troubleMess = dto.troubleMess;//故障描述
            entity.connectMess = dto.connectMess;//沟通情况
            entity.ContactMan = dto.ContactMan;//联系人
            entity.ContactTel = dto.ContactTel;//联系电话
            entity.XJAreaName = dto.XJAreaName;//所属巡检区域
            entity.XJMan = dto.XJMan;//巡检人
            entity.Remarks = dto.Remarks;//备注

            //大于0返回true，否则返回false
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(XJDataSelectFilters filters)
        {

            var query = _context.HistoryXJData.Where(item => !item.IsDeleted);
           

            if (filters.motorCadeName.IsNotBlank())
            {
                query = query.Where(x => x.MotorCadeName.Contains(filters.motorCadeName));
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

            if (filters.xJAreaName.IsNotBlank())
            {
                //var type_xJAreaName = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.xJAreaName);
                //query = query.Where(x => x.XJAreaName.Contains(type_xJAreaName.TypeName));
                query = query.Where(x => x.XJAreaName.Contains(filters.xJAreaName));
            }

            if (filters.abnormalType.IsNotBlank())
            {

                query = query.Where(x => x.abnormalType.Contains(filters.abnormalType));
            }
            if (filters.xJDate != null)
            {

                query = query.Where(x => DateTime.Parse(x.XJDate) >= filters.xJDate);
            }
            if (filters.carNum != null)
            {
                query = query.Where(x => x.CarNum.Contains(filters.carNum));
            }
            if (filters.xJDate_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.xJDate_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => DateTime.Parse(x.XJDate) <= aa);
            }

            //添加Excel列头
            DataTable dt = new DataTable();
            dt.Columns.Add("异常类型", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("客户级别", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("车队名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
     
            dt.Columns.Add("异常时间", typeof(string));
            dt.Columns.Add("异常时长", typeof(string));
            dt.Columns.Add("沟通时间", typeof(string));
            dt.Columns.Add("故障描述", typeof(string));
            dt.Columns.Add("沟通情况", typeof(string));
            dt.Columns.Add("联系人", typeof(string));
            dt.Columns.Add("联系电话", typeof(string));
            dt.Columns.Add("巡检区域", typeof(string));
            dt.Columns.Add("巡检员", typeof(string));
         
            dt.Columns.Add("备注", typeof(string));



            foreach (HistoryXJDataEntity ve in query)
            {

                //添加Excel值
                DataRow row = dt.NewRow();
                row["异常类型"] = ve.abnormalType;
                row["客户名称"] = ve.CostomerName;
                row["客户级别"] = ve.CostomerLevel;
                row["客户类型"] = ve.CostomerType;
                row["车队名称"] = ve.MotorCadeName;
                row["车牌号"] = ve.CarNum;
                row["自编号"] = ve.CarNumber;

             
                row["异常时间"] = ve.AbnormalTime;
                row["异常时长"] = ve.AbnormalDate;
                row["沟通时间"] = ve.XJDate;
                row["故障描述"] = ve.troubleMess;
                row["沟通情况"] = ve.connectMess;
                row["联系人"] = ve.ContactMan;
                row["联系电话"] = ve.ContactTel;
                row["巡检区域"] = ve.XJAreaName;
                row["巡检员"] = ve.XJMan;
                row["备注"] = ve.Remarks;


                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "历史巡检数据.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "历史巡检数据";//title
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
