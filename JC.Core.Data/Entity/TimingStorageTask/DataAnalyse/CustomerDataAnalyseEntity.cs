using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.TimingStorageTask.DataAnalyse
{
    /// <summary>
    /// 客户管理数据分析实体
    /// </summary>
    [Description("客户管理数据分析实体")]
    public class CustomerDataAnalyseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("是否删除")]
        public bool IsDeleted { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        [Description("用户id")]
        public string UserId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [Description("用户姓名")]
        public string UserName { get; set; }

        /// <summary>
        /// 小组id
        /// </summary>
        [Description("小组id")]
        public string GroupId { get; set; }

        /// <summary>
        /// 小组姓名
        /// </summary>
        [Description("小组姓名")]
        public string GroupName { get; set; }

        /// <summary>
        /// 部门id
        /// </summary>
        [Description("部门id")]
        public string DepartmentId { get; set; }

        /// <summary>
        /// 部门姓名
        /// </summary>
        [Description("部门姓名")]
        public string DepartmentName { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Description("开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [Description("结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 新增行业客户数
        /// </summary>
        [Description("新增行业客户数")]
        public int IndustryCustomerSum { get; set; }

        /// <summary>
        /// 新增意向客户数
        /// </summary>
        [Description("新增意向客户数")]
        public int IntentionCustomerSum { get; set; }

        /// <summary>
        /// 新增渠道客户数
        /// </summary>
        [Description("新增渠道客户数")]
        public int ChannelCustomerSum { get; set; }

        /// <summary>
        /// 新增代办客户数
        /// </summary>
        [Description("新增代办客户数")]
        public int AgentCustomerSum { get; set; }

        /// <summary>
        /// 行业转意向客户数
        /// </summary>
        [Description("行业转意向客户数")]
        public int ShiftIntentionCustomerSum { get; set; }

        /// <summary>
        /// 意向转行业客户数
        /// </summary>
        [Description("意向转行业客户数")]
        public int ShiftIndustryCustomerSum { get; set; }
    }
}
