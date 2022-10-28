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
                OldId = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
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
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                EntryAmount = x.EntryAmount,
                EntryDate = x.EntryDate,
                EntryType = x.EntryType,
                NextTimePayDate = x.NextTimePayDate,
                PreferentialAmount = x.PreferentialAmount,
                BatchId = x.BatchId,
                Remarks = x.Remarks,
                CostType = x.CostType,
                IsAbnormal = x.IsAbnormal,
                EntryBusiness = x.EntryBusiness,
                EntryBusinessId = x.EntryBusinessId,
                CheckStatus = x.CheckStatus,
                MarketFee = x.MarketFee,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                InstallFee = x.InstallFee,
                InstallAccountId = x.InstallAccountId,
            }).ToListAsync();

            var collection = await _context.Collection.Where(x => x.CostType == "安装费" && x.OldId.Length > 0).ToListAsync();
            _context.Collection.RemoveRange(collection);

            _context.Collection.AddRange(collectionList);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
