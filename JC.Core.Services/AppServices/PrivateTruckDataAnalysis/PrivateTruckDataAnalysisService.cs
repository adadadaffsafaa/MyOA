using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.PrivateTruckDataAnalysis;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.PrivateTruckDataAnalysis;
using JC.Core.Models.PrivateTruckDataAnalysis;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.PrivateTruckDataAnalysis
{
    public class PrivateTruckDataAnalysisService : IPrivateTruckDataAnalysisService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISysService _sysService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public PrivateTruckDataAnalysisService(MySQLContext context, IMapper mapper, ISysService sysService)
        {
            _context = context;
            _mapper = mapper;
            _sysService = sysService;
        }

        /// <summary>
        /// 个人货车数据分析首页列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<PrivateTruckDataAnalysisDto>> SearchAsync(PrivateTruckDataAnalysisFilters filters)
        {
            List<PrivateTruckDataAnalysisDto> privateTruckDataAnalysisDtoList = new();

            var currentYear = DateTime.Now.Year;
            var nextYear = currentYear + 1;

            //近四年（含目标年）窗口，用于跨年份的待跟进统计
            int[] yearWindow = new int[4];
            yearWindow[0] = currentYear;
            yearWindow[1] = currentYear - 1;
            yearWindow[2] = currentYear - 2;
            yearWindow[3] = currentYear - 3;

            var thisYearFirstDate = GetCurMonthFirstDay(currentYear.ToString(), "1");
            var nextJanuaryLastDate = GetCurMonthLastDay(nextYear.ToString(), "1");

            //获取四年前的第一天
            var fourYearFirstDate = GetCurMonthFirstDay(yearWindow[3].ToString(), "1");

            //获取今年的第一天
            //var dateTimeFirstDate = GetCurMonthFirstDay(currentYear.ToString(), "1");

            //获取当前时间前9个月的时间
            var now = DateTime.Now;
            var dateTimeBefore9Months = now.AddMonths(-9);

            //只取今年1号之前安装的数据
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.NextTimePayDate >= fourYearFirstDate && x.CarType == "个人车辆" && x.InstallDate < dateTimeBefore9Months).ToListAsync();

            //查询出基础资料的数据（用于统计待跟进数量）
            var queryBasicInformationAwaitFollowUpList = queryBasicInformationList.Where(x => x.UseState != "退网").ToList();

            //查询出个人货车跟进记录表的数据（用于统计已跟进的数量）
            var queryPrivateTruckChangeContent =  _context.PrivateTruckChangeContent.Where(x=>x.CreateDateTime >= thisYearFirstDate && x.CreateDateTime <= nextJanuaryLastDate);
            if(filters.FollowUserId.IsNotBlank() && filters.FollowUserId != "null")
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == filters.FollowUserId);
                var name = user.RealName;
                queryPrivateTruckChangeContent = queryPrivateTruckChangeContent.Where(x => name.Equals(x.Creator));
            }
            var queryPrivateTruckChangeContentList = await queryPrivateTruckChangeContent.ToListAsync();

            //查询当年1-12月以及下一年1月的数据
            var monthsToQuery = Enumerable.Range(1, 12).Select(m => new { Year = currentYear, Month = m }).ToList();
            monthsToQuery.Add(new { Year = nextYear, Month = 1 });

            foreach (var monthInfo in monthsToQuery)
            {
                PrivateTruckDataAnalysisDto privateTruckDataAnalysisDto = new();

                var firstDate = GetCurMonthFirstDay(monthInfo.Year.ToString(), monthInfo.Month.ToString());
                var lastDate = GetCurMonthLastDay(monthInfo.Year.ToString(), monthInfo.Month.ToString());

                privateTruckDataAnalysisDto.Year = monthInfo.Year;
                privateTruckDataAnalysisDto.Month = monthInfo.Month;
                privateTruckDataAnalysisDto.YearMonth = $"{monthInfo.Year}-{monthInfo.Month.ToString().PadLeft(2, '0')}";
                privateTruckDataAnalysisDto.AlreadyFollowUpCount = GetPrivateTruckChangeContentCount(queryPrivateTruckChangeContentList, null, firstDate, lastDate);
                privateTruckDataAnalysisDto.PhoneFollowCount = GetPrivateTruckChangeContentCount(queryPrivateTruckChangeContentList, "电话", firstDate, lastDate);
                privateTruckDataAnalysisDto.WeChatFollowCount = GetPrivateTruckChangeContentCount(queryPrivateTruckChangeContentList, "微信", firstDate, lastDate);

                //计算待跟进的数量（下次跟进时间在指定月份的+下次缴费时间在指定月份的（最近四年））
                privateTruckDataAnalysisDto.AwaitFollowUpCount = queryBasicInformationAwaitFollowUpList.Where(x => x.NextFollowTime >= firstDate && x.NextFollowTime <= lastDate).Count();

                var awaitYearWindow = new[]
                {
                    monthInfo.Year,
                    monthInfo.Year - 1,
                    monthInfo.Year - 2,
                    monthInfo.Year - 3
                };

                foreach(var awaitYear in awaitYearWindow)
                {
                    var nextTimePayFirstDate = GetCurMonthFirstDay(awaitYear.ToString(), monthInfo.Month.ToString());
                    var nextTimePayLastDate = GetCurMonthLastDay(awaitYear.ToString(), monthInfo.Month.ToString());

                    privateTruckDataAnalysisDto.AwaitFollowUpCount += GetBasicInformationNextTimePayDateCountMethod(queryBasicInformationAwaitFollowUpList, nextTimePayFirstDate, nextTimePayLastDate);
                }

                privateTruckDataAnalysisDtoList.Add(privateTruckDataAnalysisDto);
            }

            return privateTruckDataAnalysisDtoList;
        }

        /// <summary>
        /// 返回基础资料下次缴费时间即将到期的数量操作方法
        /// </summary>
        /// <param name="basicInformationList">基础资料集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetBasicInformationNextTimePayDateCountMethod(List<BasicInformationEntity> basicInformationList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                basicInformationList = basicInformationList.Where(x => x.NextTimePayDate >= firstDate && x.NextTimePayDate <= lastDate).ToList();
            }
            return basicInformationList.Count;
        }

        /// <summary>
        /// 返回基础资料指定类型的数量操作方法
        /// </summary>
        /// <param name="basicInformationList">基础资料集合</param>
        /// <param name="type">类型</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetBasicInformationTypeCountMethod(List<BasicInformationEntity> basicInformationList,string type, DateTime? firstDate, DateTime? lastDate)
        {
            var query = basicInformationList.Where(x =>x.UseState == type).ToList();

            if (firstDate != null && lastDate != null)
            {
                query = query.Where(x => x.UseStateUpdateDate >= firstDate && x.UseStateUpdateDate <= lastDate).ToList();
            }

            return query.Count;
        }

        /// <summary>
        /// 返回个人货车跟进记录的数量(用于统计这个月跟进的客户数)
        /// </summary>
        /// <param name="privateTruckChangeContentList">个人货车跟进记录集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetPrivateTruckChangeContentCount(List<PrivateTruckChangeContentEntity> privateTruckChangeContentList, string followUpType, DateTime firstDate, DateTime lastDate)
        {
            var query = privateTruckChangeContentList.Where(x => x.CreateDateTime >= firstDate && x.CreateDateTime <= lastDate).ToList();

            if (followUpType.IsNotBlank())
            {
                query = query.Where(x => x.FollowUpType == followUpType).ToList();
            }

            query = query.GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).ToList();

            return query.Count;
        }

        /// <summary>
        /// 返回入账的数量（用于统计续费的数量）
        /// </summary>
        /// <param name="recordEntryFoundationList">入账记录信息表</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        public static int GetRecordEntryFoundationCountMethod(List<RecordEntryFoundationEntity> recordEntryFoundationList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                //个人货车入账
                recordEntryFoundationList = recordEntryFoundationList.Where(item => item.EntryDate >= firstDate && item.EntryDate <= lastDate).ToList();
            }

            return recordEntryFoundationList.Count;
        }

        /// <summary>
        /// 返回一站式保险的数量操作方法
        /// </summary>
        /// <param name="oneStopInSuranceList">一站式保险集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopInSuranceCountMethod(List<OneStopInSuranceEntity> oneStopInSuranceList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopInSuranceList = oneStopInSuranceList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }

            return oneStopInSuranceList.Count;
        }

        /// <summary>
        /// 返回一站式过户的数量操作方法
        /// </summary>
        /// <param name="oneStopTransferList">一站式过户集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopTransferCountMethod(List<OneStopTransferEntity> oneStopTransferList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopTransferList = oneStopTransferList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }
            return oneStopTransferList.Count;
        }

        /// <summary>
        /// 返回一站式年检的数量操作方法
        /// </summary>
        /// <param name="oneStopAnnualDetectionList">一站式年检集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopAnnualDetectionCountMethod(List<OneStopAnnualDetectionEntity> oneStopAnnualDetectionList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopAnnualDetectionList = oneStopAnnualDetectionList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }
            return oneStopAnnualDetectionList.Count;
        }

        /// <summary>
        /// 返回一站式年审的数量操作方法
        /// </summary>
        /// <param name="oneStopAnnualAuditList">一站式年审集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopAnnualAuditCountMethod(List<OneStopAnnualAuditEntity> oneStopAnnualAuditList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopAnnualAuditList = oneStopAnnualAuditList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }
            return oneStopAnnualAuditList.Count;
        }

        /// <summary>
        /// 返回一站式从业资格证的数量操作方法
        /// </summary>
        /// <param name="oneStopQualificationList">一站式从业资格证集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopQualificationCountMethod(List<OneStopQualificationEntity> oneStopQualificationList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopQualificationList = oneStopQualificationList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }
            return oneStopQualificationList.Count;
        }

        /// <summary>
        /// 返回一站式工商营业执照的数量操作方法
        /// </summary>
        /// <param name="oneStopBusinessLicenseList">一站式工商营业执照集合</param>
        /// <param name="firstDate">开始时间</param>
        /// <param name="lastDate">结束时间</param>
        /// <returns></returns>
        private static int GetOneStopBusinessLicenseCountMethod(List<OneStopBusinessLicenseEntity> oneStopBusinessLicenseList, DateTime? firstDate, DateTime? lastDate)
        {
            if (firstDate != null && lastDate != null)
            {
                oneStopBusinessLicenseList = oneStopBusinessLicenseList.Where(x => x.PurchaseDate >= firstDate && x.PurchaseDate <= lastDate).ToList();
            }
            return oneStopBusinessLicenseList.Count;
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
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day).AddMonths(1).AddSeconds(-1);  // 返回指定当前月份的最后一天
        }

        /// <summary>
        /// 获取个人跟进指定类型数量
        /// </summary>
        /// <param name="timeType"></param>
        /// <param name="type"></param>
        /// <param name="dateStart"></param>
        /// <param name="dateEnd"></param>
        /// <returns></returns>
        public async Task<int> GetPrivateFollowTypeCount(string type, DateTime? dateStart, DateTime? dateEnd, string followUserId)
        {
            dateEnd = dateEnd?.AddDays(1).AddSeconds(-1);
            var query = _context.PrivateTruckChangeContent.Where(x => x.CreateDateTime >= dateStart && x.CreateDateTime <= dateEnd && x.FollowUpType == type);
            if (followUserId.IsNotBlank() && followUserId != "null")
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == followUserId);
                var name = user.RealName;
                query = query.Where(x => name.Equals(x.Creator));
            }

            var queryList = await query.ToListAsync();

            var queryCount = queryList.GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).Count();

            return queryCount;
        }

        /// <summary>
        /// 获取个人跟进指定类型数量
        /// </summary>
        /// <returns></returns>
        public async Task<PrivateTruckDataAnalysisDto> GetPrivateFollowHistoryCountAsync(string followUserId)
        {
            var toDay = DateTime.Today;
            var toDayDateStart = toDay;
            var toDayDateEnd = toDay.AddDays(1).AddSeconds(-1);

            var yesterDay = DateTime.Today.AddDays(-1);
            var yesterDayDateStart = yesterDay;
            var yesterDayDateEnd = yesterDay.AddDays(1).AddSeconds(-1);


            var query = _context.PrivateTruckChangeContent.Where(x => x.CreateDateTime >= yesterDayDateStart && x.CreateDateTime <= toDayDateEnd);

            if (followUserId.IsNotBlank() && followUserId != "null")
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == followUserId);
                var name = user.RealName;
                query = query.Where(x => name.Equals(x.Creator));
            }

            var queryList = await query.ToListAsync();

            PrivateTruckDataAnalysisDto dto = new();
            dto.ToDayPhoneFollowCount = queryList.Where(x => x.CreateDateTime >= toDayDateStart && x.CreateDateTime <= toDayDateEnd && x.FollowUpType == "电话").GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).Count();
            
            dto.ToDayWeChatFollowCount = queryList.Where(x => x.CreateDateTime >= toDayDateStart && x.CreateDateTime <= toDayDateEnd && x.FollowUpType == "微信").GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).Count();
            
            dto.YesterDayPhoneFollowCount = queryList.Where(x => x.CreateDateTime >= yesterDayDateStart && x.CreateDateTime <= yesterDayDateEnd && x.FollowUpType == "电话").GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).Count();
            
            dto.YesterDayWeChatFollowCount = queryList.Where(x => x.CreateDateTime >= yesterDayDateStart && x.CreateDateTime <= yesterDayDateEnd && x.FollowUpType == "微信").GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).Count();

            return dto;
        }

        /// <summary>
        /// 获取基础资料指定类型数量
        /// </summary>
        /// <param name="type"></param>
        /// <param name="dateStart"></param>
        /// <param name="dateEnd"></param>
        /// <returns></returns>
        public async Task<int> GetBasicInformationTypeCountAsync(string type, DateTime? dateStart, DateTime? dateEnd)
        {
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted  && x.UseStateUpdateDate != null && x.CarType == "个人车辆").ToListAsync();

            var queryCount = GetBasicInformationTypeCountMethod(queryBasicInformationList, type, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取入账的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetRecordEntryFoundationCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(x => x.CarType == "个人车辆" && x.CostType == "服务费").ToListAsync();

            var queryCount = GetRecordEntryFoundationCountMethod(queryRecordEntryFoundationList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取一站式保险的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopInSuranceCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopInSuranceList = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopInSuranceCountMethod(queryOneStopInSuranceList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取一站式过户的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopTransferCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopTransferCountMethod(queryOneStopTransferList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取一站式年检的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopAnnualDetectionCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopAnnualDetectionCountMethod(queryOneStopAnnualDetectionList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取一站式年审的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopAnnualAuditCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopAnnualAuditCountMethod(queryOneStopAnnualAuditList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取一站式从业资格证的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopQualificationCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopQualificationCountMethod(queryOneStopQualificationList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取工商营业执照的数量
        /// </summary>
        /// <param name="dateStart">开始时间</param>
        /// <param name="dateEnd">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetOneStopBusinessLicenseCountAsync(DateTime? dateStart, DateTime? dateEnd)
        {
            var queryOneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.RecordedState == "已审核").ToListAsync();

            var queryCount = GetOneStopBusinessLicenseCountMethod(queryOneStopBusinessLicenseList, dateStart, dateEnd);

            return queryCount;
        }

        /// <summary>
        /// 获取下次缴费时间指定月份即将到期的数量
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        public async Task<List<PrivateTruckDataAnalysisDto>> GetBasicInformationNextTimePayDateMonthCountAsync(int month, int year)
        {
            List<PrivateTruckDataAnalysisDto> privateTruckDataAnalysisDtoList = new();

            var targetYear = year == 0 ? DateTime.Now.Year : year;

            //存储最近四年的年份，以目标年份为基准
            int[] dateTimeYearArray = new int[4];
            dateTimeYearArray[0] = targetYear;
            dateTimeYearArray[1] = targetYear - 1;
            dateTimeYearArray[2] = targetYear - 2;
            dateTimeYearArray[3] = targetYear - 3;

            //获取目标年份的第一天
            //var dateTimeFirstDate = GetCurMonthFirstDay(targetYear.ToString(), "1");

            //获取当前时间前9个月的时间
            var now = DateTime.Now;
            var dateTimeBefore9Months = now.AddMonths(-9);

            //只取目标年1号之前安装的数据
            var queryBasicInformationAwaitFollowUpList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆" && x.UseState != "退网" && x.InstallDate < dateTimeBefore9Months).ToListAsync();

            foreach (var item in dateTimeYearArray)
            {
                PrivateTruckDataAnalysisDto privateTruckDataAnalysisDto = new();

                var nextTimePayFirstDate = GetCurMonthFirstDay(item.ToString(), month.ToString());
                var nextTimePayLastDate = GetCurMonthLastDay(item.ToString(), month.ToString());

                var waitFollowUpCount = GetBasicInformationNextTimePayDateCountMethod(queryBasicInformationAwaitFollowUpList, nextTimePayFirstDate, nextTimePayLastDate);

                privateTruckDataAnalysisDto.YearAwaitFollowUpCount = item + "年："+ waitFollowUpCount+"辆";

                privateTruckDataAnalysisDtoList.Add(privateTruckDataAnalysisDto);
            }

            return privateTruckDataAnalysisDtoList;
        }

        /// <summary>
        /// 获取下次跟进时间指定月份即将到期的数量
        /// </summary>
        /// <param name="month">月份</param>
        /// <returns></returns>
        public async Task<string> GetBasicInformationNextFollowTimeCountAsync(int month, int year)
        {

            var targetYear = year == 0 ? DateTime.Now.Year : year;

            var nextTimePayFirstDate = GetCurMonthFirstDay(targetYear.ToString(), month.ToString());
            var nextTimePayLastDate = GetCurMonthLastDay(targetYear.ToString(), month.ToString());

            //获取当年第一天
            //var dateTimeYearFirstDate = GetCurMonthFirstDay(targetYear.ToString(), "1");

            //获取当前时间前9个月的时间
            var now = DateTime.Now;
            var dateTimeBefore9Months = now.AddMonths(-9);

            //只取安装时间为今年以前的数据
            var queryBasicInformationAwaitFollowUpList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.NextFollowTime >= nextTimePayFirstDate && x.NextFollowTime <= nextTimePayLastDate && x.InstallDate < dateTimeBefore9Months && x.CarType == "个人车辆" && x.UseState != "退网").ToListAsync();

            var waitFollowUpCount = queryBasicInformationAwaitFollowUpList.Count;

            var nextFollowTimeWillExpireTotalStr = targetYear + "年待跟进：" + waitFollowUpCount + "辆";

            return nextFollowTimeWillExpireTotalStr;
        }

        /// <summary>
        /// 返回待跟进明细数据
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetAwaitFollowUpDetailsDateAsync(PrivateTruckDataAnalysisFilters filters)
        {
            IQueryable<BasicInformationEntity> query = QueryCustomerArchives(filters);
            var targetYear = filters.Year == 0 ? DateTime.Now.Year : filters.Year;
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

            var carNumArray = query.Select(x => x.CarNum).ToArray();

            //查询一站式表数据（用于查询该辆车历史是否有购买过一站式服务）
            var oneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x=>!x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();
            var oneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum)).ToListAsync();
            var oneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) && x.RecordedState == "已审核").ToListAsync();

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

            var dateTimeFirstDate = GetCurMonthFirstDay(targetYear.ToString(), filters.Month.ToString());

            if (filters.FollowState.IsNotBlank() && filters.FollowState != "全部")
            {
                if (filters.FollowState == "已跟进") {
                    queryList = queryList.Where(x => x.EndFollowTime >= dateTimeFirstDate).ToList();
                }
                else
                {
                    queryList = queryList.Where(x => x.EndFollowTime == null || x.EndFollowTime < dateTimeFirstDate).ToList();
                }
            }

            var data = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();

            foreach (var basicInformation in data)
            {
                basicInformation.FollowRecord = privateTruckChangeContent.Where(x => x.BasicInformationId == basicInformation.Id).OrderByDescending(c => c.CreateDateTime).Select(x => x.ModifiedContent).Skip(0).Take(3).Join("") ?? "";
                basicInformation.FollowRecordExt = basicInformation.FollowRecord.Length > 10 ? basicInformation.FollowRecord[..10] + "..." : basicInformation.FollowRecord;

                if (basicInformation.EndFollowTime == null || basicInformation.EndFollowTime < dateTimeFirstDate)
                {
                    basicInformation.FollowState = "待跟进";
                }
                else
                {
                    basicInformation.FollowState = "已跟进";
                }

                var oneStopAnnualAudit = oneStopAnnualAuditList.FirstOrDefault(x => x.CarNum == basicInformation.CarNum);
                if(oneStopAnnualAudit != null)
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

                if(basicInformation.BuyOneStopRecord != null)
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
        /// 返回已跟进明细数据
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<PrivateTruckFollowDto>> GetAlreadyFollowUpDetailsDateAsync(PrivateTruckDataAnalysisFilters filters)
        {
            var targetYear = filters.Year == 0 ? DateTime.Now.Year : filters.Year;
            var firstDay = GetCurMonthFirstDay(targetYear.ToString(), filters.Month.ToString());
            var lastDay = GetCurMonthLastDay(targetYear.ToString(), filters.Month.ToString());
            if (filters.TimeType.IsNotBlank())
            {
                if (filters.TimeType == "今天")
                {
                    var toDay = DateTime.Today;
                    firstDay = toDay;
                    lastDay = toDay.AddDays(1).AddSeconds(-1);
                }
                else if (filters.TimeType == "昨天")
                {

                    var yesterDay = DateTime.Today.AddDays(-1);
                    firstDay = yesterDay;
                    lastDay = yesterDay.AddDays(1).AddSeconds(-1);
                }
            }

            var query = _context.PrivateTruckChangeContent.Where(x=>x.Id != "0");
            if (filters.CreateDateTimeStart != null)
            {
                query = query.Where(x => x.CreateDateTime >= filters.CreateDateTimeStart);
            }
            else
            {
                query = query.Where(x => x.CreateDateTime >= firstDay);
            }

            if (filters.CreateDateTimeEnd != null)
            {
                var timeEnd = filters.CreateDateTimeEnd?.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.CreateDateTime <= timeEnd);
            }
            else
            {
                query = query.Where(x => x.CreateDateTime <= lastDay);
            }


            if (filters.FollowUpType.IsNotBlank() && filters.FollowUpType != "全部")
            {
                query = query.Where(x => x.FollowUpType == filters.FollowUpType);
            }

            if (filters.OldFollowUpType.IsNotBlank())
            {
                query = query.Where(x => x.FollowUpType == filters.OldFollowUpType);
            }

            if (filters.FollowUserId.IsNotBlank() && filters.FollowUserId != "null")
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == filters.FollowUserId);
                var name = user.RealName;
                query = query.Where(x => x.Creator == name);
            }

            var queryList =await (from q in query
                             select new PrivateTruckFollowDto()
                             {
                                 Id = q.Id,
                                 BasicInformationId = q.BasicInformationId,
                                 Creator = q.Creator,
                                 CreateDateTime = q.CreateDateTime,
                                 ModifiedContent = q.ModifiedContent,
                                 FollowUpType = q.FollowUpType,
                             }).OrderByDescending(x=>x.CreateDateTime).ToListAsync();
            queryList = queryList.GroupBy(x => x.BasicInformationId).Select(x => x.FirstOrDefault()).ToList();

            var selectList = queryList.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();

            var idList = selectList.Select(x => x.BasicInformationId).ToList();
            var basicInformationList = await _context.BasicInformation.Where(x => idList.Contains(x.Id)).ToListAsync();

            foreach (var item in selectList)
            {
                var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                if(basicInformation != null)
                {
                    item.CarNum = basicInformation.CarNum;
                    item.TerminalID = basicInformation.TerminalID;
                    item.CostomerUnit = basicInformation.CostomerUnit;
                }
            }

            return new PagedResult<PrivateTruckFollowDto>
            {
                rows = selectList,
                records = queryList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryCustomerArchives(PrivateTruckDataAnalysisFilters filters)
        {
            //获取当前年份
            var targetYear = filters.Year == 0 ? DateTime.Now.Year : filters.Year;
            var dateTimeYearStr = (targetYear - filters.FrontFewYear).ToString();

            //获取今年的第一天
            //var dateTimeFirstDate = GetCurMonthFirstDay(targetYear.ToString(), "1");

            //获取当前时间前9个月的时间
            var now = DateTime.Now;
            var dateTimeBefore9Months = now.AddMonths(-9);

            var query = _context.BasicInformation.Where(item => !item.IsDeleted && item.CarType == "个人车辆" && item.UseState != "退网" && item.InstallDate < dateTimeBefore9Months);
            var currentTime = DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00";
            


            //获取指定年份月份的第一天
            var firstDate = GetCurMonthFirstDay(dateTimeYearStr, filters.Month.ToString());
            //获取指定年份月份的最后一天
            var lastDate = GetCurMonthLastDay(dateTimeYearStr, filters.Month.ToString());

            if (filters.IsOnNextTimePayDate)
            {
                query = query.Where(x => x.NextFollowTime >= firstDate && x.NextFollowTime <= lastDate);
            }
            else
            {
                query = query.Where(x => x.NextTimePayDate >= firstDate && x.NextTimePayDate <= lastDate);
            }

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
            
            if (filters.CarState.IsNotBlank())
            {
                if (filters.CarState == "超期")
                {
                    query = query.Where(x => (x.NextFollowTime < DateTime.Parse(currentTime) || x.NextFollowTime == null) && x.UseState == "在网");
                }
                else if (filters.CarState == "未超期")
                {
                    query = query.Where(x => x.NextFollowTime >= DateTime.Parse(currentTime) && x.UseState == "在网");
                }
            }
            
            return query;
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

            if (null != dto)
            {
                dto.NextTimePayDateStr = dto.NextTimePayDate == null ? "" : Convert.ToDateTime(dto.NextTimePayDate).ToString("yyyy-MM-dd");
                dto.EndCertifyTimeStr = dto.EndCertifyTime == null ? "" : Convert.ToDateTime(dto.EndCertifyTime).ToString("yyyy-MM-dd");
                dto.LastPayDateStr = dto.LastPayDate == null ? "" : Convert.ToDateTime(dto.LastPayDate).ToString("yyyy-MM-dd");
                dto.LicenseExpirationTimeStr = dto.LicenseExpirationTime == null ? "" : Convert.ToDateTime(dto.LicenseExpirationTime).ToString("yyyy-MM-dd");
            }

            CXCarFilter filters = new();
            filters.CarNum = dto.CarNum;
            filters.TerminalId = dto.TerminalID;
            filters.page = 1;
            filters.rows = 15;
            var result = await _sysService.GetCarInfo(filters);
            if(result.rows.Any())
            {
                dto.AbnormalDate = result.rows[0].AbnormalDate;
            }

            return dto;
        }

        /// <summary>
        /// 储存跟进记录
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> FollowAsync(PrivateTruckFollowDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (dto.UserName.IsBlank())
                {
                    return false;
                }

                if (dto.FollowCondition != null)
                {
                    string modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.UserName + " " + dto.FollowCondition + Environment.NewLine;
                    PrivateTruckChangeContentEntity privatetruckchangecontentEntity = new()
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        Creator = dto.UserName,
                        CreateDateTime = dto.UpdateTime,
                        BasicInformationId = dto.Id,
                        ModifiedContent = modifiedContent,
                        FollowUpType = dto.FollowUpType
                    };
                    _context.PrivateTruckChangeContent.Add(privatetruckchangecontentEntity);
                }

                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == dto.Id);
                if (basicInformation != null)
                {
                    if (dto.ContactMode.IsNotBlank() && basicInformation.ContactMode != dto.ContactMode)
                    {
                        basicInformation.ModifiedContents = " 【" + DateTime.Now + "|" + dto.UserName + "|原联系方式：" + basicInformation.ContactMode + "|新联系方式：" + dto.ContactMode + "】" + "\n" + basicInformation.ModifiedContents;
                        basicInformation.ContactMode = dto.ContactMode;
                    }
                    basicInformation.NextFollowTime = dto.NextFollowTime;
                    basicInformation.LicenseExpirationTime = dto.LicenseExpirationTime;
                    basicInformation.Updater = dto.UserName;
                    basicInformation.UpdateTime = dto.UpdateTime;
                    basicInformation.EndFollowTime = dto.UpdateTime;

                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 查询批量跟进车辆信息
        /// </summary>
        /// <param name="batchFollowIdArrays">批量跟进所选id数组</param>
        /// <returns></returns>
        public async Task<PrivateTruckFollowDto> FindBatchFollowAsync(string[] batchFollowIdArrays)
        {
            string batchFollowCarNum = "";

            var entity = await _context.BasicInformation
                .Where(u => batchFollowIdArrays.Contains(u.Id))
                .ToListAsync();

            var carNums = new List<string>();

            foreach (var item in entity)
            {
                carNums.Add($"{item.CarNum}({item.TerminalID}{item.UseState})");
            }

            batchFollowCarNum = string.Join(",", carNums);

            var ptfd = new PrivateTruckFollowDto()
            {
                BatchFollowCarNum = batchFollowCarNum,
                BatchFollowIdArrays = batchFollowIdArrays,
            };

            return ptfd;
        }

        /// <summary>
        /// 存储批量跟进数据
        /// </summary>
        /// <param name="dto">批量跟进数据</param>
        /// <returns></returns>
        public async Task<bool> StorageBatchFollowData(PrivateTruckFollowDto dto)
        {
            var boolFlag = false;
            List<PrivateTruckChangeContentEntity> privateTruckChangeContentEntityList = new();

            using (var transaction = _context.Database.BeginTransaction())
            {
                if (dto.UserName.IsBlank())
                {
                    return false;
                }

                if (dto.FollowCondition != null)
                {
                    string modifiedContent = dto.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.UserName + " " + dto.FollowCondition + Environment.NewLine;

                    foreach (var item in dto.BatchFollowIdArrays)
                    {
                        PrivateTruckChangeContentEntity privatetruckchangecontentEntity = new()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            BasicInformationId = item,
                            Creator = dto.UserName,
                            CreateDateTime = dto.UpdateTime,
                            ModifiedContent = modifiedContent,
                            FollowUpType = dto.FollowUpType
                        };
                        privateTruckChangeContentEntityList.Add(privatetruckchangecontentEntity);
                    }
                    _context.PrivateTruckChangeContent.AddRange(privateTruckChangeContentEntityList);
                }

                var queryBasicInformationList = await _context.BasicInformation.Where(x => dto.BatchFollowIdArrays.Contains(x.Id)).ToListAsync();
                if (queryBasicInformationList.Count > 0)
                {
                    foreach (var item in queryBasicInformationList)
                    {
                        item.NextFollowTime = dto.NextFollowTime;
                        item.Updater = dto.UserName;
                        item.UpdateTime = dto.UpdateTime;
                        item.EndFollowTime = dto.UpdateTime;
                        if (dto.ContactMode.IsNotBlank() && item.ContactMode != dto.ContactMode)
                        {
                            item.ModifiedContents = " 【" + DateTime.Now + "|" + dto.UserName + "|原联系方式：" + item.ContactMode + "|新联系方式：" + dto.ContactMode + "】" + "\n" + item.ModifiedContents;
                            item.ContactMode = dto.ContactMode;
                        }
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }
    }
}
