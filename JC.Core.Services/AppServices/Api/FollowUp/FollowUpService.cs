using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.FollowUp
{
    public class FollowUpService : IFollowUpService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        public FollowUpService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 获取行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //获取行业客户数量

            count = (await GetIndustryCustomerListAsync(belongingBusinessIdArray,"", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取行业客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="searchValue">过滤条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                customerArchivesList = customerArchivesList.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //获取行业客户数量

            count = (await GetIntentionCustomerListAsync(belongingBusinessIdArray,"", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取意向客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <param name="searchValue">过滤条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetIntentionCustomerListAsync(string[] belongingBusinessIdArray,string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                customerArchivesList = customerArchivesList.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //超过三个月待跟进的行业客户数量

            count = (await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray,"", pageIndex, pageSize)).records;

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
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(string[] belongingBusinessIdArray,string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null)
                    {
                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                    else
                    {
                        customerArchivesList.Add(item);
                    }
                }

            }
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //超过三个月待跟进的行业Vip客户数量

            count = (await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, "", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && x.CustomerLevel == 1 && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null)
                    {

                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                    else
                    {
                        customerArchivesList.Add(item);
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取预约到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //预约到期的行业客户数量

            count = (await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray,"", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null)
                    {
                        if (queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIndustryCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //预约到期的行业客户数量

            count = (await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, "", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationWillExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null && item.NextFollowRemindTerm > 0)
                    {
                        if (queryCustomerFollowRecord.NextFollowUpDate >= DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddDays(-item.NextFollowRemindTerm) <= DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取预约到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //预约到期的意向客户数量

            count = (await GetReservationExpireIntentionCustomerListAsync(belongingBusinessIdArray, "", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null) //下次跟进时间小于当前时间的意向客户数据
                    {
                        if (queryCustomerFollowRecord.NextFollowUpDate != null && queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }


        /// <summary>
        /// 获取预约即将到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIntentionCustomerCount(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            int count = 0; //预约到期的意向客户数量

            count = (await GetReservationWillExpireIntentionCustomerListAsync(belongingBusinessIdArray, "", pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationWillExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, string searchValue, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue) || x.BelongingBusiness.Contains(searchValue)).ToList();
                }

                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
                var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                    if (queryCustomerFollowRecord != null && item.NextFollowRemindTerm > 0)
                    {
                        if (queryCustomerFollowRecord.NextFollowUpDate >= DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddDays(-item.NextFollowRemindTerm) <= DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = customerArchivesList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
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
        private async Task<List<CustomerArchivesEntity>> GetMoreThanTrimesterAllWaitFollowUpIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();
            var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
            var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

            foreach (var item in queryCustomerArchivesListAsync)
            {
                var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                if (queryCustomerFollowRecord != null)
                {
                    if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) < DateTime.Now)
                    {
                        customerArchivesList.Add(item);
                    }
                }
                else if (!isIntention)
                {
                    customerArchivesList.Add(item);
                }
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 返回业务员下全部预约已到期并且上次跟进时间未超过三个月的行业或者意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员id数组</param>
        /// <param name="isIntention">是否意向</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetAllReservationExpireIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();
            var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
            var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

            foreach (var item in queryCustomerArchivesListAsync)
            {
                var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                if (queryCustomerFollowRecord != null)
                {
                    if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) >= DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                    {
                        customerArchivesList.Add(item);
                    }
                }
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 返回业务员下当前月份已跟进的行业或者意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员id数组</param>
        /// <param name="isIntention">是否意向</param>
        /// <param name="endDate">当前月份</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetCurrentMonthAlReadyFollowUpIndustryOrIntentionCustomerListAsync(string[] belongingBusinessIdArray, bool isIntention, DateTime endDate)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();
            var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention == isIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
            var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

            foreach (var item in queryCustomerArchivesListAsync)
            {
                var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id && x.LastFollowUpDate >= endDate && x.LastFollowUpDate < endDate.AddMonths(1)).FirstOrDefault();

                if (queryCustomerFollowRecord != null)
                {
                    customerArchivesList.Add(item);

                }
            }
            return customerArchivesList;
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
            PagedResult<AppCustomerFollowUpDto> customerListPagedResult = new PagedResult<AppCustomerFollowUpDto>();
            List<string> customerUnitList = new();

            if (customerType == "行业")
            {
                if (followUpTimeScope == "超三个月")
                {
                    customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray,searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "超三个月VIP")
                {
                    customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "预约已到期")
                {
                    customerListPagedResult = await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "预约即将到期")
                {
                    customerListPagedResult = await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "全部")
                {
                    customerListPagedResult = await GetIndustryCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
            }
            else
            {
                if (followUpTimeScope == "预约已到期")
                {
                    customerListPagedResult = await GetReservationExpireIntentionCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "预约即将到期")
                {
                    customerListPagedResult = await GetReservationWillExpireIntentionCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }
                else if (followUpTimeScope == "全部")
                {
                    customerListPagedResult = await GetIntentionCustomerListAsync(belongingBusinessIdArray, searchValue, pageIndex, pageSize);
                }

            }

            //获取分页的客户名称集合
            foreach (var item in customerListPagedResult.rows)
            {
                customerUnitList.Add(item.CustomerUnit);
            }

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit)).ToListAsync();

            var queryCustomerFollowRecordList = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();

            foreach (var item in customerListPagedResult.rows)
            {
                item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                }

                //查出上次跟进时间最大的数据
                var queeryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.CustomerArchivesId).OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();
                if (queeryCustomerFollowRecord != null)
                {
                    item.LastFollowUpDateStr = queeryCustomerFollowRecord.LastFollowUpDate?.ToString("yyyy-MM-dd");
                    item.LastFollowUpDate = queeryCustomerFollowRecord.LastFollowUpDate;
                    item.NextFollowUpDateStr = queeryCustomerFollowRecord.NextFollowUpDate?.ToString("yyyy-MM-dd");
                }
            }

            customerListPagedResult.rows = customerListPagedResult.rows.OrderByDescending(x => x.LastFollowUpDate).ToList();

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = customerListPagedResult.rows,
                records = customerListPagedResult.records,
                page = pageIndex,
                pagesize = pageSize,
            };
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
            List<CustomerArchivesEntity> customerArchivesList = new();
            List<string> customerUnitList = new();
            var endDate = DateTime.Parse(dateStr);

            var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId ).ToListAsync();

            if (!string.IsNullOrEmpty(customerType))
            {
                bool isIntention = customerType == "意向";
                queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.IsIntention == isIntention).ToList();
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue)).ToList();
            }

            var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
            var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

            foreach (var item in queryCustomerArchivesListAsync)
            {
                var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                if (queryCustomerFollowRecord != null)
                {
                    //要获取的数据：1.没有跟进记录的客户数据(非意向客户)
                    //              2.超过三个月未跟进的客户数据
                    //              3.预约已到期并且上次跟进时间未超过三个月的客户数据
                    if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) < DateTime.Now)
                    {
                        customerArchivesList.Add(item);

                    }
                    else if (queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                    {
                        customerArchivesList.Add(item);
                    }
                }
                else if (item.IsIntention == false)
                {
                    customerArchivesList.Add(item);
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize).ToList();

            //获取分页的客户名称集合
            foreach (var item in appCustomerFollowUpDtoSelect)
            {
                customerUnitList.Add(item.CustomerUnit);
            }

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit)).ToListAsync();

            foreach (var item in appCustomerFollowUpDtoSelect)
            {
                item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                }

                //查出上次跟进时间最大的数据
                var queeryCustomerFollowRecord = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.CustomerArchivesId).OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();
                if (queeryCustomerFollowRecord != null)
                {
                    item.LastFollowUpDateStr = queeryCustomerFollowRecord.LastFollowUpDate?.ToString("yyyy-MM-dd");
                    item.LastFollowUpDate = queeryCustomerFollowRecord.LastFollowUpDate;
                    item.NextFollowUpDateStr = queeryCustomerFollowRecord.NextFollowUpDate?.ToString("yyyy-MM-dd"); ;
                }
            }

            appCustomerFollowUpDtoSelect = appCustomerFollowUpDtoSelect.OrderByDescending(x => x.LastFollowUpDate).ToList();

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect,
                records = customerArchivesList.Count,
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
            List<CustomerArchivesEntity> customerArchivesList = new();
            List<string> customerUnitList = new();
            var endDate = DateTime.Parse(dateStr);

            var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.BelongingBusinessId == belongingBusinessId ).ToListAsync();

            if (!string.IsNullOrEmpty(customerType))
            {
                bool isIntention = customerType == "意向";
                queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.IsIntention == isIntention).ToList();
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryCustomerArchivesListAsync = queryCustomerArchivesListAsync.Where(x => x.CustomerUnit.Contains(searchValue)).ToList();
            }

            var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted).ToListAsync();
            var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerArchivesId).Select(x => x.First());

            foreach (var item in queryCustomerArchivesListAsync)
            {
                var queryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).FirstOrDefault();

                if (queryCustomerFollowRecord != null)
                {
                    //要获取的数据：1.当月有跟进记录的客户数据
                    if (queryCustomerFollowRecord.LastFollowUpDate >= endDate && queryCustomerFollowRecord.LastFollowUpDate < endDate.AddMonths(1))
                    {
                        customerArchivesList.Add(item);
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                BelongingBusinessName = x.BelongingBusiness,
                CustomerArchivesId = x.Id,
                CustomerUnit = x.CustomerUnit,
                IsIntentionStr = x.IsIntention == true ? "意向客户" : "行业客户",
            }).Skip(skip).Take(pageSize).ToList();

            //获取分页的客户名称集合
            foreach (var item in appCustomerFollowUpDtoSelect)
            {
                customerUnitList.Add(item.CustomerUnit);
            }

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && customerUnitList.Contains(x.CostomerUnit)).ToListAsync();

            foreach (var item in appCustomerFollowUpDtoSelect)
            {
                item.CarNumber = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                }

                //查出上次跟进时间最大的数据
                var queeryCustomerFollowRecord = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.CustomerArchivesId).OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();
                if (queeryCustomerFollowRecord != null)
                {
                    item.LastFollowUpDateStr = queeryCustomerFollowRecord.LastFollowUpDate?.ToString("yyyy-MM-dd");
                    item.LastFollowUpDate = queeryCustomerFollowRecord.LastFollowUpDate;
                    item.NextFollowUpDateStr = queeryCustomerFollowRecord.NextFollowUpDate?.ToString("yyyy-MM-dd"); ;
                }
            }

            appCustomerFollowUpDtoSelect = appCustomerFollowUpDtoSelect.OrderByDescending(x => x.LastFollowUpDate).ToList();

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect,
                records = customerArchivesList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }
        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        public async Task<List<AppCustomerFollowUpDto>> GetCustomerUnitList(string[] belongingBusinessIdArray)
        {
            List<AppCustomerFollowUpDto> customerUnitList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchives = await _context.CustomerArchives.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                foreach (var item in queryCustomerArchives)
                {
                    AppCustomerFollowUpDto appCustomerFollowUpDto = new();
                    appCustomerFollowUpDto.CustomerUnit = item.CustomerUnit;
                    appCustomerFollowUpDto.CustomerArchivesId = item.Id;
                    customerUnitList.Add(appCustomerFollowUpDto);
                }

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
                var queryCustomerContact = await _context.CustomerContact.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId && x.ProFessionalTitles == proFessionalTitles).ToListAsync();

                appCustomerFollowUpDtoList = queryCustomerContact.Select(x => new AppCustomerFollowUpDto
                {
                    CustomerContactId = x.Id,
                    ContactPerson = x.ContactPerson,
                    ContactNumber = x.ContactNumber,
                }).ToList();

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
        /// 获取跟进记录列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetFollowupList(string customerArchivesId, int pageIndex, int pageSize)
        {
            List<AppCustomerFollowUpDto> appCustomerFollowUpDtoList = new();

            if (customerArchivesId != null)
            {
                var queryCustomerFollowRecordList = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId).OrderByDescending(x => x.LastFollowUpDate).ToListAsync();
                var queryCustomerContactList = await _context.CustomerContact.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId).ToListAsync();
                foreach (var item in queryCustomerFollowRecordList)
                {
                    AppCustomerFollowUpDto appCustomerFollowUpDto = new();
                    appCustomerFollowUpDto.LastFollowUpDateStr = item.LastFollowUpDate?.ToString("yyyy-MM-dd");
                    appCustomerFollowUpDto.FollowUpType = item.FollowUpType;
                    appCustomerFollowUpDto.FollowUpDescription = item.FollowUpDescription;
                    var queryCustomerContact = queryCustomerContactList.Where(x => x.Id == item.CustomerContactId).FirstOrDefault();
                    if (queryCustomerContact != null)
                    {
                        appCustomerFollowUpDto.ContactPerson = queryCustomerContact.ContactPerson;
                        appCustomerFollowUpDto.ProFessionalTitles = queryCustomerContact.ProFessionalTitles;
                    }
                    appCustomerFollowUpDto.FollowUpPerson = item.FollowUpPerson;
                    appCustomerFollowUpDto.Address = item.Address;
                    appCustomerFollowUpDtoList.Add(appCustomerFollowUpDto);
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = appCustomerFollowUpDtoList.Select(x => x).Skip(skip).Take(pageSize);

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = appCustomerFollowUpDtoList.Count(),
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
            CustomerArchivesEntity customerArchivesEntity = new();
            CustomerArchivesDto customerArchivesDto = new();

            if (customerArchivesId != null)
            {
                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.Id == customerArchivesId).ToListAsync();
                customerArchivesEntity = queryCustomerArchivesList.FirstOrDefault();
                customerArchivesDto = _mapper.Map<CustomerArchivesEntity, CustomerArchivesDto>(customerArchivesEntity);
                customerArchivesDto.IsIntentionStr = customerArchivesDto.IsIntention ? "意向客户" : "行业客户";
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
                basicInformationEntityList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit && x.CarType == "行业车").ToListAsync();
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
                records = basicInformationEntityList.Count(),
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
            List<UserDto> userDtoList = new();

            var queryUsersLIst =await _context.Users.Where(x => !x.IsDeleted).ToListAsync();

            foreach (var item in queryUsersLIst)
            {
                UserDto userDto = new();
                userDto.Id = item.Id;
                userDto.RealName = item.RealName;
                userDtoList.Add(userDto);
            }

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
                customerArchivesEntity.FirstSigningTime = Convert.ToDateTime(apiFilters.FirstSigningTime);
                customerArchivesEntity.IsIntention = apiFilters.IsIntention == "意向客户";
                customerArchivesEntity.CustomerLevel = apiFilters.CustomerLevel == "普通客户" ? 0 : 1;
                customerArchivesEntity.NextFollowRemindTerm = Convert.ToInt32(apiFilters.NextFollowRemindTerm);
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
    }
}
