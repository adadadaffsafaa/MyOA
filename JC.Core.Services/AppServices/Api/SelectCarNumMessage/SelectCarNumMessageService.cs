using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.SelectCarNumMessage;
using JC.Core.Models.AppDto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.SelectCarNumMessage
{
    public class SelectCarNumMessageService : ISelectCarNumMessageService
    {
        private readonly MySQLContext _context;

        public SelectCarNumMessageService(MySQLContext context)
        {
            _context = context;
        }

        public async Task<List<AppCarNumMessageDto>> GetCarNumListAsync(string carType, string searchValue, int pageIndex, int pageSize)
        {
            List<AppCarNumMessageDto> customerUnitList = new();

            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted);

            if (searchValue.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(searchValue));
            }
            if (carType.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarType == carType);
            }

            if (pageIndex > 0 && pageSize > 0)
            {
                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                queryBasicInformation = queryBasicInformation.Select(x => x).Skip(skip).Take(pageSize);
            }

            customerUnitList = await (from b in queryBasicInformation
                                      select new AppCarNumMessageDto
                                      {
                                          CarNum = b.CarNum,
                                          Id = b.Id,
                                      }).ToListAsync();

            return customerUnitList;
        }

        public async Task<AppCarNumMessageDto> GetCarNumMessageAsync(string basicinformationId)
        {
            var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == basicinformationId);

            var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.PaymentState != "已回款" && x.NotReceivedAmount > 0 && x.BasicInformationId == basicinformationId);

            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            return new AppCarNumMessageDto
            {
                Id = queryBasicInformation.Id,
                CostomerType = queryBasicInformation.CostomerType,
                CarNum = queryBasicInformation.CarNum,
                CostomerUnit = queryBasicInformation.CostomerUnit,
                TerminalID = queryBasicInformation.TerminalID,
                InstallDateStr = queryBasicInformation.InstallDate?.ToString("yyyy-MM-dd"),
                Business = queryBasicInformation.Business,
                FirstSigner = queryBasicInformation.FirstSigner,
                FirstSigningTimeStr = queryBasicInformation.FirstSigningTime?.ToString("yyyy-MM-dd"),
                BelongingBusiness = queryBasicInformation.BelongingBusiness,
                ServiceFee = queryBasicInformation.ServiceFee.ToString(),
                InstallFee = queryBasicInformation.InstallFee.ToString(),
                PaymentMode = queryBasicInformation.PaymentMode,
                NextTimePayDateStr = queryBasicInformation.NextTimePayDate?.ToString("yyyy-MM-dd"),
                UseState = queryBasicInformation.UseState,
                ContactMode = queryBasicInformation.ContactMode,
                InstallNotReceivedAmount = queryInstallAccount != null ? queryInstallAccount.NotReceivedAmount.ToString() : "0",
                ServiceExpirationAmount = queryBasicInformation.NextTimePayDate < dateTime ? queryBasicInformation.ServiceFee.ToString() : "0",
            };
        }

        public async Task<PagedResult<AppCarNumMessageDto>> GetFollowupListAsync(string basicinformationId, int pageIndex, int pageSize)
        {
            List<AppCarNumMessageDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (basicinformationId != null)
            {
                var queryPrivateTruckChangeContent = _context.PrivateTruckChangeContent.Where(x => x.BasicInformationId == basicinformationId).OrderByDescending(x => x.CreateDateTime);


                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                records = queryPrivateTruckChangeContent.Count();

                                       ;

                appCustomerArchivesDtoList = await queryPrivateTruckChangeContent.Select(b => new AppCarNumMessageDto
                {
                    Id = b.Id,
                    Creator = b.Creator,
                    CreateDateTimeStr = b.CreateDateTime.ToString("yyyy-MM-dd"),
                    ModifiedContent = b.ModifiedContent
                }).Skip(skip)
                  .Take(pageSize)
                  .ToListAsync();
            }

            return new PagedResult<AppCarNumMessageDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<PagedResult<AppCarNumMessageDto>> GetCarNumPaymentListAsync(string basicinformationId, int pageIndex, int pageSize)
        {
            List<AppCarNumMessageDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (basicinformationId != null)
            {
                var queryInstallPaymentList = await _context.InstallPayment
                    .Where(x => !x.IsDeleted && x.BasicInformationId == basicinformationId)
                    .ToListAsync();

                var queryServiceFeeRecordsList = await _context.ServiceFeeRecords
                    .Where(x => !x.IsDeleted && x.BasicInformationId == basicinformationId)
                    .ToListAsync();

                var queryInstallPaymentGroupList = queryInstallPaymentList
                    .Select(grp => new
                    {
                        grp.IndustryCustomerAccountId,
                        grp.EntryDate,
                        grp.EntryType,
                        grp.EntryBusiness,
                        EntryAmounts = grp.EntryAmount,
                        PaymentType = "安装费"
                    });

                var queryServiceFeeRecordsGroupList = queryServiceFeeRecordsList
                    .Select(grp => new
                    {
                        grp.IndustryCustomerAccountId,
                        grp.EntryDate,
                        grp.EntryType,
                        grp.EntryBusiness,
                        EntryAmounts = grp.EntryAmount,
                        PaymentType = "服务费"
                    });

                var allList = queryInstallPaymentGroupList.Concat(queryServiceFeeRecordsGroupList).ToList();

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                records = allList.Count();

                var queryResult = allList
                    .OrderByDescending(x => x.EntryDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                appCustomerArchivesDtoList = queryResult.Select(b => new AppCarNumMessageDto
                {
                    EntryBusiness = b.EntryBusiness,
                    EntryDateStr = b.EntryDate?.ToString("yyyy-MM-dd"),
                    EntryAmounts = b.EntryAmounts.ToString(),
                    PaymentType = b.PaymentType
                }).ToList();
            }

            return new PagedResult<AppCarNumMessageDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }
    }
}
