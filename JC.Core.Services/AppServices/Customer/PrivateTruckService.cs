using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Jcts.Core.Infrastructure.Utilities;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    /// <summary>
    /// 个人货车接口实现
    /// </summary>
    public class PrivateTruckService : IPrivateTruckService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISysService _sysService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public PrivateTruckService(MySQLContext context, IMapper mapper, ISysService sysService)
        {
            _context = context;
            _mapper = mapper;
            _sysService = sysService;
        }

        /// <summary>
        /// 查看列表
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <param name="power">是否拥有权限</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> SearchAsync(PrivateTruckFilters filters, bool power)
        {
            IQueryable<BasicInformationEntity> query = QueryCustomerArchives(filters, power);
            var currentTime = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";

            var queryBasicInformationList = await query.ToListAsync();
            var idArray = queryBasicInformationList.Select(x => x.Id).ToArray();
            var gpsRenewalProveList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && x.GeneratedState == "已生成" && idArray.Contains(x.BasicInformationId)).ToListAsync();
            var gpsRenewalProveGroupByList = gpsRenewalProveList.OrderByDescending(x => x.ServeValidLastDate).GroupBy(x => x.BasicInformationId).Select(g => g.First()).ToList();

            var queryList = (from b in queryBasicInformationList
                             join a in gpsRenewalProveGroupByList on b.Id equals a.BasicInformationId into gj
                             from x in gj.DefaultIfEmpty()
                             select new BasicInformationDto()
                             {
                                 Id = b.Id,
                                 UseState = b.UseState,
                                 LastPayDate = b.LastPayDate,
                                 NextTimePayDate = b.NextTimePayDate,
                                 CostomerType = b.CostomerType,
                                 CostomerUnit = b.CostomerUnit,
                                 CarNum = b.CarNum,
                                 TerminalID = b.TerminalID,
                                 ContactMode = b.ContactMode,
                                 FollowState = b.UseState == "在网" ? ((b.NextFollowTime < DateTime.Parse(currentTime) || b.NextFollowTime == null) ? "超期" : "未超期") : b.UseState,
                                 EndCertifyTime = b.EndCertifyTime,
                                 EndFollowTime = b.EndFollowTime,
                                 NextFollowTime = b.NextFollowTime,
                                 LicenseExpirationTime = b.LicenseExpirationTime,
                                 BelongingBusiness = b.BelongingBusiness,
                                 ServeValidLastDate = x?.ServeValidLastDate
                             }).ToList();

            var privateTruckChangeContent = await _context.PrivateTruckChangeContent.ToListAsync();

            //对跟进情况进行过滤
            if (filters.FollowRecord.IsNotBlank())
            {
                privateTruckChangeContent = privateTruckChangeContent.Where(x => x.ModifiedContent.Contains(filters.FollowRecord)).ToList();

                var basicInformationIdArray = privateTruckChangeContent.Select(x => x.BasicInformationId).ToArray();

                queryList = queryList.Where(x => basicInformationIdArray.Contains(x.Id)).ToList();
            }


            if (filters.sidx.IsNotBlank())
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
            else
            {
                queryList = queryList.OrderByDescending(x => x.CreateDateTime).ToList();
            }

            var data = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();

            var carNumArray = data.Select(x => x.CarNum).ToArray();

            //查询一站式表数据（用于查询该辆车历史是否有购买过一站式服务）
            var oneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum)).ToListAsync();
            var oneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();

            foreach (var basicInformation in data)
            {
                basicInformation.FollowRecord = privateTruckChangeContent.Where(x => x.BasicInformationId == basicInformation.Id).OrderByDescending(c => c.CreateDateTime).Select(x => x.ModifiedContent).Skip(0).Take(3).Join("") ?? "";
                basicInformation.FollowRecordExt = basicInformation.FollowRecord.Length > 10 ? basicInformation.FollowRecord[..10] + "..." : basicInformation.FollowRecord;

                var oneStopAnnualAudit = oneStopAnnualAuditList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (oneStopAnnualAudit != null)
                {
                    basicInformation.BuyOneStopRecord += "年审,";
                }
                var oneStopAnnualDetection = oneStopAnnualDetectionList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (oneStopAnnualDetection != null)
                {
                    basicInformation.BuyOneStopRecord += "年检,";
                }
                var oneStopBusinessLicense = oneStopBusinessLicenseList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (oneStopBusinessLicense != null)
                {
                    basicInformation.BuyOneStopRecord += "工商营业执照,";
                }
                var oneStopinSurancePurchaseTypes = oneStopinSurancePurchaseTypesList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (oneStopinSurancePurchaseTypes != null)
                {
                    basicInformation.BuyOneStopRecord += "保险,";
                }
                var oneStopTransfer = oneStopTransferList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if (oneStopTransfer != null)
                {
                    basicInformation.BuyOneStopRecord += "过户,";
                }

                if (basicInformation.BuyOneStopRecord != null)
                {
                    basicInformation.BuyOneStopRecord = basicInformation.BuyOneStopRecord.Substring(0, basicInformation.BuyOneStopRecord.LastIndexOf(","));
                }
            }

            return new PagedResult<BasicInformationDto>
            {
                rows = data,
                records = queryList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ExportExcel(PrivateTruckFilters filters)
        {
            var queryList =await QueryCustomerArchives(filters, true).ToListAsync();

            var privateTruckChangeContent = await _context.PrivateTruckChangeContent.ToListAsync();

            var currentTime = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";

            //对跟进情况进行过滤
            if (filters.FollowRecord.IsNotBlank())
            {
                privateTruckChangeContent = privateTruckChangeContent.Where(x => x.ModifiedContent.Contains(filters.FollowRecord)).ToList();

                var basicInformationIdArray = privateTruckChangeContent.Select(x => x.BasicInformationId).ToArray();

                queryList = queryList.Where(x => basicInformationIdArray.Contains(x.Id)).ToList();
            }

            int count = 0;

            var data = queryList.Select(x => new BasicInformationDto
            {
                NextTimePayDate = x.NextTimePayDate,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ContactMode = x.ContactMode,
                FollowState = x.UseState == "在网" ? ((x.NextFollowTime < DateTime.Parse(currentTime) || x.NextFollowTime == null) ? "超期" : "未超期") : x.UseState,
            }).ToList();

            DataTable dt = new();
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("车主联系电话", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("跟进状态", typeof(string));

            foreach (var ve in data)
            {
                DataRow row = dt.NewRow();
                row["客户名称"] = ve.CostomerUnit;
                row["车牌号"] = ve.CarNum;
                row["车载号"] = ve.TerminalID;
                row["车主联系电话"] = ve.ContactMode;
                row["下次缴费时间"] = ve.NextTimePayDate;
                row["跟进状态"] = ve.FollowState;
                dt.Rows.Add(row);
            }
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "个人货车表.xls";
            ExcelHelper eh = new(path);
            var sheetname = "个人货车";
            count = eh.DataTableToExcel(dt, sheetname, true, "A2:F2");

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
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PrivateTruckFollowDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<BasicInformationEntity, PrivateTruckFollowDto>(entity);

            var privateTruckChangeContent = _context.PrivateTruckChangeContent.Where(a => a.BasicInformationId == id).OrderByDescending(x => x.CreateDateTime);

            int i = 0;
            privateTruckChangeContent.ForEach(item =>
            {
                i++;
                if (i <= 3)
                    dto.FollowRecord += item.ModifiedContent;
                dto.AllFollowRecord += item.ModifiedContent;
            });

            CXCarFilter filters = new();
            filters.CarNum = dto.CarNum;
            filters.TerminalId = dto.TerminalID;
            filters.page = 1;
            filters.rows = 15;
            var result = await _sysService.GetCarInfo(filters);
            if (result.rows.Any())
            {
                dto.AbnormalDate = result.rows[0].AbnormalDate;
            }

            return dto;
        }

        /// <summary>
        /// 查询批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        public async Task<PrivateTruckFollowDto> FindBatchFollowAsync(string[] batchFollowIdArrays)
        {
            string batchFollowTerminalID = "", batchFollowCarNum = "";

            var entity = await _context.BasicInformation.Where(u => batchFollowIdArrays.Contains(u.Id)).ToListAsync();

            foreach (var item in entity)
            {
                batchFollowCarNum = item.CarNum + ","+ batchFollowCarNum;
                batchFollowTerminalID = item.TerminalID + "," + batchFollowTerminalID;
            }

            var ptfd = new PrivateTruckFollowDto()
            {
                UseState="在网",
                BatchFollowCarNum = batchFollowCarNum.Remove(batchFollowCarNum.LastIndexOf(","), 1),
                BatchFollowTerminalID = batchFollowTerminalID.Remove(batchFollowTerminalID.LastIndexOf(","), 1),
                BatchFollowIdArrays = batchFollowIdArrays,
            };

            return ptfd;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryCustomerArchives(PrivateTruckFilters filters, bool power)
        {
            //获取当前年份
            var dateTimeYear = DateTime.Now.Year.ToString();
            //获取当前月份
            var dateTimeMonth = DateTime.Now.Month.ToString();

            DateTime AssemblDate = Convert.ToDateTime(dateTimeYear + "-" + dateTimeMonth + "-" + "01");  // 组装当前年月份
            var dateTime = AssemblDate.AddDays(1 - AssemblDate.Day);  // 返回指定当前月份的第一天

            //只取当前月1号之前的数据
            var query = _context.BasicInformation.Where(item => !item.IsDeleted && item.CarType == "个人车辆" && item.UseState != "退网" && item.InstallDate < dateTime);
            var currentTime = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";

            if (filters.Filter.IsNotBlank())
            {
                if (filters.Filter == "0")
                {
                    query = query.Where(x => (x.NextFollowTime < DateTime.Parse(currentTime) || x.NextFollowTime == null) && x.UseState == "在网");
                }
                else if (filters.Filter == "1")
                {
                    var after3MonthsTime = DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd") + " 00:00:00";
                    query = query.Where(x => x.NextTimePayDate > DateTime.Parse(currentTime) && x.NextTimePayDate <= DateTime.Parse(after3MonthsTime) && x.UseState == "在网");
                }
                else if (filters.Filter == "2")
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
                if (filters.CostomerType.IsNotBlank())
                {
                    query = query.Where(x => x.CarNum != null && x.CostomerType == filters.CostomerType);
                }

                if (filters.TerminalID.IsNotBlank())
                {
                    query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
                }

                if (filters.ContactMode.IsNotBlank())
                {
                    query = query.Where(x => x.ContactMode != null && x.ContactMode.Contains(filters.ContactMode));
                }

                if (filters.CostomerUnit.IsNotBlank())
                {
                    query = query.Where(x => x.CostomerUnit != null && x.CostomerUnit.Contains(filters.CostomerUnit));
                }

                if (filters.NextTimePayDateStart != null)
                {
                    query = query.Where(x => x.NextTimePayDate.Value >= filters.NextTimePayDateStart);
                }
                if (filters.NextTimePayDateEnd != null)
                {
                    query = query.Where(x => x.NextTimePayDate.Value <= filters.NextTimePayDateEnd);
                }

                if (filters.EndFollowTimeStart != null)
                {
                    query = query.Where(x => x.EndFollowTime.Value >= filters.EndFollowTimeStart);
                }
                if (filters.EndFollowTimeEnd != null)
                {
                    query = query.Where(x => x.EndFollowTime.Value <= DateTime.Parse(filters.EndFollowTimeEnd.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
                }

                if (filters.NextFollowTimeStart != null)
                {
                    query = query.Where(x => x.NextFollowTime.Value >= filters.NextFollowTimeStart);
                }
                if (filters.NextFollowTimeEnd != null)
                {
                    query = query.Where(x => x.NextFollowTime.Value <= filters.NextFollowTimeEnd);
                }

                if (filters.LicenseExpirationTimeStart != null)
                {
                    query = query.Where(x => x.LicenseExpirationTime.Value >= filters.LicenseExpirationTimeStart);
                }
                if (filters.LicenseExpirationTimeEnd != null)
                {
                    query = query.Where(x => x.LicenseExpirationTime.Value <= filters.LicenseExpirationTimeEnd);
                }

                if (filters.FollowState.IsNotBlank())
                {
                    if (filters.FollowState == "超期")
                    {
                        query = query.Where(x => (x.NextFollowTime < DateTime.Parse(currentTime) || x.NextFollowTime == null) && x.UseState == "在网");
                    }
                    else if (filters.FollowState == "未超期")
                    {
                        query = query.Where(x => x.NextFollowTime >= DateTime.Parse(currentTime) && x.UseState == "在网");
                    }
                }
            }
            else
            {
                if (filters.ContactMode.IsBlank() && filters.TerminalID.IsBlank() && filters.CarNum.IsBlank())
                {
                    query = query.Where(x => x.Id == null);
                }
                else
                {
                    if (filters.CarNum.IsNotBlank())
                    {
                        query = query.Where(x => x.CarNum != null && x.CarNum == filters.CarNum);
                    }

                    if (filters.TerminalID.IsNotBlank())
                    {
                        query = query.Where(x => x.TerminalID == filters.TerminalID);
                    }

                    if (filters.ContactMode.IsNotBlank())
                    {
                        query = query.Where(x => x.ContactMode == filters.ContactMode);
                    }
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
                    string modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " " + dto.FollowCondition + Environment.NewLine;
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

                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == dto.Id);
                if (basicInformation != null)
                {
                    if(basicInformation.UseState != dto.UseState)
                    {
                        basicInformation.ModifiedContents = " 【" + DateTime.Now + "|" + dto.Updater + "|原使用状态：" + basicInformation.UseState + "|新使用状态：" + dto.UseState + "】" + "\n" + basicInformation.ModifiedContents;
                        basicInformation.UseStateUpdateDate = DateTime.Now;
                    }
                    basicInformation.ContactMode = dto.ContactMode;
                    basicInformation.NextFollowTime = dto.NextFollowTime;
                    basicInformation.LicenseExpirationTime = dto.LicenseExpirationTime;
                    basicInformation.UseState = dto.UseState;
                    basicInformation.Updater = dto.Updater;
                    basicInformation.UpdateTime = DateTime.Now;
                    basicInformation.EndFollowTime = DateTime.Now;
                    basicInformation.MoveCompany = dto.MoveCompany;

                    _context.BasicInformation.Update(basicInformation);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        public async Task<bool> StorageBatchFollowData(PrivateTruckFollowDto dto)
        {
            var boolFlag = false;
            var currentTime = DateTime.Now;
            List<PrivateTruckChangeContentEntity> privateTruckChangeContentEntityList = new();

            using (var transaction = _context.Database.BeginTransaction())
            {
                if (dto.FollowCondition != null)
                {
                    string modifiedContent = currentTime.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " " + dto.FollowCondition + Environment.NewLine;
                   
                    foreach(var item in dto.BatchFollowIdArrays)
                    {
                        PrivateTruckChangeContentEntity privatetruckchangecontentEntity = new()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            BasicInformationId = item,
                            Creator = dto.Updater,
                            CreateDateTime = currentTime,
                            ModifiedContent = modifiedContent
                        };
                        privateTruckChangeContentEntityList.Add(privatetruckchangecontentEntity);
                    }
                    _context.PrivateTruckChangeContent.AddRange(privateTruckChangeContentEntityList);
                }

                var queryBasicInformationList = await _context.BasicInformation.Where(x => dto.BatchFollowIdArrays.Contains(x.Id)).ToListAsync();
                if (queryBasicInformationList.Count>0)
                {
                    foreach (var item in queryBasicInformationList)
                    {
                        if (item.UseState != dto.UseState)
                        {
                            item.ModifiedContents = " 【" + DateTime.Now + "|" + dto.Updater + "|原使用状态：" + item.UseState + "|新使用状态：" + dto.UseState + "】" + "\n" + item.ModifiedContents;
                            item.UseStateUpdateDate = DateTime.Now;
                        }
                        item.NextFollowTime = dto.NextFollowTime;
                        item.UseState = dto.UseState;
                        item.Updater = dto.Updater;
                        item.UpdateTime = currentTime;
                        item.EndFollowTime = currentTime;
                        item.MoveCompany = dto.MoveCompany;
                        item.ContactMode = dto.ContactMode;
                    }
                    _context.BasicInformation.UpdateRange(queryBasicInformationList);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 各类个人货车各类状态数量
        /// </summary>        
        /// <param name="costomerType">客户类型</param>
        /// <returns></returns>
        public async Task<string> TruckCategoryCount(string costomerType)
        {
            var allTruck = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆" && x.UseState != "退网").ToListAsync(); //所有个人车辆
            if (costomerType.IsNotBlank())
            {
                allTruck = allTruck.Where(x => x.CarNum != null && x.CostomerType == costomerType).ToList();
            }
            var allTruckCount = allTruck.Count;
            var exceedCount = allTruck.Where(x => x.UseState == "在网" && (x.NextFollowTime < DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")) || x.NextFollowTime == null)).Count(); //超期未跟进数量
            var willThreeMonthCount = allTruck.Where(x => x.UseState == "在网" && x.NextTimePayDate > DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")) && x.NextTimePayDate <= DateTime.Parse(DateTime.Now.AddMonths(3).ToString("yyyy-MM-dd"))).Count(); // 近三月到期数量
            var quitCount = allTruck.Where(x => x.UseState == "退网").Count(); //退网数量

            return allTruckCount.ToString() + ";" + exceedCount.ToString() + ";" + willThreeMonthCount.ToString() + ";" + quitCount.ToString();
        }
    }
}