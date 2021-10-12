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
    /// 新装批量挂账记录控制器
    /// </summary>
    [Authorize]
    [Description("新装批量挂账记录控制器")]
    public class InstallBatchAccountController : Controller
    {
        private readonly IInstallBatchAccountService _installbatchaccountService;
        private readonly IBasicInformationService _basicinformationService;
        private readonly IMapper _mapper;

        public InstallBatchAccountController(IInstallBatchAccountService installbatchaccountSvc, IBasicInformationService basicinformationService, IMapper mapper)
        {
            _installbatchaccountService = installbatchaccountSvc;
            _basicinformationService = basicinformationService;
            _mapper = mapper;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("新装批量挂账记录控制器-列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("新装批量挂账记录控制器-添加")]
        public IActionResult Add()
        {
            return View(new InstallBatchAccountAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装批量挂账记录控制器-编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _installbatchaccountService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallBatchAccountDto, InstallBatchAccountUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装批量挂账记录控制器-添加保存")]
        public async Task<IActionResult> Add(InstallBatchAccountAddDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _installbatchaccountService.AddAsync(dto).ConfigureAwait(false);
                if (result.IsNotBlank())
                    return RedirectToAction("Index");
            }
            return View(dto);
        }

        /// <summary>
        /// 编辑保存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装批量挂账记录控制器-编辑保存")]
        public async Task<IActionResult> Edit(InstallBatchAccountUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _installbatchaccountService.UpdateAsync(dto).ConfigureAwait(false);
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
        [Description("新装批量挂账记录控制器-删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installbatchaccountService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量挂账
        /// </summary>
        /// <returns></returns>
        [Description("新装批量挂账记录控制器-批量挂账")]
        public async Task<IActionResult> BatchAccount([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                var basicinformationList = await _basicinformationService.BasicInformationList(ids).ConfigureAwait(false);
                if (null != basicinformationList && basicinformationList.Count > 0)
                {
                    if (basicinformationList.Where(a => a.IsOnAccount).AnyOne())
                        return Json("存在已挂账数据");
                    if (basicinformationList.Where(a => a.InstallDate == null).AnyOne())
                        return Json("存在安装日期为空的数据");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.DepartmentName)).AnyOne())
                        return Json("存在部门为空的数据");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.FirstSigner)).AnyOne())
                        return Json("存在第一签约人为空的数据");
                    if (basicinformationList.Where(a => a.FirstSigningTime == null).AnyOne())
                        return Json("存在第一签约时间为空的数据");
                    if (basicinformationList.Where(a => a.ServiceFee == 0).AnyOne())
                        return Json("存在服务费为0的数据");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.ServiceFeeUnit)).AnyOne())
                        return Json("存在服务费单位为空的数据");
                    if (basicinformationList.Where(a => string.IsNullOrEmpty(a.PaymentMode)).AnyOne())
                        return Json("存在缴费方式为空的数据");
                    if (basicinformationList.Where(a => a.InstallFee == 0).AnyOne())
                        return Json("存在安装费为0的数据");
                    //if (basicinformationList.Where(a => a.NextTimePayDate == null).AnyOne())
                    //    return Json("存在下次缴费时间为空的数据");
                }
                result.flag = await _installbatchaccountService.BatchAccountAsync(ids, User.Identity.Name).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装批量挂账记录控制器-搜索页面")]
        public async Task<IActionResult> GetListWithPager(InstallBatchAccountFilters filters)
        {
            var result = await _installbatchaccountService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}