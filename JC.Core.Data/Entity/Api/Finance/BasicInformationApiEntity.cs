using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 基础资料表
    /// </summary>
    [Description("基础资料表实体")]
    public class BasicInformationApiEntity
    {
        /// <summary>
        /// 基础资料Id
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        public string installationmode { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carnum { get; set; }

        /// <summary>
        /// 第二车牌号
        /// </summary>
        public string secondcarnum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string selfmadenumber { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        public string costomerunit { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomertype { get; set; }

        /// <summary>
        /// SIM 卡号
        /// </summary>
        public string simid { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        public string terminalid { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string framenumber { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        public string motorcade { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string equipmentname { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public string installdatestr { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string departmentname { get; set; }

        /// <summary>
        /// 安装业务员
        /// </summary>
        public string business { get; set; }

        /// <summary>
        /// 入账业务员
        /// </summary>
        public string entrybusiness { get; set; }

        /// <summary>
        /// 第一签约人（业务员）
        /// </summary>
        public string firstsigner { get; set; }

        /// <summary>
        /// 第一签约时间
        /// </summary>
        public string firstsigningtimestr { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public string platformtype { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public decimal? servicefee { get; set; }

        /// <summary>
        /// 服务费单位（月/年）
        /// </summary>
        public string servicefeeunit { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        public string paymentmode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        public decimal? installfee { get; set; }

        /// <summary>
        /// 上次缴费时间
        /// </summary>
        public string thistimepaydatestr { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        public string nexttimepaydatestr { get; set; }

        /// <summary>
        /// 最后入账时间
        /// </summary>
        public string lastpaydatestr { get; set; }

        /// <summary>
        /// 使用状态（在网、退网、暂停）
        /// </summary>
        public string usestate { get; set; }

        // <summary>
        /// 退网/暂停时间
        /// </summary>
        public string usestatedatestr { get; set; }

        /// <summary>
        /// 车主联系方式
        /// </summary>
        public string contactmode { get; set; }

        /// <summary>
        /// 市场费
        /// </summary>
        public decimal? marketfee { get; set; }

        /// <summary>
        /// 是否已挂账(true 挂账、false 未挂账)
        /// </summary>
        public string isaccount { get; set; }

        /// <summary>
        /// 审核状态【已审核、未审核】
        /// </summary>
        public string checkstatus { get; set; }

        /// <summary>
        /// 过期状态
        /// </summary>
        public string overduestatus { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        public string cartype { get; set; }
    }
}
