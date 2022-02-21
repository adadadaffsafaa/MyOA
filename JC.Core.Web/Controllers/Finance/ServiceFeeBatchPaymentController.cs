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
using System.ComponentModel;
using System.Linq;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 服务费批量收款记录控制器
    /// </summary>
    [Authorize]
    [Description("服务费批量收款记录控制器")]
    public class ServiceFeeBatchPaymentController : Controller
    {
        private readonly IServiceFeeBatchPaymentService _servicefeebatchpaymentService;
        private readonly IBasicInformationService _basicinformationService;
        private readonly IMapper _mapper;

        public ServiceFeeBatchPaymentController(IServiceFeeBatchPaymentService servicefeebatchpaymentSvc, IBasicInformationService basicinformationService, IMapper mapper)
        {
            _servicefeebatchpaymentService = servicefeebatchpaymentSvc;
            _basicinformationService = basicinformationService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("服务费批量收款记录控制器--列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("服务费批量收款记录控制器--添加")]
        public IActionResult Add()
        {
            return View(new ServiceFeeBatchPaymentAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("服务费批量收款记录控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _servicefeebatchpaymentService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<ServiceFeeBatchPaymentDto, ServiceFeeBatchPaymentUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("服务费批量收款记录控制器--添加保存")]
        public async Task<IActionResult> Add(ServiceFeeBatchPaymentAddDto dto)
        {
            var result = new JsonResultModel<bool>();
            dto.BasicInformationIdArray = dto.BasicInformationIds.Split(',');
            dto.EntryBusiness = dto.EntryBusinessExt;
            if (dto.BasicInformationIdArray.AnyOne())
            {
                result.flag = await _servicefeebatchpaymentService.BatchPaymentAsync(dto, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("服务费批量收款记录控制器--编辑保存")]
        public async Task<IActionResult> Edit(ServiceFeeBatchPaymentUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _servicefeebatchpaymentService.UpdateAsync(dto).ConfigureAwait(false);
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
        [Description("服务费批量收款记录控制器--删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _servicefeebatchpaymentService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量回款
        /// </summary>
        /// <returns></returns>
        [Description("服务费批量收款记录控制器批量回款")]
        public async Task<IActionResult> BatchPayment([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                var basicinformationList = await _basicinformationService.BasicInformationList(ids).ConfigureAwait(false);
                if (null != basicinformationList && basicinformationList.Count > 0)
                {
                    if (basicinformationList.Where(a => a.InstallDate == null).AnyOne())
                        return Json("存在安装日期为空的数据!");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.DepartmentName)).AnyOne())
                        return Json("存在部门为空的数据!");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.FirstSigner)).AnyOne())
                        return Json("存在第一签约人为空的数据!");
                    if (basicinformationList.Where(a => a.FirstSigningTime == null).AnyOne())
                        return Json("存在第一签约时间为空的数据!");
                    if (basicinformationList.Where(a => a.ServiceFee == 0).AnyOne())
                        return Json("存在服务费为0的数据!");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.ServiceFeeUnit)).AnyOne())
                        return Json("存在服务费单位为空的数据!");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.PaymentMode)).AnyOne())
                        return Json("存在缴费方式为空的数据!");
                    if (basicinformationList.Select(a => a.PaymentMode).Distinct().ToList().Count > 1)
                        return Json("存在缴费方式不一致的数据!");
                    //if (basicinformationList.Where(a => a.InstallFee == 0).AnyOne())
                    //    return Json("存在安装费为0的数据!");
                    if (basicinformationList.Where(a => a.NextTimePayDate == null).AnyOne())
                        return Json("存在下次缴费时间为空的数据!");
                    if (basicinformationList.Select(a => a.NextTimePayDate).Distinct().ToList().Count > 1)
                        return Json("存在下次缴费时间不一致的数据!");
                    //if (basicinformationList.Select(a => a.Business).Distinct().ToList().Count > 1)
                    //    return Json("存在业务员名称不一致的数据!");
                }
                var result = _servicefeebatchpaymentService.BatchPayment(ids);
                return Json(result);
            }
            return Json("存在有误数据!");
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("服务费批量收款记录控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(ServiceFeeBatchPaymentFilters filters)
        {
            var result = await _servicefeebatchpaymentService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}