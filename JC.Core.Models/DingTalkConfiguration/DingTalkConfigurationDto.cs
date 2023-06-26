using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.DingTalkConfiguration
{
    public class DingTalkConfigurationDto
    {
		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id { get; set; }

		/// <summary>
		/// 名称
		/// </summary>
		[Display(Name = "名称")]
        public String Name { get; set; }

        /// <summary>
		/// 创建人
		/// </summary>
		[Display(Name = "创建人")]
        public String Creator { get; set; }

        /// <summary>
		/// 修改人
		/// </summary>
		[Display(Name = "修改人")]
        public String Updater { get; set; }
    }
}
