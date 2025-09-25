using AutoMapper;
using JC.Core.Data;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.XJData;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.XJData;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.MaintainData
{
    /// <summary>
    /// 维护跟进api管理
    /// </summary>
    [IgnoreRightFilter]
    public class MaintainDataApiController : Controller
    {
        private readonly IMaintainDataService _maintaindataService;
        private readonly IHistoryMaintainDataService _historymaintaindataService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;
        private readonly ISysService _sysService;

        public MaintainDataApiController(IHistoryMaintainDataService historymaintaindataSvc, IMaintainDataService maintaindataService, IMapper mapper, MySQLContext context, IUserService userSvc, ISysService sysService)
        {
            _historymaintaindataService = historymaintaindataSvc;
            _maintaindataService = maintaindataService;
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
            _sysService = sysService;
        }

        /// <summary>
        /// 第三方监控添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("维护跟进-第三方监控添加操作")]
        public async Task<IActionResult> ThirdPartyMonitorAdd([FromBody] MaintainDataAddDto dto)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = dto.LoginName;
            model.Password = dto.Password;
            model.Keys = dto.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.ThirdPartyLogin);
            if (loginDto.Result == LoginResult.Success)
            {
                var result = await _maintaindataService.ThirdPartyMonitorAdd(dto);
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
        /// 第三方监控根据id查询维护数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Description("维护跟进-第三方监控根据id查询维护数据")]
        public async Task<IActionResult> ThirdPartySelectMonitorById([FromBody] MaintainDataFilters filters)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = filters.LoginName;
            model.Password = filters.Password;
            model.Keys = filters.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.ThirdPartyLogin);
            if (loginDto.Result == LoginResult.Success)
            {

                var result = await _maintaindataService.ThirdPartySelectMonitorById(filters);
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
        /// 第三方监控查询历史维护数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        [Description("历史维护跟进-第三方监控查询历史维护数据")]
        public async Task<IActionResult> ThirdPartyGetHistoryMaintaindataList([FromBody] HistoryMaintainDataFilters filters)
        {
            LoginDto model = new();
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            model.LoginIP = remoteIpAddress.ToString();
            model.LoginName = filters.LoginName;
            model.Password = filters.Password;
            model.Keys = filters.Keys;
            var loginDto = await _userService.ThirdPartyLoginVerifyAsync(model, SecretKeys.ThirdPartyLogin);
            if (loginDto.Result == LoginResult.Success)
            {
                var result = await _historymaintaindataService.ThirdPartyGetHistoryMaintaindataList(filters);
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
