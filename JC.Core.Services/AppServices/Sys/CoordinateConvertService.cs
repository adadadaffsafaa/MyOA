using JC.Core.Interfaces.Sys;
using JC.Core.Models.ReverseGeocoding;
using JC.Core.Infrastructure.Utilities;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Linq;

namespace JC.Core.Services.AppServices.Sys
{
    /// <summary>
    /// 坐标转换服务实现
    /// </summary>
    public class CoordinateConvertService : ICoordinateConvertService
    {
        private readonly ILog _log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(CoordinateConvertService).Name);
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string BAIDU_API_URL = "http://api.map.baidu.com/ag/coord/convert";

        /// <summary>
        /// 坐标转换（异步方法）
        /// </summary>
        /// <param name="request">坐标转换请求参数</param>
        /// <returns>转换结果</returns>
        public async Task<CoordinateConvertResponseDto> ConvertCoordinateAsync(CoordinateConvertRequestDto request)
        {
            try
            {
                if (request == null)
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = false,
                        Message = "请求参数不能为空"
                    };
                }

                _log.Info($"开始坐标转换，源坐标: ({request.Longitude}, {request.Latitude}), 源类型: {request.SourceType}, 目标类型: {request.TargetType}");

                // 如果源坐标系和目标坐标系相同，直接返回
                if (request.SourceType == request.TargetType)
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = true,
                        Message = "源坐标系和目标坐标系相同，无需转换",
                        Longitude = request.Longitude,
                        Latitude = request.Latitude,
                        SourceCoordinate = new CoordinateInfo
                        {
                            Longitude = request.Longitude,
                            Latitude = request.Latitude,
                            CoordinateType = request.SourceType,
                            CoordinateTypeName = GetCoordinateTypeName(request.SourceType)
                        },
                        TargetCoordinate = new CoordinateInfo
                        {
                            Longitude = request.Longitude,
                            Latitude = request.Latitude,
                            CoordinateType = request.TargetType,
                            CoordinateTypeName = GetCoordinateTypeName(request.TargetType)
                        }
                    };
                }

                // 根据不同的转换类型选择不同的转换方法
                var result = await ConvertByTypeAsync(request.Longitude, request.Latitude, request.SourceType, request.TargetType);

                _log.Info($"坐标转换完成，结果: {JsonConvert.SerializeObject(result)}");

                return result;
            }
            catch (Exception ex)
            {
                _log.Error($"坐标转换异常: {ex.Message}", ex);
                return new CoordinateConvertResponseDto
                {
                    Success = false,
                    Message = $"坐标转换异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 坐标转换（同步方法）
        /// </summary>
        /// <param name="request">坐标转换请求参数</param>
        /// <returns>转换结果</returns>
        public CoordinateConvertResponseDto ConvertCoordinate(CoordinateConvertRequestDto request)
        {
            try
            {
                if (request == null)
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = false,
                        Message = "请求参数不能为空"
                    };
                }

                _log.Info($"开始坐标转换（同步），源坐标: ({request.Longitude}, {request.Latitude}), 源类型: {request.SourceType}, 目标类型: {request.TargetType}");

                // 如果源坐标系和目标坐标系相同，直接返回
                if (request.SourceType == request.TargetType)
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = true,
                        Message = "源坐标系和目标坐标系相同，无需转换",
                        Longitude = request.Longitude,
                        Latitude = request.Latitude,
                        SourceCoordinate = new CoordinateInfo
                        {
                            Longitude = request.Longitude,
                            Latitude = request.Latitude,
                            CoordinateType = request.SourceType,
                            CoordinateTypeName = GetCoordinateTypeName(request.SourceType)
                        },
                        TargetCoordinate = new CoordinateInfo
                        {
                            Longitude = request.Longitude,
                            Latitude = request.Latitude,
                            CoordinateType = request.TargetType,
                            CoordinateTypeName = GetCoordinateTypeName(request.TargetType)
                        }
                    };
                }

                // 根据不同的转换类型选择不同的转换方法
                var result = ConvertByType(request.Longitude, request.Latitude, request.SourceType, request.TargetType);

                _log.Info($"坐标转换完成（同步），结果: {JsonConvert.SerializeObject(result)}");

                return result;
            }
            catch (Exception ex)
            {
                _log.Error($"坐标转换异常（同步）: {ex.Message}", ex);
                return new CoordinateConvertResponseDto
                {
                    Success = false,
                    Message = $"坐标转换异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 百度坐标转WGS84坐标（异步方法）
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        /// <returns>转换结果</returns>
        public async Task<CoordinateConvertResponseDto> ConvertBaiduToWgs84Async(double longitude, double latitude)
        {
            var request = new CoordinateConvertRequestDto
            {
                Longitude = longitude,
                Latitude = latitude,
                SourceType = CoordinateSystemType.Baidu,
                TargetType = CoordinateSystemType.WGS84
            };

            return await ConvertCoordinateAsync(request);
        }

        /// <summary>
        /// 百度坐标转WGS84坐标（同步方法）
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        /// <returns>转换结果</returns>
        public CoordinateConvertResponseDto ConvertBaiduToWgs84(double longitude, double latitude)
        {
            var request = new CoordinateConvertRequestDto
            {
                Longitude = longitude,
                Latitude = latitude,
                SourceType = CoordinateSystemType.Baidu,
                TargetType = CoordinateSystemType.WGS84
            };

            return ConvertCoordinate(request);
        }

        /// <summary>
        /// 批量坐标转换（异步方法）
        /// </summary>
        /// <param name="coordinates">坐标数组</param>
        /// <param name="sourceType">源坐标系类型</param>
        /// <param name="targetType">目标坐标系类型</param>
        /// <returns>转换结果数组</returns>
        public async Task<CoordinateConvertResponseDto[]> ConvertCoordinatesAsync(CoordinateInfo[] coordinates, CoordinateSystemType sourceType, CoordinateSystemType targetType)
        {
            if (coordinates == null || coordinates.Length == 0)
            {
                return new CoordinateConvertResponseDto[0];
            }

            var tasks = coordinates.Select(async coord =>
            {
                var request = new CoordinateConvertRequestDto
                {
                    Longitude = coord.Longitude,
                    Latitude = coord.Latitude,
                    SourceType = sourceType,
                    TargetType = targetType
                };

                return await ConvertCoordinateAsync(request);
            });

            return await Task.WhenAll(tasks);
        }

        /// <summary>
        /// 批量坐标转换（同步方法）
        /// </summary>
        /// <param name="coordinates">坐标数组</param>
        /// <param name="sourceType">源坐标系类型</param>
        /// <param name="targetType">目标坐标系类型</param>
        /// <returns>转换结果数组</returns>
        public CoordinateConvertResponseDto[] ConvertCoordinates(CoordinateInfo[] coordinates, CoordinateSystemType sourceType, CoordinateSystemType targetType)
        {
            if (coordinates == null || coordinates.Length == 0)
            {
                return new CoordinateConvertResponseDto[0];
            }

            return coordinates.Select(coord =>
            {
                var request = new CoordinateConvertRequestDto
                {
                    Longitude = coord.Longitude,
                    Latitude = coord.Latitude,
                    SourceType = sourceType,
                    TargetType = targetType
                };

                return ConvertCoordinate(request);
            }).ToArray();
        }

        #region 私有方法

        /// <summary>
        /// 根据类型进行坐标转换（异步）
        /// </summary>
        private async Task<CoordinateConvertResponseDto> ConvertByTypeAsync(double longitude, double latitude, CoordinateSystemType sourceType, CoordinateSystemType targetType)
        {
            // 百度坐标系转WGS84
            if (sourceType == CoordinateSystemType.Baidu && targetType == CoordinateSystemType.WGS84)
            {
                return await ConvertBaiduToWgs84ByApiAsync(longitude, latitude);
            }

            // 其他转换类型可以在这里扩展
            return new CoordinateConvertResponseDto
            {
                Success = false,
                Message = $"暂不支持从 {sourceType} 转换到 {targetType}"
            };
        }

        /// <summary>
        /// 根据类型进行坐标转换（同步）
        /// </summary>
        private CoordinateConvertResponseDto ConvertByType(double longitude, double latitude, CoordinateSystemType sourceType, CoordinateSystemType targetType)
        {
            // 百度坐标系转WGS84
            if (sourceType == CoordinateSystemType.Baidu && targetType == CoordinateSystemType.WGS84)
            {
                return ConvertBaiduToWgs84ByApi(longitude, latitude);
            }

            // 其他转换类型可以在这里扩展
            return new CoordinateConvertResponseDto
            {
                Success = false,
                Message = $"暂不支持从 {sourceType} 转换到 {targetType}"
            };
        }

        /// <summary>
        /// 通过百度API转换百度坐标到WGS84（异步）
        /// </summary>
        private async Task<CoordinateConvertResponseDto> ConvertBaiduToWgs84ByApiAsync(double longitude, double latitude)
        {
            try
            {
                var url = $"{BAIDU_API_URL}?from=0&to=4&x={longitude}&y={latitude}";
                
                _log.Info($"调用百度坐标转换API: {url}");

                var response = await _httpClient.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                _log.Info($"百度坐标转换API响应: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<BaiduApiResponse>(responseContent);
                    
                    if (result.Error == "0")
                    {
                        // Base64解码
                        var decodedLon = DecodeBase64(result.X);
                        var decodedLat = DecodeBase64(result.Y);

                        if (double.TryParse(decodedLon, out double wgs84Lon) && double.TryParse(decodedLat, out double wgs84Lat))
                        {
                            return new CoordinateConvertResponseDto
                            {
                                Success = true,
                                Message = "转换成功",
                                Longitude = wgs84Lon,
                                Latitude = wgs84Lat,
                                SourceCoordinate = new CoordinateInfo
                                {
                                    Longitude = longitude,
                                    Latitude = latitude,
                                    CoordinateType = CoordinateSystemType.Baidu,
                                    CoordinateTypeName = GetCoordinateTypeName(CoordinateSystemType.Baidu)
                                },
                                TargetCoordinate = new CoordinateInfo
                                {
                                    Longitude = wgs84Lon,
                                    Latitude = wgs84Lat,
                                    CoordinateType = CoordinateSystemType.WGS84,
                                    CoordinateTypeName = GetCoordinateTypeName(CoordinateSystemType.WGS84)
                                }
                            };
                        }
                        else
                        {
                            return new CoordinateConvertResponseDto
                            {
                                Success = false,
                                Message = "解析转换结果失败"
                            };
                        }
                    }
                    else
                    {
                        return new CoordinateConvertResponseDto
                        {
                            Success = false,
                            Message = $"百度API返回错误: {result.Error}"
                        };
                    }
                }
                else
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = false,
                        Message = $"API调用失败，状态码: {response.StatusCode}"
                    };
                }
            }
            catch (Exception ex)
            {
                _log.Error($"百度坐标转换API调用异常: {ex.Message}", ex);
                return new CoordinateConvertResponseDto
                {
                    Success = false,
                    Message = $"API调用异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 通过百度API转换百度坐标到WGS84（同步）
        /// </summary>
        private CoordinateConvertResponseDto ConvertBaiduToWgs84ByApi(double longitude, double latitude)
        {
            try
            {
                var url = $"{BAIDU_API_URL}?from=0&to=4&x={longitude}&y={latitude}";
                
                _log.Info($"调用百度坐标转换API（同步）: {url}");

                var responseContent = HttpUitls.Get<BaiduApiResponse>(url);

                _log.Info($"百度坐标转换API响应（同步）: {JsonConvert.SerializeObject(responseContent)}");

                if (responseContent != null && responseContent.Error == "0")
                {
                    // Base64解码
                    var decodedLon = DecodeBase64(responseContent.X);
                    var decodedLat = DecodeBase64(responseContent.Y);

                    if (double.TryParse(decodedLon, out double wgs84Lon) && double.TryParse(decodedLat, out double wgs84Lat))
                    {
                        return new CoordinateConvertResponseDto
                        {
                            Success = true,
                            Message = "转换成功",
                            Longitude = wgs84Lon,
                            Latitude = wgs84Lat,
                            SourceCoordinate = new CoordinateInfo
                            {
                                Longitude = longitude,
                                Latitude = latitude,
                                CoordinateType = CoordinateSystemType.Baidu,
                                CoordinateTypeName = GetCoordinateTypeName(CoordinateSystemType.Baidu)
                            },
                            TargetCoordinate = new CoordinateInfo
                            {
                                Longitude = wgs84Lon,
                                Latitude = wgs84Lat,
                                CoordinateType = CoordinateSystemType.WGS84,
                                CoordinateTypeName = GetCoordinateTypeName(CoordinateSystemType.WGS84)
                            }
                        };
                    }
                    else
                    {
                        return new CoordinateConvertResponseDto
                        {
                            Success = false,
                            Message = "解析转换结果失败"
                        };
                    }
                }
                else
                {
                    return new CoordinateConvertResponseDto
                    {
                        Success = false,
                        Message = responseContent != null ? $"百度API返回错误: {responseContent.Error}" : "API调用失败"
                    };
                }
            }
            catch (Exception ex)
            {
                _log.Error($"百度坐标转换API调用异常（同步）: {ex.Message}", ex);
                return new CoordinateConvertResponseDto
                {
                    Success = false,
                    Message = $"API调用异常: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Base64解码
        /// </summary>
        private string DecodeBase64(string base64String)
        {
            try
            {
                var bytes = Convert.FromBase64String(base64String);
                return Encoding.UTF8.GetString(bytes);
            }
            catch (Exception ex)
            {
                _log.Error($"Base64解码失败: {ex.Message}", ex);
                return string.Empty;
            }
        }

        /// <summary>
        /// 获取坐标系类型名称
        /// </summary>
        private string GetCoordinateTypeName(CoordinateSystemType type)
        {
            return type switch
            {
                CoordinateSystemType.Baidu => "百度坐标系(BD09)",
                CoordinateSystemType.GCJ02 => "国测局坐标系(GCJ02)",
                CoordinateSystemType.WGS84 => "WGS84坐标系",
                _ => "未知坐标系"
            };
        }

        #endregion
    }

    /// <summary>
    /// 百度API响应模型
    /// </summary>
    public class BaiduApiResponse
    {
        public string Error { get; set; }
        public string X { get; set; }
        public string Y { get; set; }
    }
}
