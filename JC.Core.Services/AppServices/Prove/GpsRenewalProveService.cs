using iText.Forms;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Prove;
using JC.Core.Models;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;
using Aspose.Pdf.Devices;
using JC.Core.Models.Enum;
using System.Data;
using Microsoft.AspNetCore.Http;
using Jcts.Core.Infrastructure.Utilities;
using OfficeOpenXml;
using JctsSafe.Core.Infrastructure.Utilities;
using JC.Core.Models.Filters;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.XJData;
using Aspose.Pdf;
using JC.Core.Services.AppServices.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.Notifications;
using Microsoft.Extensions.Options;

namespace JC.Core.Services.AppServices.Prove
{
    /// <summary>
    /// GPS续费证明逻辑层
    /// </summary>
    public class GpsRenewalProveService : IGpsRenewalProveService
    {
        private readonly DingTalkSetting _dingTalkSetting;
        private readonly MySQLContext _context;
        private readonly ISysService _sysService;
        private readonly IDataCacheService _dataCacheService;
        private readonly INotificationLogService _notificationLogService;
        private readonly IDingTalkService _dingTalkService;
        private readonly INotificationService _notificationService;
        private readonly INotificationConfigService _notificationConfigService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public GpsRenewalProveService(MySQLContext context,
                                      IDataCacheService dataCacheService,
                                      ISysService sysService,
                                      IDingTalkService dingTalkService,
                                      INotificationService notificationService,
                                      INotificationLogService notificationLogService,
                                      INotificationConfigService notificationConfigService, 
                                      IOptionsSnapshot<DingTalkSetting> opt)
        {
            _context = context;
            _dataCacheService = dataCacheService;
            _sysService = sysService;
            _dingTalkService = dingTalkService;
            _notificationService = notificationService;
            _notificationLogService = notificationLogService;
            _notificationConfigService = notificationConfigService;
            _dingTalkSetting = opt.Value;
        }

