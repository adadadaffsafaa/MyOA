using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.ExitWebTask
{
    /// <summary>
    /// 退网任务搜查询字段
    /// </summary>
    public class ExitWebTaskFiters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 用户id集合
        /// </summary>
        public List<string> UserIdList { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string CostomerUnit { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        public string HandleState { get; set; }

        /// <summary>
        /// 退网任务更新金额处理状态
        /// </summary>
        public string ExitWebUpdateMoneyState { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 变更后车牌号
        /// </summary>
        public string ChangeCarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 所属业务员
        /// </summary>
        public string BelongingBusiness { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 开始下单时间
        /// </summary>
        public DateTime? StartCreateDateTime { get; set; }

        /// <summary>
        /// 结束下单时间
        /// </summary>
        public DateTime? EndCreateDateTime { get; set; }

        /// <summary>
        /// 下次缴费开始时间
        /// </summary>
        public DateTime? StartNextTimePayDate { get; set; }

        /// <summary>
        /// 下次缴费结束时间
        /// </summary>
        public DateTime? EndNextTimePayDate { get; set; }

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

        /// <summary>
        /// 车牌号数组
        /// </summary>
        public string[] CarNumArray { get; set; }

        /// <summary>
        /// 车载号数组
        /// </summary>
        public string[] TerminalIDArray { get; set; }

        /// <summary>
        /// 批量查询ID
        /// </summary>
        public string BatchQueryId { get; set; }

        /// <summary>
        /// 批量下单ID
        /// </summary>
        public string BatchPlaceOrderId { get; set; }

        /// <summary>
        /// 是否拥有查看个人车辆所有的角色
        /// </summary>
        public bool IsPrivateCarFlag { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 是否拥有超级管理员的角色
        /// </summary>
        public bool IsSuperAdminFlag { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 创建人Id
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        public string UseState { get; set; }

        /// <summary>
        /// 是否处理页面
        /// </summary>
        public Boolean IsHandlePage { get; set; }
    }
}
