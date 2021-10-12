
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;
using JC.Core.Models.CKSIMInfo;
using System.Collections.Generic;
using JC.Core.Models.XJData;

namespace JC.Core.Models
{
    /// <summary>
    /// 手机安装列表展示形式Dto(主)
    /// </summary>
    public class AppInstallListDto
	{
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户名称+仓库sim卡车辆数
        /// </summary>
        [Display(Name = "客户名称")]
        public String CostomerNameAndCount { get; set; }

        /// <summary>
        /// 客户姓名
        /// </summary>
        [Display(Name = "客户姓名")]
        public String CostomerName { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Display(Name = "联系人电话")]
        public String ContactsPhone { get; set; }

        /// <summary>
        /// 是否是项目负责人
        /// </summary>
        [Display(Name = "是否是项目负责人标识")]
        public bool YNXMPerson { get; set; }

        //车辆数集合
        public  List<AppCKSIMInfoDto> AppCKSIMInfoList { get; set; }

        //配件集合
        public List<AppPartstDto> AppPartstList { get; set; }

    }
}
