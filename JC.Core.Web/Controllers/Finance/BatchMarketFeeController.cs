using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using System.Linq;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// BatchMarketFee
    /// </summary>
    [Authorize]
    public class BatchMarketFeeController : Controller
    {
        private readonly IBatchMarketFeeService _batchmarketfeeService;
        private readonly IInstallPaymentService _installpaymentService;
        private readonly IServiceFeeRecordsService _serviceFeeRecordsService;
        private readonly IMapper _mapper;

        public BatchMarketFeeController(IBatchMarketFeeService batchmarketfeeSvc, IInstallPaymentService installpaymentSvc, IServiceFeeRecordsService serviceFeeRecordsService, IMapper mapper)
        {
            _batchmarketfeeService = batchmarketfeeSvc;
            _installpaymentService = installpaymentSvc;
            _serviceFeeRecordsService = serviceFeeRecordsService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();
            
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Add()
        {
            return View(new BatchMarketFeeAddDto());
        }

        /// <summary>
        /// 新装市场费添加
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult InstallAdd()
        {
            return View(new BatchMarketFeeAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _batchmarketfeeService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BatchMarketFeeDto, BatchMarketFeeUpdateDto>(dto);
            return View(model);
        }

        public async Task<IActionResult> Batch([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeRecordsList(ids).ConfigureAwait(false);
                if (null != serviceFeeRecordsList && serviceFeeRecordsList.Count > 0)
                {
                    if (serviceFeeRecordsList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = await _batchmarketfeeService.BatchMarketFee(ids).ConfigureAwait(false);
                return Json(result);
            }
            return Json("参数有误");
        }

        [IgnoreRightFilter]
        public async Task<IActionResult> InstallBatch([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                var installpaymentList = await _installpaymentService.InstallPaymentList(ids).ConfigureAwait(false);
                if (null != installpaymentList && installpaymentList.Count > 0)
                {
                    if (installpaymentList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = await _batchmarketfeeService.InstallBatchMarketFee(ids).ConfigureAwait(false);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Add(BatchMarketFeeAddDto dto)
        {
            dto.Creator = User.Identity.Name;
            if (ModelState.IsValid)
            {
                var result = await _batchmarketfeeService.BatchMarketFee(dto).ConfigureAwait(false);
                return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 新装市场费添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> InstallAdd(BatchMarketFeeAddDto dto)
        {
            dto.Creator = User.Identity.Name;
            if (ModelState.IsValid)
            {
                var result = await _batchmarketfeeService.InstallBatchMarketFee(dto).ConfigureAwait(false);
                return Json(result);
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BatchMarketFeeUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _batchmarketfeeService.UpdateAsync(dto).ConfigureAwait(false);
                if (result)
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _batchmarketfeeService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(BatchMarketFeeFilters filters)
        {
            var result = await _batchmarketfeeService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

    }
}