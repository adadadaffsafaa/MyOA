using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.OneStop;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.OneStop;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.OneStopEntry
{
    /// <summary>
    /// 一站式入账api管理
    /// </summary>
    [IgnoreRightFilter]
    public class OneStopEntryApiController : Controller
    {
        private readonly IOneStopService _oneStopService;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;

        public OneStopEntryApiController(IOneStopService oneStopService, IUserService userService, ISysService sysService)
        {
            _oneStopService = oneStopService;
            _userService = userService;
            _sysService = sysService;
        }

        /// <summary>
        /// 入账操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("一站式Api-入账操作")]
        public async Task<IActionResult> Entry([FromBody] OneStopApiDto dto)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = dto.LoginName;
            model.Password = dto.Password;
            model.Keys = dto.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.InsuranceLogin);
            if (loginDto.Result == LoginResult.Success)
            {
                var result = await _oneStopService.OneStopApiEntryAsync(dto);
                return Json(result);
            }
            else
            {
                StatusDto statusDto = new();
                statusDto.Success = false;
                statusDto.Message = loginDto.Message;
                return Json(statusDto);
            }
        }

        /// <summary>
        /// 删除操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("一站式Api-删除操作")]
        public async Task<IActionResult> DeleteOneStopEntry([FromBody] OneStopApiDto dto)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = dto.LoginName;
            model.Password = dto.Password;
            model.Keys = dto.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.InsuranceLogin);
            if (loginDto.Result == LoginResult.Success)
            {
                var result = await _oneStopService.OneStopApiDeleteEntryAsync(dto);
                return Json(result);
            }
            else
            {
                StatusDto statusDto = new();
                statusDto.Success = false;
                statusDto.Message = loginDto.Message;
                return Json(statusDto);
            }
        }

        /// <summary>
        /// 查询操作
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("一站式Api-查询操作")]
        public async Task<IActionResult> GetOneStopEntryList([FromBody] OneStopApiDto dto)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = dto.LoginName;
            model.Password = dto.Password;
            model.Keys = dto.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.InsuranceLogin);
            if (loginDto.Result == LoginResult.Success)
            {
                var result = await _oneStopService.GetOneStopEntryListAsync(dto);
                return Json(result);
            }
            else
            {
                StatusDto statusDto = new();
                statusDto.Success = false;
                statusDto.Message = loginDto.Message;
                return Json(statusDto);
            }
        }
    }
}
