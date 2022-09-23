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
using JC.Core.Models.Filters;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    [IgnoreRightFilter]
    public class CostController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICostService _costService;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;
        private readonly MySQLContext _context;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);


        public CostController(IUserService userSvc, MySQLContext context, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService,ICostService costService, IUsersGroupRelationService usersGroupRelationService)
        {
            _userService = userSvc;
            _costService = costService;
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// DingH5-获取当前入账业务员未回的所有款
        /// </summary>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetEntryBusinessArrears(string entryBusinessId)
        {
            var entryBusinessIdArray = await InitFilters(entryBusinessId);

            string str = await _costService.GetEntryBusinessArrears(entryBusinessId, entryBusinessIdArray).ConfigureAwait(false);

            return Json(str);
        }

        /// <summary>
        /// 初始化过滤条件
        /// </summary>
        /// <param name="entryBusinessId"></param>
        /// <returns></returns>
        private async Task<string[]> InitFilters(string entryBusinessId)
        {
            string[] entryBusinessIdArray = null;

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(entryBusinessId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, entryBusinessId, false, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                entryBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return entryBusinessIdArray;
        }
    }
}
