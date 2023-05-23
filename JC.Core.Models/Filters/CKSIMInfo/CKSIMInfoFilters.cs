using System;

namespace JC.Core.Models.Filters.CKSIMInfo
{
    public class CKSIMInfoFilters :BaseFilter
    {

        /// <summary>
        /// 业务负责人
        /// </summary>
        public string bussiness { get; set; }

        /// <summary>
        /// 客户单位
        /// </summary>
        public string costomerunit { get; set; }

        /// <summary>
        /// 负责人/职务
        /// </summary>
        public string costomerName { get; set; }


        /// <summary>
        /// 协调是否派单
        /// </summary>
        public string xtynDistributeLeaflets { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        public string jsynComplete { get; set; }
       

        /// <summary>
        /// 协调是否审核
        /// </summary>
        public string xtynExamine { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        public string ynPlatform { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string carNum { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        public string equipment { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string equipmentID { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string frameNumber { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        public string workMan { get; set; }


        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? installTime{ get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? installTime_end { get; set; }

        /// <summary>
        /// 协调审核日期
        /// </summary>
        public DateTime? shCompleteTime { get; set; }

        /// <summary>
        /// 协调审核日期
        /// </summary>
        public DateTime? shCompleteTime_end { get; set; }

        /// <summary>
        /// 技术完成日期
        /// </summary>
        public DateTime? jfCompleteTime { get; set; }

        /// <summary>
        /// 技术完成日期
        /// </summary>
        public DateTime? jfCompleteTime_end { get; set; }

        /// <summary>
        /// 上平台日期开始-主表
        /// </summary>
        public DateTime? upperPlatform { get; set; }

        /// <summary>
        /// 上平台日期开始-主表
        /// </summary>
        public DateTime? upperPlatform_end { get; set; }

        /// <summary>
        /// 上平台日期-子表
        /// </summary>
        public DateTime? ptCompleteTime { get; set; }

        /// <summary>
        /// 上平台日期-子表
        /// </summary>
        public DateTime? ptCompleteTime_end { get; set; }

        /// <summary>
        /// 平台
        /// </summary>
        public string   platform { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        public bool YNPlatformNameHY { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        public string YNPlatformNameHYText { get; set; }

      

        /// <summary>
        /// 协调审核日期
        /// </summary>
        public DateTime? ordertime { get; set; }

        /// <summary>
        /// 协调审核日期
        /// </summary>
        public DateTime? ordertime_end { get; set; }

        /// <summary>
        /// 处理情况
        /// </summary>
        public string Treatment { get; set; }

        /// <summary>
        /// 安装联系电话
        /// </summary>
        public string vehicleOwnerTel { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        public string installArea { get; set; }

    }
}
