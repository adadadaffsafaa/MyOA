using iText.Forms;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;
using Aspose.Pdf.Devices;
using JC.Core.Models.Filters;
using JC.Core.Interfaces.Sys;
using JC.Core.Data.Entity.Customer;
using JC.Core.Models.XJData;
using JC.Core.Models.AppDto;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Data;

namespace JC.Core.Services.AppServices.Api.GpsRenewalProve
{
    public class DingTalkGpsRenewalProveService : IDingTalkGpsRenewalProveService
    {
        private readonly ISysService _sysService;
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public DingTalkGpsRenewalProveService(MySQLContext context, ISysService sysService)
        {
            _context = context;
            _sysService = sysService;
        }

        /// <summary>
        /// 获取证明数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveStatDto> GetProveCountAsync(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.UserId.IsNotBlank())
                {
                    query = query.Where(x => x.BelongingBusinessId == apiFilters.UserId);
                }
                if(apiFilters.BelongingBusinessIdArray != null && apiFilters.BelongingBusinessIdArray.Length > 0)
                {
                    query = query.Where(x => apiFilters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }
            }

            var queryList = await query
                 .AsNoTracking()
                 .Select(x => new {
                     x.Id,
                     x.BasicInformationId,
                     x.IsInvalidated,
                     x.PaymentState,
                     x.CreateDateTime,
                     x.IsFreight,
                     x.FreightHandleState,
                     x.ServeValidStartDate,
                     x.ServeValidLastDate,
                     x.Money
                 })
                 .ToListAsync();

            var notPaidList = queryList.Where(x => !x.IsInvalidated && "未回款".Equals(x.PaymentState)).ToList();

            var basicInformationIdArray = notPaidList.Select(x => x.BasicInformationId).ToArray();
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
                 .Select(x => new {
                     x.Id,
                     x.BasicinformationId,
                     x.FeeType,
                     x.ServiceBeginTime,
                     x.ServiceEndTime,
                     x.ServiceFee,
                     x.InstallFee
                 })
                .ToListAsync();

            List<GpsRenewalProveEntity> notPaidNotEntryList = new(); // 未回款未入账数据
            List<GpsRenewalProveEntity> notPaidEntryList = new(); // 未回款已入账数据
            foreach (var item in notPaidList)
            {
                var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                var hasEntry = (querySeviceFee != null || queryInstallFee != null);

                var entity = new GpsRenewalProveEntity
                {
                    Id = item.Id,
                    BasicInformationId = item.BasicInformationId,
                    IsInvalidated = item.IsInvalidated,
                    PaymentState = item.PaymentState,
                    CreateDateTime = item.CreateDateTime,
                    IsFreight = item.IsFreight,
                    FreightHandleState = item.FreightHandleState,
                    ServeValidStartDate = item.ServeValidStartDate,
                    ServeValidLastDate = item.ServeValidLastDate,
                    Money = item.Money
                };

                if (hasEntry)
                    notPaidEntryList.Add(entity);
                else
                    notPaidNotEntryList.Add(entity);
            }

            var now = DateTime.Now;

            // 近一个月
            var startRecentOneMonth = now.AddMonths(-1).Date;                 
            var endRecentOneMonth = now.Date.AddDays(1).AddSeconds(-1);        
            // 超一个月到三个月
            var startOneToThreeMonth = now.AddMonths(-3).Date;                 
            var endOneToThreeMonth = now.AddMonths(-1).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
            // 超过三个月
            var endOverThreeMonth = now.AddMonths(-3).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);

            var dto = new GpsRenewalProveStatDto
            {
                RenewalProveCount = queryList.Count,
                InvalidatedProveCount = queryList.Count(x => x.IsInvalidated),
                PaymentAlreadyCount = queryList.Count(x => !x.IsInvalidated && "已回款".Equals(x.PaymentState)),
                WaitCount = notPaidNotEntryList.Count(),
                EntryWaitCount = notPaidEntryList.Count(),
                NearOneMonthWaitCount = notPaidNotEntryList.Count(x =>  x.CreateDateTime >= startRecentOneMonth && x.CreateDateTime <= endRecentOneMonth),
                ExceedOneMonthWaitCount = notPaidNotEntryList.Count(x => x.CreateDateTime >= startOneToThreeMonth && x.CreateDateTime <= endOneToThreeMonth),
                ExceedThreeMonthWaitCount = notPaidNotEntryList.Count(x => x.CreateDateTime <= endOverThreeMonth),
                FreightWaitDisposeCount = queryList.Count(x => !x.IsInvalidated && x.IsFreight && "待处理".Equals(x.FreightHandleState)),
                FreightAlreadyDisposeCount = queryList.Count(x => !x.IsInvalidated && x.IsFreight && "已处理".Equals(x.FreightHandleState)),
            };

