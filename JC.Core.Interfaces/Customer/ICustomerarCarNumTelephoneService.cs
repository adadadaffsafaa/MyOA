using JC.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    public interface ICustomerarCarNumTelephoneService
    {
        /// <summary>
        /// 获取联系方式数据列表
        /// </summary>
        /// <returns></returns>
        Task<List<TypeDto>> GetTypeListWithTypeCode(int type, string data, string typeGroupName);
    }
}
