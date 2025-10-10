using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.TechnicalServiceCommission;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.TechnicalServiceCommission;
using JC.Core.Models.Filters.TechnicalServiceCommission;
using JC.Core.Models.TechnicalServiceCommission;
using Jcts.Core.Infrastructure.Utilities;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.TechnicalServiceCommission
{
    public class TechnicalServiceCommissionService : ITechnicalServiceCommissionService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public TechnicalServiceCommissionService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 技服提成分页搜索
        /// </summary>
        public async Task<PagedResult<TechnicalServiceCommissionDto>> SearchAsync(TechnicalServiceCommissionFilters filters)
        {
            List<TechnicalServiceCommissionDto> result = new();

            // 仅查广西分公司技服人员
            filters.UserNameArray = await _context.Users
                .Where(x => !x.IsDeleted && x.Department.Name == "广西分公司")
                .Select(x => x.RealName)
                .ToArrayAsync();

            // 获取安装提成
            if (!filters.CommissionType.IsNotBlank() || filters.CommissionType == "全部" || filters.CommissionType == "安装")
            {
                var installList = await GetInstallDateList(filters);
                result.AddRange(installList);
            }

            // 获取维护提成
            if (!filters.CommissionType.IsNotBlank() || filters.CommissionType == "全部" || filters.CommissionType == "维护")
            {
                var maintenanceList = await GetMaintenanceDateList(filters);
                result.AddRange(maintenanceList);
            }

            // 排序优化：去掉反射，改为 EF.Property 动态属性排序
            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc", StringComparison.OrdinalIgnoreCase))
                    result = result.OrderBy(x => EF.Property<object>(x, filters.sidx)).ToList();
                else
                    result = result.OrderByDescending(x => EF.Property<object>(x, filters.sidx)).ToList();
            }
            else
            {
                result = result.OrderByDescending(x => x.InstallersOrMaintainSelectDate)
                               .ThenByDescending(x => x.Costomerunit)
                               .ToList();
            }

            var totalRecords = result.Count;
            var totalMoney = result.Sum(x => x.Amount);

            // 分页控制
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var pageData = result.Skip(skip).Take(filters.rows).ToList();
            pageData.ForEach(x => x.TotalMoney = totalMoney);

            return new PagedResult<TechnicalServiceCommissionDto>
            {
                rows = pageData,
                records = totalRecords,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 恢复提成
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> RenewalCommissionDataAsync(TechnicalServiceCommissionFilters filters, string userName)
        {
            if (filters.Id.IsNotBlank() && filters.CommissionType.IsNotBlank())
            {
                try
                {
                    if (filters.CommissionType == "安装")
                    {
                        var query = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
                        query.IsComputeCommission = 1;
                        query.RecoverCommissionPerson = userName;
                        query.RecoverCommissionTime = DateTime.Now;
                    }
                    else if (filters.CommissionType == "维护")
                    {
                        var query = await _context.HistoryMaintainData.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
                        query.IsComputeCommission = 1;
                        query.RecoverCommissionPerson = userName;
                        query.RecoverCommissionTime = DateTime.Now;
                    }

                    return await _context.SaveChangesAsync() > 0;
                }catch(Exception e)
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// 技服提成查看数据
        /// </summary>
        /// <param name="id">ck</param>
        /// <returns></returns>
        public async Task<List<TechnicalServiceCommissionDto>> SelectDateAsync(string id)
        {
            //用于存储设备提成集合
            List<TechnicalServiceCommissionDto> technicalServiceCommissionDtoList = new();

            var queryCKSIMInfo = await _context.CKSIMInfo.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(queryCKSIMInfo != null)
            {
                //查出该辆车安装的设备，常规配件，摄像头，存储的名字以及数量集合
                var queryEquipmentList = GetEquipmentList(queryCKSIMInfo);

                var queryEquipmentMonovalentCommissionList = await _context.EquipmentMonovalentCommission.Where(x => !x.IsDeleted).ToListAsync();

                //将安装人进行分割，用于统计平分的数量（归属于业务员的安装设备数量 = 安装设备数量除于安装人的数量）
                var oversightPeopleArray = queryCKSIMInfo.InstallersPeople?.Split(",");

                //将存储设备信息的集合进行循环得到该车辆安装的设备名称，设备数量，设备提成
                foreach (var item in queryEquipmentList)
                {
                    //将车辆信息进行逗号分割（按理来说数组值只有两个，第一个是设备名称，第二个是设备数量）
                    var equipment = item.Split(",");
                    if (equipment[0].IsNotBlank() && equipment[1].IsNotBlank()) {
                        TechnicalServiceCommissionDto technicalServiceCommissionDto = new();
                        technicalServiceCommissionDto.Id = Guid.NewGuid().ToString("N");//这里使用自动生成Id是为了防止表单id重复导致表单错乱（因为这个列表只供查看）
                        technicalServiceCommissionDto.EquipmentName = equipment[0];//由上注释得知，第一个是设备名称

                        //已知：归属于业务员的安装设备数量 = 安装设备数量除于安装人的数量，使用 decimal.Parse是要除数要保留小数，Math.Round是为了只保留两位小数
                        var equipmentNum = decimal.Parse(equipment[1]) / oversightPeopleArray.Length;
                        technicalServiceCommissionDto.EquipmentNum = Math.Round(equipmentNum, 2);

                        //查出该设备的提成价格
                        var queryEquipmentMonovalentCommission = queryEquipmentMonovalentCommissionList.FirstOrDefault(x => x.EquipmentName == equipment[0]);
                        if (queryEquipmentMonovalentCommission != null)
                        {
                            //该车辆的提成金额 = 设备提成价格 * 归属于业务员的安装设备数量，只能同样要使用Math.Round保留两位小数
                            technicalServiceCommissionDto.EquipmentCommission = Math.Round(queryEquipmentMonovalentCommission.EquipmentMoney * technicalServiceCommissionDto.EquipmentNum, 2);
                        }

                        technicalServiceCommissionDtoList.Add(technicalServiceCommissionDto);
                    }
                }
            }
            return technicalServiceCommissionDtoList;
        }

        /// <summary>
        /// 技服提成导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<string> ExportExcel(TechnicalServiceCommissionFilters filters)
        {
            try
            {
                List<TechnicalServiceCommissionDto> technicalServiceCommissionDtoList = new();

                //目前需求只查找海南技服的安装维护单
                filters.UserNameArray = await _context.Users.Where(x => !x.IsDeleted && x.Department.Name == "广西分公司").Select(x => x.RealName).ToArrayAsync();

                if (!filters.CommissionType.IsNotBlank() || filters.CommissionType == "全部" || filters.CommissionType == "安装")
                {
                    var queryInstallDateList = await GetInstallDateList(filters);
                    technicalServiceCommissionDtoList = technicalServiceCommissionDtoList.Concat(queryInstallDateList).ToList();
                }
                if (!filters.CommissionType.IsNotBlank() || filters.CommissionType == "全部" || filters.CommissionType == "维护")
                {
                    var queryMaintenanceDateList = await GetMaintenanceDateList(filters);
                    technicalServiceCommissionDtoList = technicalServiceCommissionDtoList.Concat(queryMaintenanceDateList).ToList();
                }

                var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.OversightPeopleId);
                var usersName = "所有技服";
                if (users != null)
                {
                    usersName = users.RealName;
                }

                if (technicalServiceCommissionDtoList.Count > 0)
                {
                    DataTable dt = new();
                    dt.Columns.Add("客户名称", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("车架号", typeof(string));
                    dt.Columns.Add("安装/维护时间", typeof(string));
                    dt.Columns.Add("提成类型", typeof(string));
                    dt.Columns.Add("审核人", typeof(string));
                    dt.Columns.Add("负责人", typeof(string));
                    dt.Columns.Add("金额占比", typeof(string));
                    dt.Columns.Add("金额合计", typeof(string));

                    foreach (var ve in technicalServiceCommissionDtoList)
                    {
                        DataRow row = dt.NewRow();
                        row["客户名称"] = ve.Costomerunit;
                        row["车牌号"] = ve.CarNum;
                        row["车架号"] = ve.FrameNumber;
                        row["安装/维护时间"] = ve.InstallersOrMaintainSelectDate == null ? "" : Convert.ToDateTime(ve.InstallersOrMaintainSelectDate).ToString("yyyy-MM-dd");
                        row["提成类型"] = ve.CommissionType;
                        row["审核人"] = ve.ShCoordinate;
                        row["负责人"] = ve.OversightPeople;
                        row["金额占比"] = ve.MoneyRatio;
                        row["金额合计"] = ve.Amount;
                        dt.Rows.Add(row);
                    }
                    var fileName = "技服提成";

                    var guid = Guid.NewGuid().ToString("N");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
                    var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

                    if (flag)
                    {
                        return "导出成功" + getpath;
                    }
                    else
                    {
                        return "导出失败";
                    }
                }
                else
                {
                    return "要导的数据为空";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("UploadFiles Exception: " + ex.Message);
                return "导出失败" + ex.ToString();
            }

        }

        /// <summary>
        /// 技服提成查询安装车辆数据
        /// </summary>
        /// 注意点：不只是按照安装车辆来添加列表，如果安装人是多个，则需要将一条安装车辆数据分割成多条
        ///         如琼A11223车辆安装人是张三，李四，则安装车辆提成数据应为两条，并且提成金额，数量对半平分
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<List<TechnicalServiceCommissionDto>> GetInstallDateList(TechnicalServiceCommissionFilters filters)
        {
            var query = await QueryInstallData(filters);
            var installList = await query.AsNoTracking().ToListAsync();

            // 缓存设备单价表
            var commissionDict = await _context.EquipmentMonovalentCommission
                .Where(x => !x.IsDeleted)
                .ToDictionaryAsync(x => x.EquipmentName, x => x.EquipmentMoney);

            List<TechnicalServiceCommissionDto> result = new();

            foreach (var item in installList)
            {
                var equipmentList = GetEquipmentList(new CKSIMInfoEntity
                {
                    CKSimEquipment = item.CKSimEquipment,
                    CKSimEquipmentNumber = item.CKSimEquipmentNumber,
                    RegularAccessories = item.RegularAccessories,
                    RegularAccessoriesNumber = item.RegularAccessoriesNumber,
                    CameraAccessories = item.CameraAccessories,
                    CameraAccessoriesNumber = item.CameraAccessoriesNumber,
                    StorageAccessories = item.StorageAccessories,
                    StorageAccessoriesNumber = item.StorageAccessoriesNumber,
                    NotComputeCommissionReason = item.NotComputeCommissionReason
                });

                // 计算该车辆总提成
                decimal totalAmount = 0;
                foreach (var equipment in equipmentList)
                {
                    var parts = equipment.Split(",");
                    if (parts.Length == 2 && commissionDict.TryGetValue(parts[0], out var price))
                    {
                        if (decimal.TryParse(parts[1], out var qty))
                            totalAmount += price * qty;
                    }
                }

                // 安装人拆分
                var people = item.OversightPeople.IsBlank() ? Array.Empty<string>() : GetDisposeString(item.OversightPeople).Split(",", StringSplitOptions.RemoveEmptyEntries);
                if (people.Length == 0) continue;

                totalAmount /= people.Length;
                var ratio = Math.Round(1.0m / people.Length, 2);

                foreach (var p in people)
                {
                    if (filters.UserNameArray.Contains(p)) continue; // 过滤广西分公司技服

                    result.Add(new TechnicalServiceCommissionDto
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        InstallOrMaintainSelectId = item.Id,
                        Costomerunit = item.Costomerunit,
                        CarNum = item.CarNum,
                        FrameNumber = item.FrameNumber,
                        InstallersOrMaintainSelectDate = item.InstallersOrMaintainSelectDate,
                        CommissionType = "安装",
                        ShCoordinate = item.ShCoordinate,
                        OversightPeople = p,
                        MoneyRatio = ratio,
                        Amount = Math.Round(totalAmount, 2)
                    });
                }
            }

            // 过滤单个技服人员
            if (filters.OversightPeopleId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.OversightPeopleId);
                if (user != null)
                    result = result.Where(x => x.OversightPeople.Contains(user.RealName)).ToList();
            }

            return result;
        }

        /// <summary>
        /// 技服提成查询维护数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<List<TechnicalServiceCommissionDto>> GetMaintenanceDateList(TechnicalServiceCommissionFilters filters)
        {
            var list = await QueryHistoryMaintainData(filters);
            List<TechnicalServiceCommissionDto> result = new();

            foreach (var item in list)
            {
                List<string> people = new();
                if (item.DutyMan.IsNotBlank()) people.Add(item.DutyMan);
                if (item.WorkMan.IsNotBlank()) people.Add(item.WorkMan);
                if (item.WorkMan1.IsNotBlank()) people.Add(item.WorkMan1);
                people = people.Distinct().ToList();
                if (people.Count == 0) continue;

                decimal baseMoney = item.AbnormalType == "批量排查" ? 5m : 10m;
                decimal amount = Math.Round(baseMoney / people.Count, 2);
                decimal ratio = Math.Round(1.0m / people.Count, 2);

                foreach (var p in people)
                {
                    if (filters.UserNameArray.Contains(p)) continue;

                    result.Add(new TechnicalServiceCommissionDto
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        InstallOrMaintainSelectId = item.Id,
                        Costomerunit = item.CostomerName,
                        CarNum = item.CarNum,
                        FrameNumber = "",
                        InstallersOrMaintainSelectDate = Convert.ToDateTime(item.RecorderTime),
                        CommissionType = "维护",
                        OversightPeople = p,
                        MoneyRatio = ratio,
                        Amount = amount,
                        NotComputeCommissionReason = item.NotComputeCommissionReason
                    });
                }
            }

            if (filters.OversightPeopleId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.OversightPeopleId);
                if (user != null)
                    result = result.Where(x => x.OversightPeople.Contains(user.RealName)).ToList();
            }

            return result;
        }

        /// <summary>
        /// 返回设备列表
        /// </summary>
        /// <returns></returns>
        public List<string> GetEquipmentList(CKSIMInfoEntity cKSIMInfoEntity)
        {
            List<string> equipmentList = new();

            //这里判断设备名称跟设备数量要同时不为空并且两个的集合长度要相同，是防止脏数据导致系统出现bug
            //合理的数据存在设备名称就应该存在设备数量，同理存在设备数量就应该存在设备名称并且是一个设备名称要对应一个设备数量
            if (cKSIMInfoEntity.CKSimEquipment.IsNotBlank() && cKSIMInfoEntity.CKSimEquipmentNumber.IsNotBlank())
            {

                var cKSimEquipmentArray = GetDisposeString(cKSIMInfoEntity.CKSimEquipment).Split(",");
                var cKSimEquipmentNumberArray = GetDisposeString(cKSIMInfoEntity.CKSimEquipmentNumber).Split(",");
                if (cKSimEquipmentArray.Length == cKSimEquipmentNumberArray.Length)
                {
                    for (var i = 0; i < cKSimEquipmentArray.Length; i++)
                    {
                        var equipment = cKSimEquipmentArray[i] + "," + cKSimEquipmentNumberArray[i];
                        equipmentList.Add(equipment);
                    }
                }
            }
            if (cKSIMInfoEntity.RegularAccessories.IsNotBlank() && cKSIMInfoEntity.RegularAccessoriesNumber.IsNotBlank())
            {
                var regularAccessoriesArray = GetDisposeString(cKSIMInfoEntity.RegularAccessories).Split(",");
                var regularAccessoriesNumberArray = GetDisposeString(cKSIMInfoEntity.RegularAccessoriesNumber).Split(",");
                if (regularAccessoriesArray.Length == regularAccessoriesNumberArray.Length)
                {
                    for (var i = 0; i < regularAccessoriesArray.Length; i++)
                    {
                        var equipment = regularAccessoriesArray[i] + "," + regularAccessoriesNumberArray[i];
                        equipmentList.Add(equipment);
                    }
                }
            }
            if (cKSIMInfoEntity.CameraAccessories.IsNotBlank() && cKSIMInfoEntity.CameraAccessoriesNumber.IsNotBlank())
            {
                var cameraAccessoriesArray = GetDisposeString(cKSIMInfoEntity.CameraAccessories).Split(",");
                var cameraAccessoriesNumberArray = GetDisposeString(cKSIMInfoEntity.CameraAccessoriesNumber).Split(",");
                if (cameraAccessoriesArray.Length == cameraAccessoriesNumberArray.Length)
                {
                    for (var i = 0; i < cameraAccessoriesArray.Length; i++)
                    {
                        var equipment = cameraAccessoriesArray[i] + "," + cameraAccessoriesNumberArray[i];
                        equipmentList.Add(equipment);
                    }
                }
            }
            if (cKSIMInfoEntity.StorageAccessories.IsNotBlank() && cKSIMInfoEntity.StorageAccessoriesNumber.IsNotBlank())
            {
                var storageAccessoriesArray = GetDisposeString(cKSIMInfoEntity.StorageAccessories).Split(",");
                var storageAccessoriesNumberArray = GetDisposeString(cKSIMInfoEntity.StorageAccessoriesNumber).Split(",");
                if (storageAccessoriesArray.Length == storageAccessoriesNumberArray.Length)
                {
                    for (var i = 0; i < storageAccessoriesArray.Length; i++)
                    {
                        var equipment = storageAccessoriesArray[i] + "," + storageAccessoriesNumberArray[i];
                        equipmentList.Add(equipment);
                    }
                }
            }
            return equipmentList;
        }

        /// <summary>
        /// 技服提成对安装单进行过滤
        /// </summary>       
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<IQueryable<TechnicalServiceCommissionDto>> QueryInstallData(TechnicalServiceCommissionFilters filters)
        {
            var query = from i in _context.Install
                        join c in _context.CKSIMInfo on i.Id equals c.InstallID
                        where !i.IsDeleted && !c.IsDeleted && c.XTYNExamine == "已审核" && i.YNTechnologyScene && c.IsComputeCommission == filters.IsComputeCommission
                        select new TechnicalServiceCommissionDto
                        {
                            Id = c.Id,
                            InstallId = i.Id,
                            CarNum = c.CarNum,
                            FrameNumber = c.FrameNumber,
                            Costomerunit = i.Costomerunit,
                            InstallersOrMaintainSelectDate = c.JFCompleteTime,
                            ShCoordinate = c.ShCoordinate,
                            OversightPeople = c.InstallersPeople,
                            InstalledQuantity = i.PlanInstalledQuantity,
                            CKSimEquipment = c.CKSimEquipment,
                            CKSimEquipmentNumber = c.CKSimEquipmentNumber,
                            RegularAccessories = c.RegularAccessories,
                            RegularAccessoriesNumber = c.RegularAccessoriesNumber,
                            CameraAccessories = c.CameraAccessories,
                            CameraAccessoriesNumber = c.CameraAccessoriesNumber,
                            StorageAccessories = c.StorageAccessories,
                            StorageAccessoriesNumber = c.StorageAccessoriesNumber,
                        };

            if (filters.Costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.Costomerunit.Contains(filters.Costomerunit));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.StartInstallersOrMaintainSelectDate != null)
            {
                query = query.Where(x => x.InstallersOrMaintainSelectDate >= filters.StartInstallersOrMaintainSelectDate);
            }
            else //为空时默认查询今年第一天以后的数据，防止数据量过大卡死
            {
                var date = DateTime.Now;
                var startInstallersOrMaintainSelectDate = GetCurMonthFirstDay(date.Year.ToString(), date.Month.ToString());
                query = query.Where(x => x.InstallersOrMaintainSelectDate >= startInstallersOrMaintainSelectDate);
            }
            if (filters.EndInstallersOrMaintainSelectDate != null)
            {
                var endInstallersOrMaintainSelectDate = filters.EndInstallersOrMaintainSelectDate?.AddDays(1).AddSeconds(-1);

                query = query.Where(x => x.InstallersOrMaintainSelectDate <= endInstallersOrMaintainSelectDate);
            }
            else//为空时默认查询到今年最后一天之前的数据，防止数据量过大卡死
            {
                var date = DateTime.Now;
                var endInstallersOrMaintainSelectDate = GetCurMonthLastDay(date.Year.ToString(), date.Month.ToString());
                query = query.Where(x => x.InstallersOrMaintainSelectDate <= endInstallersOrMaintainSelectDate);
            }
            if (filters.FrameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.FrameNumber));
            }
            if (filters.ShCoordinateId.IsNotBlank())
            {
                var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.ShCoordinateId);
                if (users != null)
                {
                    query = query.Where(x => x.ShCoordinate.Contains(users.RealName));
                }
            }

            return query;
        }

        /// <summary>
        /// 技服提成对历史维护单进行过滤
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<List<HistoryMaintainDataEntity>> QueryHistoryMaintainData(TechnicalServiceCommissionFilters filters)
        {
            var now = DateTime.Now;
            var startDate = filters.StartInstallersOrMaintainSelectDate ?? new DateTime(now.Year, now.Month, 1);
            var endDate = filters.EndInstallersOrMaintainSelectDate ??
                          new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month), 23, 59, 59);

            endDate = endDate.AddDays(1).AddSeconds(-1);

            string startStr = startDate.ToString("yyyy-MM-dd HH:mm:ss");
            string endStr = endDate.ToString("yyyy-MM-dd HH:mm:ss");

            var query = _context.HistoryMaintainData
                .Where(item => !item.IsDeleted 
                && item.IsComputeCommission == filters.IsComputeCommission 
                && !string.IsNullOrEmpty(item.RecorderTime)
                && string.Compare(item.RecorderTime, startStr) >= 0
                && string.Compare(item.RecorderTime, endStr) <= 0);


            if (filters.Costomerunit.IsNotBlank())
                query = query.Where(x => x.CostomerName.Contains(filters.Costomerunit));
            if (filters.CarNum.IsNotBlank())
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            if (filters.FrameNumber.IsNotBlank() || filters.ShCoordinateId.IsNotBlank())
                query = query.Where(x => x.Id == "0");
            if (filters.ShCoordinateId.IsNotBlank())
                query = query.Where(x => x.Id == "0");

            return await query.AsNoTracking().ToListAsync();
        }

        /// <summary>
        /// 设备提成分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<TechnicalServiceCommissionDto>> GetEquipmentCommissionDateAsync(TechnicalServiceCommissionFilters filters)
        {

            var query = _context.EquipmentMonovalentCommission.Where(x => !x.IsDeleted);

            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentName.Contains(filters.EquipmentName));
            }
            if (filters.EquipmentType.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentType.Contains(filters.EquipmentType));
            }

            var queryEquipmentMonovalentCommissionList = await query.ToListAsync();

            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryEquipmentMonovalentCommissionList = queryEquipmentMonovalentCommissionList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryEquipmentMonovalentCommissionList = queryEquipmentMonovalentCommissionList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                }
            }
            else
            {
                queryEquipmentMonovalentCommissionList = queryEquipmentMonovalentCommissionList.OrderByDescending(x => x.CreateDateTime).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryEquipmentMonovalentCommissionList.Select(x => new TechnicalServiceCommissionDto
            {
                Id = x.Id,
                Creator = x.Creator,
                Updater = x.Updater,
                EquipmentName = x.EquipmentName,
                EquipmentCommission = x.EquipmentMoney,
                EquipmentType = x.EquipmentType
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<TechnicalServiceCommissionDto>
            {
                rows = queryList.ToList(),
                records = queryEquipmentMonovalentCommissionList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 设备提成删除数据
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id, string userName)
        {
            var query = await _context.EquipmentMonovalentCommission.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 设备提成编辑页面数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<TechnicalServiceCommissionDto> EditEquipmentCommission(string id)
        {
            var query = await _context.EquipmentMonovalentCommission.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            TechnicalServiceCommissionDto technicalServiceCommissionDto = new();

            if (query != null)
            {
                technicalServiceCommissionDto.Id = id;
                technicalServiceCommissionDto.EquipmentName = query.EquipmentName;
                technicalServiceCommissionDto.EquipmentCommission = query.EquipmentMoney;
                technicalServiceCommissionDto.EquipmentType = query.EquipmentType;
            }
            return technicalServiceCommissionDto;
        }

        /// <summary>
        /// 判断设备名称是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <returns></returns>
        public async Task<bool> IsExistEquipmentName(string equipmentName)
        {
            var query = await _context.EquipmentMonovalentCommission.FirstOrDefaultAsync(x => !x.IsDeleted && x.EquipmentName == equipmentName);
            if(query != null)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 设备提成添加操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddEquipmentCommissionDate(TechnicalServiceCommissionFilters filters)
        {
            EquipmentMonovalentCommissionEntity equipmentMonovalentCommissionEntity = new();
            equipmentMonovalentCommissionEntity.Init();
            equipmentMonovalentCommissionEntity.Creator = filters.UserName;
            filters.EquipmentName = filters.EquipmentName.Trim();//去除前后空格
            filters.EquipmentName = filters.EquipmentName.Replace("(", "（");//将英文括号转化为中文括号
            filters.EquipmentName = filters.EquipmentName.Replace(")", "）");//将英文括号转化为中文括号
            equipmentMonovalentCommissionEntity.EquipmentName = filters.EquipmentName;
            equipmentMonovalentCommissionEntity.EquipmentType = filters.EquipmentType;
            equipmentMonovalentCommissionEntity.EquipmentMoney = filters.EquipmentCommission;

            _context.EquipmentMonovalentCommission.Add(equipmentMonovalentCommissionEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 设备提成编辑操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditEquipmentCommissionDate(TechnicalServiceCommissionFilters filters)
        {
            var query = await _context.EquipmentMonovalentCommission.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
            if (query != null)
            {
                query.Updater = filters.UserName;
                query.UpdateTime = DateTime.Now;
                filters.EquipmentName = filters.EquipmentName.Trim();//去除前后空格
                filters.EquipmentName = filters.EquipmentName.Replace("(", "（");//将英文括号转化为中文括号
                filters.EquipmentName = filters.EquipmentName.Replace(")", "）");//将英文括号转化为中文括号
                query.EquipmentName = filters.EquipmentName;
                query.EquipmentType = filters.EquipmentType;
                query.EquipmentMoney = filters.EquipmentCommission;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回指定年月的第一天
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="mon">月份</param>
        /// <returns></returns>
        public static DateTime GetCurMonthFirstDay(string year, string mon)
        {
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day);  // 返回指定当前月份的第一天
        }

        /// <summary>
        /// 返回指定年月的最后一天
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="mon">月份</param>
        /// <returns></returns>
        public static DateTime GetCurMonthLastDay(string year, string mon)
        {
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01 23:59:59");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day).AddMonths(1).AddDays(-1);  // 返回指定当前月份的最后一天
        }

        /// <summary>
        /// 返回要处理特殊符号后的字符串
        /// </summary>
        /// <param name="str">要处理的字符串</param>
        /// <returns></returns>
        public static string GetDisposeString(string str)
        {
            str = str.Replace(" ", ""); //去除空格

            str = str.Replace("\n", "");//去除换行
            str = str.Replace("(", "（");//将英文括号转化为中文括号
            str = str.Replace(")", "）");//将英文括号转化为中文括号

            string pattern = "[.、。，]+";
            Regex regex = new(pattern);
            str = regex.Replace(str, ",");//将.、。，符号转为逗号

            if (str.EndsWith(","))
            {
                // 移除结尾的逗号
                str = str.TrimEnd(',');
            }

            if (str.StartsWith(","))
            {
                // 移除开头的逗号
                str = str.TrimStart(',');
            }

            return str;
        }
    }
}
