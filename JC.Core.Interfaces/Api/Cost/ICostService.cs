using JC.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.Cost
{
    public interface ICostService
    {
        /// <summary>
        /// 获取选定月份近三月的安装未回款
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetLastThreeMonthsInstallUnCollectedAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月的安装未回款车辆总数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetCarNumberWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetMoreThanThreeMonthsInstallUnCollectedAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆总数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetCarNumberThreeMonthsAgoAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份该月到期服务费的总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetTotalServiceFreeCurrentMothsAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份该月服务费到期的客户总数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetCustomerNumberThisMonthAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetTotalServiceFeeAfterThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetCustomerNumberAfterThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费超期未缴费的总金额
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetTotalServiceFeeExpireAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费超期未缴费的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<int> GetExpireCustomerNumberAsync(string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<decimal> GetPaymentCollectedAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期与安装费未回款数量
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <param name="costType"></param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationInThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string carNum);

        /// <summary>
        /// 根据传入ID和费用类型获取车辆信息
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetCarInformationAsync(string costType, string id);

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationWithinThisMonthByCustomerUnitAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string costomerUnit);

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationWithinThisCustomerUnitAsync(string costType, string costomerUnit);

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCarInformationWithinThisCustomerAsync(string dateStr, string costType, string costomerUnit);

        /// <summary>
        /// 获取近三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum);

        /// <summary>
        /// 获取超三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum);

        /// <summary>
        /// 获取本月服务费超期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string carNum);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum);

        /// <summary>
        /// 获取服务费已超期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCarInformationAsync(string[] belongingBusinessIdArray, string carNum);

        /// <summary>
        /// 获取选定日期安装未回款近三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit);

        /// <summary>
        /// 获取选定日期安装未回款超三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit);


        /// <summary>
        /// 获取选定日期该月服务费到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit);

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCarInformationByCustomerAsync(string[] belongingBusinessIdArray, string costomerUnit);

        /// <summary>
        /// 根据传入ID获取该安装未回款的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetExpireInstallFeeCarDetailAsync(string id);

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<AppCarCostInformationDto> GetExpireServiceFeeCarDetailAsync(string id);

        /// <summary>
        /// 获取该客户名下新装入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireInstallFeeCarDetailWithinThisCustomerAsync(string costomerUnit);

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarDetailWithinThisCustomerAsync(string costomerUnit);

        /// <summary>
        /// 获取客户名下近三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCarNumberWithinThreeMonthsByCustomerAsync(string dateStr, string costomerUnit);

        /// <summary>
        /// 获取客户名下超三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCarNumberThreeMonthsAgoByCustomerAsync(string dateStr, string costomerUnit);

        /// <summary>
        /// 获取客户名下该月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireTotalServiceFreeCurrentMothsByCustomerAsync(string dateStr, string costomerUnit);

        /// <summary>
        /// 获取客户名下近三月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCustomerNumberAfterThreeMonthsByCustomerAsync(string dateStr, string costomerUnit);

        /// <summary>
        /// 获取客户名下截止当前时间，服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        Task<List<AppCarCostInformationDto>> GetExpireCustomerNumberByCustomerAsync(string dateStr, string costomerUnit);
    }
}
