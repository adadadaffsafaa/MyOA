using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Interfaces.RoutineTask;
using JC.Core.Models.RoutineTask;
using JC.Core.Models.Filters.RoutineTask;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Infrastructure.Extentions;
using Microsoft.AspNetCore.Authorization;
using JC.Core.Models.Sys;
using JC.Core.Web.Filters;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using JC.CoreInterfaces;

namespace JC.Core.Web.RoutineTask.Controllers
{
    /// <summary>
    /// RoutineTask
    /// </summary>
    [Authorize]
    public class RoutineTaskController : Controller
    {
        private readonly IRoutineTaskService _routinetaskService;
        private readonly IMapper _mapper;
        private readonly MySQLContext _context;
        private readonly IUserService _userService;

        public RoutineTaskController(IRoutineTaskService routinetaskSvc, MySQLContext context, IMapper mapper, IUserService userSvc)
        {
            _routinetaskService = routinetaskSvc;
            _mapper = mapper;
            _context = context;
            _userService = userSvc;
        }

        /// <summary>
        /// 列表页
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            var userid = User.Identity.GetLoginUserId();
            //处理按钮
            var recordurl2 = string.Format("/{0}/{1}", "RoutineTask", "Process");
            var Process = _userService.HasRightAsync(userid, recordurl2).Result;
            @ViewBag.Process = Process;

            //编辑按钮
            var recordurl1 = string.Format("/{0}/{1}", "RoutineTask", "Edit");
            var Edit = _userService.HasRightAsync(userid, recordurl1).Result;
            @ViewBag.EditRight = Edit;

            //添加
            var recordurl3= string.Format("/{0}/{1}", "RoutineTask", "Add");
            var Add = _userService.HasRightAsync(userid, recordurl3).Result;
            @ViewBag.AddRight = Add;

            //删除
            var recordurl4 = string.Format("/{0}/{1}", "RoutineTask", "Delete");
            var DeleteRight = _userService.HasRightAsync(userid, recordurl4).Result;
            @ViewBag.DeleteRight = DeleteRight;

            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == userid);
            var departmentsentity = await _context.Departments.FirstOrDefaultAsync(u => u.Id == entity.DepartmentId);
            if (departmentsentity != null)
            {
                ViewBag.Department = departmentsentity.FullName;
            }

            return View();
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        public IActionResult Add()
        {
            return View(new RoutineTaskAddDto());
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(string id)
        {
            var dto = await _routinetaskService.FindAsync(id);
            var model = _mapper.Map<RoutineTaskDto, RoutineTaskUpdateDto>(dto);
            //ViewBag.CostomerFollowSituationvale = dto.CostomerFollowSituation;
            //ViewBag.FinanceFollowSituationvale = dto.FinanceFollowSituation;
            //model.FinanceFollowSituation = null;
            //model.CostomerFollowSituation = null;

            return View(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Select(string id)
        {
            var dto = await _routinetaskService.FindAsync(id);
            var model = _mapper.Map<RoutineTaskDto, RoutineTaskUpdateDto>(dto);
           
            return View(model);
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Process(string id)
        {
            var dto = await _routinetaskService.FindAsync(id);
            var model = _mapper.Map<RoutineTaskDto, RoutineTaskUpdateDto>(dto);
            ViewBag.CostomerFollowSituationvale = dto.CostomerFollowSituation;
            ViewBag.FinanceFollowSituationvale = dto.FinanceFollowSituation;
            model.FinanceFollowSituation = null;
            model.CostomerFollowSituation = null;
            //取与用户关联的部门
            var UserId = User.Identity.GetLoginUserId();
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == UserId);
            var departmentsentity = await _context.Departments.FirstOrDefaultAsync(u => u.Id == entity.DepartmentId);
            if (departmentsentity!=null)
           {
                ViewBag.Department = departmentsentity.FullName;
           }
            
            return View(model);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoutineTaskAddDto dto)
        {

            //获得当前登录用户id
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            dto.OaOperator = UserData.RealName;
            dto.Creator = UserData.RealName;
            dto.Ordertime = DateTime.Now;
            if (ModelState.IsValid)
            {
                var result = await _routinetaskService.AddAsync(dto);
                if (result.IsNotBlank())
                    return RedirectToAction("Index", "CloseWindows");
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
        public async Task<IActionResult> Edit(RoutineTaskUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            dto.Updater = UserData.RealName;
            dto.UpdateTime = DateTime.Now;
            if (ModelState.IsValid)
            {
                var result = await _routinetaskService.UpdateAsync(dto);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
            }
            return View(dto);
        }

        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(RoutineTaskUpdateDto dto)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            if (dto.TransferOperator!=null)
            {
                var TransferOperatorData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.TransferOperator);
                dto.TransferOperator = TransferOperatorData.RealName;
            }
           
            dto.Updater = UserData.RealName;
         
            dto.UpdateTime = DateTime.Now;
            var departmentsentity = await _context.Departments.FirstOrDefaultAsync(u => u.Id == UserData.DepartmentId);
            var departmente = "";
            if (departmentsentity != null)
            {
                departmente = departmentsentity.FullName.ToString();
            }

            if (ModelState.IsValid)
            {
                var result = await _routinetaskService.ProcessAsync(dto, departmente);
                if (result)
                    return RedirectToAction("Index", "CloseWindows");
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
                result.flag = await _routinetaskService.DeleteAsync(ids);
            }
            return Json(result);
        }

        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetListWithPager(RoutineTaskFilters filters)
        {
            var userid = User.Identity.GetLoginUserId();
            var UserData = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
            var result = await _routinetaskService.SearchAsync(filters);
            return Json(result);
        }

    }
}