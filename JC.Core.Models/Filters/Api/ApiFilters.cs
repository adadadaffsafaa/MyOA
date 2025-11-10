using JC.Core.Models.ExitWebTask;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace JC.Core.Models.Filters.Api
{
    /// <summary>
    /// API参数集
    /// </summary>
    public class ApiFilters : BaseFilter
    {
        /// <summary>
        /// 跟进模式（客户跟进、费用跟进）
        /// </summary>
        public string FollowUpMode { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 日期字符串(只含年月)
        /// </summary>
        public string DateStr { get; set; }


        /// <summary>
        /// 费用类型（安装费或服务费）
        /// </summary>
        public string CostType { get; set; }

        /// <summary>
        /// 时间类型（近三月、超三月、本月、已到期）
        /// </summary>
        public string DateType { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public string[] Ids { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 前端传过来的搜索值
        /// </summary>
        public string SearchValue { get; set; }

        /// <summary>
        /// 查询内容
        /// </summary>
        public string SearchContent { get; set; }

        /// <summary>
        /// 分隔符
        /// </summary>
        public string Separator { get; set; }

        /// <summary>
        /// 查询方式
        /// </summary>
        public string SearchType { get; set; }

        /// <summary>
        /// 跟进的类型(全部，超三个月，超三个月VIP，预约已到期，预约即将到期)
        /// </summary>
        public string FollowUpTimeScope { get; set; }

        /// <summary>
        /// 客户的类型（行业，意向）
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// 客户档案id
        /// </summary>
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 跟进人Id
        /// </summary>
        public string FollowUpPersonId { get; set; }

        /// <summary>
        /// 拜访对像（职称）
        /// </summary>
        public string ProFessionalTitles { get; set; }

        /// <summary>
        /// 客户联系人
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 客户联系电话
        /// </summary>
        public string ContactNumber { get; set; }

        /// <summary>
        /// 跟进类型
        /// </summary>
        public string FollowUpType { get; set; }

        /// <summary>
        /// 上次跟进时间
        /// </summary>
        public string LastFollowUpDate { get; set; }

        /// <summary>
        /// 下次跟进时间
        /// </summary>
        public string NextFollowUpDate { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 跟进描述
        /// </summary>
        public string FollowUpDescription { get; set; }

        /// <summary>
        /// 字典名称
        /// </summary>
        public string Typegroupname { get; set; }

        /// <summary>
        /// 入账id
        /// </summary>
        public string IndustryCustomerAccountId { get; set; }

        /// <summary>
        /// 车牌号数组字符串
        /// </summary>
        public string CarNumArrayStr { get; set; }

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组字符串
        /// </summary>
        public string TerminalIDArrayStr { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 是否要更改下次缴费时间
        /// </summary>
        public string IsUpdateNextTimePayDate { get; set; }

        /// <summary>
        /// 服务截止时间数组字符串
        /// </summary>
        public string ServiceEndTimeArrayStr { get; set; }

        /// <summary>
        /// 服务截止时间数组
        /// </summary>
        public string[] ServiceEndTimeArray { get; set; }

        /// <summary>
        /// 服务起始时间数组字符串
        /// </summary>
        public string ServiceBeginTimeArrayStr { get; set; }

        /// <summary>
        /// 服务起始时间数组
        /// </summary>
        public string[] ServiceBeginTimeArray { get; set; }

        /// <summary>
        /// 车辆数
        /// </summary>
        public string CarSum { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        public string EntryMoney { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        public string EntryDate { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string EntryBusiness { get; set; }

        /// <summary>
        /// 入账业务员Id
        /// </summary>
        public string EntryBusinessId { get; set; }

        /// <summary>
        /// 实际收款人
        /// </summary>
        public string RealityCollectionPeople { get; set; }

        /// <summary>
        /// 实际收款人Id
        /// </summary>
        public string RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 是否开票
        /// </summary>
        public string IsNotInvoice { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string Principal { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        public string PrincipalPhone { get; set; }

        /// <summary>
        /// 负责人职务
        /// </summary>
        public string PrincipalDuty { get; set; }

        /// <summary>
        /// 第一签约人id
        /// </summary>
        public string FirstSignerId { get; set; }

        /// <summary>
        /// 第一签约人
        /// </summary>
        public string FirstSigner { get; set; }

        /// <summary>
        /// 第一签约人时间
        /// </summary>
        public string FirstSigningTime { get; set; }

        /// <summary>
        /// 合同开始时间
        /// </summary>
        public string ContractStartDate { get; set; }

        /// <summary>
        /// 合同结束时间
        /// </summary>
        public string ContractExpireDate { get; set; }

        /// <summary>
        /// 所属集团
        /// </summary>
        public string MemberShipGroup { get; set; }


        /// <summary>
        /// 所属业务员
        /// </summary>
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 下次跟进提醒期限
        /// </summary>
        public string NextFollowRemindTerm { get; set; }


        /// <summary>
        /// 客户级别
        /// </summary>
        public string CustomerLevel { get; set; }

        /// <summary>
        /// 客户分类
        /// </summary>
        public string IsIntention { get; set; }

        /// <summary>
        /// 客户分类字符串
        /// </summary>
        public string IsIntentionStr { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public string PreferentialAmount { get; set; }

        /// <summary>
        /// 优惠月份
        /// </summary>
        public string PreferentialMonths { get; set; }

        /// <summary>
        /// 入账备注
        /// </summary>
        public string EntryRemarks { get; set; }

        /// <summary>
        /// 开始日期字符串(只含年月)
        /// </summary>
        public string StartDateStr { get; set; }

        /// <summary>
        /// 结束日期字符串(只含年月)
        /// </summary>
        public string EndDateStr { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        public string EntryAuditState { get; set; }

        /// <summary>
        /// 时间年份
        /// </summary>
        public int DateYear { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public string DisposeState { get; set; }

        /// <summary>
        /// 是否拥有超级管理员的角色
        /// </summary>
        public bool IsSuperAdminFlag { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }

        /// <summary>
        /// 变更后的客户名称
        /// </summary>
        public string ChangeCustomerUnit { get; set; }

        /// <summary>
        /// 变更后的所属业务员
        /// </summary>
        public string ChangeBelongingBusiness { get; set; }

        /// <summary>
        /// 变更后的所属业务员id
        /// </summary>
        public string ChangeBelongingBusinessId { get; set; }

        /// <summary>
        /// 变更后的车类型
        /// </summary>
        public string ChangeCarType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 申请作废备注
        /// </summary>
        public string InvalidatedRemarks { get; set; }

        /// <summary>
        /// 申请作废审核备注
        /// </summary>
        public string InvalidatedAuditRemarks { get; set; }

        /// <summary>
        /// 变更后的id数组字符串
        /// </summary>
        public string IdArrayString { get; set; }

        /// <summary>
        /// 批量下单id
        /// </summary>
        public string BatchPlaceOrderId { get; set; }

        /// <summary>
        /// 批量申请作废id
        /// </summary>
        public string BatchInvalidatedId { get; set; }

        /// <summary>
        /// 用户小组id
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// 用户部门id
        /// </summary>
        public string DepartmentId { get; set; }

        /// <summary>
        /// 申请作废状态
        /// </summary>
        public string InvalidatedState { get; set; }

        /// <summary>
        /// 查询类型
        /// </summary>
        public string SelectType { get; set; }

        /// <summary>
        /// 车辆信息
        /// </summary>
        public List<ExitWebTaskDto> CarMessageList { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 基础资料id
        /// </summary>
        public string BasicinformationId { get; set; }

        /// <summary>
        /// 跟进内容
        /// </summary>
        public string ModifiedContent { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 查询类型
        /// </summary>
        public string FilterValue { get; set; }
    }
}
