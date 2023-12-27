using System;

namespace JC.Core.Models.Filters.Customer
{
    public class IndustryCustomerMessageEditFilters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 所选车辆主键id数组
        /// </summary>
        public string[] SelectedIdArray { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }


        /// <summary>
        /// 批量主键id字符串
        /// </summary>
        public string IdArray { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 客户全称
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 下次缴费时间开始
        /// </summary>
        public DateTime? StartNextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费时间截至
        /// </summary>
        public DateTime? EndNextTimePayDate { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public decimal Money { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        public int CarCount { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        public decimal? InstallFee { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 服务起始时间
        /// </summary>
        public DateTime? ServiceBeginTime { get; set; }

        /// <summary>
        /// 服务截至时间
        /// </summary>
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public string Month { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 展示备注
        /// </summary>
        public string ShowRemarks { get; set; }

        /// <summary>
        /// 批量编辑所选车辆
        /// </summary>
        public string BatchRemarks { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        public string MotorCade { get; set; }

        /// <summary>
        /// 当前年份
        /// </summary>
        public string NowTimeYear { get; set; }

        /// <summary>
        /// 当前时间(yyyy-MM-dd)
        /// </summary>
        public string NowTime { get; set; }

        /// <summary>
        /// 业务联系人
        /// </summary>
        public string BusinessContacts { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal? AllMoney { get; set; }

        /// <summary>
        /// 总金额大写
        /// </summary>
        public string AllMoneyChinese { get; set; }

        /// <summary>
        /// 是否根据基础资料Id过滤数据
        /// </summary>
        public bool FilterBasicInformationId { get; set; } = false;

        /// <summary>
        /// 基础资料Id数组
        /// </summary>
        public string[] BasicInformationIdArray { get; set; }

        /// <summary>
        /// 车辆信息join字符串
        /// </summary>
        public string[] ArrJoin { get; set; }

        /// <summary>
        /// 是否批量查询
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 优惠金额（默认0）
        /// </summary>
        public decimal? PreferentialAmount { get; set; } = 0;

        /// <summary>
        /// 优惠月数（默认0）
        /// </summary>
        public int PreferentialMonths { get; set; } = 0;

        /// <summary>
        /// 使用状态
        /// </summary>
        public string UseState { get; set; }

        /// <summary>
        /// 表单类型
        /// </summary>
        public string FromType { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }
    }
}
