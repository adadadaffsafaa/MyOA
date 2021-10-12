using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Areas.Wap.Controllers.Sys
{
    [Area("Wap")]
    [Authorize]
    [IgnoreRightFilter]
    public class MainController: Controller
    {
        public IActionResult Main()
        {
            return View();
        }

        
    }
}
