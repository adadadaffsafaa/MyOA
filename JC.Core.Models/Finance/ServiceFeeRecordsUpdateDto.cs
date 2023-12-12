using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class ServiceFeeRecordsUpdateDto
    {
        /// <summary>
        /// 基础资料表Id
        /// </summary>
        [Display(Name = "基础资料表Id")]
        public String BasicInformationId { get; set; }

        /// <summary>
        /// 新装表Id
        /// </summary>
        [Display(Name = "新装表Id")]
        public String InstallId { get; set; }

        /// <summary>
        /// 批量Id
        /// </summary>
        [Display(Name = "批量Id")]
        public String BatchId { get; set; }

        /// <summary>
        /// Id集
        /// </summary>
        [Display(Name = "Id集")]
        public String Ids { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Display(Name = "隶属车队")]
        public String MotorCade { get; set; }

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
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfMadeNumber { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public String EquipmentName { get; set; }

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

        public String FirstSigningTimeStr { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        [Display(Name = "安装日期")]
        public DateTime? InstallDate { get; set; }

        public String InstallDateStr { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        [Display(Name = "应收金额")]
        public decimal? ReceivableAmount { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        public String EntryDateStr { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public String CostType { get; set; }

        /// <summary>
        /// 本次应缴费时间(对应基础资料表的下次缴费时间)
        /// </summary>
        [Display(Name = "本次应缴费时间")]
        public DateTime? ThisTimePayDate { get; set; }

        public string ThisTimePayDateStr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        public String NextTimePayDateStr { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [Display(Name = "优惠金额")]
        public decimal? PreferentialAmount { get; set; }

        /// <summary>
        /// 优惠月数
        /// </summary>
        [Display(Name = "优惠月数")]
        public Int32 PreferentialMonths { get; set; }

        /// <summary>
        /// 是否异常（默认false）
        /// </summary>
        [Display(Name = "是否异常")]
        public bool IsAbnormal { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public String Remarks { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        [Display(Name = "市场费")]
        public decimal? MarketFee { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        [Display(Name = "审核状态")]
        public String CheckStatus { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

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

        ///------------对应基础资料审核之前的数据-----------------------------
        /// <summary>
        /// 基础资料审核之前的上次缴费时间
        /// </summary>
        [Display(Name = "上次缴费时间（审核前）")]
        public DateTime? OldThisTimePayDate { get; set; }

        public string OldThisTimePayDateStr { get; set; }

        /// <summary>
        /// 基础资料审核之前的下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间（审核前）")]
        public DateTime? OldNextTimePayDate { get; set; }

        public string OldNextTimePayDateStr { get; set; }

        /// <summary>
        /// 基础资料审核之前的最后入账时间
        /// </summary>
        [Display(Name = "最后入账时间（审核前）")]
        public DateTime? OldLastPayDate { get; set; }

        /// <summary>
        /// 基础资料审核之前的市场费
        /// </summary>
        [Display(Name = "市场费（审核前）")]
        public decimal? OldMarketFee { get; set; }

        /// <summary>
        /// 基础资料审核之前的最后入账时间
        /// </summary>
        [Display(Name = "最后入账时间（审核前）")]
        public string OldEntryBusinessId { get; set; }

        /// <summary>
        /// 基础资料审核之前的最后入账时间
        /// </summary>
        [Display(Name = "最后入账时间（审核前）")]
        public string OldEntryBusiness { get; set; }

        public string OldLastPayDateStr { get; set; }

        /// <summary>
        /// 基础资料审核之前的服务费
        /// </summary>
        [Display(Name = "服务费（审核前）")]
        public decimal? OldServiceFee { get; set; }
        ///----------------------------------------------------------------
    }
}
