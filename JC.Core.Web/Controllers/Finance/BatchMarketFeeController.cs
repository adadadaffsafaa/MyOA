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
using System.Linq;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// BatchMarketFee
    /// </summary>
    [Authorize]
    public class BatchMarketFeeController : Controller
    {
        private readonly IBatchMarketFeeService _batchMarketFeeService;
        private readonly IInstallPaymentService _installPaymentService;
        private readonly IServiceFeeRecordsService _serviceFeeRecordsService;
        private readonly IMapper _mapper;

        public BatchMarketFeeController(IBatchMarketFeeService batchMarketFeeSvc, IInstallPaymentService installPaymentSvc, IServiceFeeRecordsService serviceFeeRecordsService, IMapper mapper)
        {
            _batchMarketFeeService = batchMarketFeeSvc;
            _installPaymentService = installPaymentSvc;
            _serviceFeeRecordsService = serviceFeeRecordsService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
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
            var dto = await _batchMarketFeeService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<BatchMarketFeeDto, BatchMarketFeeUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 服务费数据id集
        /// </summary>
        /// <param name="ids">id集</param>
        /// <returns></returns>
        public async Task<IActionResult> Batch([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeRecordsList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var serviceFeeRecordsList = await _serviceFeeRecordsService.ServiceFeeCollectionList(ids).ConfigureAwait(false);
                #endregion
                if (null != serviceFeeRecordsList && serviceFeeRecordsList.Count > 0)
                {
                    if (serviceFeeRecordsList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }
                var result = _batchMarketFeeService.BatchMarketFee(ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 根据id集获取市场费dto封装的数据
        /// </summary>
        /// <param name="ids">回款表id集</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> InstallBatch([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                #region 使用回款表后，需要删掉的
                var installPaymentList = await _installPaymentService.InstallPaymentList(ids).ConfigureAwait(false);
                #endregion
                #region 使用回款表后，需要走的逻辑
                //var installPaymentList = await _installPaymentService.InstallCollectionList(ids).ConfigureAwait(false);
                #endregion
                if (null != installPaymentList && installPaymentList.Count > 0)
                {
                    if (installPaymentList.Where(x => x.CheckStatus == "已审核").AnyOne())
                    {
                        return Json("存在已审核的数据");
                    }
                }

                var result = _batchMarketFeeService.InstallBatchMarketFee(ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 批量录入服务费回款数据的市场费
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> Add(BatchMarketFeeAddDto dto)
        {
            dto.Creator = User.Identity.Name;
            if (ModelState.IsValid)
            {
                var result = await _batchMarketFeeService.BatchMarketFee(dto).ConfigureAwait(false);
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
                var result = await _batchMarketFeeService.InstallBatchMarketFee(dto).ConfigureAwait(false);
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
                var result = await _batchMarketFeeService.UpdateAsync(dto).ConfigureAwait(false);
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
                result.flag = await _batchMarketFeeService.DeleteAsync(ids).ConfigureAwait(false);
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
            var result = await _batchMarketFeeService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }

    }
}