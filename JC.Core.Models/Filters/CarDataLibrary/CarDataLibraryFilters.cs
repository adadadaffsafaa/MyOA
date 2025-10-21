using System;

namespace JC.Core.Models.Filters.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库查询过滤器
    /// </summary>
    public class CarDataLibraryFilters : BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// 创建时间开始
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 创建时间结束
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }
    }
}
