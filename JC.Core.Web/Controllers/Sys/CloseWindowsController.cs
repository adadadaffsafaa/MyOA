using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Sys
{
    /// <summary>
    /// 关闭layer弹出层
    /// </summary>
    public class CloseWindowsController : Controller
    {
        private readonly ITypeGroupService _TypeGroupService;
        private readonly IMapper _mapper;

        public CloseWindowsController(ITypeGroupService _TypeGroupSvc, IMapper mapper)
        {
            _TypeGroupService = _TypeGroupSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Index()
        {
            return View();
        }
    }
}
