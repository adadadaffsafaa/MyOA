using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 维护数据Entity
    /// </summary>
    [Description("维护跟进信息")]
    public class MaintainDataApiEntity : BaseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime createdatetime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        public string creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? updatetime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool isdeleted { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string costomername { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string costomerlevel { get; set; }


        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string costomertype { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        public string area { get; set; }


        /// <summary>
        /// 维护级别
        /// </summary>
        [Description("维护级别")]
        public string maintainlevel { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        [Description("是否安排维护")]
        public string ismaintain { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        [Description("技术是否完成")]
        public string isover { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string motorcadename { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Description("车队联系人")]
        public string motorcadetel { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Description("老板电话")]
        public string bosstel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string bussiness { get; set; }

        /// <summary>
        /// 业务员ID
        /// </summary>
    //    public string businessid { get; set; }

        /// <summary>
        /// 处理情况
        /// </summary>
        [Description("处理情况")]
        public string processmess { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Description("责任人")]
        public string dutyman { get; set; }

        /// <summary>
        /// 本次联系人
        /// </summary>
        [Description("本次联系人")]
        public string thiscontact { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string thisdrivertel { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Description("技服")]
        public string workman { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Description("技服")]
        public string workman1 { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string carnum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string carnumber { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        [Description("司机电话")]
        public string drivertel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Description("异常类型")]
        public string abnormaltype { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Description("异常时间")]
        public DateTime? abnormaltime { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Description("异常时长")]
        public string abnormaldate { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Description("维护注意事项")]
        public string maintainmatter { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Description("故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 维护跟进情况
        /// </summary>
        [Description("维护跟进情况")]
        public string maintainMess { get; set; }

        /// <summary>
        /// 近5次维护情况
        /// </summary>
        [Description("近5次维护情况")]
        public string q5maintainmess { get; set; }

        /// <summary>
        /// 原因
        /// </summary>
        [Description("原因")]
        public string reason { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string remarks { get; set; }

        /// <summary>
        /// 异常车辆数据表ID
        /// </summary>
        [Description("异常车辆数据表ID")]
        public string carAbnormal_id { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Description("本次跟进情况")]
        public string thismaintainmess { get; set; }

        /// <summary>
        /// 客户签名
        /// </summary>
        [Description("客户签名")]
        public string khautograph { get; set; }

        /// <summary>
        /// 维护心得
        /// </summary>
        [Description("维护心得")]
        public string sharemess { get; set; }

        /// <summary>
        /// 采取心得
        /// </summary>
        [Description("采取心得")]
        public string takesharemess { get; set; }

        /// <summary>
        /// 是否结单
        /// </summary>
        [Description("是否结单")]
        public string isnystatement { get; set; }

        /// <summary>
        /// 技术建议
        /// </summary>
        [Description("技术建议")]
        public string technicalproposal { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Description("维护日期")]
        public DateTime? maintaindate { get; set; }

        //2020-4-15移动端，当前维护任务添加字段_____________
        /// <summary>
        /// 是否人为破坏
        /// </summary>
        [Description("是否人为破坏")]
        public string ynartificialdestruction { get; set; }

        /// <summary>
        /// 拍照留证
        /// </summary>
        [Description("拍照留证")]
        public string photographurl { get; set; }

        /// <summary>
        /// 是否更换配件
        /// </summary>
        [Description("是否更换配件")]
        public string ynreplacementparts { get; set; }

        /// <summary>
        /// 配件信息
        /// </summary>
        [Description("配件信息")]
        public string partsinfo { get; set; }

        /// <summary>
        /// 设备种类
        /// </summary>
        [Description("设备种类")]
        public string sbtype { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Description("设备型号")]
        public string sbtmodel { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Description("设备类型")]
        public string sblx { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string simnumber { get; set; }

        /// <summary>
        /// Sim卡号-其他情况
        /// </summary>
        [Description("sim卡其他情况")]
        public string simother { get; set; }

        /// <summary>
        /// 沟通心得
        /// </summary>
        [Description("沟通心得")]
        public string communicateexperience { get; set; }

        /// <summary>
        /// 定位地址
        /// </summary>
        [Description("定位地址")]
        public string gpsaddress { get; set; }


        //-----------------2020-10-16-------------------
        /// <summary>
        /// 录单人
        /// </summary>
        [Description("录单人")]
        public string recorder { get; set; }

        /// <summary>
        /// 录单时间
        /// </summary>
        [Description("录单时间")]
        public string recordertime { get; set; }

    }
}
