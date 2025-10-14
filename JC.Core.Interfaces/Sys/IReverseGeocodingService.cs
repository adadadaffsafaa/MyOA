using JC.Core.Models.ReverseGeocoding;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    /// <summary>
    /// 逆地理转换服务接口
    /// </summary>
    public interface IReverseGeocodingService
    {
        /// <summary>
        /// 根据经纬度获取地址信息
        /// </summary>
        /// <param name="request">逆地理转换请求参数</param>
        /// <returns>地址信息</returns>
        Task<ReverseGeocodingResponseDto> GetAddressByCoordinatesAsync(ReverseGeocodingRequestDto request);

        /// <summary>
        /// 根据经纬度获取地址信息（同步方法）
        /// </summary>
        /// <param name="lon">经度</param>
        /// <param name="lat">纬度</param>
        /// <param name="radius">搜索半径，默认60米</param>
        /// <returns>地址信息</returns>
        ReverseGeocodingResponseDto GetAddressByCoordinates(double lon, double lat, string radius = "60");
    }
}
