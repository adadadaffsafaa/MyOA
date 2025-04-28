using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.SMS;
using JC.Core.Models.SMS;
using JC.Core.Models.Filters.SMS;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using Microsoft.Extensions.Caching.Distributed;

namespace JC.Core.Web.SMS.Controllers
{
    /// <summary>
    /// SmsTemplate
    /// </summary>
    [Authorize]
    public class SmsTemplateController : Controller
    {
        private readonly ISmsTemplateService _smstemplateService;
        private readonly IDistributedCache _redisCache;
        private readonly IMapper _mapper;

        public SmsTemplateController(ISmsTemplateService smstemplateSvc,
            IDistributedCache redisCache,
            IMapper mapper)
        {
            _smstemplateService = smstemplateSvc;
            _redisCache = redisCache;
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
        public IActionResult Add()
        {
            return View(new SmsTemplateAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _smstemplateService.FindAsync(id);
            var model = _mapper.Map<SmsTemplateDto, SmsTemplateUpdateDto>(dto);
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(SmsTemplateAddDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Creator = User.Identity.GetLoginUserName();
                var result = await _smstemplateService.AddAsync(dto);
                if (result.IsNotBlank())
                {
                    await _redisCache.SetStringAsync("Sms" + (int)dto.Scene, dto.Content);
                    return RedirectToAction("Index");
                }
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
        public async Task<IActionResult> Edit(SmsTemplateUpdateDto dto)
        {
            if (ModelState.IsValid)
            {
                dto.Updater = User.Identity.GetLoginUserName();
                var result = await _smstemplateService.UpdateAsync(dto);
                if (result)
                {
                    await _redisCache.SetStringAsync("Sms" + (int)dto.Scene, dto.Content);
                    await _redisCache.RemoveAsync("Sms" + (int)dto.Scene);
                    return RedirectToAction("Index");
                }
                    
            }
            return View(dto);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete([FromBody]List<string> ids)
        {
            var result = new JsonResultModel<bool>();
            if (ids.AnyOne())
            {
                result.flag = await _smstemplateService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(SmsTemplateFilters filters)
        {
            var result = await _smstemplateService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 验证场景模板
        /// </summary>
        /// <param name="loginName">登录名</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> VerifyScene(int scene)
        {
            var isExists = await _smstemplateService.ExistsSceneAsync(scene);
            return isExists ? Json("该场景模板已存在") : Json(data: true);
        }

        /// <summary>
        /// 根据场景获取短信模板信息
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> QuerySmsTemplateByScene(int scene)
        {
            var result = new JsonResultModel<SmsTemplateDto>();

            var smsTemplate = await _smstemplateService.FindBySceneAsync(scene);

            if (smsTemplate != null) {
                result.flag=true;
                result.data = smsTemplate;
            }
            else
            {
                result.flag=false;
            }

            return Json(result);

        }


        /// <summary>
        /// 根据模板代码获取模板内容
        /// </summary>
        /// <param name="templateCode"></param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [HttpGet]
        public async Task<string> QuerySmsTemplateByCode(string templateCode)
        {
            return await _smstemplateService.QuerySmsTemplateAsync(templateCode);

        }

    }
}