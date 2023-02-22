using JC.Core.Data;
using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Models.AppDto;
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
    }
}
