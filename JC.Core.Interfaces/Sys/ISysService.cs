using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.BasicData;
using JC.Core.Models.Filters;
using JC.Core.Models.XJData;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    public interface ISysService
    {
        /// <summary>
        /// 获取车百路token
        /// </summary>
        /// <returns></returns>
        Task<string> GetCBLTokenAsync();

        /// <summary>
        /// 获取车百路用户列表
        /// </summary>
        /// <returns></returns>
        Task<string> GetCBLUsers(string userName);

        /// <summary>
        /// 获取车百路单个客户资料
        /// </summary>
        /// <returns></returns>
        Task<string> GetCustomer(string userName);

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<string> GetUserInfo(string userId);

        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<string> GetUserInfoList(IEnumerable<string> userId);

        /// <summary>
        /// 模糊查询获取车辆信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<PagedResult<CarAbnormalDto>> GetCarInfo(CXCarFilter filters);

        /// <summary>
        /// 获取车队信息
        /// </summary>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        Task<string> GetMotorCade(string motorCadeId);

        /// <summary>
        /// 批量获取车队信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        Task<string> GetMotorCadeList(IEnumerable<string> motorCadeLId);

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsInUserAllList(IEnumerable<string> userId);

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsAllList(IEnumerable<string> motorCadeLId);

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsInfoList(IEnumerable<int> terminalsId);

        /// <summary>
        /// 获取用户关联车辆
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<string> GetRelationByUserID(string userId);

        /// <summary>
        /// 根据用户与车队获取终端
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        Task<string> GetDataByTerminalsForMotor(string userId, string motorCadeId);

        /// <summary>
        /// 根据用户id以及车队集批量获取终端信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsForMotorListByUserId(string userId, IEnumerable<string> motorCadeLId);

        /// <summary>
        /// 根据simId获取终端信息
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        Task<string> GetSingleTerminalInfo(string simId);

        /// <summary>
        /// 根据车牌号获取终端信息
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        Task<string> GetPageList(string carnum);

        /// <summary>
        /// 根据车队ID获取车辆总数
        /// </summary>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        Task<int> GetMotorCadeCarSum(string userId, string motorCadeId);

        /// <summary>
        /// 根据终端ID获取终端信息
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        Task<string> GetDataFrom(string terminalsId);

        /// <summary>
        /// 根据终端ID集获取终端信息
        /// </summary>
        /// <param name="terminalsIds"></param>
        /// <returns></returns>
        Task<string> GetTerminalInfoByTerminalsIds(string terminalsIds);

        /// <summary>
        /// 根据SimID获取最后终端数据
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsInfo(string SimID);

        /// <summary>
        /// 入库数据
        /// </summary>
        /// <param name="vids"></param>
        /// <returns></returns>
        Task<string> GetWarehouseBySimID(string vids,string btime,string etime);

        /// <summary>
        /// 历史轨迹
        /// </summary>
        /// <param name="vids"></param>
        /// <returns></returns>
        Task<string> GetHistoryDataBySimID(string vids, string btime, string etime);

        /// <summary>
        /// 油量线性表
        /// </summary>
        /// <param name="vids"></param>
        /// <returns></returns>
        Task<string> GetTerminalsOilLinearAnalysis(string vids, string btime, string etime);

        /// <summary>
        /// 获取客户列表
        /// </summary>
        /// <returns></returns>
        Task<string> GetXJUserList();

        /// <summary>
        /// 获取车队列表
        /// </summary>
        /// <returns></returns>
        Task<string> GetMotorcadeInfoList();

        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <returns></returns>
        Task<string> GetCarList();

        /// <summary>
        /// 获取客户下的车队
        /// </summary>
        /// <returns></returns>
        Task<string> GetIDMotorcadeInfoList(string id);

        /// <summary>
        /// 获取终端上月报警统计信息
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        Task<string> GetTerminalsAlarmTypeCount(string simId);

        /// <summary>
        /// 获取终端上月报警统计信息
        /// </summary>
        /// <returns></returns>
        Task GetTerminalsAlarmTypeCountAsync();

    }
}
