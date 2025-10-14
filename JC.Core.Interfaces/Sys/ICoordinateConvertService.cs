using JC.Core.Models.ReverseGeocoding;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    /// <summary>
    /// 坐标转换服务接口
    /// </summary>
    public interface ICoordinateConvertService
    {
        /// <summary>
        /// 坐标转换（异步方法）
        /// </summary>
        /// <param name="request">坐标转换请求参数</param>
        /// <returns>转换结果</returns>
        Task<CoordinateConvertResponseDto> ConvertCoordinateAsync(CoordinateConvertRequestDto request);

        /// <summary>
        /// 坐标转换（同步方法）
        /// </summary>
        /// <param name="request">坐标转换请求参数</param>
        /// <returns>转换结果</returns>
        CoordinateConvertResponseDto ConvertCoordinate(CoordinateConvertRequestDto request);

        /// <summary>
        /// 百度坐标转WGS84坐标（异步方法）
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        /// <returns>转换结果</returns>
        Task<CoordinateConvertResponseDto> ConvertBaiduToWgs84Async(double longitude, double latitude);

        /// <summary>
        /// 百度坐标转WGS84坐标（同步方法）
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        /// <returns>转换结果</returns>
        CoordinateConvertResponseDto ConvertBaiduToWgs84(double longitude, double latitude);

        /// <summary>
        /// 批量坐标转换（异步方法）
        /// </summary>
        /// <param name="coordinates">坐标数组</param>
        /// <param name="sourceType">源坐标系类型</param>
        /// <param name="targetType">目标坐标系类型</param>
        /// <returns>转换结果数组</returns>
        Task<CoordinateConvertResponseDto[]> ConvertCoordinatesAsync(CoordinateInfo[] coordinates, CoordinateSystemType sourceType, CoordinateSystemType targetType);

        /// <summary>
        /// 批量坐标转换（同步方法）
        /// </summary>
        /// <param name="coordinates">坐标数组</param>
        /// <param name="sourceType">源坐标系类型</param>
        /// <param name="targetType">目标坐标系类型</param>
        /// <returns>转换结果数组</returns>
        CoordinateConvertResponseDto[] ConvertCoordinates(CoordinateInfo[] coordinates, CoordinateSystemType sourceType, CoordinateSystemType targetType);
    }
}
