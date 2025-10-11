using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.FollowUp
{
    public class FollowUpService : IFollowUpService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public FollowUpService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 获取行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetIndustryCustomerListAsync(belongingBusinessIdArray,"")).Count;

            return count;
        }

        /// <summary>
        /// 获取行业客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="searchValue">过滤条件</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                if (!string.IsNullOrEmpty(searchValue))
                {
                    customerArchivesList = customerArchivesList.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }
            }

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                ContractStartDateStr = x.ContractStartDate == null ? "" : x.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                ContractExpireDateStr = x.ContractExpireDate == null ? "" : x.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "已合作客户",
            }).ToList();

            return appCustomerFollowUpDtoSelect;
        }

        /// <summary>
        /// 获取意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetIntentionCustomerListAsync(belongingBusinessIdArray,"")).Count;

            return count;
        }

        /// <summary>
        /// 获取意向客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <param name="searchValue">过滤条件</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetIntentionCustomerListAsync(string[] belongingBusinessIdArray,string searchValue)
        {
             var queryCustomerArchives =  _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention);


            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
            }


            var appCustomerFollowUpDtoSelect = await queryCustomerArchives.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                ContractStartDateStr = x.ContractStartDate == null ? "" : x.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                ContractExpireDateStr = x.ContractExpireDate == null ? "" : x.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "已合作客户",
            }).ToListAsync();

            return appCustomerFollowUpDtoSelect;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray,"")).Count;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(string[] belongingBusinessIdArray,string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted);
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
                }

                var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                             join f in _context.CustomerFollowRecord
                                                             on c.Id equals f.CustomerArchivesId
                                                             into a
                                                             from dept in a.DefaultIfEmpty()
                                                             select new AppCustomerFollowUpDto
                                                             {
                                                                 BelongingBusinessName = c.BelongingBusiness,
                                                                 CustomerArchivesId = c.Id,
                                                                 CustomerUnit = c.CustomerUnit,
                                                                 IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                                 ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                                 ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                                 LastFollowUpDate = dept.LastFollowUpDate,
                                                                 LastFollowUpDateStr = dept.LastFollowUpDate == null ? "" : dept.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDateStr = dept.NextFollowUpDate == null ? "" : dept.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDate = dept.NextFollowUpDate,
                                                             }).ToListAsync();

                queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

                queryList = queryAppCustomerFollowUpDtoList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate?.AddMonths(3) < DateTime.Now).ToList();

            }

            return queryList;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, "")).Count;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && x.CustomerLevel == 1 && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted);
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
                }

                var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                             join f in _context.CustomerFollowRecord
                                                             on c.Id equals f.CustomerArchivesId
                                                             into a
                                                             from dept in a.DefaultIfEmpty()
                                                             select new AppCustomerFollowUpDto
                                                             {
                                                                 BelongingBusinessName = c.BelongingBusiness,
                                                                 CustomerArchivesId = c.Id,
                                                                 CustomerUnit = c.CustomerUnit,
                                                                 IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                                 ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                                 ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                                 LastFollowUpDate = dept.LastFollowUpDate,
                                                                 LastFollowUpDateStr = dept.LastFollowUpDate == null ? "" : dept.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDateStr = dept.NextFollowUpDate == null ? "" : dept.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDate = dept.NextFollowUpDate,
                                                             }).ToListAsync();

                queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

                queryList = queryAppCustomerFollowUpDtoList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate?.AddMonths(3) < DateTime.Now).ToList();
            }

            return queryList;
        }

        /// <summary>
        /// 获取预约到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray,"")).Count;

            return count;
        }

        /// <summary>
        /// 获取预约到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetReservationExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
                }

                var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                             join f in _context.CustomerFollowRecord
                                                             on c.Id equals f.CustomerArchivesId
                                                             where !f.IsDeleted
                                                             select new AppCustomerFollowUpDto
                                                             {
                                                                 BelongingBusinessName = c.BelongingBusiness,
                                                                 CustomerArchivesId = c.Id,
                                                                 CustomerUnit = c.CustomerUnit,
                                                                 IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                                 ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                                 ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                                 LastFollowUpDate = f.LastFollowUpDate,
                                                                 LastFollowUpDateStr = f.LastFollowUpDate == null ? "" : f.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDateStr = f.NextFollowUpDate == null ? "" : f.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDate = f.NextFollowUpDate,
                                                             }).ToListAsync();

                queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

                queryList = queryAppCustomerFollowUpDtoList.Where(x => x.NextFollowUpDate != null && x.NextFollowUpDate < DateTime.Now).ToList();
            }

            return queryList;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, "")).Count;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetReservationWillExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
                }

                var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                             join f in _context.CustomerFollowRecord
                                                             on c.Id equals f.CustomerArchivesId
                                                             where !f.IsDeleted
                                                             select new AppCustomerFollowUpDto
                                                             {
                                                                 BelongingBusinessName = c.BelongingBusiness,
                                                                 CustomerArchivesId = c.Id,
                                                                 CustomerUnit = c.CustomerUnit,
                                                                 IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                                 ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                                 ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                                 LastFollowUpDate = f.LastFollowUpDate,
                                                                 LastFollowUpDateStr = f.LastFollowUpDate == null ? "" : f.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDateStr = f.NextFollowUpDate == null ? "" : f.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                                 NextFollowUpDate = f.NextFollowUpDate,
                                                                 NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                             }).ToListAsync();

                queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

                queryList = queryAppCustomerFollowUpDtoList.Where(x => x.NextFollowUpDate != null && x.NextFollowRemindTerm > 0 && x.NextFollowUpDate >= DateTime.Now && x.NextFollowUpDate.Value.AddDays(-x.NextFollowRemindTerm) <= DateTime.Now).ToList();
            }

            return queryList;
        }

        /// <summary>
        /// 获取预约到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetReservationExpireIntentionCustomerListAsync(belongingBusinessIdArray, "")).Count;

            return count;
        }

        /// <summary>
        /// 获取预约到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetReservationExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();


            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention);

            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
            }

            var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                         join f in _context.CustomerFollowRecord
                                                         on c.Id equals f.CustomerArchivesId
                                                         where !f.IsDeleted
                                                         select new AppCustomerFollowUpDto
                                                         {
                                                             BelongingBusinessName = c.BelongingBusiness,
                                                             CustomerArchivesId = c.Id,
                                                             CustomerUnit = c.CustomerUnit,
                                                             IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                             ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                             ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                             LastFollowUpDate = f.LastFollowUpDate,
                                                             LastFollowUpDateStr = f.LastFollowUpDate == null ? "" : f.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDateStr = f.NextFollowUpDate == null ? "" : f.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDate = f.NextFollowUpDate,
                                                             NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                         }).ToListAsync();

            queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            queryList = queryAppCustomerFollowUpDtoList.Where(x => x.NextFollowUpDate != null && x.NextFollowUpDate < DateTime.Now).ToList();

            return queryList;
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            var count = (await GetReservationWillExpireIntentionCustomerListAsync(belongingBusinessIdArray, "")).Count;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetReservationWillExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, string searchValue)
        {
            List<AppCustomerFollowUpDto> queryList = new();


            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention);
            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue));
            }

            var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                         join f in _context.CustomerFollowRecord
                                                         on c.Id equals f.CustomerArchivesId
                                                         where !f.IsDeleted
                                                         select new AppCustomerFollowUpDto
                                                         {
                                                             BelongingBusinessName = c.BelongingBusiness,
                                                             CustomerArchivesId = c.Id,
                                                             CustomerUnit = c.CustomerUnit,
                                                             IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                             ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                             ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                             LastFollowUpDate = f.LastFollowUpDate,
                                                             LastFollowUpDateStr = f.LastFollowUpDate == null ? "" : f.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDateStr = f.NextFollowUpDate == null ? "" : f.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDate = f.NextFollowUpDate,
                                                             NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                         }).ToListAsync();

            queryAppCustomerFollowUpDtoList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            queryList = queryAppCustomerFollowUpDtoList.Where(x => x.NextFollowUpDate != null && x.NextFollowRemindTerm > 0 && x.NextFollowUpDate >= DateTime.Now && x.NextFollowUpDate.Value.AddDays(-x.NextFollowRemindTerm) <= DateTime.Now).ToList();

            return queryList;
        }

        /// <summary>
        /// 获取业务员跟进客户的数量集合
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param> 
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<List<AppCustomerFollowUpDto>> GetBelongingBusinessFollowUpCustomerCountList(string dateStr, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            dateStr = dateStr.Replace(" ", "");
            var endDate = DateTime.Parse(dateStr);
            List<AppCustomerFollowUpDto> appCustomerFollowUpDtoList = new();
            var queryUsersList = _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToList();

            //超三个月待跟进的行业客户数据
            var moreThanTrimesterIndustryCustomerList = await GetMoreThanTrimesterAllWaitFollowUpIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, false);
            //预约已到期的行业客户数据
            var reservationExpireIndustryCustomerList = await GetAllReservationExpireIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, false);

            //超三个月待跟进的意向客户数据
            var moreThanTrimesterIntentionCustomerList = await GetMoreThanTrimesterAllWaitFollowUpIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, true);
            //预约已到期的意向客户数据
            var reservationExpireIntentionCustomerList = await GetAllReservationExpireIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, true);

            //当前月份已跟进的行业客户数据
            var currentMonthAlReadyFollowUpIndustryCustomerList = await GetCurrentMonthAlReadyFollowUpIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, false, endDate);

            //当前月份已跟进的意向客户数据
            var currentMonthAlReadyFollowUpIntentionCustomerList = await GetCurrentMonthAlReadyFollowUpIndustryOrIntentionCustomerListAsync(belongingBusinessIdArray, true, endDate);

            foreach (var item in belongingBusinessIdArray)
            {
                //超三个月待跟进的行业客户数量
                var moreThanTrimesterIndustryCustomerCount = moreThanTrimesterIndustryCustomerList.Where(x => x.BelongingBusinessId == item).Count();
                //预约已到期的行业客户数量
                var reservationExpireIndustryCustomerCount = reservationExpireIndustryCustomerList.Where(x => x.BelongingBusinessId == item).Count();

                //超三个月待跟进的意向客户数量
                var moreThanTrimesterIntentionCustomerCount = moreThanTrimesterIntentionCustomerList.Where(x => x.BelongingBusinessId == item).Count();
                //预约已到期的意向客户数量
                var reservationExpireIntentionCustomerCount = reservationExpireIntentionCustomerList.Where(x => x.BelongingBusinessId == item).Count();

                //当前月份已跟进的行业客户数量
                var currentMonthAlReadyFollowUpIndustryCustomerCount = currentMonthAlReadyFollowUpIndustryCustomerList.Where(x => x.BelongingBusinessId == item).Count();

                //当前月份已跟进的意向客户数量
                var currentMonthAlReadyFollowUpIntentionCustomerCount = currentMonthAlReadyFollowUpIntentionCustomerList.Where(x => x.BelongingBusinessId == item).Count();

                AppCustomerFollowUpDto appCustomerFollowUpDto = new();
                appCustomerFollowUpDto.BelongingBusinessId = item;
                var queryUsers = queryUsersList.Where(x => x.Id == item).FirstOrDefault();
                if (queryUsers != null)
                {
                    appCustomerFollowUpDto.BelongingBusinessName = queryUsers.RealName;
                }
                appCustomerFollowUpDto.IndustryWaitFollowUpCount = (moreThanTrimesterIndustryCustomerCount + reservationExpireIndustryCustomerCount).ToString();
                appCustomerFollowUpDto.IntentionWaitFollowUpCount = (moreThanTrimesterIntentionCustomerCount + reservationExpireIntentionCustomerCount).ToString();
                appCustomerFollowUpDto.IndustryAlReadyFollowUpCount = currentMonthAlReadyFollowUpIndustryCustomerCount.ToString();
                appCustomerFollowUpDto.IntentionAlReadyFollowUpCount = currentMonthAlReadyFollowUpIntentionCustomerCount.ToString();
                appCustomerFollowUpDto.DateStr = dateStr;
                appCustomerFollowUpDtoList.Add(appCustomerFollowUpDto);
            }

            return appCustomerFollowUpDtoList;
        }

        /// <summary>
        /// 返回业务员下全部超三个月待跟进的行业或者意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员id数组</param>
        /// <param name="isIntention">是否意向</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetMoreThanTrimesterAllWaitFollowUpIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention)
        {
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted);

            var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                         join f in queryCustomerFollowRecord
                                                         on c.Id equals f.CustomerArchivesId 
                                                         into a
                                                         from dept in a.DefaultIfEmpty()
                                                         select new AppCustomerFollowUpDto
                                                         {
                                                             BelongingBusinessName = c.BelongingBusiness,
                                                             BelongingBusinessId = c.BelongingBusinessId,
                                                             CustomerArchivesId = c.Id,
                                                             CustomerUnit = c.CustomerUnit,
                                                             IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                             LastFollowUpDate = dept.LastFollowUpDate,
                                                             LastFollowUpDateStr = dept.LastFollowUpDate == null ? "" : dept.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDateStr = dept.NextFollowUpDate == null ? "" : dept.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDate = dept.NextFollowUpDate,
                                                             NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                         }).ToListAsync();

            var queryGroupByList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            //行业客户：没有跟进过或者上次跟进时间超过三个月的
            //意向客户：上次跟进时间超过三个月的
            var queryList = queryGroupByList.Where(x =>(!isIntention && (x.LastFollowUpDate == null || x.LastFollowUpDate?.AddMonths(3) < DateTime.Now)) || (isIntention && x.LastFollowUpDate != null && x.LastFollowUpDate?.AddMonths(3) < DateTime.Now)).ToList();
         
            return queryList;
        }

        /// <summary>
        /// 返回业务员下全部预约已到期并且上次跟进时间未超过三个月的行业或者意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员id数组</param>
        /// <param name="isIntention">是否意向</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetAllReservationExpireIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention)
        {
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted);

            var queryList = await (from c in queryCustomerArchives
                                   join f in queryCustomerFollowRecord
                                   on c.Id equals f.CustomerArchivesId
                                   select new AppCustomerFollowUpDto
                                   {
                                       CustomerArchivesId = c.Id,
                                       BelongingBusinessId = c.BelongingBusinessId,
                                       BelongingBusinessName = c.BelongingBusiness,
                                       CustomerUnit = c.CustomerUnit,
                                       LastFollowUpDate = f.LastFollowUpDate,
                                       NextFollowUpDate = f.NextFollowUpDate,
                                   }).ToListAsync();

            var queryGroupByList = queryList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            queryGroupByList = queryGroupByList.Where(x => x.LastFollowUpDate.Value.AddMonths(3) >= DateTime.Now && x.NextFollowUpDate != null && x.NextFollowUpDate < DateTime.Now).ToList();

            return queryGroupByList;
        }

        /// <summary>
        /// 返回业务员下当前月份已跟进的行业或者意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员id数组</param>
        /// <param name="isIntention">是否意向</param>
        /// <param name="endDate">当前月份</param>
        /// <returns></returns>
        private async Task<List<AppCustomerFollowUpDto>> GetCurrentMonthAlReadyFollowUpIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention, DateTime endDate)
        {
            List<AppCustomerFollowUpDto> customerArchivesList = new();
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.LastFollowUpDate >= endDate && x.LastFollowUpDate < endDate.AddMonths(1));

            var queryList = await (from c in queryCustomerArchives
                                   join f in queryCustomerFollowRecord
                                   on c.Id equals f.CustomerArchivesId
                                   select new AppCustomerFollowUpDto
                                   {
                                       CustomerArchivesId = c.Id,
                                       CustomerUnit = c.CustomerUnit,
                                       LastFollowUpDate = f.LastFollowUpDate,
                                       NextFollowUpDate = f.NextFollowUpDate,
                                       BelongingBusinessId = c.BelongingBusinessId,
                                       BelongingBusinessName = c.BelongingBusiness
                                   }).ToListAsync();

            var qyeryGroupByList = queryList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            return qyeryGroupByList;
        }

        /// <summary>
        /// 获取小组业务员下指定类型的客户数据列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="followUpTimeScope">跟进类型</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetCustomerDataList(string[] belongingBusinessIdArray, string customerType, string followUpTimeScope, string searchValue, int pageIndex, int pageSize)
        {
            List<AppCustomerFollowUpDto> customerListPagedResult = new();
            List<AppCustomerFollowUpDto> queryList = new();

            try
            {
                if (customerType == "行业")
                {
                    if (followUpTimeScope == "超三个月")
                    {
                        queryList = await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "超三个月VIP")
                    {
                        queryList = await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "预约已到期")
                    {
                        queryList = await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "预约即将到期")
                    {
                        queryList = await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "全部")
                    {
                        queryList = await GetIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                }
                else
                {
                    if (followUpTimeScope == "预约已到期")
                    {
                        queryList = await GetReservationExpireIntentionCustomerListAsync(null, searchValue);
                    }
                    else if (followUpTimeScope == "预约即将到期")
                    {
                        queryList = await GetReservationWillExpireIntentionCustomerListAsync(null, searchValue);
                    }
                    else if (followUpTimeScope == "全部")
                    {
                        queryList = await GetIntentionCustomerListAsync(null, searchValue);
                    }

                }

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                customerListPagedResult = queryList.Skip(skip).Take(pageSize).ToList(); ;

                var customerUnitList = customerListPagedResult.Select(x => x.CustomerUnit).ToArray();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

                foreach (var item in customerListPagedResult)
                {
                    item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                    //查出下次缴费时间最小并且非空的数据
                    var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                    if (queeryBasicInformation != null)
                    {
                        item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                    }
                }
            }catch(Exception ex)
            {
                log.Error("GetCustomerDataList客户跟进返回客户数据异常：" + ex.Message);
            }

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = customerListPagedResult,
                records = queryList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 导出小组业务员下指定类型的客户数据列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="followUpTimeScope">跟进类型</param>
        /// <param name="searchValue">查询条件</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportCustomerDataListAsync(string[] belongingBusinessIdArray, string customerType, string followUpTimeScope, string searchValue)
        {
            StatusDto dto = new();
            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("客户名称", typeof(string));
            dt.Columns.Add("所属业务员", typeof(string));
            dt.Columns.Add("车辆数", typeof(string));
            dt.Columns.Add("最近跟进时间", typeof(string));
            dt.Columns.Add("服务最早到期时间", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));

            try
            {
                List<AppCustomerFollowUpDto> customerListPagedResult = new();

                if (customerType == "行业")
                {
                    if (followUpTimeScope == "超三个月")
                    {
                        customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "超三个月VIP")
                    {
                        customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "预约已到期")
                    {
                        customerListPagedResult = await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "预约即将到期")
                    {
                        customerListPagedResult = await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                    else if (followUpTimeScope == "全部")
                    {
                        customerListPagedResult = await GetIndustryCustomerListAsync(belongingBusinessIdArray, searchValue);
                    }
                }
                else
                {
                    if (followUpTimeScope == "预约已到期")
                    {
                        customerListPagedResult = await GetReservationExpireIntentionCustomerListAsync(null, searchValue);
                    }
                    else if (followUpTimeScope == "预约即将到期")
                    {
                        customerListPagedResult = await GetReservationWillExpireIntentionCustomerListAsync(null, searchValue);
                    }
                    else if (followUpTimeScope == "全部")
                    {
                        customerListPagedResult = await GetIntentionCustomerListAsync(null, searchValue);
                    }

                }

                var customerUnitList = customerListPagedResult.Select(x => x.CustomerUnit).ToArray();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

                foreach (var item in customerListPagedResult)
                {
                    item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                    //查出下次缴费时间最小并且非空的数据
                    var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                    if (queeryBasicInformation != null)
                    {
                        item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                    }
                }

                if (customerListPagedResult.Count > 0)
                {
                    foreach (AppCustomerFollowUpDto ve in customerListPagedResult)
                    {
                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["客户名称"] = ve.CustomerUnit;
                        row["所属业务员"] = ve.BelongingBusinessName;
                        row["车辆数"] = ve.CarNumber;
                        row["最近跟进时间"] = ve.LastFollowUpDateStr??"";
                        row["服务最早到期时间"] = ve.NextTimePayDateStr ?? "";
                        row["客户类型"] = ve.IsIntentionStr ?? "";

                        dt.Rows.Add(row);
                    }
                    var fileName = "CustomerDataDebt";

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
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = "导出失败" + ex.ToString();
                return dto;
            }
        }


        /// <summary>
        /// 获取单个业务员下指定类型待跟进跟预约已到期的客户数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateStr">时间字符串</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetAllAwaitCustomerDataList(string belongingBusinessId, string dateStr, string searchValue, string customerType, int pageIndex, int pageSize)
        {
            var endDate = DateTime.Parse(dateStr);

            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId );

            if (!string.IsNullOrEmpty(customerType))
            {
                bool isIntention = customerType == "意向";
                queryCustomerArchives = queryCustomerArchives.Where(x => x.IsIntention == isIntention);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue));
            }

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted);

            var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                         join f in queryCustomerFollowRecord
                                                         on c.Id equals f.CustomerArchivesId
                                                         into a
                                                         from dept in a.DefaultIfEmpty()
                                                         select new AppCustomerFollowUpDto
                                                         {
                                                             BelongingBusinessName = c.BelongingBusiness,
                                                             CustomerArchivesId = c.Id,
                                                             CustomerUnit = c.CustomerUnit,
                                                             IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                             ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                             ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                             LastFollowUpDate = dept.LastFollowUpDate,
                                                             LastFollowUpDateStr = dept.LastFollowUpDate == null ? "" : dept.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDateStr = dept.NextFollowUpDate == null ? "" : dept.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDate = dept.NextFollowUpDate,
                                                             NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                             IsIntention = c.IsIntention,
                                                         }).ToListAsync();

            var queryGroupByList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            //要获取的数据：1.行业客户上次跟进时间大于三个月的或者没有跟进过或者下次跟进时间到期的
            //              2.意向客户上次跟进时间大于三个月或者下次跟进时间到期的
            var queryList = queryGroupByList.Where(x => (!x.IsIntention && (x.LastFollowUpDate == null || x.LastFollowUpDate?.AddMonths(3) < DateTime.Now)) || (x.IsIntention && x.LastFollowUpDate != null && x.LastFollowUpDate?.AddMonths(3) < DateTime.Now) || (x.NextFollowUpDate != null && x.NextFollowUpDate < DateTime.Now)).ToList();
                                                        
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var querySkipList = queryList.Skip(skip).Take(pageSize).ToList();

            //获取分页的客户名称集合
            var customerUnitList = querySkipList.Select(x=>x.CustomerUnit).ToArray();

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

            foreach (var item in querySkipList)
            {
                item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                }
            }

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = querySkipList,
                records = queryList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取单个业务员下所有已跟进的客户数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateStr">时间字符串</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetAllAlreadyCustomerDataList(string belongingBusinessId, string dateStr, string searchValue, string customerType, int pageIndex, int pageSize)
        {
            var endDate = DateTime.Parse(dateStr);

            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId );

            if (!string.IsNullOrEmpty(customerType))
            {
                bool isIntention = customerType == "意向";
                queryCustomerArchives = queryCustomerArchives.Where(x => x.IsIntention == isIntention);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(searchValue));
            }

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.LastFollowUpDate >= endDate && x.LastFollowUpDate < endDate.AddMonths(1));

            var queryAppCustomerFollowUpDtoList = await (from c in queryCustomerArchives
                                                         join f in queryCustomerFollowRecord
                                                         on c.Id equals f.CustomerArchivesId
                                                         select new AppCustomerFollowUpDto
                                                         {
                                                             BelongingBusinessName = c.BelongingBusiness,
                                                             CustomerArchivesId = c.Id,
                                                             CustomerUnit = c.CustomerUnit,
                                                             IsIntentionStr = c.IsIntention == true ? "意向客户" : "已合作客户",
                                                             ContractStartDateStr = c.ContractStartDate == null ? "" : c.ContractStartDate.Value.ToString("yyyy-MM-dd"),
                                                             ContractExpireDateStr = c.ContractExpireDate == null ? "" : c.ContractExpireDate.Value.ToString("yyyy-MM-dd"),
                                                             LastFollowUpDate = f.LastFollowUpDate,
                                                             LastFollowUpDateStr = f.LastFollowUpDate == null ? "" : f.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDateStr = f.NextFollowUpDate == null ? "" : f.NextFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                             NextFollowUpDate = f.NextFollowUpDate,
                                                             NextFollowRemindTerm = c.NextFollowRemindTerm,
                                                             IsIntention = c.IsIntention,
                                                         }).ToListAsync();

            var queryGroupByList = queryAppCustomerFollowUpDtoList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First()).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var queryList = queryGroupByList.Skip(skip).Take(pageSize).ToList();

            //获取分页的客户名称集合
            var customerUnitList = queryList.Select(x => x.CustomerUnit).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

            foreach (var item in queryList)
            {
                item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                }
            }

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = queryList,
                records = queryGroupByList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }
        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<List<AppCustomerFollowUpDto>> GetCustomerUnitList(string[] belongingBusinessIdArray, string searchValue, string isIntentionStr, int pageIndex, int pageSize)
        {
            List<AppCustomerFollowUpDto> customerUnitList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            { 
                var queryCustomerUnit = _context.CustomerArchives.Where(x => !x.IsDeleted && (belongingBusinessIdArray.Contains(x.BelongingBusinessId) || x.IsIntention));

                if (searchValue.IsNotBlank())
                {
                    queryCustomerUnit = queryCustomerUnit.Where(x => x.CustomerUnit.Contains(searchValue));
                }
                if (isIntentionStr.IsNotBlank())
                {
                    var isIntention = isIntentionStr == "意向";
                    queryCustomerUnit = queryCustomerUnit.Where(x => x.IsIntention == isIntention);
                }

                if(pageIndex > 0  && pageSize > 0)
                {
                    var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                    queryCustomerUnit = queryCustomerUnit.Select(x => x).Skip(skip).Take(pageSize);
                }

                customerUnitList = await (from c in queryCustomerUnit
                                          select new AppCustomerFollowUpDto
                                          {
                                              CustomerUnit = c.CustomerUnit,
                                              CustomerArchivesId = c.Id,
                                          }).ToListAsync();
            }

            return customerUnitList;
        }

        /// <summary>
        /// 获取客户名下职称列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        public async Task<List<string>> GetProFessionalTitlesList(string customerArchivesId)
        {
            List<string> proFessionalTitlesList = new();

            if (customerArchivesId != null)
            {
                var queryCustomerContact = await _context.CustomerContact.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId).ToListAsync();

                proFessionalTitlesList = queryCustomerContact.GroupBy(x => x.ProFessionalTitles).Select(x => x.Key).ToList();

            }

            return proFessionalTitlesList;
        }

        /// <summary>
        /// 获取客户联系人列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <param name="proFessionalTitles">职称</param>
        /// <returns></returns>
        public async Task<List<AppCustomerFollowUpDto>> GetCustomerContactList(string customerArchivesId, string proFessionalTitles)
        {
            List<AppCustomerFollowUpDto> appCustomerFollowUpDtoList = new();

            if (customerArchivesId != null)
            {
                appCustomerFollowUpDtoList = await (from x in _context.CustomerContact
                                                    where !x.IsDeleted && x.CustomerArchivesId == customerArchivesId && x.ProFessionalTitles == proFessionalTitles
                                                    select new AppCustomerFollowUpDto
                                                    {
                                                        ContactPerson = x.ContactPerson,
                                                        ContactNumber = x.ContactNumber,
                                                        CustomerContactId = x.Id,
                                                    }).ToListAsync();
            }

            return appCustomerFollowUpDtoList;
        }

        /// <summary>
        /// 添加客户跟进记录
        /// </summary>
        /// <param name="apiFilters">api参数集</param>
        /// <returns></returns>
        public async Task<bool> AddFollowUpRecord(ApiFilters apiFilters)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                string customerContactId = "";
                string usersName = "";
                bool queryCustomerContactBool = false;
                var queryUsers = _context.Users.Where(x => x.Id == apiFilters.FollowUpPersonId).FirstOrDefault();
                if (queryUsers != null)
                {
                    usersName = queryUsers.RealName;
                }

                var queryCustomerContactList = _context.CustomerContact.Where(x => !x.IsDeleted && x.CustomerArchivesId == apiFilters.CustomerArchivesId && x.ProFessionalTitles == apiFilters.ProFessionalTitles).ToList();
                if (queryCustomerContactList.Count > 0) //该客户下已存在相同职称
                {
                    var queryCustomerContact = queryCustomerContactList.Where(x => x.ContactPerson == apiFilters.ContactPerson).FirstOrDefault();
                    if (queryCustomerContact != null)
                    {
                        customerContactId = queryCustomerContact.Id;
                        if (queryCustomerContact.ContactNumber != apiFilters.ContactNumber)//职称下已存在该联系人并且电话发生改变，就进行更新电话操作
                        {
                            queryCustomerContact.Updater = usersName;
                            queryCustomerContact.UpdateTime = DateTime.Now;
                            queryCustomerContact.ContactNumber = apiFilters.ContactNumber;
                            _context.CustomerContact.Update(queryCustomerContact);
                        }
                    }
                    else //职称下不存在该联系人
                    {
                        queryCustomerContactBool = true;
                    }
                }
                else //该客户下不存在该职称
                {
                    queryCustomerContactBool = true;
                }

                if (queryCustomerContactBool) //该客户下不存在该职称或者职称下不存在该联系人时就新增
                {
                    CustomerContactEntity customerContactEntity = new();
                    customerContactEntity.Init();
                    customerContactId = customerContactEntity.Id;
                    customerContactEntity.Creator = usersName;
                    customerContactEntity.CustomerArchivesId = apiFilters.CustomerArchivesId;
                    customerContactEntity.ProFessionalTitles = apiFilters.ProFessionalTitles;
                    customerContactEntity.ContactPerson = apiFilters.ContactPerson;
                    customerContactEntity.ContactNumber = apiFilters.ContactNumber;
                    //数据来源：钉钉微应用
                    customerContactEntity.DataSource = DataSourceType.DingTalk;
                    _context.CustomerContact.Add(customerContactEntity);
                }

                CustomerFollowRecordEntity customerFollowRecordEntity = new();
                customerFollowRecordEntity.Init();
                customerFollowRecordEntity.Id = apiFilters.Id;
                customerFollowRecordEntity.Creator = usersName;
                customerFollowRecordEntity.FollowUpMode = apiFilters.FollowUpMode;
                customerFollowRecordEntity.CustomerArchivesId = apiFilters.CustomerArchivesId;
                customerFollowRecordEntity.CustomerContactId = customerContactId;
                customerFollowRecordEntity.FollowUpPerson = usersName;
                customerFollowRecordEntity.FollowUpPersonId = apiFilters.FollowUpPersonId;
                customerFollowRecordEntity.CustomerName = apiFilters.CustomerUnit;
                customerFollowRecordEntity.FollowUpType = apiFilters.FollowUpType;
                customerFollowRecordEntity.LastFollowUpDate = Convert.ToDateTime(apiFilters.LastFollowUpDate);
                if (!string.IsNullOrEmpty(apiFilters.NextFollowUpDate))
                {
                    customerFollowRecordEntity.NextFollowUpDate = Convert.ToDateTime(apiFilters.NextFollowUpDate);
                }
                customerFollowRecordEntity.Address = apiFilters.Address;
                customerFollowRecordEntity.FollowUpDescription = apiFilters.FollowUpDescription;
                //数据来源：钉钉微应用
                customerFollowRecordEntity.DataSource = DataSourceType.DingTalk;
                _context.CustomerFollowRecord.Add(customerFollowRecordEntity);

                transaction.Commit();
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加个人车辆跟进记录
        /// </summary>
        /// <param name="apiFilters">api参数集</param>
        /// <returns></returns>
        public async Task<bool> AddPrivateFollowUpRecord(ApiFilters apiFilters)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == apiFilters.UserId);
            var createDateTime = DateTime.Now;
            PrivateTruckChangeContentEntity entity = new();
            entity.Id = Guid.NewGuid().ToString("N");
            entity.CreateDateTime = createDateTime;
            entity.Creator = user?.RealName;
            entity.BasicInformationId = apiFilters.BasicinformationId;
            entity.FollowUpType = apiFilters.FollowUpType;
            string modifiedContent = createDateTime.ToString("yyyy-MM-dd HH:mm:ss") + " " + user?.RealName + " " + apiFilters.ModifiedContent + Environment.NewLine;
            entity.ModifiedContent = modifiedContent;
            await _context.PrivateTruckChangeContent.AddAsync(entity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取跟进记录列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <param name="belongingBusinessId">所属业务员id</param>
        /// <param name="followUpMode">跟进模式</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetFollowupList(string customerArchivesId, string belongingBusinessId, string followUpMode, int pageIndex, int pageSize)
        {
            List<AppCustomerFollowUpDto> appCustomerFollowUpDtoList = new();

            if (customerArchivesId != null)
            {
                var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId);
                if (followUpMode.IsNotBlank())
                {
                    queryCustomerFollowRecord = queryCustomerFollowRecord.Where(x => x.FollowUpMode == followUpMode);
                }
                if (belongingBusinessId.IsNotBlank())
                {
                    queryCustomerFollowRecord = queryCustomerFollowRecord.Where(x => x.FollowUpPersonId == belongingBusinessId);
                }
                queryCustomerFollowRecord = queryCustomerFollowRecord.OrderByDescending(x => x.LastFollowUpDate);

                var queryCustomerContact = _context.CustomerContact.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId);

                appCustomerFollowUpDtoList = await (from c in queryCustomerFollowRecord
                                                    join f in queryCustomerContact
                                                    on c.CustomerContactId equals f.Id
                                                    into a
                                                    from dept in a.DefaultIfEmpty()
                                                    select new AppCustomerFollowUpDto
                                                    {
                                                        LastFollowUpDateStr = c.LastFollowUpDate == null ? "" : c.LastFollowUpDate.Value.ToString("yyyy-MM-dd"),
                                                        FollowUpMode = c.FollowUpMode,
                                                        FollowUpType = c.FollowUpType,
                                                        FollowUpDescription = c.FollowUpDescription,
                                                        FollowUpPerson = c.FollowUpPerson,
                                                        Address = c.Address,
                                                        ContactPerson = dept.ContactPerson,
                                                        ProFessionalTitles = dept.ProFessionalTitles,
                                                        ContactNumber = dept.ContactNumber,
                                                    }).ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = appCustomerFollowUpDtoList.Select(x => x).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = appCustomerFollowUpDtoList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取客户档案数据
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        public async Task<CustomerArchivesDto> GetCustomerArchives(string customerArchivesId)
        {
            CustomerArchivesDto customerArchivesDto = new();

            if (customerArchivesId != null)
            {
                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == customerArchivesId);

                customerArchivesDto = _mapper.Map<CustomerArchivesEntity, CustomerArchivesDto>(queryCustomerArchives);
                customerArchivesDto.IsIntentionStr = customerArchivesDto.IsIntention ? "意向客户" : "已合作客户";
                customerArchivesDto.CustomerLevelStr = customerArchivesDto.CustomerLevel == 0 ? "普通客户" : "VIP客户";
            }

            return customerArchivesDto;
        }

        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetCarMessage(string customerUnit, int pageIndex, int pageSize)
        {
            List<BasicInformationEntity> basicInformationEntityList = new();

            if (customerUnit != null)
            {
                basicInformationEntityList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit && x.CarType == "行业车" && x.UseState != "退网").ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = basicInformationEntityList.Select(x => new AppCustomerFollowUpDto
            {
                CarNum = x.CarNum,
                NextTimePayDateStr = x.NextTimePayDate?.ToString("yyyy-MM-dd"),
                Money = x.ServiceFee.ToString(),
            }).Skip(skip).Take(pageSize).ToList();

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect,
                records = basicInformationEntityList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取回款记录列表
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetCollectMoneyRecordingList(string customerUnit, int pageIndex, int pageSize)
        {

            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(it => it.CostomerUnit == customerUnit && it.CarType == "行业车").ToListAsync();

            var queryRecordEntryIndustry = _context.RecordEntryIndustry.Where(x => x.CostomerUnit == customerUnit).OrderByDescending(x => x.EntryDate);

            // 对数据进行分组，得到入账总金额
            var queryEntryAmounts = from r in queryRecordEntryFoundationList
                                    group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                    select new
                                    {
                                        grp.Key.IndustryCustomerAccountId,
                                        grp.Key.CostType,
                                        grp.Key.CostomerUnit,
                                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                                    };

            //分页
            var queryList = await queryRecordEntryIndustry.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CostType = x.CostType,
                EntryAmounts = x.EntryAmounts,
                EntryDateStr = x.EntryDate == null ? null : x.EntryDate.Value.ToString("yyyy-MM-dd"),
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
            }).PagingAsync(pageIndex, pageSize);

            //循环集合，依次给数据赋值入账总金额
            foreach (var item in queryList.rows)
            {
                item.EntryAmounts = queryEntryAmounts.FirstOrDefault(a => a.CostomerUnit == item.CostomerUnit && a.IndustryCustomerAccountId == item.IndustryCustomerAccountId && a.CostType == item.CostType).EntryAmounts;
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList.rows,
                records = queryRecordEntryIndustry.Count(),
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取客户用户列表列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserDto>> GetUsersListAsync()
        {
            var userDtoList = await (from u in _context.Users
                                     where !u.IsDeleted
                                     select new UserDto
                                     {
                                         Id = u.Id,
                                         RealName = u.RealName,
                                     }).ToListAsync();
          
            return userDtoList;
        }

        /// <summary>
        /// 添加客户
        /// </summary>
        /// <param name="apiFilters">api参数集</param>
        /// <returns></returns>
        public async Task<bool> AddCustomerArchives(ApiFilters apiFilters)
        {
            var queryUser =await _context.Users.Where(x => x.Id == apiFilters.UserId).FirstOrDefaultAsync();
            var userName = "";
            if(queryUser != null)
            {
                userName = queryUser.RealName;
            }

            //判断客户名称是否已经存在客户档案里边了
            var customerArchives =await _context.CustomerArchives.Where(x => x.CustomerUnit == apiFilters.CustomerUnit && !x.IsDeleted).FirstOrDefaultAsync();

            if (customerArchives == null)
            {
                CustomerArchivesEntity customerArchivesEntity = new();
                customerArchivesEntity.Init();
                customerArchivesEntity.Id = apiFilters.Id;
                customerArchivesEntity.Creator = userName;
                customerArchivesEntity.CustomerUnit = apiFilters.CustomerUnit;
                customerArchivesEntity.MemberShipGroup = apiFilters.MemberShipGroup;
                customerArchivesEntity.CustomerType = apiFilters.CustomerType;
                customerArchivesEntity.Principal = apiFilters.Principal;
                customerArchivesEntity.PrincipalPhone = apiFilters.PrincipalPhone;
                customerArchivesEntity.PrincipalDuty = apiFilters.PrincipalDuty;
                customerArchivesEntity.FirstSignerId = apiFilters.FirstSignerId;
                customerArchivesEntity.FirstSigner = apiFilters.FirstSigner;
                customerArchivesEntity.BelongingBusinessId = apiFilters.BelongingBusinessId;
                customerArchivesEntity.BelongingBusiness = apiFilters.BelongingBusiness;
                customerArchivesEntity.Address = apiFilters.Address;
                customerArchivesEntity.FirstSigningTime = apiFilters.FirstSigningTime.IsNotBlank() ? Convert.ToDateTime(apiFilters.FirstSigningTime) : null;
                customerArchivesEntity.ContractStartDate = apiFilters.ContractStartDate.IsNotBlank() ? Convert.ToDateTime(apiFilters.ContractStartDate) : null;
                customerArchivesEntity.ContractExpireDate = apiFilters.ContractExpireDate.IsNotBlank() ? Convert.ToDateTime(apiFilters.ContractExpireDate) : null;
                customerArchivesEntity.IsIntention = apiFilters.IsIntention == "意向客户";
                customerArchivesEntity.CustomerLevel = apiFilters.CustomerLevel == "普通客户" ? 0 : 1;
                customerArchivesEntity.NextFollowRemindTerm = apiFilters.NextFollowRemindTerm.IsNotBlank() ? Convert.ToInt32(apiFilters.NextFollowRemindTerm) : 5;
                customerArchivesEntity.DataSource = DataSourceType.DingTalk;

                _context.CustomerArchives.Add(customerArchivesEntity);
            }

            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 返回该客户名称是否已经存在客户档案里面了
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        public async Task<bool> GetIsAlreadyAlreadyCustomerUnit(string customerUnit)
        {
            var isAlreadyAlreadyCustomerUnit = false;

            if (!string.IsNullOrWhiteSpace(customerUnit))
            {
                var customerArchives =await _context.CustomerArchives.Where(x => x.CustomerUnit == customerUnit && !x.IsDeleted).FirstOrDefaultAsync();
                if (customerArchives == null)
                {
                    isAlreadyAlreadyCustomerUnit = true;
                }
            }

            return isAlreadyAlreadyCustomerUnit;
        }

        public async Task<AppCustomerFollowUpDto> GetBasicInformationDataByIdAsync(string id)
        {
            AppCustomerFollowUpDto dto = new();

            var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            dto.CarNum = basicInformation.CarNum;
            dto.TerminalID = basicInformation.TerminalID;
            dto.ContactMode = basicInformation.ContactMode;

            return dto;
        }
    }
}
