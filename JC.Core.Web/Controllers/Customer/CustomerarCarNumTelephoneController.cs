
using AutoMapper;
using JC.Core.Interfaces.Customer;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Customer
{
    /// <summary>
    /// 联系电话控制器
    /// </summary>
    [Authorize]
    [Description("联系电话控制器")]
    public class CustomerarCarNumTelephoneController : Controller
    {
        private readonly ICustomerarCarNumTelephoneService _customerarCarNumTelephoneService;
        private readonly IMapper _mapper;

        public CustomerarCarNumTelephoneController(ICustomerarCarNumTelephoneService customerarCarNumTelephoneService, IMapper mapper)
        {
            _customerarCarNumTelephoneService = customerarCarNumTelephoneService;
            _mapper = mapper;
        }

        /// <summary>
        /// 获取联系方式数据列表
        /// </summary>
        /// <param name="typeGroupName">名称</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTypeListWithTypeCode(int type, string data, string typeGroupName)
        {
            var result = await _customerarCarNumTelephoneService.GetTypeListWithTypeCode(type, data, typeGroupName);

            return Json(new { value = result });
        }
    }
}
