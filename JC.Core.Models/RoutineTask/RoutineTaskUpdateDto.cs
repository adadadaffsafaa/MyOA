using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.RoutineTask
{

	public class RoutineTaskUpdateDto
	{
				/// <summary>
		/// 任务类型（报表、销售、报停、退网）
		/// </summary>
		[Display(Name = "任务类型（报表、销售、报停、退网）")]
		public String TaskType {get;set;}

		/// <summary>
		/// 财务处理状态（已处理、跟进）
		/// </summary>
		[Display(Name = "财务处理状态（已处理、跟进）")]
		public String FinanceHandleState {get;set;}

		/// <summary>
		/// 客服处理状态（已处理、跟进）
		/// </summary>
		[Display(Name = "客服处理状态（已处理、跟进）")]
		public String CustomerHandleState {get;set;}

		/// <summary>
		/// 客户单位
		/// </summary>
		[Display(Name = "客户单位")]
		public String CostomerUnit {get;set;}

		/// <summary>
		/// 客户姓名
		/// </summary>
		[Display(Name = "客户姓名")]
		public String CostomerName {get;set;}

		/// <summary>
		/// 联系电话
		/// </summary>
		[Display(Name = "联系电话")]
		public String ContactTel {get;set;}

		/// <summary>
		/// 客户类型
		/// </summary>
		[Display(Name = "客户类型")]
		public String CostomerType {get;set;}

		/// <summary>
		/// 下单人
		/// </summary>
		[Display(Name = "下单人")]
		public String OaOperator {get;set;}

		/// <summary>
		/// 下单时间
		/// </summary>
		[Display(Name = "下单时间")]
		public DateTime Ordertime {get;set;}

		/// <summary>
		/// 业务负责人ID
		/// </summary>
		[Display(Name = "业务负责人ID")]
		public String BusinessId {get;set;}

		/// <summary>
		/// 业务负责人
		/// </summary>
		[Display(Name = "业务负责人")]
		public String Bussiness {get;set;}

		/// <summary>
		/// 任务描述
		/// </summary>
		[Display(Name = "任务描述")]
		public String TaskDescribe {get;set;}

		/// <summary>
		/// 财务跟进情况（内容+操作人+操作时间）
		/// </summary>
		[Display(Name = "财务跟进情况（内容+操作人+操作时间）")]
		public String FinanceFollowSituation {get;set;}

		/// <summary>
		/// 客服跟进情况（内容+操作人+操作时间）
		/// </summary>
		[Display(Name = "客服跟进情况（内容+操作人+操作时间）")]
		public String CostomerFollowSituation {get;set;}

		/// <summary>
		/// 附件
		/// </summary>
		[Display(Name = "附件")]
		public String Enclosure {get;set;}

		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id {get;set;}

		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public DateTime CreateDateTime {get;set;}

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator {get;set;}

		/// <summary>
		/// 更新人
		/// </summary>
		[Display(Name = "更新人")]
		public String Updater {get;set;}

		/// <summary>
		/// 更新时间
		/// </summary>
		[Display(Name = "更新时间")]
		public DateTime? UpdateTime {get;set;}

		/// <summary>
		/// 是否删除
		/// </summary>
		[Display(Name = "是否删除")]
		public bool IsDeleted {get;set;}

		/// <summary>
		/// 流转人
		/// </summary>
		[Display(Name = "流转人")]
		public String TransferOperator { get; set; }



	}
}
