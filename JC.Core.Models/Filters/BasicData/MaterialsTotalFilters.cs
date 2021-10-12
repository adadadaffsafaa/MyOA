using SH.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace HanSa.Core.Models.Filters.BasicData
{
    public class MaterialsTotalFilters : BaseFilter
    {
        public string OrderNumber { get; set; }

        /// <summary>
        /// 核算年
        /// </summary>
        public int OrderYear { get; set; }

        /// <summary>
        /// 核算月
        /// </summary>
        public int OrderMonth { get; set; }

        /// <summary>
        /// 物料ID
        /// </summary>
        public string MaterialsId { get; set; }

        /// <summary>
        /// 仓库ID
        /// </summary>
        public string WarehouseId { get; set; }

        /// <summary>
        /// 结存数量
        /// </summary>
        public string EndQuantit { get; set; }
    }
}
