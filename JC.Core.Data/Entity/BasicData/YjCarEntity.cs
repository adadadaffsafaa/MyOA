using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("油检车辆信息")]
    /// <summary>
    /// 巡检用户实体
    /// </summary>
    public class YjCarEntity : BaseEntity
    {
        /// <summary>
        /// 终端ID
        /// </summary>
        [Description("终端ID")]
        public string TerminalId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string SelfMadeNumber { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        [Description("司机电话")]
        public string DrivePhoneNum { get; set; }

        /// <summary>
        /// 油箱长
        /// </summary>
        [Description("油箱长")]
        public decimal TankLong { get; set; }

        /// <summary>
        /// 油箱宽
        /// </summary>
        [Description("油箱宽")]
        public decimal TankWide { get; set; }

        /// <summary>
        /// 油箱高
        /// </summary>
        [Description("油箱高")]
        public decimal TankHigh { get; set; }

        /// <summary>
        /// 是否有油针
        /// </summary>
        [Description("是否有油针")]
        public bool IsNeedle { get; set; }

        /// <summary>
        /// 油针高度
        /// </summary>
        [Description("油针高度")]
        public decimal OilNeedleHigh { get; set; }

        /// <summary>
        /// 是否是泵车
        /// </summary>
        [Description("是否是泵车")]
        public bool IsPumpCar { get; set; }


        /// <summary>
        /// 账号名称
        /// </summary>
        [Description("账号名称")]
        public string Account { get; set; }

        /// <summary>
		/// 车百路账号ID
		/// </summary>
		[Description("车百路账号ID")]
        public string CBL_AccountId { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string MotorcadeName { get; set; }

        /// <summary>
        /// 车百路车队Id
        /// </summary>
        [Description("车百路车队Id")]
        public string CBL_MotorcadeId { get; set; }

        /// <summary>
        /// 油检车辆数
        /// </summary>
        [Description("油检车辆数")]
        public int YjCarnumber { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string CustomerLevel { get; set; }

        /// <summary>
        /// 所属区域
        /// </summary>
        [Description("所属区域")]
        public string Region { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Description("车队联系人")]
        public string MotorcadeContacts { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Description("老板电话")]
        public string BoosPhoneNum { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 沟通天数
        /// </summary>
        [Description("沟通天数")]
        public int CommunicateDays { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        [Description("维护天数")]
        public int MaintainDays { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }


        /// <summary>
        /// 服务标准
        /// </summary>
        [Description("服务标准")]
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 是否第一次循环
        /// </summary>
        [Description("是否第一次循环")]
        public bool Isfirst { get; set; }

        /// <summary>
        /// 上次结束时间
        /// </summary>
        [Description("上次结束时间")]
        public DateTime Lasttime { get; set; }

        /// <summary>
        /// SimId
        /// </summary>
        [Description("SimId")]
        public string SimId { get; set; }

        /// <summary>
        /// 上次油量最大值
        /// </summary>
        [Description("上次油量最大值")]
        public decimal Lastoilmax { get; set; }

        /// <summary>
        /// 上次油量最大值时间
        /// </summary>
        [Description("上次油量最大值时间")]
        public DateTime Lastoilmaxdate { get; set; }

        /// <summary>
        /// 油检车状态 0：正常；1：0欧；2: 车跑直线；3：油量下降；4：油量上升；5：曲线凌乱
        /// </summary>
        [Description("油检车状态")]
        public int Oilstate { get; set; }

        /// <summary>
        /// 异常开始时间
        /// </summary>
        [Description("异常开始时间")]
        public DateTime Unstartime { get; set; }

        /// <summary>
        /// 异常油量数
        /// </summary>
        [Description("异常油量数")]
        public decimal Unoilnum { get; set; }

        /// <summary>
        /// 上升油量
        /// </summary>
        [Description("上升油量")]
        public decimal RiseOil { get; set; }

        /// <summary>
        /// 下降油量
        /// </summary>
        [Description("下降油量")]
        public decimal DeclineOil { get; set; }

        /// <summary>
        /// 上升时间
        /// </summary>
        [Description("上升时间")]
        public string RiseTime { get; set; }

        /// <summary>
        /// 下降时间
        /// </summary>
        [Description("下降时间")]
        public string DeclineTime { get; set; }

        /// <summary>
        /// 次数
        /// </summary>
        [Description("次数")]
        public int Frequency { get; set; }

        /// <summary>
        /// 波动时间
        /// </summary>
        [Description("波动时间")]
        public string WaveTime { get; set; }


        /// <summary>
        /// 用户Id
        /// </summary>
         [Description("用户Id")]
        public string UserId { get; set; }

        public class YjcarComparer : IEqualityComparer<YjCarEntity>
        {
            // Products are equal if their names and product numbers are equal.
            public bool Equals(YjCarEntity x, YjCarEntity y)
            {

                //Check whether the compared objects reference the same data.
                if (Object.ReferenceEquals(x, y)) return true;

                //Check whether any of the compared objects is null.
                if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                    return false;

                //Check whether the products' properties are equal.
                return x.Id == y.Id;
            }

            // If Equals() returns true for a pair of objects
            // then GetHashCode() must return the same value for these objects.

            public int GetHashCode(YjCarEntity yjCarEntity)
            {
                //Check whether the object is null
                if (Object.ReferenceEquals(yjCarEntity, null)) return 0;

                //Get hash code for the Name field if it is not null.
                int hashYJCarId = yjCarEntity.Id.GetHashCode();

                //Get hash code for the Code field.
                //int hashCKSIMInfoInstallID = installCKSIMInfoDto.InstallID.GetHashCode();

                //Calculate the hash code for the product.
                return hashYJCarId;
            }
        }

    }
}
