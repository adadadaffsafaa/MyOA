using AutoMapper;
using JC.Core.Data;
using JC.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace JC.Core.Web.Controllers.Finance
{
    /// <summary>
    /// 财务车辆档案管理控制器
    /// </summary>
    [Authorize]
    [Description("财务车辆档案管理控制器")]
    public class FinancialVehicleManagementController : Controller
    {
        private readonly IBasicInformationService _basicinformationService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public FinancialVehicleManagementController(IBasicInformationService basicinformationSvc, IMapper mapper, MySQLContext context)
        {
            _basicinformationService = basicinformationSvc;
            _mapper = mapper;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
