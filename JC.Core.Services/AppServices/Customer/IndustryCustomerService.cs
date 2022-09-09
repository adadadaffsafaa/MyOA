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
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class IndustryCustomerService : IIndustryCustomerService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public IndustryCustomerService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        static IndustryCustomerEditDto[] arres = new IndustryCustomerEditDto[1];
        static decimal? allMoney;
        static string customerUnits = "";
        static string feeType = "";
        static string businessContactes = "";
        static List<BasicInformationEntity> basicInformationEntities = null;

        /// <summary>
        /// 读取基础资料数据
        /// </summary>
        public void BasicInformationLoad()
        {
            var basicInformation = _context.BasicInformation.Where(a => !a.IsDeleted && a.CarType == "行业车").OrderBy(b => b.NextTimePayDate);
            basicInformationEntities = basicInformation.ToList();
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerDto>> SearchAsync(IndustryCustomerFilters filters)
        {
            List<BasicInformationEntity> query = QueryCustomerArchives(filters);

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted).OrderBy(a => a.NextTimePayDate);

            var customerArchies = _context.CustomerArchives.Where(x => !x.IsDeleted).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queries = from a in query
                          join r in customerArchies on a.CostomerUnit equals r.CustomerUnit
                          select new
                          {
                              r.Id,
                              r.CustomerUnit,
                              r.CustomerType,
                              r.MemberShipGroup,
                              r.FirstSigner,
                              r.FirstSigningTime,
                              r.BelongingBusiness,
                              a.NextTimePayDate,
                          };

            var querySelect = queries.Select(x => new IndustryCustomerDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerType = x.CustomerType,
                CarCount = basicInformationEntities.Where(item => item.CostomerUnit == x.CustomerUnit).Count(),
                FirstExpireTime = x.NextTimePayDate,
                MemberShipGroup = x.MemberShipGroup,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            }).Skip(skip).Take(filters.rows);

            var queryList = querySelect.ToList();

            foreach (var industryCustomer in queryList)
            {
                if (industryCustomer.CarCount == 0)
                {
                    industryCustomer.State = "";
                }
                else
                {
                    industryCustomer.State = (industryCustomer.FirstExpireTime < DateTime.Now || industryCustomer.FirstExpireTime == null) ? "已到期" : industryCustomer.FirstExpireTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
                }
            }

            return new PagedResult<IndustryCustomerDto>
            {
                rows = queryList,
                records = queries.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 车辆付款申请编辑列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public PagedResult<IndustryCustomerEditDto> SearchCarPay(IndustryCustomerEditFilters filters)
        {
            IQueryable<IndustryCustomerEditDto> arr = QueryCarPay(filters);

            var industryCustomer = arr.Select(x => new IndustryCustomerEditDto
            {
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ServiceBeginTimeEx = x.ServiceBeginTimeEx,
                ServiceEndTimeEx = x.ServiceEndTimeEx,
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
        /// 生成付款申请-入账
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> AddIndustryCustomerAccount(IndustryCustomerEditFilters filters)
        {
            decimal? serviceFee = 0;
            decimal? installFee = 0;
            decimal? serviceFeeRemainder = 0;
            decimal? installFeeRemainder = 0;
            decimal? fee = 0;
            List<IndustryCustomerAccountDetailsEntity> industryCustomerAccountDetailsEntities = new();

            if (arres.Any(x => x == null) || !arres.Any(x => x.Money != 0) || !arres.Any(x => x.Money != null))
            {
                if (filters.FeeType == "服务费")
                {
                    serviceFee = filters.Money / filters.CarCount;
                    serviceFee = Math.Floor((decimal)serviceFee);
                    serviceFeeRemainder = serviceFee + (filters.Money % filters.CarCount);
                }
                else
                {
                    installFee = filters.Money / filters.CarCount;
                    installFee = Math.Floor((decimal)installFee);
                    installFeeRemainder = installFee + (filters.Money % filters.CarCount);
                }

                int i = 0;

                for (i = 0; i < arres.Length; i++)
                {

                    arres[i].ServiceFee = serviceFee;
                    arres[i].InstallFee = installFee;
                    arres[i].Money = serviceFee + installFee;
                    arres[i].Remarks = "";
                }
                arres[arres.Length - 1].ServiceFee = serviceFeeRemainder;
                arres[arres.Length - 1].InstallFee = installFeeRemainder;
                arres[arres.Length - 1].Money = serviceFeeRemainder + installFeeRemainder;
            }
            else if (filters.FeeType != feeType && feeType.IsNotBlank())
            {
                foreach (var vi in arres)
                {
                    fee = vi.ServiceFee;
                    vi.ServiceFee = vi.InstallFee;
                    vi.InstallFee = fee;
                }
            }
            var entity = new IndustryCustomerCarPayDto
            {
                CustomerUnit = customerUnits
            };

            businessContactes = filters.BusinessContacts;
            feeType = filters.FeeType;
            var query = _context.CustomerArchives.FirstOrDefault(x => !x.IsDeleted && x.CustomerUnit == customerUnits);
            var entities = new IndustryCustomerAccountEntity
            {
                CustomerUnit = customerUnits,
                CustomerUnitId = query.Id,
                MemberShipGroup = query.MemberShipGroup,
                CustomerType = query.CustomerType,
                FirstSignerId = query.FirstSignerId,
                FirstSigner = query.FirstSigner,
                CarCount = arres.Length,
                Money = filters.Money,
                BelongingBusinessId = query.BelongingBusinessId,
                BelongingBusiness = query.BelongingBusiness,
                FirstSigningTime = query.FirstSigningTime,
                FeeType = filters.FeeType,
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = filters.Creator,
                BusinessContacts = filters.BusinessContacts,
                IsEntry = false,
            };

            foreach (var i in arres)
            {
                var industryCustomerAccount = new IndustryCustomerAccountDetailsEntity
                {
                    CarNum = i.CarNum,
                    TerminalID = i.TerminalID,
                    MotorCade = i.MotorCade,
                    ServiceBeginTime = i.ServiceBeginTime,
                    ServiceEndTime = i.ServiceEndTime,
                    Month = i.Month,
                    ServiceFee = i.ServiceFee,
                    InstallFee = i.InstallFee,
                    Money = i.Money,
                    Remarks = i.Remarks,
                    Id = Guid.NewGuid().ToString("N"),
                    CreateDateTime = DateTime.Now,
                    Creator = filters.Creator,
                    IsDeleted = false,
                    IndustryCustomerAccountId = entities.Id,
                    BasicInformationId = i.Id,
                    IsEntry = false,
                };
                industryCustomerAccountDetailsEntities.Add(industryCustomerAccount);
            }
            _context.IndustryCustomerAccount.Add(entities);
            await _context.IndustryCustomerAccountDetails.AddRangeAsync(industryCustomerAccountDetailsEntities);

            return await _context.SaveChangesAsync() > 0 ? entity : null;
        }

        /// <summary>
        /// 编辑车辆支付明细保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public bool UpdateCarPay(IndustryCustomerEditDto dto)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                var ent = arres.FirstOrDefault(x => x.Id == dto.Id);

                ent.MotorCade = dto.MotorCade;
                ent.Month = dto.Month;
                ent.ServiceBeginTimeEx = Convert.ToDateTime(dto.ServiceBeginTime).ToString("yyyy-MM-dd");
                ent.ServiceEndTimeEx = Convert.ToDateTime(dto.ServiceEndTime).ToString("yyyy-MM-dd");
                ent.ServiceBeginTime = Convert.ToDateTime(dto.ServiceBeginTime);
                ent.ServiceEndTime = Convert.ToDateTime(dto.ServiceEndTime);
                ent.ServiceFee = dto.ServiceFee;
                ent.InstallFee = dto.InstallFee;
                ent.Money = dto.Money;
                ent.Remarks = dto.Remarks;

                transaction.Commit();
            }
            return true;
        }


        /// <summary>
        /// 删除车辆支付编辑明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool DeleteAsync(string id)
        {
            arres = arres.Where(x => x.Id != id).ToArray();

            return true;
        }

        /// <summary>
        /// 根据客户单位分页搜索基础资料
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> FindBasicInformation(IndustryCustomerEditFilters filters, string customerUnit)
        {
            var query = QueryBasicInformation(filters, customerUnit);

            var querySelect = await query.Select(a => new BasicInformationDto
            {
                CarNum = a.CarNum,
                SelfMadeNumber = a.SelfMadeNumber,
                TerminalID = a.TerminalID,
                NextTimePayDate = a.NextTimePayDate,
                LastPayDate = a.LastPayDate,
                UseState = a.UseState,
                Id = a.Id,
            }).PagingAsync(filters.page, filters.rows);

            return new PagedResult<BasicInformationDto>
            {
                rows = querySelect.rows,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 全部车辆付款申请
        /// </summary>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> FindAllCar(string customerUnit)
        {
            decimal? amountReceivable = 0;

            var entity = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == customerUnit);
            var basicInformation = await _context.BasicInformation.Where(item => !item.IsDeleted && item.CostomerUnit == entity.CustomerUnit).ToListAsync();
            var customerArchives = _context.CustomerArchives.FirstOrDefault(a => a.CustomerUnit == entity.CustomerUnit);
            var carCount = basicInformation.Count;
            var carNums = String.Join(" , ", basicInformation.Select(b => b.CarNum).ToArray());
            var fee = feeType == "" ? "服务费" : feeType;
            IndustryCustomerCarPayDto dto = new IndustryCustomerCarPayDto
            {
                SelectCar = carNums,
                CarCount = carCount,
                CustomerUnit = customerArchives.CustomerUnit,
                CustomerType = customerArchives.CustomerType,
                MemberShipGroup = customerArchives.MemberShipGroup,
                Money = 0,
                AmountReceivable = amountReceivable,
                FeeType = fee,
            };
            customerUnits = customerUnit;
            int i = 0;
            arres = new IndustryCustomerEditDto[basicInformation.Count()];
            foreach (var ve in basicInformation)
            {
                dto.Ids += ve.Id + ",";
                arres[i] = new IndustryCustomerEditDto
                {
                    MotorCade = ve.MotorCade,
                    CarNum = ve.CarNum,
                    TerminalID = ve.TerminalID,
                    ServiceBeginTime = Convert.ToDateTime(ve.NextTimePayDate),
                    ServiceEndTime = Convert.ToDateTime(ve.NextTimePayDate).AddYears(1),
                    ServiceBeginTimeEx = Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd"),
                    ServiceEndTimeEx = Convert.ToDateTime(ve.NextTimePayDate).AddYears(1).ToString("yyyy-MM-dd"),
                    Month = 12,
                    Remarks = "",
                    Id = ve.Id,
                    Ids = dto.Ids,
                };
                i++;
            }
            dto.Ids = dto.Ids[0..^1];
            return dto;

        }

        /// <summary>
        /// 所选车辆付款申请
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="businessContacts"></param>
        /// <returns></returns>
        public bool BatchCar(List<string> ids, string businessContacts)
        {
            int i = 0;
            allMoney = 0;
            businessContactes = "";
            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id));
            customerUnits = basicInformation.FirstOrDefault(x => !x.IsDeleted).CostomerUnit;
            businessContactes = businessContacts;

            arres = new IndustryCustomerEditDto[basicInformation.Count()];
            foreach (var ve in basicInformation)
            {
                arres[i] = new IndustryCustomerEditDto
                {
                    MotorCade = ve.MotorCade,
                    CarNum = ve.CarNum,
                    TerminalID = ve.TerminalID,
                    ServiceBeginTime = Convert.ToDateTime(ve.NextTimePayDate),
                    ServiceEndTime = Convert.ToDateTime(ve.NextTimePayDate).AddYears(1),
                    ServiceBeginTimeEx = Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd"),
                    ServiceEndTimeEx = Convert.ToDateTime(ve.NextTimePayDate).AddYears(1).ToString("yyyy-MM-dd"),
                    Month = 12,
                    Remarks = "",
                    Id = ve.Id,
                    Ids = ids.ToString(),
                };
                i++;
            }
            return true;
        }

        /// <summary>
        /// 所选车辆付款申请
        /// </summary>
        /// <param name="whether">是否生成过金额</param>
        /// <returns></returns>
        public async Task<IndustryCustomerCarPayDto> BatchCarPay(string whether)
        {
            var ids = "";
            decimal? amountReceivable = 0;
            if (whether == "yes")
            {
                foreach (var query in arres)
                {
                    ids += query.Id + ",";
                    amountReceivable += query.Money;
                };
            }
            else
            {
                foreach (var query in arres)
                {
                    ids += query.Id + ",";
                };
            }
            ids = ids.Substring(0, ids.Length - 1);
            var entity = await _context.BasicInformation.Where(item => !item.IsDeleted && item.CostomerUnit == customerUnits && ids.Contains(item.Id)).ToListAsync();
            var costomerUnit = entity.FirstOrDefault(x => !x.IsDeleted).CostomerUnit;
            var customerArchives = _context.CustomerArchives.FirstOrDefault(a => a.CustomerUnit == costomerUnit);
            var carCount = entity.Count;
            var carNums = String.Join(" , ", entity.Select(b => b.CarNum).ToArray());
            var fee = feeType == "" ? "服务费" : feeType;
            IndustryCustomerCarPayDto dto = new IndustryCustomerCarPayDto
            {
                Ids = ids,
                SelectCar = carNums,
                CarCount = carCount,
                CustomerUnit = customerArchives.CustomerUnit,
                CustomerType = customerArchives.CustomerType,
                MemberShipGroup = customerArchives.MemberShipGroup,
                Money = allMoney,
                AmountReceivable = amountReceivable,
                FeeType = fee,
                BusinessContacts = businessContactes,
            };
            return dto;
        }

        /// <summary>
        /// 根据主键搜索
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(x => _context.CustomerArchives.FirstOrDefault(a => a.Id == id).CustomerUnit == x.CostomerUnit);
            var dto = _mapper.Map<BasicInformationEntity, BasicInformationDto>(entity);
            dto.CarCount = _context.BasicInformation.Where(item => item.CostomerUnit == dto.CostomerUnit).Count().ToString();
            return dto;
        }

        /// <summary>
        /// 编辑车辆支付明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IndustryCustomerEditDto FindEditCarPay(string id)
        {
            var query = arres.FirstOrDefault(x => x.Id == id);
            return query;

        }

        /// <summary>
        /// 生成车辆支付明细
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IndustryCustomerCarPayDto FindCarPay(IndustryCustomerEditFilters filters)
        {
            var entity = new IndustryCustomerCarPayDto();

            decimal? serviceFee = 0;
            decimal? installFee = 0;
            decimal? serviceFeeRemainder = 0;
            decimal? installFeeRemainder = 0;
            decimal? fee = 0;

            if (arres.Any(x => x == null) || !arres.Any(x => x.Money != 0) || !arres.Any(x => x.Money != null))
            {
                if (filters.FeeType == "服务费")
                {
                    serviceFee = filters.Money / filters.CarCount;
                    serviceFee = Math.Floor((decimal)serviceFee);
                    serviceFeeRemainder = serviceFee + (filters.Money % filters.CarCount);
                }
                else
                {
                    installFee = filters.Money / filters.CarCount;
                    installFee = Math.Floor((decimal)installFee);
                    installFeeRemainder = installFee + (filters.Money % filters.CarCount);
                }

                int i = 0;

                for (i = 0; i < arres.Length; i++)
                {

                    arres[i].ServiceFee = serviceFee;
                    arres[i].InstallFee = installFee;
                    arres[i].Money = serviceFee + installFee;
                    arres[i].Remarks = "";
                }
                arres[arres.Length - 1].ServiceFee = serviceFeeRemainder;
                arres[arres.Length - 1].InstallFee = installFeeRemainder;
                arres[arres.Length - 1].Money = serviceFeeRemainder + installFeeRemainder;
            }
            else if (filters.FeeType != feeType && feeType.IsNotBlank())
            {
                foreach (var vi in arres)
                {
                    fee = vi.ServiceFee;
                    vi.ServiceFee = vi.InstallFee;
                    vi.InstallFee = fee;
                }
            }
            allMoney = filters.Money;
            businessContactes = filters.BusinessContacts;
            feeType = filters.FeeType;
            return entity;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public bool BatchUpdate(IndustryCustomerEditDto dto)
        {
            var BatchId = Guid.NewGuid().ToString("N");
            var entity = arres.Where(u => dto.Ids.Contains(u.Id));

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
                    item.Money = dto.Money;
                }

                if (null != dto.Remarks)
                {
                    item.Remarks = dto.Remarks;
                }

                if (null != dto.ServiceBeginTime)
                {
                    item.ServiceBeginTimeEx = Convert.ToDateTime(dto.ServiceBeginTime).ToString("yyyy-MM-dd");
                    item.ServiceBeginTime = Convert.ToDateTime(dto.ServiceBeginTime);
                }

                if (null != dto.ServiceEndTime)
                {
                    item.ServiceEndTimeEx = Convert.ToDateTime(dto.ServiceEndTime).ToString("yyyy-MM-dd");
                    item.ServiceEndTime = Convert.ToDateTime(dto.ServiceEndTime);
                }
            }
            return true;
        }

        /// <summary>
        /// 预览
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IndustryCustomerCarPayDto FindPreview(IndustryCustomerEditFilters filters)
        {
            decimal? serviceFee = 0;
            decimal? installFee = 0;
            decimal? serviceFeeRemainder = 0;
            decimal? installFeeRemainder = 0;
            decimal? fee = 0;
            decimal previewAllMoney = 0;

            if (arres.Any(x => x == null) || !arres.Any(x => x.Money != 0) || !arres.Any(x => x.Money != null))
            {
                if (filters.FeeType == "服务费")
                {
                    serviceFee = filters.Money / filters.CarCount;
                    serviceFee = Math.Floor((decimal)serviceFee);
                    serviceFeeRemainder = serviceFee + (filters.Money % filters.CarCount);
                }
                else
                {
                    installFee = filters.Money / filters.CarCount;
                    installFee = Math.Floor((decimal)installFee);
                    installFeeRemainder = installFee + (filters.Money % filters.CarCount);
                }

                allMoney = filters.Money;
                int i = 0;

                for (i = 0; i < arres.Length; i++)
                {

                    arres[i].ServiceFee = serviceFee;
                    arres[i].InstallFee = installFee;
                    arres[i].Money = serviceFee + installFee;
                    arres[i].Remarks = "";
                }
                arres[arres.Length - 1].ServiceFee = serviceFeeRemainder;
                arres[arres.Length - 1].InstallFee = installFeeRemainder;
                arres[arres.Length - 1].Money = serviceFeeRemainder + installFeeRemainder;
            }
            else if (filters.FeeType != feeType && feeType.IsNotBlank())
            {
                foreach (var vi in arres)
                {
                    fee = vi.ServiceFee;
                    vi.ServiceFee = vi.InstallFee;
                    vi.InstallFee = fee;
                }
            }
            foreach (var ve in arres)
            {
                previewAllMoney += (decimal)ve.Money;
            }

            var allMoneyChinese = MoneyChinese(previewAllMoney);

            var entity = new IndustryCustomerCarPayDto
            {
                CustomerUnit = customerUnits,
                NowTime = DateTime.Now.ToString("yyyy-MM-dd"),
                NowTimeYear = DateTime.Now.ToString("yyyy"),
                AllMoney = Math.Round(previewAllMoney, 2),
                FeeType = filters.FeeType,
                BusinessContacts = filters.BusinessContacts,
                AllMoneyChinese = allMoneyChinese,
            };
            feeType = filters.FeeType;

            return entity;
        }

        /// <summary>
        /// 车辆明细条件过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="customerUnit"></param>
        /// <returns></returns>
        public IQueryable<BasicInformationEntity> QueryBasicInformation(IndustryCustomerEditFilters filters, string customerUnit)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(a => a.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(a => a.TerminalID == filters.TerminalID);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate > filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate < DateTime.Parse(filters.EndNextTimePayDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            if (null != filters.CarNumArray)
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }
            if (null != filters.TerminalIDArray)
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            return query;
        }

        /// <summary>
        /// 车辆付款申请
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IQueryable<BasicInformationEntity> QueryEditCar(IndustryCustomerEditFilters filters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == filters.CustomerUnit);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(a => a.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(a => a.TerminalID == filters.TerminalID);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate > filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(a => a.NextTimePayDate < DateTime.Parse(filters.EndNextTimePayDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
            }
            if (null != filters.CarNumArray)
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
            }
            if (null != filters.TerminalIDArray)
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            return query;
        }

        /// <summary>
        /// 车辆付款申请过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public IQueryable<IndustryCustomerEditDto> QueryCarPay(IndustryCustomerEditFilters filters)
        {
            var arrs = arres.Where(x => x.CarNum != null);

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
                arrs = arrs.Where(a => Convert.ToDateTime(a.ServiceBeginTimeEx) > filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                arrs = arrs.Where(a => Convert.ToDateTime(a.ServiceBeginTimeEx) < DateTime.Parse(filters.EndNextTimePayDate.ToString()).AddHours(23).AddMinutes(59).AddSeconds(59));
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
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public bool ExportExcel(IndustryCustomerEditFilters filters)
        {
            var query = QueryBasicInformation(filters, filters.CustomerUnit);

            var num = 1;

            DataTable dt = new DataTable();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("自编号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("下次缴费时间", typeof(string));
            dt.Columns.Add("最后缴费时间", typeof(string));
            dt.Columns.Add("使用状态", typeof(string));

            foreach (BasicInformationEntity ve in query)
            {
                DataRow dataRow = dt.NewRow();
                dataRow["序号"] = num;
                dataRow["车牌号"] = ve.CarNum;
                dataRow["自编号"] = ve.SelfMadeNumber;
                dataRow["车载号"] = ve.TerminalID;
                dataRow["下次缴费时间"] = ve.NextTimePayDate;
                dataRow["最后缴费时间"] = ve.LastPayDate;
                dataRow["使用状态"] = ve.UseState;
                //dataRow["开始安装时间"] = Convert.ToDateTime(ve.FirstSigningTime).ToString("yyyy-MM-dd hh:mm:ss");
                num++;
                dt.Rows.Add(dataRow);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "车辆明细.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = "车辆明细";//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            int count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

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
        /// 导出付款申请excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public bool ExportPayExcel()
        {
            var num = 1;
            decimal? total = 0;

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

            foreach (IndustryCustomerEditDto ve in arres)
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
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "车辆明细.xls";
            //引用样式
            ExcelHelper eh = new ExcelHelper(path);
            var sheetname = customerUnits;//title
            //var columnnum = "A2: AI2"; | ｜ | | | |
            var chineseMoney = MoneyChinese((decimal)total);
            int count = eh.DataTableToExcelCar(dt, sheetname, true, "A4:L4", total, chineseMoney, businessContactes, feeType);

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
        /// <param name="money">数字金额</param>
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
        private List<BasicInformationEntity> QueryCustomerArchives(IndustryCustomerFilters filters)
        {
            var query = basicInformationEntities.GroupBy(x => x.CostomerUnit).Select(g =>g.First());

            foreach(var item in query)
            {
                if(item.NextTimePayDate == null)
                {
                    item.NextTimePayDate = basicInformationEntities.FirstOrDefault(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null)?.NextTimePayDate;
                }
            }

            if (filters.CustomerUnitId.IsNotBlank())
            {
                var CustomerUnit = _context.CustomerArchives.FirstOrDefault(x => !x.IsDeleted && x.Id == filters.CustomerUnitId).CustomerUnit;
                query = query.Where(x => x.CostomerUnit == CustomerUnit);
            }
            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }

            if (filters.StartFirstExpireTime != null)
            {
                query = query.Where(x => x.NextTimePayDate > filters.StartFirstExpireTime);
            }

            if (filters.EndFirstExpireTime != null)
            {
                query = query.Where(x => x.NextTimePayDate < filters.EndFirstExpireTime);
            }

            if (filters.State != null)
            {
                if (filters.State == "已到期")
                {
                    query = query.Where(x => x.NextTimePayDate < DateTime.Now || x.NextTimePayDate == null);
                }
                else if (filters.State == "近三个月到期")
                {
                    query = query.Where(x => x.NextTimePayDate > DateTime.Now && x.NextTimePayDate < DateTime.Now.AddMonths(3));
                }
                else if (filters.State == "未到期")
                {
                    query = query.Where(x => x.NextTimePayDate > DateTime.Now.AddMonths(3));
                }
            }
            var queryList = query.ToList();

            return queryList;
        }
    }
}
