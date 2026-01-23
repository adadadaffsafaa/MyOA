using JC.Core.Data;
using JC.Core.Data.Entity.DailySummary;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.DailySummary;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;
using Microsoft.Extensions.Options;
using JC.Core.Data.Entity.Sys;
using JC.Core.Interfaces.Api.DingTalk;

namespace JC.Core.Services.AppServices.DailySummary
{
    /// <summary>
    /// 每日汇总服务实现
    /// </summary>
    public class DailySummaryService : IDailySummaryService
    {
        private const string AdminName1 = "王慧英";
        private const string AdminId1 = "fe73d26053bf45f79806f70570ab3b83";
        private const string AdminDUserId1 = "manager7590";

        private const string AdminName2 = "董翠环";
        private const string AdminId2 = "eed5db992f984ec4bada1f5a850af914";
        private const string AdminDUserId2 = "024165024433613682";

        private readonly MySQLContext _context;
        private readonly IDingTalkService _dingTalkService;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly DingTalkSetting _dingTalkSetting;
        private static ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public DailySummaryService(
            MySQLContext context,
            IDingTalkService dingTalkService,
            INotificationConfigService notificationConfigService,
            IOptions<DingTalkSetting> dingTalkSetting)
        {
            _context = context;
            _dingTalkService = dingTalkService;
            _notificationConfigService = notificationConfigService;
            _dingTalkSetting = dingTalkSetting.Value;
        }

