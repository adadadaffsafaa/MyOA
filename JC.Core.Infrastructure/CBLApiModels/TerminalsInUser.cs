using System;

namespace JC.Core.Infrastructure.CBLApiModels
{
    public class TerminalsInUser
	{
		/// <summary>
		/// 终端记录唯一编号
		/// </summary>
		public int TERMINALS_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 用户记录唯一编码
		/// </summary>
		public string USER_ID
		{
			get;
			set;
		}

		/// <summary>
		/// 创建时间
		/// </summary>
		public DateTime? CREATE_TIME
		{
			get;
			set;
		}

		/// <summary>
		/// 
		/// </summary>
		public DateTime? CreateTime
		{
			get;
			set;
		}

		/// <summary>
		/// SIMID或设备IMEI(终端编号)
		/// </summary>
		public string SIM_ID
		{
			get;
			set;
		}
	}
}
