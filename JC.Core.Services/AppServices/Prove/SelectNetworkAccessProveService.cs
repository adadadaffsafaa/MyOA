using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Prove
{
    public class SelectNetworkAccessProveService : ISelectNetworkAccessProveService
    {
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public SelectNetworkAccessProveService(MySQLContext context, IDataCacheService dataCacheService)
        {
            _context = context;
            _dataCacheService = dataCacheService;
        }

        /// <summary>
        /// 入网证明分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<NetworkAccessProveDto>> SearchAsync(NetworkAccessProveFiters filters)
        {
            var queryNetworkAccessProveList =await GetNetworkAccessProveDto(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryNetworkAccessProveList.Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<NetworkAccessProveDto>
            {
                rows = queryList.ToList(),
                records = queryNetworkAccessProveList.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询条件</param>
        public async Task<string> ExportAsync(NetworkAccessProveFiters filters)
        {
            var queryNetworkAccessProveList = await GetNetworkAccessProveDto(filters);
            if (queryNetworkAccessProveList.Count > 0)
            {
                DataTable dt = new();
                dt.Columns.Add("证明类型", typeof(string));
                dt.Columns.Add("入网编号", typeof(string));
                dt.Columns.Add("客户名称", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("SIM卡号", typeof(string));
                dt.Columns.Add("车架号", typeof(string));
                dt.Columns.Add("开出时间", typeof(string));
                dt.Columns.Add("所属业务员", typeof(string));

                foreach (var item in queryNetworkAccessProveList)
                {
                    DataRow row = dt.NewRow();
                    row["证明类型"] = item.NetworkAccessProveType;
                    row["入网编号"] = item.ProveNumber;
                    row["客户名称"] = item.CarOwner;
                    row["车牌号"] = item.CarNum;
                    row["车载号"] = item.TerminalID;
                    row["SIM卡号"] = item.SimCardNumber;
                    row["车架号"] = item.FrameNumber;
                    row["开出时间"] = item.PrintedTime?.ToString("yyyy-MM-dd");
                    row["所属业务员"] = item.BelongingBusiness;
                    dt.Rows.Add(row);
                }

                var fileName = "入网证明";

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

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private async Task<List<NetworkAccessProveDto>> GetNetworkAccessProveDto(NetworkAccessProveFiters filters)
        {

            var queryGpsNetworkAccessProve = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted); //GPS入网数据
            var queryIntelligentVideoNetworkAccessProve = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted); //智能视频入网数据

            if (filters.CarOwner.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
            }
            if (filters.HandleState.IsNotBlank() && filters.HandleState != "全部")
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.HandleState == filters.HandleState);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.HandleState == filters.HandleState);
            }
            if (filters.NetworkAccessProveType.IsNotBlank() && filters.NetworkAccessProveType != "全部")
            {
                if (filters.NetworkAccessProveType == "GPS入网证明")
                {
                    queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Id == "0");
                }
                else if (filters.NetworkAccessProveType == "智能视频入网证明")
                {
                    queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.Id == "0");
                }
            }
            if (filters.StartCreateDateTime != null)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();

                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.Creator == userName);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Creator == userName);
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CarNum.Contains(filters.CarNum));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }
            //查询当前小组的数据
            if (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }

            var queryGpsNetworkAccessProveList = await (from g in queryGpsNetworkAccessProve
                                                        select new NetworkAccessProveDto
                                                        {
                                                            Id = g.Id,
                                                            ProveNumber = g.ProveNumber,
                                                            CarOwner = g.CarOwner,
                                                            CarNum = g.CarNum,
                                                            TerminalID = g.TerminalID,
                                                            FrameNumber = g.FrameNumber,
                                                            SimCardNumber = g.SimCardNumber,
                                                            HandleState = g.HandleState,
                                                            Creator = g.Creator,
                                                            CreateDateTime = g.CreateDateTime,
                                                            NetworkAccessProveType = "GPS入网证明",
                                                            BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                            Printed = g.Printed,
                                                            PrintedTime = g.PrintedTime,
                                                            BelongingBusiness = g.BelongingBusiness,
                                                            ProveType = g.ProveType,
                                                        }).ToListAsync();

            var queryIntelligentVideoNetworkAccessProveList = await (from g in queryIntelligentVideoNetworkAccessProve
                                                                     select new NetworkAccessProveDto
                                                                     {
                                                                         Id = g.Id,
                                                                         ProveNumber = g.ProveNumber,
                                                                         CarOwner = g.CarOwner,
                                                                         CarNum = g.CarNum,
                                                                         TerminalID = g.TerminalID,
                                                                         FrameNumber = g.FrameNumber,
                                                                         SimCardNumber = "",
                                                                         HandleState = g.HandleState,
                                                                         Creator = g.Creator,
                                                                         CreateDateTime = g.CreateDateTime,
                                                                         NetworkAccessProveType = "智能视频入网证明",
                                                                         BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                                         Printed = g.Printed,
                                                                         PrintedTime = g.PrintedTime,
                                                                         BelongingBusiness = g.BelongingBusiness,
                                                                         ProveType = g.ProveType,
                                                                     }).ToListAsync();

            var queryNetworkAccessProveList =queryGpsNetworkAccessProveList.Concat(queryIntelligentVideoNetworkAccessProveList).ToList();

            var queryList = queryNetworkAccessProveList.OrderByDescending(x => x.ProveNumber).ToList();

            return queryList;
        }

        /// <summary>
        /// GPS证明报废
        /// </summary>
        /// <param name="id"></param>
        /// <param name="remarks"></param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> ScrapGPSNetworkAccessProveAsync(string id, string remarks, string userName)
        {
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.Remarks += "\n" + "在" + DateTime.Now + userName + "将状态由" + query.HandleState + "更改为报废,报废理由为：" + remarks;
                query.HandleState = "作废";
                query.ProveType = "作废单";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 智能视频证明报废
        /// </summary>
        /// <param name="id"></param>
        /// <param name="remarks"></param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> ScrapIntelligentVideoNetworkAccessProveAsync(string id, string remarks, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.Remarks += "\n"+ "在" + DateTime.Now + userName + "将状态由" + query.HandleState + "更改为报废,报废理由为：" + remarks;
                query.HandleState = "作废";
                query.ProveType = "作废单";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回GPS证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<NetworkAccessProveDto> GetGPSNetworkAccessProve(string id)
        {
            NetworkAccessProveDto dto = new();
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                dto.Id = query.Id;
                dto.CarOwner = query.CarOwner;
                dto.Contacts = query.Contacts;
                dto.ContactPhone = query.ContactPhone;
                dto.CarNum = query.CarNum;
                dto.CarNumExt = query.CarNum;
                dto.TerminalID = query.TerminalID;
                dto.CarType = query.CarType;
                dto.CarTypeExt = query.CarType;
                dto.CarBrand = query.CarBrand;
                dto.CarModel = query.CarModel;
                dto.FrameNumber = query.FrameNumber;
                dto.QuasiTractionTotalMass = query.QuasiTractionTotalMass;
                dto.ApprovedLoadCapacity = query.ApprovedLoadCapacity;
                dto.VehicleTerminalModel = query.VehicleTerminalModel;
                dto.VehicleTerminalModelExt = query.VehicleTerminalModel;
                dto.ApprovedPassengerCapacity = query.ApprovedPassengerCapacity;
                dto.ProduceFactory = query.ProduceFactory;
                dto.AnnouncementBatch = query.AnnouncementBatch;
                dto.GpsDeviceType = query.GpsDeviceType;
                dto.GpsDeviceMode = query.GpsDeviceMode;
                dto.SimCardNumber = query.SimCardNumber;
                dto.EquipmentName = query.EquipmentName;
                dto.NetworkAccessDate = query.NetworkAccessDate;
                dto.HandledBy = query.HandledBy.IsNotBlank() ? query.HandledBy : "林先业";
                dto.HandledByPhone = query.HandledByPhone.IsNotBlank() ? query.HandledByPhone : "0898-66669549";
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.ProveNumber = query.ProveNumber;
                dto.Remarks = query.Remarks;
                dto.HandleState = query.HandleState;
                dto.Printed = query.Printed;
                dto.PrintedTime = query.PrintedTime;
            }

            return dto;
        }

        /// <summary>
        /// 返回智能视频证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<NetworkAccessProveDto> GetIntelligentVideoNetworkAccessProve(string id)
        {
            NetworkAccessProveDto dto = new();
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null)
            {
                dto.Id = query.Id;
                dto.Printed = query.Printed;
                dto.PrintedTime = query.PrintedTime;
                dto.CarOwner = query.CarOwner;
                dto.Contacts = query.Contacts;
                dto.ContactPhone = query.ContactPhone;
                dto.CarNum = query.CarNum;
                dto.CarNumExt = query.CarNum;
                dto.TerminalID = query.TerminalID;
                dto.FrameNumber = query.FrameNumber;
                dto.EquipmentName = query.EquipmentName;
                dto.MonitoringDeviceModel = query.MonitoringDeviceModel;
                dto.MonitoringDeviceModelExt = query.MonitoringDeviceModel;
                dto.Manufacturer = query.Manufacturer;
                dto.AnnouncementBatch = query.AnnouncementBatch;
                dto.NetworkAccessDate = query.NetworkAccessDate;
                dto.CameraNum = query.CameraNum;
                dto.HandleState = query.HandleState;
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.BelongingBusinessExt = query.BelongingBusiness;
                dto.BelongingBusinessId = query.BelongingBusinessId;
                dto.ProveNumber = query.ProveNumber;
                dto.Remarks = query.Remarks;
            }
            return dto;
        }

        /// <summary>
        /// 编辑GPS入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditGPSNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName)
        {
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null && data != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.CarNum = data.CarNum;
                query.TerminalID = data.TerminalID;
                query.FrameNumber = data.FrameNumber;
                query.SimCardNumber = data.SimCardNumber;
                query.EquipmentName = data.EquipmentName;
                query.NetworkAccessDate = data.NetworkAccessDate;
                query.CarOwner = data.CarOwner;
                query.Contacts = data.Contacts;
                query.ContactPhone = data.ContactPhone;
                query.CarType = data.CarType;
                query.CarBrand = data.CarBrand;
                query.CarModel = data.CarModel;
                query.QuasiTractionTotalMass = data.QuasiTractionTotalMass;
                query.ApprovedLoadCapacity = data.ApprovedLoadCapacity;
                query.ApprovedPassengerCapacity = data.ApprovedPassengerCapacity;
                query.VehicleTerminalModel = data.VehicleTerminalModel;
                query.ProduceFactory = data.ProduceFactory;
                query.AnnouncementBatch = data.AnnouncementBatch;
                query.GpsDeviceType = data.GpsDeviceType;
                query.GpsDeviceMode = data.GpsDeviceMode;
                query.HandledBy = data.HandledBy;
                query.HandledByPhone = data.HandledByPhone;
                query.Remarks = data.Remarks;

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 编辑智能视频入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditIntelligentNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null && data != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.CarNum = data.CarNum;
                query.NetworkAccessDate = data.NetworkAccessDate;
                query.BelongingBusiness = data.BelongingBusiness;
                query.BelongingBusinessId = data.BelongingBusinessId;
                query.FrameNumber = data.FrameNumber;
                query.EquipmentName = data.EquipmentName;
                query.CarOwner = data.CarOwner;
                query.Contacts = data.Contacts;
                query.ContactPhone = data.ContactPhone;
                query.MonitoringDeviceModel = data.MonitoringDeviceModel;
                query.Manufacturer = data.Manufacturer;
                query.AnnouncementBatch = data.AnnouncementBatch;
                query.CameraNum = data.CameraNum;
                query.Remarks = data.Remarks;

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 返回基础资料车辆信息
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        public async Task<List<NetworkAccessProveDto>> GetCarNumData(string q)
        {
            List<NetworkAccessProveDto> dtoList = new();

            var query = _context.BasicInformation.Where(x => !x.IsDeleted);

            if (q.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(q) || x.TerminalID.Contains(q));
            }

            var skip = Math.Max((1 - 1) * 15, 0);

            var queryList = await query.Skip(skip).Take(15).ToListAsync();

            foreach (var item in queryList)
            {
                NetworkAccessProveDto dto = new();
                dto.Id = item.Id;
                dto.CarNumAndTerminalID = item.CarNum + "(" + item.TerminalID + ")";
                dto.TerminalID = item.TerminalID;
                dto.FrameNumber = item.FrameNumber;
                dto.SimCardNumber = item.SimID;
                dto.EquipmentName = item.EquipmentName;
                dto.NetworkAccessDate = item.InstallDate;
                dto.CarNum = item.CarNum;

                dtoList.Add(dto);
            }

            return dtoList;
        }

        /// <summary>
        /// 证明编号作废下单
        /// </summary>
        /// <param name="field"></param>
        /// <param name="separator"></param>
        /// <param name="content"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> ProveNumberScrapOrderAsync(string field, string separator, string content, string userName)
        {
            int n = Convert.ToInt32(separator);
            if (n > 0)
            {
                var proveNumberArray = (string[])StringExtension.GetSeparateSubString(content, n).ToArray(typeof(string));
                try
                {

                    if (field == "GPS")
                    {
                        List<GpsNetworkAccessProveEntity> gpsList = new();

                        foreach (var item in proveNumberArray)
                        {
                            GpsNetworkAccessProveEntity gps = new();
                            gps.Init();
                            gps.Creator = userName;
                            gps.HandleState = "作废";
                            gps.ProveType = "作废单";
                            gps.ProveNumber = item;
                            gps.Remarks = "在" + DateTime.Now + userName + "下单了该编号为作废";

                            gpsList.Add(gps);
                        }

                        await _context.GpsNetworkAccessProve.AddRangeAsync(gpsList);

                        var isbool = await _context.SaveChangesAsync() > 0;

                        if (isbool)
                        {
                            return "存储成功";
                        }
                        else
                        {
                            return "存储失败";
                        }
                    }
                    else if (field == "智能视频")
                    {

                        List<IntelligentVideoNetworkAccessProveEntity> ivnList = new();

                        foreach (var item in proveNumberArray)
                        {
                            IntelligentVideoNetworkAccessProveEntity ivn = new();
                            ivn.Init();
                            ivn.Creator = userName;
                            ivn.HandleState = "作废";
                            ivn.ProveType = "作废单";
                            ivn.ProveNumber = item;
                            ivn.Remarks = "在" + DateTime.Now + userName + "下单了该编号为作废";

                            ivnList.Add(ivn);
                        }

                        await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(ivnList);

                        var isbool =  await _context.SaveChangesAsync() > 0;

                        if (isbool)
                        {
                            return "存储成功";
                        }
                        else
                        {
                            return "存储失败";
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error("GPS打印异常信息：" + ex.Message);
                    return "存储失败（" + ex.Message + "）,请联系管理员";
                }
            }

            return "请填写大于0的分隔符";
        }
    }
}
