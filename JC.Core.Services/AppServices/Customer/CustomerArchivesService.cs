using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

            foreach(var item in queryList)
            {
                var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Select(x => x.First()).ToList();
                item.CarSum = basicInformationList.Count.ToString();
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
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && customerUnitArray.Contains(x.CostomerUnit) && x.UseState != "退网").ToListAsync();

            foreach (var item in queryList)
            {
                var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item.CustomerUnit).GroupBy(x => x.CarNum).Select(x => x.First()).ToList();
                item.CarSum = basicInformationList.Count.ToString();
            }

            if (queryList.Count > 0)
            {
                DataTable dt = new();
                dt.Columns.Add("客户名称", typeof(string));
                dt.Columns.Add("车辆数", typeof(string));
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
    }
}