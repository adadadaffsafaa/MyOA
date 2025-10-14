using JC.Core.Interfaces.Sys;
using JC.Core.Models.ReverseGeocoding;
using JC.Core.Infrastructure.Utilities;
using log4net;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace JC.Core.Services.AppServices.Sys
{
    /// <summary>
    /// 逆地理转换服务实现
    /// </summary>
    public class ReverseGeocodingService : IReverseGeocodingService
    {
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(ReverseGeocodingService).Name);
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string API_BASE_URL = "https://geo.jcts.xyz/api/reverse";

        /// <summary>
        /// 根据经纬度获取地址信息（异步方法）
        /// </summary>
        /// <param name="request">逆地理转换请求参数</param>
        /// <returns>地址信息</returns>
        public async Task<ReverseGeocodingResponseDto> GetAddressByCoordinatesAsync(ReverseGeocodingRequestDto request)
        {
            try
            {
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                // 构建请求URL
                var queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString["lon"] = request.Lon.ToString();
                queryString["lat"] = request.Lat.ToString();
                queryString["radius"] = request.Radius ?? "60";

                var requestUrl = $"{API_BASE_URL}?{queryString}";

                _log.Info($"开始调用逆地理转换API，URL: {requestUrl}");

                // 发送HTTP GET请求
                var response = await _httpClient.GetAsync(requestUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                _log.Info($"逆地理转换API响应状态: {response.StatusCode}, 内容: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<ReverseGeocodingResponseDto>(responseContent);
                    return result ?? new ReverseGeocodingResponseDto
                    {
                        Status = "error",
                        Message = "解析响应数据失败"
                    };
                }
                else
                {
                    _log.Error($"逆地理转换API调用失败，状态码: {response.StatusCode}, 响应内容: {responseContent}");
                    return new ReverseGeocodingResponseDto
                    {
                        Status = "error",
                        Message = $"API调用失败，状态码: {response.StatusCode}"
                    };
                }
            }
            catch (Exception ex)
            {
                _log.Error($"逆地理转换服务异常: {ex.Message}", ex);
                return new ReverseGeocodingResponseDto
                {
                    Status = "error",
                    Message = $"服务异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 根据经纬度获取地址信息（同步方法）
        /// </summary>
        /// <param name="lon">经度</param>
        /// <param name="lat">纬度</param>
        /// <param name="radius">搜索半径，默认60米</param>
        /// <returns>地址信息</returns>
        public ReverseGeocodingResponseDto GetAddressByCoordinates(double lon, double lat, string radius = "60")
        {
            try
            {
                var request = new ReverseGeocodingRequestDto
                {
                    Lon = lon,
                    Lat = lat,
                    Radius = radius
                };

                // 构建请求URL
                var queryString = HttpUtility.ParseQueryString(string.Empty);
                queryString["lon"] = lon.ToString();
                queryString["lat"] = lat.ToString();
                queryString["radius"] = radius ?? "60";

                var requestUrl = $"{API_BASE_URL}?{queryString}";

                _log.Info($"开始调用逆地理转换API（同步），URL: {requestUrl}");

                // 使用HttpUtils进行同步调用
                var responseContent = HttpUitls.Get<ReverseGeocodingResponseDto>(requestUrl);

                _log.Info($"逆地理转换API响应（同步）: {JsonConvert.SerializeObject(responseContent)}");

                return responseContent ?? new ReverseGeocodingResponseDto
                {
                    Status = "error",
                    Message = "解析响应数据失败"
                };
            }
            catch (Exception ex)
            {
                _log.Error($"逆地理转换服务异常（同步）: {ex.Message}", ex);
                return new ReverseGeocodingResponseDto
                {
                    Status = "error",
                    Message = $"服务异常: {ex.Message}"
                };
            }
        }
    }
}
