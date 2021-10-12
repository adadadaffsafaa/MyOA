using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{

    public class ClassFieldUpdateDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 实体类型名称
        /// </summary>
        [Display(Name = "实体类型名称")]
        public String ClassName { get; set; }

        /// <summary>
        /// 实体名称
        /// </summary>
        [Display(Name = "实体名称")]
        public String EntityName { get; set; }

        /// <summary>
        /// 实体字段
        /// </summary>
        [Display(Name = "实体字段")]
        public String EntityField { get; set; }

        /// <summary>
        /// 实体字段描述
        /// </summary>
        [Display(Name = "实体字段描述")]
        public String EntityFieldDescribe { get; set; }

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
    }
}
