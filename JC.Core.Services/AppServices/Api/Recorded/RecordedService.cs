using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.Rrcorded
{
    public class RecordedService : IRecordedService
    {
        private readonly MySQLContext _context;

        public RecordedService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetCustomerUnitListAsync()
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryBasicInformationList =( await _context.BasicInformation.Where(x => !x.IsDeleted  && x.CarType == "个人车辆").ToListAsync()).GroupBy(x => x.CostomerUnit).Select(x => x.First());
            foreach (var item in queryBasicInformationList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.CustomerUnit = item.CostomerUnit;
                addRecordedDtoList.Add(addRecordedDto);
            }

            return addRecordedDtoList;
        }

        /// <summary>
        /// 获取客户车牌号跟车载号列表
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetCustomerUnitCarNumAndTerminalIDListAsync(string customerUnit)
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryBasicInformationList = (await _context.BasicInformation.Where(x => !x.IsDeleted && customerUnit == x.CostomerUnit && x.CarType == "个人车辆").ToListAsync()).GroupBy(x => x.CarNum).Select(x => x.First());
            
            foreach (var item in queryBasicInformationList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.CarNum = item.CarNum;
                addRecordedDto.TerminalID = item.TerminalID;
                addRecordedDtoList.Add(addRecordedDto);
            }

            return addRecordedDtoList;
        }

        /// <summary>
        /// 获取入账业务员列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetEntryBusinessListAsync(string[] belongingBusinessIdArray)
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var queryUsersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();
                foreach(var item in queryUsersList)
                {
                    AddRecordedDto addRecordedDto = new();
                    addRecordedDto.EntryBusiness = item.RealName;
                    addRecordedDto.EntryBusinessId = item.Id;
                    addRecordedDtoList.Add(addRecordedDto);
                }

            }
            return addRecordedDtoList;
        }

        /// <summary>
        /// 新增入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddEntry(ApiFilters apiFilters)
        {
            var queryIndustryCustomerMessageList =await _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId == apiFilters.Id).ToListAsync();
            
            //防止在页面点击多次添加
            if (queryIndustryCustomerMessageList.Count == 0 ) {
                var entryDate = DateTime.Parse(apiFilters.EntryDate);
                var carNumArray = apiFilters.CarNumArrayStr.Split(",");
                var terminalIDArray = apiFilters.TerminalIDArrayStr.Split(",");
                var industryCustomerAccountId = apiFilters.Id;
                var entryMoney = Convert.ToDecimal(apiFilters.EntryMoney);
                var carSum = Convert.ToDecimal(apiFilters.CarSum);

                //计算单辆车的服务费或者安装费
                decimal installFee = 0.00M;
                decimal serviceFee = 0.00M;
                decimal remainderMoney = 0.00M;
                if (apiFilters.FeeType == "安装费")
                {
                    installFee = Math.Floor(entryMoney / carSum);
                    remainderMoney = entryMoney - (carSum * installFee);//求出剩余的金额
                }
                else
                {
                    serviceFee = Math.Floor(entryMoney / carSum);
                    remainderMoney = entryMoney - (carSum * serviceFee);//求出剩余的金额
                }


                List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = new();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit == apiFilters.CustomerUnit && x.CarType == "个人车辆").ToListAsync();


                for (var i = 0; i < carNumArray.Length; i++)
                {
                    var queryBasicInformation = queryBasicInformationList.Where(x => x.CarNum == carNumArray[i] && x.TerminalID == terminalIDArray[i]).FirstOrDefault();

                    IndustryCustomerMessageEntity industryCustomerMessageEntity = new();
                    industryCustomerMessageEntity.Init();
                    industryCustomerMessageEntity.CostomerUnit = apiFilters.CustomerUnit;
                    industryCustomerMessageEntity.EntryBusiness = apiFilters.EntryBusiness;
                    industryCustomerMessageEntity.EntryBusinessId = apiFilters.EntryBusinessId;
                    industryCustomerMessageEntity.EntryType = apiFilters.EntryType;
                    industryCustomerMessageEntity.FeeType = apiFilters.FeeType;
                    industryCustomerMessageEntity.EntryMoney = entryMoney;
                    industryCustomerMessageEntity.EntryTime = entryDate;
                    industryCustomerMessageEntity.InstallFee = installFee;
                    industryCustomerMessageEntity.ServiceFee = serviceFee;
                    industryCustomerMessageEntity.Money = installFee > 0 ? installFee : serviceFee;
                    industryCustomerMessageEntity.Month = "12";
                    industryCustomerMessageEntity.TerminalID = terminalIDArray[i];
                    industryCustomerMessageEntity.CarNum = carNumArray[i];
                    industryCustomerMessageEntity.DetailAuditState = "金额未审核";
                    industryCustomerMessageEntity.EntryAuditState = "已入账,未审核";
                    industryCustomerMessageEntity.IndustryCustomerAccountId = industryCustomerAccountId;
                    industryCustomerMessageEntity.DataSource = "钉钉";
                    industryCustomerMessageEntity.IsNotInvoice = apiFilters.IsNotInvoice == "是" ? true : false;
                    industryCustomerMessageEntity.BasicinformationId = queryBasicInformation.Id;
                    industryCustomerMessageEntity.BelongingBusiness = queryBasicInformation.BelongingBusiness;
                    industryCustomerMessageEntity.BelongingBusinessId = queryBasicInformation.BelongingBusinessId;
                    industryCustomerMessageEntity.CostomerType = queryBasicInformation.CostomerType;
                    industryCustomerMessageEntity.FirstSigner = queryBasicInformation.FirstSigner;
                    industryCustomerMessageEntity.FirstSignerId = queryBasicInformation.FirstSignerId;
                    industryCustomerMessageEntity.FirstSigningTime = queryBasicInformation.FirstSigningTime;
                    industryCustomerMessageEntity.MotorCade = queryBasicInformation.MotorCade;
                    industryCustomerMessageEntity.SelfMadeNumber = queryBasicInformation.SelfMadeNumber;
                    industryCustomerMessageEntity.ServiceBeginTime = queryBasicInformation.NextTimePayDate;
                    industryCustomerMessageEntity.ServiceEndTime = queryBasicInformation.NextTimePayDate.Value.AddYears(1);
                    industryCustomerMessageEntity.State = (queryBasicInformation.NextTimePayDate < DateTime.Now || queryBasicInformation.NextTimePayDate == null) ? "已过期" : queryBasicInformation.NextTimePayDate > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
                    industryCustomerMessageEntity.UseState = queryBasicInformation.UseState;

                    //当金额有余数时将余数加到最后一辆车上
                    if (i == carNumArray.Length - 1 && remainderMoney > 0)
                    {
                        industryCustomerMessageEntity.Money += remainderMoney;

                        if (apiFilters.FeeType == "安装费")
                        {
                            industryCustomerMessageEntity.InstallFee += remainderMoney;
                        }
                        else
                        {
                            industryCustomerMessageEntity.ServiceFee += remainderMoney;
                        }
                    }

                    industryCustomerMessageEntityList.Add(industryCustomerMessageEntity);
                }

                _context.IndustryCustomerMessage.AddRange(industryCustomerMessageEntityList);
            }
            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 获取入账明细列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> GetRecordedDetailsListAsync(string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                industryCustomerMessageEntityList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == "钉钉" && belongingBusinessIdArray.Contains(x.EntryBusinessId)).ToListAsync();
                
            }

            var queryCustomerMessageEntityList = industryCustomerMessageEntityList.GroupBy(x => x.IndustryCustomerAccountId).Select(x=>x.First()).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var appCustomerFollowUpDtoSelect = queryCustomerMessageEntityList.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryMoney = x.EntryMoney,
                EntryTimeStr = x.EntryTime.Value.ToString("yyyy-MM-dd"),
                CarCount = industryCustomerMessageEntityList.Where(y => y.IndustryCustomerAccountId == x.IndustryCustomerAccountId).Count(),
                EntryBusiness = x.EntryBusiness,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
            }).Skip(skip).Take(pageSize);

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = queryCustomerMessageEntityList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };

        }
    }
}
