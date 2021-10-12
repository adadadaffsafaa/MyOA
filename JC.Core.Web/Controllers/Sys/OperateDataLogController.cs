using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.CoreInterfaces;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using JC.Core.Infrastructure;
using System.ComponentModel;
using JC.Core.Data;
using JC.Core.Interfaces.Sys;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Logging;
using JC.Core.Data.Entity.logging;
using Nest;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 维护数据
    /// </summary>
    [Authorize]
    public class OperateDataLogController : Controller
    {
        private readonly IOperateDataLogService _operatedatalogService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;
        private readonly IEsClientProvider _esClientProvider;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(OperateDataLogController).Name);
        public OperateDataLogController(IOperateDataLogService operatedatalogService,
            IMapper mapper,
            MySQLContext context,
            IUserService userSvc,
            ISysService sysService,
            IEsClientProvider esClientProvider)
        {
            _operatedatalogService = operatedatalogService;
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
            _esClientProvider = esClientProvider;
        }



        //维护跟进操作日志模块
        #region 操作日志

        /// <summary>
        /// 查看操作记录
        /// </summary>
        /// <returns></returns>
        [Description("查看操作记录")]
        public IActionResult DataLogIndex(string modelName, string entityKey, string carNum)
        {
            ViewBag.modelName = modelName;
            ViewBag.entityKey = entityKey;
            ViewBag.carNum = carNum;
            return View();
        }

        ///// <summary>
        ///// 查看操作记录类型
        ///// </summary>
        ///// <returns></returns>
        //[Description("维护跟进-查看操作记录类型")]
        //public IActionResult DataLogIndexSelect(string id)
        //{
        //    ViewBag.id = id;
        //    return View();
        //}

        /// <summary>
        /// 查看操作记录类型详情
        /// </summary>
        /// <returns></returns>
        [Description("维护跟进-查看操作记录类型详情")]
        public IActionResult DataLogIndexSelectDetails(string modelName, string operateId, string entityKey)
        {
            ViewBag.modelName = modelName;
            ViewBag.operateId = operateId;
            ViewBag.entityKey = entityKey;
            return View();
        }

        /// <summary>
        /// 搜索页面操作日志
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <param name="id">维护跟进id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_OperateDataLog(string id, DataLogFilters filters)
        {
            var OperatelogList = await _operatedatalogService.SearchAsync_OperateDataLog(id, filters);

            return Json(OperatelogList);
        }

        /// <summary>
        /// ES搜索页面操作日志
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <param name="id">维护跟进id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager_EsOperateDataLog(DataLogFilters filters)
        {
            var client = _esClientProvider.GetClient("operatelog_" + filters.modelName.ToLower() + "_" + filters.EntityKey);
            var musts = new List<Func<QueryContainerDescriptor<DataLogElastic>, QueryContainer>>();
            musts.Add(p => p.Term(m => m.Field(x => x.EntityKey).Value(filters.EntityKey)));
            var search = new SearchDescriptor<DataLogElastic>();
            search = search.Query(p => p.Bool(m => m.Must(musts))).Sort(x => x.Field("timestamp", Nest.SortOrder.Descending)).From((filters.page - 1) * filters.rows).Take(filters.rows);
            //var response = client.Search<DataLogElastic>(search);
            var response = await client.SearchAsync<DataLogElastic>(search).ConfigureAwait(false);
            PagedResult<DataLogElastic> pList = new PagedResult<DataLogElastic>();
            pList.rows = response.Documents.ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = Convert.ToInt32(pList.rows.Count);

            return Json(pList);
        }

        /// <summary>
        /// ES搜索页面操作日志
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <param name="id">维护跟进id</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetSubListWithPager_EsOperateDataLog(DataLogFilters filters)
        {

            var client = _esClientProvider.GetClient("operatelog_" + filters.modelName.ToLower() + "_" + filters.EntityKey);
            var musts = new List<Func<QueryContainerDescriptor<DataLogElastic>, QueryContainer>>();
            musts.Add(p => p.Term(m => m.Field(x => x.OperateId).Value(filters.OperateId)));
            var search = new SearchDescriptor<DataLogElastic>();
            search = search.Query(p => p.Bool(m => m.Must(musts)));
            //var response = client.Search<DataLogElastic>(search);
            var response = await client.SearchAsync<DataLogElastic>(search).ConfigureAwait(false);
            PagedResult<DataLogItemElastic> pList = new PagedResult<DataLogItemElastic>();
            List<DataLogItemElastic> logItems = response.Documents.ToList()[0].LogItems.ToList();
            pList.rows = logItems.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = Convert.ToInt32(logItems.Count);

            return Json(pList);
        }

        ///// <summary>
        ///// 搜索页面操作日志
        ///// </summary>
        ///// <param name="filters">查询参数</param>
        ///// <param name="id">维护跟进id</param>
        ///// <returns></returns>
        //[IgnoreRightFilter]
        //public async Task<IActionResult> GetListWithPager_Operatelog(string id,DataLogFilters filters)
        //{
        //    var OperatelogList = await _operatedatalogService.SearchAsync_Operatelog(id, filters);
        //    return Json(OperatelogList);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        //public async Task<IActionResult> GetListWithPager_dataLog(string id, DataLogFilters filters)
        //{
        //    var dataLogList = await _operatedatalogService.SearchAsync_DataLog(id, filters);
        //    return Json(dataLogList);
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [IgnoreRightFilter]//权限：加上无权限，默认为需要权限.
        public async Task<IActionResult> GetListWithPager_datalogitem(string id, DataLogFilters filters)
        {
            var datalogitemList = await _operatedatalogService.SearchAsync_DataLogItem(id, filters);
            return Json(datalogitemList);
        }

        #endregion

    }
}