using JC.Core.Data;
using JC.Core.Data.Entity.Finance;
using JC.Core.Interfaces.Finance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    /// <summary>
    /// 实现回款模块接口
    /// </summary>
    public class CollectionService : ICollectionService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public CollectionService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 同步新装回款表数据到回款表
        /// </summary>
        /// <returns></returns>
        public async Task<bool> SyncInstallPaymentDataToCollection()
        {
            var collectionList = await _context.InstallPayment.Select(x => new CollectionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
                InstallAccountId = x.InstallAccountId,
                BatchId = x.BatchId,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                CarNum_query = x.CarNum_query,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                InstallFee = x.InstallFee,
                NextTimePayDate = x.NextTimePayDate,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                PreferentialAmount = x.PreferentialAmount,
                IsAbnormal = x.IsAbnormal,
                MarketFee = x.MarketFee,
                CheckStatus = x.CheckStatus,
                Remarks = x.Remarks,
                OldId = x.Id,
            }).ToListAsync();

            var collection = await _context.Collection.Where(x => x.CostType == "安装费" && x.OldId.Length > 0).ToListAsync();
            _context.Collection.RemoveRange(collection);

            _context.Collection.AddRange(collectionList);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 同步服务费收款记录表数据到回款表
        /// </summary>
        /// <returns></returns>
        public async Task<bool> SyncServiceFeeRecordsDataToCollection()
        {
            var collectionList = await _context.ServiceFeeRecords.Select(x => new CollectionEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
                BatchId = x.BatchId,
                CostomerUnit = x.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                CarNum_query = x.CarNum_query,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                NextTimePayDate = x.NextTimePayDate,
                ReceivableAmount = x.ReceivableAmount,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                CostType = x.CostType,
                ThisTimePayDate = x.ThisTimePayDate,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                IsAbnormal = x.IsAbnormal,
                MarketFee = x.MarketFee,
                CheckStatus = x.CheckStatus,
                Remarks = x.Remarks,
                OldId = x.Id,
            }).ToListAsync();

            var collection = await _context.Collection.Where(x => x.CostType == "服务费" && x.OldId.Length > 0).ToListAsync();
            _context.Collection.RemoveRange(collection);

            _context.Collection.AddRange(collectionList);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