        /// <summary>
        /// 添加安装完成记录到汇总
        /// </summary>
        public async Task AddInstallRecordAsync(string bussinessName, string bussinessId, string bussinessDUserId,
            string carNum, string equipmentID, string costomerunit, string xMPerson, string deviceAndAccessories, DateTime completeTime)
        {
            if (string.IsNullOrEmpty(bussinessName) || string.IsNullOrEmpty(bussinessId))
                return;

            var summaryDate = completeTime.Date;
            var summary = await _context.DailySummary
                .FirstOrDefaultAsync(x => !x.IsDeleted 
                    && x.BussinessId == bussinessId 
                    && x.SummaryDate == summaryDate);

            if (summary == null)
            {
                summary = new DailySummaryEntity
                {
                    Id = Guid.NewGuid().ToString(),
                    BussinessName = bussinessName,
                    BussinessId = bussinessId,
                    BussinessDUserId = bussinessDUserId,
                    SummaryDate = summaryDate,
                    InstallCars = "[]",
                    MaintainCars = "[]",
                    IsSent = false,
                    CreateDateTime = DateTime.Now,
                    IsDeleted = false
                };
                await _context.DailySummary.AddAsync(summary);
            }

            // 解析现有的安装车辆列表
            var installCars = new List<InstallCarInfo>();
            if (!string.IsNullOrEmpty(summary.InstallCars))
            {
                try
                {
                    installCars = JsonConvert.DeserializeObject<List<InstallCarInfo>>(summary.InstallCars) ?? new List<InstallCarInfo>();
                }
                catch
                {
                    installCars = new List<InstallCarInfo>();
                }
            }

            // 添加新记录
            installCars.Add(new InstallCarInfo
            {
                CarNum = carNum,
                EquipmentID = equipmentID,
                Costomerunit = costomerunit,
                XMPerson = xMPerson,
                DeviceAndAccessories = deviceAndAccessories,
                CompleteTime = completeTime
            });

            summary.InstallCars = JsonConvert.SerializeObject(installCars);
            summary.UpdateTime = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 添加维护完成记录到汇总
        /// </summary>
        public async Task AddMaintainRecordAsync(string bussinessName, string bussinessId, string bussinessDUserId,
            string carNum, string costomerName, string abnormalType, DateTime completeTime)
        {
            if (string.IsNullOrEmpty(bussinessName) || string.IsNullOrEmpty(bussinessId))
                return;

            var summaryDate = completeTime.Date;
            var summary = await _context.DailySummary
                .FirstOrDefaultAsync(x => !x.IsDeleted 
                    && x.BussinessId == bussinessId 
                    && x.SummaryDate == summaryDate);

            if (summary == null)
            {
                summary = new DailySummaryEntity
                {
                    Id = Guid.NewGuid().ToString(),
                    BussinessName = bussinessName,
                    BussinessId = bussinessId,
                    BussinessDUserId = bussinessDUserId,
                    SummaryDate = summaryDate,
                    InstallCars = "[]",
                    MaintainCars = "[]",
                    IsSent = false,
                    CreateDateTime = DateTime.Now,
                    IsDeleted = false
                };
                await _context.DailySummary.AddAsync(summary);
            }

            // 解析现有的维护车辆列表
            var maintainCars = new List<MaintainCarInfo>();
            if (!string.IsNullOrEmpty(summary.MaintainCars))
            {
                try
                {
                    maintainCars = JsonConvert.DeserializeObject<List<MaintainCarInfo>>(summary.MaintainCars) ?? new List<MaintainCarInfo>();
                }
                catch
                {
                    maintainCars = new List<MaintainCarInfo>();
                }
            }

            // 添加新记录
            maintainCars.Add(new MaintainCarInfo
            {
                CarNum = carNum,
                CostomerName = costomerName,
                AbnormalType = abnormalType,
                CompleteTime = completeTime
            });

            summary.MaintainCars = JsonConvert.SerializeObject(maintainCars);
            summary.UpdateTime = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 发送指定日期的汇总消息
        /// </summary>
        public async Task SendDailySummaryAsync(DateTime summaryDate)
        {
            var summaries = await _context.DailySummary
                .Where(x => !x.IsDeleted 
                    && !x.IsSent 
                    && x.SummaryDate == summaryDate.Date)
                .ToListAsync();

            foreach (var summary in summaries)
            {
                try
                {
                    var installCars = new List<InstallCarInfo>();
                    var maintainCars = new List<MaintainCarInfo>();

                    if (!string.IsNullOrEmpty(summary.InstallCars))
                    {
                        try
                        {
                            installCars = JsonConvert.DeserializeObject<List<InstallCarInfo>>(summary.InstallCars) ?? new List<InstallCarInfo>();
                        }
                        catch { }
                    }

                    if (!string.IsNullOrEmpty(summary.MaintainCars))
                    {
                        try
                        {
                            maintainCars = JsonConvert.DeserializeObject<List<MaintainCarInfo>>(summary.MaintainCars) ?? new List<MaintainCarInfo>();
                        }
                        catch { }
                    }

                    // 如果没有数据，跳过
                    if (installCars.Count == 0 && maintainCars.Count == 0)
                    {
                        summary.IsSent = true;
                        summary.SendTime = DateTime.Now;
                        await _context.SaveChangesAsync();
                        continue;
                    }

                    // 构建消息内容
                    var content = BuildSummaryContent(installCars, maintainCars, summaryDate);
                    var dinkContent = $"**每日工作汇总 - {summaryDate:yyyy-MM-dd}**\n" + content;

                    // 发送钉钉消息
                    if (!string.IsNullOrEmpty(summary.BussinessDUserId))
                    {
                        var token = _dingTalkService.GetDingTalkAccessToken();
                        string agentId = _dingTalkSetting.AgentId;
                        await _dingTalkService.SendWorkNoticeAsync(
                            token, 
                            agentId, 
                            summary.BussinessName, 
                            summary.BussinessId, 
                            summary.BussinessDUserId, 
                            summary.Id, 
                            0,
                            dinkContent, 
                            $"每日工作汇总 - {summaryDate:yyyy-MM-dd}", 
                            true);
                    }

                    // 发送系统通知
                    string notificationType = "DailySummary";
                    var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);
                    if (config != null && config.IsEnabled && config.Users != null && config.Users.Any())
                    {
                        var message = (config.MessageTemplate ?? string.Empty)
                            .Replace("{SummaryDate}", summaryDate.ToString("yyyy-MM-dd"))
                            .Replace("{InstallCount}", installCars.Count.ToString())
                            .Replace("{MaintainCount}", maintainCars.Count.ToString())
                            + "\n\n" + content;

                        config.Title = (config.Title ?? string.Empty)
                            .Replace("{SummaryDate}", summaryDate.ToString("yyyy-MM-dd"));

                        await _notificationConfigService.SendNotificationToUserAsync(config, message, summary.BussinessName, summary.BussinessId);

                        // 同步发送系统通知给管理员（王慧英、董翠环）
                        var adminMessage = $"所属业务员：{summary.BussinessName ?? ""}\n\n" + message;
                        config.Title = summary.BussinessName ?? "" + (config.Title ?? string.Empty)
                            .Replace("{SummaryDate}", summaryDate.ToString("yyyy-MM-dd")); 
                        await _notificationConfigService.SendNotificationToUserAsync(config, adminMessage, AdminName1, AdminId1);
                        await _notificationConfigService.SendNotificationToUserAsync(config, adminMessage, AdminName2, AdminId2);
                    }

                    // 发送给管理员（王慧英、董翠环）
                    var adminContent = BuildAdminSummaryContent(summary.BussinessName, installCars, maintainCars, summaryDate);
                    if (!string.IsNullOrEmpty(summary.BussinessDUserId))
                    {
                        var token = _dingTalkService.GetDingTalkAccessToken();
                        string agentId = _dingTalkSetting.AgentId;
                        await _dingTalkService.SendWorkNoticeAsync(token, agentId, AdminName1, AdminId1, AdminDUserId1, summary.Id, 0, adminContent, $"每日工作汇总 - {summaryDate:yyyy-MM-dd}", true);
                        await _dingTalkService.SendWorkNoticeAsync(token, agentId, AdminName2, AdminId2, AdminDUserId2, summary.Id, 0, adminContent, $"每日工作汇总 - {summaryDate:yyyy-MM-dd}", true);
                    }

                    summary.IsSent = true;
                    summary.SendTime = DateTime.Now;
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    log.Error($"发送每日汇总消息失败，汇总ID: {summary.Id}", ex);
                }
            }
        }

        /// <summary>
        /// 发送昨天的汇总消息
        /// </summary>
        public async Task SendYesterdaySummaryAsync()
        {
            var yesterday = DateTime.Now.AddDays(-1).Date;
            await SendDailySummaryAsync(yesterday);
        }

        /// <summary>
        /// 构建汇总消息内容
        /// </summary>
        private string BuildSummaryContent(List<InstallCarInfo> installCars, List<MaintainCarInfo> maintainCars, DateTime summaryDate)
        {
            var sb = new StringBuilder();
            if (installCars.Count > 0)
            {
                sb.AppendLine($"**安装车辆（{installCars.Count}辆）：**\n");
                AppendInstallGroups(sb, installCars);
            }

            if (maintainCars.Count > 0)
            {
                sb.AppendLine($"**维护车辆（{maintainCars.Count}辆）：**\n");
                AppendMaintainGroups(sb, maintainCars);
            }

            if (installCars.Count == 0 && maintainCars.Count == 0)
            {
                sb.AppendLine("无安装和维护记录。");
            }

            return sb.ToString();
        }

        /// <summary>
        /// 构建管理员汇总消息内容
        /// </summary>
        private string BuildAdminSummaryContent(string bussinessName, List<InstallCarInfo> installCars, List<MaintainCarInfo> maintainCars, DateTime summaryDate)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"**每日工作汇总 - {summaryDate:yyyy-MM-dd}**\n");
            sb.AppendLine($"**所属业务员：{bussinessName}**\n");

