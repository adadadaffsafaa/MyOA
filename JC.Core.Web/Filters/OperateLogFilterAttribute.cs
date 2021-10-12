using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using JC.Core.Data.Entity.logging;
using System.Security.Claims;
using JC.Core.Data;
using JC.CoreInterfaces.Logging;
using System.Collections.Generic;
using JC.Core.Interfaces.Logging;
using log4net;
using JC.Core.Infrastructure.Utilities;
using Microsoft.AspNetCore.Hosting;
using Nest;
using JC.Core.Services.AppServices.Logging;

namespace JC.Core.Web.Filters
{
    /// <summary>
    /// 操作日志记录过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class OperateLogFilterAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Called after the action method executes.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        public async override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var connection = filterContext.HttpContext.Features.Get<IHttpConnectionFeature>();
            var user = filterContext.HttpContext.User;
            //获取 controllerName 名称
            var controllerName = filterContext.RouteData.Values["controller"].ToString();
            //获取ACTION 名称
            var actionName = filterContext.RouteData.Values["action"].ToString();
            var caceService = filterContext.HttpContext.RequestServices.GetService<IMemoryCache>();
            var dataCache = filterContext.HttpContext.RequestServices.GetService<IDataLogCache>();
            var _context = filterContext.HttpContext.RequestServices.GetService<MySQLContext>();
            var _EsClientProvider = filterContext.HttpContext.RequestServices.GetService<IEsClientProvider>();
            var _env = filterContext.HttpContext.RequestServices.GetService<IHostingEnvironment>();
            ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, "OperateLogFilter");
            var cached = false;
            caceService.TryGetValue(controllerName + actionName + "o", out cached);
            if (cached)
            {
                var loginUserId = "";
                var loginName = "";
                var loginUserName = "";
                var operatorIp = connection.RemoteIpAddress.ToString();
                var isLogined = user?.Identity != null && user.Identity.IsAuthenticated;
                if (isLogined)
                {
                    ClaimsIdentity identity = user.Identity as ClaimsIdentity;
                    loginUserId = identity.GetLoginUserId();
                    loginName = identity.Name;
                    loginUserName = identity.GetLoginUserName();
                }
                var functionName = "";
                caceService.TryGetValue(controllerName + actionName + "n", out functionName);

                //数据日志是否记录
                var dataLogEnabled = false;
                caceService.TryGetValue(controllerName + actionName + "d", out dataLogEnabled);
                if (dataLogEnabled && !_env.IsDevelopment() && 1 == 2) //if (dataLogEnabled && !_env.IsDevelopment() && 1==2)
                {
                    List<DataLogElastic> dataLogElasticList = new List<DataLogElastic>();
                    foreach (DataLogEntity dataLog in dataCache.DataLogs)
                    {
                        DataLogElastic dataLogElastic = new DataLogElastic
                        {
                            EntityName = dataLog.EntityName,
                            Name = dataLog.Name,
                            EntityKey = dataLog.EntityKey,
                            OperateType = dataLog.OperateType,
                            OperateId = Guid.NewGuid().ToString("N"),
                            OperatorLoginName = loginName,
                            OperatorId = loginUserId,
                            OperatorName = loginUserName,
                            OperatorIp = operatorIp,
                            LogItems = new List<DataLogItemElastic>()
                        };

                        foreach (DataLogItemEntity dlie in dataLog.LogItems)
                        {
                            DataLogItemElastic dlieEntity = new DataLogItemElastic
                            {
                                Field = dlie.Field,
                                FieldName = dlie.FieldName,
                                OriginalValue = dlie.OriginalValue,
                                NewValue = dlie.NewValue,
                                DataType = dlie.DataType
                            };
                            dataLogElastic.LogItems.Add(dlieEntity);
                        }

                        dataLogElasticList.Add(dataLogElastic);
                    }

                    foreach (DataLogElastic dle in dataLogElasticList)
                    {
                        var entityNames = dle.EntityName.Split(".");
                        var dataIndexName = entityNames[entityNames.Length - 1].Replace("Entity", "").ToLower();
                        var indexName = "operatelog_" + dataIndexName + "_" + dle.EntityKey;
                        List<DataLogElastic> dleEntities = new List<DataLogElastic>
                            {
                                dle
                            };
                        var client = _EsClientProvider.GetClient(indexName);
                        var index = client.Indices.Exists(indexName);
                        if (!index.Exists)
                        {
                            client.CreateIndex<DataLogElastic>(indexName);
                        }

                       await client.IndexManyAsync<DataLogElastic>(dleEntities).ConfigureAwait(false);
                    }
                }
            }
        }
    }
}
