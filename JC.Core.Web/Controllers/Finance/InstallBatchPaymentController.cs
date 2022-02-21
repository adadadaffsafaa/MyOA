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
using JC.Core.Data;
using System.Linq;

namespace JC.Core.Web.Finance.Controllers
{
    /// <summary>
    /// 新装批量回款记录控制器
    /// </summary>
    [Authorize]
    [Description("新装批量回款记录控制器")]
    public class InstallBatchPaymentController : Controller
    {
        private readonly IInstallBatchPaymentService _installbatchpaymentService;
        private readonly IInstallAccountService _installaccountService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;

        public InstallBatchPaymentController(IInstallBatchPaymentService installbatchpaymentSvc, IInstallAccountService installaccountService, IMapper mapper, MySQLContext context)
        {
            _installbatchpaymentService = installbatchpaymentSvc;
            _installaccountService = installaccountService;
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        [Description("新装批量回款记录控制器--列表页")]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [Description("新装批量回款记录控制器--添加")]
        public IActionResult Add()//[FromBody] List<string> ids
        {
            return View(new InstallBatchPaymentAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装批量回款记录控制器--编辑")]
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _installbatchpaymentService.FindAsync(id).ConfigureAwait(false);
            var model = _mapper.Map<InstallBatchPaymentDto, InstallBatchPaymentUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 入账
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Description("新装入账--入账")]
        public IActionResult Entry()
        {
            return View(new InstallBatchPaymentAddDto());
        }

        /// <summary>
        /// 添加入账
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装批量回款记录控制器--添加入账")]
        public async Task<IActionResult> Entry(InstallBatchPaymentAddDto dto)
        {
            var result = new JsonResultModel<bool>();
            dto.Creator = User.Identity.Name;
            dto.InstallAccountIdArray = dto.InstallAccountIds.Split(',');
            dto.BusinessId = dto.BusinessId;
            dto.Business = dto.Business;
            dto.EntryBusinessId = dto.EntryBusinessId;
            dto.EntryBusiness = dto.EntryBusinessExt;
            if (dto.InstallAccountIdArray.AnyOne())
            {
                result.flag = await _installbatchpaymentService.EntryAsync(dto).ConfigureAwait(false);
            }
            return result.flag ? Json("ok") : Json("no");
        }


        /// <summary>
        /// 添加保存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Description("新装批量回款记录控制器--添加保存")]
        public async Task<IActionResult> Add(InstallBatchPaymentAddDto dto)
        {
            var result = new JsonResultModel<bool>();
            dto.Creator = User.Identity.Name;
            dto.InstallAccountIdArray = dto.InstallAccountIds.Split(',');
            dto.BusinessId = dto.BusinessId;
            dto.EntryBusiness = dto.EntryBusinessExt;
            if (dto.InstallAccountIdArray.AnyOne())
            {
                result.flag = await _installbatchpaymentService.BatchPaymentAsync(dto).ConfigureAwait(false);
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
        [Description("新装批量回款记录控制器--编辑保存")]
        public async Task<IActionResult> Edit(InstallBatchPaymentUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                var result = await _installbatchpaymentService.UpdateAsync(dto).ConfigureAwait(false);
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
        [Description("新装批量回款记录控制器--删除")]
        public async Task<IActionResult> Delete([FromBody] List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _installbatchpaymentService.DeleteAsync(ids).ConfigureAwait(false);
            }
            return Json(result);
        }

        /// <summary>
        /// 批量回款
        /// </summary>
        /// <returns></returns>
        [Description("新装批量回款记录控制器-批量回款")]
        public async Task<IActionResult> BatchPayment([FromBody] List<string> ids)
        {
            if (ids.AnyOne())
            {
                var flag = await _installbatchpaymentService.IsHasPaymentedAsync(ids).ConfigureAwait(false);
                var InstallAccount = _context.InstallAccount.Where(x => ids.Contains(x.Id)).ToList();
                if (flag)
                    return Json("存在已回款数据");
                //if (InstallAccount.Select(a => a.Business).Distinct().ToList().Count > 1)
                //    return Json("存在业务员名称不一致的数据!");

                var result = _installbatchpaymentService.BatchPayment(ids);
                return Json(result);
            }
            return Json("参数有误");
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("新装批量回款记录控制器--搜索页面")]
        public async Task<IActionResult> GetListWithPager(InstallBatchPaymentFilters filters)
        {
            var result = await _installbatchpaymentService.SearchAsync(filters).ConfigureAwait(false);
            return Json(result);
        }
    }
}