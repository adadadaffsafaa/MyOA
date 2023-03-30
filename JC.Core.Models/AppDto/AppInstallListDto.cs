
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
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public String Bussiness { get; set; }

        /// <summary>
        /// 是否是项目负责人
        /// </summary>
        [Display(Name = "是否是项目负责人标识")]
        public bool YNXMPerson { get; set; }

        //车辆数集合
        public  List<AppCKSIMInfoDto> AppCKSIMInfoList { get; set; }

        //配件集合
        public List<AppPartstDto> AppPartstList { get; set; }

        /// <summary>
        /// 安装电话
        /// </summary>
        [Display(Name = "安装电话")]
        public String VehicleOwnerTel { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        [Display(Name = "负责人电话")]
        public String ContactTel { get; set; }

        /// <summary>
        /// 安装地址
        /// </summary>
        [Display(Name = "安装地址")]
        public String InstallAdress { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        [Display(Name = "客户付款情况")]
        public String CustomerPayment { get; set; }

        /// <summary>
        /// 代收金额
        /// </summary>
        [Display(Name = "代收金额")]
        public decimal? CollectingAmount { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        [Display(Name = "是否带证明")]
        public string IsTakeProve { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        [Display(Name = "是否带合同")]
        public string IsTakeContract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        [Display(Name = "是否需要转网")]
        public string IsNeedTurnTheNet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        [Display(Name = "是否搜集货运资料")]
        public string IsCollectFreightInfo { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Display(Name = "安装模式")]
        public String InstallationMode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        [Display(Name = "安装标准")]
        public String InstallationStandard { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        [Display(Name = "开始安装时间")]
        public String StartInstallationTime { get; set; }

        /// <summary>
        /// 派单说明
        /// </summary>
        [Display(Name = "派单说明")]
        public String DispatchInstructions { get; set; }


    }
}
