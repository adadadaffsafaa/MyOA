using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;


namespace JC.Core.Services.AppServices
{
    /// <summary>
    /// 客户档案接口实现
    /// </summary>
    public class CustomerArchivesService : ICustomerArchivesService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CustomerArchivesService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 分页列表
        /// </summary>
        /// <param name="filters">条件过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<CustomerArchivesDto>> SearchAsync(CustomerArchivesFilters filters)
        {
            
            IQueryable<CustomerArchivesEntity> query = QueryCustomerArchives(filters);

            var querySelect = query.Select(x => new CustomerArchivesDto
            {
                CustomerUnit = x.CustomerUnit,
                MemberShipGroup = x.MemberShipGroup,
                CustomerLevelStr = x.CustomerLevel == 0 ? "普通客户" : "VIP客户",
                IsIntentionStr = x.IsIntention ? "意向客户" : "已合作客户",
                CustomerType = x.CustomerType,
                Principal = x.Principal,
                PrincipalDuty = x.PrincipalDuty,
                PrincipalPhone = x.PrincipalPhone,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                ContractStartDate = x.ContractStartDate,
                ContractExpireDate = x.ContractExpireDate,
                Address = x.Address,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();

            var customerUnitArray = queryList.Select(x => x.CustomerUnit).ToArray();
            var idArray = queryList.Select(x => x.Id).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && customerUnitArray.Contains(x.CostomerUnit) && (x.UseState == "在网" || x.UseState == "暂停")).ToListAsync();
            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();

            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            var basicInformationServuceFeeList = queryBasicInformationList.Where(x => x.UseState == "在网" && x.NextTimePayDate < dateTime).ToList();
            var queryBasicInformationIdArray = basicInformationServuceFeeList.Select(x => x.Id).ToArray();
            var installAccountList = queryInstallAccountList.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款").ToList();
            var installAccountDict = installAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var queryInstallPaymentList = await _context.InstallPayment.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();
            var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();
            var queryCustomerArcovenants = await _context.CustomerArcovenant.Where(x => !x.IsDeleted && idArray.Contains(x.CustomerArchivesId)).ToListAsync();

            foreach (var item in queryList)
            {
                var customerArcovenants = queryCustomerArcovenants.OrderBy(x => x.CovenantStartDate).Where(x => x.CustomerArchivesId.Equals(item.Id)).ToList();
                if (customerArcovenants.Count > 0) {
                    item.ArcovenantNum = customerArcovenants.Count;

                    var queryCustomerArcovenantStart = customerArcovenants.OrderBy(x => x.CovenantStartDate).FirstOrDefault(x => x.CustomerArchivesId.Equals(item.Id));
                    var queryCustomerArcovenantExpire = customerArcovenants.OrderByDescending(x => x.CovenantExpireDate).FirstOrDefault(x => x.CustomerArchivesId.Equals(item.Id));
                    if (queryCustomerArcovenantStart != null)
                    {
                        item.ContractStartDate = queryCustomerArcovenantStart.CovenantStartDate;
                    }
                    if (queryCustomerArcovenantExpire != null)
                    {
                        item.ContractExpireDate = queryCustomerArcovenantExpire.CovenantExpireDate;
                    }
                }
                else
                {
                    item.ArcovenantNum = 0;
                }

                var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Select(x => x.First()).ToList();
                item.CarSum = basicInformationList.Count.ToString();

                //新装未回款信息
                var installExpirationFee = queryInstallAccountList.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.NotReceivedAmount);
                item.InstallExpirationFee = installExpirationFee;

                decimal serviceExpirationFee = 0;
                var servuceFeeList = basicInformationServuceFeeList.Where(x => x.CostomerUnit == item.CustomerUnit).ToList();
                if (servuceFeeList.Count > 0)
                {
                    foreach (var debt in servuceFeeList)
                    {
                        DateTime? startDate = null;

                        // 如果有挂账安装费未回款
                        if (installAccountDict.ContainsKey(debt.Id))
                        {
                            var acc = installAccountDict[debt.Id]
                                      .OrderByDescending(x => x.InstallDate)
                                      .FirstOrDefault();

                            if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                            {
                                var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                                if (startDate == null || tmpStartDate > startDate.Value)
                                {
                                    startDate = tmpStartDate;
                                }
                            }
                        }

                        // 如果 NextTimePayDate 也有值 → 和 startDate 比较取最大
                        if (debt.NextTimePayDate.HasValue)
                        {
                            if (startDate == null || debt.NextTimePayDate.Value > startDate.Value)
                            {
                                startDate = debt.NextTimePayDate.Value;
                            }
                        }

                        if (startDate == null) continue;

                        if (startDate > dateTime) continue;

                        if (debt.ServiceFee.HasValue)
                        {
                            int years = dateTime.Year - startDate.Value.Year;

                            if (startDate.Value.Month <= dateTime.Month)
                                years++;

                            years = years <= 0 ? 1 : years;

                            serviceExpirationFee += debt.ServiceFee.Value * years;
                        }
                    }
                }

                item.ServiceExpirationFee = serviceExpirationFee;
                item.AllExpiratFee = installExpirationFee + serviceExpirationFee;

                //总回款信息
                var installPayment = queryInstallPaymentList.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.EntryAmount);
                var serviceFeeRecords = queryServiceFeeRecords.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.EntryAmount);
                item.AllPaymentFee = installPayment + serviceFeeRecords;
            }

            return new PagedResult<CustomerArchivesDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">条件过滤</param>
        /// <returns></returns>
        public async Task<string> ExportAsync(CustomerArchivesFilters filters)
        {

            IQueryable<CustomerArchivesEntity> query = QueryCustomerArchives(filters);

            var querySelect = query.Select(x => new CustomerArchivesDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerLevelStr = x.CustomerLevel == 0 ? "普通客户" : "VIP客户",
                IsIntentionStr = x.IsIntention ? "意向客户" : "已合作客户",
                CustomerType = x.CustomerType,
                Principal = x.Principal,
                PrincipalDuty = x.PrincipalDuty,
                PrincipalPhone = x.PrincipalPhone,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                ContractStartDate = x.ContractStartDate,
                ContractExpireDate = x.ContractExpireDate,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            });

            var queryList = await querySelect.ToListAsync();

            var customerUnitArray = queryList.Select(x => x.CustomerUnit).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && customerUnitArray.Contains(x.CostomerUnit) && (x.UseState == "在网" || x.UseState == "暂停")).ToListAsync();
            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();

            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            var basicInformationServuceFeeList = queryBasicInformationList.Where(x => x.UseState == "在网" && x.NextTimePayDate < dateTime).ToList();
            var queryBasicInformationIdArray = basicInformationServuceFeeList.Select(x => x.Id).ToArray();
            var installAccountList = queryInstallAccountList.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款").ToList();
            var installAccountDict = installAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            if (basicInformationServuceFeeList.Count > 0)
            {
                basicInformationServuceFeeList = basicInformationServuceFeeList
                        .Where(item => !installAccountDict.ContainsKey(item.Id))
                        .ToList();
            }

            var queryInstallPaymentList = await _context.InstallPayment.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();
            var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();

            foreach (var item in queryList)
            {
                var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Select(x => x.First()).ToList();
                item.CarSum = basicInformationList.Count.ToString();

                //新装未回款信息
                var installExpirationFee = queryInstallAccountList.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.NotReceivedAmount);
                item.InstallExpirationFee = installExpirationFee;

                decimal serviceExpirationFee = 0;
                var servuceFeeList = basicInformationServuceFeeList.Where(x => x.CostomerUnit == item.CustomerUnit).ToList();
                if (servuceFeeList.Count > 0)
                {
                    foreach (var debt in servuceFeeList)
                    {
                        DateTime? startDate = null;

                        // 如果有挂账安装费未回款
                        if (installAccountDict.ContainsKey(debt.Id))
                        {
                            var acc = installAccountDict[debt.Id]
                                      .OrderByDescending(x => x.InstallDate)
                                      .FirstOrDefault();

                            if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                            {
                                var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                                if (startDate == null || tmpStartDate > startDate.Value)
                                {
                                    startDate = tmpStartDate;
                                }
                            }
                        }

                        // 如果 NextTimePayDate 也有值 → 和 startDate 比较取最大
                        if (debt.NextTimePayDate.HasValue)
                        {
                            if (startDate == null || debt.NextTimePayDate.Value > startDate.Value)
                            {
                                startDate = debt.NextTimePayDate.Value;
                            }
                        }

                        if (startDate == null) continue;

                        if (startDate > dateTime) continue;

                        if (debt.ServiceFee.HasValue)
                        {
                            int years = dateTime.Year - startDate.Value.Year;

                            if (startDate.Value.Month <= dateTime.Month)
                                years++;

                            years = years <= 0 ? 1 : years;

                            serviceExpirationFee += debt.ServiceFee.Value * years;
                        }
                    }
                }

                item.ServiceExpirationFee = serviceExpirationFee;
                item.AllExpiratFee = installExpirationFee + serviceExpirationFee;

                //总回款信息
                var installPayment = queryInstallPaymentList.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.EntryAmount);
                var serviceFeeRecords = queryServiceFeeRecords.Where(x => x.CostomerUnit == item.CustomerUnit).Sum(x => x.EntryAmount);
                item.AllPaymentFee = installPayment + serviceFeeRecords;
            }

            if (queryList.Count > 0)
            {
                DataTable dt = new();
                dt.Columns.Add("客户名称", typeof(string));
                dt.Columns.Add("车辆数", typeof(string));
                dt.Columns.Add("总回款", typeof(string));
                dt.Columns.Add("总欠款", typeof(string));
                dt.Columns.Add("服务费欠款", typeof(string));
                dt.Columns.Add("安装费欠款", typeof(string));
                dt.Columns.Add("客户分类", typeof(string));
                dt.Columns.Add("客户级别", typeof(string));
                dt.Columns.Add("客户类型", typeof(string));
                dt.Columns.Add("负责人名称", typeof(string));
                dt.Columns.Add("负责人电话", typeof(string));
                dt.Columns.Add("负责人职务", typeof(string));
                dt.Columns.Add("第一签约人", typeof(string));
                dt.Columns.Add("第一签约时间", typeof(string));
                dt.Columns.Add("合同开始时间", typeof(string));
                dt.Columns.Add("合同结束时间", typeof(string));
                dt.Columns.Add("所属业务员", typeof(string));
                dt.Columns.Add("地址", typeof(string));

                foreach (var item in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["客户名称"] = item.CustomerUnit;
                    row["车辆数"] = item.CarSum;
                    row["总回款"] = item.AllPaymentFee;
                    row["总欠款"] = item.AllExpiratFee;
                    row["服务费欠款"] = item.ServiceExpirationFee;
                    row["安装费欠款"] = item.InstallExpirationFee;
                    row["客户分类"] = item.IsIntentionStr;
                    row["客户级别"] = item.CustomerLevelStr;
                    row["客户类型"] = item.CustomerType;
                    row["负责人名称"] = item.Principal;
                    row["负责人电话"] = item.PrincipalPhone;
                    row["负责人职务"] = item.PrincipalDuty;
                    row["第一签约人"] = item.FirstSigner;
                    row["第一签约时间"] = item.FirstSigningTime?.ToString("yyyy-MM-dd");
                    row["合同开始时间"] = item.ContractStartDate?.ToString("yyyy-MM-dd");
                    row["合同结束时间"] = item.ContractExpireDate?.ToString("yyyy-MM-dd");
                    row["所属业务员"] = item.BelongingBusiness;
                    row["地址"] = item.Address;
                    dt.Rows.Add(row);
                }

                var fileName = "客户档案";

                var guid = Guid.NewGuid().ToString("N");
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
                var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

                var sheetName = fileName;

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

                if (flag)
                {
                    return "导出成功" + getpath;
                }
                else
                {
                    return "导出失败";
                }
            }
            else
            {
                return "要导的数据为空";
            }
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="customerArchives">添加数据</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CustomerArchivesAddDto customerArchives)
        {
            customerArchives.CustomerUnit = customerArchives.CustomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
            if (_context.CustomerArchives.Any(u => !u.IsDeleted && u.CustomerUnit == customerArchives.CustomerUnit))
            {
                return "exist";
            }
            customerArchives.BelongingBusiness = customerArchives.BelongingBusinessExt;
            customerArchives.FirstSigner = customerArchives.FirstSignerExt;
            var entity = _mapper.Map<CustomerArchivesAddDto, CustomerArchivesEntity>(customerArchives);
            entity.DataSource = DataSourceType.PC;
            _context.CustomerArchives.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="updater">用户信息</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var cust = _context.CustomerArchives;
                var entities = await cust.Where(item => !item.IsDeleted && ids.Contains(item.Id)).ToListAsync();
                entities.ForEach(item =>
                {
                    item.IsDeleted = true;
                    item.Updater = updater;
                    item.UpdateTime = DateTime.Now;
                });
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userId">登录用户id</param>
        /// <returns></returns>
        public async Task<CustomerArchivesDto> FindAsync(string id,string userId)
        {
            var entity = await _context.CustomerArchives.FirstOrDefaultAsync(u => u.Id == id);
            var customerArchivesChangeContent = _context.CustomerArchivesChangeContent.Where(x => id.Contains(x.CustomerArchivesId)).OrderByDescending(x=>x.CreateDateTime);
            var dto = _mapper.Map<CustomerArchivesEntity, CustomerArchivesDto>(entity);
            dto.IsIntentionStr = dto.IsIntention ? "意向客户" : "已合作客户";
            dto.CustomerLevelStr = dto.CustomerLevel == 0 ? "普通客户" : "VIP客户";
            customerArchivesChangeContent.ForEach(item =>
            {
                dto.ModifiedContents += item.ModifiedContent;
            });

            var queryBasicInformationList = await _context.BasicInformation.Where(x =>!x.IsDeleted && x.CostomerUnit == dto.CustomerUnit && x.UseState!= "退网").ToListAsync();
            dto.CarSum = queryBasicInformationList.Count.ToString();
            dto.CarNumArrayStr = queryBasicInformationList.Select(x => x.CarNum).OrderBy(x=>x).ToArray().Join(",");
            return dto;
        }

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CustomerArchivesUpdateDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var ent = _context.CustomerArchives.FirstOrDefault(x => x.Id == dto.Id);

                await AddCustomerArchivesChangeContent(ent, dto);


                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == ent.CustomerUnit).ToListAsync();
                var queryIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryIdArray.Contains(x.BasicInformationId)).ToListAsync();
                foreach(var item in queryBasicInformationList)
                {
                    item.CostomerUnit = dto.CustomerUnit;
                    item.BelongingBusiness = dto.BelongingBusiness;
                    item.BelongingBusinessId = dto.BelongingBusinessId;
                    item.FirstSigner = dto.FirstSignerExt;
                    item.FirstSignerId = dto.FirstSignerId;
                    item.FirstSigningTime = dto.FirstSigningTime;
                    item.CostomerType = dto.CustomerType;
                }
                foreach(var item in queryInstallAccountList)
                {
                    item.CostomerUnit = dto.CustomerUnit;
                    item.BelongingBusiness = dto.BelongingBusiness;
                    item.BelongingBusinessId = dto.BelongingBusinessId;
                    item.FirstSigner = dto.FirstSignerExt;
                    item.FirstSignerId = dto.FirstSignerId;
                    item.FirstSigningTime = dto.FirstSigningTime;
                }

                ent.CustomerUnit = dto.CustomerUnit;
                ent.CustomerType = dto.CustomerType;
                ent.Principal = dto.Principal;
                ent.PrincipalPhone = dto.PrincipalPhone;
                ent.PrincipalDuty = dto.PrincipalDuty;
                ent.FirstSignerId = dto.FirstSignerId;
                ent.FirstSigner = dto.FirstSignerExt;
                ent.FirstSigningTime = dto.FirstSigningTime;
                ent.ContractStartDate = dto.ContractStartDate;
                ent.ContractExpireDate = dto.ContractExpireDate;
                ent.BelongingBusinessId = dto.BelongingBusinessId;
                ent.BelongingBusiness = dto.BelongingBusiness;
                ent.NextFollowRemindTerm = dto.NextFollowRemindTerm;
                ent.IsIntention = dto.IsIntention;
                ent.CustomerLevel = dto.CustomerLevel;
                ent.Address = dto.Address;
                ent.Updater = dto.Updater;
                ent.UpdateTime = dto.UpdateTime;

                _context.CustomerArchives.Update(ent);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 部分字段编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> PartFieldEditAsync(CustomerArchivesUpdateDto dto)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var ent = _context.CustomerArchives.FirstOrDefault(x => x.Id == dto.Id);

                List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntities = new();
                string modifiedContent;
                if (dto.Principal != ent.Principal)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人姓名” " + " ，由 “" + ent.Principal + "” 变更为 “" + dto.Principal + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }

                if (dto.PrincipalPhone != ent.PrincipalPhone)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人联系方式” " + " ，由 “" + ent.PrincipalPhone + "” 变更为 “" + dto.PrincipalPhone + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }

                if (dto.PrincipalDuty != ent.PrincipalDuty)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人职务” " + " ，由 “" + ent.PrincipalDuty + "” 变更为 “" + dto.PrincipalDuty + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }
                if (dto.Address != ent.Address)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户地址” " + " ，由 “" + ent.Address + "” 变更为 “" + dto.Address + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }
                if (dto.ContractStartDate != ent.ContractStartDate)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同开始时间” " + " ，由 “" + ent.ContractStartDate + "” 变更为 “" + dto.ContractStartDate + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }
                if (dto.ContractExpireDate != ent.ContractExpireDate)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同结束时间” " + " ，由 “" + ent.ContractExpireDate + "” 变更为 “" + dto.ContractExpireDate + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(ent.Id, dto.Updater, modifiedContent));
                }

                if (customerArchivesChangeContentEntities.Count > 0)
                {
                    await _context.CustomerArchivesChangeContent.AddRangeAsync(customerArchivesChangeContentEntities);
                }

                ent.Principal = dto.Principal;
                ent.PrincipalPhone = dto.PrincipalPhone;
                ent.PrincipalDuty = dto.PrincipalDuty;
                ent.NextFollowRemindTerm = dto.NextFollowRemindTerm;
                ent.ContractStartDate = dto.ContractStartDate;
                ent.ContractExpireDate = dto.ContractExpireDate;
                ent.Address = dto.Address;
                ent.Updater = dto.Updater;
                ent.UpdateTime = dto.UpdateTime;

                _context.CustomerArchives.Update(ent);

                boolFlag = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<CustomerArchivesEntity> QueryCustomerArchives(CustomerArchivesFilters filters)
        {
            var query = _context.CustomerArchives.Where(item => !item.IsDeleted);

            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.BelongingBusinessId != null && ( filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId) || x.IsIntention));
            }
            if (filters.CustomerUnit.IsNotBlank())
            { 
                query = query.Where(x => x.CustomerUnit != null && x.CustomerUnit.Contains(filters.CustomerUnit));
            }
            if (filters.Content.IsNotBlank())
            {
                string content = filters.Content.Replace(" ","").Replace("\n", "").Replace("    ", "").Replace("，", ",");

                var customerUnitArray = content.Split(",");
                query = query.Where(x => x.CustomerUnit != null && customerUnitArray.Contains(x.CustomerUnit));
            }
            if (filters.IsIntention.IsNotBlank() && filters.IsIntention != "全部")
            {
                var isIntention = filters.IsIntention == "意向客户" ;
                query = query.Where(x => x.CustomerUnit != null && x.IsIntention == isIntention);
            }
            if (filters.CustomerLevel.IsNotBlank() && filters.CustomerLevel != "全部")
            {
                var customerLevel = filters.CustomerLevel == "普通客户" ? 0 : 1;
                query = query.Where(x => x.CustomerUnit != null && x.CustomerLevel == customerLevel);
            }
            if (filters.MemberShipGroup.IsNotBlank())
            {
                query = query.Where(x => x.MemberShipGroup == filters.MemberShipGroup);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query = query.Where(x => x.CustomerType == filters.CustomerType);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.FirstSignerId.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignerId == filters.FirstSignerId);
            }
            if (filters.StartFirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value >= filters.StartFirstSigningTime);
            }
            if (filters.EndFirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value <= DateTime.Parse(filters.EndFirstSigningTime.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            if (filters.ContractStartDate != null)
            {
                query = query.Where(x => x.ContractStartDate.Value >= filters.ContractStartDate);
            }
            if (filters.ContractExpireDate != null)
            {
                query = query.Where(x => x.ContractExpireDate.Value <= DateTime.Parse(filters.ContractExpireDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            return query;
        }

        /// <summary>
        /// 检测是否存在客户名称
        /// </summary>
        /// <param name="CustomerUnit">客户单位</param>
        /// <returns></returns>
        public async Task<bool> VerifyCustomerUnitAsync(string CustomerUnit)
        {
            var query = _context.CustomerArchives.Where(u => !u.IsDeleted && u.CustomerUnit == CustomerUnit);
            return await query.AnyAsync();
        }

        /// <summary>
        /// 添加客户档案变更内容到客户档案变更记录表
        /// </summary>
        /// <param name="entity">实体类</param>
        /// <param name="dto">编辑操作内容</param>
        /// <returns></returns>
        private async Task AddCustomerArchivesChangeContent(CustomerArchivesEntity entity, CustomerArchivesUpdateDto dto)
        {
            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntities = new();
            string modifiedContent = string.Empty;
            if (dto.IsIntention != entity.IsIntention)
            {
                var isIntentionStr = dto.IsIntention ? "意向客户" : "已合作客户";
                var oldIsIntentionStr = entity.IsIntention ? "意向客户" : "已合作客户";

                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“是否意向客户” " + " ，由 “" + oldIsIntentionStr + "” 变更为 “" + isIntentionStr + "”" + Environment.NewLine;
                var createCustomerArchivesChangeContentEntity = CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent);
                if (dto.IsIntention)
                {
                    createCustomerArchivesChangeContentEntity.IndustryTransferIntentionTime = DateTime.Now;
                }
                else
                {
                    createCustomerArchivesChangeContentEntity.IntentionTransferIndustryTime = DateTime.Now;
                }
                createCustomerArchivesChangeContentEntity.BelongingBusiness = entity.BelongingBusiness;
                createCustomerArchivesChangeContentEntity.BelongingBusinessId = entity.BelongingBusinessId;
                customerArchivesChangeContentEntities.Add(createCustomerArchivesChangeContentEntity);
            }
            if (dto.CustomerUnit != entity.CustomerUnit)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户名称” " + " ，由 “" + entity.CustomerUnit + "” 变更为 “" + dto.CustomerUnit + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }
            if (dto.CustomerType != entity.CustomerType)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户类别” " + " ，由 “" + entity.CustomerType + "” 变更为 “" + dto.CustomerType + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.MemberShipGroup != entity.MemberShipGroup)
            {
                // 处理null和""
                dto.MemberShipGroup = string.IsNullOrWhiteSpace(dto.MemberShipGroup) ? "" : dto.MemberShipGroup;
                entity.MemberShipGroup = string.IsNullOrWhiteSpace(entity.MemberShipGroup) ? "" : entity.MemberShipGroup;
                if (dto.MemberShipGroup != entity.MemberShipGroup)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“所属集团” " + " ，由 “" + entity.MemberShipGroup + "” 变更为 “" + dto.MemberShipGroup + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
                }
            }

            if (dto.Principal != entity.Principal)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人姓名” " + " ，由 “" + entity.Principal + "” 变更为 “" + dto.Principal + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.PrincipalPhone != entity.PrincipalPhone)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人联系方式” " + " ，由 “" + entity.PrincipalPhone + "” 变更为 “" + dto.PrincipalPhone + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.PrincipalDuty != entity.PrincipalDuty)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“负责人职务” " + " ，由 “" + entity.PrincipalDuty + "” 变更为 “" + dto.PrincipalDuty + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.FirstSigner != entity.FirstSigner)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“第一签约人” " + " ，由 “" + entity.FirstSigner + "” 变更为 “" + dto.FirstSigner + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.FirstSigningTime != entity.FirstSigningTime)
            {
                var dtoFirstSigningTime = dto.FirstSigningTime == null ? null : Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd");
                var entityFirstSigningTime = entity.FirstSigningTime == null ? null : Convert.ToDateTime(entity.FirstSigningTime).ToString("yyyy-MM-dd");
                if (dtoFirstSigningTime != entityFirstSigningTime)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“第一签约时间” " + " ，由 “" + Convert.ToDateTime(entity.FirstSigningTime).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
                }
            }

            if (dto.ContractStartDate != entity.ContractStartDate)
            {
                var dtoContractStartDate = dto.ContractStartDate == null ? null : Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd");
                var entityContractStartDate = entity.ContractStartDate == null ? null : Convert.ToDateTime(entity.ContractStartDate).ToString("yyyy-MM-dd");
                if (dtoContractStartDate != entityContractStartDate)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同开始时间” " + " ，由 “" + Convert.ToDateTime(entity.ContractStartDate).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
                }
            }

            if (dto.ContractExpireDate != entity.ContractExpireDate)
            {
                var dtoContractExpireDate = dto.ContractExpireDate == null ? null : Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd");
                var entityContractExpireDate = entity.ContractExpireDate == null ? null : Convert.ToDateTime(entity.ContractExpireDate).ToString("yyyy-MM-dd");
                if (dtoContractExpireDate != entityContractExpireDate)
                {
                    modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同结束时间” " + " ，由 “" + Convert.ToDateTime(entity.ContractExpireDate).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                    customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
                }
            }

            if (dto.BelongingBusiness != entity.BelongingBusiness)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“所属业务员” " + " ，由 “" + entity.BelongingBusiness + "” 变更为 “" + dto.BelongingBusiness + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (dto.Address != entity.Address)
            {
                modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户地址” " + " ，由 “" + entity.Address + "” 变更为 “" + dto.Address + "”" + Environment.NewLine;
                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(entity.Id, dto.Updater, modifiedContent));
            }

            if (customerArchivesChangeContentEntities.Count > 0)
            {
                await _context.CustomerArchivesChangeContent.AddRangeAsync(customerArchivesChangeContentEntities);
            }
        }

        /// <summary>
        /// 创建客户档案变更记录实体数据
        /// </summary>
        /// <param name="customerArchivesId"></param>
        /// <param name="creator"></param>
        /// <param name="modifiedContent"></param>
        /// <returns></returns>
        private static CustomerArchivesChangeContentEntity CreateCustomerArchivesChangeContentEntity(string customerArchivesId, string creator, string modifiedContent)
        {
            CustomerArchivesChangeContentEntity customerArchivesChangeContentEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = creator,
                CreateDateTime = DateTime.Now,
                CustomerArchivesId = customerArchivesId,
                ModifiedContent = modifiedContent
            };

            return customerArchivesChangeContentEntity;
        }

        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> BatchEditDataAsync(CustomerArchivesUpdateDto dto)
        {
            var queryList = await _context.CustomerArchives.Where(x => !x.IsDeleted && dto.IdArray.Contains(x.Id)).ToListAsync();

            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntities = new();
            string modifiedContent = string.Empty;

            if (queryList.Count > 0)
            {
                foreach(var item in queryList)
                {
                    if (dto.IsIntentionStr.IsNotBlank())
                    {
                        var oldIsIntentionStr = item.IsIntention ? "意向客户" : "已合作客户";

                        if(dto.IsIntentionStr != oldIsIntentionStr)
                        {
                            modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“是否意向客户” " + " ，由 “" + oldIsIntentionStr + "” 变更为 “" + dto.IsIntentionStr + "”" + Environment.NewLine;

                            var createCustomerArchivesChangeContentEntity = CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent);
                            if (dto.IsIntentionStr == "意向客户")
                            {
                                createCustomerArchivesChangeContentEntity.IndustryTransferIntentionTime = DateTime.Now;
                            }
                            else
                            {
                                createCustomerArchivesChangeContentEntity.IntentionTransferIndustryTime = DateTime.Now;
                            }
                            createCustomerArchivesChangeContentEntity.BelongingBusiness = item.BelongingBusiness;
                            createCustomerArchivesChangeContentEntity.BelongingBusinessId = item.BelongingBusinessId;
                            customerArchivesChangeContentEntities.Add(createCustomerArchivesChangeContentEntity);
                            var isIntention = dto.IsIntentionStr == "意向客户";
                            item.IsIntention = isIntention;
                        }
                    }
                    if (dto.CustomerLevelStr.IsNotBlank())
                    {
                        var oldCustomerLevelStr = item.CustomerLevel == 0 ? "普通客户" : "VIP客户";
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户级别” " + " ，由 “" + oldCustomerLevelStr + "” 变更为 “" + dto.CustomerLevelStr + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.CustomerLevel = dto.CustomerLevelStr == "普通客户" ? 0 : 1;
                    }
                    if (dto.BelongingBusiness.IsNotBlank())
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“所属业务员” " + " ，由 “" + item.BelongingBusiness + "” 变更为 “" + dto.BelongingBusiness + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.BelongingBusiness = dto.BelongingBusiness;
                        item.BelongingBusinessId = dto.BelongingBusinessId;
                    }
                    if (dto.FirstSigner.IsNotBlank())
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“第一签约人” " + " ，由 “" + item.FirstSigner + "” 变更为 “" + dto.FirstSigner + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.FirstSigner = dto.FirstSigner;
                        item.FirstSignerId = dto.FirstSignerId;
                    }
                    if (dto.CustomerType.IsNotBlank())
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“客户类别” " + " ，由 “" + item.CustomerType + "” 变更为 “" + dto.CustomerType + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.CustomerType = dto.CustomerType;
                    }
                    if (dto.FirstSigningTime != null)
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“第一签约时间” " + " ，由 “" + Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.FirstSigningTime).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.FirstSigningTime = dto.FirstSigningTime;
                    }
                    if (dto.ContractStartDate != null)
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同开始时间” " + " ，由 “" + Convert.ToDateTime(item.ContractStartDate).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.ContractStartDate).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.ContractStartDate = dto.ContractStartDate;
                    }
                    if (dto.ContractExpireDate != null)
                    {
                        modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + dto.Updater + " 变更“合同到期时间” " + " ，由 “" + Convert.ToDateTime(item.ContractExpireDate).ToString("yyyy-MM-dd") + "” 变更为 “" + Convert.ToDateTime(dto.ContractExpireDate).ToString("yyyy-MM-dd") + "”" + Environment.NewLine;
                        customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(item.Id, dto.Updater, modifiedContent));
                        item.ContractExpireDate = dto.ContractExpireDate;
                    }
                }

                if (dto.BelongingBusiness.IsNotBlank() || dto.FirstSigner.IsNotBlank() || dto.CustomerType.IsNotBlank() || dto.FirstSigningTime != null)
                {
                    var customerUnitArray = queryList.Select(x => x.CustomerUnit).ToArray();
                    var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit)).ToListAsync();
                    var queryIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();
                    var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryIdArray.Contains(x.BasicInformationId)).ToListAsync();
                    foreach (var item in queryBasicInformationList)
                    {
                        if (dto.BelongingBusiness.IsNotBlank())
                        {
                            item.BelongingBusiness = dto.BelongingBusiness;
                            item.BelongingBusinessId = dto.BelongingBusinessId;
                        }
                        if (dto.FirstSigner.IsNotBlank())
                        {
                            item.FirstSigner = dto.FirstSigner;
                            item.FirstSignerId = dto.FirstSignerId;
                        }
                        if (dto.FirstSigningTime != null)
                        {
                            item.FirstSigningTime = dto.FirstSigningTime;
                        }
                        if (dto.CustomerType.IsNotBlank())
                        {
                            item.CostomerType = dto.CustomerType;
                        }
                    }
                    foreach (var item in queryInstallAccountList)
                    {
                        if (dto.BelongingBusiness.IsNotBlank())
                        {
                            item.BelongingBusiness = dto.BelongingBusiness;
                            item.BelongingBusinessId = dto.BelongingBusinessId;
                        }
                        if (dto.FirstSigner.IsNotBlank())
                        {
                            item.FirstSigner = dto.FirstSignerExt;
                            item.FirstSignerId = dto.FirstSignerId;
                        }
                        if (dto.FirstSigningTime != null)
                        {
                            item.FirstSigningTime = dto.FirstSigningTime;
                        }
                    }
                }

                if (customerArchivesChangeContentEntities.Count > 0)
                {
                    await _context.CustomerArchivesChangeContent.AddRangeAsync(customerArchivesChangeContentEntities);
                }

                return await _context.SaveChangesAsync() > 0;
            }
            else
            {
                return false;
            }
        }

        public async Task<PagedResult<BasicInformationDto>> SelectBasicInformationList(BasicInformationFilters filters)
        {
            if (filters == null)
                return new PagedResult<BasicInformationDto>(1, 1);

            IQueryable<BasicInformationEntity> query =await QueryBasicinformation(filters);

            var currentDate = DateTime.Now;
            var querySelect = query.Select(x => new BasicInformationDto
            {
                InstallId = x.InstallId,
                CKSIMInfoId = x.CKSIMInfoId,
                InstallationMode = x.InstallationMode,
                CarNum = x.CarNum,
                SecondCarNum = x.SecondCarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                SimID = x.SimID,
                TerminalID = x.TerminalID,
                FrameNumber = x.FrameNumber,
                MotorCade = x.MotorCade,
                EquipmentName = x.EquipmentName,
                InstallDate = x.InstallDate,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                PlatformType = x.PlatformType,
                ServiceFee = x.ServiceFee,
                AccumulatedArrears =
                    x.NextTimePayDate != null &&
                    x.ServiceFee != null &&
                    x.NextTimePayDate.Value < currentDate
                    ? (
                        (currentDate.Year - x.NextTimePayDate.Value.Year) +
                        (x.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                    ) * x.ServiceFee.Value
                    : 0,
                ServiceFeeUnit = x.ServiceFeeUnit,
                PaymentMode = x.PaymentMode,
                InstallFee = x.InstallFee,
                ThisTimePayDate = x.ThisTimePayDate,
                NextTimePayDate = x.NextTimePayDate,
                LastPayDate = x.LastPayDate,
                UseState = x.UseState,
                UseStateDate = x.UseStateDate,
                ContactMode = x.ContactMode,
                MarketFee = x.MarketFee,
                IsOnAccount = x.IsOnAccount,
                IsRead = x.IsRead,
                Remarks = x.Remarks,
                ModifiedContents = x.ModifiedContents,
                CheckStatus = x.CheckStatus,
                CarType = x.CarType,
                BelongingBusinessId = x.BelongingBusinessId,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                ChargeStatus = x.ChargeStatus
            });

            List<BasicInformationDto> queryList = new();
            int records = 0;

            if (filters.IsSelectExpirat)
            {
                var queryBasicInformationList = await querySelect.ToListAsync();


                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                var basicInformationServuceFeeList = queryBasicInformationList.Where(x => x.UseState == "在网" && x.NextTimePayDate < dateTime).ToList();
                var queryBasicInformationIdArray = basicInformationServuceFeeList.Select(x => x.Id).ToArray();
                // 获取不挂账且未回款的安装账户列表
                var queryInstallAccountList = await _context.InstallAccount
                    .Where(x => !x.IsDeleted
                        && x.NotReceivedAmount > 0
                        && queryBasicInformationIdArray.Contains(x.BasicInformationId)
                        && filters.CostomerUnit == x.CostomerUnit
                        && x.PaymentState != "已回款")
                    .Select(x => new { x.BasicInformationId, x.PaymentMode, x.InstallDate })
                    .ToListAsync();

                // 使用字典来加快查找速度
                var installAccountDict = queryInstallAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                List<BasicInformationDto> selectList = new();

                foreach (var item in basicInformationServuceFeeList)
                {
                    DateTime? startDate = null;

                    // 如果有挂账安装费未回款
                    if (installAccountDict.ContainsKey(item.Id))
                    {
                        var acc = installAccountDict[item.Id]
                                  .OrderByDescending(x => x.InstallDate)
                                  .FirstOrDefault();

                        if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                        {
                            var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                            if (startDate == null || tmpStartDate > startDate.Value)
                            {
                                startDate = tmpStartDate;
                            }
                        }
                    }

                    // 如果 NextTimePayDate 也有值 → 和 startDate 比较取最大
                    if (item.NextTimePayDate.HasValue)
                    {
                        if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                        {
                            startDate = item.NextTimePayDate.Value;
                        }
                    }

                    if (startDate == null) continue;

                    if (startDate > dateTime) continue;

                    selectList.Add(item);
                }

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                if (String.IsNullOrEmpty(filters.sidx))
                {
                    selectList = selectList.OrderByDescending(x => x.CreateDateTime).ToList();
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        selectList = selectList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                    }
                    else
                    {
                        selectList = selectList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                    }
                }

                queryList = selectList.Skip(skip).Take(filters.rows).ToList();
                records = selectList.Count;
            }
            else
            {
                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                if (String.IsNullOrEmpty(filters.sidx))
                {
                    querySelect = querySelect.OrderByDescending(x => x.CreateDateTime);
                }
                else
                {
                    if (filters.sord.Equals("asc"))
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                    }
                    else
                    {
                        querySelect = QueryableExtensions.ApplySorting(querySelect, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                    }
                }

                queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();
                records = querySelect.Count();
            }

            return new PagedResult<BasicInformationDto>
            {
                rows = queryList,
                records = records,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        public async Task<string> ImportBasicInformationExcel(BasicInformationFilters filter)
        {
            try
            {
                IQueryable<BasicInformationEntity> query = await QueryBasicinformation(filter);

                var queryData = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

                if (filter.IsSelectExpirat)
                {
                    var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && filter.CostomerUnit == x.CostomerUnit).ToListAsync();

                    var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                    var basicInformationServuceFeeList = queryData.Where(x => x.UseState == "在网" && x.NextTimePayDate < dateTime).ToList();
                    var queryBasicInformationIdArray = basicInformationServuceFeeList.Select(x => x.Id).ToArray();
                    var installAccountList = queryInstallAccountList.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款").ToList();
                    var installAccountDict = installAccountList
                        .GroupBy(x => x.BasicInformationId)
                        .ToDictionary(g => g.Key, g => g.ToList());

                    if (basicInformationServuceFeeList.Count > 0)
                    {
                        basicInformationServuceFeeList = basicInformationServuceFeeList
                                .Where(item => !installAccountDict.ContainsKey(item.Id))
                                .ToList();
                    }

                    queryData = basicInformationServuceFeeList;
                }

                if (queryData.Count > 0)
                {

                    //添加Excel列头
                    DataTable dt = new();
                    dt.Columns.Add("数据来源", typeof(string));
                    dt.Columns.Add("是否挂账", typeof(string));
                    dt.Columns.Add("车类型", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("第二车牌号", typeof(string));
                    dt.Columns.Add("自编号", typeof(string));
                    dt.Columns.Add("客户单位名称", typeof(string));
                    dt.Columns.Add("客户类型", typeof(string));
                    dt.Columns.Add("SIM卡号", typeof(string));
                    dt.Columns.Add("车载号", typeof(string));
                    dt.Columns.Add("车架号", typeof(string));
                    dt.Columns.Add("隶属车队", typeof(string));
                    dt.Columns.Add("设备名称", typeof(string));
                    dt.Columns.Add("安装日期", typeof(string));
                    dt.Columns.Add("部门", typeof(string));
                    dt.Columns.Add("安装业务员", typeof(string));
                    dt.Columns.Add("入账业务员", typeof(string));
                    dt.Columns.Add("所属业务员", typeof(string));
                    dt.Columns.Add("第一签约人", typeof(string));
                    dt.Columns.Add("第一签约时间", typeof(string));
                    dt.Columns.Add("平台名称", typeof(string));
                    dt.Columns.Add("服务费", typeof(string));
                    dt.Columns.Add("累计欠款", typeof(string));
                    dt.Columns.Add("服务费单位", typeof(string));
                    dt.Columns.Add("缴费方式", typeof(string));
                    dt.Columns.Add("安装费", typeof(string));
                    dt.Columns.Add("上次缴费时间", typeof(string));
                    dt.Columns.Add("下次缴费时间", typeof(string));
                    dt.Columns.Add("最后入账时间", typeof(string));
                    dt.Columns.Add("使用状态", typeof(string));
                    dt.Columns.Add("退网/暂停时间", typeof(string));
                    dt.Columns.Add("车主联系方式", typeof(string));
                    dt.Columns.Add("市场费", typeof(string));
                    dt.Columns.Add("变更内容", typeof(string));
                    dt.Columns.Add("备注", typeof(string));

                    var currentDate = DateTime.Now;
                    foreach (BasicInformationEntity ve in queryData)
                    {
                        var accumulatedArrears =
                           ve.NextTimePayDate != null &&
                           ve.ServiceFee != null &&
                           ve.NextTimePayDate.Value < currentDate
                           ? (
                               (currentDate.Year - ve.NextTimePayDate.Value.Year) +
                               (ve.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                           ) * ve.ServiceFee.Value
                           : 0;

                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["数据来源"] = ve.InstallId.IsBlank() == true ? "手动录入" : "新装结单";
                        row["是否挂账"] = ve.IsOnAccount == true ? "已挂账" : "未挂账";
                        row["车类型"] = ve.CarType;
                        row["车牌号"] = ve.CarNum;
                        row["第二车牌号"] = ve.SecondCarNum;
                        row["自编号"] = ve.SelfMadeNumber;
                        row["客户单位名称"] = ve.CostomerUnit;
                        row["客户类型"] = ve.CostomerType;
                        row["SIM卡号"] = ve.SimID;
                        row["车载号"] = ve.TerminalID;
                        row["车架号"] = ve.FrameNumber;
                        row["隶属车队"] = ve.MotorCade;
                        row["设备名称"] = ve.EquipmentName;
                        row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                        row["部门"] = ve.DepartmentName;
                        row["安装业务员"] = ve.Business;
                        row["入账业务员"] = ve.EntryBusiness;
                        row["所属业务员"] = ve.BelongingBusiness;
                        row["第一签约人"] = ve.FirstSigner;
                        row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                        row["平台名称"] = ve.PlatformType;
                        row["服务费"] = ve.ServiceFee;
                        row["累计欠款"] = accumulatedArrears;
                        row["服务费单位"] = ve.ServiceFeeUnit;
                        row["缴费方式"] = ve.PaymentMode;
                        row["安装费"] = ve.InstallFee;
                        row["上次缴费时间"] = ve.ThisTimePayDate == null ? "" : Convert.ToDateTime(ve.ThisTimePayDate).ToString("yyyy-MM-dd");
                        row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                        row["最后入账时间"] = ve.LastPayDate == null ? "" : Convert.ToDateTime(ve.LastPayDate).ToString("yyyy-MM-dd");
                        row["使用状态"] = ve.UseState;
                        row["退网/暂停时间"] = ve.UseStateDate == null ? "" : Convert.ToDateTime(ve.UseStateDate).ToString("yyyy-MM-dd");
                        row["车主联系方式"] = ve.ContactMode;
                        row["市场费"] = ve.MarketFee;
                        row["变更内容"] = ve.ModifiedContents;
                        row["备注"] = ve.Remarks;

                        dt.Rows.Add(row);
                    }
                    var fileName = "财务基础资料";

                    var guid = Guid.NewGuid().ToString("N");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
                    var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

                    if (flag)
                    {
                        return "导出成功" + getpath;
                    }
                    else
                    {
                        return "导出失败";
                    }
                }
                else
                {
                    return "要导的数据为空";
                }

            }
            catch (Exception ex)
            {
                log.Error("【财务基础资料导出】" + ex.ToString());
                return "导出失败" + ex.ToString();
            }
        }

        /// <summary>
        /// 筛选基础资料的查询条件与权限
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <param name="isCache">是否缓存不存在的车牌号码数据</param>
        /// <returns></returns>
        private async Task<IQueryable<BasicInformationEntity>> QueryBasicinformation(BasicInformationFilters filters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && (x.UseState == "在网" || x.UseState == "暂停") && x.CostomerUnit == filters.CostomerUnit);

            if (filters.InstallationMode.IsNotBlank())
            {
                query = query.Where(x => x.InstallationMode == filters.InstallationMode);
            }
            if (filters.CarType.IsNotBlank())
            {
                query = query.Where(x => x.CarType == filters.CarType);
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType == filters.CostomerType);
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value >= filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate.Value <= filters.EndNextTimePayDate);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID == filters.TerminalID);
            }
            if (filters.FirstSigningTime != null)
            {
                query = query.Where(x => x.FirstSigningTime.Value == filters.FirstSigningTime);
            }
            return query;
        }

        public async Task<PagedResult<InstallAccountDto>> SelectInstallExpirationCarDetailList(InstallAccountFilters filters)
        {
            if (filters == null)
                return new PagedResult<InstallAccountDto>(1, 0);

            IQueryable<InstallAccountDto> queryData = QueryFilterData(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryData = queryData.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryData = QueryableExtensions.ApplySorting(queryData, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    queryData = QueryableExtensions.ApplySorting(queryData, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var sum = await queryData.Select(x => x.Id).ToListAsync();

            var querySelect = queryData.Skip(skip).Take(filters.rows);

            return new PagedResult<InstallAccountDto>
            {
                rows = await querySelect.ToListAsync(),
                records = sum.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 获取过滤后的新装挂账数据
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <returns></returns>
        private IQueryable<InstallAccountDto> QueryFilterData(InstallAccountFilters filters)
        {
            var query = _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && x.CostomerUnit == filters.CostomerUnit);

            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState != null && x.UseState.Contains(filters.UseState));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID != null && x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.StartInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value >= filters.StartInstallDate);
            }
            if (filters.EndInstallDate != null)
            {
                query = query.Where(x => x.InstallDate.Value <= filters.EndInstallDate);
            }
            if (filters.PaymentMode.IsNotBlank())
            {
                query = query.Where(x => x.PaymentMode == filters.PaymentMode);
            }
            if (filters.PaymentState.IsNotBlank())
            {
                query = query.Where(x => x.PaymentState == filters.PaymentState);
            }

            var querySelect = query.Select(x => new InstallAccountDto
            {
                BasicInformationId = x.BasicInformationId,
                InstallId = x.InstallId,
                BatchId = x.BatchId,
                CostomerUnit = x.CostomerUnit,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                EquipmentName = x.EquipmentName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentName,
                BusinessId = x.BusinessId,
                Business = x.Business,
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                EntryBusinessId = x.EntryBusinessId,
                EntryBusiness = x.EntryBusiness,
                FirstSignerId = x.FirstSignerId,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                InstallDate = x.InstallDate,
                PaymentMode = x.PaymentMode,
                InstallFee = x.InstallFee,
                ServiceFee = x.ServiceFee,
                ReceivableAmount = x.ReceivableAmount,
                ReceivedAmount = x.ReceivedAmount,
                NotReceivedAmount = x.NotReceivedAmount,
                PaymentState = x.PaymentState,
                PaymentStateText = x.PaymentState,
                Remarks = x.Remarks,
                MarketFee = x.MarketFee,
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                UseState = x.UseState,
                CarType = x.CarType,
            });

            return querySelect;
        }

        public async Task<string> ImportExcelInstallExpirationCarDetail(InstallAccountFilters filter)
        {
            IQueryable<InstallAccountDto> query = QueryFilterData(filter);

            var queryData = await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new
                {
                    x.NotReceivedAmount,
                    x.ReceivedAmount,
                    x.ReceivableAmount,
                    x.ServiceFee,
                    x.InstallFee,
                    x.MarketFee,
                    x.PaymentMode,
                    x.InstallDate,
                    x.FirstSigningTime,
                    x.FirstSigner,
                    x.BelongingBusiness,
                    x.Business,
                    x.EquipmentName,
                    x.TerminalID,
                    x.SelfMadeNumber,
                    x.CarNum,
                    x.MotorCade,
                    x.CostomerUnit,
                    x.PaymentState,
                    x.UseState,
                    x.CarType
                }).ToListAsync();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("回款状态", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));
            dt.Columns.Add("单位名称", typeof(string));
            dt.Columns.Add("隶属车队", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车类型", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("设备名称", typeof(string));
            dt.Columns.Add("所属业务员", typeof(string));
            dt.Columns.Add("业务员", typeof(string));
            dt.Columns.Add("第一签约人", typeof(string));
            dt.Columns.Add("第一签约时间", typeof(string));
            dt.Columns.Add("安装日期", typeof(string));
            dt.Columns.Add("缴费方式", typeof(string));
            dt.Columns.Add("市场费", typeof(string));
            dt.Columns.Add("安装费", typeof(string));
            dt.Columns.Add("服务费", typeof(string));
            dt.Columns.Add("应收金额", typeof(string));
            dt.Columns.Add("已收金额", typeof(string));
            dt.Columns.Add("未收金额", typeof(string));

            foreach (var ve in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["回款状态"] = ve.PaymentState;
                row["使用状态"] = ve.UseState;
                row["单位名称"] = ve.CostomerUnit;
                row["隶属车队"] = ve.MotorCade;
                row["车牌号"] = ve.CarNum;
                row["车类型"] = ve.CarType;
                row["自编号"] = ve.SelfMadeNumber;
                row["车载号"] = ve.TerminalID;
                row["设备名称"] = ve.EquipmentName;
                row["所属业务员"] = ve.BelongingBusiness;
                row["业务员"] = ve.Business;
                row["第一签约人"] = ve.FirstSigner;
                row["第一签约时间"] = ve.FirstSigningTime == null ? "" : Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd");
                row["安装日期"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                row["缴费方式"] = ve.PaymentMode;
                row["市场费"] = ve.MarketFee;
                row["安装费"] = ve.InstallFee;
                row["服务费"] = ve.ServiceFee;
                row["应收金额"] = ve.ReceivableAmount;
                row["已收金额"] = ve.ReceivedAmount;
                row["未收金额"] = ve.NotReceivedAmount;

                dt.Rows.Add(row);
            }

            var fileName = "财务新装未回款资料";

            var guid = Guid.NewGuid().ToString("N");
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
            var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

            var sheetName = fileName;

            FileInfo file = new(path);
            if (file.Exists)
            {
                file.Delete();
                file = new FileInfo(path);
            }

            var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

            if (flag)
            {
                return "导出成功" + getpath;
            }
            else
            {
                return "导出失败";
            }
        }

        /// <summary>
        /// 添加客户档案（带附件）
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        public async Task<string> AddWithFilesAsync(CustomerArchivesAddDto dto, IFormFileCollection files)
        {
            dto.CustomerUnit = dto.CustomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
            if (_context.CustomerArchives.Any(u => !u.IsDeleted && u.CustomerUnit == dto.CustomerUnit))
            {
                return "exist";
            }
            dto.BelongingBusiness = dto.BelongingBusinessExt;
            dto.FirstSigner = dto.FirstSignerExt;
            var entity = _mapper.Map<CustomerArchivesAddDto, CustomerArchivesEntity>(dto);
            entity.DataSource = DataSourceType.PC;

            // 处理附件上传
            if (files != null && files.Count > 0)
            {
                var attachments = await ProcessFileUploadAsync(files);
                if (attachments != null && attachments.Count > 0)
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachments);

                }
            }
            _context.CustomerArchives.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 处理文件上传
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        private async Task<List<AttachmentDto>> ProcessFileUploadAsync(IFormFileCollection files)
        {
            var attachments = new List<AttachmentDto>();
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CustomerArchives");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            if (files == null)
            {
                return attachments;
            }

            var allowedExtensions = new List<string> {
                ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
            };

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                {
                    continue;
                }

                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    continue;
                }

                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                attachments.Add(new AttachmentDto
                {
                    FileName = file.FileName,
                    FilePath = $"/UploadFile/CustomerArchives/{fileName}",
                    FileSize = file.Length,
                    FileType = fileExtension,
                    UploadTime = DateTime.Now
                });
            }

            return attachments;
        }

        /// <summary>
        /// 保存附件
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <param name="files">新上传的文件</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <returns></returns>
        public async Task<bool> SaveAttachmentsAsync(string id, IFormFileCollection files, string existingAttachmentsJson)
        {
            try
            {
                var entity = await _context.CustomerArchives.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                var allAttachments = new List<AttachmentDto>();

                // 解析已存在的附件
                if (!string.IsNullOrEmpty(existingAttachmentsJson))
                {
                    try
                    {
                        allAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingAttachmentsJson);
                        if (allAttachments == null)
                        {
                            allAttachments = new List<AttachmentDto>();
                        }
                    }
                    catch
                    {
                        allAttachments = new List<AttachmentDto>();
                    }
                }

                // 处理新上传的文件
                if (files != null && files.Count > 0)
                {
                    var newAttachments = await ProcessFileUploadAsync(files);
                    if (newAttachments != null && newAttachments.Count > 0)
                    {
                        allAttachments.AddRange(newAttachments);
                    }
                }

                // 更新附件字段
                entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(allAttachments);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                log.Error($"保存客户档案附件失败：{ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// 下载所有附件（压缩包）
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id)
        {
            try
            {
                var entity = await _context.CustomerArchives.FindAsync(id);
                if (entity == null)
                {
                    throw new Exception("客户档案不存在");
                }

                var attachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(entity.Enclosure))
                {
                    try
                    {
                        attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(entity.Enclosure);
                    }
                    catch
                    {
                        attachments = new List<AttachmentDto>();
                    }
                }

                if (attachments == null || attachments.Count == 0)
                {
                    throw new Exception("没有附件可下载");
                }

                var folderName = GetSafeFileName(entity.CustomerUnit ?? "客户附件");
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"{entity.CustomerUnit}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip");

                using (var zipFile = new ZipArchive(File.Create(tempZipPath), ZipArchiveMode.Create))
                {
                    var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var attachment in attachments)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                        if (File.Exists(filePath))
                        {
                            var safeName = GetSafeFileName(attachment.FileName);
                            var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, folderName, safeName);
                            var entry = zipFile.CreateEntry(uniqueEntryName);
                            using (var entryStream = entry.Open())
                            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                            {
                                await fileStream.CopyToAsync(entryStream);
                            }
                        }
                    }
                }

                var fileBytes = await File.ReadAllBytesAsync(tempZipPath);
                var fileName = $"{entity.CustomerUnit}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip";

                File.Delete(tempZipPath);

                return (fileBytes, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"下载客户档案附件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 获取安全的文件名（移除非法字符）
        /// </summary>
        private string GetSafeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return "未命名";

            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var c in invalidChars)
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName;
        }

        /// <summary>
        /// 从集合中获取唯一的条目名称
        /// </summary>
        private string GetUniqueEntryNameFromSet(HashSet<string> entryNames, string folderName, string fileName)
        {
            var entryName = $"{folderName}/{fileName}";
            var baseName = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var counter = 1;

            while (entryNames.Contains(entryName))
            {
                entryName = $"{folderName}/{baseName}_{counter}{extension}";
                counter++;
            }

            entryNames.Add(entryName);
            return entryName;
        }
    }
}