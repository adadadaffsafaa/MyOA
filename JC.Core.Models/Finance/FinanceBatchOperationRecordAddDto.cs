using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Finance
{
    public class FinanceBatchOperationRecordAddDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [Display(Name = "主键Id")]
        public String Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 模块
        /// </summary>
        [Display(Name = "模块")]
        public string Modular { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        [Display(Name = "页面名称")]
        public string PageName { get; set; }

        /// <summary>
        /// 功能
        /// </summary>
        [Display(Name = "功能")]
        public string Function { get; set; }

        /// <summary>
        /// 批量Id集
        /// </summary>
        [Display(Name = "批量Id集")]
        public string BatchIds { get; set; }

        /// <summary>
        /// 批量编辑内容
        /// </summary>
        [Display(Name = "批量编辑内容")]
        public string BatchEditContent { get; set; }
    }
}
