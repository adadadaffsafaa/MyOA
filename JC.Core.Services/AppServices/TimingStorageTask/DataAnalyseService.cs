using JC.Core.Data;
using JC.Core.Data.Entity.TimingStorageTask.DataAnalyse;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.TimingStorageTask;
using JC.Core.Models;
using JC.Core.Models.CKSIMInfo;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.TimingStorageTask.DataAnalyse
{
    /// <summary>
    /// 数据分析逻辑层
    /// </summary>
    public class DataAnalyseService : IDataAnalyseService
    {
        private readonly MySQLContext _context;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public DataAnalyseService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 定时存储客户管理数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> TimingStorageCustomerDataAnalyseAsync()
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var queryCustomerDataAnalyseList =await _context.CustomerDataAnalyse.ToListAsync();
                    _context.CustomerDataAnalyse.RemoveRange(queryCustomerDataAnalyseList);

                    List<CustomerDataAnalyseEntity> list = new();//存放新的统计数据

                    var currentYear = DateTime.Now.Year;//获取当前年份
                    var theFirstTwoYear = currentYear - 2;//获取前两年的年份

                    var theFirstTwoCurMonthFirstDay = GetCurMonthFirstDay(theFirstTwoYear, 1); //获取到两年前第一天的日期
                    var currentCurMonthLastDay = GetCurMonthLastDay(currentYear, 12); //获取到今年最后一天的日期

                    //获取用户变更记录表数用作主循环
                    var queyUserChangeContentList = _context.UserChangeContent.Where(x => !x.IsDeleted).ToList();

                    //获取需要统计的用户id，这样查询客户时只需要查询这些用户的即可
                    var queryUserIdArray = queyUserChangeContentList.Select(x => x.UserId).Distinct().ToArray();

                    //获取客户数据集合
                    var queryCustomerArchivesList = _context.CustomerArchives
                        .Where(x => !x.IsDeleted && (x.CreateDateTime >= theFirstTwoCurMonthFirstDay || x.FirstSigningTime >= theFirstTwoCurMonthFirstDay)).ToList();
                    //获取转移客户数据集合
                    var queryCustomerArchivesChangeContentList = _context.CustomerArchivesChangeContent
                        .Where(x => (x.IndustryTransferIntentionTime != null && x.IndustryTransferIntentionTime >= theFirstTwoCurMonthFirstDay) || (x.IntentionTransferIndustryTime != null && x.IntentionTransferIndustryTime >= theFirstTwoCurMonthFirstDay)).ToList();

                    foreach (var item in queyUserChangeContentList)
                    {
                        //内循环最小时间，用户变更开始时间大于两年前第一天时就取用户变更开始时间
                        var firstDay = item.StartTime > theFirstTwoCurMonthFirstDay ? item.StartTime : theFirstTwoCurMonthFirstDay;

                        //内循环最大时间，用户变更结束时间不为空并且小于今年最后一天，就取用户变更结束时间
                        var lastDay = item.EndTime != null && item.EndTime < currentCurMonthLastDay ? item.EndTime.Value : currentCurMonthLastDay;

                        //内循环开始时间应该是最小时间的当月第一天，这样子我们在循环叠加时就会是完整的一月，例如：最小时间是3-15，不采取一号的话，循环叠加就是变成，3-15到4-15，4-15到5-15。
                        var cycleStartTime = GetCurMonthFirstDay(firstDay.Year, firstDay.Month);

                        //用于判断是不是第一次进入循环，
                        var num = 0;

                        //行业，意向客户数据集合（去除渠道跟代办）,已合作客户用第一签约时间比较，意向采用创建时间，因为意向没有签约时间
                        //行业跟渠道代办客户业务员统计，按第一签约人分配统计，第一签约人为公司，说明该第一签约人已离职，应分配给创建人
                        var industryCustomerList = queryCustomerArchivesList
                            .Where(x => (x.FirstSigner == item.UserName || (x.FirstSigner == "公司" && x.Creator == item.UserName)) && !x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户" && x.FirstSigningTime >= firstDay && x.FirstSigningTime <= lastDay).ToList();
                        var intentionCustomerList = queryCustomerArchivesList
                            .Where(x => x.Creator == item.UserName && x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户" && x.CreateDateTime >= firstDay && x.CreateDateTime <= lastDay).ToList();

                        //渠道跟代办客户数据集合
                        var channelCustomerList = queryCustomerArchivesList
                            .Where(x => (x.FirstSigner == item.UserName || (x.FirstSigner == "公司" && x.Creator == item.UserName)) && x.CustomerType == "渠道客户" && x.FirstSigningTime >= firstDay && x.FirstSigningTime <= lastDay).ToList();
                        var agentCustomerList = queryCustomerArchivesList
                            .Where(x => (x.FirstSigner == item.UserName || (x.FirstSigner == "公司" && x.Creator == item.UserName)) && x.CustomerType == "代办客户" && x.FirstSigningTime >= firstDay && x.FirstSigningTime <= lastDay).ToList();

                        //转移客户数集合
                        var customerArchivesChangeContentList = queryCustomerArchivesChangeContentList.Where(x => x.BelongingBusinessId == item.UserId).ToList();

                        for (var time = cycleStartTime; time < lastDay; time = time.AddMonths(1))
                        {
                            //第一次循环，时间段开始时间应该为内循环最小时间，例：A在9.15入职获取更换部门，那么9.15号之前的数据是没有意义的，所以我们要从9.15开始统计
                            var startTime = num == 0 ? firstDay : time;

                            //最后一次循环，时间段结束时间应该为内循环最大时间，例：A在9.15离职获取更换部门，那么9.15号之后的数据是没有意义的，所以我们要统计9.15之前的数据
                            var endTime = time.AddMonths(1) > lastDay ? lastDay : GetCurMonthLastDay(time.Year, time.Month);
                            //结束时间需要拼接最后时分秒
                            //因为结束时间格式为2023-12-31 00:00:00，数据库的数据有的为2023-12-31 12:13:30
                            endTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59);

                            CustomerDataAnalyseEntity entity = new();
                            entity.Id = Guid.NewGuid().ToString("N");
                            entity.CreateDateTime = DateTime.Now;
                            entity.UserId = item.UserId;
                            entity.UserName = item.UserName;
                            entity.GroupId = item.GroupId;
                            entity.GroupName = item.GroupName;
                            entity.DepartmentId = item.DepartmentId;
                            entity.DepartmentName = item.DepartmentName;
                            entity.StartTime = startTime;
                            entity.EndTime = endTime;
                            entity.IndustryCustomerSum = industryCustomerList.Where(x => x.FirstSigningTime >= startTime && x.FirstSigningTime <= endTime).ToList().Count;
                            entity.IntentionCustomerSum = intentionCustomerList.Where(x => x.CreateDateTime >= startTime && x.CreateDateTime <= endTime).ToList().Count;
                            entity.AgentCustomerSum = channelCustomerList.Where(x => x.FirstSigningTime >= startTime && x.FirstSigningTime <= endTime).ToList().Count;
                            entity.ChannelCustomerSum = agentCustomerList.Where(x => x.FirstSigningTime >= startTime && x.FirstSigningTime <= endTime).ToList().Count;
                            entity.ShiftIntentionCustomerSum = customerArchivesChangeContentList.Where(x => x.IndustryTransferIntentionTime >= startTime && x.IndustryTransferIntentionTime <= endTime).ToList().Count;
                            entity.ShiftIndustryCustomerSum = customerArchivesChangeContentList.Where(x => x.IntentionTransferIndustryTime >= startTime && x.IntentionTransferIndustryTime <= endTime).ToList().Count;
                            list.Add(entity);

                            num++;
                        }
                    }

                    if (list.Count > 0)
                        await _context.CustomerDataAnalyse.AddRangeAsync(list);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    log.Error("定时存储客户管理数据异常：" + ex.Message);
                }

            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 定时存储欠款数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> TimingStorageDefaultersDataAnalyseAsync()
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var queryDefaultersDataAnalyseList =await _context.DefaultersDataAnalyse.ToListAsync();
                    _context.DefaultersDataAnalyse.RemoveRange(queryDefaultersDataAnalyseList);

                    List<DefaultersDataAnalyseEntity> list = new();//存放新的统计数据

                    var currentYear = DateTime.Now.Year;//获取当前年份
                    var theFirstTwoYear = currentYear - 2;//获取前2年的年份
                    var theFirstThreeYear = currentYear - 3;//获取前3年的年份

                    var theFirstTwoCurMonthFirstDay = GetCurMonthFirstDay(theFirstTwoYear, 1); //获取到两年前第一天的日期
                    var currentCurMonthLastDay = GetCurMonthLastDay(currentYear, 12); //获取到今年最后一天的日期

                    //获取用户表用作主循环(欠款不跟用户变更挂钩，只查询当前小组，部门底下人员的欠款)
                    var queryUsersList = _context.Users.Where(x => !x.IsDeleted && x.UserState != "离职" && x.IsParticipateStats).ToList();

                    //获取需要统计用户id，这样查询客户时只需要查询这些用户的即可
                    var queryUserIdArray = queryUsersList.Select(x => x.Id).Distinct().ToArray();
                    var queryDepartmentIdArray = queryUsersList.Select(x => x.DepartmentId).Distinct().ToArray();

                    //用户部门
                    var queryDepartmentsList = _context.Departments.Where(x => !x.IsDeleted && queryDepartmentIdArray.Contains(x.Id)).ToList();

                    //用户小组
                    var queryUsersGroupRelationList = _context.UsersGroupRelation.Where(x => !x.IsDeleted && queryUserIdArray.Contains(x.UsersId)).ToList();
                    var groupArray = queryUsersGroupRelationList.Select(x => x.GroupId).ToArray();
                    var queryTGroupList = _context.TGroup.Where(x => !x.IsDeleted && groupArray.Contains(x.Id)).ToList();

                    //安装费欠款跟服务费欠款
                    var queryInstallAccountList = _context.InstallAccount
                        .Where(x => !x.IsDeleted && x.PaymentState != "已回款" && queryUserIdArray.Contains(x.BelongingBusinessId)).ToList();
                    var queryBasicInformationList = _context.BasicInformation
                        .Where(x => !x.IsDeleted && x.UseState != "退网" && x.NextTimePayDate <= currentCurMonthLastDay && queryUserIdArray.Contains(x.BelongingBusinessId))
                        .ToList();

                    foreach (var item in queryUsersList)
                    {
                        var groupId = "";
                        var groupName = "";
                        var departmentName = "";

                        //小组信息
                        var queryUsersGroupRelation = queryUsersGroupRelationList.FirstOrDefault(x => x.UsersId == item.Id);
                        if (queryUsersGroupRelation != null)
                        {
                            var queryTGroup = queryTGroupList.FirstOrDefault(x => x.Id == queryUsersGroupRelation.GroupId);
                            if (queryTGroup != null)
                            {
                                groupId = queryTGroup.Id;
                                groupName = queryTGroup.GroupName;
                            }
                        }

                        //部门信息
                        var queryDepartments = queryDepartmentsList.FirstOrDefault(x => x.Id == item.DepartmentId);
                        if (queryDepartments != null)
                        {
                            departmentName = queryDepartments.Name;
                        }

                        //内循环最小时间为两年前第一天
                        var firstDay = theFirstTwoCurMonthFirstDay;
                        //内循环最大时间为今年最后一天
                        var lastDay = currentCurMonthLastDay;

                        // 存储历史欠款的数据(小于两年前第一天)
                        var historyInstallAccountList = queryInstallAccountList.Where(x => x.BelongingBusinessId == item.Id && x.InstallDate < firstDay).ToList();
                        var historyBasicInformationList = queryBasicInformationList.Where(x => x.BelongingBusinessId == item.Id && x.NextTimePayDate < firstDay).ToList();
                        if (historyBasicInformationList != null || historyInstallAccountList != null)
                        {
                            DefaultersDataAnalyseEntity entity = new();
                            entity.Id = Guid.NewGuid().ToString("N");
                            entity.CreateDateTime = DateTime.Now;
                            entity.UserId = item.Id;
                            entity.UserName = item.RealName;
                            entity.GroupId = groupId;
                            entity.GroupName = groupName;
                            entity.DepartmentId = item.DepartmentId;
                            entity.DepartmentName = departmentName;
                            entity.StartTime = GetCurMonthFirstDay(2000, 1); //历史欠款开始时间默认为2000年1月
                            entity.EndTime = GetCurMonthLastDay(theFirstThreeYear, 12); //历史欠款结束时间为三年前最后一天
                            entity.GpsInstallDefaulters = historyInstallAccountList
                                .Where(x => x.BelongingBusinessId == item.Id).ToList()
                                .Sum(x => x.NotReceivedAmount).Value;
                            entity.GpsServiceDefaulters = historyBasicInformationList
                                .Where(x => x.BelongingBusinessId == item.Id).ToList()
                                .Sum(x => x.ServiceFee).Value;
                            list.Add(entity);
                        }

                        //提前查找出内循环所需的数据，避免每次都去总数据查找
                        var installAccountList = queryInstallAccountList.Where(x => x.BelongingBusinessId == item.Id && x.InstallDate >= firstDay && x.InstallDate <= lastDay).ToList();
                        var basicInformationList = queryBasicInformationList.Where(x => x.BelongingBusinessId == item.Id && x.NextTimePayDate >= firstDay && x.NextTimePayDate <= lastDay).ToList();

                        for (var time = firstDay; time < lastDay; time = time.AddMonths(1))
                        {
                            var endTime = GetCurMonthLastDay(time.Year, time.Month);
                            //结束时间需要拼接最后时分秒
                            //因为结束时间格式为2023-12-31 00:00:00，数据库的数据有的为2023-12-31 12:13:30
                            endTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59);

                            DefaultersDataAnalyseEntity entity = new();
                            entity.Id = Guid.NewGuid().ToString("N");
                            entity.CreateDateTime = DateTime.Now;
                            entity.UserId = item.Id;
                            entity.UserName = item.RealName;
                            entity.GroupId = groupId;
                            entity.GroupName = groupName;
                            entity.DepartmentId = item.DepartmentId;
                            entity.DepartmentName = departmentName;
                            entity.StartTime = time;
                            entity.EndTime = endTime;
                            entity.GpsInstallDefaulters = installAccountList
                                .Where(x => x.BelongingBusinessId == item.Id && x.InstallDate >= time && x.InstallDate <= endTime).ToList()
                                .Sum(x => x.NotReceivedAmount).Value;
                            entity.GpsServiceDefaulters = basicInformationList
                                .Where(x => x.BelongingBusinessId == item.Id && x.NextTimePayDate >= time && x.NextTimePayDate <= endTime).ToList()
                                .Sum(x => x.ServiceFee).Value;
                            list.Add(entity);
                        }
                    }

                    if (list.Count > 0)
                        await _context.DefaultersDataAnalyse.AddRangeAsync(list);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    log.Error("定时存储欠款数据异常：" + ex.Message);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 定时存储回款数据
        /// </summary>
        /// 回款需要比其他的多查询一年的条件，主要是用于同比跟环比的计算
        /// <returns></returns>
        public async Task<bool> TimingStoragePaymentDataAnalyseAsync()
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var queryPaymentDataAnalyseList =await _context.PaymentDataAnalyse.ToListAsync();
                    _context.PaymentDataAnalyse.RemoveRange(queryPaymentDataAnalyseList);

                    List<PaymentDataAnalyseEntity> list = new();//存放新的统计数据

                    var currentYear = DateTime.Now.Year;//获取当前年份
                    var theFirstThreeYear = currentYear - 2;//获取前三年的年份

                    var theFirstTwoCurMonthFirstDay = GetCurMonthFirstDay(theFirstThreeYear, 1); //获取到三年前第一天的日期
                    var currentCurMonthLastDay = GetCurMonthLastDay(currentYear, 12); //获取到今年最后一天的日期

                    //获取用户变更记录表数用作主循环
                    var queyUserChangeContentList = _context.UserChangeContent.Where(x => !x.IsDeleted).ToList();

                    //获取需要统计用户id，这样查询客户时只需要查询这些用户的即可
                    var queryUserIdArray = queyUserChangeContentList.Select(x => x.UserId).Distinct().ToArray();

                    //一站式的回款数据集合
                    var queryOneStopAnnualAuditList = _context.OneStopAnnualAudit
                        .Where(x => !x.IsDeleted && x.RecordedState != "退回" && queryUserIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= theFirstTwoCurMonthFirstDay).ToList();
                    var queryOneStopAnnualDetectionList = _context.OneStopAnnualDetection
                        .Where(x => !x.IsDeleted && x.RecordedState != "退回" && queryUserIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= theFirstTwoCurMonthFirstDay).ToList();
                    var queryOneStopBusinessLicenseList = _context.OneStopBusinessLicense
                        .Where(x => !x.IsDeleted && x.RecordedState != "退回" && queryUserIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= theFirstTwoCurMonthFirstDay).ToList();
                    var queryOneStopQualificationList = _context.OneStopQualification
                        .Where(x => !x.IsDeleted && x.RecordedState != "退回" && queryUserIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= theFirstTwoCurMonthFirstDay).ToList();
                    var queryOneStopTransferList = _context.OneStopTransfer
                        .Where(x => !x.IsDeleted && x.RecordedState != "退回" && queryUserIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= theFirstTwoCurMonthFirstDay).ToList();

                    //保险的回款数据集合
                    var queryOneStopInSuranceList = (from s in _context.OneStopInSurance
                                                     join t in _context.OneStopinSurancePurchaseTypes
                                                     on s.Id equals t.OneStopinSuranceId
                                                     where !s.IsDeleted && !t.IsDeleted && s.PurchaseDate >= theFirstTwoCurMonthFirstDay && queryUserIdArray.Contains(s.BelongsPersonId) && s.RecordedState != "退回"
                                                     select new
                                                     {
                                                         s.BelongsPersonId,
                                                         s.PurchaseDate,
                                                         t.CommissionOneMoney
                                                     }).ToList();

                    //GPS回款费用（安装费+服务费），1.为未审核的数据，2.为已审核的数据
                    var queryIndustryCustomerMessageList = _context.IndustryCustomerMessage
                        .Where(x => !x.IsDeleted && x.EntryAuditState == "已入账,未审核" && queryUserIdArray.Contains(x.EntryBusinessId) && x.EntryTime >= theFirstTwoCurMonthFirstDay).ToList();
                    var queryRecordEntryFoundationList = _context.RecordEntryFoundation
                        .Where(it => queryUserIdArray.Contains(it.EntryBusinessId) && it.EntryDate >= theFirstTwoCurMonthFirstDay).ToList();

                    foreach (var item in queyUserChangeContentList)
                    {
                        //内循环最小时间，用户变更开始时间大于两年前第一天时就取用户变更开始时间
                        var firstDay = item.StartTime > theFirstTwoCurMonthFirstDay ? item.StartTime : theFirstTwoCurMonthFirstDay;

                        //内循环最大时间，用户变更结束时间不为空并且小于今年最后一天，就取用户变更结束时间
                        var lastDay = item.EndTime != null && item.EndTime < currentCurMonthLastDay ? item.EndTime.Value : currentCurMonthLastDay;

                        //内循环开始时间应该是最小时间的当月第一天，这样子我们在循环叠加时就会是完整的一月，例如：最小时间是3-15，不采取一号的话，循环叠加就是变成，3-15到4-15，4-15到5-15。
                        var cycleStartTime = GetCurMonthFirstDay(firstDay.Year, firstDay.Month);

                        //用于判断是不是第一次进入循环，
                        var num = 0;

                        //提前查找出内循环所需的数据，避免每次都去总数据查找
                        var oneStopAnnualAuditList = queryOneStopAnnualAuditList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var oneStopAnnualDetectionList = queryOneStopAnnualDetectionList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var oneStopBusinessLicenseList = queryOneStopBusinessLicenseList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var oneStopInSuranceList = queryOneStopInSuranceList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var oneStopQualificationList = queryOneStopQualificationList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var oneStopTransferList = queryOneStopTransferList
                            .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= firstDay && x.PurchaseDate <= lastDay).ToList();
                        var industryCustomerMessageList = queryIndustryCustomerMessageList
                            .Where(x => x.EntryBusinessId == item.UserId && x.EntryTime >= firstDay && x.EntryTime <= lastDay).ToList();
                        var recordEntryFoundationList = queryRecordEntryFoundationList
                            .Where(x => x.EntryBusinessId == item.UserId && x.EntryDate >= firstDay && x.EntryDate <= lastDay).ToList();

                        for (var time = cycleStartTime; time < lastDay; time = time.AddMonths(1))
                        {
                            //第一次循环，时间段开始时间应该为内循环最小时间，例：A在9.15入职获取更换部门，那么9.15号之前的数据是没有意义的，所以我们要从9.15开始统计
                            var startTime = num == 0 ? firstDay : time;

                            //最后一次循环，时间段结束时间应该为内循环最大时间，例：A在9.15离职获取更换部门，那么9.15号之后的数据是没有意义的，所以我们要统计9.15之前的数据
                            var endTime = time.AddMonths(1) > lastDay ? lastDay : GetCurMonthLastDay(time.Year, time.Month);
                            //结束时间需要拼接最后时分秒
                            //因为结束时间格式为2023-12-31 00:00:00，数据库的数据有的为2023-12-31 12:13:30
                            endTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59);

                            //一站式回款
                            var oneStopAnnualAuditPayment = oneStopAnnualAuditList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.AnnualAuditFees);
                            var oneStopAnnualDetectionPayment = oneStopAnnualDetectionList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.DetectionFees);
                            var oneStopBusinessLicensePament = oneStopBusinessLicenseList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.BusinessLicenseFees);
                            var oneStopTransferPayment = oneStopTransferList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.TransferFees);
                            var oneStopQualificationPayment = oneStopQualificationList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.Amount);

                            //未审核的安装费跟服务费
                            var installNotAuditPayment = industryCustomerMessageList
                                .Where(x => x.FeeType == "安装费" && x.EntryBusinessId == item.UserId && x.EntryTime >= startTime && x.EntryTime <= endTime).ToList()
                                .Sum(x => x.Money);
                            var serviceNotAuditPayment = industryCustomerMessageList
                                .Where(x => x.FeeType == "服务费" && x.EntryBusinessId == item.UserId && x.EntryTime >= startTime && x.EntryTime <= endTime).ToList()
                                .Sum(x => x.Money);

                            //已审核的安装费跟服务费
                            var installAlreadyAuditPayment = recordEntryFoundationList
                                .Where(x => x.CostType == "安装费" && x.EntryBusinessId == item.UserId && x.EntryDate >= startTime && x.EntryDate <= endTime).ToList()
                                .Sum(x => x.EntryAmount);
                            var serviceAlreadyAuditPayment = recordEntryFoundationList
                                .Where(x => x.CostType == "服务费" && x.EntryBusinessId == item.UserId && x.EntryDate >= startTime && x.EntryDate <= endTime).ToList()
                                .Sum(x => x.EntryAmount);

                            PaymentDataAnalyseEntity entity = new();
                            entity.Id = Guid.NewGuid().ToString("N");
                            entity.CreateDateTime = DateTime.Now;
                            entity.UserId = item.UserId;
                            entity.UserName = item.UserName;
                            entity.GroupId = item.GroupId;
                            entity.GroupName = item.GroupName;
                            entity.DepartmentId = item.DepartmentId;
                            entity.DepartmentName = item.DepartmentName;
                            entity.StartTime = startTime;
                            entity.EndTime = endTime;
                            entity.OneStopPayment = oneStopAnnualAuditPayment + oneStopAnnualDetectionPayment + oneStopBusinessLicensePament + oneStopTransferPayment + oneStopQualificationPayment;
                            entity.InSurancePayment = oneStopInSuranceList
                                .Where(x => x.BelongsPersonId == item.UserId && x.PurchaseDate >= startTime && x.PurchaseDate <= endTime).ToList()
                                .Sum(x => x.CommissionOneMoney);
                            entity.GpsInstallPayment = installNotAuditPayment + installAlreadyAuditPayment.Value;
                            entity.GpsServicePayment = serviceNotAuditPayment + serviceAlreadyAuditPayment.Value;
                            list.Add(entity);

                            num++;
                        }
                    }

                    if (list.Count > 0)
                        await _context.PaymentDataAnalyse.AddRangeAsync(list);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    log.Error("定时存储回款异常：" + ex.Message);
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 定时存储量化数据
        /// </summary>
        /// <returns></returns>
        public async Task<bool> TimingStorageQuantifyDataAnalyseAsync()
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var queryQuantifyDataAnalyseList = await _context.QuantifyDataAnalyse.ToListAsync();
                    _context.QuantifyDataAnalyse.RemoveRange(queryQuantifyDataAnalyseList);

                    List<QuantifyDataAnalyseEntity> list = new();//存放新的统计数据

                    var currentYear = DateTime.Now.Year;//获取当前年份
                    var theFirstTwoYear = currentYear - 2;//获取前两年的年份

                    var theFirstTwoCurMonthFirstDay = GetCurMonthFirstDay(theFirstTwoYear, 1); //获取到两年前第一天的日期
                    var currentCurMonthLastDay = GetCurMonthLastDay(currentYear, 12); //获取到今年最后一天的日期

                    //获取用户变更记录表数用作主循环
                    var queyUserChangeContentList = _context.UserChangeContent.Where(x => !x.IsDeleted).ToList();

                    //获取需要统计的用户名称跟用户id，这样查询安装跟退网车辆时只需要查询这些用户的即可
                    var queryUserNaneArray = queyUserChangeContentList.Select(x => x.UserName).Distinct().ToArray();
                    var queryUserIdArray = queyUserChangeContentList.Select(x => x.UserId).Distinct().ToArray();

                    //获取用户的安装车辆数据集合
                    //根据基础资料统计，只统计服务费大于零并且不是移装的车
                    var queryBasicInformationList = _context.BasicInformation.Where(x => !x.IsDeleted && queryUserNaneArray.Contains(x.Business) && x.InstallationMode != "移装" && x.ServiceFee > 0 && x.InstallDate >= theFirstTwoCurMonthFirstDay).ToList();

                    //获取用户的退网车辆数据集合
                    var queryExitWebTaskList = _context.ExitWebTask
                        .Where(x => !x.IsDeleted && queryUserIdArray.Contains(x.BelongingBusinessId) && x.CreateDateTime >= theFirstTwoCurMonthFirstDay).ToList();

                    foreach (var item in queyUserChangeContentList)
                    {
                        //内循环最小时间，用户变更开始时间大于两年前第一天时就取用户变更开始时间
                        var firstDay = item.StartTime > theFirstTwoCurMonthFirstDay ? item.StartTime : theFirstTwoCurMonthFirstDay;

                        //内循环最大时间，用户变更结束时间不为空并且小于今年最后一天，就取用户变更结束时间
                        var lastDay = item.EndTime != null && item.EndTime < currentCurMonthLastDay ? item.EndTime.Value : currentCurMonthLastDay;

                        //内循环开始时间应该是最小时间的当月第一天，这样子我们在循环叠加时就会是完整的一月，例如：最小时间是3-15，不采取一号的话，循环叠加就是变成，3-15到4-15，4-15到5-15。
                        var cycleStartTime = GetCurMonthFirstDay(firstDay.Year, firstDay.Month);

                        //用于判断是不是第一次进入循环，
                        var num = 0;

                        //提前查找出内循环所需的数据，避免每次都去总数据查找
                        var installCarList = queryBasicInformationList
                            .Where(x => x.Business == item.UserName && x.InstallDate >= firstDay && x.InstallDate <= lastDay).ToList();
                        var exitWebTaskList = queryExitWebTaskList
                            .Where(x => x.BelongingBusinessId == item.UserId && x.CreateDateTime >= firstDay && x.CreateDateTime <= lastDay).ToList();

                        for (var time = cycleStartTime; time < lastDay; time = time.AddMonths(1))
                        {
                            //第一次循环，时间段开始时间应该为内循环最小时间，例：A在9.15入职获取更换部门，那么9.15号之前的数据是没有意义的，所以我们要从9.15开始统计
                            var startTime = num == 0 ? firstDay : time;

                            //最后一次循环，时间段结束时间应该为内循环最大时间，例：A在9.15离职获取更换部门，那么9.15号之后的数据是没有意义的，所以我们要统计9.15之前的数据
                            var endTime = time.AddMonths(1) > lastDay ? lastDay : GetCurMonthLastDay(time.Year, time.Month);
                            //结束时间需要拼接最后时分秒
                            //因为结束时间格式为2023-12-31 00:00:00，数据库的数据有的为2023-12-31 12:13:30
                            endTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59);

                            QuantifyDataAnalyseEntity entity = new();
                            entity.Id = Guid.NewGuid().ToString("N");
                            entity.CreateDateTime = DateTime.Now;
                            entity.UserId = item.UserId;
                            entity.UserName = item.UserName;
                            entity.GroupId = item.GroupId;
                            entity.GroupName = item.GroupName;
                            entity.DepartmentId = item.DepartmentId;
                            entity.DepartmentName = item.DepartmentName;
                            entity.StartTime = startTime;
                            entity.EndTime = endTime;
                            entity.InstallCarSum = installCarList.Where(x => x.InstallDate >= startTime && x.InstallDate <= endTime).ToList().Count;
                            entity.ExitWebCarSum = exitWebTaskList.Where(x => x.CreateDateTime >= startTime && x.CreateDateTime <= endTime).ToList().Count;

                            list.Add(entity);

                            num++;
                        }
                    }

                    if (list.Count > 0)
                        await _context.QuantifyDataAnalyse.AddRangeAsync(list);
                }
                catch (Exception ex)
                {
                    log.Error("定时存储量化管理数据异常：" + ex.Message);
                }

            }

            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 返回指定年月的第一天
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="mon">月份</param>
        /// <returns></returns>
        public static DateTime GetCurMonthFirstDay(int year, int mon)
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
        public static DateTime GetCurMonthLastDay(int year, int mon)
        {
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day).AddMonths(1).AddDays(-1);  // 返回指定当前月份的最后一天
        }
    }
}
