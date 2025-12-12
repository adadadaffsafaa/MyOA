using System;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// 入网证明接口
    /// </summary>
    public interface INetworkAccessProveService
    {
        /// <summary>
        /// 入网证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveDto>> SearchAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 存储GPS空白档数据
        /// </summary>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> StorageBlankGPSDataAsync(NetworkAccessProveDto data, string userName);

        /// <summary>
        /// 存储智能空白档数据
        /// </summary>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> StorageBlankIntelligentDataAsync(NetworkAccessProveDto data, string userName);

        /// <summary>
        /// 编辑GPS空白档数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="data">要存储的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> EditBlankGPSNetworkAccessProveDataAsync(string id, NetworkAccessProveDto data, string userName);

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetBasicInformationAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 返回要开GPS入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        Task<List<NetworkAccessProveDto>> GetGPSNetworkAccessProveCarDataListAsync(string idArrayStr);

        /// <summary>
        /// 返回要开智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        Task<List<NetworkAccessProveDto>> GetIntelligentVideoNetworkAccessProveDataListAsync(string idArrayStr);

        /// <summary>
        /// 返回要开Gps跟智能视频入网证明的车辆集合
        /// </summary>
        /// <param name="idArrayStr">基础资料主键id数组字符串</param>
        /// <returns></returns>
        Task<List<NetworkAccessProveDto>> GetAndIntelligentVideoGPSNetworkAccessProveCarDataListAsync(string idArrayStr);

        /// <summary>
        /// 存储要开GPS入网证明的数据
        /// </summary>
        /// <param name="gpsNetworkAccessProveDataList">要下单的gps入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> GPSNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> gpsNetworkAccessProveDataList, string userName);

        /// <summary>
        /// 存储要开智能视频入网证明的数据
        /// </summary>
        /// <param name="intelligentVideoNetworkAccessProveDataList">要下单的智能视频入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> IntelligentVideoNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> intelligentVideoNetworkAccessProveDataList, string userName);

        /// <summary>
        /// 存储要开GPS跟智能视频入网证明的数据
        /// </summary>
        /// <param name="gpsAndIntelligentVideoNetworkAccessProveDataList">要下单的gps跟智能视频入网证明数据集合</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> GPSAndIntelligentVideoNetworkAccessProvePlaceAnOrderAsync(List<NetworkAccessProveDto> gpsAndIntelligentVideoNetworkAccessProveDataList, string userName);

        /// <summary>
        /// 返回GPS入网证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveDto>> GetGPSNetworkAccessProveListAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 返回智能视频入网证明数据集合
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveDto>> GetIntelligentVideoNetworkAccessProveListAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 返回GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<NetworkAccessProveDto> GetGPSNetworkAccessProveAsync(string id);

        /// <summary>
        /// 返回智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<NetworkAccessProveDto> GetIntelligentVideoNetworkAccessProveAsync(string id);

        /// <summary>
        /// 编辑GPS入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> EditGPSNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName);

        /// <summary>
        /// 编辑智能视频入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> EditIntelligentVideoNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName);

        /// <summary>
        /// 批量编辑GPS入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id[]">主键id数组</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> BatchEditGPSNetworkAccessProveDataAsync(NetworkAccessProveDto data, string[] id, string userName);

        /// <summary>
        /// 批量编辑智能视频入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id[]">主键id数组</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> BatchEditIntelligentVideoNetworkAccessProveDataAsync(NetworkAccessProveDto data, string[] id, string userName);

        /// <summary>
        /// 删除GPS入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="batchPlaceAnOrderId">要删除数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteGPSNetworkAccessProveAsync(string id, string batchPlaceAnOrderId, string userName);

        /// <summary>
        /// 删除智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="batchPlaceAnOrderId">要删除数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteIntelligentVideoNetworkAccessProveAsync(string id, string batchPlaceAnOrderId, string userName);

        /// <summary>
        /// 所选GPS证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        Task<bool> GPSProveIsNotProcessedDataAsync(string[] idsArray);

        /// <summary>
        /// 所选智能视频证明里是否存在不是已下单未处理的数据
        /// </summary>
        /// <param name="idsArray">所选id数组</param>
        /// <returns></returns>
        Task<bool> IntelligentVideoProveIsNotProcessedDataAsync(string[] idsArray);

        /// <summary>
        /// Gps入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> GPSNetworkAccessUploadDataAsync(IFormFile files, string userName);

        /// <summary>
        /// 智能视频入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> IntelligentVideoNetworkAccessUploadDataAsync(IFormFile files, string userName);

        /// <summary>
        /// Gps跟智能视频入网证明导入数据
        /// </summary>
        /// <param name="files">导入的数据</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> GPSAndIntelligentVideoNetworkAccessUploadDataAsync(IFormFile files, string userName);

        /// <summary>
        /// 下载GPS入网证明电子档
        /// </summary>
        /// <param name="batchPlaceAnOrderId">批次id（可选，与ids二选一）</param>
        /// <param name="ids">单条或多条GPS入网证明id</param>
        /// <param name="downloadType">owner、manage、all</param>
        /// <returns>文件字节、文件名、content-type</returns>
        Task<(byte[] fileBytes, string fileName, string contentType)> DownloadGPSProveAsync(string batchPlaceAnOrderId, string[] ids, string downloadType);

        /// <summary>
        /// 下载智能视频入网证明电子档
        /// </summary>
        /// <param name="batchPlaceAnOrderId">批次id（可选，与ids二选一）</param>
        /// <param name="ids">单条或多条GPS入网证明id</param>
        /// <param name="downloadType">owner、manage、all</param>
        /// <returns>文件字节、文件名、content-type</returns>
        Task<(byte[] fileBytes, string fileName, string contentType)> DownloadIntelligentProveAsync(string batchPlaceAnOrderId, string[] ids, string downloadType);

        /// <summary>
        /// 入网证明设备型号，生产厂家，批次的字典
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        Task<List<NetworkAccessProveEquipmentMessageDto>> GetNetworkAccessProveEquipmentMessageDataAsync(string q);
    }
}
