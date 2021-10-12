using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.Business
{
    public class ServiceMenuFilters : BaseFilter
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 公司ID
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 服务状态
        /// </summary>
        public int Status { get; set; }
    }
}