            return dto;
        }

        /// <summary>
        /// 返回基础资料的车辆集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<GpsRenewalProveDto>> GetBasicInformationCarDataListAsync(ApiFilters apiFilters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted);

            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(apiFilters.SearchValue));
            }

            var skip = Math.Max((1 - 1) * 30, 0); //只返回30条数据

            var queryList = await (from i in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = i.Id,
                                       IsSuperAdminFlag = apiFilters.IsSuperAdminFlag,
                                       CarMessageStr = i.CarNum + "(" + i.TerminalID + i.UseState + ")",
                                       NextTimePayDate = i.NextTimePayDate,
                                       CarNum = i.CarNum,
                                       TerminalID = i.TerminalID,
                                       EquipmentName = i.EquipmentName,
                                       BelongingBusinessId = i.BelongingBusinessId,
                                       UseState = i.UseState,
                                       CarType = i.CarType,
                                       NetworkAccessDateStr = i.InstallDate != null ? i.InstallDate.Value.ToString("yyyy-MM-dd") : "",
                                       ServeValidStartDateStr = i.NextTimePayDate != null ? i.NextTimePayDate.Value.ToString("yyyy-MM-dd") : "",
                                       ServeValidLastDateStr = i.NextTimePayDate != null ? i.NextTimePayDate.Value.AddYears(1).ToString("yyyy-MM-dd") : "",
                                   }).OrderBy(x => x.CarNum).Skip(skip).Take(30).ToListAsync();
            return queryList;
        }

        /// <summary>
        /// 返回异常车辆数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<CarAbnormalDto> GetCarAbnormalDataAsync(ApiFilters apiFilters)
        {
            CarAbnormalDto dto = new();

            CXCarFilter filters = new();
            filters.CarNum = apiFilters.CarNum;
            filters.page = 1;
            filters.rows = 15;
            var result = await _sysService.GetCarInfo(filters);

            if (result.rows.Any())
            {
                dto = result.rows.FirstOrDefault();
                dto.AbnormalDateString = dto?.AbnormalDate?.ToString("yyyy-MM-dd HH:mm:ss");
            }

            return dto;
        }

        public async Task<string> IsVerifyBasicInformationAsync(string id, bool isSuperAdminFlag, bool isIssuedAllRenewalProveFlag, string userId)
        {
            var result = "成功";

            var data= await _context.BasicInformation.FirstOrDefaultAsync(x => id == x.Id);


            if (data.UseState == "退网" || data.UseState == "暂停" || data.UseState == "转卖")
            {
                result = data.CarNum + "是" + data.UseState + "车辆，请恢复使用后再来下续费证明单";
                return result;
            }

            //超级管理员、开具所有续费证明不用校验
            if (data.CarType == "行业车" && data.BelongingBusinessId != userId && !isSuperAdminFlag && !isIssuedAllRenewalProveFlag)
            {
                result = data.CarNum + "是行业车并且所属业务员不是你，请更改所属业务员为你再来下续费证明单";
                return result;
            }

            var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.RevertFreightHandleState == "待处理" && id == x.BasicInformationId).ToListAsync();
            if (queryGpsRenewalProveList.Count > 0)
            {
                var carNumArrayString = queryGpsRenewalProveList.Select(x => x.CarNum).ToArray().Join(",");
                result = data.CarNum + "上一张证明已作废，财务未还原货运时间，不能下续费证明单";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 返回设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<GpsRenewalProveDto>> GetEquipmentMessageDataListAsync(ApiFilters apiFilters)
        {
           var query = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted);

            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentModel.Contains(apiFilters.SearchValue));
            }

            var queryList = await (from i in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = i.Id,
                                       VehicleTerminalModelExt = i.EquipmentModel+"("+ i.Manufacturer + ")",
                                       VehicleTerminalModel = i.EquipmentModel,
                                       ProduceFactory = i.Manufacturer,
                                       AnnouncementBatch = i.Batch,
                                       GpsDeviceMode = i.GpsDeviceMode,
                                   }).ToListAsync();

            return queryList;
        }

        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetInvalidatedTaskCountAsync(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.InvalidatedState == apiFilters.InvalidatedState);
            
            //超级管理员角色可以查看所有数据
            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.InvalidatedState == "待处理")
                {
                    query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
                }
                else if (apiFilters.InvalidatedState == "已处理")
                {
                    query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
                }
            }

            var queryList = await query.ToListAsync();

            var groupByList = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.First()).ToList();

            return groupByList.Count.ToString();
        }

        /// <summary>
        /// 存储要开GPS续费证明的数据
        /// </summary>
        /// <param name="dto">要下单的gps续费证明数据</param>
        /// <returns></returns>
        public async Task<StatusDto> AddProveDataAsync(GpsRenewalProveDto dto)
        {
            StatusDto returnDto = new();

            try
            {
                var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.UserId);
                var userName = queryUser != null ? queryUser.RealName : "";

                GpsRenewalProveEntity entity = new();
                entity.Init();
                entity.Creator = userName;
                entity.IsInvalidated = false;
                entity.IsPrinted = dto.IsPrintedStr == "是";
                entity.PrintedHandleState = entity.IsPrinted ? "待处理" : "无需处理";
                entity.IsFreight = dto.IsFreightStr == "是";
                entity.FreightHandleState = entity.IsFreight ? "待处理" : "无需处理";
                entity.GeneratedState = "待生成";
                entity.PaymentState = "未回款";
                entity.Money = dto.Money;
                entity.CarOwner = dto.CarOwner;
                entity.CarNum = dto.CarNum;
                entity.TerminalID = dto.TerminalID;
                entity.VehicleTerminalModel = dto.VehicleTerminalModel;
                entity.AnnouncementBatch = dto.AnnouncementBatch;
                entity.LicensePlateColor = dto.LicensePlateColor;
                entity.GpsDeviceMode = dto.GpsDeviceMode;
                entity.ProduceFactory = dto.ProduceFactory;
                entity.NetworkAccessDate = dto.NetworkAccessDate;
                entity.LastOnlineDate = dto.LastOnlineDate;
                entity.ServeValidStartDate = DateTime.Parse(dto.ServeValidStartDateStr);
                entity.ServeValidLastDate = DateTime.Parse(dto.ServeValidLastDateStr);
                entity.OldServeValidLastDate = dto.NextTimePayDate;
                entity.BelongingBusiness = dto.BelongingBusiness;
                entity.BelongingBusinessId = dto.BelongingBusinessId;
                entity.ProveRemarks = dto.ProveRemarks;
                entity.Remarks = dto.Remarks;
                entity.BatchPlaceAnOrderId = Guid.NewGuid().ToString("N");
                entity.BasicInformationId = dto.Id;
                entity.DataSource = DataSourceType.DingTalk;
                entity.IsWrittenOff = true; //默认需要销账

                //行业车并且不是代办跟渠道的车辆不需要挂账
                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == entity.BasicInformationId);
                if (queryBasicInformation != null && queryBasicInformation.CarType == "行业车" && queryBasicInformation.CostomerType != "代办客户" && queryBasicInformation.CostomerType != "渠道客户")
                {
                    entity.PaymentState = "已回款";
                    entity.IsWrittenOff = false;
                }
                else
                {

                    //存在服务期内的证明，重新开的证明不需要挂账
                    var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && !x.IsInvalidated && x.InvalidatedState != "待处理" && dto.Id == x.BasicInformationId).ToListAsync();
                    var gpsRenewalProve = queryGpsRenewalProveList.FirstOrDefault(x => x.CreateDateTime.Date != entity.CreateDateTime.Date && x.ServeValidStartDate?.AddDays(-3) <= dto.ServeValidStartDate && x.ServeValidLastDate?.AddDays(3) >= dto.ServeValidLastDate);
                    var installPayment = await _context.InstallPayment.FirstOrDefaultAsync(x => !x.IsDeleted && x.CheckStatus == "已审核" && x.BasicInformationId == dto.Id && x.NextTimePayDate == entity.ServeValidLastDate );
                    var serviceFeeRecords = await _context.ServiceFeeRecords.FirstOrDefaultAsync(x => !x.IsDeleted && x.CheckStatus == "已审核" && x.BasicInformationId == dto.Id && x.ThisTimePayDate == entity.ServeValidStartDate && x.NextTimePayDate == entity.ServeValidLastDate);
                   
                    if (gpsRenewalProve != null && installPayment!= null && serviceFeeRecords != null)
                    {
                        entity.PaymentState = "已回款";
                        entity.IsWrittenOff = false;
                    }
                }
                await _context.GpsRenewalProve.AddAsync(entity);

                returnDto.Data = entity.Id;
                returnDto.Success = await _context.SaveChangesAsync() > 0;
                if (!returnDto.Success)
                {
                    returnDto.Message = "下单失败";
                }
            }
            catch (Exception ex)
            {
                log.Error("钉钉续费证明下单出现异常：" + ex.Message);
                returnDto.Success = false;
                returnDto.Message = "下单过程中出现错误（" + ex.Message + "）,请联系管理员";
            }

            return returnDto;
        }

        /// <summary>
        /// GPS续费证明生成电子档
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> GeneratedGpsRenewalProveAsync(ApiFilters apiFilters)
        {
            StatusDto dto = new();
            long proveNumber = 0;
            try
            {
                var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.UserId);
                var userName = queryUser != null ? queryUser.RealName : "";

                //最大的证明编号
                var gpsRenewalProve = _context.GpsRenewalProve.OrderByDescending(x => x.ProveNumber).FirstOrDefault();
                proveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? (long.Parse(gpsRenewalProve.ProveNumber) + 1) : 50435051000;

                var entity = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && apiFilters.Id == x.Id);
                if (entity != null)
                {

                    var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProveTemplate.pdf";
                    string guid = Guid.NewGuid().ToString("N");
                    var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + entity.CarNum + "-" + guid + ".pdf";
                    var imageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + entity.CarNum + "-" + guid + ".Jpeg";
                    var getPsiFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + entity.CarNum + "-" + guid + ".pdf";
                    var getImageFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSRenewalProve" + Path.DirectorySeparatorChar + "GPS-" + entity.CarNum + "-" + guid + ".Jpeg";

                    // 检查文件是否存在
                    if (File.Exists(filePath))
                    {
                        try
                        {
                            // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                            var fileBytes = await File.ReadAllBytesAsync(filePath);
                            using var pdfDocument = new iText.Kernel.Pdf.PdfDocument(new PdfReader(new MemoryStream(fileBytes)), new PdfWriter(psiFileName));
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
                                ("CarOwner", entity.CarOwner),
                                ("CarNum", entity.CarNum),
                                ("VehicleTerminalModel", entity.VehicleTerminalModel),
                                ("ProduceFactory", entity.ProduceFactory),
                                ("InstallDateYear", (entity.NetworkAccessDate?.Year).ToString()),
                                ("InstallDateMonth", (entity.NetworkAccessDate?.Month).ToString()),
                                ("InstallDateDay", (entity.NetworkAccessDate?.Day).ToString()),
                                ("LastUplineDateYear", (entity.LastOnlineDate?.Year).ToString()),
                                ("LastUplineDateMonth", (entity.LastOnlineDate?.Month).ToString()),
                                ("LastUplineDateDay", (entity.LastOnlineDate?.Day).ToString()),
                                ("ThisPaymentDateYear", (entity.ServeValidStartDate?.Year).ToString()),
                                ("ThisPaymentDateMonth", (entity.ServeValidStartDate?.Month).ToString()),
                                ("ThisPaymentDateDay", (entity.ServeValidStartDate?.Day).ToString()),
                                ("NextPaymentDateYear", (entity.ServeValidLastDate?.Year).ToString()),
                                ("NextPaymentDateMonth", (entity.ServeValidLastDate?.Month).ToString()),
                                ("NextPaymentDateDay", (entity.ServeValidLastDate?.Day).ToString()),
                                ("Colors", !string.IsNullOrEmpty(entity.LicensePlateColor) && colorsExportValueMap.ContainsKey(entity.LicensePlateColor)
                                    ? colorsExportValueMap[entity.LicensePlateColor]
                                    : ""),
                                ("Modes", modesExportValueMap.ContainsKey(entity.GpsDeviceMode) ? modesExportValueMap[entity.GpsDeviceMode] : ""),
                                ("Remark", entity.ProveRemarks),
                                ("FillingName", entity.Creator),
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

                            PdfToImage(psiFileName, imageFilePath);

                            entity.ProveNumber = proveNumber.ToString();
                            entity.Generated = userName;
                            entity.GeneratedState = "已生成";
                            entity.GeneratedTime = DateTime.Now;
                            entity.ProveUrlAddress = getPsiFileName;
                            entity.ImageUrlAddress = getImageFileName;

                            dto.Url = getImageFileName;
                            dto.Success = await _context.SaveChangesAsync() > 0;

                        }
                        catch (IOException ex)
                        {
                            // 记录详细的异常信息
                            log.Error("钉钉GPS续费证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                            log.Error("钉钉GPS续费证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                            dto.Success = false;
                            dto.Message = "生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员";
                        }
                        catch (Exception ex)
                        {
                            log.Error("钉钉GPS续费证明生成电子档其他异常详情信息：" + ex.ToString());
                            log.Error("钉钉GPS续费证明生成电子档其他异常信息：" + ex.Message);
                            dto.Success = false;
                            dto.Message = "生成电子档其他错误（" + ex.Message + "）,请联系管理员";
                        }
                    }
                    else
                    {
                        dto.Success = false;
                        dto.Message = "不存在打印模板,请联系管理员";
                    }
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "不存在生成电子档的数据";
                }
            }
            catch (Exception ex)
            {
                log.Error("钉钉生成电子档过程中出现异常详情信息：" + ex.ToString());
                log.Error("钉钉生成电子档过程中出现异常：" + ex.Message);
                dto.Success = false;
                dto.Message = "生成电子档过程中出现错误（" + ex.Message + "）,请联系管理员";
            }

            return dto;
        }

        /// <summary>
        /// pdf转图片
        /// </summary>
        /// <param name="pdfPath">pdf路径</param>
        /// <param name="imagePath">输出图片路径</param>
        public static void PdfToImage(string pdfPath, string imagePath)
        {
            //去除水印许可证
            new Aspose.Pdf.License().SetLicense(new MemoryStream(Convert.FromBase64String("PExpY2Vuc2U+CiAgPERhdGE+CiAgICA8TGljZW5zZWRUbz5TdXpob3UgQXVuYm94IFNvZnR3YXJlIENvLiwgTHRkLjwvTGljZW5zZWRUbz4KICAgIDxFbWFpbFRvPnNhbGVzQGF1bnRlYy5jb208L0VtYWlsVG8+CiAgICA8TGljZW5zZVR5cGU+RGV2ZWxvcGVyIE9FTTwvTGljZW5zZVR5cGU+CiAgICA8TGljZW5zZU5vdGU+TGltaXRlZCB0byAxIGRldmVsb3BlciwgdW5saW1pdGVkIHBoeXNpY2FsIGxvY2F0aW9uczwvTGljZW5zZU5vdGU+CiAgICA8T3JkZXJJRD4yMDA2MDIwMTI2MzM8L09yZGVySUQ+CiAgICA8VXNlcklEPjEzNDk3NjAwNjwvVXNlcklEPgogICAgPE9FTT5UaGlzIGlzIGEgcmVkaXN0cmlidXRhYmxlIGxpY2Vuc2U8L09FTT4KICAgIDxQcm9kdWN0cz4KICAgICAgPFByb2R1Y3Q+QXNwb3NlLlRvdGFsIGZvciAuTkVUPC9Qcm9kdWN0PgogICAgPC9Qcm9kdWN0cz4KICAgIDxFZGl0aW9uVHlwZT5FbnRlcnByaXNlPC9FZGl0aW9uVHlwZT4KICAgIDxTZXJpYWxOdW1iZXI+OTM2ZTVmZDEtODY2Mi00YWJmLTk1YmQtYzhkYzBmNTNhZmE2PC9TZXJpYWxOdW1iZXI+CiAgICA8U3Vic2NyaXB0aW9uRXhwaXJ5PjIwMjEwODI3PC9TdWJzY3JpcHRpb25FeHBpcnk+CiAgICA8TGljZW5zZVZlcnNpb24+My4wPC9MaWNlbnNlVmVyc2lvbj4KICAgIDxMaWNlbnNlSW5zdHJ1Y3Rpb25zPmh0dHBzOi8vcHVyY2hhc2UuYXNwb3NlLmNvbS9wb2xpY2llcy91c2UtbGljZW5zZTwvTGljZW5zZUluc3RydWN0aW9ucz4KICA8L0RhdGE+CiAgPFNpZ25hdHVyZT5wSkpjQndRdnYxV1NxZ1kyOHFJYUFKSysvTFFVWWRrQ2x5THE2RUNLU0xDQ3dMNkEwMkJFTnh5L3JzQ1V3UExXbjV2bTl0TDRQRXE1aFAzY2s0WnhEejFiK1JIWTBuQkh1SEhBY01TL1BSeEJES0NGbWg1QVFZRTlrT0FxSzM5NVBSWmJRSGowOUNGTElVUzBMdnRmVkp5cUhjblJvU3dPQnVqT1oyeDc4WFE9PC9TaWduYXR1cmU+CjwvTGljZW5zZT4=")));

            // 打开 PDF 文档
            Aspose.Pdf.Document pdfDocument = new(pdfPath);

            // 设置页码
            int pageNumber = 1;

            // 为输出图像创建 FileStream
            using FileStream imageStream = new(string.Format(imagePath, pageNumber), FileMode.Create);

            // 创建分辨率对象
            Resolution resolution = new(300);

            // 创建具有指定属性的 Jpeg 设备
            // 宽度、高度、分辨率
            JpegDevice JpgDevice = new(1150, 800, resolution);

            // 转换特定页面并将图像保存到流
            JpgDevice.Process(pdfDocument.Pages[pageNumber], imageStream);

            // 关闭流
            imageStream.Close();
        }

        /// <summary>
        /// 获取证明集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GetProveDataListAsync(ApiFilters apiFilters)
        {
            var query = queryProveDataList(apiFilters);

            var queryIQueryable = (from q in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = q.Id,
                                       BasicInformationId = q.BasicInformationId,
                                       CreateDateTime = q.CreateDateTime,
                                       ProveNumber = q.ProveNumber ?? "未生成电子档",
                                       CarNum = q.CarNum,
                                       TerminalID = q.TerminalID,
                                       CarOwner = q.CarOwner,
                                       Money = q.Money,
                                       BelongingBusiness = q.BelongingBusiness,
                                       PrintedHandleState = q.PrintedHandleState,
                                       FreightHandleState = q.FreightHandleState,
                                       GeneratedState = q.GeneratedState,
                                       PaymentState = q.PaymentState,
                                       IsInvalidatedStr = q.IsInvalidated ? "是" : "否",
                                       InvalidatedState = q.InvalidatedState,
                                       ProveUrlAddress = q.ProveUrlAddress,
                                       ImageUrlAddress = q.ImageUrlAddress,
                                       ServeValidStartDate = q.ServeValidStartDate,
                                       ServeValidLastDate = q.ServeValidLastDate,
                                       ServeValidDateStr = (q.ServeValidStartDate != null ? q.ServeValidStartDate.Value.ToString("yyyy-MM-dd") : "") + "至" + (q.ServeValidLastDate != null ? q.ServeValidLastDate.Value.ToString("yyyy-MM-dd") : ""),
                                   });


            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var records = 0;

            List<GpsRenewalProveDto> queryList = new();

            if (apiFilters.TaskType == "回款" && apiFilters.DisposeState != "已回款")
            {
                var selectList = await queryIQueryable.ToListAsync();

                var basicInformationIdArray = selectList.Select(x => x.BasicInformationId).ToArray();
                var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
                 .Select(x => new {
                     x.Id,
                     x.BasicinformationId,
                     x.FeeType,
                     x.ServiceBeginTime,
                     x.ServiceEndTime,
                     x.ServiceFee,
                     x.InstallFee
                 })
                .ToListAsync();

                foreach (var item in selectList)
                {
                    //查找该辆车是否已经有入过帐了
                    //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                    //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                    var hasEntry = (querySeviceFee != null || queryInstallFee != null);
                    item.EntryState = hasEntry ? "已入账" : "未入账";
                }

                if(apiFilters.DisposeState == "已入账、未审核")
                {
                    selectList = selectList.Where(x => x.EntryState == "已入账").ToList();
                }
                else
                {
                    selectList = selectList.Where(x => x.EntryState == "未入账").ToList();
                }

                records = selectList.Count;

                queryList = selectList.OrderByDescending(x => x.CreateDateTime)
                                       .ThenByDescending(x => x.ProveNumber)
                                       .Skip(skip).Take(apiFilters.rows)
                                       .ToList();
            }
            else
            {
                queryList = await queryIQueryable
                            .OrderByDescending(x => x.CreateDateTime)
                            .ThenByDescending(x => x.ProveNumber)
                            .Skip(skip).Take(apiFilters.rows)
                            .ToListAsync();

                var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
                var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
                 .Select(x => new {
                     x.Id,
                     x.BasicinformationId,
                     x.FeeType,
                     x.ServiceBeginTime,
                     x.ServiceEndTime,
                     x.ServiceFee,
                     x.InstallFee
                 })
                .ToListAsync();

                records = query.Count();

                foreach (var item in queryList)
                {
                    //查找该辆车是否已经有入过帐了
                    //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                    //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                    item.EntryState = (querySeviceFee != null || queryInstallFee != null) ? "已入账" : "未入账";
                }
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList,
                records = records,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }

        /// <summary>
        /// 导出证明数据集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportProveDataListAsync(ApiFilters apiFilters)
        {
            var query = queryProveDataList(apiFilters);

            var queryList = await (from q in query
                                   select new GpsRenewalProveDto
                                   {
                                       Id = q.Id,
                                       BasicInformationId = q.BasicInformationId,
                                       CreateDateTime = q.CreateDateTime,
                                       ProveNumber = q.ProveNumber ?? "未生成电子档",
                                       CarNum = q.CarNum,
                                       TerminalID = q.TerminalID,
                                       CarOwner = q.CarOwner,
                                       Money = q.Money,
                                       BelongingBusiness = q.BelongingBusiness,
                                       PrintedHandleState = q.PrintedHandleState,
                                       FreightHandleState = q.FreightHandleState,
                                       GeneratedState = q.GeneratedState,
                                       PaymentState = q.PaymentState,
                                       IsInvalidatedStr = q.IsInvalidated ? "是" : "否",
                                       InvalidatedState = q.InvalidatedState,
                                       ProveUrlAddress = q.ProveUrlAddress,
                                       ImageUrlAddress = q.ImageUrlAddress,
                                       Remarks = q.Remarks,
                                       ServeValidStartDate = q.ServeValidStartDate,
                                       ServeValidLastDate = q.ServeValidLastDate,
                                       ServeValidDateStr = (q.ServeValidStartDate != null ? q.ServeValidStartDate.Value.ToString("yyyy-MM-dd") : "") + "至" + (q.ServeValidLastDate != null ? q.ServeValidLastDate.Value.ToString("yyyy-MM-dd") : ""),
                                   }).OrderByDescending(x => x.CreateDateTime)
                                   .ThenByDescending(x => x.ProveNumber)
                                   .ToListAsync();

            StatusDto dto = new();

            if (!queryList.Any())
                return new StatusDto { Success = false, Message = "无导出数据" };

            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();

            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
            .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
            .Select(x => new
            {
                x.BasicinformationId,
                x.FeeType,
                x.ServiceBeginTime,
                x.ServiceEndTime,
                x.ServiceFee,
                x.InstallFee
            })
            .AsNoTracking()
            .ToListAsync();

            var queryBasicInformationList = await _context.BasicInformation
                .Where(x => basicInformationIdArray.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.CostomerUnit
                })
                .AsNoTracking()
                .ToListAsync();

            DataTable dt = new();
            dt.Columns.AddRange(new DataColumn[]
            {
                new("车牌号"), new("证明编号"), new("车主/业主"), new("开具时间"),
                new("所属业务员"), new("车载号"), new("金额"), new("是否作废"),
                new("货运处理状态"), new("生成电子档状态"), new("回款状态"), new("入账状态"),
                new("服务起止时间"), new("备注")
            });

            foreach (var ve in queryList)
            {
                var entryState = "已入账";
                if (apiFilters.TaskType == "回款" && apiFilters.DisposeState != "已回款")
                {
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == ve.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == ve.ServeValidStartDate && x.ServiceEndTime == ve.ServeValidLastDate && x.ServiceFee == ve.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == ve.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == ve.ServeValidLastDate && x.InstallFee == ve.Money);
                    entryState = (querySeviceFee != null || queryInstallFee != null) ? "已入账" : "未入账";

                    bool shouldSkip = false;

                    if (apiFilters.DisposeState == "已入账、未审核" && entryState != "已入账")
                        shouldSkip = true;

                    else if (apiFilters.DisposeState != "已入账、未审核" && entryState != "未入账")
                        shouldSkip = true;

                    if (shouldSkip)
                        continue;
                }

                var basicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == ve.BasicInformationId);

                dt.Rows.Add(
                    ve.CarNum,
                    ve.ProveNumber,
                    basicInformation?.CostomerUnit,
                    ve.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ve.BelongingBusiness,
                    ve.TerminalID,
                    ve.Money,
                    ve.IsInvalidatedStr,
                    ve.FreightHandleState,
                    ve.GeneratedState,
                    ve.PaymentState,
                    entryState,
                    ve.ServeValidDateStr ?? "",
                    ve.Remarks ?? ""
                );
            }
            var fileName = "ProveDataList";

            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
            var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

            var sheetName = fileName;

            FileInfo file = new(path);
            if (file.Exists)
            {
                file.Delete();
                file = new FileInfo(path);
            }

            var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
            dto.Success = flag;
            dto.Url = getpath;
            dto.Message = flag ? "导出成功" : "导出失败";

            return dto;

        }

        public IQueryable<GpsRenewalProveEntity> queryProveDataList(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted);

            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.UserId.IsNotBlank())
                {
                    query = query.Where(x => x.BelongingBusinessId == apiFilters.UserId);
                }
                if (apiFilters.BelongingBusinessIdArray != null && apiFilters.BelongingBusinessIdArray.Length > 0)
                {
                    query = query.Where(x => apiFilters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }
            }
            if (apiFilters.TaskType.IsNotBlank())
            {
                var now = DateTime.Now;

                // 作废任务
                if (apiFilters.TaskType == "作废")
                {
                    query = query.Where(x => x.IsInvalidated);
                }
                // 回款任务
                else if (apiFilters.TaskType == "回款")
                {
                    if (apiFilters.DisposeState.IsNotBlank())
                    {
                        if (apiFilters.DisposeState == "已回款")
                        {
                            query = query.Where(x => !x.IsInvalidated && x.PaymentState == "已回款");
                        }
                        else
                        {
                            query = query.Where(x => !x.IsInvalidated && x.PaymentState == "未回款");

                            // 时间区间筛选
                            DateTime start, end;
                            switch (apiFilters.DisposeState)
                            {
                                case "未回款":
                                    break;

                                case "近一月未回款":
                                    start = now.AddMonths(-1).Date;
                                    end = now.Date.AddDays(1).AddSeconds(-1);
                                    query = query.Where(x => x.CreateDateTime >= start && x.CreateDateTime <= end);
                                    break;

                                case "超一月未回款":
                                    start = now.AddMonths(-3).Date;
                                    end = now.AddMonths(-1).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
                                    query = query.Where(x => x.CreateDateTime >= start && x.CreateDateTime <= end);
                                    break;

                                case "超三月未回款":
                                    end = now.AddMonths(-3).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
                                    query = query.Where(x => x.CreateDateTime <= end);
                                    break;
                            }
                        }
                    }
                }
                // 货运任务
                else if (apiFilters.TaskType == "货运" && apiFilters.DisposeState.IsNotBlank())
                {
                    query = query.Where(x => !x.IsInvalidated && x.IsFreight && x.FreightHandleState == apiFilters.DisposeState);
                }
            }
            if (!string.IsNullOrWhiteSpace(apiFilters.SearchContent) && !string.IsNullOrWhiteSpace(apiFilters.Separator))
            {
                var separator = apiFilters.Separator;
                var content = apiFilters.SearchContent.TrimStart(separator.ToCharArray());

                string[] contentArray = Array.Empty<string>();

                switch (apiFilters.SearchType)
                {
                    case "carNum":
                        if (!content.StartsWith(separator))
                            content = separator + content;

                        contentArray = Regex
                            .Split(content, $"(?={Regex.Escape(separator)})") // 在分隔符前断开
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => s.Trim())
                            .ToArray();
                        break;

                    case "proveNumber":
                        if (int.TryParse(separator, out int n) && n > 0)
                        {
                            contentArray = StringExtension
                                .GetSeparateSubString(content, n)
                                .Cast<string>()
                                .ToArray();
                        }
                        break;
                }

                if (contentArray.Length > 0)
                {
                    query = apiFilters.SearchType switch
                    {
                        "carNum" => query.Where(x => contentArray.Contains(x.CarNum)),
                        "proveNumber" => query.Where(x => contentArray.Contains(x.ProveNumber)),
                        _ => query
                    };
                }
            }

            return query;
        }

        /// <summary>
        /// 查询证明数据集合
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<GpsRenewalProveDto>> SelectProveDataListAsync(string carNum)
        {
            var queryList = await (from q in _context.GpsRenewalProve
                                   where !q.IsDeleted && q.CarNum == carNum
                                   select new GpsRenewalProveDto
                                   {
                                       Id = q.Id,
                                       BasicInformationId = q.BasicInformationId,
                                       ProveNumber = q.ProveNumber ?? "未生成电子档",
                                       CarNum = q.CarNum,
                                       TerminalID = q.TerminalID,
                                       CarOwner = q.CarOwner,
                                       Money = q.Money,
                                       BelongingBusiness = q.BelongingBusiness,
                                       PrintedHandleState = q.PrintedHandleState,
                                       FreightHandleState = q.FreightHandleState,
                                       GeneratedState = q.GeneratedState,
                                       PaymentState = q.PaymentState,
                                       IsInvalidatedStr = q.IsInvalidated ? "是" : "否",
                                       InvalidatedState = q.InvalidatedState,
                                       ProveUrlAddress = q.ProveUrlAddress,
                                       ImageUrlAddress=q.ImageUrlAddress,
                                       ServeValidStartDate = q.ServeValidStartDate,
                                       ServeValidLastDate = q.ServeValidLastDate,
                                       ServeValidDateStr = (q.ServeValidStartDate != null ? q.ServeValidStartDate.Value.ToString("yyyy-MM-dd") : "") + "至" + (q.ServeValidLastDate != null ? q.ServeValidLastDate.Value.ToString("yyyy-MM-dd") : ""),
                                   }).OrderByDescending(x => x.ServeValidLastDate)
                                   .ToListAsync();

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

            return queryList;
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

            if (query != null)
            {
                dto.Id = query.Id;
                dto.Creator = query.Creator;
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
        /// 编辑GPS续费证明数据
        /// </summary>
        /// <param name="dto">更新的数据</param>
        /// <returns></returns>
        public async Task<bool> EditProveDataAsync(GpsRenewalProveDto dto)
        {
            //后端也需要校验编辑的数据还没有被处理，以防处理了，用户没有刷新页面进行编辑数据
            var query = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsInvalidated && x.PrintedHandleState != "已处理" && x.FreightHandleState != "已处理" && x.GeneratedState != "已生成" && x.Id == dto.Id);

            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.UserId);
            var userName = user != null ? user.RealName : "";

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsPrinted = dto.IsPrintedStr == "是";
                query.PrintedHandleState = query.IsPrinted ? "待处理" : "无需处理";
                query.IsFreight = dto.IsFreightStr == "是";
                query.FreightHandleState = query.IsFreight ? "待处理" : "无需处理";
                query.Money = dto.Money;
                query.CarOwner = dto.CarOwner;
                query.VehicleTerminalModel = dto.VehicleTerminalModel;
                query.ProduceFactory = dto.ProduceFactory;
                query.AnnouncementBatch = dto.AnnouncementBatch;
                query.LicensePlateColor = dto.LicensePlateColor;
                query.GpsDeviceMode = dto.GpsDeviceMode;
                query.LastOnlineDate = dto.LastOnlineDate;
                query.ServeValidStartDate = DateTime.Parse(dto.ServeValidStartDateStr);
                query.ServeValidLastDate = DateTime.Parse(dto.ServeValidLastDateStr);
                query.ProveRemarks = dto.ProveRemarks;
                query.Remarks = dto.Remarks;

                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        /// <summary>
        /// 删除证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> DeleteGpsRenewalProveAsync(ApiFilters apiFilters)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.UserId);
            var userName = user != null ? user.RealName : "";

            var gpsRenewalProve = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.Id);
            if(gpsRenewalProve != null)
            {
                gpsRenewalProve.Updater = userName;
                gpsRenewalProve.UpdateTime = DateTime.Now;
                gpsRenewalProve.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 申请作废GPS续费证明数据
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> InvalidatedProveDataAsync(ApiFilters apiFilters)
        {
            StatusDto dto = new();

            var batchInvalidatedId = Guid.NewGuid().ToString("N"); //批量作废id

            var gpsRenewalProve = _context.GpsRenewalProve.FirstOrDefault(x => !x.IsDeleted && !x.IsInvalidated && x.Id == apiFilters.Id);

            /*//获取小组组长，审核员为小组组长
              //2024-07-24 取消审批的功能
            var tGroupDto = (from u in _context.Users
                             join r in _context.UsersGroupRelation on u.Id equals r.UsersId
                             join t in _context.TGroup on r.GroupId equals t.Id
                             where !u.IsDeleted && !r.IsDeleted && !t.IsDeleted && u.Id == apiFilters.UserId
                             select new
                             {
                                 u.RealName,
                                 t.TeamLeader,
                                 t.TeamLeaderId,
                             }).FirstOrDefault();*/

            /* if (tGroupDto != null)
             {
                 gpsRenewalProve.InvalidatedState = "待处理";
                 gpsRenewalProve.BatchInvalidatedId = batchInvalidatedId;
                 gpsRenewalProve.InvalidatedRemarks = tGroupDto.RealName + "在" + DateTime.Now + "申请作废\n原因：" + apiFilters.InvalidatedRemarks;
                 gpsRenewalProve.CurrentInvalidatedAuditName = tGroupDto.TeamLeader;
                 gpsRenewalProve.CurrentInvalidatedAuditId = tGroupDto.TeamLeaderId;

                 dto.Success = await _context.SaveChangesAsync() > 0;
                 dto.Message = dto.Success ? "存储成功" : "申请失败";
             }
             else
             {
                 dto.Success = false;
                 dto.Message = "不存在小组或者组长";
             }*/

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == apiFilters.UserId);
            var userName = user != null ? user.RealName : "";
            gpsRenewalProve.IsInvalidated = true;
            gpsRenewalProve.BatchInvalidatedId = batchInvalidatedId;
            gpsRenewalProve.InvalidatedRemarks = userName + "在" + DateTime.Now + "申请作废\n原因：" + apiFilters.InvalidatedRemarks;

            //原本证明需要处理货运，并且财务已处理货运，需要还原货运时间
            if (gpsRenewalProve.IsFreight && gpsRenewalProve.FreightHandleState == "已处理")
            {
                gpsRenewalProve.RevertFreightHandleState = "待处理";
            }

            dto.Success = await _context.SaveChangesAsync() > 0;
            dto.Message = dto.Success ? "存储成功" : "申请失败";

            return dto;
        }

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedTaskListAsync(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.InvalidatedState == apiFilters.InvalidatedState);
            
            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(apiFilters.SearchValue) || x.CarOwner.Contains(apiFilters.SearchValue) || x.BelongingBusiness.Contains(apiFilters.SearchValue));
            }

            //超级管理员角色可以查看所有数据
            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.InvalidatedState == "待处理")
                {
                    query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
                }
                else if (apiFilters.InvalidatedState == "已处理")
                {
                    query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
                }
            }

            var queryList = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            var groupList = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.First()).ToList();

            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var gpsRenewalProveDtoSelect = groupList.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                BatchInvalidatedId = x.BatchInvalidatedId,
                BelongingBusiness = x.BelongingBusiness,
                CarOwner = x.CarOwner,
                Creator = x.Creator,
            }).Skip(skip).Take(apiFilters.rows).ToList();

            foreach (var item in gpsRenewalProveDtoSelect)
            {
                var list = queryList.Where(x => x.BatchInvalidatedId == item.BatchInvalidatedId).Select(x => x.CarNum).ToList();
                item.CarSum = list.Count;
                item.CarNumString = list.Join(",");
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = gpsRenewalProveDtoSelect,
                records = groupList.Count,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveDto> GetInvalidatedTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId).ToListAsync();

            var invalidatedTask = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in invalidatedTask
                         select new GpsRenewalProveDto
                         {
                             Id = e.Id,
                             BelongingBusiness = e.BelongingBusiness,
                             Creator = e.Creator,
                             InvalidatedRemarks = e.InvalidatedRemarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n金额:{item.Money}\n服务起止时间:{item.ServeValidStartDate?.ToString("yyyy-MM-dd")}至{item.ServeValidLastDate?.ToString("yyyy-MM-dd")}";
                return $"{carMessage}\n";
            }));

            query.CarMessageStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> AgreeInvalidatedProveAsync(ApiFilters apiFilters)
        {
            var queryGpsRenewalProveList = _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId)
                .ToList();

            if (queryGpsRenewalProveList.Any())
            {
                //获取到当前审核人id
                var currentInvalidatedAuditId = queryGpsRenewalProveList.FirstOrDefault().CurrentInvalidatedAuditId;

                //获取当前审核人id父组
                var tGroupDto = (from u in _context.Users
                                 join r in _context.UsersGroupRelation on u.Id equals r.UsersId
                                 join t in _context.TGroup on r.GroupId equals t.Id
                                 where !u.IsDeleted && !r.IsDeleted && !t.IsDeleted && u.Id == currentInvalidatedAuditId
                                 select new TGroupDto
                                 {
                                     Id = t.Id,
                                     ParentGroupId = t.ParentGroupId
                                 }).FirstOrDefault();

                //父组不为空说明还有上级部门
                //父组不为空并且父组不是超级管理员就将流程流转到父组组长
                if (tGroupDto != null && tGroupDto.ParentGroupId.IsNotBlank() && tGroupDto.ParentGroupId != "0425f36c2758498786300e4b9fe59443")
                {
                    var tGroup = _context.TGroup.FirstOrDefault(x => !x.IsDeleted && x.Id == tGroupDto.ParentGroupId);
                    if (tGroup != null)
                    {
                        //还有上级部门，需要将流程流转到上级审核
                        SendToSuperior(queryGpsRenewalProveList, tGroup);
                    }
                }
                else //父组为空结束流程
                {
                    //没有上级部门，申请作废流程结束
                    CompleteProcess(queryGpsRenewalProveList);
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 还有上级部门，需要将流程流转到上级审核
        /// </summary>
        /// <param name="queryGpsRenewalProveList"></param>
        /// <param name="tGroup"></param>
        private static void SendToSuperior(List<GpsRenewalProveEntity> queryGpsRenewalProveList, TGroupEntity tGroup)
        {
            foreach (var item in queryGpsRenewalProveList)
            {
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks; ;

                //将当前审核员拼接到历史审核员上，用于后续的查询
                item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                //将上级的组长赋值给当前审核员，流程例为=》小组组长审核完->部门负责人审核
                item.CurrentInvalidatedAuditId = tGroup.TeamLeaderId;
                item.CurrentInvalidatedAuditName = tGroup.TeamLeader;
            }
        }

        /// <summary>
        /// 没有上级部门，流程结束
        /// </summary>
        /// <param name="queryGpsRenewalProveList"></param>
        /// <param name="tGroup"></param>
        private static void CompleteProcess(List<GpsRenewalProveEntity> queryGpsRenewalProveList)
        {
            foreach (var item in queryGpsRenewalProveList)
            {
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks;

                //将当前审核员拼接到历史审核员上，用于后续的查询
                item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                //流程结束将当前审核人赋值空
                item.CurrentInvalidatedAuditId = "";
                item.CurrentInvalidatedAuditName = "";

                item.IsInvalidated = true;
                item.InvalidatedState = "已处理";

                //原本证明需要处理货运，并且财务已处理货运，需要还原货运时间
                if (item.IsFreight && item.FreightHandleState == "已处理")
                {
                    item.RevertFreightHandleState = "待处理";
                }
            }
        }

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> RefuseInvalidatedProveAsync(ApiFilters apiFilters)
        {
            var queryList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId).ToList();

            foreach (var item in queryList)
            {
                item.InvalidatedState = "不同意";
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "不同意作废，原因:" + apiFilters.InvalidatedAuditRemarks + "\n" + item.InvalidatedAuditRemarks;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<GpsRenewalProveDto> GetGpsRenewalProveEntryDataAsync(string id, string userId)
        {
            GpsRenewalProveDto dto = new();

            var gpsRenewalProve = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            dto.CarOwner = gpsRenewalProve.CarOwner;
            dto.Money = gpsRenewalProve.Money;
            dto.EntryMoney = gpsRenewalProve.Money;
            dto.CarNum = gpsRenewalProve.CarNum;
            dto.TerminalID = gpsRenewalProve.TerminalID;

            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);
            dto.EntryTime = DateTime.Now.ToString("yyyy-MM-dd");
            dto.EntryBusiness = user?.RealName;
            dto.EntryBusinessId = userId;
            dto.RealityCollectionPeople = user?.RealName;
            dto.RealityCollectionPeopleId = userId;

            var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && gpsRenewalProve.BasicInformationId == x.Id);
            if(queryBasicInformation != null)
            {
                dto.CarOwner = queryBasicInformation.CostomerUnit;
            }

            return dto;
        }
        public async Task<GpsRenewalProveDto> GetGpsRenewalProveBatchEntryDataAsync(string idArrayString, string userId)
        {
            GpsRenewalProveDto dto = new();

            var idArray = idArrayString.Split(",");
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();
            if (queryList.Any())
            {
                dto.CarOwner = queryBasicInformationList.Any() ? queryBasicInformationList[0].CostomerUnit : queryList[0].CarOwner;
                dto.CarSum = queryList.Count;
                dto.Money = queryList.Sum(x => x.Money);
                dto.EntryMoney = queryList.Sum(x => x.Money);
                dto.IdArrayStr = idArrayString;
            }

            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);
            dto.EntryTime = DateTime.Now.ToString("yyyy-MM-dd");
            dto.EntryBusiness = user?.RealName;
            dto.EntryBusinessId = userId;
            dto.RealityCollectionPeople = user?.RealName;
            dto.RealityCollectionPeopleId = userId;

            return dto;
        }

        public async Task<StatusDto> EntryProveDataAsync(GpsRenewalProveDto dto)
        {
            StatusDto returnDto = new();

            try
            {
                var queryGpsRenewalProve = await _context.GpsRenewalProve.FirstOrDefaultAsync(x => !x.IsDeleted && dto.Id == x.Id);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryGpsRenewalProve.BasicInformationId == x.Id);

                var entity = GetIndustryCustomerMessageEntity(queryGpsRenewalProve, queryBasicInformation, dto);

                var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.UserId);
                var userName = queryUser != null ? queryUser.RealName : "";
                entity.Creator = userName;

                await _context.IndustryCustomerMessage.AddAsync(entity);

                returnDto.Data = entity.Id;
                returnDto.Success = await _context.SaveChangesAsync() > 0;
                if (!returnDto.Success)
                {
                    returnDto.Message = "入账失败";
                }
            }
            catch (Exception ex)
            {
                log.Error("钉钉续费证明入账出现异常：" + ex.Message);
                returnDto.Success = false;
                returnDto.Message = "入账过程中出现错误（" + ex.Message + "）,请联系管理员";
            }

            return returnDto;
        }

        /// <summary>
        /// 返回行业入账信息表实体数据
        /// </summary>
        /// <param name="grp">续费证明数据</param>
        /// <param name="bif">基础资料数据</param>
        /// <param name="dto">前端数据</param>
        /// <returns></returns>
        private static IndustryCustomerMessageEntity GetIndustryCustomerMessageEntity(GpsRenewalProveEntity grp, BasicInformationEntity bif, GpsRenewalProveDto dto)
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
            entity.DataSource = DataSourceType.DingTalk;
            entity.IndustryCustomerAccountId = Guid.NewGuid().ToString("N");

            //开取续费证明时填写的数据
            entity.CarNum = grp.CarNum;
            entity.TerminalID = grp.TerminalID;
            entity.ServiceBeginTime = grp.ServeValidStartDate;
            entity.ServiceEndTime = grp.ServeValidLastDate;
            entity.Money = grp.Money.Value;
            entity.ServiceFee = grp.Money;
            entity.ReceivablesMoney = grp.Money.Value;
            entity.EntryMoney = grp.Money;
            entity.BelongingBusiness = grp.BelongingBusiness;
            entity.BelongingBusinessId = grp.BelongingBusinessId;
            entity.BusinessContacts = grp.Creator;

            //前端入账业务员填写的值
            entity.EntryBusiness = dto.EntryBusiness;
            entity.EntryBusinessId = dto.EntryBusinessId;
            entity.EntryTime = DateTime.Parse(dto.EntryTime);
            entity.EntryType = dto.EntryType;
            entity.RealityCollectionPeople = dto.RealityCollectionPeople;
            entity.RealityCollectionPeopleId = dto.RealityCollectionPeopleId;
            entity.EntryRemarks = dto.EntryRemarks;
            entity.PreferentialAmount = dto.PreferentialAmount;
            entity.PreferentialMonths = dto.PreferentialMonths;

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
        /// 获取登录用户所属小组名下各业务员证明金额
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<List<GpsRenewalProveDto>> GetBelongingBusinessGpsRenewalProveListAsync(string[] belongingBusinessIdArray)
        {
            List<GpsRenewalProveDto> queryList = new();

            var queryGpsRenewalProveList = await _context.GpsRenewalProve.Where(x =>!x.IsDeleted &&  belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            //未回款证明集合
            var allUnpaidGpsRenewalProveList = queryGpsRenewalProveList.Where(x => !x.IsInvalidated && x.PaymentState == "未回款").ToList();
            //作废证明集合
            var allInvalidatedGpsRenewalProveList = queryGpsRenewalProveList.Where(x => x.IsInvalidated).ToList();

            var basicInformationIdArray = allUnpaidGpsRenewalProveList.Select(x => x.BasicInformationId).ToArray();
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
                 .Select(x => new {
                     x.Id,
                     x.BasicinformationId,
                     x.FeeType,
                     x.ServiceBeginTime,
                     x.ServiceEndTime,
                     x.ServiceFee,
                     x.InstallFee
                 })
                .ToListAsync();

            var queryUsersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            foreach (var business in queryUsersList)
            {
                //未回款证明集合
                var unpaidGpsRenewalProveList = allUnpaidGpsRenewalProveList.Where(x => x.BelongingBusinessId == business.Id && !x.IsInvalidated && x.PaymentState == "未回款").ToList();

                List<GpsRenewalProveEntity> notPaidNotEntryList = new(); // 未回款未入账数据
                List<GpsRenewalProveEntity> notPaidEntryList = new(); // 未回款已入账数据
                foreach (var item in unpaidGpsRenewalProveList)
                {
                    var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                    var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                    var hasEntry = (querySeviceFee != null || queryInstallFee != null);

                    var entity = new GpsRenewalProveEntity
                    {
                        Id = item.Id,
                        BasicInformationId = item.BasicInformationId,
                        IsInvalidated = item.IsInvalidated,
                        PaymentState = item.PaymentState,
                        CreateDateTime = item.CreateDateTime,
                        IsFreight = item.IsFreight,
                        FreightHandleState = item.FreightHandleState,
                        ServeValidStartDate = item.ServeValidStartDate,
                        ServeValidLastDate = item.ServeValidLastDate,
                        Money = item.Money
                    };

                    if (hasEntry)
                        notPaidEntryList.Add(entity);
                    else
                        notPaidNotEntryList.Add(entity);
                }


                //作废证明集合
                var invalidatedGpsRenewalProveList = allInvalidatedGpsRenewalProveList.Where(x => x.BelongingBusinessId == business.Id && x.IsInvalidated).ToList();

                GpsRenewalProveDto recordEntryFoundationDto = new();
                recordEntryFoundationDto.BelongingBusinessId = business.Id;
                recordEntryFoundationDto.BelongingBusinessName = business.RealName;
                recordEntryFoundationDto.NotPaymentMoney = notPaidNotEntryList.Sum(x => x.Money);
                recordEntryFoundationDto.NotPaymentSum = notPaidNotEntryList.Count();
                recordEntryFoundationDto.EntryNotPaymentSum = notPaidEntryList.Count();
                recordEntryFoundationDto.InvalidatedProveCount = invalidatedGpsRenewalProveList.Count();

                queryList.Add(recordEntryFoundationDto);

            }

            return queryList;
        }

        public async Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedProveListAsync(string belongingBusinessId, int pageIndex, int pageSize)
        {
            PagedResult<GpsRenewalProveDto> appGpsRenewalProveSelect = null;

            var queryGpsRenewalProve = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId && x.IsInvalidated);

            queryGpsRenewalProve = queryGpsRenewalProve.OrderByDescending(x => x.CreateDateTime);

            appGpsRenewalProveSelect = await queryGpsRenewalProve.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                BasicInformationId = x.BasicInformationId,
                ProveNumber = x.ProveNumber,
                Money = x.Money,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                CreateDateTime = x.CreateDateTime,
                ServeValidStartDateStr = Convert.ToDateTime(x.ServeValidStartDate).ToString("yyyy-MM-dd"),
                ServeValidLastDateStr = Convert.ToDateTime(x.ServeValidLastDate).ToString("yyyy-MM-dd"),
                InvalidatedRemarks = x.InvalidatedRemarks,

            }).PagingAsync(pageIndex, pageSize);

            var basicInformationIdArray = appGpsRenewalProveSelect.rows.Select(x => x.BasicInformationId).ToArray();
            var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).ToListAsync();
            foreach (var item in appGpsRenewalProveSelect.rows)
            {
                var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                item.CostomerUnit = basicInformation?.CostomerUnit;
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = appGpsRenewalProveSelect.rows,
                records = queryGpsRenewalProve.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<StatusDto> ExportInvalidatedProveListAsync(string belongingBusinessId)
        {
            var queryGpsRenewalProve = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId && x.IsInvalidated);

            queryGpsRenewalProve = queryGpsRenewalProve.OrderByDescending(x => x.CreateDateTime);

            var appGpsRenewalProveSelect = await queryGpsRenewalProve.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                BasicInformationId = x.BasicInformationId,
                ProveNumber = x.ProveNumber,
                Money = x.Money,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                CreateDateTime = x.CreateDateTime,
                ServeValidStartDateStr = Convert.ToDateTime(x.ServeValidStartDate).ToString("yyyy-MM-dd"),
                ServeValidLastDateStr = Convert.ToDateTime(x.ServeValidLastDate).ToString("yyyy-MM-dd"),
                InvalidatedRemarks = x.InvalidatedRemarks,
            }).ToListAsync();

            StatusDto dto = new();
            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("证明编号", typeof(string));
            dt.Columns.Add("金额", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("服务开始时间", typeof(string));
            dt.Columns.Add("服务结束时间", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("开具时间", typeof(string));
            dt.Columns.Add("作废理由", typeof(string));

            if (appGpsRenewalProveSelect.Count > 0)
            {
                var basicInformationIdArray = appGpsRenewalProveSelect.Select(x => x.BasicInformationId).ToArray();
                var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).ToListAsync();

                foreach (var ve in appGpsRenewalProveSelect)
                {
                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == ve.BasicInformationId);

                    //添加Excel值
                    DataRow row = dt.NewRow();
                    row["证明编号"] = ve.ProveNumber;
                    row["金额"] = ve.Money;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["服务开始时间"] = ve.ServeValidStartDateStr;
                    row["服务结束时间"] = ve.ServeValidLastDateStr;
                    row["客户名称"] = basicInformation?.CostomerUnit;
                    row["开具时间"] = ve.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    row["作废理由"] = ve.InvalidatedRemarks;
                    
                    dt.Rows.Add(row);
                }
                var fileName = "NotPaymentProveList";

                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                var sheetName = fileName;

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                dto.Success = flag;
                dto.Url = getpath;
                dto.Message = flag ? "导出成功" : "导出失败";

                return dto;
            }
            else
            {
                dto.Success = false;
                dto.Message = "导出失败";
                return dto;
            }

        }

        public async Task<PagedResult<GpsRenewalProveDto>> GetNotPaymentProveListAsync(string belongingBusinessId, int pageIndex, int pageSize)
        {
            var selectList =await GetNotPaymentProveList(belongingBusinessId, false);

            var records = selectList.Count;

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var queryList = selectList.OrderByDescending(x => x.CreateDateTime)
                                   .ThenByDescending(x => x.ProveNumber)
                                   .Skip(skip).Take(pageSize)
                                   .ToList();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<PagedResult<GpsRenewalProveDto>> GetEntryNotPaymentProveListAsync(string belongingBusinessId, int pageIndex, int pageSize)
        {
            var selectList = await GetNotPaymentProveList(belongingBusinessId, true);

            var records = selectList.Count;

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var queryList = selectList.OrderByDescending(x => x.CreateDateTime)
                                   .ThenByDescending(x => x.ProveNumber)
                                   .Skip(skip).Take(pageSize)
                                   .ToList();

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = queryList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<StatusDto> ExportNotPaymentProveListAsync(string belongingBusinessId)
        {
            var appGpsRenewalProveSelect = await GetNotPaymentProveList(belongingBusinessId, false);

            StatusDto dto = new();
            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("证明编号", typeof(string));
            dt.Columns.Add("金额", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("服务开始时间", typeof(string));
            dt.Columns.Add("服务结束时间", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("开具时间", typeof(string));

            if (appGpsRenewalProveSelect.Count > 0)
            {
                var basicInformationIdArray = appGpsRenewalProveSelect.Select(x => x.BasicInformationId).ToArray();
                var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).ToListAsync();

                foreach (var ve in appGpsRenewalProveSelect)
                {
                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == ve.BasicInformationId);

                    //添加Excel值
                    DataRow row = dt.NewRow();
                    row["证明编号"] = ve.ProveNumber;
                    row["金额"] = ve.Money;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["服务开始时间"] = ve.ServeValidStartDateStr;
                    row["服务结束时间"] = ve.ServeValidLastDateStr;
                    row["客户名称"] = basicInformation?.CostomerUnit;
                    row["开具时间"] = ve.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                    dt.Rows.Add(row);
                }
                var fileName = "NotPaymentProveList";

                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                var sheetName = fileName;

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                dto.Success = flag;
                dto.Url = getpath;
                dto.Message = flag ? "导出成功" : "导出失败";

                return dto;
            }
            else
            {
                dto.Success = false;
                dto.Message = "导出失败";
                return dto;
            }
        }

        public async Task<StatusDto> ExportEntryNotPaymentProveListAsync(string belongingBusinessId)
        {
            var appGpsRenewalProveSelect = await GetNotPaymentProveList(belongingBusinessId, true);

            StatusDto dto = new();
            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("证明编号", typeof(string));
            dt.Columns.Add("金额", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("服务开始时间", typeof(string));
            dt.Columns.Add("服务结束时间", typeof(string));
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("开具时间", typeof(string));

            if (appGpsRenewalProveSelect.Count > 0)
            {
                var basicInformationIdArray = appGpsRenewalProveSelect.Select(x => x.BasicInformationId).ToArray();
                var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).ToListAsync();

                foreach (var ve in appGpsRenewalProveSelect)
                {
                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == ve.BasicInformationId);

                    //添加Excel值
                    DataRow row = dt.NewRow();
                    row["证明编号"] = ve.ProveNumber;
                    row["金额"] = ve.Money;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["服务开始时间"] = ve.ServeValidStartDateStr;
                    row["服务结束时间"] = ve.ServeValidLastDateStr;
                    row["客户名称"] = basicInformation?.CostomerUnit;
                    row["开具时间"] = ve.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                    dt.Rows.Add(row);
                }
                var fileName = "EntryNotPaymentProveList";

                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                var sheetName = fileName;

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                dto.Success = flag;
                dto.Url = getpath;
                dto.Message = flag ? "导出成功" : "导出失败";

                return dto;
            }
            else
            {
                dto.Success = false;
                dto.Message = "导出失败";
                return dto;
            }
        }


        public async Task<List<GpsRenewalProveDto>> GetNotPaymentProveList(string belongingBusinessId, bool isEntry)
        {
            var queryGpsRenewalProve = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId && x.PaymentState == "未回款" && !x.IsInvalidated);

            var appGpsRenewalProveSelect = await queryGpsRenewalProve.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                BasicInformationId = x.BasicInformationId,
                ProveNumber = x.ProveNumber,
                Money = x.Money,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                CreateDateTime = x.CreateDateTime,
                ServeValidStartDate = x.ServeValidStartDate,
                ServeValidLastDate = x.ServeValidLastDate,
                ServeValidStartDateStr = Convert.ToDateTime(x.ServeValidStartDate).ToString("yyyy-MM-dd"),
                ServeValidLastDateStr = Convert.ToDateTime(x.ServeValidLastDate).ToString("yyyy-MM-dd")
            }).OrderByDescending(x => x.CreateDateTime).ToListAsync();

            var basicInformationIdArray = appGpsRenewalProveSelect.Select(x => x.BasicInformationId).ToArray();
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage
            .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicinformationId) && (x.EntryAuditState == "已入账,未审核" || x.EntryAuditState == "已审核"))
             .Select(x => new {
                 x.Id,
                 x.BasicinformationId,
                 x.FeeType,
                 x.ServiceBeginTime,
                 x.ServiceEndTime,
                 x.ServiceFee,
                 x.InstallFee
             })
            .ToListAsync();

            var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).Select(x => new { x.Id, x.CostomerUnit }).ToListAsync();

            List<GpsRenewalProveDto> selectList = new();

            foreach (var item in appGpsRenewalProveSelect)
            {
                //查找该辆车是否已经有入过帐了
                //条件为服务有效期开始，结束时间跟金额都必须相等，跟销账一致（服务费）
                //条件为结束时间跟金额都必须相等，跟销账一致（安装费）
                var querySeviceFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "服务费" && x.ServiceBeginTime == item.ServeValidStartDate && x.ServiceEndTime == item.ServeValidLastDate && x.ServiceFee == item.Money);
                var queryInstallFee = queryIndustryCustomerMessageList.FirstOrDefault(x => x.BasicinformationId == item.BasicInformationId && x.FeeType == "安装费" && x.ServiceEndTime == item.ServeValidLastDate && x.InstallFee == item.Money);
                var hasEntry = (querySeviceFee != null || queryInstallFee != null);
                item.EntryState = hasEntry ? "已入账" : "未入账";
                if (hasEntry == isEntry)
                {
                    selectList.Add(item);

                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                    item.CostomerUnit = basicInformation?.CostomerUnit;
                }
            }

            return selectList;
        }
    }
}