            if (installCars.Count > 0)
            {
                sb.AppendLine($"**安装车辆（{installCars.Count}辆）：**\n");
                AppendInstallGroups(sb, installCars);
            }

            if (maintainCars.Count > 0)
            {
                sb.AppendLine($"**维护车辆（{maintainCars.Count}辆）：**\n");
                AppendMaintainGroups(sb, maintainCars);
            }

            if (installCars.Count == 0 && maintainCars.Count == 0)
            {
                sb.AppendLine("无安装和维护记录。");
            }

            return sb.ToString();
        }

        private static void AppendInstallGroups(StringBuilder sb, List<InstallCarInfo> installCars)
        {
            var groups = installCars
                .GroupBy(x => string.IsNullOrWhiteSpace(x.Costomerunit) ? "（未填写客户）" : x.Costomerunit.Trim())
                .OrderBy(g => g.Key);

            foreach (var g in groups)
            {
                sb.AppendLine($"客户单位：{g.Key}");

                foreach (var car in g.OrderBy(x => x.CarNum))
                {
                    var parts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(car.CarNum)) parts.Add($"车牌号：{car.CarNum}");
                    if (!string.IsNullOrWhiteSpace(car.EquipmentID)) parts.Add($"车载号：{car.EquipmentID}");
                    if (!string.IsNullOrWhiteSpace(car.XMPerson)) parts.Add($"技服：{car.XMPerson}");
                    parts.Add($"完成：{car.CompleteTime:MM-dd HH:mm}");
                    sb.AppendLine($"- {string.Join("，", parts)}");

                    var deviceAndAccessories = NormalizeToOneLine(car.DeviceAndAccessories);
                    if (!string.IsNullOrWhiteSpace(deviceAndAccessories))
                    {
                        sb.AppendLine($"  设备/配件：{deviceAndAccessories}");
                    }
                }

                sb.AppendLine();
            }
        }

        private static void AppendMaintainGroups(StringBuilder sb, List<MaintainCarInfo> maintainCars)
        {
            var groups = maintainCars
                .GroupBy(x => string.IsNullOrWhiteSpace(x.CostomerName) ? "（未填写客户）" : x.CostomerName.Trim())
                .OrderBy(g => g.Key);

            foreach (var g in groups)
            {
                sb.AppendLine($"客户名称：{g.Key}");

                foreach (var car in g.OrderBy(x => x.CarNum))
                {
                    var parts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(car.CarNum)) parts.Add($"车牌号：{car.CarNum}");
                    if (!string.IsNullOrWhiteSpace(car.AbnormalType)) parts.Add($"异常：{car.AbnormalType}");
                    parts.Add($"完成：{car.CompleteTime:MM-dd HH:mm}");
                    sb.AppendLine($"- {string.Join("，", parts)}");
                }

                sb.AppendLine();
            }
        }

        private static string NormalizeToOneLine(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            // 压缩换行/空白，避免在汇总里占用过多行
            var normalized = text
                .Replace("\r\n", "；")
                .Replace("\n", "；")
                .Replace("\r", "；")
                .Replace("\t", " ")
                .Trim();

            while (normalized.Contains("  "))
            {
                normalized = normalized.Replace("  ", " ");
            }

            return normalized.Trim('；', ' ');
        }

        /// <summary>
        /// 安装车辆信息
        /// </summary>
        private class InstallCarInfo
        {
            public string CarNum { get; set; }
            public string EquipmentID { get; set; }
            public string Costomerunit { get; set; }
            public string XMPerson { get; set; }
            public string DeviceAndAccessories { get; set; }
            public DateTime CompleteTime { get; set; }
        }

        /// <summary>
        /// 维护车辆信息
        /// </summary>
        private class MaintainCarInfo
        {
            public string CarNum { get; set; }
            public string CostomerName { get; set; }
            public string AbnormalType { get; set; }
            public DateTime CompleteTime { get; set; }
        }
    }
}

