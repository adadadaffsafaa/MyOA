using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.ReverseGeocoding
{
    /// <summary>
    /// 逆地理转换响应Dto
    /// </summary>
    [Display(Name = "逆地理转换响应Dto")]
    public class ReverseGeocodingResponseDto
    {
        /// <summary>
        /// 请求是否成功
        /// </summary>
        [Display(Name = "请求是否成功")]
        public bool Ok { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Display(Name = "数据来源")]
        public string Source { get; set; }

        /// <summary>
        /// 地址信息
        /// </summary>
        [Display(Name = "地址信息")]
        public string Address { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        public double Lon { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        public double Lat { get; set; }

        /// <summary>
        /// 距离（米）
        /// </summary>
        [Display(Name = "距离（米）")]
        public double DistanceMeters { get; set; }

        /// <summary>
        /// 单元格键
        /// </summary>
        [Display(Name = "单元格键")]
        public string CellKey { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [Display(Name = "时间戳")]
        public string Timestamp { get; set; }

        /// <summary>
        /// 原始提供商数据（JSON字符串）
        /// </summary>
        [Display(Name = "原始提供商数据")]
        public string ProviderRaw { get; set; }

        // 保留原有的错误处理字段，用于向后兼容
        /// <summary>
        /// 状态码（向后兼容）
        /// </summary>
        [Display(Name = "状态码")]
        public string Status { get; set; }

        /// <summary>
        /// 状态信息（向后兼容）
        /// </summary>
        [Display(Name = "状态信息")]
        public string Message { get; set; }

        /// <summary>
        /// 地址信息（向后兼容）
        /// </summary>
        [Display(Name = "地址信息")]
        public AddressInfo AddressInfo { get; set; }
    }

    /// <summary>
    /// 地址信息
    /// </summary>
    [Display(Name = "地址信息")]
    public class AddressInfo
    {
        /// <summary>
        /// 详细地址
        /// </summary>
        [Display(Name = "详细地址")]
        public string Address { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [Display(Name = "省份")]
        public string Province { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        [Display(Name = "城市")]
        public string City { get; set; }

        /// <summary>
        /// 区县
        /// </summary>
        [Display(Name = "区县")]
        public string District { get; set; }

        /// <summary>
        /// 街道
        /// </summary>
        [Display(Name = "街道")]
        public string Street { get; set; }

        /// <summary>
        /// 门牌号
        /// </summary>
        [Display(Name = "门牌号")]
        public string StreetNumber { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        public double? Lon { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        public double? Lat { get; set; }
    }
}
