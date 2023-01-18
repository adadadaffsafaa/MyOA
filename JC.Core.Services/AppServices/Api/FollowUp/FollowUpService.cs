using JC.Core.Data;
using JC.Core.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        /// <returns></returns>
        public async Task<int> GetIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //获取行业客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetIndustryCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取行业客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetIndustryCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 获取意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //获取行业客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetIntentionCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取意向客户的数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetIntentionCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                customerArchivesList = await _context.CustomerArchives.Where(x => x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>s
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //超过三个月待跟进的行业客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetMoreThanTrimesterWaitFollowUpIndustryCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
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
            return customerArchivesList;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //超过三个月待跟进的行业Vip客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业Vip客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsIntention && x.CustomerLevel == 1 && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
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
            return customerArchivesList;
        }

        /// <summary>
        /// 获取预约到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //预约到期的行业客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetReservationExpireIndustryCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取预约到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetReservationExpireIndustryCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIndustryCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //预约到期的行业客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetReservationWillExpireIndustryCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetReservationWillExpireIndustryCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList,string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => !x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.NextFollowUpDate > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddMonths(item.NextFollowRemindTerm) > DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }
            return customerArchivesList;
        }

        /// <summary>
        /// 获取预约到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationExpireIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //预约到期的意向客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetReservationExpireIntentionCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取预约到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetReservationExpireIntentionCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.NextFollowUpDate < DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }
            return customerArchivesList;
        }


        /// <summary>
        /// 获取预约即将到期的意向客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetReservationWillExpireIntentionCustomerCount(string[] belongingBusinessIdArray)
        {
            int count = 0; //预约到期的意向客户数量

            List<CustomerArchivesEntity> customerArchivesList = new();

            customerArchivesList = await GetReservationWillExpireIntentionCustomerListAsync(customerArchivesList, belongingBusinessIdArray);

            if (customerArchivesList.Count > 0)
                count = customerArchivesList.Count;

            return count;
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesList">初始化客户档案列表</param>
        /// <returns></returns>
        private async Task<List<CustomerArchivesEntity>> GetReservationWillExpireIntentionCustomerListAsync(List<CustomerArchivesEntity> customerArchivesList, string[] belongingBusinessIdArray)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryCustomerArchivesListAsync = await _context.CustomerArchives.Where(x => x.IsIntention && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var queryCustomerFollowRecordListAsync = await _context.CustomerFollowRecord.Where(x=>!x.IsDeleted).ToListAsync();

                foreach (var item in queryCustomerArchivesListAsync)
                {
                    var queryCustomerFollowRecordList  = queryCustomerFollowRecordListAsync.Where(x => x.CustomerArchivesId == item.Id).ToList();

                    if (queryCustomerFollowRecordList.Count > 0)
                    {
                        var queryCustomerFollowRecord = queryCustomerFollowRecordList.OrderByDescending(x => x.NextFollowUpDate).FirstOrDefault();

                        if (queryCustomerFollowRecord.NextFollowUpDate > DateTime.Now && queryCustomerFollowRecord.NextFollowUpDate.Value.AddMonths(item.NextFollowRemindTerm) > DateTime.Now)
                        {
                            customerArchivesList.Add(item);
                        }
                    }
                }
            }
            return customerArchivesList;
        }
    }
}
