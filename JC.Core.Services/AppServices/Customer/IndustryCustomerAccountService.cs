using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Jcts.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class IndustryCustomerAccountService : IIndustryCustomerAccountService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public IndustryCustomerAccountService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerAccountDto>> SearchAsync(IndustryCustomerAccountFilters filters)
        {
            IQueryable<IndustryCustomerAccountEntity> query = QueryCustomerArchives(filters);

            var querySelect = await query.Select(x => new IndustryCustomerAccountDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerType = x.CustomerType,
                CarCount = x.CarCount,
                MemberShipGroup = x.MemberShipGroup,
                Money = x.Money,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            }).PagingAsync(filters.page, filters.rows);

            return new PagedResult<IndustryCustomerAccountDto>
            {
                rows = querySelect.rows,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }


        /// <summary>
        /// 车辆付款申请编辑列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public PagedResult<IndustryCustomerEditDto> SearchCarDetails(IndustryCustomerAccountEditFilters filters)
        {
            IQueryable<IndustryCustomerAccountDetailsEntity> arr = QueryCarPay(filters);

            var industryCustomer = arr.Select(x => new IndustryCustomerEditDto
            {
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ServiceBeginTimeEx = Convert.ToDateTime(x.ServiceBeginTime).ToString("yyyy-MM-dd"),
                ServiceEndTimeEx = Convert.ToDateTime(x.ServiceEndTime).ToString("yyyy-MM-dd"),
                Month = x.Month,
                ServiceFee = x.ServiceFee,
                InstallFee = x.InstallFee,
                Money = x.Money,
                Remarks = x.Remarks,
                Id = x.Id,
            }).Paging(filters.page, filters.rows);

            return new PagedResult<IndustryCustomerEditDto>
            {
                rows = industryCustomer.rows,
                records = arr.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 查看付款申请
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public IndustryCustomerCarPayDto PreviewExcel(IndustryCustomerCarPayDto dto)
        {
            var industryCustomerAccount = _context.IndustryCustomerAccount.FirstOrDefault(x => !x.IsDeleted && x.Id == dto.IndustryCustomerAccountId && !x.IsEntry);

            var allMoneyChinese = MoneyChinese((decimal)industryCustomerAccount.Money);

            if (dto.Money != null && dto.FeeType.IsNotBlank() && dto.BusinessContacts.IsNotBlank())
            {
                industryCustomerAccount.Money = dto.Money;
                industryCustomerAccount.FeeType = dto.FeeType;
                industryCustomerAccount.BusinessContacts = dto.BusinessContacts;
            };

            var entity = new IndustryCustomerCarPayDto
            {
                CustomerUnit = industryCustomerAccount.CustomerUnit,
                NowTime = industryCustomerAccount.CreateDateTime.ToString("yyyy-MM-dd"),
                NowTimeYear = industryCustomerAccount.CreateDateTime.ToString("yyyy"),
                AllMoney = industryCustomerAccount.Money,
                FeeType = industryCustomerAccount.FeeType,
                AllMoneyChinese = allMoneyChinese,
                IndustryCustomerAccountId = dto.IndustryCustomerAccountId,
                BusinessContacts = industryCustomerAccount.BusinessContacts,
            };

            return entity;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id">表ID</param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> FindAsync(string id)
        {
            var entity = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsEntry && x.Id == id);

            var entities = _context.IndustryCustomerAccountDetails.Where(x => !x.IsDeleted && !x.IsEntry && x.IndustryCustomerAccountId == id);
            
            var dto = _mapper.Map<IndustryCustomerAccountEntity, IndustryCustomerCarPayDto>(entity);

            dto.IndustryCustomerAccountId = entity.Id;
            
            var carNums = String.Join(" , ", entities.Select(b => b.CarNum).ToArray());

            dto.SelectCar = carNums;
            
            return dto;
        }

        /// <summary>
        /// 入账页面
        /// </summary>
        /// <param name="id">表ID</param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> FindEntry(string id)
        {
            var entity = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsEntry && x.Id == id);

            var dto = _mapper.Map<IndustryCustomerAccountEntity, IndustryCustomerCarPayDto>(entity);

            dto.IndustryCustomerAccountId = entity.Id;
            dto.EntryMoney = dto.Money;
            dto.EntryTimeStr = DateTime.Now.ToString("yyyy-MM-dd");

            return dto;
        }

        /// <summary>
        /// 车辆付款申请编辑列表
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerEditDto>> SelectPayApply(IndustryCustomerAccountFilters filters)
        {
            var industryCustomerAccountDetails = _context.IndustryCustomerAccountDetails.Where(x => x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId && !x.IsEntry && !x.IsDeleted);

            var industryCustomer = industryCustomerAccountDetails.Select(x => new IndustryCustomerEditDto
            {
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ServiceBeginTimeEx = Convert.ToDateTime(x.ServiceBeginTime).ToString("yyyy-MM-dd"),
                ServiceEndTimeEx = Convert.ToDateTime(x.ServiceEndTime).ToString("yyyy-MM-dd"),
                Month = x.Month,
                ServiceFee = x.ServiceFee,
                InstallFee = x.InstallFee,
                Money = x.Money,
                Remarks = x.Remarks,
                Id = x.Id,
            });

            return new PagedResult<IndustryCustomerEditDto>
            {
                rows = await industryCustomer.ToListAsync(),
                records = industryCustomerAccountDetails.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updater">当前用户名</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(item => id == item.Id);
                var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == entity.IndustryCustomerAccountId);

                industryCustomerAccount.CarCount -= 1;
                industryCustomerAccount.Money -= entity.Money;
                industryCustomerAccount.Updater = updater;
                industryCustomerAccount.UpdateTime = DateTime.Now;

                entity.IsDeleted = true;
                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">当前用户名</param>
        /// <returns></returns>
        public async Task<bool> BatchUpdate(IndustryCustomerEditDto dto, string updater)
        {
            decimal? alterMoney = 0;
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = _context.IndustryCustomerAccountDetails.Where(u => dto.Ids.Contains(u.Id));

                foreach (var item in entity)
                {
                    if (!string.IsNullOrEmpty(dto.MotorCade))
                    {
                        item.MotorCade = dto.MotorCade;
                    }

                    if (dto.Month != 0)
                    {
                        item.Month = dto.Month;
                    }

                    if (dto.ServiceFee != null)
                    {
                        item.ServiceFee = dto.ServiceFee;
                    }

                    if (dto.InstallFee != null)
                    {
                        item.InstallFee = dto.InstallFee;
                    }

                    if (dto.Money != null)
                    {
                        alterMoney += dto.Money - item.Money;
                        item.Money = dto.Money;
                    }

                    if (null != dto.Remarks)
                    {
                        item.Remarks = dto.Remarks;
                    }

                    if (null != dto.ServiceBeginTime)
                    {
                        item.ServiceBeginTime = Convert.ToDateTime(dto.ServiceBeginTime);
                    }

                    if (null != dto.ServiceEndTime)
                    {
                        item.ServiceEndTime = Convert.ToDateTime(dto.ServiceEndTime);
                    }
                }
                if(alterMoney != 0)
                {
                    var entities = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(u => entity.FirstOrDefault(x => !x.IsDeleted).IndustryCustomerAccountId == u.Id);
                    entities.Money += alterMoney;
                    entities.UpdateTime = DateTime.Now;
                    entities.Updater = updater;
                }
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 单个车辆付款申请编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IndustryCustomerEditDto> FindEditCarPay(string id)
        {
            var entity = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var dto = _mapper.Map<IndustryCustomerAccountDetailsEntity,IndustryCustomerEditDto>(entity);
            dto.ServiceBeginTimeEx = Convert.ToDateTime(dto.ServiceBeginTime).ToString("yyyy-MM-dd");
            dto.ServiceEndTimeEx = Convert.ToDateTime(dto.ServiceEndTime).ToString("yyyy-MM-dd");
            return dto;
        }

        /// <summary>
        /// 编辑车辆付款申请保存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="updater">当前用户名</param>
        /// <returns></returns>
        public async Task<bool> UpdateCarPay(IndustryCustomerEditDto dto, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.IndustryCustomerAccountDetails.FirstOrDefaultAsync(x => x.Id == dto.Id);

                var entities = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => x.Id == entity.IndustryCustomerAccountId);

                if (dto.Money != entity.Money)
                {
                    entities.Money += dto.Money - entity.Money;
                    entities.UpdateTime = DateTime.Now;
                    entities.Updater = updater;
                }
                entity.MotorCade = dto.MotorCade;
                entity.Month = dto.Month;
                entity.ServiceBeginTime = Convert.ToDateTime(dto.ServiceBeginTime);
                entity.ServiceEndTime = Convert.ToDateTime(dto.ServiceEndTime);
                entity.ServiceFee = dto.ServiceFee;
                entity.InstallFee = dto.InstallFee;
                entity.Money = dto.Money;
                entity.Remarks = dto.Remarks;
                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }
        
         /// <summary>
         /// 行业客户确认入账
         /// </summary>
         /// <param name="dto">模型</param>
         /// <returns></returns>
        public async Task<bool> EntryAsync(IndustryCustomerCarPayDto dto)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsEntry && x.Id == dto.IndustryCustomerAccountId);
                var industryCustomerAccountDetails = await _context.IndustryCustomerAccountDetails.Where(item => !item.IsDeleted && !item.IsEntry && dto.IndustryCustomerAccountId == item.IndustryCustomerAccountId).ToListAsync();
                if (industryCustomerAccountDetails.Count() > 0)
                {
                    var bifEntities = await _context.BasicInformation.Where(item => !item.IsDeleted && item.CostomerUnit == dto.CustomerUnit).ToListAsync();
                    if (dto.FeeType == "安装费")
                    {
                        var entityId = await InstallAddAsync(dto);
                        if (!string.IsNullOrEmpty(entityId))
                        {
                            foreach (var item in industryCustomerAccountDetails)
                            {
                                var installPaymentId = Guid.NewGuid().ToString("N");
                                var basicInformationEntities = bifEntities.FirstOrDefault(a => a.Id == item.BasicInformationId);

                                _context.InstallPayment.Add(new InstallPaymentEntity
                                {
                                    Id = installPaymentId,
                                    CreateDateTime = DateTime.Now,
                                    Creator = dto.Creator,
                                    IsDeleted = false,
                                    InstallAccountId = item.Id,
                                    BasicInformationId = item.BasicInformationId,
                                    //InstallId = item.InstallId,
                                    BatchId = entityId,
                                    //去掉客户名称中的空格、回车、tab以及空行
                                    CostomerUnit = dto.CustomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                                    MotorCade = item.MotorCade,
                                    CarNum = item.CarNum,
                                    CarNum_query = item.CarNum == null ? "" : Regex.Replace(item.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                                    SelfMadeNumber = basicInformationEntities.SelfMadeNumber,
                                    TerminalID = item.TerminalID,
                                    EquipmentName = basicInformationEntities.EquipmentName,
                                    DepartmentId = basicInformationEntities.DepartmentId,
                                    DepartmentName = basicInformationEntities.DepartmentName,
                                    BusinessId = basicInformationEntities.BusinessId,
                                    Business = basicInformationEntities.Business,
                                    EntryBusinessId = dto.EntryBusinessId,
                                    EntryBusiness = dto.EntryBusiness,
                                    FirstSignerId = basicInformationEntities.FirstSignerId,
                                    FirstSigner = basicInformationEntities.FirstSigner,
                                    FirstSigningTime = basicInformationEntities.FirstSigningTime,
                                    InstallDate = basicInformationEntities.InstallDate,
                                    InstallFee = item.InstallFee,
                                    NextTimePayDate = item.ServiceBeginTime,
                                    EntryAmount = item.Money,
                                    EntryDate = dto.EntryTime,
                                    EntryType = dto.EntryType,
                                    CostType = "安装费",
                                    CheckStatus = "未审核",
                                    MarketFee = 0,
                                    Remarks = item.Remarks,
                                    //Remarks = dto.Remarks + " 【" + dto.CarNums + "】",
                                });
                                item.IsEntry = true;
                                item.Updater = dto.Creator;
                                item.UpdateTime = DateTime.Now;
                            }
                        }
                    }
                    else if(dto.FeeType == "服务费")
                    {
                        var entityId = await ServiceAddAsync(dto);

                        if (!string.IsNullOrEmpty(entityId))
                        {
                            foreach (var item in industryCustomerAccountDetails)
                            {
                                var serviceFeeRecordsId = Guid.NewGuid().ToString("N");
                                var basicInformationEntities = bifEntities.FirstOrDefault(a => a.Id == item.BasicInformationId);

                                _context.ServiceFeeRecords.Add(new ServiceFeeRecordsEntity
                                {
                                    Id = serviceFeeRecordsId,
                                    CreateDateTime = DateTime.Now,
                                    Creator = dto.Creator,
                                    IsDeleted = false,
                                    BasicInformationId = item.BasicInformationId,
                                    InstallId = item.Id,
                                    BatchId = entityId,
                                    //去掉客户名称中的空格、回车、tab以及空行
                                    CostomerUnit = dto.CustomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                                    MotorCade = item.MotorCade,
                                    CarNum = item.CarNum,
                                    CarNum_query = item.CarNum == null ? "" : Regex.Replace(item.CarNum.Replace(" ", "").Replace("（", "(").Replace("）", ")"), @"\(.*\)", ""),
                                    SelfMadeNumber = basicInformationEntities.SelfMadeNumber,
                                    TerminalID = item.TerminalID,
                                    EquipmentName = basicInformationEntities.EquipmentName,
                                    DepartmentId = basicInformationEntities.DepartmentId,
                                    DepartmentName = basicInformationEntities.DepartmentName,
                                    BusinessId = basicInformationEntities.BusinessId,
                                    Business = basicInformationEntities.Business,
                                    FirstSignerId = basicInformationEntities.FirstSignerId,
                                    FirstSigner = basicInformationEntities.FirstSigner,
                                    FirstSigningTime = basicInformationEntities.FirstSigningTime,
                                    InstallDate = basicInformationEntities.InstallDate,
                                    ReceivableAmount = dto.Money,
                                    EntryAmount = item.ServiceFee,
                                    EntryDate = dto.EntryTime,
                                    EntryType = dto.EntryType,
                                    ThisTimePayDate = item.ServiceBeginTime,
                                    NextTimePayDate = item.ServiceEndTime,
                                    CostType = "服务费",
                                    PreferentialAmount = 0,
                                    PreferentialMonths = 0,
                                    IsAbnormal = false,
                                    Remarks = item.Remarks,
                                    MarketFee = 0,
                                    EntryBusinessId = dto.EntryBusinessId,
                                    EntryBusiness = dto.EntryBusinessExt,
                                });
                                item.IsEntry = true;
                                item.Updater = dto.Creator;
                                item.UpdateTime = DateTime.Now;
                            }
                        }
                    }
                    industryCustomerAccount.IsEntry = true;
                    industryCustomerAccount.CarCount = 0;
                    industryCustomerAccount.Money = 0;
                    industryCustomerAccount.Updater = dto.Creator;
                    industryCustomerAccount.UpdateTime = DateTime.Now;
                    boolFlag = await _context.SaveChangesAsync() > 0;
                }

                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 新装入账添加
        /// </summary>
        /// <param name="industryCustomerCarPay"></param>
        /// <returns></returns>
        public async Task<string> InstallAddAsync(IndustryCustomerCarPayDto industryCustomerCarPay)
        {
            var entity = _mapper.Map<IndustryCustomerCarPayDto, InstallBatchPaymentEntity>(industryCustomerCarPay);

            var entities = await _context.InstallBatchPayment.FirstOrDefaultAsync(x => x.Id ==entity.Id);
            if (entities == null)
            {
                _context.InstallBatchPayment.Add(entity);
            }
            else
            {
                entities.Updater = entity.Creator;
                entities.UpdateTime = DateTime.Now;
                entities.EntryBusiness = entity.EntryBusiness;
                entities.EntryBusinessId = entity.EntryBusinessId;
                entities.EntryType = entities.EntryType;
            }

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 服务费入账添加
        /// </summary>
        /// <param name="industryCustomerCarPay"></param>
        /// <returns></returns>
        public async Task<string> ServiceAddAsync(IndustryCustomerCarPayDto industryCustomerCarPay)
        {
            var entity = _mapper.Map<IndustryCustomerCarPayDto, ServiceFeeBatchPaymentEntity>(industryCustomerCarPay);

            var entities = await _context.ServiceFeeBatchPayment.FirstOrDefaultAsync(x => x.Id == entity.Id);
            if (entities == null)
            {
                _context.ServiceFeeBatchPayment.Add(entity);
            }
            else
            {
                entities.Updater = entity.Creator;
                entities.UpdateTime = DateTime.Now;
                entities.EntryBusiness = entity.EntryBusiness;
                entities.EntryBusinessId = entity.EntryBusinessId;
                entities.EntryType = entities.EntryType;
            }

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 编辑车辆付款申请保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> SaveIndustryCustomerAccount(IndustryCustomerAccountEditDto dto)
        {
            var industryCustomerCarPayDto = new IndustryCustomerCarPayDto();

            using (var transaction = _context.Database.BeginTransaction())
            {
                var entity = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => x.Id == dto.IndustryCustomerAccountId);

                industryCustomerCarPayDto.CustomerUnit = entity.CustomerUnit;
                industryCustomerCarPayDto.IndustryCustomerAccountId = dto.IndustryCustomerAccountId;

                entity.FeeType = dto.FeeType;
                entity.Money = dto.Money;
                entity.BusinessContacts = dto.BusinessContacts;
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;

                await _context.SaveChangesAsync();
                transaction.Commit();
            }
            return industryCustomerCarPayDto;
        }

        /// <summary>
        /// 编辑车辆付款申请过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IQueryable<IndustryCustomerAccountDetailsEntity> QueryCarPay(IndustryCustomerAccountEditFilters filters)
        {
            var arrs = _context.IndustryCustomerAccountDetails.Where(x => !x.IsDeleted && !x.IsEntry && x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId);

            if (filters.CarNum.IsNotBlank())
            {
                arrs = arrs.Where(a => a.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                arrs = arrs.Where(a => a.TerminalID == filters.TerminalID);
            }
            if (filters.StartNextTimePayDate != null)
            {
                arrs = arrs.Where(a => a.ServiceBeginTime > filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                arrs = arrs.Where(a => a.ServiceBeginTime < DateTime.Parse(filters.EndNextTimePayDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            if (null != filters.CarNumArray)
            {
                arrs = arrs.Where(x => filters.CarNumArray.Contains(x.CarNum) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }
            if (null != filters.TerminalIDArray)
            {
                arrs = arrs.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }

            return arrs.ToList().AsQueryable();
        }

        /// <summary>
        /// 导出付款申请excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ExportPayExcel(IndustryCustomerAccountFilters filters)
        {
            var num = 1;
            decimal? total = 0;

            var entity = _context.IndustryCustomerAccountDetails.Where(x => !x.IsDeleted && !x.IsEntry && x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId);
            var industryCustomerAccount = await _context.IndustryCustomerAccount.FirstOrDefaultAsync(x => !x.IsDeleted && !x.IsEntry && x.Id == filters.IndustryCustomerAccountId);

            DataTable dt = new DataTable();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车队", typeof(string));
            dt.Columns.Add("车牌", typeof(string));
            dt.Columns.Add("终端ID", typeof(string));
            dt.Columns.Add("服务起始时间", typeof(string));
            dt.Columns.Add("服务截至时间", typeof(string));
            dt.Columns.Add("月份", typeof(string));
            dt.Columns.Add("服务费/年", typeof(string));
            dt.Columns.Add("设备费/套", typeof(string));
            dt.Columns.Add("金额", typeof(string));
            dt.Columns.Add("备注", typeof(string));

            foreach (IndustryCustomerAccountDetailsEntity ve in entity)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["序号"] = num;
                dataRow["车队"] = ve.MotorCade;
                dataRow["车牌"] = ve.CarNum;
                dataRow["终端ID"] = ve.TerminalID;
                dataRow["服务起始时间"] = Convert.ToDateTime(ve.ServiceBeginTime).ToString("yyyy-MM-dd");
                dataRow["服务截至时间"] = Convert.ToDateTime(ve.ServiceEndTime).ToString("yyyy-MM-dd");
                dataRow["月份"] = "12";
                dataRow["服务费/年"] = ve.ServiceFee;
                dataRow["设备费/套"] = ve.InstallFee;
                dataRow["金额"] = ve.ServiceFee + ve.InstallFee;
                dataRow["备注"] = ve.Remarks;
                //dataRow["开始安装时间"] = Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd hh:mm:ss");
                num++;
                total += ve.Money;
                dt.Rows.Add(dataRow);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "车辆付款申请.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = industryCustomerAccount.CustomerUnit;//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            var chineseMoney = MoneyChinese((decimal)total);
            int count = eh.DataTableToExcelCar(dt, sheetname, true, "A4:L4", total, chineseMoney, industryCustomerAccount.BusinessContacts, industryCustomerAccount.FeeType);

            if (count == 0 || count == -1)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        /// <summary>
        /// 数字金额转中文大写
        /// </summary>
        /// <param name="money">金额</param>
        /// <returns></returns>
        public string MoneyChinese(decimal money)
        {
            money = Math.Round(money, 2);//四舍五入到两位小数，即分
            string[] n = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖" };
            //数字转大写
            string[] d = { "", "分", "角", "元", "拾", "佰", "仟", "万", "拾", "佰", "仟", "亿" };
            //不同位置的数字要加单位
            List<string> needReplace = new List<string> { "零拾", "零佰", "零仟", "零万", "零亿", "亿万", "零元", "零零", "零角", "零分" };
            List<string> afterReplace = new List<string> { "零", "零", "零", "万", "亿", "亿", "元", "零", "", "" };//特殊情况用replace剔除
            string e = money % 1 == 0 ? "整" : "";//金额是整数要加一个“整”结尾
            string re = "";
            Int64 a = (Int64)(money * 100);
            int k = 1;
            while (a != 0)
            {//初步转换为大写+单位
                re = n[a % 10] + d[k] + re;
                a = a / 10;
                k = k < 11 ? k + 1 : 4;
            }
            string need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            while (need != null)
            {
                int i = needReplace.IndexOf(need);
                re = re.Replace(needReplace[i], afterReplace[i]);
                need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            }//循环排除特殊情况
            re = re == "" ? "" : re + e;
            return re;
        }

        /// <summary>
        /// 条件过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<IndustryCustomerAccountEntity> QueryCustomerArchives(IndustryCustomerAccountFilters filters)
        {
            var query = _context.IndustryCustomerAccount.Where(x => !x.IsDeleted && !x.IsEntry && x.CarCount > 0);

            if (filters.CustomerUnitId.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnitId.Contains(filters.CustomerUnitId));
            }
            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            
            return query;
        }
    }
}
