using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.Filters.Install
{
    public class InstallFilters :BaseFilter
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
        /// 客户名称
        /// </summary>
        public string costomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomerType { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        public string installArea { get; set; }
      
        /// <summary>
        /// 是否安排安装
        /// </summary>
        public string isdistributeLeaflets { get; set; }

        /// <summary>
        /// 开始安装日期
        /// </summary>
        public DateTime? startInstallationTime { get; set; }

        /// <summary>
        /// 开始安装日期
        /// </summary>
        public DateTime? startInstallationTime_end { get; set; }

        /// <summary>
        /// 下单日期
        /// </summary>
        public DateTime? ordertime { get; set; }

        /// <summary>
        /// 下单日期
        /// </summary>
        public DateTime? ordertime_end { get; set; }


        /// <summary>
        /// 备货情况
        /// </summary>
        public string isStock { get; set; }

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
        /// 上平台情况
        /// </summary>
        public string onThePlatform { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        public string newAndOldCostomer { get; set; }

        /// <summary>
        /// 帐号
        /// </summary>
        public string account { get; set; }



        /// <summary>
        /// 平台处理日期
        /// </summary>
        public DateTime? ptStartTime { get; set; }

        /// <summary>
        /// 平台处理日期
        /// </summary>
        public DateTime? ptStartTime_end { get; set; }


        /// <summary>
        /// 计划安装日期
        /// </summary>
        public DateTime? plannedInstallationTime { get; set; }

        /// <summary>
        /// 计划安装日期
        /// </summary>
        public DateTime? plannedInstallationTime_end { get; set; }

        /// <summary>
        /// 帐号
        /// </summary>
        public string xJAreaName { get; set; }

        /// <summary>
        /// 是否查阅
        /// </summary>
        public string YNConsult { get; set; }

        /// <summary>
        /// 数量是否异常
        /// </summary>
        public string NumberYNAbnormal { get; set; }

        /// <summary>
        /// 安装是否异常
        /// </summary>
        public string InstallAbnormal { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string FrameNumber { get; set; }

        /// <summary>
        /// 是否结单
        /// </summary>
        public string Iscomplete { get; set; }

        /// <summary>
        /// 安联系电话
        /// </summary>
        public string VehicleOwnerTel { get; set; }


    }
}
