using JC.Core.Infrastructure.Utilities;
using log4net;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Filters
{
    public class HttpGlobalExceptionFilter : IExceptionFilter
    {
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(HttpGlobalExceptionFilter).Name);
        public void OnException(ExceptionContext context)
        {
            log.Error(context.Exception);
        }
    }
}
