using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.TechnicalServiceCommission
{
    /// <summary>
    /// 技服提成Dto
    /// </summary>
    public class TechnicalServiceCommissionDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public String Id { get; set; }

        /// <summary>
        /// 安装Id
        /// </summary>
        [Display(Name = "安装Id")]
        public String InstallId { get; set; }

        /// <summary>
        /// 安装Id或者维护id
        /// </summary>
        [Display(Name = "安装或者维护Id")]
        public String InstallOrMaintainSelectId { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [Display(Name = "总金额")]
        public decimal TotalMoney { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public String Costomerunit { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public String FrameNumber { get; set; }

        /// <summary>
        /// 安装/维护时间
        /// </summary>
        [Display(Name = "安装/维护时间")]
        public DateTime? InstallersOrMaintainSelectDate { get; set; }

        /// <summary>
        /// 提成类型
        /// </summary>
        [Display(Name = "提成类型")]
        public String CommissionType { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [Display(Name = "审核人")]
        public String ShCoordinate { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        [Display(Name = "负责人")]
        public String OversightPeople { get; set; }

        /// <summary>
        /// 金额占比
        /// </summary>
        [Display(Name = "金额占比")]
        public decimal MoneyRatio { get; set; }

        /// <summary>
        /// 金额合计
        /// </summary>
        [Display(Name = "金额合计")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 安装数量
        /// </summary>
        [Display(Name = "安装数量")]
        public int InstalledQuantity { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Display(Name = "设备数量")]
        public decimal EquipmentNum { get; set; }

        /// <summary>
        /// 设备提成
        /// </summary>
        [Display(Name = "设备提成")]
        public decimal EquipmentCommission { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Display(Name = "设备类型")]
        public String EquipmentType { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        [Display(Name = "修改人")]
        public String Updater { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name ="设备名称")]
        public string CKSimEquipment { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Display(Name ="设备数量")]
        public string CKSimEquipmentNumber { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        [Display(Name ="常规配件")]
        public string RegularAccessories { get; set; }

        /// <summary>
        /// 常规配件数量
        /// </summary>
        [Display(Name ="常规配件数量")]
        public string RegularAccessoriesNumber { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        [Display(Name ="摄像头配件")]
        public string CameraAccessories { get; set; }

        /// <summary>
        /// 摄像头配件数量
        /// </summary>
        [Display(Name ="摄像头配件数量")]
        public string CameraAccessoriesNumber { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        [Display(Name ="存储配件")]
        public string StorageAccessories { get; set; }

        /// <summary>
        /// 存储配件数量
        /// </summary>
        [Display(Name ="存储配件数量")]
        public string StorageAccessoriesNumber { get; set; }

        /// <summary>
        /// 不计算提成原因
        /// </summary>
        [Display(Name = "不计算提成原因")]
        public string NotComputeCommissionReason { get; set; }
    }
}
