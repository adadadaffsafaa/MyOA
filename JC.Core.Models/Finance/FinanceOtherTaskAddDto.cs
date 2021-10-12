using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.FinanceOtherTask
{
    public class FinanceOtherTaskAddDto
    {
        /// <summary>
        /// 新装表Id
        /// </summary>
        [Display(Name = "新装表Id")]
        public String InstallId { get; set; }

        /// <summary>
        /// 仓库SIM信息表Id
        /// </summary>
        [Display(Name = "仓库SIM信息表Id")]
        public String CKSIMInfoId { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Display(Name = "安装模式")]
        public String InstallationMode { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 第二车牌号
        /// </summary>
        [Display(Name = "第二车牌号")]
        public String SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Display(Name = "客户单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CostomerType { get; set; }

        /// <summary>
        /// SIM 卡号
        /// </summary>
        [Display(Name = "SIM 卡号")]
        public String SimID { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public String FrameNumber { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Display(Name = "隶属车队")]
        public String MotorCade { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public String EquipmentName { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public DateTime? InstallDate { get; set; }

        /// <summary>
        /// 安装日期字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "安装日期字符串")]
        public String InstallDateStr { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        [Display(Name = "部门Id")]
        public String DepartmentId { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Display(Name = "部门名称")]
        public String DepartmentName { get; set; }

        /// <summary>
        /// 部门名称扩展
        /// </summary>
        [Display(Name = "部门名称扩展")]
        public String DepartmentNameExt { get; set; }

        /// <summary>
        /// 安装业务员ID
        /// </summary>
        [Display(Name = "安装业务员ID")]
        public String BusinessId { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        [Display(Name = "安装业务员")]
        public String Business { get; set; }

        /// <summary>
        /// 安装业务员扩展
        /// </summary>
        [Display(Name = "安装业务员扩展")]
        public String BusinessExt { get; set; }

        /// <summary>
        /// 入账业务员ID
        /// </summary>
        [Display(Name = "入账业务员ID")]
        public String EntryBusinessId { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员扩展
        /// </summary>
        [Display(Name = "入账业务员扩展")]
        public String EntryBusinessExt { get; set; }

        /// <summary>
        /// 第一签约人ID
        /// </summary>
        [Display(Name = "第一签约人ID")]
        public String FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        [Display(Name = "第一签约人")]
        public String FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人扩展
        /// </summary>
        [Display(Name = "第一签约人扩展")]
        public String FirstSignerExt { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        [Display(Name = "第一签约时间")]
        public DateTime? FirstSigningTime { get; set; }

        /// <summary>
        /// 第一签约时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "第一签约时间字符串")]
        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        [Display(Name = "平台类型")]
        public String PlatformType { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
        public decimal? ServiceFee { get; set; } = 0;

        /// <summary>
        /// 服务费单位
        /// </summary>
        [Display(Name = "服务费单位")]
        public String ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        [Display(Name = "缴费方式")]
        public String PaymentMode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public decimal? InstallFee { get; set; } = 0;

        /// <summary>
        /// 上次缴费时间
        /// </summary>
        [Display(Name = "上次缴费时间")]
        public DateTime? ThisTimePayDate { get; set; }

        /// <summary>
        /// 本次缴费时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "本次缴费时间字符串")]
        public String ThisTimePayDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "下次缴费时间字符串")]
        public String NextTimePayDateStr { get; set; }

        /// <summary>
        /// 最后入账时间
        /// </summary>
        [Display(Name = "最后入账时间")]
        public DateTime? LastPayDate { get; set; }

        /// <summary>
        /// 最后入账时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "最后入账时间字符串")]
        public String LastPayDateStr { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        [Display(Name = "使用状态")]
        public String UseState { get; set; }

        /// <summary>
        /// 退网/暂停时间
        /// </summary>
        [Display(Name = "退网/暂停时间")]
        public DateTime? UseStateDate { get; set; }

        /// <summary>
        /// 退网/暂停时间字符串格式 yyyy-MM-dd
        /// </summary>
        [Display(Name = "退网/暂停时间字符串")]
        public String UseStateDateStr { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        [Display(Name = "车主联系方式")]
        public String ContactMode { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Display(Name = "市场费")]
        public decimal? MarketFee { get; set; } = 0;

        /// <summary>
        /// 是否已挂账
        /// </summary>
        [Display(Name = "是否已挂账")]
        public Boolean IsOnAccount { get; set; }

        /// <summary>
        /// 是否已阅读
        /// </summary>
        [Display(Name = "是否已阅读")]
        public Boolean IsRead { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Display(Name = "变更内容")]
        public String ModifiedContents { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态【已处理、取消处理】")]
        public string HandleStatus { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public Guid Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }
    }
}