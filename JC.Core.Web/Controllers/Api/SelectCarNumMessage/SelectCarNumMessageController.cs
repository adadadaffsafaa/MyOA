using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.SelectCarNumMessage
{
    [IgnoreRightFilter]
    public class SelectCarNumMessageController : Controller
    {
        private readonly ISysService _sysService;

        public SelectCarNumMessageController(ISysService sysService)
        {
            _sysService = sysService;
        }

        /// <summary>
        /// 查询车辆数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumMessageList([FromBody] ApiFilters apiFilters)
        {
            CXCarFilter filters = new();
            filters.page = apiFilters.page;
            filters.rows = apiFilters.rows;
            if (apiFilters.SearchValue != "" &&  apiFilters.SearchValue != null)
            {
                if (apiFilters.SelectType == "车牌号")
                {
                    filters.CarNum = apiFilters.SearchValue;
                }
                else if (apiFilters.SelectType == "车载号")
                {
                    filters.TerminalId = apiFilters.SearchValue;
                }
            }
            var result = await _sysService.GetCarInfo(filters);

            return Json(result);
        }
    }
}
