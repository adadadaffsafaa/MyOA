using JC.Core.Models.OneStop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.OneStop
{
    public class OneStopFilters : BaseFilter
    {
        /// <summary>
        /// 主键id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 主键idS
        /// </summary>
        public string Ids { get; set; }

        /// <summary>
        /// 批量入账id
        /// </summary>
        public string BatchRecordedId { get; set; }

        /// <summary>
        /// 是否点击即将到期
        /// </summary>
        public string WillExpire { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 所属业务员id数组
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 车辆信息数组字符串
        /// </summary>
        public String CarMessageArrayStr { get; set; }

        /// <summary>
        /// 车辆信息集合
        /// </summary>
        public List<String> CarMessageArray { get; set; }

        /// <summary>
        /// 所属业务员id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员扩展
        /// </summary>
        public string BelongsPersonExt { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 业务种类
        /// </summary>
        public string BusinessTypes { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        public DateTime? PurchaseDate { get; set; }

        /// <summary>
        /// 保险到期时间
        /// </summary>
        public DateTime? InSuranceExpireDate { get; set; }


        /// <summary>
        /// 是否需要提醒字符串
        /// </summary>
        public string IsNeedRemind { get; set; }

        /// <summary>
        /// 提醒的期限（月）
        /// </summary>
        public int RemindDeadline { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNum { get; set; }

        /// <summary>
        /// 旧车牌号
        /// </summary>
        public string OldCarNum { get; set; }

        /// <summary>
        /// 车载号
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 购买时间（开始）
        /// </summary>
        public DateTime? StartPurchaseDate { get; set; }

        /// <summary>
        /// 购买时间（结束）
        /// </summary>
        public DateTime? EndPurchaseDate { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public string ServiceTypes { get; set; }

        /// <summary>
        /// 入账状态
        /// </summary>
        public string RecordedState { get; set; }

        /// <summary>
        /// 所属人id
        /// </summary>
        public string BelongsPersonId { get; set; }

        /// <summary>
        /// 入账人id
        /// </summary>
        public string EntryPersonId { get; set; }

        /// <summary>
        /// 到期时间（开始）
        /// </summary>
        public DateTime? StartExpireDate { get; set; }

        /// <summary>
        /// 到期时间（结束）
        /// </summary>
        public DateTime? EndExpireDate { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 保险公司名称
        /// </summary>
        public string InSuranceCompanyName { get; set; }

        /// <summary>
        /// 保险种类
        /// </summary>
        public string InSuranceTypesName { get; set; }

        /// <summary>
        /// 保险费用
        /// </summary>
        public decimal InSuranceFees { get; set; }

        /// <summary>
        /// 提成1状态
        /// </summary>
        public string CommissionOneState { get; set; }

        /// <summary>
        /// 提成1
        /// </summary>
        public decimal CommissionOneMoney { get; set; }

        /// <summary>
        /// 提成1比例
        /// </summary>
        public decimal CommissionOneRatio { get; set; }

        /// <summary>
        /// 提成2状态
        /// </summary>
        public string CommissionTwoState { get; set; }

        /// <summary>
        /// 提成2
        /// </summary>
        public decimal CommissionTwoMoney { get; set; }

        /// <summary>
        /// 提成2比例
        /// </summary>
        public decimal CommissionTwoRatio { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        public string ContactNumber { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string OneStopCarType { get; set; }

        /// <summary>
        /// 检测站名称
        /// </summary>
        public string DetectionStand { get; set; }

        /// <summary>
        /// 检测费
        /// </summary>
        public decimal DetectionFees { get; set; }

        /// <summary>
        /// 年检时间
        /// </summary>
        public DateTime AnnualDetectionDate { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 地区
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 工商营业执照费
        /// </summary>
        public decimal BusinessLicenseFees { get; set; }

        /// <summary>
        /// 过户类型
        /// </summary>
        public string TransferTypes { get; set; }

        /// <summary>
        /// 迁出地区
        /// </summary>
        public string MoveOutArea { get; set; }

        /// <summary>
        /// 迁入地区
        /// </summary>
        public string IngoingArea { get; set; }

        /// <summary>
        /// 入账方式名称
        /// </summary>
        public string EntryTypeName { get; set; }

        /// <summary>
        /// 入账方式
        /// </summary>
        public string EntryType { get; set; }

        /// <summary>
        /// 年审时间
        /// </summary>
        public DateTime? AnnualAuditDate { get; set; }

        /// <summary>
        /// 过户费
        /// </summary>
        public decimal TransferFees { get; set; }

        /// <summary>
        /// 年审费
        /// </summary>
        public decimal AnnualAuditFees { get; set; }

        /// <summary>
        /// 实际收款人id
        /// </summary>
        public string RealityCollectionPeopleId { get; set; }

        /// <summary>
        /// 实际收款人扩展
        /// </summary>
        public string RealityCollectionPeopleExt { get; set; }

        /// <summary>
        /// 是否点击异常车辆数按钮
        /// </summary>
        public string IsOnAbnormalEntryCount { get; set; }

        /// <summary>
        /// 导入数据字符串
        /// </summary>
        public string UploadFilesDataStr { get; set; }

        /// <summary>
        /// 车辆购买保险种类Dto
        /// </summary>
        public List<OneStopinSurancePurchaseTypesDto> OneStopinSurancePurchaseTypesDtoList { get; set; }
    }
}
