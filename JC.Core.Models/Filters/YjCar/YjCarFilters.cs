using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.YjCar
{
    public class YjCarFilters :BaseFilter
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string carnum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string customername { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        public string motorcadename { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string abnormaltype { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public string handletype { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        public string ismaintain { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? starTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? endTime { get; set; }

        /// <summary>
        /// 终端id
        /// </summary>
        public string simid { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string areaName { get; set; }

    }
}
