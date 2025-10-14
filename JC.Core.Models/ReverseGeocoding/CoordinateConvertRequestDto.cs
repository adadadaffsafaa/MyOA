using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.ReverseGeocoding
{
    /// <summary>
    /// 坐标转换请求Dto
    /// </summary>
    [Display(Name = "坐标转换请求Dto")]
    public class CoordinateConvertRequestDto
    {
        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        [Required(ErrorMessage = "经度不能为空")]
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        [Required(ErrorMessage = "纬度不能为空")]
        public double Latitude { get; set; }

        /// <summary>
        /// 源坐标系类型
        /// </summary>
        [Display(Name = "源坐标系类型")]
        public CoordinateSystemType SourceType { get; set; } = CoordinateSystemType.Baidu;

        /// <summary>
        /// 目标坐标系类型
        /// </summary>
        [Display(Name = "目标坐标系类型")]
        public CoordinateSystemType TargetType { get; set; } = CoordinateSystemType.WGS84;
    }

    /// <summary>
    /// 坐标系类型枚举
    /// </summary>
    public enum CoordinateSystemType
    {
        /// <summary>
        /// 百度坐标系 (BD09)
        /// </summary>
        Baidu = 0,

        /// <summary>
        /// 国测局坐标系 (GCJ02)
        /// </summary>
        GCJ02 = 1,

        /// <summary>
        /// WGS84坐标系
        /// </summary>
        WGS84 = 4
    }
}
