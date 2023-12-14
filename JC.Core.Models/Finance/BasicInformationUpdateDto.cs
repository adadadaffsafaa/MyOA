using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class BasicInformationUpdateDto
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
        /// 车牌号
        /// 对 CarNum 作特殊处理，便于查询过滤
        /// 例如：CarNum 值为：吉AY6251（01号），处理后 CarNum_query 值为：吉AY6251
        /// </summary>
        [Display(Name = "用于查询过滤车牌号")]
        public String CarNum_query { get; set; }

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
        [Remote("VerifyTerminalID", "BasicInformation", ErrorMessage = "车载号已经存在", AdditionalFields = "Id")]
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
        public decimal? ServiceFee { get; set; }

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
        public decimal? InstallFee { get; set; }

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
        /// 使用状态扩展
        /// </summary>
        [Display(Name = "使用状态扩展")]
        public String UseStateName { get; set; }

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
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 是否已挂账
        /// </summary>
        [Display(Name = "是否已挂账")]
        public Boolean IsOnAccount { get; set; }

        /// <summary>
        /// 是否平台岗账号
        /// </summary>
        [Display(Name = "是否平台岗账号")]
        public Boolean IsPlatFormHillock { get; set; }

        /// <summary>
        /// 是否已阅读
        /// </summary>
        [Display(Name = "是否已阅读")]
        public bool IsRead { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 备注扩展
        /// </summary>
        [Display(Name = "备注扩展")]
        public String RemarksExt { get; set; }

        /// <summary>
        /// 变更内容
        /// </summary>
        [Display(Name = "变更内容")]
        public String ModifiedContents { get; set; }

        /// <summary>
        /// 审核状态【已审核、未审核】
        /// </summary>
        [Display(Name = "审核状态")]
        public string CheckStatus { get; set; }

        /// <summary>
        /// 记录字段旧的内容（格式是：ThisTimePayDate：相应的字段值|NextTimePayDate：相应的字段值|...|EntryBusiness：相应的字段值），方便恢复，以下是记录的字段
        /// 1、ThisTimePayDate（上次缴费时间）
        /// 2、NextTimePayDate（下次缴费时间）
        /// 3、LastPayDate（最后入账时间）
        /// 4、MarketFee（市场费）
        /// 5、EntryBusinessId（入账业务员ID）
        /// 6、EntryBusiness（入账业务员）
        /// </summary>
        [Display(Name = "旧内容")]
        public string OldContent { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 所属业务员ID
        /// </summary>
        [Display(Name = "所属业务员ID")]
        public String BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        [Display(Name = "所属业务员")]
        public String BelongingBusiness { get; set; }

        /// <summary>
        /// 所属业务员扩展
        /// </summary>
        [Display(Name = "所属业务员扩展")]
        public String BelongingBusinessExt { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }


        /// <summary>
        /// Id集
        /// </summary>
        [Display(Name = "Id集")]
        public String Ids { get; set; }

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
        /// 其他任务ID
        /// </summary>
        [Display(Name = "其他任务Id")]
        public string OtherTaskId { get; set; }

        /// <summary>
        /// 收费状态【收费、不收费】
        /// </summary>
        [Display(Name = "收费状态")]
        public string ChargeStatus { get; set; }

        /// <summary>
        /// 收费说明
        /// </summary>
        [Display(Name = "收费说明")]
        public string ChargeDescription { get; set; }

        public string ChargeDescriptionText { get; set; }


    }
}
