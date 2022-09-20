using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Utilities;
using log4net;
using JC.Core.Data;
using JC.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    [IgnoreRightFilter]
    public class CostController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICostService _costService;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;
        private readonly MySQLContext _context;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);


        public CostController(IUserService userSvc, MySQLContext context, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService,ICostService costService)
        {
            _userService = userSvc;
            _costService = costService;
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
        }

        /// <summary>
        /// DingH5-获取当前入账业务员未回的所有款
        /// </summary>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetEntryBusinessArrears(string entryBusinessId)
        {
            string str = await _costService.GetEntryBusinessArrears(entryBusinessId).ConfigureAwait(false);
            return Json(str);
        }




    }
}
