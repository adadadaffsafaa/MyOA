using System;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.DailySummary
{
    /// <summary>
    /// 每日汇总服务接口
    /// </summary>
    public interface IDailySummaryService
    {
        /// <summary>
        /// 添加安装完成记录到汇总
        /// </summary>
        /// <param name="bussinessName">业务员姓名</param>
        /// <param name="bussinessId">业务员ID</param>
        /// <param name="bussinessDUserId">业务员钉钉ID</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="equipmentID">车载号</param>
        /// <param name="costomerunit">客户单位</param>
        /// <param name="xMPerson">安装技服</param>
        /// <param name="deviceAndAccessories">设备及配件信息（用于汇总提醒展示）</param>
        /// <param name="completeTime">完成时间</param>
        Task AddInstallRecordAsync(string bussinessName, string bussinessId, string bussinessDUserId, 
            string carNum, string equipmentID, string costomerunit, string xMPerson, string deviceAndAccessories, DateTime completeTime);

        /// <summary>
        /// 添加维护完成记录到汇总
        /// </summary>
        /// <param name="bussinessName">业务员姓名</param>
        /// <param name="bussinessId">业务员ID</param>
        /// <param name="bussinessDUserId">业务员钉钉ID</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="costomerName">客户名称</param>
        /// <param name="abnormalType">异常类型</param>
        /// <param name="completeTime">完成时间</param>
        Task AddMaintainRecordAsync(string bussinessName, string bussinessId, string bussinessDUserId,
            string carNum, string costomerName, string abnormalType, DateTime completeTime);

        /// <summary>
        /// 发送指定日期的汇总消息
        /// </summary>
        /// <param name="summaryDate">汇总日期</param>
        Task SendDailySummaryAsync(DateTime summaryDate);

        /// <summary>
        /// 发送昨天的汇总消息（用于定时任务）
        /// </summary>
        Task SendYesterdaySummaryAsync();
    }
}

