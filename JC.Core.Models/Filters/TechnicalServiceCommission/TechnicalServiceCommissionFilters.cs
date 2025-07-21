using System;

namespace JC.Core.Models.Filters.TechnicalServiceCommission
{
    public class TechnicalServiceCommissionFilters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string Costomerunit { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 提成类型
        /// </summary>
        public string CommissionType { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string FrameNumber { get; set; }

        /// <summary>
        /// 审核人id
        /// </summary>
        public string ShCoordinateId { get; set; }

        /// <summary>
        /// 负责人id
        /// </summary>
        public string OversightPeopleId { get; set; }

        /// <summary>
        /// 安装/维护开始时间
        /// </summary>
        public DateTime? StartInstallersOrMaintainSelectDate { get; set; }

        /// <summary>
        /// 安装/维护结束时间
        /// </summary>
        public DateTime? EndInstallersOrMaintainSelectDate { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string EquipmentType { get; set; }

        /// <summary>
        /// 设备提成
        /// </summary>
        public decimal EquipmentCommission { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户数组
        /// </summary>
        public string[] UserNameArray { get; set; }

        /// <summary>
        /// 是否计算提成
        /// </summary>
        public int IsComputeCommission { get; set; }
    }
}
