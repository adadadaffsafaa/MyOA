using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Models.AppDto;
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

        public FollowUpService(MySQLContext context)
        {
            _context = context;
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

            count = (await GetIndustryCustomerListAsync( belongingBusinessIdArray, pageIndex, pageSize)).records;
            
            return count;
        }

        /// <summary>
        /// 获取行业客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetIndustryCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetIntentionCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取意向客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetIntentionCustomerListAsync( string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();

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
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && x.CustomerLevel == 1 && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();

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
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationWillExpireIndustryCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddDays(-item.NextFollowRemindTerm) < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetReservationExpireIntentionCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0) //下次跟进时间小于当前时间的意向客户数据
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                    else //不存在跟进记录的意向客户数据
                    {
                        customerArchivesList.Add(item);
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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

            count = (await GetReservationWillExpireIntentionCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize)).records;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        private async Task<PagedResult<AppCustomerFollowUpDto>> GetReservationWillExpireIntentionCustomerListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<CustomerArchivesEntity> customerArchivesList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList  = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.LastFollowUpDate.Value.AddMonths(3) > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddDays(-item.NextFollowRemindTerm) < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = customerArchivesList.Select(x => new AppCustomerFollowUpDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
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
        /// 获取客户数据列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerType">客户类型</param>
        /// <param name="followUpType">跟进类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCustomerFollowUpDto>> GetCustomerDataList(string[] belongingBusinessIdArray, string customerType, string followUpType, int pageIndex, int pageSize)
        {
            PagedResult<AppCustomerFollowUpDto> customerListPagedResult =new PagedResult<AppCustomerFollowUpDto>();

            if (customerType == "行业")
            {
                if (followUpType == "超三个月")
                {
                    customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }else if (followUpType == "超三个月VIP")
                {
                    customerListPagedResult = await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }
                else if (followUpType == "预约已到期")
                {
                    customerListPagedResult = await GetReservationExpireIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }
                else if (followUpType == "预约即将到期")
                {
                    customerListPagedResult = await GetReservationWillExpireIndustryCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }
            }
            else
            {
                if (followUpType == "预约已到期")
                {
                    customerListPagedResult = await GetReservationExpireIntentionCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }
                else if (followUpType == "预约即将到期")
                {
                    customerListPagedResult = await GetReservationWillExpireIntentionCustomerListAsync(belongingBusinessIdArray, pageIndex, pageSize);
                }
            }

            var queryBasicInformationList = _context.BasicInformation.Where(x => x.CarType == "行业车" && !x.IsDeleted).ToList();
            var queryCustomerFollowRecordList = _context.CustomerFollowRecord.Where(x =>!x.IsDeleted).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in customerListPagedResult.rows)
            {
                item.CarNum = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Count();

                //查出下次缴费时间最小并且非空的数据
                var queeryBasicInformation = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit && x.NextTimePayDate != null ).OrderBy(x=>x.NextTimePayDate).FirstOrDefault();
                if (queeryBasicInformation != null)
                {
                    item.NextTimePayDateStr = queeryBasicInformation.NextTimePayDate.Value.ToString("yyyy-MM-dd"); 
                }

                //查出上次跟进时间最大的数据
                var queeryCustomerFollowRecord = queryCustomerFollowRecordList.Where(x => x.CustomerArchivesId == item.Id).OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault();
                if (queeryCustomerFollowRecord != null)
                {
                    item.LastFollowUpDateStr = queeryCustomerFollowRecord.LastFollowUpDate.Value.ToString("yyyy-MM-dd");
                }
            }

            return new PagedResult<AppCustomerFollowUpDto>
            {
                rows = customerListPagedResult.rows,
                records = customerListPagedResult.records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }
    }
}
