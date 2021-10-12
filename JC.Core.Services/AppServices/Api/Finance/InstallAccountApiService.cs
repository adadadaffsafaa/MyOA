using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Finance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    public class InstallAccountApiService : IInstallAccountApiService
    {
        private readonly MySQLContext _context;
        public InstallAccountApiService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取小组安装未回款汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        public async Task<string> GetGroupInstallAccountSummaryDate(string groupMembers)
        {
            int groupNoCollectionIndustryCustomers = 0;   //安装未回款行业客户
            decimal? groupNoCollectionIndustryCost = 0;   //安装未回款行业费用
            int groupNoCollectionTrucksCount = 0;         //安装未回款货车车数
            decimal? groupNoCollectionTrucksCost = 0;     //安装未回款货车费用

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var groupNoCollectionIndustryList = await (from i in _context.InstallAccount
                                                           join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                                           where !b.IsDeleted && !i.IsDeleted && b.CarType == "行业车" && businessArray.Contains(i.Business) && i.PaymentState != "已回款"
                                                           select i).ToListAsync();

                var groupNoCollectionTrucksList = await (from i in _context.InstallAccount
                                                         join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                                         where !b.IsDeleted && !i.IsDeleted && b.CarType == "个人车辆" && businessArray.Contains(i.Business) && i.PaymentState != "已回款"
                                                         select i).ToListAsync();

                groupNoCollectionIndustryCustomers = groupNoCollectionIndustryList.GroupBy(x => x.CostomerUnit).Count();
                groupNoCollectionIndustryCost = groupNoCollectionIndustryList.Sum(x => x.NotReceivedAmount);
                groupNoCollectionTrucksCount = groupNoCollectionTrucksList.Count();
                groupNoCollectionTrucksCost = groupNoCollectionTrucksList.Sum(x => x.NotReceivedAmount);
            }

            return groupNoCollectionIndustryCustomers + "," + Convert.ToInt32(groupNoCollectionIndustryCost) + "," + groupNoCollectionTrucksCount + "," + Convert.ToInt32(groupNoCollectionTrucksCost);
        }

        /// <summary>
        /// 获取当前小组安装未回款行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionIndustryCustomersListAsync(string groupMembers, string cartype, int pageIndex, int pageSize, string key = "")
        {
            PagedResult<InstallAccountApiEntity> pagedResult = new PagedResult<InstallAccountApiEntity>();
            List<InstallAccountApiEntity> installAccountApiList = new List<InstallAccountApiEntity>();

            var query = await (from i in _context.InstallAccount
                               join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                               where !i.IsDeleted && !b.IsDeleted && b.CarType == cartype && i.PaymentState != "已回款"
                               select i).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.Business)).ToList();
            }

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.CarNum.Contains(key) || x.CostomerUnit.Contains(key) || x.MotorCade.Contains(key)).ToList();
            }

            query = query.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

            var pagedQuery = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize).ToList();

            foreach (var item in pagedQuery)
            {
                InstallAccountApiEntity installAccountApiEntity = new InstallAccountApiEntity
                {
                    id = item.Id,
                    createdatetimestr = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd"),
                    costomerunit = item.CostomerUnit,
                    motorcade = item.MotorCade,
                    carnum = item.CarNum,
                    businessid = item.BusinessId,
                    business = item.Business,
                    selfmadenumber = item.SelfMadeNumber,
                    terminalid = item.TerminalID,
                    equipmentname = item.EquipmentName,
                    servicefee = item.ServiceFee,
                    paymentmode = item.PaymentMode,
                    installfee = item.InstallFee,
                    departmentid = item.DepartmentId,
                    departmentname = item.DepartmentName,
                    entrybusinessid = item.EntryBusinessId,
                    entrybusiness = item.EntryBusiness,
                    firstsignerid = item.FirstSignerId,
                    firstsigner = item.FirstSigner,
                    firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                    installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                    receivableamount = item.ReceivableAmount,
                    receivedamount = item.ReceivedAmount,
                    notreceivedamount = item.NotReceivedAmount,
                    paymentstate = item.PaymentState
                };

                if (!installAccountApiList.Where(x => x.costomerunit == installAccountApiEntity.costomerunit).Any())
                    installAccountApiList.Add(installAccountApiEntity);
            }

            pagedResult.rows = installAccountApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组安装未回款行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionIndustryCostListAsync(string groupMembers, string cartype, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallAccountApiEntity> pagedResult = new PagedResult<InstallAccountApiEntity>();
            List<InstallAccountApiEntity> installAccountApiList = new List<InstallAccountApiEntity>();

            var query = await (from i in _context.InstallAccount
                               join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                               where !b.IsDeleted && !i.IsDeleted && b.CarType == cartype && i.PaymentState != "已回款"
                               select i).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.Business)).ToList();
            }

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.CarNum.Contains(key) || x.CostomerUnit.Contains(key) || x.MotorCade.Contains(key)).ToList();
            }

            var pagedQuery = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize).ToList();

            foreach (var item in pagedQuery)
            {
                InstallAccountApiEntity installAccountApiEntity = new InstallAccountApiEntity
                {
                    id = item.Id,
                    createdatetimestr = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd"),
                    costomerunit = item.CostomerUnit,
                    motorcade = item.MotorCade,
                    carnum = item.CarNum,
                    businessid = item.BusinessId,
                    business = item.Business,
                    selfmadenumber = item.SelfMadeNumber,
                    terminalid = item.TerminalID,
                    equipmentname = item.EquipmentName,
                    servicefee = item.ServiceFee,
                    paymentmode = item.PaymentMode,
                    installfee = item.InstallFee,
                    departmentid = item.DepartmentId,
                    departmentname = item.DepartmentName,
                    entrybusinessid = item.EntryBusinessId,
                    entrybusiness = item.EntryBusiness,
                    firstsignerid = item.FirstSignerId,
                    firstsigner = item.FirstSigner,
                    firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                    installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                    receivableamount = item.ReceivableAmount,
                    receivedamount = item.ReceivedAmount,
                    notreceivedamount = item.NotReceivedAmount,
                    paymentstate = item.PaymentState
                };

                installAccountApiList.Add(installAccountApiEntity);
            }

            pagedResult.rows = installAccountApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组安装未回款货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionTrucksCountListAsync(string groupMembers, string cartype, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallAccountApiEntity> pagedResult = new PagedResult<InstallAccountApiEntity>();
            List<InstallAccountApiEntity> installAccountApiList = new List<InstallAccountApiEntity>();

            var query = await (from i in _context.InstallAccount
                               join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                               where !b.IsDeleted && !i.IsDeleted && b.CarType == cartype && i.PaymentState != "已回款"
                               select i).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.Business)).ToList();
            }

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.CarNum.Contains(key) || x.CostomerUnit.Contains(key) || x.MotorCade.Contains(key)).ToList();
            }

            var pagedQuery = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize).ToList();

            foreach (var item in pagedQuery)
            {
                InstallAccountApiEntity installAccountApiEntity = new InstallAccountApiEntity
                {
                    id = item.Id,
                    createdatetimestr = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd"),
                    costomerunit = item.CostomerUnit,
                    motorcade = item.MotorCade,
                    carnum = item.CarNum,
                    businessid = item.BusinessId,
                    business = item.Business,
                    selfmadenumber = item.SelfMadeNumber,
                    terminalid = item.TerminalID,
                    equipmentname = item.EquipmentName,
                    servicefee = item.ServiceFee,
                    paymentmode = item.PaymentMode,
                    installfee = item.InstallFee,
                    departmentid = item.DepartmentId,
                    departmentname = item.DepartmentName,
                    entrybusinessid = item.EntryBusinessId,
                    entrybusiness = item.EntryBusiness,
                    firstsignerid = item.FirstSignerId,
                    firstsigner = item.FirstSigner,
                    firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                    installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                    receivableamount = item.ReceivableAmount,
                    receivedamount = item.ReceivedAmount,
                    notreceivedamount = item.NotReceivedAmount,
                    paymentstate = item.PaymentState
                };

                installAccountApiList.Add(installAccountApiEntity);
            }

            pagedResult.rows = installAccountApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组安装未回款货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<InstallAccountApiEntity>> PostGroupNoCollectionTrucksCostListAsync(string groupMembers, string cartype, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<InstallAccountApiEntity> pagedResult = new PagedResult<InstallAccountApiEntity>();
            List<InstallAccountApiEntity> installAccountApiList = new List<InstallAccountApiEntity>();

            var query = await (from i in _context.InstallAccount
                               join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                               where !b.IsDeleted && !i.IsDeleted && b.CarType == cartype && i.PaymentState != "已回款"
                               select i).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.Business)).ToList();
            }

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.CarNum.Contains(key) || x.CostomerUnit.Contains(key) || x.MotorCade.Contains(key)).ToList();
            }

            var pagedQuery = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize).ToList();

            foreach (var item in pagedQuery)
            {
                InstallAccountApiEntity installAccountApiEntity = new InstallAccountApiEntity
                {
                    id = item.Id,
                    createdatetimestr = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd"),
                    costomerunit = item.CostomerUnit,
                    motorcade = item.MotorCade,
                    carnum = item.CarNum,
                    businessid = item.BusinessId,
                    business = item.Business,
                    selfmadenumber = item.SelfMadeNumber,
                    terminalid = item.TerminalID,
                    equipmentname = item.EquipmentName,
                    servicefee = item.ServiceFee,
                    paymentmode = item.PaymentMode,
                    installfee = item.InstallFee,
                    departmentid = item.DepartmentId,
                    departmentname = item.DepartmentName,
                    entrybusinessid = item.EntryBusinessId,
                    entrybusiness = item.EntryBusiness,
                    firstsignerid = item.FirstSignerId,
                    firstsigner = item.FirstSigner,
                    firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                    installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                    receivableamount = item.ReceivableAmount,
                    receivedamount = item.ReceivedAmount,
                    notreceivedamount = item.NotReceivedAmount,
                    paymentstate = item.PaymentState
                };

                installAccountApiList.Add(installAccountApiEntity);
            }

            pagedResult.rows = installAccountApiList;
            pagedResult.records = query.Count();
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 根据id查询判断是否存在新装入账实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        public async Task<bool> IsExistInstallAccountAsync(string Id)
        {
            int count = await _context.InstallAccount.Where(x => !x.IsDeleted && x.Id == Id).CountAsync();
            return count > 0 ? true : false;
        }

        /// <summary>
        /// 根据id获取新装入账实体数据
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        public async Task<InstallAccountApiEntity> GetInstallAccountEntityAsync(string Id)
        {
            InstallAccountEntity installAccountEntity = new InstallAccountEntity();

            if (!string.IsNullOrEmpty(Id))
                installAccountEntity = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Id).ConfigureAwait(false);

            InstallAccountApiEntity installAccountApiEntity = new InstallAccountApiEntity
            {
                id = installAccountEntity.Id,
                createdatetimestr = Convert.ToDateTime(installAccountEntity.CreateDateTime).ToString("yyyy-MM-dd"),
                installid = installAccountEntity.InstallId,
                carnum = installAccountEntity.CarNum,
                motorcade = installAccountEntity.MotorCade,
                equipmentname = installAccountEntity.EquipmentName,
                businessid = installAccountEntity.BusinessId,
                business = installAccountEntity.Business,
                costomerunit = installAccountEntity.CostomerUnit,
                selfmadenumber = installAccountEntity.SelfMadeNumber,
                terminalid = installAccountEntity.TerminalID,
                servicefee = installAccountEntity.ServiceFee,
                paymentmode = installAccountEntity.PaymentMode,
                installfee = installAccountEntity.InstallFee,
                installdatestr = installAccountEntity.InstallDate == null ? null : Convert.ToDateTime(installAccountEntity.InstallDate).ToString("yyyy-MM-dd"),
                departmentid = installAccountEntity.DepartmentId,
                departmentname = installAccountEntity.DepartmentName,
                entrybusinessid = installAccountEntity.EntryBusinessId,
                entrybusiness = installAccountEntity.EntryBusiness,
                firstsignerid = installAccountEntity.FirstSignerId,
                firstsigner = installAccountEntity.FirstSigner,
                firstsigningtimestr = installAccountEntity.FirstSigningTime == null ? null : Convert.ToDateTime(installAccountEntity.FirstSigningTime).ToString("yyyy-MM-dd"),
                receivableamount = installAccountEntity.ReceivableAmount,
                receivedamount = installAccountEntity.ReceivedAmount,
                notreceivedamount = installAccountEntity.NotReceivedAmount,
                paymentstate = installAccountEntity.PaymentState,
            };

            return installAccountApiEntity;
        }
    }
}
