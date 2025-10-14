using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.ReverseGeocoding
{
    /// <summary>
    /// 坐标转换响应Dto
    /// </summary>
    [Display(Name = "坐标转换响应Dto")]
    public class CoordinateConvertResponseDto
    {
        /// <summary>
        /// 转换是否成功
        /// </summary>
        [Display(Name = "转换是否成功")]
        public bool Success { get; set; }

        /// <summary>
        /// 状态消息
        /// </summary>
        [Display(Name = "状态消息")]
        public string Message { get; set; }

        /// <summary>
        /// 转换后的经度
        /// </summary>
        [Display(Name = "转换后的经度")]
        public double? Longitude { get; set; }

        /// <summary>
        /// 转换后的纬度
        /// </summary>
        [Display(Name = "转换后的纬度")]
        public double? Latitude { get; set; }

        /// <summary>
        /// 源坐标信息
        /// </summary>
        [Display(Name = "源坐标信息")]
        public CoordinateInfo SourceCoordinate { get; set; }

        /// <summary>
        /// 目标坐标信息
        /// </summary>
        [Display(Name = "目标坐标信息")]
        public CoordinateInfo TargetCoordinate { get; set; }
    }

    /// <summary>
    /// 坐标信息
    /// </summary>
    [Display(Name = "坐标信息")]
    public class CoordinateInfo
    {
        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        public double Latitude { get; set; }

        /// <summary>
        /// 坐标系类型
        /// </summary>
        [Display(Name = "坐标系类型")]
        public CoordinateSystemType CoordinateType { get; set; }

        /// <summary>
        /// 坐标系名称
        /// </summary>
        [Display(Name = "坐标系名称")]
        public string CoordinateTypeName { get; set; }
    }
}
