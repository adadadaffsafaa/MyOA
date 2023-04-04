using System;

namespace JC.Core.Data.Entity.Install
{
    /// <summary>
    /// 新装表Entity
    /// </summary>
    public class InstallApiEntity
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
        /// 业务员ID
        /// </summary>
        public string businessid { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        public string bussiness { get; set; }

        /// <summary>
        /// 客户名称 
        /// </summary>
        public string costomername { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string contacttel { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        public string costomerunit { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        public string installarea { get; set; }


        /// <summary>
        /// 安装地址
        /// </summary>
        public string installaddress { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string costomertype { get; set; }

        /// <summary>
        /// 设备名称ID
        /// </summary>
        public string equipmentid { get; set; }

        /// <summary>
        /// 设备名称,与仓库通用设备名称
        /// </summary>
        public string equipment { get; set; }

        /// <summary>
        /// 常规配件ID
        /// </summary>
        public string regularaccessoriesid { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        public string regularaccessories { get; set; }

        /// <summary>
        /// 摄像头配件ID
        /// </summary>
        public string cameraaccessoriesid { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        public string cameraaccessories { get; set; }

        /// <summary>
        /// 存储配件ID
        /// </summary>
        public string storageaccessoriesid { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        public string storageaccessories { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        public string installationmode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        public string installationstandard { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        public string siterequirements { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        public string customerpayment { get; set; }

        /// <summary>
		/// 代收金额
		/// </summary>
        public decimal? collectingamount { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        public string istakeprove { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        public string istakecontract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        public string isneedturnthenet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        public string iscollectfreightinfo { get; set; }

        /// <summary>
        /// 计划安装时间
        /// </summary>
        public DateTime? plannedinstallationtime { get; set; }

        /// <summary>
        /// 计划安装时间字符串
        /// </summary>
        public string plannedinstallationtimeString { get; set; }

        /// <summary>
        /// 安装数量
        /// </summary>
        public int installedquantity { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        public string attention { get; set; }

        /// <summary>
        /// 新装备注
        /// </summary>
        public string xzremarks { get; set; }

        /// <summary>
        /// 新装-是否退回
        /// </summary>
        public string xzisth { get; set; }

        /// <summary>
        /// 派单-安装级别
        /// </summary>
        public string installlevel { get; set; }

        //----------------------仓库--------------------
        /// <summary>
        /// 设备名称备货数量
        /// </summary>
        public string equipmentnumber { get; set; }

        /// <summary>
        /// 常规配件备货数量
        /// </summary>
        public string regularaccessoriesnumber { get; set; }

        /// <summary>
        /// 摄像头配件备货数量
        /// </summary>
        public string cameraaccessoriesnumber { get; set; }

        /// <summary>
        /// 存储配件备货数量
        /// </summary>
        public string storageaccessoriesnumber { get; set; }

        /// <summary>
        /// 计划完成备货时间
        /// </summary>
        public DateTime? plannedcstime { get; set; }

        /// <summary>
        /// 备货是否完整
        /// </summary>
        public bool completestock { get; set; }

        /// <summary>
        /// 预计到货时间
        /// </summary>
        public DateTime? expectedarrivaltime { get; set; }

        /// <summary>
        /// 仓库备注
        /// </summary>
        public string ckremarks { get; set; }

        /// <summary>
        /// 仓库-是否退回
        /// </summary>
        public string ckisth { get; set; }

        /// <summary>
        /// 显示车的计划安装数、派单数、安装数
        /// </summary>
        public string carsdetailext { get; set; }

        /// <summary>
        /// 已安装数量
        /// </summary>
        public string installedcount { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        public string cartype { get; set; }

        //----------------------平台--------------------
        /// <summary>
        /// 平台名称
        /// </summary>
        public string platformname { get; set; }

        /// <summary>
        /// 平台要求
        /// </summary>
        public string platformrequirement { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        public string newandoldcostomer { get; set; }

        /// <summary>
        /// 新建账号
        /// </summary>
        public string newaccount { get; set; }

        /// <summary>
        /// 加入账号
        /// </summary>
        public string joinaccount { get; set; }

        /// <summary>
        /// 启动车辆联系电话
        /// </summary>
        public string vehiclecontact { get; set; }

        /// <summary>
        /// 加入平台
        /// </summary>
        public string joinplatform { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        public string subjectionmotorcade { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        public string framenumber { get; set; }

        /// <summary>
        /// 计划安装数量
        /// </summary>
        public int planinstalledquantity { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        public DateTime? startinstallationtime { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        public string startinstallationtimestring { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string oaoperator { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime? ordertime { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public string ordertimestring { get; set; }

        /// <summary>
        /// 协调结单时间
        /// </summary>
        public DateTime? jddistributeleafletstime { get; set; }

        /// <summary>
        /// 跟进-结单协调
        /// </summary>
        public string coordinate { get; set; }

        /// <summary>
        /// 跟进情况
        /// </summary>
        public string followup { get; set; }

        /// <summary>
        /// 历史跟进情况
        /// </summary>
        public string historicalfollowup { get; set; }

        /// <summary>
        /// 是否已备货
        /// </summary>
        public string isstock { get; set; }

        /// <summary>
        /// 是否已派单
        /// </summary>
        public string isdistributeleaflets { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        public string ontheplatform { get; set; }

        /// <summary>
        /// 平台备注
        /// </summary>
        public string ptremarks { get; set; }

        /// <summary>
        /// 平台-是否退回
        /// </summary>
        public string ptisth { get; set; }

        /// <summary>
        /// 是否结单
        /// </summary>
        public string iscomplete { get; set; }

        /// <summary>
        /// 平台处理情况
        /// </summary>
        public string pttreatment { get; set; }


        /// <summary>
        /// 开始审核日期
        /// </summary>
        public DateTime? shstarttime { get; set; }

        /// <summary>
        ///平台开始日期
        /// </summary>
        public DateTime? ptstarttime { get; set; }

        //----------------------财务对接添加字段--------------------
        /// <summary>
        /// 第二车牌号
        /// </summary>
        public string secondcarnum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        public string selfmadenumber { get; set; }

        /// <summary>
        /// 车载号（终端ID号）
        /// </summary>
        public string terminalid { get; set; }

        /// <summary>
        /// 平台类别（车百路、爱车等）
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
        /// 缴费方式（月付/季度付/半年付/年付/2年付/3年付/4年付/5年付）
        /// </summary>
        public string paymentmode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        public decimal? installfee { get; set; }

        /// <summary>
        /// 入账金额
        /// </summary>
        public decimal? entryamount { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        public DateTime? nexttimepaydate { get; set; }

        /// <summary>
        /// 入账时间
        /// </summary>
        public DateTime? entrydate { get; set; }

        /// <summary>
        /// 入账方式（微信/工行/公户/POS等）
        /// </summary>
        public string entrytype { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        public string xjareaname { get; set; }

        /// <summary>
        /// 数量是否异常
        /// </summary>
        public string numberynabnormal { get; set; }

        /// <summary>
        /// 是否查阅
        /// </summary>
        public string ynconsult { get; set; }

        /// <summary>
        /// 是否解锁编辑
        /// </summary>
        public string ynunlocking { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        public string ynplatformnamehy { get; set; }

        /// <summary>
        /// 货运资料是否备齐
        /// </summary>
        public bool hyzlsfbq { get; set; }

        /// <summary>
        /// 上传附件
        /// </summary>
        public string enclosure { get; set; }

        /// <summary>
        /// 是否需要技术到现场
        /// </summary>
        public bool yntechnologyscene { get; set; }

        /// <summary>
        /// 是否需要仓库备货
        /// </summary>
        public bool ynckstockup { get; set; }
    }
}