        /// <summary>
        /// GPS续费证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> SearchAsync(GpsRenewalProveFiters filters)
        {
            var queryGpsRenewalProve = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

            if (filters.UserName.IsNotBlank() && !filters.IsSuperAdminFlag)
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.Creator == filters.UserName || x.BelongingBusiness == filters.UserName);
            }
            if (filters.CarOwner.IsNotBlank())
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
            }
            if (filters.StartCreateDateTime != null)
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();

                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.Creator == userName);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if(filters.GeneratedState.IsNotBlank() && filters.GeneratedState != "全部")
            {
                queryGpsRenewalProve = queryGpsRenewalProve.Where(x => x.GeneratedState == filters.GeneratedState);
            }

            var queryGpsRenewalProveList = await (from g in queryGpsRenewalProve
                                                  select new GpsRenewalProveDto
                                                  {
                                                      Id = g.Id,
                                                      CarOwner = g.CarOwner,
                                                      Creator = g.Creator,
                                                      CreateDateTime = g.CreateDateTime,
                                                      BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                      BelongingBusiness = g.BelongingBusiness,
                                                      GeneratedState = g.GeneratedState,
                                                      PrintedHandleState = g.PrintedHandleState,
                                                      FreightHandleState = g.FreightHandleState,
                                                      CarNum = g.CarNum,
                                                      TerminalID = g.TerminalID,
                                                      ProveNumber = g.ProveNumber,
                                                  }).ToListAsync();

            var queryGroupByList = queryGpsRenewalProveList;

            if (filters.CarNum.IsNotBlank())
            {
                queryGroupByList = queryGroupByList.Where(x => x.CarNum.IsNotBlank() && x.CarNum.Contains(filters.CarNum)).ToList();
            }
            if (filters.TerminalID.IsNotBlank())
            {
                queryGroupByList = queryGroupByList.Where(x =>x.TerminalID.IsNotBlank() &&  x.TerminalID.Contains(filters.TerminalID)).ToList();
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                queryGroupByList = queryGroupByList.Where(x =>x.ProveNumber.IsNotBlank() && x.ProveNumber.Contains(filters.ProveNumber)).ToList();
            }

            queryGroupByList = queryGroupByList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BatchPlaceAnOrderId).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroupByList.Skip(skip).Take(filters.rows).ToList();

            var queryBatchPlaceAnOrderIdArray = queryList.Select(x => x.BatchPlaceAnOrderId).ToArray();
            var gpsRenewalProveList = queryGpsRenewalProveList.Where(x => queryBatchPlaceAnOrderIdArray.Contains(x.BatchPlaceAnOrderId)).ToList();

            foreach (var item in queryList)
            {
                var list = gpsRenewalProveList.Where(x => x.BatchPlaceAnOrderId == item.BatchPlaceAnOrderId).ToList();
                item.CarSum = list.Count;
                item.CarNum = list.Select(x => x.CarNum).ToArray().Join(",");

                var generatedStateCount = list.Where(x => x.GeneratedState == "已生成").ToList().Count;
                item.GeneratedState = generatedStateCount == 0 ? "待生成" : (generatedStateCount == list.Count ? "已完全生成" : "未完全生成");
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList.ToList(),
                records = queryGroupByList.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetBasicInformationAsync(GpsRenewalProveFiters filters)
        {
            if (filters == null || (filters.CostomerUnit.IsBlank() && filters.CarNum.IsBlank() && filters.TerminalID.IsBlank() && filters.BelongingBusinessId.IsBlank() && filters.BusinessId.IsBlank() && filters.UseState.IsBlank() && filters.CarNumArray == null && filters.TerminalIDArray == null))
            {
                return new PagedResult<BasicInformationDto>
                {
                    rows = null,
                    records = 0,
                    page = filters.page,
                    pagesize = filters.rows
                };
            }

            var query = await QueryBasicInformation(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from i in query
                                   select new BasicInformationDto
                                   {
                                       Id = i.Id,
                                       CostomerUnit = i.CostomerUnit,
                                       CarNum = i.CarNum,
                                       TerminalID = i.TerminalID,
                                       CarType = i.CarType,
                                       EquipmentName = i.EquipmentName,
                                       BelongingBusiness = i.BelongingBusiness,
                                       Business = i.Business,
                                       InstallDate = i.InstallDate,
                                       NextTimePayDate = i.NextTimePayDate,
                                       UseState = i.UseState,
                                   }).OrderByDescending(x => x.CarNum).Skip(skip).Take(filters.rows).ToListAsync();

            var idArray = queryList.Select(x => x.Id).ToArray();
            var carNumArray = queryList.Select(x => x.CarNum).ToArray();

            var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && idArray.Contains(x.BasicInformationId)).ToListAsync();


            CXCarFilter cXCarFilter = new();
            cXCarFilter.CarNumArray = carNumArray;
            cXCarFilter.page = 1;
            cXCarFilter.rows = 50;
            var result = await _sysService.GetCarInfo(cXCarFilter);

            var carAbnormalDtoList = result.rows.Any() ? result.rows : null;

            foreach (var item in queryList)
            {
                var proves = queryGpsRenewalProveList
                            .Where(x => x.BasicInformationId == item.Id)
                            .OrderByDescending(x => x.ServeValidLastDate)
                            .ToList();
                var latestProve = proves.FirstOrDefault();
                var waitGenerateProve = proves.FirstOrDefault(x => x.GeneratedState == "待生成");

                item.WaitDisposeProve = waitGenerateProve == null ? "否" : "是";
                item.ServeValidLastDate = latestProve?.ServeValidLastDate;

                if (carAbnormalDtoList != null)
                {
                    var carAbnormalDto = carAbnormalDtoList.FirstOrDefault(x => item.CarNum == x.CarNum && item.TerminalID == x.TerminalID);
                    item.AbnormalDateStr = carAbnormalDto?.AbnormalDate?.ToString("yyyy-MM-dd HH:mm:ss");
                }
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
        /// 基础资料查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private async Task<IQueryable<BasicInformationEntity>> QueryBasicInformation(GpsRenewalProveFiters filters)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted);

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
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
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
        /// <param name="query"></param>
        private async Task CacheNoExistCarNum(GpsRenewalProveFiters filters, IQueryable<BasicInformationEntity> query)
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
        /// 校验基础资料
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="isSuperAdminFlag">是否拥有超级管理员角色</param>
        /// <param name="isIssuedAllRenewalProveFlag">是否拥有开具所有续费证明角色</param>
        /// <param name="userId">当前登录人</param>
        /// <returns></returns>
        public async Task<string> IsVerifyBasicInformationAsync(string[] ids, bool isSuperAdminFlag, bool isIssuedAllRenewalProveFlag, string userId)
        {
            var result = "";

            var queryBasicInformationList = await _context.BasicInformation.Where(x => ids.Contains(x.Id)).ToListAsync();

            var queryStateList = queryBasicInformationList.Where(x => x.UseState == "退网" || x.UseState == "暂停" || x.UseState == "转卖").ToList();
            var queryCarTypeList = queryBasicInformationList.Where(x => x.UseState != "退网" && x.UseState != "暂停" && x.CarType == "行业车" && x.BelongingBusinessId != userId).ToList();

            if (queryStateList.Count > 0)
            {
                var carNumArrayString = queryStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "是退网或暂停车辆或转卖车辆，请恢复使用后再来下续费证明单";
            }

            //超级管理员、开具所有续费证明不用校验
            if (queryCarTypeList.Count > 0 && !isSuperAdminFlag && !isIssuedAllRenewalProveFlag)
            {
                var carNumArrayString = queryCarTypeList.Select(x => x.CarNum).ToArray().Join(",");
                result += "\n" + carNumArrayString + "是行业车并且所属业务员不是你，请更改所属业务员为你再来下续费证明单";
            }

            var basicInformationIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();
            var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.RevertFreightHandleState == "待处理" && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();
            if (queryGpsRenewalProveList.Count > 0)
            {
                var carNumArrayString = queryGpsRenewalProveList.Select(x => x.CarNum).ToArray().Join(",");
                result += "\n" + carNumArrayString + "上一张证明已作废，财务未还原货运时间，不能下续费证明单";
            }


            if (result == "")
            {
                result = "成功";
            }

            return result;
        }

        /// <summary>
        /// 返回要开GPS入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        public async Task<List<GpsRenewalProveDto>> GetGpsRenewalProveCarDataListAsync(string idArrayStr)
        {
            List<GpsRenewalProveDto> list = new();

            var idArray = idArrayStr.Split(",");

            if (idArray != null && idArray.Length > 0)
            {
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

                foreach (var item in queryBasicInformationList)
                {
                    GpsRenewalProveDto dto = new();
                    dto.Id = item.Id;
                    dto.NextTimePayDate = item.NextTimePayDate;
                    dto.CarNum = item.CarNum;
                    dto.TerminalID = item.TerminalID;
                    dto.IsPrintedStr = "否";
                    dto.IsFreightStr = "是";
                    dto.Money = 0;
                    dto.EquipmentName = item.EquipmentName;
                    dto.NetworkAccessDate = item.InstallDate;
                    dto.CarOwner = "";
                    dto.VehicleTerminalModel = "";
                    dto.ProduceFactory = "";
                    dto.AnnouncementBatch = "";
                    dto.LicensePlateColor = "";
                    dto.GpsDeviceMode = "";
                    dto.LastOnlineDate = null;
                    dto.ServeValidStartDate = item.NextTimePayDate;
                    dto.ServeValidLastDate = item.NextTimePayDate.Value.AddYears(1);
                    dto.ProveRemarks = "24小时服务热线0898-66669549  66679549";
                    dto.Remarks = "";

                    list.Add(dto);
                }
            }

            return list;
        }

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="gpsRenewalProveAddDataList">要下单的gps续费证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <param name="userId">操作人Id</param>
        /// <returns></returns>
        public async Task<bool> GpsRenewalProvePlaceAnOrderAsync(List<GpsRenewalProveDto> gpsRenewalProveAddDataList, string belongingBusiness, string belongingBusinessId, string userName, string userId)
        {
            var basicInformationIdArray = gpsRenewalProveAddDataList.Select(x => x.Id).ToArray();
            var queryGpsRenewalProveList =await _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();

            var installPaymentList =await _context.InstallPayment.Where(x => !x.IsDeleted && x.CheckStatus == "已审核" && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();
            var serviceFeeRecordsList =await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.CheckStatus == "已审核" && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

            List<GpsRenewalProveEntity> entityList = new();

            var batchPlaceAnOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in gpsRenewalProveAddDataList)
            {
                GpsRenewalProveEntity entity = new();
                entity.Init();
                entity.Creator = userName;
                entity.IsInvalidated = false;
                entity.IsPrinted = item.IsPrintedStr == "是";
                entity.PrintedHandleState = entity.IsPrinted ? "待处理" : "无需处理";
                entity.IsFreight = item.IsFreightStr == "是";
                entity.FreightHandleState = entity.IsFreight ? "待处理" : "无需处理";
                entity.GeneratedState = "待生成";
                entity.PaymentState = "未回款";
                entity.Money = item.Money;
                entity.CarOwner = item.CarOwner;
                entity.CarNum = item.CarNum;
                entity.TerminalID = item.TerminalID;
                entity.VehicleTerminalModel = item.VehicleTerminalModel;
                entity.AnnouncementBatch = item.AnnouncementBatch;
                entity.LicensePlateColor = item.LicensePlateColor;
                entity.GpsDeviceMode = item.GpsDeviceMode;
                entity.ProduceFactory = item.ProduceFactory;
                entity.NetworkAccessDate = item.NetworkAccessDate;
                entity.LastOnlineDate = item.LastOnlineDate;
                entity.ServeValidStartDate = item.ServeValidStartDate;
                entity.ServeValidLastDate = item.ServeValidLastDate;
                entity.OldServeValidLastDate = item.NextTimePayDate;
                entity.BelongingBusiness = belongingBusiness;
                entity.BelongingBusinessId = belongingBusinessId;
                entity.ProveRemarks = item.ProveRemarks;
                entity.Remarks = item.Remarks;
                entity.BatchPlaceAnOrderId = batchPlaceAnOrderId;
                entity.BasicInformationId = item.Id;
                entity.DataSource = DataSourceType.PC;
                entity.IsWrittenOff = true; //默认需要销账

                //行业车并且不是代办跟渠道的车辆不需要挂账
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == entity.BasicInformationId);
                if (queryBasicInformation != null && queryBasicInformation.CarType == "行业车" && queryBasicInformation.CostomerType != "代办客户" && queryBasicInformation.CostomerType != "渠道客户")
                {
                    entity.PaymentState = "已回款";
                    entity.IsWrittenOff = false;
                }
                else
                {

                    //存在服务期内并且不是当天开的的证明，重新开的证明不需要挂账
                    var gpsRenewalProve = queryGpsRenewalProveList
                                             .FirstOrDefault(x => x.BasicInformationId == item.Id && x.CreateDateTime.Date != entity.CreateDateTime.Date && x.ServeValidStartDate?.AddDays(-3) <= item.ServeValidStartDate && x.ServeValidLastDate?.AddDays(3) >= item.ServeValidLastDate);

                    var installPayment = installPaymentList
                                            .FirstOrDefault(x => x.BasicInformationId == item.Id && x.NextTimePayDate == entity.ServeValidLastDate);

                    var serviceFeeRecords = serviceFeeRecordsList
                                            .FirstOrDefault(x => x.BasicInformationId == item.Id && x.ThisTimePayDate == entity.ServeValidStartDate && x.NextTimePayDate == entity.ServeValidLastDate);


                    if (gpsRenewalProve != null || installPayment != null || serviceFeeRecords != null)
                    {
                        entity.PaymentState = "已回款";
                        entity.IsWrittenOff = false;
                    }
                }

                entityList.Add(entity);
            }

            await _context.GpsRenewalProve.AddRangeAsync(entityList);

            var saveResult = await _context.SaveChangesAsync() > 0;

            // 检查是否有需要修改货运时间的证明，如果有则发送通知（只通知一次）
            if (saveResult && gpsRenewalProveAddDataList.Any(x => x.IsFreightStr == "是"))
            {
                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("GpsRenewalProveFreightTime");
                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    await _notificationConfigService.SendNotificationError(config, "GpsRenewalProveFreightTime");
                }
                else
                {
                    var freightCount = gpsRenewalProveAddDataList.Count(x => x.IsFreightStr == "是");
                    var message = config.MessageTemplate?.Replace("{count}", freightCount.ToString());
                    await _notificationConfigService.SendNotificationByMessageAsync(config, message);
                }
            }

            return saveResult;
        }

        /// <summary>
        /// 返回GPS续费证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveDto> GetGpsRenewalProveDataAsync(string id)
        {
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            GpsRenewalProveDto dto = new();

            if(query != null)
            {
                dto.Id = query.Id;
                dto.Creator = query.Creator;
                dto.CreateDateTime = query.CreateDateTime;
                dto.IsInvalidatedStr = query.IsInvalidated ? "是" : "否";
                dto.InvalidatedState = query.InvalidatedState;
                dto.CurrentInvalidatedAuditName = query.CurrentInvalidatedAuditName;
                dto.HistoryInvalidatedAuditName = query.HistoryInvalidatedAuditName;
                dto.IsPrintedStr = query.IsPrinted ? "是" : "否";
                dto.PrintedHandleState = query.PrintedHandleState;
                dto.Printed = query.Printed;
                dto.PrintedTime = query.PrintedTime;
                dto.IsFreightStr = query.IsFreight ? "是" : "否";
                dto.FreightHandleState = query.FreightHandleState;
                dto.FreightHandleRemarks = query.FreightHandleRemarks;
                dto.Freight = query.Freight;
                dto.FreightTime = query.FreightTime;
                dto.GeneratedState = query.GeneratedState;
                dto.Generated = query.Generated;
                dto.GeneratedTime = query.GeneratedTime;
                dto.PaymentState = query.PaymentState;
                dto.ProveNumber = query.ProveNumber;
                dto.Money = query.Money;
                dto.CarOwner = query.CarOwner;
                dto.CarNum = query.CarNum;
                dto.TerminalID = query.TerminalID;
                dto.VehicleTerminalModel = query.VehicleTerminalModel;
                dto.AnnouncementBatch = query.AnnouncementBatch;
                dto.LicensePlateColor = query.LicensePlateColor;
                dto.GpsDeviceMode = query.GpsDeviceMode;
                dto.ProduceFactory = query.ProduceFactory;
                dto.NetworkAccessDate = query.NetworkAccessDate;
                dto.LastOnlineDate = query.LastOnlineDate;
                dto.ServeValidStartDate = query.ServeValidStartDate;
                dto.ServeValidLastDate = query.ServeValidLastDate;
                dto.NetworkAccessDateStr = query.NetworkAccessDate?.ToString("yyyy-MM-dd");
                dto.LastOnlineDateStr = query.LastOnlineDate?.ToString("yyyy-MM-dd");
                dto.ServeValidStartDateStr = query.ServeValidStartDate?.ToString("yyyy-MM-dd");
                dto.ServeValidLastDateStr = query.ServeValidLastDate?.ToString("yyyy-MM-dd");
                dto.BelongingBusiness = query.BelongingBusiness;
                dto.BelongingBusinessId = query.BelongingBusinessId;
                dto.ProveRemarks = query.ProveRemarks;
                dto.Remarks = query.Remarks;
                dto.InvalidatedRemarks = query.InvalidatedRemarks;
                dto.InvalidatedAuditRemarks = query.InvalidatedAuditRemarks;
                dto.BatchPlaceAnOrderId = query.BasicInformationId;
                dto.BasicInformationId = query.BasicInformationId;
            }

            return dto;
        }

        /// <summary>
        /// 根据批量id返回GPS续费证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveEntity> GetGpsRenewalProveDataByBatchPlaceAnOrderIdAsync(string batchPlaceAnOrderId)
        {
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.BatchPlaceAnOrderId == batchPlaceAnOrderId);

            return query;
        }

        /// <summary>
        /// 删除GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        public async Task<bool> DeleteGpsRenewalProveDataAsync(GpsRenewalProveDto dto)
        {
            if (dto.Id.IsNotBlank() || (dto.IdArray != null && dto.IdArray.Length > 0))
            {
                var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

                if (dto.Id.IsNotBlank())
                {
                    query = query.Where(x => x.Id == dto.Id);
                }
                if (dto.IdArray != null && dto.IdArray.Length > 0)
                {
                    query = query.Where(x => dto.IdArray.Contains(x.Id));
                }

                var queryList = query.ToList();

                foreach (var item in query)
                {
                    item.Updater = dto.UserName;
                    item.UpdateTime = DateTime.Now;
                    item.IsDeleted = true;
                }

                return await _context.SaveChangesAsync() > 0;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 校验续费证明数据
        /// 生成=》不能对作废，已生成电子档的数据操作
        /// 处理=》不能对作废，财务已处理货运的数据操作
        /// 还原=》不能对财务已还原货运的数据操作
        /// 编辑，删除=》不能对作废，已回款，财务已处理货运，财务已打印，已生成电子档的数据操作
        /// 作废=》不能对作废，正在申请作废，未生成电子档，已回款的数据操作
        /// 下载=》不能对作废，正在申请作废，未生成电子档的数据操作
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <param name="operateType">操作类型</param>
        /// <returns></returns>
        public async Task<string> IsVerifyGpsRenewalProveAsync(string[] ids, string operateType)
        {
            var result = "";
            var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x => ids.Contains(x.Id)).ToListAsync();

            switch (operateType)
            {
                case "处理":
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在财务已处理货运的数据
                    result = HasHandledFreightData(queryGpsRenewalProveList, operateType, result);
                    break;

                case "还原":
                    //校验是否存在财务已还原货运的数据
                    result = HasRevertFreightData(queryGpsRenewalProveList, operateType, result);
                    break;

                case "编辑":
                    //校验是否存在已回款的数据
                    result = HasPaymentStateData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在财务已处理货运的数据
                    result = HasHandledFreightData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在财务已处理打印的数据
                    result = HasHandledPrintedData(queryGpsRenewalProveList, operateType, result);
                    //已生成电子档的数据
                    result = HasGeneratedElectronicDocsData(queryGpsRenewalProveList, operateType, result);
                    break;

                case "删除":
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在财务已处理货运的数据
                    result = HasHandledFreightData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在财务已处理打印的数据
                    result = HasHandledPrintedData(queryGpsRenewalProveList, operateType, result);
                    //已生成电子档的数据
                    result = HasGeneratedElectronicDocsData(queryGpsRenewalProveList, operateType, result);
                    break;

                case "生成":
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //已生成电子档的数据
                    result = HasGeneratedElectronicDocsData(queryGpsRenewalProveList, operateType, result);
                    break;

                case "作废":
                    //校验是否存在已回款的数据
                    result = HasPaymentStateData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //未生成电子档的数据
                    result = HasNotGeneratedElectronicDocsData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在正在申请作废的数据
                    result = HasPendingInvalidationRequestsData(queryGpsRenewalProveList, operateType, result);
                    break;
                case "下载":
                    //校验是否存在已作废的数据
                    result = HasInvalidatedData(queryGpsRenewalProveList, operateType, result);
                    //未生成电子档的数据
                    result = HasNotGeneratedElectronicDocsData(queryGpsRenewalProveList, operateType, result);
                    //校验是否存在正在申请作废的数据
                    result = HasPendingInvalidationRequestsData(queryGpsRenewalProveList, operateType, result);
                    break;
            }

            return result == "" ? "成功" : result;
        }

        /// <summary>
        /// 校验是否存在已回款的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasPaymentStateData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryFreightList = queryGpsRenewalProveList.Where(x => x.PaymentState == "已回款").ToList();
            if (queryFreightList.Count > 0)
            {
                var carNumArrayString = queryFreightList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "已回款，不能再" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在已作废的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasInvalidatedData(List<GpsRenewalProveEntity> queryGpsRenewalProveList,string operateType, string result)
        {
            var queryFreightList = queryGpsRenewalProveList.Where(x => x.IsInvalidated).ToList();
            if (queryFreightList.Count > 0)
            {
                var carNumArrayString = queryFreightList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "已作废，不能再" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在财务已处理货运的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasHandledFreightData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryFreightHandleStateList = queryGpsRenewalProveList.Where(x => x.FreightHandleState == "已处理").ToList();
            if (queryFreightHandleStateList.Count > 0)
            {
                var carNumArrayString = queryFreightHandleStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "财务已处理货运，不能再" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在财务已还原货运的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasRevertFreightData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryRevertFreightStateList = queryGpsRenewalProveList.Where(x => x.RevertFreightHandleState == "已处理").ToList();
            if (queryRevertFreightStateList.Count > 0)
            {
                var carNumArrayString = queryRevertFreightStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "财务已还原货运，不能再处理" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在财务已处理打印的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasHandledPrintedData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryPrintedHandleStateList = queryGpsRenewalProveList.Where(x => x.PrintedHandleState == "已处理").ToList();
            if (queryPrintedHandleStateList.Count > 0)
            {
                var carNumArrayString = queryPrintedHandleStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "财务已打印，不能再" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在已生成电子档的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasGeneratedElectronicDocsData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryGeneratedStateList = queryGpsRenewalProveList.Where(x => x.GeneratedState == "已生成").ToList();
            if (queryGeneratedStateList.Count > 0)
            {
                var carNumArrayString = queryGeneratedStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "已生成电子档，不能再" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在未生成电子档的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasNotGeneratedElectronicDocsData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryGeneratedStateList = queryGpsRenewalProveList.Where(x => x.GeneratedState != "已生成").ToList();
            if (queryGeneratedStateList.Count > 0)
            {
                var carNumArrayString = queryGeneratedStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "未生成电子档，不能" + operateType + "，直接删除即可\n";
            }

            return result;
        }

        /// <summary>
        /// 校验是否存在正在申请作废的数据
        /// </summary>
        /// <param name="queryGpsRenewalProveList">选中的续费证明数据</param>
        /// <param name="operateType">操作的类型</param>
        /// <param name="result">提示返回值</param>
        private static string HasPendingInvalidationRequestsData(List<GpsRenewalProveEntity> queryGpsRenewalProveList, string operateType, string result)
        {
            var queryInvalidatedStateList = queryGpsRenewalProveList.Where(x => x.InvalidatedState == "待处理").ToList();
            if (queryInvalidatedStateList.Count > 0)
            {
                var carNumArrayString = queryInvalidatedStateList.Select(x => x.CarNum).ToArray().Join(",");
                result += carNumArrayString + "正在申请作废，不能重复申请" + operateType + "\n";
            }

            return result;
        }

        /// <summary>
        /// 校验入账数据
        /// 已回款跟已入账的数据不能再入账
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        public async Task<StatusDto> IsVerifyEntryDataAsync(string[] ids)
        {
            StatusDto dto = new();
            var result = new StringBuilder();

            var gpsRenewalProveList = await _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && ids.Contains(x.Id))
                .ToListAsync();

            var basicInformationIdArray = gpsRenewalProveList.Select(x => x.BasicInformationId).ToArray();

            var industryCustomerMessageList = await _context.IndustryCustomerMessage
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
                .ToListAsync();

            var basicInformationList = await _context.BasicInformation
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id))
                .ToListAsync();

            var groupByList = basicInformationList.GroupBy(x => x.CarType).Select(x => x.First()).ToList();
            if (groupByList.Count > 1)
            {
                result.AppendLine("请选择相同车类型的车辆入账，不能同时对行业车跟个人车进行入账");
                var industryCarNum = string.Join(",", basicInformationList.Where(x => x.CarType == "行业车").Select(x => x.CarNum));
                var personalCarNum = string.Join(",", basicInformationList.Where(x => x.CarType == "个人车辆").Select(x => x.CarNum));
                result.AppendLine($"{industryCarNum}是行业车");
                result.AppendLine($"{personalCarNum}是个人车辆");
            }

            //已回款的车辆数据
            var paymentCarNum = string.Join(",", gpsRenewalProveList.Where(x => x.PaymentState == "已回款").Select(x => x.CarNum));
            
            //已作废的车辆数据
            var invalidatedCarNum = string.Join(",", gpsRenewalProveList.Where(x => x.IsInvalidated).Select(x => x.CarNum));
            
            //已入账的车辆数据
            var entryServiceCarNum = string.Join(",", gpsRenewalProveList
                .Where(item => industryCustomerMessageList.Any(x =>"服务费".Equals(x.FeeType) && x.BasicinformationId == item.BasicInformationId && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money))
                .Select(x => x.CarNum));

            var entryInstallCarNum = string.Join(",", gpsRenewalProveList
                .Where(item => industryCustomerMessageList.Any(x => "安装费".Equals(x.FeeType) && x.BasicinformationId == item.BasicInformationId && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money))
                .Select(x => x.CarNum));

            if (!string.IsNullOrEmpty(paymentCarNum))
            {
                result.AppendLine($"{paymentCarNum}已回款，不能重复入账");
            }
            if (!string.IsNullOrEmpty(invalidatedCarNum))
            {
                result.AppendLine($"{invalidatedCarNum}已作废，不能入账");
            }
            if (!string.IsNullOrEmpty(entryServiceCarNum))
            {
                result.AppendLine($"{entryServiceCarNum}已入账服务费，不能重复入账");
            }
            if (!string.IsNullOrEmpty(entryInstallCarNum))
            {
                result.AppendLine($"{entryInstallCarNum}已入账安装费，不能重复入账");
            }

            dto.Success = result.Length == 0;
            dto.Message = result.Length == 0 ? "成功" : result.ToString().Trim();

            return dto;
        }

        /// <summary>
        /// 校验核销回款数据
        /// </summary>
        /// <param name="ids">主键id数组</param>
        /// <returns></returns>
        public async Task<StatusDto> IsVerifyWriteOffDataAsync(string[] ids)
        {
            var gpsRenewalProveList = await _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && ids.Contains(x.Id))
                .ToListAsync();

            //续费证明车辆数据
            var gpsRenewalProveCarNum = string.Join(",", gpsRenewalProveList.Select(x => x.CarNum));

            //已回款的车辆数据
            var paymentCarNum = string.Join(",", gpsRenewalProveList.Where(x => x.PaymentState == "已回款").Select(x => x.CarNum));

            //已作废的车辆数据
            var invalidatedCarNum = string.Join(",", gpsRenewalProveList.Where(x => x.IsInvalidated).Select(x => x.CarNum));

            StatusDto dto = new();
            dto.Success = true;
            dto.Data = gpsRenewalProveCarNum;

            if (!string.IsNullOrEmpty(paymentCarNum))
            {
                dto.Message += $"{paymentCarNum}已回款，不能重复核销";
                dto.Success = false;
            }
            if (!string.IsNullOrEmpty(invalidatedCarNum))
            {
                dto.Message += $"{invalidatedCarNum}已作废，不能核销";
                dto.Success = false;
            }

            return dto;
        }

        /// <summary>
        /// 返回GPS续费证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GetGpsRenewalProveListAsync(GpsRenewalProveFiters filters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchPlaceAnOrderId == filters.BatchPlaceAnOrderId);
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                query = query.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await query.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                Creator = x.Creator,
                IsInvalidatedStr = x.IsInvalidated ? "是" : "否",
                InvalidatedState = x.InvalidatedState,
                IsPrintedStr = x.IsPrinted ? "是" : "否",
                PrintedHandleState = x.PrintedHandleState,
                Printed = x.Printed,
                PrintedTime = x.PrintedTime,
                IsFreightStr = x.IsFreight ? "是" : "否",
                FreightHandleState = x.FreightHandleState,
                Freight = x.Freight,
                FreightTime = x.FreightTime,
                GeneratedState = x.GeneratedState,
                Generated = x.Generated,
                GeneratedTime = x.GeneratedTime,
                PaymentState = x.PaymentState,
                ProveNumber = x.ProveNumber,
                Money = x.Money,
                CarOwner = x.CarOwner,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                VehicleTerminalModel = x.VehicleTerminalModel,
                AnnouncementBatch = x.AnnouncementBatch,
                LicensePlateColor = x.LicensePlateColor,
                GpsDeviceMode = x.GpsDeviceMode,
                ProduceFactory = x.ProduceFactory,
                NetworkAccessDate = x.NetworkAccessDate,
                LastOnlineDate = x.LastOnlineDate,
                ServeValidStartDate = x.ServeValidStartDate,
                ServeValidLastDate = x.ServeValidLastDate,
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                ProveRemarks = x.ProveRemarks,
                Remarks = x.Remarks,
                BatchPlaceAnOrderId = x.BasicInformationId,
                BasicInformationId = x.BasicInformationId,
                ProveUrlAddress = x.ProveUrlAddress,
            }).OrderByDescending(x => x.CarNum).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <returns></returns>
        public async Task<bool> EditGPSRenewalPageDataAsync(GpsRenewalProveDto data)
        {
            //后端也需要校验编辑的数据还没有被处理，以防处理了，用户没有刷新页面进行编辑数据
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsInvalidated && x.PrintedHandleState != "已处理" && x.FreightHandleState != "已处理" && x.GeneratedState != "已生成" && x.Id == data.Id);

            if (query != null && data != null)
            {
                query.Updater = data.UserName;
                query.UpdateTime = DateTime.Now;
                query.IsPrinted = data.IsPrintedStr == "是";
                query.PrintedHandleState = query.IsPrinted ? "待处理" : "无需处理";
                query.IsFreight = data.IsFreightStr == "是";
                query.FreightHandleState = query.IsFreight ? "待处理" : "无需处理";
                query.Money = data.Money;
                query.CarOwner = data.CarOwner;
                query.VehicleTerminalModel = data.VehicleTerminalModel;
                query.ProduceFactory = data.ProduceFactory;
                query.AnnouncementBatch = data.AnnouncementBatch;
                query.LicensePlateColor = data.LicensePlateColor;
                query.GpsDeviceMode = data.GpsDeviceMode;
                query.LastOnlineDate = data.LastOnlineDate;
                query.ServeValidStartDate = data.ServeValidStartDate;
                query.ServeValidLastDate = data.ServeValidLastDate;
                query.ProveRemarks = data.ProveRemarks;
                query.Remarks = data.Remarks;

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 批量编辑GPS续费证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <returns></returns>
        public async Task<bool> BatchEditGpsRenewalProveDataAsync(GpsRenewalProveDto data)
        {
            //后端也需要校验编辑的数据还没有被处理，以防处理了，用户没有刷新页面进行编辑数据
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.PrintedHandleState != "已处理" && x.FreightHandleState != "已处理" && x.GeneratedState != "已生成" && data.IdArray.Contains(x.Id)).ToListAsync();

            if (queryList.Count > 0)
            {
                foreach (var query in queryList)
                {
                    query.Updater = data.UserName;
                    query.UpdateTime = DateTime.Now;
                    if (data.IsPrintedStr.IsNotBlank())
                    {
                        query.IsPrinted = data.IsPrintedStr == "是";
                        query.PrintedHandleState = query.IsPrinted ? "待处理" : "无需处理";
                    }
                    if (data.IsFreightStr.IsNotBlank())
                    {
                        query.IsFreight = data.IsFreightStr == "是";
                        query.FreightHandleState = query.IsFreight ? "待处理" : "无需处理";
                    }
                    query.CarOwner = data.CarOwner.IsNotBlank() ? data.CarOwner : query.CarOwner;
                    query.Money = data.Money != null ? data.Money : query.Money;
                    if (data.VehicleTerminalModel.IsNotBlank())
                    {
                        query.VehicleTerminalModel = data.VehicleTerminalModel;
                        query.ProduceFactory = data.ProduceFactory;
                        query.AnnouncementBatch = data.AnnouncementBatch;
                    }
                    query.LastOnlineDate = data.LastOnlineDate != null ? data.LastOnlineDate : query.LastOnlineDate;
                    query.ServeValidStartDate = data.ServeValidStartDate != null ? data.ServeValidStartDate : query.ServeValidStartDate;
                    query.ServeValidLastDate = data.ServeValidLastDate != null ? data.ServeValidLastDate : query.ServeValidLastDate;
                    query.ProveRemarks = data.ProveRemarks.IsNotBlank() ? data.ProveRemarks : query.ProveRemarks;
                    query.Remarks = data.Remarks.IsNotBlank() ? data.Remarks : query.Remarks;
                    query.LicensePlateColor = data.LicensePlateColor.IsNotBlank() ? data.LicensePlateColor : query.LicensePlateColor;
                    query.GpsDeviceMode = data.GpsDeviceMode.IsNotBlank() ? data.GpsDeviceMode : query.GpsDeviceMode;
                }

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<string> GeneratedGpsRenewalProveAsync(GpsRenewalProveFiters filters)
        {
            try
            {
                //最大的证明编号
                var gpsRenewalProve = _context.GpsRenewalProve.OrderByDescending(x => x.ProveNumber).FirstOrDefault();
                long proveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? long.Parse(gpsRenewalProve.ProveNumber) : 50435051000;

                //获取要生成电子档的数据
                var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.GeneratedState != "已生成");
                if (filters.Id.IsNotBlank())
                {
                    query = query.Where(x => x.Id == filters.Id);
                }
                if (filters.IdArray != null && filters.IdArray.Length > 0)
                {
                    query = query.Where(x => filters.IdArray.Contains(x.Id));
                }
                var queryList = await query.ToListAsync();

                if (queryList.Count > 0)
                {
                    foreach (var item in queryList)
                    {
                        proveNumber++; //编号增长加1

                        var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProveTemplate.pdf";
                        string guid = Guid.NewGuid().ToString("N");
                        var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + item.CarNum + "-" + guid + ".pdf";
                        var imageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + item.CarNum + "-" + guid + ".Jpeg";
                        var getPsiFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + item.CarNum + "-" + guid + ".pdf";
                        var getImageFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + item.CarNum + "-" + guid + ".Jpeg";
                        // 检查文件是否存在
                        if (File.Exists(filePath))
                        {
                            try
                            {
                                // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                                using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(psiFileName));
                                // 获取 PDF 表单对象
                                var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

                                var colorsExportValueMap = new Dictionary<string, string>
                                                     {
                                                         { "黄色", "Yellow" },
                                                         { "蓝色", "Blue" },
                                                         { "黄绿", "YellowGreen" },
                                                         { "渐变绿", "GradientGreen" },
                                                         { "黑色", "Black" },
                                                         { "其他", "OtherColors" }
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
                                    ("ProveNumber", proveNumber.ToString()),
                                    ("CarOwner", item.CarOwner),
                                    ("CarNum", item.CarNum),
                                    ("VehicleTerminalModel", item.VehicleTerminalModel),
                                    ("ProduceFactory", item.ProduceFactory),
                                    ("InstallDateYear", (item.NetworkAccessDate?.Year).ToString()),
                                    ("InstallDateMonth", (item.NetworkAccessDate?.Month).ToString()),
                                    ("InstallDateDay", (item.NetworkAccessDate?.Day).ToString()),
                                    ("LastUplineDateYear", (item.LastOnlineDate?.Year).ToString()),
                                    ("LastUplineDateMonth", (item.LastOnlineDate?.Month).ToString()),
                                    ("LastUplineDateDay", (item.LastOnlineDate?.Day).ToString()),
                                    ("ThisPaymentDateYear", (item.ServeValidStartDate?.Year).ToString()),
                                    ("ThisPaymentDateMonth", (item.ServeValidStartDate?.Month).ToString()),
                                    ("ThisPaymentDateDay", (item.ServeValidStartDate?.Day).ToString()),
                                    ("NextPaymentDateYear", (item.ServeValidLastDate?.Year).ToString()),
                                    ("NextPaymentDateMonth", (item.ServeValidLastDate?.Month).ToString()),
                                    ("NextPaymentDateDay", (item.ServeValidLastDate?.Day).ToString()),
                                    ("Colors", !string.IsNullOrEmpty(item.LicensePlateColor) && colorsExportValueMap.ContainsKey(item.LicensePlateColor)
                                    ? colorsExportValueMap[item.LicensePlateColor]
                                    : ""),
                                    ("Modes", modesExportValueMap.ContainsKey(item.GpsDeviceMode) ? modesExportValueMap[item.GpsDeviceMode] : ""),
                                    ("Remark", item.ProveRemarks),
                                    ("FillingName", item.Creator),
                                    ("FillingDateYear", DateTime.Now.Year.ToString()),
                                    ("FillingDateMonth", DateTime.Now.Month.ToString()),
                                    ("FillingDateDay", DateTime.Now.Day.ToString()),
                                    ("PlatformName", "佳创天狮GPS智能管理平台"),
                                    ("CarrierName", "海南佳创天狮科技有限公司"),
                                };

                                //windons
                                //String fontPath = "C:" + Path.DirectorySeparatorChar + "Windows" + Path.DirectorySeparatorChar + "Fonts" + Path.DirectorySeparatorChar + "simhei.ttf";
                                //liux 服务器
                                //String fontPath = Path.DirectorySeparatorChar + "usr" + Path.DirectorySeparatorChar + "share" + Path.DirectorySeparatorChar + "fonts" + Path.DirectorySeparatorChar + "simhei.ttf";
                                //测试获取配置文件
                                String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();

                                //使用系统字体
                                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                                iText.Kernel.Font.PdfFont systemfont = PdfFontFactory.CreateFont(fontPath, "Identity-H", EmbeddingStrategy.PREFER_NOT_EMBEDDED);

                                foreach (var (fieldName, propertyValue) in fieldsToUpdate)
                                {
                                    if (propertyValue.IsNotBlank())
                                    {
                                        // 填充表单域，字体
                                        form.GetField(fieldName).SetValue(propertyValue).SetFont(systemfont);
                                    }
                                }

                                // 关闭 PDF 文档
                                pdfDocument.Close();

                                PdfHelper.PdfToImage(psiFileName, imageFilePath);

                                item.ProveNumber = proveNumber.ToString();
                                item.Generated = filters.UserName;
                                item.GeneratedState = "已生成";
                                item.GeneratedTime = DateTime.Now;
                                item.ProveUrlAddress = getPsiFileName;
                                item.ImageUrlAddress = getImageFileName;
                            }
                            catch (IOException ex)
                            {
                                // 记录详细的异常信息
                                log.Error("GPS续费证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                                log.Error("GPS续费证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                                return "生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员";
                            }
                            catch (Exception ex)
                            {
                                log.Error("GPS续费证明生成电子档其他异常详情信息：" + ex.ToString());
                                log.Error("GPS续费证明生成电子档其他异常信息：" + ex.Message);
                                return "生成电子档其他错误（" + ex.Message + "）,请联系管理员";
                            }
                        }
                        else
                        {
                            return "不存在打印模板,请联系管理员";
                        }
                    }

                    return (await _context.SaveChangesAsync() > 0) ? "成功" : "生成失败";
                }
                else
                {
                    return "要生成电子档的数据为空";
                }
            }
            catch (Exception ex)
            {
                log.Error("生成电子档过程中出现异常详情信息：" + ex.ToString());
                log.Error("生成电子档过程中出现异常：" + ex.Message);
                return "生成电子档过程中出现错误（" + ex.Message + "）,请联系管理员";
            }
        }

        /// <summary>
        /// 批量下载电子档
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> BatchDownloadAsync(GpsRenewalProveDto dto)
        {
            StatusDto statusDto = new();

            if (dto.IdArray == null || dto.IdArray.Length <= 0)
            {
                statusDto.Success = false;
                statusDto.Message = "选中的数据为空";
                return statusDto;
            }

            var queryList = await _context.GpsRenewalProve.Where(x => dto.IdArray.Contains(x.Id)).ToListAsync();
            if (queryList.Count <= 0)
            {
                statusDto.Success = false;
                statusDto.Message = "选中的数据为空";
            }

            var proveUrlAddressArray = dto.Type switch
            {
                "image" => queryList.Select(x => x.ImageUrlAddress).ToArray(),
                "pdf" => queryList.Select(x => x.ProveUrlAddress).ToArray(),
                _ => new string[0],
            };

            var baseDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "GPSRenewalProve");

            // 生成唯一的 ZIP 文件名
            var zipFileName = $"{dto.UserName}续费证明{Guid.NewGuid():N}.zip";
            var zipFilePath = Path.Combine(baseDirectory, zipFileName);

            try
            {
                using (var zipStream = new FileStream(zipFilePath, FileMode.Create, FileAccess.Write))
                using (var archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Create))
                {
                    foreach (var fileUrl in proveUrlAddressArray)
                    {
                        var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot";
                        if (Environment.OSVersion.Platform == PlatformID.Unix)
                        {
                            filePath += fileUrl.Replace("\\", "/");
                        }
                        else // Windows
                        {
                            filePath += fileUrl.Replace("/", "\\");
                        }

                        if (System.IO.File.Exists(filePath))
                        {
                            var zipEntryName = Path.GetFileName(filePath);
                            var zipEntry = archive.CreateEntry(zipEntryName);

                            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                            using (var entryStream = zipEntry.Open())
                            {
                                await fileStream.CopyToAsync(entryStream);
                            }
                        }
                        else
                        {
                            statusDto.Message = $"找不到文件错误: " + filePath;
                            statusDto.Success = false;
                            return statusDto;
                        }
                    }
                }

                statusDto.Url = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar +  zipFileName;
                statusDto.Success = true;
            }
            catch(Exception e)
            {
                statusDto.Message = $"错误: {e.Message}";
                statusDto.Success = false;
            }

            return statusDto;
        }
        
        /// <summary>
        /// 返回证明电子档地址
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="type">电子档类型 （image为图片，pdf为PDF文档）</param>
        /// <returns></returns>
        public async Task<string> GetProveUrlAddressAsync(string id, string type)
        {
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => x.Id == id);
            if(query != null)
            {
                return type switch
                {
                    "image" => query.ImageUrlAddress,
                    "pdf" => query.ProveUrlAddress,
                    _ => "",
                };
            }
            else {
                return "";
            }
        }

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        public async Task<bool> InvalidatedGpsRenewalProveDataAsync(GpsRenewalProveDto dto)
        {
            if (dto.Id.IsNotBlank() || (dto.IdArray != null && dto.IdArray.Length > 0))
            {
                var batchInvalidatedId = Guid.NewGuid().ToString("N"); //批量作废id

                var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated);

                //获取小组组长，审核员为小组组长
                //2024-07-23 取消审批的功能
                /*var tGroupDto = (from u in _context.Users
                                 join r in _context.UsersGroupRelation on u.Id equals r.UsersId
                                 join t in _context.TGroup on r.GroupId equals t.Id
                                 where !u.IsDeleted && !r.IsDeleted && !t.IsDeleted && u.Id == dto.UserId
                                 select new TGroupDto
                                 {
                                     TeamLeader = t.TeamLeader,
                                     TeamLeaderId = t.TeamLeaderId,
                                 }).FirstOrDefault();*/

                if (dto.Id.IsNotBlank())
                {
                    query = query.Where(x => x.Id == dto.Id);
                }
                if (dto.IdArray != null && dto.IdArray.Length > 0)
                {
                    query = query.Where(x => dto.IdArray.Contains(x.Id));
                }

                var queryList = query.ToList();

                foreach (var item in query)
                {
                    item.IsInvalidated = true;
                    item.BatchInvalidatedId = batchInvalidatedId;
                    item.InvalidatedRemarks = dto.UserName + "在" + DateTime.Now + "申请作废\n原因：" + dto.InvalidatedRemarks;
                    /*if (tGroupDto != null)
                    {
                        item.CurrentInvalidatedAuditName = tGroupDto.TeamLeader;
                        item.CurrentInvalidatedAuditId = tGroupDto.TeamLeaderId;
                    }*/

                    //原本证明需要处理货运，并且财务已处理货运，需要还原货运时间
                    if (item.IsFreight && item.FreightHandleState == "已处理")
                    {
                        item.RevertFreightHandleState = "待处理";
                    }
                }

                return await _context.SaveChangesAsync() > 0;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 处理货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveHandleFreightDataListAsync(GpsRenewalProveFiters filters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && x.IsFreight && (x.FreightHandleState == "待处理" || x.FreightHandleState == "已处理"));

            query =await QueryGpsRenewalProve(query, filters, true);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from g in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = g.Id,
                                       IsInvalidatedStr = g.IsInvalidated ? "是" : "否",
                                       FreightHandleState = g.FreightHandleState,
                                       ProveNumber = g.ProveNumber,
                                       CarNum = g.CarNum,
                                       TerminalID = g.TerminalID,
                                       GpsDeviceMode = g.GpsDeviceMode,
                                       CarOwner = g.CarOwner,
                                       OldServeValidLastDate = g.OldServeValidLastDate,
                                       ServeValidStartDate = g.ServeValidStartDate,
                                       ServeValidLastDate = g.ServeValidLastDate,
                                       BelongingBusiness = g.BelongingBusiness,
                                       Creator = g.Creator,
                                       CreateDateTime = g.CreateDateTime,
                                   }).OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 缺资料页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveMissingDataListAsync(GpsRenewalProveFiters filters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && x.IsFreight && x.FreightHandleState == "缺资料");

            query = await QueryGpsRenewalProve(query, filters, true);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from g in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = g.Id,
                                       IsInvalidatedStr = g.IsInvalidated ? "是" : "否",
                                       FreightHandleState = g.FreightHandleState,
                                       ProveNumber = g.ProveNumber,
                                       CarNum = g.CarNum,
                                       TerminalID = g.TerminalID,
                                       CarOwner = g.CarOwner,
                                       OldServeValidLastDate = g.OldServeValidLastDate,
                                       ServeValidStartDate = g.ServeValidStartDate,
                                       ServeValidLastDate = g.ServeValidLastDate,
                                       BelongingBusiness = g.BelongingBusiness,
                                       Creator = g.Creator,
                                       CreateDateTime = g.CreateDateTime,
                                       FreightHandleRemarks = g.FreightHandleRemarks
                                   }).OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 处理GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<bool> HandleGpsRenewalProveFreightDataAsync(GpsRenewalProveFiters filters)
        {
            var result = false;

            if (filters.Id.IsNotBlank() || (filters.IdArray != null && filters.IdArray.Length > 0))
            {
                var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.FreightHandleState == "待处理");

                if (filters.Id.IsNotBlank())
                {
                    query = query.Where(x => x.Id == filters.Id);
                }
                if (filters.IdArray != null && filters.IdArray.Length > 0)
                {
                    query = query.Where(x => filters.IdArray.Contains(x.Id));
                }

                var queryList = query.ToList();

                // 获取处理状态，默认为"已处理"
                var freightHandleState = filters.FreightHandleState.IsNotBlank() ? filters.FreightHandleState : "已处理";
                var currentTime = DateTime.Now;
                var timeStr = currentTime.ToString("yyyy-MM-dd");

                foreach (var item in queryList)
                {
                    item.Freight = filters.UserName;
                    item.FreightHandleState = freightHandleState;
                    item.FreightTime = currentTime;

                    var remarkContent = $"{filters.UserName} - {timeStr} - {freightHandleState} - {filters.FreightHandleRemarks}";

                    item.FreightHandleRemarks = string.Join("\n",
                        new[] { remarkContent, item.FreightHandleRemarks}.Where(x => x.IsNotBlank()));
                }

                result = await _context.SaveChangesAsync() > 0;

                if (result)
                {
                    var isLackMaterial = freightHandleState == "缺资料";

                    var dingTitle = isLackMaterial
                        ? "证明缺资料提醒"
                        : "证明已修改货运时间提醒";

                    var dingContentTitle = isLackMaterial
                        ? "**证明缺资料提醒！**"
                        : "**证明已修改货运时间提醒！**";

                    var notificationType = isLackMaterial
                        ? "GpsRenewalProveLackOfMaterials"
                        : "GpsRenewalProveUpdateFreightDate";

                    var userIdList = queryList.Select(x => x.BelongingBusinessId).Distinct().ToList();
                    var userList = await _context.Users.Where(x => userIdList.Contains(x.Id)).ToListAsync();
                    var proveGroup = queryList .GroupBy(x => x.BelongingBusinessId).ToDictionary(x => x.Key, x => x.ToList());

                    var token = _dingTalkService.GetDingTalkAccessToken();
                    string agentId = _dingTalkSetting.AgentId;
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                    foreach (var user in userList)
                    {
                        if (!proveGroup.TryGetValue(user.Id, out var userProveList))
                            continue;

                        var proveNumbers = string.Join(",", userProveList.Select(x => x.ProveNumber));
                        var carNums = string.Join(",", userProveList.Select(x => x.CarNum));

                        #region 钉钉通知
                        if (user.DUserId.IsNotBlank())
                        {
                            string content =
                                $"{dingContentTitle}\n\n" +
                                $"证明编号：{proveNumbers}\n\n" +
                                $"车牌号：{carNums}";
                                
                            if (isLackMaterial)
                            {
                                content = content + $"\n\n原因：{filters.FreightHandleRemarks}。";
                            }

                            await _dingTalkService.SendWorkNoticeAsync(
                                token,
                                agentId,
                                user.RealName,
                                user.Id,
                                user.DUserId,
                                "",
                                4,
                                content,
                                dingTitle,
                                true
                            );
                        }
                        #endregion

                        #region 系统通知
                        if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                        {
                            await _notificationConfigService
                                .SendNotificationError(config, notificationType);
                        }
                        else
                        {
                            filters.CarNumListStr = carNums;
                            filters.ProveNumberListStr = proveNumbers;

                            await _notificationConfigService
                                .SendNotificationByEntityToUserAsync(
                                    config,
                                    filters,
                                    user.RealName,
                                    user.Id
                                );
                        }
                        #endregion
                    }
                }
            }

            return result;

        }

        /// <summary>
        /// 补充GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<bool> SupplementGpsRenewalProveDataAsync(GpsRenewalProveFiters filters)
        {
            if (filters.Id.IsBlank())
                return false;

            var query =await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
            query.FreightHandleState = "待处理";

            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 还原货运页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveRevertFreightDataListAsync(GpsRenewalProveFiters filters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.IsInvalidated && x.RevertFreightHandleState != null  && x.IsFreight && x.FreightHandleState == "已处理");

            query = await QueryGpsRenewalProve(query, filters, true);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from g in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = g.Id,
                                       IsInvalidatedStr = g.IsInvalidated ? "是" : "否",
                                       RevertFreightHandleState = g.RevertFreightHandleState,
                                       ProveNumber = g.ProveNumber,
                                       CarNum = g.CarNum,
                                       TerminalID = g.TerminalID,
                                       CarOwner = g.CarOwner,
                                       OldServeValidLastDate = g.OldServeValidLastDate,
                                       ServeValidStartDate = g.ServeValidStartDate,
                                       ServeValidLastDate = g.ServeValidLastDate,
                                       BelongingBusiness = g.BelongingBusiness,
                                       Creator = g.Creator,
                                       CreateDateTime = g.CreateDateTime,
                                   }).OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 还原GPS续费证明货运数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<bool> RenewalGpsRenewalProveFreightDataAsync(GpsRenewalProveFiters filters)
        {
            if (filters.Id.IsNotBlank() || (filters.IdArray != null && filters.IdArray.Length > 0))
            {
                var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

                if (filters.Id.IsNotBlank())
                {
                    query = query.Where(x => x.Id == filters.Id);
                }
                if (filters.IdArray != null && filters.IdArray.Length > 0)
                {
                    query = query.Where(x => filters.IdArray.Contains(x.Id));
                }

                var queryList = query.ToList();

                foreach (var item in queryList)
                {
                    item.RevertFreightHandleState = "已处理";
                }

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 打印GPS续费证明页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> PrintGpsRenewalProveDataListAsync(GpsRenewalProveFiters filters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && x.IsPrinted && x.PrintedHandleState != "无需处理");

            query = await QueryGpsRenewalProve(query, filters, true);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from g in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = g.Id,
                                       IsPrintedStr = g.IsPrinted ? "是" : "否",
                                       PrintedHandleState = g.PrintedHandleState,
                                       ProveNumber = g.ProveNumber,
                                       CarNum = g.CarNum,
                                       TerminalID = g.TerminalID,
                                       CarOwner = g.CarOwner,
                                       ServeValidStartDate = g.ServeValidStartDate,
                                       ServeValidLastDate = g.ServeValidLastDate,
                                       LicensePlateColor = g.LicensePlateColor,
                                       GpsDeviceMode = g.GpsDeviceMode,
                                       BelongingBusiness = g.BelongingBusiness,
                                       Creator = g.Creator,
                                       CreateDateTime = g.CreateDateTime,
                                   }).OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 打印续费证明
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="printType">打印类型（0->续费证明,1->主动安全续费证明）</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> PrintGpsRenewalProve(string id, string printType, string userName)
        {
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => x.Id == id);
            if (query != null)
            {
                //没生成证明的数据需要生成电子档
                if(query.GeneratedState == "待生成")
                {
                    GpsRenewalProveFiters fiters = new();
                    fiters.Id = id;
                    var result = await GeneratedGpsRenewalProveAsync(fiters);
                    if(result != "成功")
                    {
                        return result;
                    }

                    query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => x.Id == id);
                }
                var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GpsRenewalProveTemplate.xlsx";
                string guid = Guid.NewGuid().ToString("N");
                var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GpsRenewalProvePrint" + Path.DirectorySeparatorChar + "GpsRenewalProve-" + query.CarNum + "-" + guid + ".xlsx";
                var getPsiFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GpsRenewalProvePrint" + Path.DirectorySeparatorChar + "GpsRenewalProve-" + query.CarNum + "-" + guid + ".xlsx";

                // 检查文件是否存在
                if (File.Exists(filePath))
                {
                    // 打开模板文件
                    using var package = new ExcelPackage(new FileInfo(filePath));
                    try
                    {
                        // 获取工作表
                        var worksheet = package.Workbook.Worksheets[0];

                        // 将数据填充到指定单元格中
                        worksheet.Cells["E2"].Value = query.ProveNumber;
                        worksheet.Cells["A3"].Value = query.CarOwner;
                        worksheet.Cells["B5"].Value = "    " + query.CarNum;
                        worksheet.Cells["B6"].Value = "    " + query.VehicleTerminalModel;
                        worksheet.Cells["B7"].Value = "   " + query.ProduceFactory;
                        worksheet.Cells["B8"].Value = query.NetworkAccessDate?.Year + "  " + query.NetworkAccessDate?.Month.ToString("D2") + "  " + query.NetworkAccessDate?.Day.ToString("D2");
                        worksheet.Cells["F8"].Value = query.LastOnlineDate?.Year + "   " + query.LastOnlineDate?.Month.ToString("D2") + "  " + query.LastOnlineDate?.Day.ToString("D2");
                        worksheet.Cells["B9"].Value = "    " + query.ServeValidStartDate?.Year + "  " + query.ServeValidStartDate?.Month.ToString("D2") + "  " + query.ServeValidStartDate?.Day.ToString("D2") + "    " + query.ServeValidLastDate?.Year + "  " + query.ServeValidLastDate?.Month.ToString("D2") + "   " + query.ServeValidLastDate?.Day.ToString("D2");
                        worksheet.Cells["A13"].Value = "            " + query.BelongingBusiness + "               " + DateTime.Now.Year + "  " + DateTime.Now.Month.ToString("D2") + "  " + DateTime.Now.Day.ToString("D2");
                        if(printType == "1")
                        {
                            worksheet.Cells["B10"].Value = "    主动安全系统视频设备   该车在线运行正常";
                        }

                        // 保存为新文件
                        package.SaveAs(new FileInfo(psiFileName));

                        query.PrintedTime = DateTime.Now;
                        query.Printed = userName;
                        query.PrintedHandleState = "已处理";
                        var updataBool = await _context.SaveChangesAsync() > 0;

                        if (updataBool)
                        {
                            return "存储成功" + getPsiFileName;
                        }
                        else
                        {
                            return "存储数据失败,请联系管理人员";
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("续费证明打印异常信息：" + ex.Message);
                        return "打印模板错误（" + ex.Message + "）,请联系管理员";
                    }
                }
                else
                {
                    return "不存在打印模板,请联系管理员";
                }
            }
            else
            {
                return "不存在要打印的数据,请联系管理员";
            }
        }

        /// <summary>
        /// GPS续费证明查询页面数据
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GpsRenewalProveSelectDataListAsync(GpsRenewalProveFiters filters)
        {
            //没有查询条件返回空值
            if (filters == null || IsFiltersEmpty(filters, true))
            {
                return new PagedResult<GpsRenewalProveDto>
                {
                    rows = null,
                    records = 0,
                    page = filters.page,
                    pagesize = filters.rows
                };
            }
                
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

            query = await QueryGpsRenewalProve(query, filters, true);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var querySelect = from g in query
                              select new GpsRenewalProveDto
                              {
                                  Id = g.Id,
                                  BasicInformationId = g.BasicInformationId,
                                  IsInvalidatedStr = g.IsInvalidated ? "是" : "否",
                                  FreightHandleState = g.FreightHandleState,
                                  PrintedHandleState = g.PrintedHandleState,
                                  GeneratedState = g.GeneratedState,
                                  ProveNumber = g.ProveNumber,
                                  PaymentState = g.PaymentState,
                                  CarNum = g.CarNum,
                                  TerminalID = g.TerminalID,
                                  CarOwner = g.CarOwner,
                                  ServeValidStartDate = g.ServeValidStartDate,
                                  ServeValidLastDate = g.ServeValidLastDate,
                                  Money = g.Money,
                                  BelongingBusiness = g.BelongingBusiness,
                                  Creator = g.Creator,
                                  CreateDateTime = g.CreateDateTime,
                                  Remarks = g.Remarks,
                              };
            List<GpsRenewalProveDto> querySelectList = new(); //返回的集合
            int records = new(); //数据总数

            //查询入账状态时，查询出所有数据并赋值入账状态进行筛选
            if (filters.EntryState.IsNotBlank() && filters.EntryState != "全部") {
                var queryList = await querySelect.ToListAsync();

                var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
                var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核")).ToListAsync();

                foreach (var item in queryList)
                {
                    //查找该辆车是否已经有入过帐了
                    //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                    //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                    item.EntryState = (querySeviceFee != null || queryInstallFee != null) ? "已入账" : "未入账";
                }

                queryList = queryList.Where(x => x.EntryState == filters.EntryState).ToList();
                if (String.IsNullOrEmpty(filters.sidx))
                {
                    queryList = queryList.OrderByDescending(x => x.CreateDateTime).ToList();
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                    }
                    else
                    {
                        queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                    }
                }
                querySelectList = queryList.Skip(skip).Take(filters.rows).ToList();
                records = queryList.Count;

                var alreadyPaymentMoney = queryList.Where(x => x.PaymentState == "已回款").Sum(x => x.Money);//已回款金额
                var notPaymentMoney = queryList.Where(x => x.PaymentState == "未回款").Sum(x => x.Money);//未回款金额
                var invalidatedProveCount = queryList.Where(x => x.IsInvalidatedStr == "是").Count();//已作废证明数量
                var proveCount = queryList.Where(x => x.IsInvalidatedStr == "否").Count();//证明数量

                var selectBasicInformationIdArray = querySelectList.Select(x => x.BasicInformationId).ToArray();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && selectBasicInformationIdArray.Contains(x.Id)).ToListAsync();
                foreach (var item in querySelectList)
                {
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                    if (queryBasicInformation != null)
                    {
                        item.NextTimePayDate = queryBasicInformation.NextTimePayDate;
                    }
                    item.AlreadyPaymentMoney = alreadyPaymentMoney;
                    item.NotPaymentMoney = notPaymentMoney;
                    item.InvalidatedProveCount = invalidatedProveCount;
                    item.ProveCount = proveCount;
                }

            }
            //不需要查询入账状态时，查询出分页数据后再赋值入账状态进行筛选
            else
            {
                if (String.IsNullOrEmpty(filters.sidx))
                {
                    querySelect = querySelect.OrderByDescending(x => x.CreateDateTime);
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                    }
                    else
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                    }
                }
                var queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();
                var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
                var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核")).ToListAsync();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();
                var alreadyPaymentMoney = query.Where(x => x.PaymentState == "已回款").Sum(x => x.Money);//已回款金额
                var notPaymentMoney = query.Where(x => x.PaymentState == "未回款").Sum(x => x.Money);//未回款金额
                var invalidatedProveCount = query.Where(x => x.IsInvalidated).Count();//已作废证明数量
                var proveCount = query.Where(x => !x.IsInvalidated).Count();//证明数量

                foreach (var item in queryList)
                {
                    //查找该辆车是否已经有入过帐了
                    //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                    //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                    item.EntryState = (querySeviceFee != null || queryInstallFee!= null) ? "已入账" : "未入账";

                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                    if (queryBasicInformation != null) { 
                        item.NextTimePayDate = queryBasicInformation.NextTimePayDate;
                    }
                    item.AlreadyPaymentMoney = alreadyPaymentMoney;
                    item.NotPaymentMoney = notPaymentMoney;
                    item.InvalidatedProveCount = invalidatedProveCount;
                    item.ProveCount = proveCount;
                    
                }

                querySelectList = queryList;
                records = query.Count();
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = querySelectList,
                records = records,
                page = filters.page,
                pagesize = filters.rows,
            };

        }

        /// <summary>
        /// 判断查询条件是否为空
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="isSelectEntry"> 是否查询入账状态</param>
        /// <returns></returns>
        private bool IsFiltersEmpty(GpsRenewalProveFiters filters, Boolean isSelectEntry)
        {
            return filters.CarOwner.IsBlank() && filters.CarNumArray == null && filters.TerminalIDArray == null &&
                   (filters.FreightHandleState.IsBlank() || filters.FreightHandleState == "全部") &&
                   (filters.PrintedHandleState.IsBlank() || filters.PrintedHandleState == "全部") &&
                   (filters.GeneratedState.IsBlank() || filters.GeneratedState == "全部") &&
                   (filters.PaymentState.IsBlank() || filters.PaymentState == "全部") &&
                   (filters.EntryState.IsBlank() || filters.EntryState == "全部" || !isSelectEntry) &&
                   filters.CreatorId.IsBlank() && filters.BelongingBusinessId.IsBlank() && filters.CarNum.IsBlank() &&
                   filters.TerminalID.IsBlank() && filters.ProveNumber.IsBlank() &&
                   (filters.IsInvalidatedStr.IsBlank() || filters.IsInvalidatedStr == "全部") &&
                   filters.Remarks.IsBlank() && filters.StartCreateDateTime == null && filters.EndCreateDateTime == null;
        }

        /// <summary>
        /// 返回GPS续费证明入账数据
        /// </summary>
        /// <param name="idsArrayStr">id数组字符串</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveDto> GetGpsRenewalProveEntryDataAsync(string idsArrayStr)
        {
            GpsRenewalProveDto dto = new();

            var idArray = idsArrayStr.Split(",");
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();

            if (queryList.Any())
            {
                dto.CarOwner = queryBasicInformationList.Any() ? queryBasicInformationList[0].CostomerUnit : queryList[0].CarOwner;
                dto.CarSum = queryList.Count;
                dto.Money = queryList.Sum(x => x.Money);
                dto.EntryMoney = queryList.Sum(x => x.Money);
                dto.IdArrayStr = idsArrayStr;
            }

            return dto;
        }

        /// <summary>
        /// 入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> CustomerEntryAsync(GpsRenewalProveFiters filters)
        {
            StatusDto dto = new();

            var idArray = filters.IdArrayStr.Split(",");
            if (filters.UserName.IsBlank() && filters.UserId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == filters.UserId);
                filters.UserName = user.RealName;
            }

            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();

            List<IndustryCustomerMessageEntity> addEntityList = new();

            var industryCustomerAccountId = Guid.NewGuid().ToString("N"); //初始化批量入账id
            var receivablesMoney = queryList.Sum(x=>x.Money); //初始化总金额
            List<string> notCarNum = new();//不存在基础资料数据的车牌号集合

            foreach (var item in queryList)
            {
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                if (queryBasicInformation != null)
                {
                    var entity = GetIndustryCustomerMessageEntity(item, queryBasicInformation, filters);
                    entity.IndustryCustomerAccountId = industryCustomerAccountId;
                    entity.ReceivablesMoney = receivablesMoney.Value;
                    entity.EntryMoney = receivablesMoney.Value;

                    addEntityList.Add(entity);
                }
                else
                {
                    //存储不存在基础资料数据的车牌号
                    notCarNum.Add(item.CarNum);
                }
            }

            //生成的入账数据集合要跟选中的证明长度一致，不一致可能是基础资料被删除
            if (addEntityList.Any() && addEntityList.Count == queryList.Count)
            {
                await _context.IndustryCustomerMessage.AddRangeAsync(addEntityList);

                dto.Success = (await _context.SaveChangesAsync() > 0);
                dto.Message = (await _context.SaveChangesAsync() > 0) ? "成功" : "生成失败";
            }
            else if(notCarNum.Any())
            {
                dto.Success = false;
                dto.Message = notCarNum.Join(",") + "不存在基础资料数据，请联系管理员确认";
            }
            else
            {
                dto.Success = false;
                dto.Message = "生成失败";
            }

            return dto;
        }

        /// <summary>
        /// 更改所属业务员操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<string> EditBelongingBusinessOperateAsync(GpsRenewalProveFiters filters)
        {
            var result = ""; //初始化返回值

            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchPlaceAnOrderId == filters.BatchPlaceAnOrderId).ToListAsync();

            foreach (var item in queryList)
            {
                item.BelongingBusiness = filters.BelongingBusiness;
                item.BelongingBusinessId = filters.BelongingBusinessId;
            }

            result = (await _context.SaveChangesAsync() > 0) ? "成功" : "失败";

            return result;
        }

        /// <summary>
        /// 批量编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<string> BatchEditProveStorageAsync(GpsRenewalProveFiters filters)
        {
            var result = ""; //初始化返回值
            var idArray = filters.IdArrayStr.Split(",");

            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            foreach (var item in queryList)
            {
                if (filters.BelongingBusiness.IsNotBlank())
                {
                    item.Remarks = filters.UserName + "在" + DateTime.Now + "将所属业务员由" + item.BelongingBusiness + "更改为：" + filters.BelongingBusiness + "\n" + item.Remarks;
                    item.BelongingBusiness = filters.BelongingBusiness;
                    item.BelongingBusinessId = filters.BelongingBusinessId;
                }
                if(filters.Money != null)
                {
                    item.Remarks = filters.UserName + "在" + DateTime.Now + "将金额由" + item.Money + "更改为：" + filters.Money + "\n" + item.Remarks;
                    item.Money = filters.Money;
                }
                if(filters.Remarks != null)
                {
                    item.Remarks = filters.UserName + "在" + DateTime.Now + "备注:" + filters.Remarks + "\n" + item.Remarks;
                }
                item.Updater = filters.UserName;
                item.UpdateTime = DateTime.Now;
            }

            result = (await _context.SaveChangesAsync() > 0) ? "成功" : "保存失败";

            return result;
        }

        /// <summary>
        /// 返回行业入账信息表实体数据
        /// </summary>
        /// <param name="grp">续费证明数据</param>
        /// <param name="bif">基础资料数据</param>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        private static IndustryCustomerMessageEntity GetIndustryCustomerMessageEntity(GpsRenewalProveEntity grp,BasicInformationEntity bif, GpsRenewalProveFiters filters)
        {
            IndustryCustomerMessageEntity entity = new();
            entity.Init();

            //从续费证明接口入账 默认值
            entity.Month = "12";
            entity.InstallFee = 0;
            entity.PreferentialMonths = 0;
            entity.PreferentialAmount = 0;
            entity.InstallAccountId = "";
            entity.MemberShipGroup = "";
            entity.EntryAuditState = "已入账,未审核";
            entity.DetailAuditState = "金额未审核";
            entity.FeeType = "服务费";
            entity.DataSource = DataSourceType.PC;
            entity.Creator = filters.UserName;

            //开取续费证明时填写的数据
            entity.CarNum = grp.CarNum;
            entity.TerminalID = grp.TerminalID;
            entity.ServiceBeginTime = grp.ServeValidStartDate;
            entity.ServiceEndTime = grp.ServeValidLastDate;
            entity.Money = grp.Money.Value;
            entity.ServiceFee = grp.Money;
            entity.BelongingBusiness = grp.BelongingBusiness;
            entity.BelongingBusinessId = grp.BelongingBusinessId;
            entity.BusinessContacts = grp.Creator;

            //前端入账业务员填写的值
            entity.EntryBusiness = filters.EntryBusiness;
            entity.EntryBusinessId = filters.EntryBusinessId;
            entity.EntryTime = filters.EntryTime;
            entity.EntryType = filters.EntryType;
            entity.RealityCollectionPeople = filters.RealityCollectionPeople;
            entity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            entity.EntryRemarks = filters.EntryRemarks;
            entity.PreferentialAmount = filters.PreferentialAmount;
            entity.PreferentialMonths = filters.PreferentialMonths;

            //其他基础数据从基础资料获取
            entity.BasicinformationId = bif.Id;
            entity.CostomerUnit = bif.CostomerUnit;
            entity.State = (bif.NextTimePayDate < DateTime.Now || bif.NextTimePayDate == null) ? "已过期" : bif.NextTimePayDate > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
            entity.MotorCade = bif.MotorCade;
            entity.CostomerType = bif.CostomerType;
            entity.FirstSigner = bif.FirstSigner;
            entity.FirstSignerId = bif.FirstSignerId;
            entity.FirstSigningTime = bif.FirstSigningTime;
            entity.SelfMadeNumber = bif.SelfMadeNumber;
            entity.UseState = bif.UseState;
            entity.CarType = bif.CarType;

            return entity;
        }

        /// <summary>
        /// 核销回款操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userName">操作人</param>
        /// <param name="invalidatedRemarks">核销理由</param>
        /// <returns></returns>
        public async Task<bool> WriteOffGpsRenewalProveDataAsync(string[] ids, string invalidatedRemarks, string userName)
        {
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            foreach (var item in queryList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.Remarks = userName + "在" + DateTime.Now + "进行核销回款，原因：" + invalidatedRemarks + "\n" + item.Remarks;
                item.PaymentState = "已回款";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加备注
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <param name="remarks">备注</param>
        /// <returns></returns>
        public async Task<bool> AddRemarksAsync(string id, string remarks, string userName)
        {
            if (id.IsBlank())
                return false;

            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            query.Remarks = userName + "在" + DateTime.Now + "备注：" + remarks + "\n" + query.Remarks;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportAsync(GpsRenewalProveFiters filters)
        {
            StatusDto dto = new();
            //没有查询条件返回空值
            if (filters == null || IsFiltersEmpty(filters, false))
            {
                dto.Success = false;
                dto.Message = "查询条件为空，请输入查询条件再进行导出";

                return dto;
            }

            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

            query = await QueryGpsRenewalProve(query, filters, false);

            var querySelect = from g in query
                              select new GpsRenewalProveDto
                              {
                                  Id = g.Id,
                                  BasicInformationId = g.BasicInformationId,
                                  IsInvalidatedStr = g.IsInvalidated ? "是" : "否",
                                  FreightHandleState = g.FreightHandleState,
                                  PrintedHandleState = g.PrintedHandleState,
                                  GeneratedState = g.GeneratedState,
                                  ProveNumber = g.ProveNumber,
                                  PaymentState = g.PaymentState,
                                  CarNum = g.CarNum,
                                  TerminalID = g.TerminalID,
                                  CarOwner = g.CarOwner,
                                  ServeValidStartDate = g.ServeValidStartDate,
                                  ServeValidLastDate = g.ServeValidLastDate,
                                  Money = g.Money,
                                  BelongingBusiness = g.BelongingBusiness,
                                  Creator = g.Creator,
                                  CreateDateTime = g.CreateDateTime,
                                  Remarks = g.Remarks,
                              };

            var queryList = await querySelect.OrderBy(x=>x.CarNum).ThenByDescending(x=>x.ServeValidStartDate).ToListAsync();

            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核")).ToListAsync();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id) ).ToListAsync();

            foreach (var item in queryList)
            {
                //查找该辆车是否已经有入过帐了
                //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                item.EntryState = (querySeviceFee != null || queryInstallFee != null) ? "已入账" : "未入账";

                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId );
                item.NextTimePayDate = queryBasicInformation?.NextTimePayDate;
            }
            if (filters.EntryState.IsNotBlank() && filters.EntryState != "全部")
            {
                queryList = queryList.Where(x => x.EntryState == filters.EntryState).ToList();
            }
          
            if (queryList.Count > 0)
            {
                DataTable dt = new();
                dt.Columns.Add("回款状态", typeof(string));
                dt.Columns.Add("证明编号", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("基础资料下次缴费时间", typeof(string));
                dt.Columns.Add("服务有限开始时间", typeof(string));
                dt.Columns.Add("服务有限期结束时间", typeof(string));
                dt.Columns.Add("金额", typeof(string));
                dt.Columns.Add("所属业务员", typeof(string));
                dt.Columns.Add("下单业务员", typeof(string));
                dt.Columns.Add("下单时间", typeof(string));
                dt.Columns.Add("备注", typeof(string));

                foreach (var item in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["回款状态"] = item.PaymentState;
                    row["证明编号"] = item.ProveNumber;
                    row["车牌号"] = item.CarNum;
                    row["车载号"] = item.TerminalID;
                    row["基础资料下次缴费时间"] = item.NextTimePayDate?.ToString("yyyy-MM-dd");
                    row["服务有限开始时间"] = item.ServeValidStartDate?.ToString("yyyy-MM-dd");
                    row["服务有限期结束时间"] = item.ServeValidLastDate?.ToString("yyyy-MM-dd");
                    row["金额"] = item.Money;
                    row["所属业务员"] = item.BelongingBusiness;
                    row["下单业务员"] = item.Creator;
                    row["下单时间"] = item.CreateDateTime.ToString("yyyy-MM-dd");
                    row["备注"] = item.Remarks;
                    dt.Rows.Add(row);
                }

                var fileName = "续费证明";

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
                    dto.Success = true;
                    dto.Url = getpath;
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "导出失败";
                }
            }
            else
            {
                dto.Success = false;
                dto.Message = "要导的数据为空";
            }

            return dto;
        }

        /// <summary>
        /// 续费证明查询过滤
        /// </summary>
        /// <param name="query">需要过滤的数据</param>
        /// <param name="filters">过滤类</param>
        /// <param name="isCache">是否查询不存在的车牌</param>
        /// <returns></returns>
        private async Task<IQueryable<GpsRenewalProveEntity>> QueryGpsRenewalProve(IQueryable<GpsRenewalProveEntity> query, GpsRenewalProveFiters filters, bool isCache)
        {
            if (filters.UserName.IsNotBlank() && !filters.IsSuperAdminFlag)
            {
                query = query.Where(x => x.Creator == filters.UserName || x.BelongingBusiness == filters.UserName);
            }
            if (filters.CarOwner.IsNotBlank())
            {
                query = query.Where(x => x.CarOwner.Contains(filters.CarOwner));
            }
            if (filters.FreightHandleState.IsNotBlank() && filters.FreightHandleState != "全部")
            {
                query = query.Where(x => x.FreightHandleState == filters.FreightHandleState);
            }
            if (filters.PrintedHandleState.IsNotBlank() && filters.PrintedHandleState != "全部")
            {
                query = query.Where(x => x.PrintedHandleState == filters.PrintedHandleState);
            }
            if (filters.RevertFreightHandleState.IsNotBlank() && filters.RevertFreightHandleState != "全部")
            {
                query = query.Where(x => x.RevertFreightHandleState == filters.RevertFreightHandleState);
            }
            if (filters.PrintedHandleState.IsNotBlank() && filters.PrintedHandleState != "全部")
            {
                query = query.Where(x => x.PrintedHandleState == filters.PrintedHandleState);
            }
            if (filters.GeneratedState.IsNotBlank() && filters.GeneratedState != "全部")
            {
                query = query.Where(x => x.GeneratedState == filters.GeneratedState);
            }
            if (filters.PaymentState.IsNotBlank() && filters.PaymentState != "全部")
            {
                query = query.Where(x => x.PaymentState == filters.PaymentState);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();

                query = query.Where(x => x.Creator == userName);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                query = query.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }
            if (filters.IsInvalidatedStr.IsNotBlank() && filters.IsInvalidatedStr != "全部")
            {
                var isInvalidated = filters.IsInvalidatedStr == "是";
                query = query.Where(x => x.IsInvalidated == isInvalidated);
            }
            if (filters.StartCreateDateTime != null)
            {
                query = query.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                filters.EndCreateDateTime = filters.EndCreateDateTime?.AddHours(23).AddMinutes(59).AddSeconds(59);
                query = query.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.Remarks.IsNotBlank())
            {
                query = query.Where(x => x.Remarks.Contains(filters.Remarks));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum));
                if (isCache)
                    await CacheNoExistCarNum(filters, query);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.TerminalIDArray.ToArray().Contains(x.TerminalID));
            }

            return query;
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="query"></param>
        private async Task CacheNoExistCarNum(GpsRenewalProveFiters filters, IQueryable<GpsRenewalProveEntity> query)
        {
            string[] queryCarNumArray = await query.Select(a => a.CarNum.Trim()).ToArrayAsync();
            string[] differenceCarNumArray = filters.CarNumArray.Except(queryCarNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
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
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        public async Task<StatusDto> UploadFiles(IFormFile files)
        {
            //导入数据总数
            int sum = 0;
            DataRow dr;
            long size = files.Length;
            //验证车辆信息表列表字段  间隔符用英文，
            string column = "证明编号,车牌号,名称,开出时间,经办人,到期时间";
            StatusDto dto = new();
            try
            {
                var formFile = files;
                if (formFile.Length > 0)
                {

                    List<GpsRenewalProveEntity> list = new();

                    DataTable data = ExcelHelper.ExcelToDataTable(formFile.FileName, "续费证明", true, formFile.OpenReadStream());
                    //  验证列表字段
                    bool flag = ExcelHelper.ContainAllColumns(data, column);
                    //列表字段不符合直接返回
                    if (!flag)
                    {
                        dto.Success = false;
                        dto.Message = "列表字段不符合，请核对续费证明列表字段";
                    }

                    //获取安装模式的字典数据
                    var basicInformation = await _context.BasicInformation.Where(x => !x.IsDeleted).ToListAsync();
                    var user = await _context.Users.Where(x => !x.IsDeleted).ToListAsync();

                    try
                    {
                        foreach (DataRow rows in data.Rows)
                        {
                            if (sum == 0)
                            {
                                sum++;
                                continue;
                            }
                            dr = rows;

                            GpsRenewalProveEntity spt = new();
                            spt.Init();
                            spt.BatchPlaceAnOrderId = Guid.NewGuid().ToString("N");
                            spt.PaymentState = "已回款";
                            spt.IsWrittenOff = false;
                            spt.IsInvalidated = false;
                            spt.PrintedHandleState = "无需处理";
                            spt.GeneratedState = "已生成";
                            spt.FreightHandleState = "无需处理";
                            spt.DataSource = DataSourceType.Import;
                            spt.ProveNumber = rows["证明编号"].ToString();

                            /* if (rows["证明编号"].ToString() == null || rows["证明编号"].ToString() == "")
                             {
                                 dto.Success = false;
                                 dto.Message = "第" + sum + "条数据 -" + "证明编号必填";
                                 return dto;
                             }
                             else
                             {
                                 spt.ProveNumber = rows["证明编号"].ToString();
                             }*/
                            if (rows["车牌号"].ToString() == null || rows["车牌号"].ToString() == "")
                            {

                                dto.Success = false;
                                dto.Message = "第" + sum + "条数据 -" + "车牌号必填";
                                return dto;
                            }
                            else
                            {
                                spt.CarNum = rows["车牌号"].ToString();
                                spt.CarNum = spt.CarNum.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                                var bas = basicInformation.FirstOrDefault(x => x.CarNum == spt.CarNum);
                                if (bas != null)
                                {
                                    spt.BasicInformationId = bas.Id;
                                    spt.TerminalID = bas.TerminalID;
                                }
                            }
                            spt.CarOwner = rows["名称"].ToString();
                            if (rows["开出时间"].ToString() != null && rows["开出时间"].ToString() != "")
                            {
                                if (rows["开出时间"].ToString() == "0001-01-01" || rows["开出时间"].ToString() == "0001/01/01" || rows["开出时间"].ToString() == "0001/1/01")
                                {
                                    dto.Success = false;
                                    dto.Message = "第" + sum + "条数据 -" + "开出时间为0001/1/01" + "\r\n" + "正确时间格式:2021/01/01";
                                    return dto;
                                }
                                {
                                    //验证日期
                                    if (DateTime.TryParse(rows["开出时间"].ToString(), out DateTime dt))
                                    {
                                        spt.CreateDateTime = dt;
                                    }
                                    else
                                    {

                                        dto.Success = false;
                                        dto.Message = "第" + sum + "条数据 "+ rows["开出时间"].ToString() + "-开出时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                                        return dto;
                                    }
                                }
                            }
                            else
                            {
                                dto.Success = false;
                                dto.Message = "第" + sum + "条数据 -" + "开出时间必填";
                                return dto;
                            }
                            if (rows["经办人"].ToString() != null && rows["经办人"].ToString() != "")
                            {
                                string creator = rows["经办人"].ToString().Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                                var queryUser = user.FirstOrDefault(x => x.RealName == creator);
                                if (queryUser == null)
                                {
                                    dto.Success = false;
                                    dto.Message = "系统不存在" + "第" + sum + "条数据 -" + "经办人--" + creator + "\r\n" + "请和系统管理员了解相关信息";
                                    return dto;
                                }
                                else
                                {
                                    spt.Creator = rows["经办人"].ToString();
                                    spt.BelongingBusiness = creator;
                                    spt.BelongingBusinessId = queryUser.Id;
                                }
                            }
                            else
                            {
                                dto.Success = false;
                                dto.Message = "第" + sum + "条数据 -" + "经办人必填";
                                return dto;
                            }
                            if (rows["到期时间"].ToString() != null && rows["到期时间"].ToString() != "")
                            {
                                if (rows["到期时间"].ToString() == "0001-01-01" || rows["到期时间"].ToString() == "0001/01/01" || rows["到期时间"].ToString() == "0001/1/01")
                                {
                                    dto.Success = false;
                                    dto.Message = "第" + sum + "条数据 -" + "到期时间为0001/1/01" + "\r\n" + "正确时间格式:2021/01/01";
                                    return dto;
                                }
                                {
                                    //验证日期
                                    if (DateTime.TryParse(rows["到期时间"].ToString(), out DateTime dt))
                                    {
                                        spt.ServeValidLastDate = dt;
                                        spt.ServeValidStartDate = dt.AddYears(-1);
                                    }
                                    else
                                    {

                                        dto.Success = false;
                                        dto.Message = "第" + sum + "条数据 " + rows["到期时间"].ToString() + "-到期时间格式不正确" + "\r\n" + "正确时间格式:2021/01/01";
                                        return dto;
                                    }
                                }
                            }
                            else
                            {
                                dto.Success = false;
                                dto.Message = "第" + sum + "条数据 -" + "到期时间必填";
                                return dto;
                            }
                           /* if (rows["价格"].ToString() == null || rows["价格"].ToString() == "")
                            {
                                dto.Success = false;
                                dto.Message = "第" + sum + "条数据 -" + "价格必填";
                                return dto;
                            }
                            else
                            {
                                spt.Money = decimal.Parse(rows["价格"].ToString());
                            }*/

                            list.Add(spt);
                            sum++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                        dto.Success = false;
                        dto.Message = "第" + sum + "条数据 -" + ex.Message + "报错";
                        return dto;
                    }


                    await _context.GpsRenewalProve.AddRangeAsync(list);

                    if (await _context.SaveChangesAsync() > 0)
                    {
                        dto.Success = true;
                        return dto;
                    }
                    else
                    {
                        dto.Success = false;
                        dto.Message = "存储失败";
                        return dto;
                    }
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "文件为空，请选择文件";
                    return dto;
                }
            }
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = ex.Message;
                return dto;
            }
        }
    }
}
