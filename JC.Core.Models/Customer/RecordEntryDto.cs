using System;
using System.ComponentModel.DataAnnotations;


namespace JC.Core.Models.Customer
{
    public class RecordEntryDto
    {
        //-----------入账记录查询表Dto--------------

        /// <summary>
        /// 客户全称
        /// </summary>
        [Display(Name = "客户全称")]
        public String CostomerUnit { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        [Display(Name = "车辆总数")]
        public String CarSum { get; set; }

        /// <summary>
        /// 入账车辆数
        /// </summary>
        [Display(Name = "入账车辆数")]
        public String EntryCarNum { get; set; }

        /// <summary>
        /// 入账总金额
        /// </summary>
        [Display(Name = "入账总金额")]
        public decimal? EntryAmounts { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        [Display(Name = "入账金额")]
        public decimal? EntryAmount { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CustomerType { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        [Display(Name = "入账业务员")]
        public String EntryBusiness { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        [Display(Name = "费用类型")]
        public String CostType { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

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
        /// 基础资料id
        /// </summary>
        [Display(Name = "基础资料id")]
        public String BasicInformationId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public String CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        [Display(Name = "车载号")]
        public String TerminalID { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        [Display(Name = "入账时间")]
        public DateTime? EntryDate { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        [Display(Name = "入账方式")]
        public String EntryType { get; set; }

        /// <summary>
        /// 生成数据数量是否异常
        /// </summary>
        [Display(Name = "生成数据数量是否异常")]
        public bool DataGenerateNumberIsError { get; set; }
    }
}
