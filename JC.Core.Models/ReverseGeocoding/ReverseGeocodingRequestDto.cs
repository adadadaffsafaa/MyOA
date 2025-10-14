using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.ReverseGeocoding
{
    /// <summary>
    /// 逆地理转换请求Dto
    /// </summary>
    [Display(Name = "逆地理转换请求Dto")]
    public class ReverseGeocodingRequestDto
    {
        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        [Required(ErrorMessage = "经度不能为空")]
        public double Lon { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        [Required(ErrorMessage = "纬度不能为空")]
        public double Lat { get; set; }

        /// <summary>
        /// 搜索半径，默认60米
        /// </summary>
        [Display(Name = "搜索半径")]
        public string Radius { get; set; } = "60";
    }
}
