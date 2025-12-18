using iText.Forms;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Prove;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using JC.Core.Services.AppServices.Utilities;
using Jcts.Core.Infrastructure.Utilities;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;

namespace JC.Core.Services.AppServices.Prove
{
    public class NetworkAccessProveService : INetworkAccessProveService
    {
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        StatusDto Fail(string msg) => new() { Success = false, Message = msg };


        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public NetworkAccessProveService(MySQLContext context, IDataCacheService dataCacheService)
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
            var queryGpsNetworkAccessProve = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted); //GPS入网数据
            var queryIntelligentVideoNetworkAccessProve = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted); //智能视频入网数据

            if (filters.IsPrinted != null)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.IsPrinted == filters.IsPrinted);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.IsPrinted == filters.IsPrinted);
            }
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
                if(filters.NetworkAccessProveType == "GPS入网证明")
                {
                    queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Id == "0");
                }
                else if(filters.NetworkAccessProveType == "智能视频入网证明")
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
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x=>x.RealName).FirstOrDefaultAsync();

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

            var queryGpsNetworkAccessProveList = await (from g in queryGpsNetworkAccessProve
                                                        select new NetworkAccessProveDto
                                                        {
                                                            Id = g.Id,
                                                            CarOwner=g.CarOwner,
                                                            HandleState = g.HandleState,
                                                            Creator = g.Creator,
                                                            CreateDateTime =g.CreateDateTime,
                                                            NetworkAccessProveType="GPS入网证明",
                                                            BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                            Printed = g.Printed,
                                                            PrintedTime = g.PrintedTime,
                                                            BelongingBusiness = g.BelongingBusiness,
                                                        }).ToListAsync();

            var queryIntelligentVideoNetworkAccessProveList = await (from g in queryIntelligentVideoNetworkAccessProve
                                                                     select new NetworkAccessProveDto
                                                                     {
                                                                         Id = g.Id,
                                                                         CarOwner = g.CarOwner,
                                                                         HandleState = g.HandleState,
                                                                         Creator = g.Creator,
                                                                         CreateDateTime = g.CreateDateTime,
                                                                         NetworkAccessProveType = "智能视频入网证明",
                                                                         BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                                         Printed = g.Printed,
                                                                         PrintedTime = g.PrintedTime,
                                                                         BelongingBusiness = g.BelongingBusiness,
                                                                     }).ToListAsync();

            var queryNetworkAccessProveList = queryGpsNetworkAccessProveList.Concat(queryIntelligentVideoNetworkAccessProveList);

            var queryGroupByList = queryNetworkAccessProveList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BatchPlaceAnOrderId).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroupByList.Skip(skip).Take(filters.rows).ToList();

            var queryBatchPlaceAnOrderIdArray = queryList.Select(x => x.BatchPlaceAnOrderId).ToArray();
            var networkAccessProveList = queryNetworkAccessProveList.Where(x => queryBatchPlaceAnOrderIdArray.Contains(x.BatchPlaceAnOrderId)).ToList();

            foreach(var item in queryList)
            {
                item.CarSum = networkAccessProveList.Where(x => x.BatchPlaceAnOrderId == item.BatchPlaceAnOrderId).Count();
                item.HandleState = networkAccessProveList.FirstOrDefault(x => x.BatchPlaceAnOrderId == item.BatchPlaceAnOrderId && x.HandleState == "已下单,未处理") != null ? "已下单,未处理" : item.HandleState;
            }

            return new PagedResult<NetworkAccessProveDto>
            {
                rows = queryList.ToList(),
                records = queryGroupByList.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 存储GPS空白档数据
        /// </summary>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> StorageBlankGPSDataAsync(NetworkAccessProveDto data, string userName)
        {
            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            List<GpsNetworkAccessProveEntity> gpsList = new();

            //最大的证明编号
            var gpsRenewalProve = _context.GpsNetworkAccessProve
                                .AsEnumerable()
                                .Where(x => long.TryParse(x.ProveNumber, out _))
                                .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                .FirstOrDefault();
            long maxProveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? long.Parse(gpsRenewalProve.ProveNumber) : 50435051000;
            var math = maxProveNumber + 1;
            for (var i = 0; i < data.ProveNum; i++)
            {
                GpsNetworkAccessProveEntity gps = new();
                gps.Init();
                gps.Creator = userName;
                gps.BelongingBusiness = data.BelongingBusiness;
                gps.BelongingBusinessId = data.BelongingBusinessId;
                gps.VehicleTerminalModel = data.VehicleTerminalModel;
                gps.ProduceFactory = data.ProduceFactory;
                gps.AnnouncementBatch = data.AnnouncementBatch;
                gps.GpsDeviceType = data.GpsDeviceType;
                gps.GpsDeviceMode = data.GpsDeviceMode;
                gps.ProveNumber = (math + i).ToString();
                gps.PrintedTime = data.PrintedTime;
                gps.Printed = data.Printed;
                gps.Remarks = data.Remarks;
                gps.HandleState = "无需处理";
                gps.ProveType = "空白单";
                gps.BatchPlaceAnOrderId = batchPlaceAnOrderId;

                gpsList.Add(gps);
            }

            await _context.GpsNetworkAccessProve.AddRangeAsync(gpsList);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储智能空白档数据
        /// </summary>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> StorageBlankIntelligentDataAsync(NetworkAccessProveDto data, string userName)
        {
            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            List<IntelligentVideoNetworkAccessProveEntity> list = new();

            //最大的证明编号
            var gpsRenewalProve = _context.IntelligentVideoNetworkAccessProve
                                .AsEnumerable()
                                .Where(x => long.TryParse(x.ProveNumber, out _))
                                .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                .FirstOrDefault();
            long maxProveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? long.Parse(gpsRenewalProve.ProveNumber) : 50435051000;
            var math = maxProveNumber + 1;

            for (var i = 0; i < data.ProveNum; i++)
            {
                IntelligentVideoNetworkAccessProveEntity entity = new();
                entity.Init();
                entity.Creator = userName;
                entity.BelongingBusiness = data.BelongingBusiness;
                entity.BelongingBusinessId = data.BelongingBusinessId;
                entity.ProveNumber = (math + i).ToString();
                entity.PrintedTime = data.PrintedTime;
                entity.Printed = data.Printed;
                entity.Remarks = data.Remarks;
                entity.HandleState = "无需处理";
                entity.ProveType = "空白单";
                entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;

                list.Add(entity);
            }

            await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(list);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 编辑GPS空白档数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditBlankGPSNetworkAccessProveDataAsync(string id, NetworkAccessProveDto data, string userName)
        {
            var gps = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (gps != null)
            {
                gps.Updater = userName;
                gps.UpdateTime = DateTime.Now;
                gps.BelongingBusiness = data.BelongingBusiness;
                gps.BelongingBusinessId = data.BelongingBusinessId;
                gps.VehicleTerminalModel = data.VehicleTerminalModel;
                gps.AnnouncementBatch = data.AnnouncementBatch;
                gps.GpsDeviceType = data.GpsDeviceType;
                gps.GpsDeviceMode = data.GpsDeviceMode;
                gps.ProduceFactory = data.ProduceFactory;
                gps.ProveNumber = (Convert.ToInt64(data.ProveNumber)).ToString();
                gps.PrintedTime = data.PrintedTime;
                gps.Printed = data.Printed;
                gps.Remarks = data.Remarks;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetBasicInformationAsync(NetworkAccessProveFiters filters)
        {
            var query =await QueryBasicInformation(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from i in query
                                   select new BasicInformationDto
                                   {
                                       Id = i.Id,
                                       CarNum = i.CarNum,
                                       TerminalID = i.TerminalID,
                                       SimID = i.SimID,
                                       CostomerUnit = i.CostomerUnit,
                                       EquipmentName = i.EquipmentName,
                                       BelongingBusiness = i.BelongingBusiness,
                                       Business = i.Business,
                                       InstallDate = i.InstallDate,
                                       FrameNumber = i.FrameNumber
                                   }).OrderByDescending(x => x.InstallDate).Skip(skip).Take(filters.rows).ToListAsync();

            var carNumArray = queryList.Select(x => x.CarNum).ToArray();
            var terminalIDArray = queryList.Select(x => x.TerminalID).ToArray();

            var queryGpsNetworkAccessProveList = await _context.GpsNetworkAccessProve.Where(x =>!x.IsDeleted && x.HandleState == "待处理" && carNumArray.Contains(x.CarNum) && terminalIDArray.Contains(x.TerminalID)).ToListAsync();
            var queryIntelligentVideoNetworkAccessProveList = await _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted && x.HandleState == "待处理" && carNumArray.Contains(x.CarNum) && terminalIDArray.Contains(x.TerminalID)).ToListAsync();

            foreach(var item in queryList)
            {
                var queryGpsNetworkAccessProve = queryGpsNetworkAccessProveList.FirstOrDefault(x => x.CarNum == item.CarNum && x.TerminalID == item.TerminalID);
                var queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProveList.FirstOrDefault(x => x.CarNum == item.CarNum && x.TerminalID == item.TerminalID);

                var waitDisposeProve = "";

                if(queryGpsNetworkAccessProve!= null)
                {
                    waitDisposeProve = "GPS";
                }

                if (queryIntelligentVideoNetworkAccessProve != null)
                {
                    waitDisposeProve = waitDisposeProve == "" ?  "智能视频" : waitDisposeProve+ "和智能视频";
                }

                if(waitDisposeProve == "")
                {
                    waitDisposeProve = "不存在待处理的证明";
                }

                item.WaitDisposeProve = waitDisposeProve;
            }

            return new PagedResult<BasicInformationDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private async Task<IQueryable<BasicInformationEntity>> QueryBasicInformation(NetworkAccessProveFiters filters)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted && item.UseState == "在网");

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.BusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BusinessId == filters.BusinessId);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));

                await CacheNoExistCarNum(filters, query);
            }
            return query;
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="queryList"></param>
        private async Task CacheNoExistCarNum(NetworkAccessProveFiters filters, IQueryable<BasicInformationEntity> query)
        {
            string[] queryCarNumArray = await query.Select(a => a.CarNum.Trim()).ToArrayAsync();
            string[] queryCarNum_queryArray = await query.Select(a => a.CarNum_query.Trim()).ToArrayAsync();
            string[] carNumArray = queryCarNumArray.Union(queryCarNum_queryArray).ToArray<string>(); //剔除重复项
            string[] differenceCarNumArray = filters.CarNumArray.Except(carNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceCarNumArrayString, options);
        }

        /// <summary>
        /// 返回要开GPS入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        public async Task<List<NetworkAccessProveDto>> GetGPSNetworkAccessProveCarDataListAsync(string idArrayStr)
        {
            List<NetworkAccessProveDto> list = new();

            var idArray = idArrayStr.Split(",");

            if(idArray != null && idArray.Length > 0)
            {
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
                var equipmentNames = queryBasicInformationList
                    .Where(x => x.EquipmentName.IsNotBlank())
                    .Select(x => x.EquipmentName)
                    .Distinct()
                    .ToList();
                var equipmentMessageDict = new Dictionary<string, (string EquipmentModel, string Manufacturer, string Batch, string GpsDeviceType)>();

                if (equipmentNames.Any())
                {
                    var equipmentMessageList = await (from equipment in _context.NetworkAccessProveEquipmentMessage
                                                      where !equipment.IsDeleted && equipmentNames.Contains(equipment.EquipmentName)
                                                      select new
                                                      {
                                                          equipment.EquipmentName,
                                                          equipment.EquipmentModel,
                                                          equipment.Manufacturer,
                                                          equipment.Batch,
                                                          equipment.GpsDeviceType
                                                      }).ToListAsync();

                    equipmentMessageDict = equipmentMessageList
                        .GroupBy(x => x.EquipmentName)
                        .ToDictionary(g => g.Key, g =>
                        {
                            var first = g.FirstOrDefault();
                            return (
                                EquipmentModel: first?.EquipmentModel,
                                Manufacturer: first?.Manufacturer,
                                Batch: first?.Batch,
                                GpsDeviceType: first?.GpsDeviceType
                            );
                        });
                }

                foreach(var item in queryBasicInformationList)
                {
                    NetworkAccessProveDto dto = new();
                    dto.Id = item.Id;
                    dto.BelongingBusiness = "";
                    dto.BelongingBusinessId = "";
                    dto.CarNum = item.CarNum;
                    dto.LicensePlateColor = "";
                    dto.TerminalID = item.TerminalID;
                    dto.SimCardNumber = item.SimID.IsNotBlank() ? item.SimID : "";
                    dto.FrameNumber = item.FrameNumber.IsNotBlank() ? item.FrameNumber : "";
                    dto.EquipmentName = item.EquipmentName.IsNotBlank() ? item.EquipmentName : "";
                    dto.GpsDeviceMode = item.GpsDeviceMode.IsNotBlank() ? item.GpsDeviceMode : "";
                    dto.NetworkAccessDate = item.InstallDate;
                    dto.VehicleTerminalModel = "";
                    dto.QuasiTractionTotalMass = "";
                    dto.ApprovedLoadCapacity = "";
                    dto.ApprovedPassengerCapacity = "";
                    dto.CarOwner = "";
                    dto.Contacts = "";
                    dto.ContactPhone = "";
                    dto.CarType = "";
                    dto.CarBrand = "";
                    dto.CarModel = "";
                    dto.ProduceFactory = "";
                    dto.AnnouncementBatch = "";
                    dto.GpsDeviceType = "";
                    dto.HandledBy = "林先业"; //GPS入网证明经办人默认为林先业，电话为0898-66669549，后续发生变化请在此处更改
                    dto.HandledByPhone = "0898-66669549";
                    dto.Remarks = "";
                    dto.IsPrintedStr = "否";
                    dto.NetworkAccessType = "初次入网";
                    dto.InstallMethod = "";

                    if (dto.EquipmentName.IsNotBlank() && equipmentMessageDict.TryGetValue(dto.EquipmentName, out var equipmentMessage))
                    {
                        dto.VehicleTerminalModel = equipmentMessage.EquipmentModel ?? "";
                        dto.ProduceFactory = equipmentMessage.Manufacturer ?? "";
                        dto.AnnouncementBatch = equipmentMessage.Batch ?? "";
                        dto.GpsDeviceType = equipmentMessage.GpsDeviceType ?? "";
                    }

                    list.Add(dto);
                }
            }

            return list;
        }

        /// <summary>
        /// 返回要开智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        public async Task<List<NetworkAccessProveDto>> GetIntelligentVideoNetworkAccessProveDataListAsync(string idArrayStr)
        {
            List<NetworkAccessProveDto> list = new();

            var idArray = idArrayStr.Split(",");

            if (idArray != null && idArray.Length > 0)
            {
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

                foreach (var item in queryBasicInformationList)
                {
                    NetworkAccessProveDto dto = new();
                    dto.Id = item.Id;
                    dto.IsPrintedStr = "否";
                    dto.BelongingBusiness = "";
                    dto.BelongingBusinessId = "";
                    dto.CarNum = item.CarNum;
                    dto.LicensePlateColor = "";
                    dto.TerminalID = item.TerminalID;
                    dto.FrameNumber = item.FrameNumber.IsNotBlank() ? item.FrameNumber : "";
                    dto.NetworkAccessType = "初次入网";
                    dto.ComplyWithSuBiao = "是";
                    dto.EquipmentName = item.EquipmentName.IsNotBlank() ? item.EquipmentName : "";
                    dto.NetworkAccessDate = item.InstallDate;
                    dto.CarOwner = "";
                    dto.Contacts = "";
                    dto.ContactPhone = "";
                    dto.MonitoringDeviceModel = "";
                    dto.Manufacturer = "";
                    dto.AnnouncementBatch = "";
                    dto.InstallPosition = "";
                    dto.InstallTest = "";
                    dto.CameraNum = 0;
                    dto.Remarks = "";

                    list.Add(dto);
                }
            }

            return list;
        }

        /// <summary>
        /// 返回要开Gps跟智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        public async Task<List<NetworkAccessProveDto>> GetAndIntelligentVideoGPSNetworkAccessProveCarDataListAsync(string idArrayStr)
        {
            List<NetworkAccessProveDto> list = new();

            var idArray = idArrayStr.Split(",");

            if (idArray != null && idArray.Length > 0)
            {
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

                var equipmentNames = queryBasicInformationList
                   .Where(x => x.EquipmentName.IsNotBlank())
                   .Select(x => x.EquipmentName)
                   .Distinct()
                   .ToList();
                var equipmentMessageDict = new Dictionary<string, (string EquipmentModel, string Manufacturer, string Batch, string GpsDeviceType)>();

                if (equipmentNames.Any())
                {
                    var equipmentMessageList = await (from equipment in _context.NetworkAccessProveEquipmentMessage
                                                      where !equipment.IsDeleted && equipmentNames.Contains(equipment.EquipmentName)
                                                      select new
                                                      {
                                                          equipment.EquipmentName,
                                                          equipment.EquipmentModel,
                                                          equipment.Manufacturer,
                                                          equipment.Batch,
                                                          equipment.GpsDeviceType
                                                      }).ToListAsync();

                    equipmentMessageDict = equipmentMessageList
                        .GroupBy(x => x.EquipmentName)
                        .ToDictionary(g => g.Key, g =>
                        {
                            var first = g.FirstOrDefault();
                            return (
                                EquipmentModel: first?.EquipmentModel,
                                Manufacturer: first?.Manufacturer,
                                Batch: first?.Batch,
                                GpsDeviceType: first?.GpsDeviceType
                            );
                        });
                }

                foreach (var item in queryBasicInformationList)
                {
                    NetworkAccessProveDto dto = new();
                    dto.Id = item.Id;
                    dto.BelongingBusiness = "";
                    dto.BelongingBusinessId = "";
                    dto.IsPrintedStr = "否";
                    dto.CarNum = item.CarNum;
                    dto.LicensePlateColor = "";
                    dto.TerminalID = item.TerminalID;
                    dto.SimCardNumber = item.SimID.IsNotBlank() ? item.SimID : "";
                    dto.FrameNumber = item.FrameNumber.IsNotBlank() ? item.FrameNumber : "";
                    dto.EquipmentName = item.EquipmentName.IsNotBlank() ? item.EquipmentName : "";
                    dto.GpsDeviceMode = item.GpsDeviceMode.IsNotBlank() ? item.GpsDeviceMode : "";
                    dto.NetworkAccessDate = item.InstallDate;
                    dto.VehicleTerminalModel = "";
                    dto.NetworkAccessType = "初次入网";
                    dto.QuasiTractionTotalMass = "";
                    dto.ApprovedLoadCapacity = "";
                    dto.ApprovedPassengerCapacity = "";
                    dto.InstallMethod = "";
                    dto.ComplyWithSuBiao = "是";
                    dto.InstallPosition = "";
                    dto.InstallTest = "";
                    dto.CarOwner = "";
                    dto.Contacts = "";
                    dto.ContactPhone = "";
                    dto.CarType = "";
                    dto.CarBrand = "";
                    dto.CarModel = "";
                    dto.ProduceFactory = "";
                    dto.AnnouncementBatch = "";
                    dto.GpsDeviceType = "";
                    dto.CameraNum = 0;
                    dto.HandledBy = "林先业"; //GPS入网证明经办人默认为林先业，电话为0898-66669549，后续发生变化请在此处更改
                    dto.HandledByPhone = "0898-66669549";
                    dto.Remarks = "";

                    if (dto.EquipmentName.IsNotBlank() && equipmentMessageDict.TryGetValue(dto.EquipmentName, out var equipmentMessage))
                    {
                        dto.VehicleTerminalModel = equipmentMessage.EquipmentModel ?? "";
                        dto.ProduceFactory = equipmentMessage.Manufacturer ?? "";
                        dto.AnnouncementBatch = equipmentMessage.Batch ?? "";
                        dto.GpsDeviceType = equipmentMessage.GpsDeviceType ?? "";
                    }

                    list.Add(dto);
                }
            }

            return list;
        }

        /// <summary>
        /// 存储要开GPS入网证明的数据
        /// </summary>
        /// <param name="gpsNetworkAccessProveDataList">要下单的gps入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> GPSNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> gpsNetworkAccessProveDataList, string userName)
        {
            List<GpsNetworkAccessProveEntity> entityList = new();

            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in gpsNetworkAccessProveDataList)
            {
                GpsNetworkAccessProveEntity entity = new();
                entity.Init();
                entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;
                entity.Creator = userName;
                entity.BelongingBusiness = item.BelongingBusiness;
                entity.BelongingBusinessId = item.BelongingBusinessId;
                entity.CarNum = item.CarNum;
                entity.LicensePlateColor = item.LicensePlateColor;
                entity.FrameNumber = item.FrameNumber;
                entity.TerminalID = item.TerminalID;
                entity.SimCardNumber = item.SimCardNumber;
                entity.EquipmentName = item.EquipmentName;
                entity.NetworkAccessDate = item.NetworkAccessDate;
                entity.CarOwner = item.CarOwner;
                entity.Contacts = item.Contacts;
                entity.ContactPhone = item.ContactPhone;
                entity.CarType = item.CarType;
                entity.CarBrand = item.CarBrand;
                entity.QuasiTractionTotalMass = item.QuasiTractionTotalMass;
                entity.ApprovedLoadCapacity = item.ApprovedLoadCapacity;
                entity.ApprovedPassengerCapacity = item.ApprovedPassengerCapacity;
                entity.CarModel = item.CarModel;
                entity.VehicleTerminalModel = item.VehicleTerminalModel;
                entity.NetworkAccessType = item.NetworkAccessType;
                entity.InstallMethod = item.InstallMethod;
                entity.ProduceFactory = item.ProduceFactory;
                entity.AnnouncementBatch = item.AnnouncementBatch;
                entity.GpsDeviceType = item.GpsDeviceType;
                entity.GpsDeviceMode = item.GpsDeviceMode;
                entity.HandledBy = item.HandledBy;
                entity.HandledByPhone = item.HandledByPhone;
                entity.IsPrinted = item.IsPrintedStr == "是";
                entity.HandleState = item.IsPrintedStr == "是" ? "已下单,未处理" : "无需处理";
                entity.ProveType = "完整信息单";
                entity.Remarks = item.Remarks;

                entityList.Add(entity);
            }

            await _context.GpsNetworkAccessProve.AddRangeAsync(entityList);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储要开智能视频入网证明的数据
        /// </summary>
        /// <param name="intelligentVideoNetworkAccessProveDataList">要下单的智能视频入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> IntelligentVideoNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> intelligentVideoNetworkAccessProveDataList, string userName)
        {
            List<IntelligentVideoNetworkAccessProveEntity> entityList = new();

            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in intelligentVideoNetworkAccessProveDataList)
            {
                IntelligentVideoNetworkAccessProveEntity entity = new();
                entity.Init();
                entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;
                entity.Creator = userName;
                entity.BelongingBusiness = item.BelongingBusiness;
                entity.BelongingBusinessId = item.BelongingBusinessId;
                entity.CarNum = item.CarNum;
                entity.FrameNumber = item.FrameNumber;
                entity.TerminalID = item.TerminalID;
                entity.EquipmentName = item.EquipmentName;
                entity.NetworkAccessDate = item.NetworkAccessDate;
                entity.CarOwner = item.CarOwner;
                entity.Contacts = item.Contacts;
                entity.ContactPhone = item.ContactPhone;
                entity.MonitoringDeviceModel = item.MonitoringDeviceModel;
                entity.Manufacturer = item.Manufacturer;
                entity.AnnouncementBatch = item.AnnouncementBatch;
                entity.CameraNum = item.CameraNum;
                entity.IsPrinted = item.IsPrintedStr == "是";
                entity.HandleState = entity.IsPrinted ? "已下单,未处理" : "无需处理";
                entity.ProveType = "完整信息单";
                entity.Remarks = item.Remarks;
                entity.LicensePlateColor = item.LicensePlateColor;
                entity.NetworkAccessType = item.NetworkAccessType;
                entity.ComplyWithSuBiao = item.ComplyWithSuBiao;
                entity.InstallPosition = item.InstallPosition;
                entity.InstallTest = item.InstallTest;

                entityList.Add(entity);
            }

            await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(entityList);

            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 存储要开Gps跟智能视频入网证明的数据
        /// </summary>
        /// <param name="gpsAndIntelligentVideoNetworkAccessProveDataList">要下单的Gps跟智能视频入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> GPSAndIntelligentVideoNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> gpsAndIntelligentVideoNetworkAccessProveDataList, string userName)
        {
            List<GpsNetworkAccessProveEntity> gpsEntityList = new();
            List<IntelligentVideoNetworkAccessProveEntity> intelligentVideoEntityList = new();

            var gpsBatchPlaceAnOrderId = Guid.NewGuid().ToString("N");
            var intelligentVideoBatchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                foreach (var item in gpsAndIntelligentVideoNetworkAccessProveDataList)
                {
                    GpsNetworkAccessProveEntity gpsEntity = new();
                    gpsEntity.Init();
                    gpsEntity.BatchPlaceAnOrderId = gpsBatchPlaceAnOrderId;
                    gpsEntity.Creator = userName;
                    gpsEntity.BelongingBusiness = item.BelongingBusiness;
                    gpsEntity.BelongingBusinessId = item.BelongingBusinessId;
                    gpsEntity.CarNum = item.CarNum;
                    gpsEntity.FrameNumber = item.FrameNumber;
                    gpsEntity.TerminalID = item.TerminalID;
                    gpsEntity.SimCardNumber = item.SimCardNumber;
                    gpsEntity.EquipmentName = item.EquipmentName;
                    gpsEntity.NetworkAccessDate = item.NetworkAccessDate;
                    gpsEntity.CarOwner = item.CarOwner;
                    gpsEntity.Contacts = item.Contacts;
                    gpsEntity.ContactPhone = item.ContactPhone;
                    gpsEntity.CarType = item.CarType;
                    gpsEntity.CarBrand = item.CarBrand;
                    gpsEntity.QuasiTractionTotalMass = item.QuasiTractionTotalMass;
                    gpsEntity.ApprovedLoadCapacity = item.ApprovedLoadCapacity;
                    gpsEntity.ApprovedPassengerCapacity = item.ApprovedPassengerCapacity;
                    gpsEntity.CarModel = item.CarModel;
                    gpsEntity.VehicleTerminalModel = item.VehicleTerminalModel;
                    gpsEntity.ProduceFactory = item.ProduceFactory;
                    gpsEntity.AnnouncementBatch = item.AnnouncementBatch;
                    gpsEntity.GpsDeviceType = item.GpsDeviceType;
                    gpsEntity.GpsDeviceMode = item.GpsDeviceMode;
                    gpsEntity.HandledBy = item.HandledBy;
                    gpsEntity.HandledByPhone = item.HandledByPhone;
                    gpsEntity.IsPrinted = item.IsPrintedStr =="是";
                    gpsEntity.HandleState = gpsEntity.IsPrinted ? "已下单,未处理" : "无需处理";
                    gpsEntity.LicensePlateColor = item.LicensePlateColor;
                    gpsEntity.NetworkAccessType = item.NetworkAccessType;
                    gpsEntity.InstallMethod = item.InstallMethod;
                    gpsEntity.ProveType = "完整信息单";
                    gpsEntity.Remarks = item.Remarks;

                    gpsEntityList.Add(gpsEntity);

                    IntelligentVideoNetworkAccessProveEntity intelligentVideoEntity = new();
                    intelligentVideoEntity.Init();
                    intelligentVideoEntity.BatchPlaceAnOrderId = intelligentVideoBatchPlaceAnOrderId;
                    intelligentVideoEntity.Creator = userName;
                    intelligentVideoEntity.BelongingBusiness = item.BelongingBusiness;
                    intelligentVideoEntity.BelongingBusinessId = item.BelongingBusinessId;
                    intelligentVideoEntity.CarNum = item.CarNum;
                    intelligentVideoEntity.FrameNumber = item.FrameNumber;
                    intelligentVideoEntity.TerminalID = item.TerminalID;
                    intelligentVideoEntity.EquipmentName = item.EquipmentName;
                    intelligentVideoEntity.NetworkAccessDate = item.NetworkAccessDate;
                    intelligentVideoEntity.CarOwner = item.CarOwner;
                    intelligentVideoEntity.Contacts = item.Contacts;
                    intelligentVideoEntity.ContactPhone = item.ContactPhone;
                    intelligentVideoEntity.MonitoringDeviceModel = item.VehicleTerminalModel;
                    intelligentVideoEntity.Manufacturer = item.ProduceFactory;
                    intelligentVideoEntity.AnnouncementBatch = item.AnnouncementBatch;
                    intelligentVideoEntity.CameraNum = item.CameraNum;
                    intelligentVideoEntity.IsPrinted = item.IsPrintedStr == "是";
                    intelligentVideoEntity.HandleState = intelligentVideoEntity.IsPrinted ? "已下单,未处理" : "无需处理";
                    intelligentVideoEntity.LicensePlateColor = item.LicensePlateColor;
                    intelligentVideoEntity.NetworkAccessType = item.NetworkAccessType;
                    intelligentVideoEntity.ComplyWithSuBiao = item.ComplyWithSuBiao;
                    intelligentVideoEntity.InstallPosition = item.InstallPosition;
                    intelligentVideoEntity.InstallTest = item.InstallTest;
                    intelligentVideoEntity.ProveType = "完整信息单";
                    intelligentVideoEntity.Remarks = item.Remarks;

                    intelligentVideoEntityList.Add(intelligentVideoEntity);
                }

                await _context.GpsNetworkAccessProve.AddRangeAsync(gpsEntityList);
                await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(intelligentVideoEntityList);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 返回GPS入网证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<NetworkAccessProveDto>> GetGPSNetworkAccessProveListAsync(NetworkAccessProveFiters filters)
        {
            var query = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted && x.BatchPlaceAnOrderId == filters.BatchPlaceAnOrderId);
            var gpsNetworkAccessProve = await _context.GpsNetworkAccessProve.OrderByDescending(x => x.ProveNumber).FirstOrDefaultAsync(x => !x.IsDeleted);
            var finalProveNumber = "0";
            if (gpsNetworkAccessProve != null)
            {
                finalProveNumber = gpsNetworkAccessProve.ProveNumber;
            }
            if (filters.IsPrinted != null)
            {
                query = query.Where(x => x.IsPrinted == filters.IsPrinted);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.FrameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.FrameNumber));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                query = query.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }
            if (filters.SimCardNumber.IsNotBlank())
            {
                query = query.Where(x => x.SimCardNumber.Contains(filters.SimCardNumber));
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await query.Select(x => new NetworkAccessProveDto
            {
                Id = x.Id,
                HandleState = x.HandleState,
                ProveNumber = x.ProveNumber,
                IsPrintedStr = x.IsPrinted ? "是" : "否",
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                CarNum = x.CarNum,
                LicensePlateColor = x.LicensePlateColor,
                TerminalID = x.TerminalID,
                FrameNumber = x.FrameNumber,
                SimCardNumber = x.SimCardNumber,
                EquipmentName = x.EquipmentName,
                NetworkAccessDate = x.NetworkAccessDate,
                CarOwner = x.CarOwner,
                Contacts = x.Contacts,
                ContactPhone = x.ContactPhone,
                CarType = x.CarType,
                CarBrand = x.CarBrand,
                CarModel = x.CarModel,
                QuasiTractionTotalMass = x.QuasiTractionTotalMass,
                ApprovedLoadCapacity = x.ApprovedLoadCapacity,
                ApprovedPassengerCapacity = x.ApprovedPassengerCapacity,
                VehicleTerminalModel = x.VehicleTerminalModel,
                ProduceFactory = x.ProduceFactory,
                AnnouncementBatch = x.AnnouncementBatch,
                GpsDeviceType = x.GpsDeviceType,
                GpsDeviceMode = x.GpsDeviceMode,
                HandledBy = x.HandledBy,
                HandledByPhone = x.HandledByPhone,
                PrintedTime = x.PrintedTime,
                Printed = x.Printed,
                Remarks = x.Remarks,
                CarOwnerAllyProveUrlAddress = x.CarOwnerAllyProveUrlAddress,
                CarrierManageAllyProveUrlAddress = x.CarrierManageAllyProveUrlAddress,
                InstallMethod = x.InstallMethod,
                NetworkAccessType = x.NetworkAccessType,
                FinalProveNumber = (Convert.ToInt64(finalProveNumber) + 1).ToString(),
            }).OrderByDescending(x => x.ProveNumber).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<NetworkAccessProveDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 返回智能视频入网证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<NetworkAccessProveDto>> GetIntelligentVideoNetworkAccessProveListAsync(NetworkAccessProveFiters filters)
        {
            var query = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted && x.BatchPlaceAnOrderId == filters.BatchPlaceAnOrderId);
            var intelligentVideoNetworkAccessProve = await _context.IntelligentVideoNetworkAccessProve.Where(x=> Convert.ToInt64(x.ProveNumber) <= 50435011200).OrderByDescending(x => Convert.ToInt64(x.ProveNumber)).FirstOrDefaultAsync(x => !x.IsDeleted);
            var finalProveNumber = "0";
            if (intelligentVideoNetworkAccessProve != null)
            {
                finalProveNumber = intelligentVideoNetworkAccessProve.ProveNumber;
            }
            if (filters.IsPrinted != null)
            {
                query = query.Where(x => x.IsPrinted == filters.IsPrinted);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.FrameNumber.IsNotBlank())
            {
                query = query.Where(x => x.FrameNumber.Contains(filters.FrameNumber));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                query = query.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await query.Select(x => new NetworkAccessProveDto
            {
                Id = x.Id,
                HandleState = x.HandleState,
                ProveNumber = x.ProveNumber,
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                FrameNumber = x.FrameNumber,
                EquipmentName = x.EquipmentName,
                NetworkAccessDate = x.NetworkAccessDate,
                CarOwner = x.CarOwner,
                Contacts = x.Contacts,
                ContactPhone = x.ContactPhone,
                MonitoringDeviceModel = x.MonitoringDeviceModel,
                Manufacturer = x.Manufacturer,
                AnnouncementBatch = x.AnnouncementBatch,
                CameraNum = x.CameraNum,
                PrintedTime = x.PrintedTime,
                Printed = x.Printed,
                Remarks = x.Remarks,
                IsPrintedStr = x.IsPrinted ? "是" : "否",
                LicensePlateColor = x.LicensePlateColor,
                NetworkAccessType = x.NetworkAccessType,
                ComplyWithSuBiao = x.ComplyWithSuBiao,
                InstallPosition = x.InstallPosition,
                InstallTest = x.InstallTest,
                FinalProveNumber = (Convert.ToInt64(finalProveNumber) + 1).ToString(),
            }).OrderByDescending(x => x.ProveNumber).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<NetworkAccessProveDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 返回GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<NetworkAccessProveDto> GetGPSNetworkAccessProveAsync(string id)
        {
            NetworkAccessProveDto dto = new();
            var query =await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                dto.Id = query.Id;
                dto.HandleState = query.HandleState;
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.BelongingBusinessId = query.BelongingBusinessId;
                dto.CarNum = query.CarNum;
                dto.LicensePlateColor = query.LicensePlateColor;
                dto.TerminalID = query.TerminalID;
                dto.FrameNumber = query.FrameNumber;
                dto.SimCardNumber = query.SimCardNumber;
                dto.EquipmentName = query.EquipmentName;
                dto.NetworkAccessDate = query.NetworkAccessDate;
                dto.CarOwner = query.CarOwner;
                dto.Contacts = query.Contacts;
                dto.ContactPhone = query.ContactPhone;
                dto.CarType = query.CarType;
                dto.CarBrand = query.CarBrand;
                dto.CarModel = query.CarModel;
                dto.QuasiTractionTotalMass = query.QuasiTractionTotalMass;
                dto.ApprovedLoadCapacity = query.ApprovedLoadCapacity;
                dto.ApprovedPassengerCapacity = query.ApprovedPassengerCapacity;
                dto.VehicleTerminalModel = query.VehicleTerminalModel;
                dto.ProduceFactory = query.ProduceFactory;
                dto.AnnouncementBatch = query.AnnouncementBatch;
                dto.GpsDeviceType = query.GpsDeviceType;
                dto.GpsDeviceMode = query.GpsDeviceMode;
                dto.HandledBy = query.HandledBy;
                dto.HandledByPhone = query.HandledByPhone;
                dto.Printed = query.Printed;
                dto.ProveNumber = query.ProveNumber;
                dto.PrintedTime = query.PrintedTime;
                dto.Remarks = query.Remarks;
                dto.IsPrintedStr = query.IsPrinted ? "是" : "否";
                dto.InstallMethod = query.InstallMethod;
                dto.NetworkAccessType = query.NetworkAccessType;
                dto.CarOwnerAllyProveUrlAddress = query.CarOwnerAllyProveUrlAddress;
                dto.CarrierManageAllyProveUrlAddress = query.CarrierManageAllyProveUrlAddress;
            }

            return dto;
        }

        /// <summary>
        /// 返回智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<NetworkAccessProveDto> GetIntelligentVideoNetworkAccessProveAsync(string id)
        {
            NetworkAccessProveDto dto = new();
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null)
            {
                dto.Id = query.Id;
                dto.HandleState = query.HandleState;
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.BelongingBusinessId = query.BelongingBusinessId;
                dto.CarNum = query.CarNum;
                dto.TerminalID = query.TerminalID;
                dto.FrameNumber = query.FrameNumber;
                dto.EquipmentName = query.EquipmentName;
                dto.NetworkAccessDate = query.NetworkAccessDate;
                dto.CarOwner = query.CarOwner;
                dto.Contacts = query.Contacts;
                dto.ContactPhone = query.ContactPhone;
                dto.MonitoringDeviceModel = query.MonitoringDeviceModel;
                dto.Manufacturer = query.Manufacturer;
                dto.AnnouncementBatch = query.AnnouncementBatch;
                dto.CameraNum = query.CameraNum;
                dto.Remarks = query.Remarks;
                dto.IsPrintedStr = query.IsPrinted ? "是" : "否";
                dto.LicensePlateColor = query.LicensePlateColor;
                dto.NetworkAccessType = query.NetworkAccessType;
                dto.ComplyWithSuBiao = query.ComplyWithSuBiao;
                dto.InstallPosition = query.InstallPosition;
                dto.InstallTest = query.InstallTest;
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

            if(query != null && data != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.NetworkAccessDate = data.NetworkAccessDate;
                query.BelongingBusiness = data.BelongingBusiness;
                query.BelongingBusinessId = data.BelongingBusinessId;
                query.EquipmentName = data.EquipmentName;
                query.SimCardNumber = data.SimCardNumber;
                query.FrameNumber = data.FrameNumber;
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
                query.LicensePlateColor = data.LicensePlateColor;
                query.InstallMethod = data.InstallMethod;
                query.NetworkAccessType = data.NetworkAccessType;
                if (data.IsPrintedStr.IsNotBlank())
                {
                    query.IsPrinted = data.IsPrintedStr == "是";
                    query.HandleState = data.IsPrintedStr == "是" ? "已下单,未处理" : "无需处理";
                }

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
        public async Task<bool> EditIntelligentVideoNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (query != null && data != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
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
                query.AnnouncementBatch = data.AnnouncementBatch != "null" ? data.AnnouncementBatch : null;
                query.CameraNum = data.CameraNum;
                query.Remarks = data.Remarks;
                if (data.IsPrintedStr.IsNotBlank())
                {
                    query.IsPrinted = data.IsPrintedStr == "是";
                    query.HandleState = query.IsPrinted ? "已下单,未处理" : "无需处理";
                }
                query.InstallTest = data.InstallTest;
                query.InstallPosition = data.InstallPosition;
                query.ComplyWithSuBiao = data.ComplyWithSuBiao;
                query.NetworkAccessType = data.NetworkAccessType;
                query.LicensePlateColor = data.LicensePlateColor;

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 批量编辑GPS入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="idsArray">主键id数组</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> BatchEditGPSNetworkAccessProveDataAsync(NetworkAccessProveDto data, string[] idsArray, string userName)
        {
            var queryList = await _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted && idsArray.Contains(x.Id)).ToListAsync();

            if (queryList.Count >0)
            {
                foreach (var query in queryList)
                {
                    query.Updater = userName;
                    query.UpdateTime = DateTime.Now;
                    query.NetworkAccessDate = data.NetworkAccessDate != null ? data.NetworkAccessDate : query.NetworkAccessDate;
                    query.CarOwner = data.CarOwner.IsNotBlank() ? data.CarOwner : query.CarOwner;
                    query.Contacts = data.Contacts.IsNotBlank() ? data.Contacts : query.Contacts;
                    query.ContactPhone = data.ContactPhone.IsNotBlank() ? data.ContactPhone : query.ContactPhone;
                    query.CarType = data.CarType.IsNotBlank() ? data.CarType : query.CarType;
                    query.CarBrand = data.CarBrand.IsNotBlank() ? data.CarBrand : query.CarBrand;
                    query.CarModel = data.CarModel.IsNotBlank() ? data.CarModel : query.CarModel;
                    query.QuasiTractionTotalMass = data.QuasiTractionTotalMass.IsNotBlank() ? data.QuasiTractionTotalMass : query.QuasiTractionTotalMass;
                    query.ApprovedLoadCapacity = data.ApprovedLoadCapacity.IsNotBlank() ? data.ApprovedLoadCapacity : query.ApprovedLoadCapacity;
                    query.ApprovedPassengerCapacity = data.ApprovedPassengerCapacity.IsNotBlank() ? data.ApprovedPassengerCapacity : query.ApprovedPassengerCapacity;
                    if (data.VehicleTerminalModel.IsNotBlank())
                    {
                        query.VehicleTerminalModel = data.VehicleTerminalModel;
                        query.ProduceFactory = data.ProduceFactory;
                        query.AnnouncementBatch = data.AnnouncementBatch;
                        query.GpsDeviceType = data.GpsDeviceType;
                    }
                    query.GpsDeviceMode = data.GpsDeviceMode.IsNotBlank() ? data.GpsDeviceMode : query.GpsDeviceMode;
                    if (data.BelongingBusiness.IsNotBlank())
                    {
                        query.BelongingBusiness = data.BelongingBusiness;
                        query.BelongingBusinessId = data.BelongingBusinessId;
                    }
                    query.HandledBy = data.HandledBy.IsNotBlank() ? data.HandledBy : query.HandledBy; ;
                    query.HandledByPhone = data.HandledByPhone.IsNotBlank() ? data.HandledByPhone : query.HandledByPhone;
                    query.Remarks = data.Remarks.IsNotBlank() ? data.Remarks : query.Remarks;
                    if (data.IsPrintedStr.IsNotBlank())
                    {
                        query.IsPrinted = data.IsPrintedStr == "是";
                        query.HandleState = data.IsPrintedStr == "是" ? "已下单,未处理" : "无需处理";

                    }
                    query.LicensePlateColor = data.LicensePlateColor.IsNotBlank() ? data.LicensePlateColor : query.LicensePlateColor;
                    query.InstallMethod = data.InstallMethod.IsNotBlank() ? data.InstallMethod : query.InstallMethod;
                    query.NetworkAccessType = data.NetworkAccessType.IsNotBlank() ? data.NetworkAccessType : query.NetworkAccessType;
                }

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 批量编辑智能视频入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="idsArray">主键id数组</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> BatchEditIntelligentVideoNetworkAccessProveDataAsync(NetworkAccessProveDto data, string[] idsArray, string userName)
        {
            var queryList = await _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted && idsArray.Contains(x.Id)).ToListAsync();

            if (queryList.Count > 0)
            {
                foreach (var query in queryList)
                {
                    query.Updater = userName;
                    query.UpdateTime = DateTime.Now;
                    query.NetworkAccessDate = data.NetworkAccessDate != null ? data.NetworkAccessDate : query.NetworkAccessDate;
                    query.CarOwner = data.CarOwner.IsNotBlank() ? data.CarOwner : query.CarOwner;
                    query.Contacts = data.Contacts.IsNotBlank() ? data.Contacts : query.Contacts;
                    query.ContactPhone = data.ContactPhone.IsNotBlank() ? data.ContactPhone : query.ContactPhone;
                    if (data.MonitoringDeviceModel.IsNotBlank())
                    {
                        query.MonitoringDeviceModel = data.MonitoringDeviceModel;
                        query.Manufacturer = data.Manufacturer;
                        query.AnnouncementBatch = data.AnnouncementBatch;
                    }
                    if (data.BelongingBusiness.IsNotBlank())
                    {
                        query.BelongingBusiness = data.BelongingBusiness;
                        query.BelongingBusinessId = data.BelongingBusinessId;
                    }
                    query.CameraNum = data.CameraNum != 0 ? data.CameraNum : query.CameraNum;
                    query.Remarks = data.Remarks.IsNotBlank() ? data.Remarks : query.Remarks;
                    if (data.IsPrintedStr.IsNotBlank())
                    {
                        query.IsPrinted = data.IsPrintedStr == "是";
                        query.HandleState = query.IsPrinted ? "已下单,未处理" : "无需处理";
                    }
                    query.InstallTest = data.InstallTest.IsNotBlank() ? data.InstallTest : query.InstallTest;
                    query.InstallPosition = data.InstallPosition.IsNotBlank() ? data.InstallPosition : query.InstallPosition;
                    query.ComplyWithSuBiao = data.ComplyWithSuBiao.IsNotBlank() ? data.ComplyWithSuBiao : query.ComplyWithSuBiao;
                    query.NetworkAccessType = data.NetworkAccessType.IsNotBlank() ? data.NetworkAccessType : query.NetworkAccessType;
                    query.LicensePlateColor = data.LicensePlateColor.IsNotBlank() ? data.LicensePlateColor : query.LicensePlateColor;
                }

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 删除GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="batchPlaceAnOrderId">要删除的数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteGPSNetworkAccessProveAsync(string id, string batchPlaceAnOrderId, string userName)
        {
            var queryGpsNetworkAccessProve = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted);

            if (id.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.Id == id);
            }

            if (batchPlaceAnOrderId.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }
            var queryList = await queryGpsNetworkAccessProve.ToListAsync();

            var query = queryList.FirstOrDefault(x => x.HandleState == "已处理");
            if(query != null)
            {
                return false;
            }

            foreach(var item in queryList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除智能视频入网证明数据
        /// </summary>
        /// <param name="batchPlaceAnOrderId">要删除的数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteIntelligentVideoNetworkAccessProveAsync(string id, string batchPlaceAnOrderId, string userName)
        {
            var queryIntelligentVideoNetworkAccessProve = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted);

            if (id.IsNotBlank())
            {
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Id == id);
            }

            if (batchPlaceAnOrderId.IsNotBlank())
            {
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }

            var queryList = await queryIntelligentVideoNetworkAccessProve.ToListAsync();

            var query = queryList.FirstOrDefault(x => x.HandleState == "已处理");
            if (query != null)
            {
                return false;
            }

            foreach (var item in queryList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 所选GPS证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        public async Task<bool> GPSProveIsNotProcessedDataAsync(string[] idsArray)
        {
            var qeury = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && idsArray.Contains(x.Id) && x.HandleState != "已下单,未处理" && x.HandleState != "无需处理");
            if(qeury != null)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 所选智能视频证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        public async Task<bool> IntelligentVideoProveIsNotProcessedDataAsync(string[] idsArray)
        {
            var qeury = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && idsArray.Contains(x.Id) && x.HandleState != "已下单,未处理" && x.HandleState != "无需处理");
            if (qeury != null)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 下载GPS入网证明电子档
        /// </summary>
        public async Task<(byte[] fileBytes, string fileName, string contentType)> DownloadGPSProveAsync(string batchPlaceAnOrderId, string[] ids, string downloadType)
        {
            downloadType = downloadType?.ToLower() ?? "owner";

            var query = _context.GpsNetworkAccessProve.AsNoTracking().Where(x => !x.IsDeleted);
            if (ids != null && ids.Length > 0)
            {
                query = query.Where(x => ids.Contains(x.Id));
            }
            else if (batchPlaceAnOrderId.IsNotBlank())
            {
                query = query.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }
            else
            {
                throw new Exception("未指定需要下载的入网证明数据");
            }

            var proves = await query.ToListAsync();
            if (proves == null || proves.Count == 0)
            {
                throw new Exception("未找到需要下载的入网证明数据");
            }

            var notProves = proves.Where(x => x.IsPrinted && (x.ProveNumber == "" || x.ProveNumber == null)).Select(x=>x.CarNum).ToList();
            if (notProves.Count > 0)
            {
                throw new Exception(notProves.Join(",") + "财务未打印，不能进行下载");
            }

            var isAll = downloadType == "all";
            var needZip = isAll || proves.Count > 1;

            var gpsRenewalProve = await _context.GpsNetworkAccessProve
                                  .AsNoTracking()
                                  .Where(x => x.ProveNumber != null)
                                  .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                  .FirstOrDefaultAsync();

            long maxProveNumber = gpsRenewalProve != null
                ? long.Parse(gpsRenewalProve.ProveNumber)
                : 50435051000;

            if (!needZip)
            {
                var target = proves.First();
                if (target.ProveNumber.IsBlank())
                {
                    target.ProveNumber = (maxProveNumber + 1).ToString();
                }

                var fileUrl = ResolveGpsFileUrl(target, downloadType);
                if (fileUrl.IsBlank())
                {
                    throw new Exception("未找到可下载的文件");
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/', '\\'));
                if (!File.Exists(filePath))
                {
                    throw new Exception($"文件不存在:{fileUrl}");
                }
                _context.GpsNetworkAccessProve.Update(target);
                await _context.SaveChangesAsync();

                var bytes = await File.ReadAllBytesAsync(filePath);
                var fileName = $"{target.CarNum}{Path.GetExtension(filePath)}";
                return (bytes, fileName, "application/octet-stream");
            }

            var tempZipPath = Path.Combine(Path.GetTempPath(), $"GPS入网证明_{DateTime.Now:yyyyMMddHHmmss}.zip");
            var filesAdded = 0;
            var useFolder = isAll && proves.Count > 1;

            using (var archive = ZipFile.Open(tempZipPath, ZipArchiveMode.Create))
            {
                var proNum = 1;

                foreach (var item in proves)
                {
                    if (item.ProveNumber.IsBlank())
                    {
                        item.ProveNumber = (maxProveNumber + proNum).ToString();
                        proNum++;
                    }

                    if (isAll || downloadType == "owner")
                    {
                        if (item.CarOwnerAllyProveUrlAddress.IsBlank())
                        {
                            var status = GeneratProveFiles(item, "CarOwner", "①联：业户（车主）");
                            if (status.Success)
                            {
                                item.CarOwnerAllyProveUrlAddress = status.Data;
                            }
                        }

                        filesAdded += TryAddGpsFileToZip(archive, item.CarOwnerAllyProveUrlAddress, BuildGpsEntryName(item, item.CarOwnerAllyProveUrlAddress, true, isAll, useFolder));
                    }

                    if (isAll || downloadType == "manage")
                    {
                        if (item.CarrierManageAllyProveUrlAddress.IsBlank())
                        {
                            var status = GeneratProveFiles(item, "CarrierManage", "③联：管理部门");
                            if (status.Success)
                            {
                                item.CarrierManageAllyProveUrlAddress = status.Data;
                            }
                        }
                        filesAdded += TryAddGpsFileToZip(archive, item.CarrierManageAllyProveUrlAddress, BuildGpsEntryName(item, item.CarrierManageAllyProveUrlAddress, false, isAll, useFolder));
                    }
                }
                _context.GpsNetworkAccessProve.UpdateRange(proves);
                await _context.SaveChangesAsync();
            }

            if (filesAdded == 0)
            {
                File.Delete(tempZipPath);
                throw new Exception("没有找到可供下载的文件");
            }

            var zipBytes = await File.ReadAllBytesAsync(tempZipPath);
            File.Delete(tempZipPath);

            var zipName = proves.Count == 1 && proves.First().CarNum.IsNotBlank()
                ? $"{proves.First().CarNum}_入网证明.zip"
                : $"GPS入网证明_{DateTime.Now:yyyyMMddHHmmss}.zip";

            return (zipBytes, zipName, "application/zip");
        }

        private string ResolveGpsFileUrl(GpsNetworkAccessProveEntity item, string downloadType)
        {
            if (downloadType == "manage")
            {
                if (item.CarrierManageAllyProveUrlAddress.IsBlank())
                {
                    var status = GeneratProveFiles(item, "CarrierManage", "③联：管理部门");
                    if (status.Success)
                    {
                        item.CarrierManageAllyProveUrlAddress = status.Data;
                    }
                }
            }
            else
            {
                if (item.CarOwnerAllyProveUrlAddress.IsBlank())
                {
                    var status = GeneratProveFiles(item, "CarOwner", "①联：业户（车主）");
                    if (status.Success)
                    {
                        item.CarOwnerAllyProveUrlAddress = status.Data;
                    }
                }
            }
            return downloadType == "manage" ? item.CarrierManageAllyProveUrlAddress : item.CarOwnerAllyProveUrlAddress;
        }

        private static int TryAddGpsFileToZip(ZipArchive archive, string fileUrl, string entryName)
        {
            if (fileUrl.IsBlank() || entryName.IsBlank())
            {
                return 0;
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/', '\\'));
            if (!File.Exists(filePath))
            {
                return 0;
            }

            var entry = archive.CreateEntry(entryName);
            using (var entryStream = entry.Open())
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                fileStream.CopyTo(entryStream);
            }

            return 1;
        }

        private static string BuildGpsEntryName(GpsNetworkAccessProveEntity item, string fileUrl, bool isOwner, bool isAll, bool useFolder)
        {
            if (fileUrl.IsBlank())
            {
                return string.Empty;
            }

            var ext = Path.GetExtension(fileUrl);

            if (isAll)
            {
                if (useFolder)
                {
                    var folder = isOwner ? "业户（车主）联" : "管理部门联";
                    return $"{folder}/{item.CarNum}{ext}";
                }

                var label = isOwner ? "业户（车主）联" : "管理部门联";
                return $"{item.CarNum}{label}{ext}";
            }

            return $"{item.CarNum}{ext}";
        }

        private StatusDto GeneratProveFiles(GpsNetworkAccessProveEntity prove, string proveType, string proveTypeName)
        {
            var status = new StatusDto();
            status.Success = true;

            var template = "GpsNetWorkAccessProve.pdf";
            var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + template;
            string guid = Guid.NewGuid().ToString("N");

            var proveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GpsNetWorkAccessProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + proveType + ".pdf";
            status.Data = proveUrlAddress;

            var fileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + proveUrlAddress;

            var colorsExportValueMap = new Dictionary<string, string>
                                                     {
                                                         { "黄色", "Yellow" },
                                                         { "蓝色", "Blue" },
                                                         { "黄绿", "YellowGreen" },
                                                         { "渐变绿", "GradientGreen" },
                                                         { "黑色", "Black" },
                                                         { "其他", "OtherColors" }
                                                     };

            var networkAccessTypeValueMap = new Dictionary<string, string>
                                                     {
                                                         { "初次入网", "FirstTime" },
                                                         { "转网接入", "Access" },
                                                     };

            var installMethodValueMap = new Dictionary<string, string>
                                                     {
                                                         { "前装", "Front" },
                                                         { "后装", "Rear" },
                                                     };

            var modesExportValueMap = new Dictionary<string, string>
                                                     {
                                                         { "北斗", "BeiDou" },
                                                         { "GPS", "GPS" },
                                                         { "GPS/北斗双模", "BeiDouAndGps" },
                                                         { "其他", "OtherModes" },
                                                     };


            //表单域集合，左边为表单域名称，右边为填充的内容
            var fieldsToUpdate = new List<(string fieldName, string propertyValue)>{
                                    ("ProveNumber",prove.ProveNumber),
                                    ("CarOwner", prove.CarOwner),
                                    ("Contacts", prove.Contacts),
                                    ("ContactPhone", prove.ContactPhone),
                                    ("CarNum", prove.CarNum),
                                    ("Colors", !string.IsNullOrEmpty(prove.LicensePlateColor) && colorsExportValueMap.ContainsKey(prove.LicensePlateColor)
                                    ? colorsExportValueMap[prove.LicensePlateColor]
                                    : ""),
                                    ("CarType", prove.CarType),
                                    ("CarBrand", prove.CarBrand),
                                    ("CarModel", prove.CarModel),
                                    ("FrameNumber", prove.FrameNumber),
                                    ("QuasiTractionTotalMass", prove.QuasiTractionTotalMass),
                                    ("ApprovedLoadCapacity", prove.ApprovedLoadCapacity),
                                    ("ApprovedPassengerCapacity", prove.ApprovedPassengerCapacity),
                                     ("NetworkAccessType", !string.IsNullOrEmpty(prove.NetworkAccessType) && networkAccessTypeValueMap.ContainsKey(prove.NetworkAccessType)
                                    ? networkAccessTypeValueMap[prove.NetworkAccessType]
                                    : ""),
                                    ("ProduceFactory", prove.ProduceFactory),
                                    ("VehicleTerminalModel", prove.VehicleTerminalModel),
                                    ("GpsDeviceType", prove.GpsDeviceType),
                                    ("Modes", !string.IsNullOrEmpty(prove.GpsDeviceMode) && modesExportValueMap.ContainsKey(prove.GpsDeviceMode)
                                    ? modesExportValueMap[prove.GpsDeviceMode]
                                    : ""),
                                    ("InstallMethod", !string.IsNullOrEmpty(prove.InstallMethod) && installMethodValueMap.ContainsKey(prove.InstallMethod)
                                    ? installMethodValueMap[prove.InstallMethod]
                                    : ""),
                                    ("SimCardNumber", prove.SimCardNumber),
                                    ("NetworkAccessDateYear",  prove.NetworkAccessDate?.Year.ToString()),
                                    ("NetworkAccessDateMonth", prove.NetworkAccessDate?.Month.ToString()),
                                    ("NetworkAccessDateDay", prove.NetworkAccessDate?.Day.ToString()),
                                    ("HandledBy", prove.HandledBy),
                                    ("HandledByPhone", prove.HandledByPhone),
                                    ("Remarks", prove.Remarks),
                                    ("ServiceDateYear",  prove.CreateDateTime.Year.ToString()),
                                    ("ServiceDateMonth", prove.CreateDateTime.Month.ToString()),
                                    ("ServiceDateDay", prove.CreateDateTime.Day.ToString()),
                                    ("CarOwnerDateYear",  prove.CreateDateTime.Year.ToString()),
                                    ("CarOwnerDateMonth", prove.CreateDateTime.Month.ToString()),
                                    ("CarOwnerDateDay", prove.CreateDateTime.Day.ToString()),
                                    ("LinkName", proveTypeName),
                                };

            // 检查文件是否存在
            if (File.Exists(filePath))
            {
                try
                {
                    // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                    using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(fileName));
                    // 获取 PDF 表单对象
                    var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

                    String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();

                    //使用系统字体
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                    iText.Kernel.Font.PdfFont systemfont = PdfFontFactory.CreateFont(fontPath, "Identity-H", EmbeddingStrategy.PREFER_NOT_EMBEDDED);

                    foreach (var (fieldName, propertyValue) in fieldsToUpdate)
                    {
                        if (propertyValue.IsNotBlank())
                        {
                            // 填充表单域，字体
                            form.GetField(fieldName).SetValue(propertyValue, true).SetFont(systemfont);
                        }
                    }

                    // 关闭 PDF 文档
                    pdfDocument.Close();
                }
                catch (IOException ex)
                {
                    // 记录详细的异常信息
                    log.Error("GPS入网证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                    log.Error("GPS入网证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                    return Fail("生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员");
                }
                catch (Exception ex)
                {
                    log.Error("GPS入网证明生成电子档其他异常详情信息：" + ex.ToString());
                    log.Error("GPS入网证明生成电子档其他异常信息：" + ex.Message);
                    return Fail("生成电子档其他错误（" + ex.Message + "）,请联系管理员");
                }
            }
            else
            {
                return Fail("不存在打印模板,请联系管理员");
            }

            return status;
        }


        /// <summary>
        /// 下载智能视频入网证明电子档
        /// </summary>
        public async Task<(byte[] fileBytes, string fileName, string contentType)> DownloadIntelligentProveAsync(string batchPlaceAnOrderId, string[] ids, string downloadType)
        {
            downloadType = downloadType?.ToLower() ?? "owner";

            var query = _context.IntelligentVideoNetworkAccessProve.AsNoTracking().Where(x => !x.IsDeleted);
            if (ids != null && ids.Length > 0)
            {
                query = query.Where(x => ids.Contains(x.Id));
            }
            else if (batchPlaceAnOrderId.IsNotBlank())
            {
                query = query.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }
            else
            {
                throw new Exception("未指定需要下载的入网证明数据");
            }

            var proves = await query.ToListAsync();
            if (proves == null || proves.Count == 0)
            {
                throw new Exception("未找到需要下载的入网证明数据");
            }

            var notProves = proves.Where(x => x.IsPrinted && (x.ProveNumber == "" || x.ProveNumber == null)).Select(x => x.CarNum).ToList();
            if (notProves.Count > 0)
            {
                throw new Exception(notProves.Join(",") + "财务未打印，不能进行下载");
            }

            var isAll = downloadType == "all";
            var needZip = isAll || proves.Count > 1;

            var gpsRenewalProve = await _context.IntelligentVideoNetworkAccessProve
                                  .AsNoTracking()
                                  .Where(x => x.ProveNumber != null)
                                  .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                  .FirstOrDefaultAsync();

            long maxProveNumber = gpsRenewalProve != null
                ? long.Parse(gpsRenewalProve.ProveNumber)
                : 50435051000;
            maxProveNumber = Math.Max(maxProveNumber, 50435011200);

            if (!needZip)
            {
                var target = proves.First();
                if (target.ProveNumber.IsBlank())
                {
                    target.ProveNumber = (maxProveNumber + 1).ToString();
                }

                var fileUrl = ResolveIntelligentFileUrl(target, downloadType);
                if (fileUrl.IsBlank())
                {
                    throw new Exception("未找到可下载的文件");
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/', '\\'));
                if (!File.Exists(filePath))
                {
                    throw new Exception($"文件不存在:{fileUrl}");
                }
                _context.IntelligentVideoNetworkAccessProve.Update(target);
                await _context.SaveChangesAsync();

                var bytes = await File.ReadAllBytesAsync(filePath);
                var fileName = $"{target.CarNum}{Path.GetExtension(filePath)}";
                return (bytes, fileName, "application/octet-stream");
            }

            var tempZipPath = Path.Combine(Path.GetTempPath(), $"GPS入网证明_{DateTime.Now:yyyyMMddHHmmss}.zip");
            var filesAdded = 0;
            var useFolder = isAll && proves.Count > 1;

            using (var archive = ZipFile.Open(tempZipPath, ZipArchiveMode.Create))
            {
                var proNum = 1;

                foreach (var item in proves)
                {
                    if (item.ProveNumber.IsBlank())
                    {
                        item.ProveNumber = (maxProveNumber + proNum).ToString();
                        proNum++;
                    }

                    if (isAll || downloadType == "owner")
                    {
                        if (item.CarOwnerAllyProveUrlAddress.IsBlank())
                        {
                            var status = GeneratIntelligentProveFiles(item, "CarOwner", "①联：业户（车主）");
                            if (status.Success)
                            {
                                item.CarOwnerAllyProveUrlAddress = status.Data;
                            }
                        }

                        filesAdded += TryAddGpsFileToZip(archive, item.CarOwnerAllyProveUrlAddress, BuildIntelligentEntryName(item, item.CarOwnerAllyProveUrlAddress, true, isAll, useFolder));
                    }

                    if (isAll || downloadType == "manage")
                    {
                        if (item.CarrierManageAllyProveUrlAddress.IsBlank())
                        {
                            var status = GeneratIntelligentProveFiles(item, "CarrierManage", "③联：管理部门");
                            if (status.Success)
                            {
                                item.CarrierManageAllyProveUrlAddress = status.Data;
                            }
                        }
                        filesAdded += TryAddGpsFileToZip(archive, item.CarrierManageAllyProveUrlAddress, BuildIntelligentEntryName(item, item.CarrierManageAllyProveUrlAddress, false, isAll, useFolder));
                    }
                }
                _context.IntelligentVideoNetworkAccessProve.UpdateRange(proves);
                await _context.SaveChangesAsync();
            }

            if (filesAdded == 0)
            {
                File.Delete(tempZipPath);
                throw new Exception("没有找到可供下载的文件");
            }

            var zipBytes = await File.ReadAllBytesAsync(tempZipPath);
            File.Delete(tempZipPath);

            var zipName = proves.Count == 1 && proves.First().CarNum.IsNotBlank()
                ? $"{proves.First().CarNum}_智能视频入网证明.zip"
                : $"智能视频入网证明_{DateTime.Now:yyyyMMddHHmmss}.zip";

            return (zipBytes, zipName, "application/zip");
        }

        private string ResolveIntelligentFileUrl(IntelligentVideoNetworkAccessProveEntity item, string downloadType)
        {
            if (downloadType == "manage")
            {
                if (item.CarrierManageAllyProveUrlAddress.IsBlank())
                {
                    var status = GeneratIntelligentProveFiles(item, "CarrierManage", "③联：运管机构");
                    if (status.Success)
                    {
                        item.CarrierManageAllyProveUrlAddress = status.Data;
                    }
                }
            }
            else
            {
                if (item.CarOwnerAllyProveUrlAddress.IsBlank())
                {
                    var status = GeneratIntelligentProveFiles(item, "CarOwner", "①联：业户（车主）");
                    if (status.Success)
                    {
                        item.CarOwnerAllyProveUrlAddress = status.Data;
                    }
                }
            }
            return downloadType == "manage" ? item.CarrierManageAllyProveUrlAddress : item.CarOwnerAllyProveUrlAddress;
        }

        private static int TryAddIntelligentFileToZip(ZipArchive archive, string fileUrl, string entryName)
        {
            if (fileUrl.IsBlank() || entryName.IsBlank())
            {
                return 0;
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileUrl.TrimStart('/', '\\'));
            if (!File.Exists(filePath))
            {
                return 0;
            }

            var entry = archive.CreateEntry(entryName);
            using (var entryStream = entry.Open())
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                fileStream.CopyTo(entryStream);
            }

            return 1;
        }

        private static string BuildIntelligentEntryName(IntelligentVideoNetworkAccessProveEntity item, string fileUrl, bool isOwner, bool isAll, bool useFolder)
        {
            if (fileUrl.IsBlank())
            {
                return string.Empty;
            }

            var ext = Path.GetExtension(fileUrl);

            if (isAll)
            {
                if (useFolder)
                {
                    var folder = isOwner ? "业户（车主）联" : "运管机构联";
                    return $"{folder}/{item.CarNum}{ext}";
                }

                var label = isOwner ? "业户（车主）联" : "管理部门联";
                return $"{item.CarNum}{label}{ext}";
            }

            return $"{item.CarNum}{ext}";
        }

        private StatusDto GeneratIntelligentProveFiles(IntelligentVideoNetworkAccessProveEntity prove, string proveType, string proveTypeName)
        {
            var status = new StatusDto();
            status.Success = true;

            var template = "IntelligentVideoNetworkAccessProve.pdf";
            var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + template;
            string guid = Guid.NewGuid().ToString("N");

            var proveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "IntelligentVideoNetworkAccessProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + proveType + ".pdf";
            status.Data = proveUrlAddress;

            var fileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + proveUrlAddress;

            var colorsExportValueMap = new Dictionary<string, string>
                                                     {
                                                         { "黄色", "Yellow" },
                                                         { "蓝色", "Blue" },
                                                         { "黄绿", "YellowGreen" },
                                                         { "渐变绿", "GradientGreen" },
                                                         { "黑色", "Black" },
                                                         { "其他", "OtherColors" }
                                                     };

            var networkAccessTypeValueMap = new Dictionary<string, string>
                                                     {
                                                         { "初次入网", "FirstTime" },
                                                         { "转网接入", "Access" },
                                                     };

            var complyWithValueMap = new Dictionary<string, string>
                                                     {
                                                         { "是", "Yes" },
                                                         { "否", "No" },
                                                     };

            var installPositionValueMap = new Dictionary<string, string>
                                                     {
                                                         { "ADAS", "ADAS" },
                                                         { "DMS", "DMS" },
                                                         { "驾驶员", "Driver" },
                                                         { "前车门", "FrontCarDoor" },
                                                         { "后车门", "AfterCarDoor" },
                                                         { "前车厢", "FrontCarriage" },
                                                         { "后车厢", "AfterCarriage" },
                                                     };

            var installTestValueMap = new Dictionary<string, string>
                                                     {
                                                         { "定位数据测试", "PositioningData" },
                                                         { "行驶记录仪数据测试", "DrivingRecord" },
                                                         { "视频上传测试", "VideoUpload" },
                                                         { "驾驶行为检测数据测试", "DrivingBehavior" },
                                                         { "车辆运行检测数据测试", "VehicleOperation" },
                                                         { "语音播报测试", "VoiceBroadcast" },
                                                     };


            //表单域集合，左边为表单域名称，右边为填充的内容
            var fieldsToUpdate = new List<(string fieldName, string propertyValue)>{
                                    ("ProveNumber",prove.ProveNumber),
                                    ("CarOwner", prove.CarOwner),
                                    ("Contacts", prove.Contacts),
                                    ("ContactPhone", prove.ContactPhone),
                                    ("CarNum", prove.CarNum),
                                    ("Colors", !string.IsNullOrEmpty(prove.LicensePlateColor) && colorsExportValueMap.ContainsKey(prove.LicensePlateColor)
                                    ? colorsExportValueMap[prove.LicensePlateColor]
                                    : ""),
                                    ("FrameNumber", prove.FrameNumber),
                                    ("NetworkAccessType", !string.IsNullOrEmpty(prove.NetworkAccessType) && networkAccessTypeValueMap.ContainsKey(prove.NetworkAccessType)
                                    ? networkAccessTypeValueMap[prove.NetworkAccessType]
                                    : ""),
                                     ("ComplyWith", !string.IsNullOrEmpty(prove.ComplyWithSuBiao) && complyWithValueMap.ContainsKey(prove.ComplyWithSuBiao)
                                    ? complyWithValueMap[prove.ComplyWithSuBiao]
                                    : ""),
                                    ("AnnouncementBatch", prove.AnnouncementBatch),
                                    ("MonitoringDeviceModel", prove.MonitoringDeviceModel),
                                    ("Manufacturer", prove.Manufacturer),
                                    ("NetworkAccessDate", prove.NetworkAccessDate?.ToString("yyyy年MM月d日")),
                                    ("CameraNum", prove.CameraNum.ToString()),
                                    ("TestName", "林先业"),
                                    ("TestDate", prove.CreateDateTime.ToString("yyyy年MM月d日")),
                                    ("ServiceDateYear",  prove.CreateDateTime.Year.ToString()),
                                    ("ServiceDateMonth", prove.CreateDateTime.Month.ToString()),
                                    ("ServiceDateDay", prove.CreateDateTime.Day.ToString()),
                                    ("CarOwnerDateYear",  prove.CreateDateTime.Year.ToString()),
                                    ("CarOwnerDateMonth", prove.CreateDateTime.Month.ToString()),
                                    ("CarOwnerDateDay", prove.CreateDateTime.Day.ToString()),
                                    ("LinkName", proveTypeName),
                                };

            if (prove.InstallPosition.IsNotBlank())
            {
                var installPositionList = prove.InstallPosition.Split(",");
                foreach (var key in installPositionList)
                {
                    if (!installPositionValueMap.TryGetValue(key, out var fieldName))
                        continue;

                    fieldsToUpdate.Add((fieldName, "Yes"));
                }
            }
            if (prove.InstallTest.IsNotBlank())
            {
                var installTestList = prove.InstallTest.Split(",");
                foreach (var key in installTestList)
                {
                    if (!installTestValueMap.TryGetValue(key, out var fieldName))
                        continue;

                    fieldsToUpdate.Add((fieldName, "Yes"));
                }
            }

            // 检查文件是否存在
            if (File.Exists(filePath))
            {
                try
                {
                    // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                    using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(fileName));
                    // 获取 PDF 表单对象
                    var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

                    String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();
                    //使用系统字体
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                    iText.Kernel.Font.PdfFont systemfont = PdfFontFactory.CreateFont(fontPath, "Identity-H", EmbeddingStrategy.PREFER_NOT_EMBEDDED);

                    foreach (var (fieldName, propertyValue) in fieldsToUpdate)
                    {
                        if (propertyValue.IsNotBlank())
                        {
                            // 填充表单域，字体
                            form.GetField(fieldName).SetValue(propertyValue, true).SetFont(systemfont);
                        }
                    }

                    // 关闭 PDF 文档
                    pdfDocument.Close();
                }
                catch (IOException ex)
                {
                    // 记录详细的异常信息
                    log.Error("智能入网证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                    log.Error("智能入网证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                    return Fail("生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员");
                }
                catch (Exception ex)
                {
                    log.Error("智能入网证明生成电子档其他异常详情信息：" + ex.ToString());
                    log.Error("智能入网证明生成电子档其他异常信息：" + ex.Message);
                    return Fail("生成电子档其他错误（" + ex.Message + "）,请联系管理员");
                }
            }
            else
            {
                return Fail("不存在打印模板,请联系管理员");
            }

            return status;
        }

        /// <summary>
        /// 入网证明设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        public async Task<List<NetworkAccessProveEquipmentMessageDto>> GetNetworkAccessProveEquipmentMessageDataAsync(string q)
        {
            List<NetworkAccessProveEquipmentMessageDto> dtoList = new();

            var query = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted);

            if (q.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentModel.Contains(q));
            }

            var queryList = await query.ToListAsync();

            foreach(var item in queryList)
            {
                NetworkAccessProveEquipmentMessageDto dto = new();
                dto.Id = item.Id;
                dto.EquipmentModelAndBatch = item.Batch.IsNotBlank() ? item.EquipmentModel + "(" + item.Batch + ")" : item.EquipmentModel;
                dto.EquipmentModel = item.EquipmentModel;
                dto.Manufacturer = item.Manufacturer;
                dto.Batch = item.Batch;
                dto.GpsDeviceType = item.GpsDeviceType;
                dto.GpsDeviceMode = item.GpsDeviceMode;

                dtoList.Add(dto);
            }

            return dtoList;
        }

        /// <summary>
        /// Gps入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> GPSNetworkAccessUploadDataAsync(IFormFile files, string userName)
        {
            //导入数据总数
            int sum = 0;
            bool isAddBool = false; //用于判断是否存储成功

            //验证车辆信息表列表字段  间隔符用英文，
            string column = "所属人(必填),车牌号,车载号,车架号,SIM卡号,设备名称,入网时间,车主,联系人,联系电话,车辆类型,车辆品牌,车辆型号,准牵引总质量(Kg),核定载质量(Kg),核定载客数(人),车载终端型号,生产厂家,交通运输部公告批次,卫星定位模块型号,卫星定位装置模式,经办人,经办人手机,备注";
            try
            {
                if (files.Length > 0)
                {
                    DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "GPS入网证明", true, files.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ColumnsEqulsColumnString(data, column);
                    //列表字段不符合直接返回
                    if (!flag)
                    {
                        return "列表字段不符合，请核对GPS入网证明不完整信息表列表字段";
                    }

                    //获取用户跟入网证明设备信息的数据
                    var queryUsersList = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职").ToList();
                    var queryNetworkAccessProveEquipmentMessageList = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted).ToList();

                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");//批量导入的id
                            List<GpsNetworkAccessProveEntity> list = new(); //存储gps入网导入数据
                            foreach (DataRow rows in data.Rows)
                            {
                                if (sum == 0)
                                {
                                    sum++;
                                    continue;
                                }

                                //获取要存储的gps入网证明，但类型有错或者报错时会返回字符串
                                var entity = GetGpsNetworkAccessProveUploadData(sum, rows, batchPlaceAnOrderId, userName, queryUsersList, queryNetworkAccessProveEquipmentMessageList);

                                if (entity is GpsNetworkAccessProveEntity entity1)// 验证成功，返回了一个实体
                                {
                                    list.Add(entity1); 
                                }
                                else if (entity is string @string)// 验证失败，返回了错误消息
                                {
                                    return @string;
                                }

                                sum++;
                            }

                            if(list.Count > 0)
                            {
                                await _context.GpsNetworkAccessProve.AddRangeAsync(list);
                            }
                            isAddBool = await _context.SaveChangesAsync() > 0; 
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            log.Error("GPS信息入网证明不完整信息导入报错：" + ex.Message);
                            return "第" + sum + "条数据 -" + ex.Message + "报错";
                        }
                    }
                    if (isAddBool && sum > 1)
                    {
                        return "导入成功 " + "导入：" + (sum - 1) + "条数据";
                    }
                    else
                    {
                        return "导入失败";
                    }
                }
                else
                {
                    return "文件为空，请选择文件";
                }
            }
            catch (Exception ex)
            {
                log.Error("GPS信息入网证明不完整信息导入报错：" + ex.Message);
                return "报错：" + ex.Message;
            }
        }

        /// <summary>
        /// 智能视频入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> IntelligentVideoNetworkAccessUploadDataAsync(IFormFile files, string userName)
        {
            //导入数据总数
            int sum = 0;
            bool isAddBool = false; //用于判断是否存储成功

            //验证车辆信息表列表字段  间隔符用英文，
            string column = "所属人(必填),车牌号,车载号,车架号,设备名称,入网时间,车主,联系人,联系电话,监控装置型号,生产厂家,摄像头数量,备注";
            try
            {
                if (files.Length > 0)
                {
                    DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "智能视频入网证明", true, files.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ColumnsEqulsColumnString(data, column);
                    //列表字段不符合直接返回
                    if (!flag)
                    {
                        return "列表字段不符合，请核对智能视频入网证明不完整信息表列表字段";
                    }

                    //获取用户跟入网证明设备信息的数据
                    var queryUsersList = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职").ToList();
                    var queryNetworkAccessProveEquipmentMessageList = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted).ToList();

                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");//批量导入的id
                            List<IntelligentVideoNetworkAccessProveEntity> list = new(); //存储gps入网导入数据
                            foreach (DataRow rows in data.Rows)
                            {
                                if (sum == 0)
                                {
                                    sum++;
                                    continue;
                                }

                                //获取要存储的智能视频入网证明，但类型有错或者报错时会返回字符串
                                var entity = GetIntelligentVideoNetworkAccessProveUploadData("监控装置型号", sum, rows, batchPlaceAnOrderId, userName, queryUsersList, queryNetworkAccessProveEquipmentMessageList);

                                if (entity is IntelligentVideoNetworkAccessProveEntity entity1)// 验证成功，返回了一个实体
                                {
                                    list.Add(entity1);
                                }
                                else if (entity is string @string)// 验证失败，返回了错误消息
                                {
                                    return @string;
                                }

                                sum++;
                            }

                            if (list.Count > 0)
                            {
                                await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(list);
                            }
                            isAddBool = await _context.SaveChangesAsync() > 0;
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            log.Error("智能视频信息入网证明不完整信息导入报错：" + ex.Message);
                            return "第" + sum + "条数据 -" + ex.Message + "报错";
                        }
                    }
                    if (isAddBool && sum > 1)
                    {
                        return "导入成功 " + "导入：" + (sum - 1) + "条数据";
                    }
                    else
                    {
                        return "导入失败";
                    }
                }
                else
                {
                    return "文件为空，请选择文件";
                }
            }
            catch (Exception ex)
            {
                log.Error("智能视频信息入网证明不完整信息导入报错：" + ex.Message);
                return "报错：" + ex.Message;
            }
        }

        /// <summary>
        /// Gps跟智能视频入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> GPSAndIntelligentVideoNetworkAccessUploadDataAsync(IFormFile files, string userName)
        {
            //导入数据总数
            int sum = 0;
            bool isAddBool = false; //用于判断是否存储成功

            //验证车辆信息表列表字段  间隔符用英文，
            string column = "所属人(必填),车牌号,车载号,车架号,SIM卡号,设备名称,入网时间,车主,联系人,联系电话,车辆类型,车辆品牌,车辆型号,准牵引总质量(Kg),核定载质量(Kg),核定载客数(人),车载终端型号,生产厂家,交通运输部公告批次,卫星定位模块型号,卫星定位装置模式,摄像头数量,经办人,经办人手机,备注";
            try
            {
                if (files.Length > 0)
                {
                    DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "GPS跟智能视频入网证明", true, files.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ColumnsEqulsColumnString(data, column);
                    //列表字段不符合直接返回
                    if (!flag)
                    {
                        return "列表字段不符合，请核对GPS跟智能视频入网证明不完整信息表列表字段";
                    }

                    //获取用户跟入网证明设备信息的数据
                    var queryUsersList = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职").ToList();
                    var queryNetworkAccessProveEquipmentMessageList = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted).ToList();

                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            var gpsBatchPlaceAnOrderId = Guid.NewGuid().ToString("N");//批量导入的id
                            var intelligentVideoBatchPlaceAnOrderId = Guid.NewGuid().ToString("N");//批量导入的id
                            List<GpsNetworkAccessProveEntity> gpsList = new(); //存储gps入网导入数据
                            List<IntelligentVideoNetworkAccessProveEntity> intelligentVideoList = new(); //存储智能视频入网导入数据
                            foreach (DataRow rows in data.Rows)
                            {
                                if (sum == 0)
                                {
                                    sum++;
                                    continue;
                                }

                                //获取要存储的gps入网证明，但类型有错或者报错时会返回字符串
                                var gpsEntity = GetGpsNetworkAccessProveUploadData(sum, rows, gpsBatchPlaceAnOrderId, userName, queryUsersList, queryNetworkAccessProveEquipmentMessageList);

                                if (gpsEntity is GpsNetworkAccessProveEntity gpsEntity1)// 验证成功，返回了一个实体
                                {
                                    gpsList.Add(gpsEntity1);
                                }
                                else if (gpsEntity is string @string)// 验证失败，返回了错误消息
                                {
                                    return @string;
                                }

                                //获取要存储的智能视频入网证明，但类型有错或者报错时会返回字符串
                                var intelligentVideoEentity = GetIntelligentVideoNetworkAccessProveUploadData("车载终端型号", sum, rows, intelligentVideoBatchPlaceAnOrderId, userName, queryUsersList, queryNetworkAccessProveEquipmentMessageList);
                                if (intelligentVideoEentity is IntelligentVideoNetworkAccessProveEntity intelligentVideoEntity1)// 验证成功，返回了一个实体
                                {
                                    intelligentVideoList.Add(intelligentVideoEntity1);
                                }
                                else if (intelligentVideoEentity is string @string)// 验证失败，返回了错误消息
                                {
                                    return @string;
                                }

                                sum++;
                            }

                            if (gpsList.Count > 0)
                            {
                                await _context.GpsNetworkAccessProve.AddRangeAsync(gpsList);
                            }
                            if (intelligentVideoList.Count > 0)
                            {
                                await _context.IntelligentVideoNetworkAccessProve.AddRangeAsync(intelligentVideoList);
                            }
                            isAddBool = await _context.SaveChangesAsync() > 0;
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            log.Error("GPS跟智能视频入网证明不完整信息导入报错：" + ex.Message);
                            return "第" + sum + "条数据 -" + ex.Message + "报错";
                        }
                    }
                    if (isAddBool && sum > 1)
                    {
                        return "导入成功 " + "导入：" + (sum - 1) + "条数据";
                    }
                    else
                    {
                        return "导入失败";
                    }
                }
                else
                {
                    return "文件为空，请选择文件";
                }
            }
            catch (Exception ex)
            {
                log.Error("GPS跟智能视频入网证明不完整信息导入报错：" + ex.Message);
                return "报错：" + ex.Message;
            }
        }

        /// <summary>
        /// 返回Gps入网证明导入数据
        /// </summary>
        /// <param name="sum">导入的数据条数</param>
        /// <param name="rows">导入的数据</param>
        /// <param name="batchPlaceAnOrderId">批量导入id</param>
        /// <param name="userName">操作人</param>
        /// <param name="queryUsersList">用户集合</param>
        /// <param name="queryNetworkAccessProveEquipmentMessageList">入网证明设备信息集合</param>
        /// <returns></returns>
        private static object GetGpsNetworkAccessProveUploadData(int sum, DataRow rows, string batchPlaceAnOrderId, string userName, List<UserEntity> queryUsersList, List<NetworkAccessProveEquipmentMessageEntity> queryNetworkAccessProveEquipmentMessageList)
        {
            GpsNetworkAccessProveEntity entity = new();
            entity.Init();
            entity.Creator = userName;

            if (rows["所属人(必填)"].ToString() == null || rows["所属人(必填)"].ToString() == "")
            {
                return "第" + sum + "条数据 -" + "所属人必填";
            }
            else
            {
                var usersName = rows["所属人(必填)"].ToString().Replace(" ", "");
                var queryUser = queryUsersList.FirstOrDefault(x => x.RealName == usersName);
                if (queryUser == null)
                {
                    return "第" + sum + "条数据 -" + "-系统不存在用户：" + usersName + "\r\n" + "请和系统管理员了解相关信息";
                }
                entity.BelongingBusiness = queryUser.RealName;
                entity.BelongingBusinessId = queryUser.Id;
            }
            entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;
            entity.CarNum = rows["车牌号"].ToString().Replace(" ", "");
            entity.FrameNumber = rows["车架号"].ToString().Replace(" ", "");
            entity.TerminalID = rows["车载号"].ToString().Replace(" ", "");
            entity.SimCardNumber = rows["SIM卡号"].ToString().Replace(" ", "");
            entity.EquipmentName = rows["设备名称"].ToString().Replace(" ", "");
            if (rows["入网时间"].ToString() != null && rows["入网时间"].ToString() != "")
            {
                //验证日期
                if (DateTime.TryParse(rows["入网时间"].ToString(), out DateTime dt))
                {
                    entity.NetworkAccessDate = dt;
                }
                else
                {
                    return "第" + sum + "条数据 -" + "入网时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                }
            }
            entity.CarOwner = rows["车主"].ToString().Replace(" ", "");
            entity.Contacts = rows["联系人"].ToString().Replace(" ", "");
            entity.ContactPhone = rows["联系电话"].ToString().Replace(" ", "");
            entity.CarBrand = rows["车辆品牌"].ToString().Replace(" ", "");
            entity.CarType = rows["车辆类型"].ToString().Replace(" ", "");
            entity.CarModel = rows["车辆型号"].ToString().Replace(" ", "");
            entity.QuasiTractionTotalMass = rows["准牵引总质量(Kg)"].ToString().Replace(" ", "");
            entity.ApprovedLoadCapacity = rows["核定载质量(Kg)"].ToString().Replace(" ", "");
            entity.ApprovedPassengerCapacity = rows["核定载客数(人)"].ToString().Replace(" ", "");
            if (rows["车载终端型号"].ToString() != null && rows["车载终端型号"].ToString() != "")
            {
                var vehicleTerminalModel = rows["车载终端型号"].ToString().Replace(" ", "");
                var produceFactory = rows["生产厂家"].ToString().Replace(" ", "");
                var announcementBatch = rows["交通运输部公告批次"].ToString().Replace(" ", "");
                var gpsDeviceType = rows["卫星定位模块型号"].ToString().Replace(" ", "");

                var queryNetworkAccessProveEquipmentMessage = queryNetworkAccessProveEquipmentMessageList.FirstOrDefault(x => !x.IsDeleted && x.EquipmentModel == vehicleTerminalModel);
                if (queryNetworkAccessProveEquipmentMessage != null)
                {
                    var equipmentMessage = queryNetworkAccessProveEquipmentMessage.EquipmentModel + queryNetworkAccessProveEquipmentMessage.Manufacturer + queryNetworkAccessProveEquipmentMessage.Batch;
                    var uploadequipmentMessage = vehicleTerminalModel + produceFactory + announcementBatch;
                    if (equipmentMessage == uploadequipmentMessage)
                    {
                        entity.VehicleTerminalModel = vehicleTerminalModel;
                        entity.ProduceFactory = produceFactory;
                        entity.AnnouncementBatch = announcementBatch;
                        entity.GpsDeviceType = gpsDeviceType;
                    }
                    else
                    {
                        return "第" + sum + "条数据 -" + "设备型号信息跟系统数据不匹配，请确认设备型号信息是否正确" + "\r\n" + "系统设备型号信息为" + equipmentMessage + "\r\n" + "您导入的信息为：" + uploadequipmentMessage;
                    }
                }
                else
                {
                    return "第" + sum + "条数据 -" + "系统不存在设备型号为：" + vehicleTerminalModel + "的数据，请联系管理员添加";
                }
            }
            if (rows["卫星定位装置模式"].ToString() != null && rows["卫星定位装置模式"].ToString() != "")
            {
                var gpsDeviceMode = rows["卫星定位装置模式"].ToString().Replace(" ", "");
                var gpsDeviceModeSet = new HashSet<string>
                                       {
                                           "GPS",
                                           "北斗",
                                           "GPS/北斗双模",
                                           "其他"
                                       };

                // 校验
                if (!gpsDeviceModeSet.Contains(gpsDeviceMode))
                {
                    return $"第{sum}条数据 {gpsDeviceMode}- 卫星定位装置模式不符合 {string.Join(",", gpsDeviceModeSet)}";
                }

                entity.GpsDeviceMode = gpsDeviceMode;
            }
            entity.HandledBy = rows["经办人"].ToString();
            entity.HandledByPhone = rows["经办人手机"].ToString();
            entity.Remarks = rows["备注"].ToString();
            entity.HandleState = "已下单,未处理";
            entity.ProveType = "不完整信息单";

            // 如果没有出现错误，返回实体
            return entity;
        }

        /// <summary>
        /// 返回智能视频入网证明导入数据
        /// </summary>
        /// <param name="monitoringDeviceModelNameStr">用于辨别是智能视频还是开双单的表格，智能视频的名称为监控装置型号，开双单的名称为车载终端型号</param>
        /// <param name="sum">导入的数据条数</param>
        /// <param name="rows">导入的数据</param>
        /// <param name="batchPlaceAnOrderId">批量导入id</param>
        /// <param name="userName">操作人</param>
        /// <param name="queryUsersList">用户集合</param>
        /// <param name="queryNetworkAccessProveEquipmentMessageList">入网证明设备信息集合</param>
        /// <returns></returns>
        private static object GetIntelligentVideoNetworkAccessProveUploadData(string monitoringDeviceModelNameStr,int sum, DataRow rows, string batchPlaceAnOrderId, string userName, List<UserEntity> queryUsersList, List<NetworkAccessProveEquipmentMessageEntity> queryNetworkAccessProveEquipmentMessageList)
        {
            IntelligentVideoNetworkAccessProveEntity entity = new();
            entity.Init();
            entity.Creator = userName;

            if (rows["所属人(必填)"].ToString() == null || rows["所属人(必填)"].ToString() == "")
            {
                return "第" + sum + "条数据 -" + "所属人必填";
            }
            else
            {
                var usersName = rows["所属人(必填)"].ToString().Replace(" ", "");
                var queryUser = queryUsersList.FirstOrDefault(x => x.RealName == usersName);
                if (queryUser == null)
                {
                    return "第" + sum + "条数据 -" + "-系统不存在用户：" + usersName + "\r\n" + "请和系统管理员了解相关信息";
                }
                entity.BelongingBusiness = queryUser.RealName;
                entity.BelongingBusinessId = queryUser.Id;
            }
            entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;
            entity.CarNum = rows["车牌号"].ToString().Replace(" ", "");
            entity.FrameNumber = rows["车架号"].ToString().Replace(" ", "");
            entity.TerminalID = rows["车载号"].ToString().Replace(" ", "");
            entity.EquipmentName = rows["设备名称"].ToString().Replace(" ", "");
            if (rows["入网时间"].ToString() != null && rows["入网时间"].ToString() != "")
            {
                //验证日期
                if (DateTime.TryParse(rows["入网时间"].ToString(), out DateTime dt))
                {
                    entity.NetworkAccessDate = dt;
                }
                else
                {
                    return "第" + sum + "条数据 -" + "入网时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                }
            }
            entity.CarOwner = rows["车主"].ToString().Replace(" ", "");
            entity.Contacts = rows["联系人"].ToString().Replace(" ", "");
            entity.ContactPhone = rows["联系电话"].ToString().Replace(" ", "");
            if (rows[monitoringDeviceModelNameStr].ToString() != null && rows[monitoringDeviceModelNameStr].ToString() != "")
            {
                var monitoringDeviceModel = rows[monitoringDeviceModelNameStr].ToString().Replace(" ", "");
                var manufacturer = rows["生产厂家"].ToString().Replace(" ", "");

                var queryNetworkAccessProveEquipmentMessage = queryNetworkAccessProveEquipmentMessageList.FirstOrDefault(x => !x.IsDeleted && x.EquipmentModel == monitoringDeviceModel);
                if (queryNetworkAccessProveEquipmentMessage != null)
                {
                    var equipmentMessage = queryNetworkAccessProveEquipmentMessage.EquipmentModel + queryNetworkAccessProveEquipmentMessage.Manufacturer;
                    var uploadequipmentMessage = monitoringDeviceModel + manufacturer;
                    if (equipmentMessage == uploadequipmentMessage)
                    {
                        entity.MonitoringDeviceModel = monitoringDeviceModel;
                        entity.Manufacturer = manufacturer;
                    }
                    else
                    {
                        return "第" + sum + "条数据 -" + "设备型号信息跟系统数据不匹配，请确认设备型号信息是否正确" + "\r\n" + "系统设备型号信息为" + equipmentMessage + "\r\n" + "您导入的信息为：" + uploadequipmentMessage;
                    }
                }
                else
                {
                    return "第" + sum + "条数据 -" + "系统不存在设备型号为：" + monitoringDeviceModel + "的数据，请联系管理员添加";
                }
            }
            if (rows["摄像头数量"].ToString() != null && rows["摄像头数量"].ToString() != "")
            {
                if (!int.TryParse(rows["摄像头数量"].ToString(), out int temp))
                {
                    return "第" + sum + "条数据 -" + "摄像头数量格式不对，请输入数字";
                }
                else
                {
                    entity.CameraNum = temp;
                }
            }
            entity.Remarks = rows["备注"].ToString();
            entity.HandleState = "已下单,未处理";
            entity.ProveType = "不完整信息单";

            // 如果没有出现错误，返回实体
            return entity;
        }
    }
}
