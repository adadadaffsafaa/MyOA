using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Customer
{
    public class CustomerarCarNumTelephoneService : ICustomerarCarNumTelephoneService
    {
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public CustomerarCarNumTelephoneService(MySQLContext context, IDataCacheService dataCacheService)
        {
            _context = context;
            _dataCacheService = dataCacheService;

        }

        public async Task<List<TypeDto>> GetTypeListWithTypeCode(int type, string data, string typeGroupName)
        {
            var queryCustomerarCarNumTelephone = _context.CustomerarCarNumTelephone.Where(x => x.Type == type);

                if (data.IsNotBlank())
            {
                queryCustomerarCarNumTelephone = queryCustomerarCarNumTelephone.Where(x => x.Data == data);
            }
            if (typeGroupName.IsNotBlank())
            {
                queryCustomerarCarNumTelephone = queryCustomerarCarNumTelephone.Where(x => x.Telephone.Contains(typeGroupName));
            }

            var typeGroupCodeList = await queryCustomerarCarNumTelephone.Skip(0).Take(100).Select(x => x.Telephone).ToListAsync();

            var list = typeGroupCodeList.GroupBy(x => x).Select(x => x.Key).ToList();

            var typeDtoList = list
                .Select((item, index) => new TypeDto
                {
                    TypeCode = index.ToString(),
                    TypeName = item
                }).ToList();

            return typeDtoList;
        }
    }
}
