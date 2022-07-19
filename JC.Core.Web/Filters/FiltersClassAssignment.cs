using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Filters;
using JC.CoreInterfaces;
using System;
using System.Threading.Tasks;

namespace JC.Core.Web.Filters
{
    public static class FiltersClassAssignment
    {
        /// <summary>
        /// 赋值业务员Id数组
        /// </summary>
        /// <param name="userId">当前登录的用户ID</param>
        /// <param name="flag">是否拥有查看财务所有 true表示拥有 false则表示不拥有</param>
        /// <param name="groupId">组ID数组</param>
        /// <returns></returns>
        public static async Task<BusinessIdArrayFilters> SetBusinessIdArray(IUserService userService, string userId, bool flag, string[] groupId)
        {
            BusinessIdArrayFilters businessIdArrayFilters = new BusinessIdArrayFilters();
            if (!flag)
            {
                if (groupId == null)
                {
                    string[] userIdArr = new string[1];
                    userIdArr[0] = userId;
                    businessIdArrayFilters.BusinessIdArray = userIdArr;
                }
                else
                {
                    businessIdArrayFilters.BusinessIdArray = await userService.FindGroupUsersByUserId(userId).ConfigureAwait(false);
                }
            }

            return businessIdArrayFilters;
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <param name="filters">批量查询过滤类</param>
        public static void BatchQueryFilters(BatchQueryFilters filters)
        {
            if (!string.IsNullOrEmpty(filters.Separator) && !string.IsNullOrEmpty(filters.Content))
            {
                var field = filters.Field;
                var separator = filters.Separator;
                var content = filters.Content;
                if (field == "车牌")
                {
                    content = content.Substring(1, content.Length - 1);
                    string[] sArray = content.Split(separator);
                    filters.CarNumArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.CarNumArray[i] = separator + sArray[i];
                    }
                }
                else
                {
                    int n = Convert.ToInt32(separator);
                    if (n > 0)
                        filters.TerminalIDArray = (string[])StringExtension.GetSeparateSubString(content, n).ToArray(typeof(string));
                }
            }
        }

        /// <summary>
        /// 行业客户信息车辆明细批量查询
        /// </summary>
        /// <param name="filters">批量查询过滤类</param>
        public static void BatchIndustryCustomerFilters(BatchQueryFilters filters)
        {
            if (!string.IsNullOrEmpty(filters.Separator) && !string.IsNullOrEmpty(filters.Content))
            {
                var field = filters.Field;
                var separator = filters.Separator;
                var content = filters.Content;
                if (field == "车牌号")
                {
                    string[] sArray = content.Split(separator);
                    filters.CarNumArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.CarNumArray[i] = sArray[i];
                    }
                }
                else if (field == "车载号")
                {
                    string[] sArray = content.Split(separator);
                    filters.TerminalIDArray = new string[sArray.Length];
                    for (int i = 0; i < sArray.Length; i++)
                    {
                        filters.TerminalIDArray[i] = sArray[i];
                    }
                }
            }
        }

        /// <summary>
        /// 赋值所属业务员Id数组
        /// </summary>
        /// <param name="userId">当前登录的用户ID</param>
        /// <param name="flag">是否拥有查看财务所有 true表示拥有 false则表示不拥有</param>
        /// <param name="groupId">组ID数组</param>
        /// <returns></returns>
        public static async Task<BelongingBusinessIdArrayFilters> SetBelongingBusinessIdArray(IUserService userService, string userId, bool flag, string[] groupId)
        {
            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = new BelongingBusinessIdArrayFilters();
            if (!flag)
            {
                if (groupId == null)
                {
                    string[] userIdArr = new string[1];
                    userIdArr[0] = userId;
                    belongingbusinessIdArrayFilters.BelongingBusinessIdArray = userIdArr;
                }
                else
                {
                    belongingbusinessIdArrayFilters.BelongingBusinessIdArray = await userService.FindGroupUsersByUserId(userId).ConfigureAwait(false);
                }
            }

            return belongingbusinessIdArrayFilters;
        }
    }
}
