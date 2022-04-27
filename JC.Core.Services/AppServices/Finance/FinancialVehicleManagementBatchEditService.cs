using AutoMapper;
using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Data;
using JC.Core.Data.Entity.Finance;
using JC.Core.Interfaces.Finance;
using JC.Core.Models.Finance;
using JC.Core.Models.Finance.FinancialVehicleManagement;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    /// <summary>
    /// 财务车辆档案管理接口实现
    /// </summary>
    public class FinancialVehicleManagementBatchEditService: IFinancialVehicleManagementBatchEditService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public FinancialVehicleManagementBatchEditService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> BatchEditAsync(FinancialVehicleManagementBatchEditDto dto)
        {
            var flag = false;
            List<string> ids = JsonHelper.DeserializeJsonToList<string>(dto.Ids);
            if (ids.Count > 0)
            {
                using var transaction = _context.Database.BeginTransaction();
                FinanceBatchOperationRecordAddDto financeBatchOperationRecordAddDto = new()
                {
                    Creator = dto.Updater,
                    Modular = "资料管理",
                    PageName = "财务车辆档案管理",
                    Function = "批量编辑",
                    BatchIds = string.Join(',', ids.ToArray()),
                    BatchEditContent = GetBatchEditContent(dto)
                };

                var financeBatchOperationRecordEntity = _mapper.Map<FinanceBatchOperationRecordAddDto, FinanceBatchOperationRecordEntity>(financeBatchOperationRecordAddDto);
                _context.FinanceBatchOperationRecord.Add(financeBatchOperationRecordEntity);

                var basicInformationData = _context.BasicInformation.Where(u => !u.IsDeleted && ids.Contains(u.Id));

                foreach (var item in basicInformationData)
                {
                    var oldCostomerUnit = item.CostomerUnit;
                    var oldCostomerType = item.CostomerType;
                    var oldCarType = item.CarType;
                    var oldFirstSigningTime = item.FirstSigningTime;
                    var oldFirstSigner = item.FirstSigner;
                    var oldBelongingBusiness = item.BelongingBusiness;

                    var modifiedContents = " 【本次批量操作号为：" + financeBatchOperationRecordAddDto.Id + "；在" + dto.UpdateTime + "时刻，" + dto.Updater + "更新了数据，";

                    if (!string.IsNullOrEmpty(dto.CostomerUnit) && oldCostomerUnit != dto.CostomerUnit)
                    {
                        item.CostomerUnit = dto.CostomerUnit;
                        modifiedContents += "客户单位名称：由" + oldCostomerUnit + "变更为" + item.CostomerUnit + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.CostomerType) && oldCostomerType != dto.CostomerType)
                    {
                        item.CostomerType = dto.CostomerType;
                        modifiedContents += "客户类型：由" + oldCostomerType + "变更为" + item.CostomerType + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.CarType) && oldCarType != dto.CarType)
                    {
                        item.CarType = dto.CarType;
                        modifiedContents += "车类型：由" + oldCarType + "变更为" + item.CarType + "；";
                    }

                    if (null != dto.FirstSigningTime && oldFirstSigningTime != dto.FirstSigningTime)
                    {
                        item.FirstSigningTime = dto.FirstSigningTime;
                        modifiedContents += "第一签约时间：由" + oldFirstSigningTime + "变更为" + item.FirstSigningTime + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.FirstSignerExt) && oldFirstSigner != dto.FirstSignerExt)
                    {
                        item.FirstSignerId = dto.FirstSignerId;
                        item.FirstSigner = dto.FirstSignerExt;
                        modifiedContents += "第一签约人：由" + oldFirstSigner + "变更为" + item.FirstSigner + "；";
                    }

                    if (!string.IsNullOrEmpty(dto.BelongingBusinessExt) && oldBelongingBusiness != dto.BelongingBusinessExt)
                    {
                        item.BelongingBusinessId = dto.BelongingBusinessId;
                        item.BelongingBusiness = dto.BelongingBusinessExt;
                        modifiedContents += "第一签约人：由" + oldBelongingBusiness + "变更为" + item.BelongingBusiness + "；";
                    }

                    modifiedContents += "】";
                    item.ModifiedContents += modifiedContents;
                    item.Updater = dto.Updater;
                    item.UpdateTime = dto.UpdateTime;
                }

                flag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return flag;
        }

        /// <summary>
        /// 获取批量编辑内容
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public static string GetBatchEditContent(FinancialVehicleManagementBatchEditDto dto)
        {
            string batchEditContent = "客户单位名称:" + dto.CostomerUnit;
            batchEditContent += "|客户类型:" + dto.CostomerType;
            batchEditContent += "|车类型:" + dto.CarType;
            batchEditContent += "|第一签约人ID:" + dto.FirstSignerId;
            batchEditContent += "|第一签约人:" + dto.FirstSignerExt;
            batchEditContent += "|第一签约时间:" + dto.FirstSigningTime;
            batchEditContent += "|所属业务员ID:" + dto.BelongingBusinessId;
            batchEditContent += "|所属业务员:" + dto.BelongingBusinessExt;

            return batchEditContent;
        }
    }
}
