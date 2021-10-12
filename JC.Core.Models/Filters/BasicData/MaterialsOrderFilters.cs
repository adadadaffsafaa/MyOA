using SH.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace HanSa.Core.Models.Filters.BasicData
{
    public class MaterialsOrderFilters : BaseFilter
    {
        /// <summary>
        /// 单据号
        /// </summary>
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
        /// 出库开始日期
        /// </summary>
        public DateTime? OrderDateS { get; set; }

        /// <summary>
        /// 出库截止日期
        /// </summary>
        public DateTime? OrderDateE { get; set; }

        /// <summary>
        /// 操作原因
        /// </summary>
        public string OrderTypeName { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// 领用部门
        /// </summary>
        public string ReceivingDepartment { get; set; }

        /// <summary>
        /// 领料人
        /// </summary>
        public string Recipients { get; set; }

        /// <summary>
        /// 物料ID
        /// </summary>
        public string MaterialsId { get; set; }

        /// <summary>
        /// 仓库ID
        /// </summary>
        public string WarehouseId { get; set; }

        /// <summary>
        /// 调入仓库
        /// </summary>
        public string ToWarehouseId { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public int OrderTypes { get; set; }


        /// <summary>
        /// 调拨数量
        /// </summary>
        public int ToQuantity { get; set; }

        /// <summary>
        /// 结存数量
        /// </summary>
        public int EndQuantity { get; set; }

        /// <summary>
        /// 录入人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 报关状态
        /// </summary>
        public string OrderStatus { get; set; }
    }
}
