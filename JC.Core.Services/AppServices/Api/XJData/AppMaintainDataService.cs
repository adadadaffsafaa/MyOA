using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.XJData;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.XJData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.XJData
{
    public class AppMaintainDataService : Controller,IAppMaintainDataService
    {
        private readonly MySQLContext _context;
      
        public AppMaintainDataService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取当前小组维护任务数  董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        public async Task<IActionResult> GetGroupMaintainCountAsync(string querytime, string groupmembers)
        {
            int isCompleteRecords = 0;
            int overnoIsCompleteRecords = 0; //异常时间半月后未完成维护
            string[] businessArray = groupmembers.Split(',');

            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var query = await _context.MaintainData.Where(x => !x.IsDeleted && x.IsOver == "未完成").ToListAsync();
                query = query.Where(x => businessArray.Contains(x.Bussiness)).ToList();
                overnoIsCompleteRecords = query.Where(x => Convert.ToDateTime(x.AbnormalTime).AddDays(15) < DateTime.Now).Count();

                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                isCompleteRecords = query.Where(x => Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).Count();
            }

            return Json(isCompleteRecords + "," + overnoIsCompleteRecords);
        }

        /// <summary>
        /// 获取当前小组未完成维护任务列表 董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<IActionResult> PostMaintainTaskListAsync(string querytime, string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<MaintainDataApiEntity> pagedResult = new PagedResult<MaintainDataApiEntity>();
            List<MaintainDataApiEntity> maintainApiList = new List<MaintainDataApiEntity>();

            string[] businessArray = groupmembers.Split(',');

            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                DateTime dt = DateTime.Parse(DateTime.Now.ToShortDateString().ToString()); //当前时间  
                DateTime startDate = dt.AddDays(1 - dt.Day); //本月月初
                DateTime endDate = startDate.AddMonths(1).AddDays(-1); //本月月末

                if (!string.IsNullOrEmpty(querytime))
                {
                    startDate = Convert.ToDateTime(querytime.Split(',')[0]);
                    endDate = Convert.ToDateTime(querytime.Split(',')[1]);
                }

                var query = await _context.MaintainData.Where(x => !x.IsDeleted && x.IsOver == "未完成").ToListAsync();
                query = query.Where(x => businessArray.Contains(x.Bussiness) && Convert.ToDateTime(x.AbnormalTime) >= startDate && Convert.ToDateTime(x.AbnormalTime) <= endDate).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerName.Contains(key) || x.MotorCadeName.Contains(key) || x.MotorCadeTel.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var maintainList = pagedQuery.ToList();
                foreach (var item in maintainList)
                {
                    MaintainDataApiEntity maintainApiEntity = new MaintainDataApiEntity
                    {
                        id = item.Id,
                        createdatetime = item.CreateDateTime,
                        creator = item.Creator,
                        updater = item.Updater,
                        updatetime = item.UpdateTime,
                        isdeleted = item.IsDeleted,
                        bussiness = item.Bussiness,
                        costomername = item.CostomerName,
                        motorcadetel = item.MotorCadeTel,
                        motorcadename = item.MotorCadeName,
                        area = item.Area,
                        costomertype = item.CostomerType,
                        ismaintain = item.IsMaintain,
                        isover = item.IsOver,
                        bosstel = item.BossTel,
                        processmess = item.ProcessMess,
                        dutyman = item.DutyMan,
                        workman = item.WorkMan,
                        workman1 = item.WorkMan1,
                        carnum = item.CarNum,
                        carnumber = item.CarNumber,
                        drivertel = item.DriverTel,
                        abnormaltype = item.AbnormalType,
                        abnormaltime = item.AbnormalTime,
                        abnormaldate = item.AbnormalDate,
                        maintainmatter = item.MaintainMatter,
                        q5maintainmess = item.Q5maintainMess,
                        remarks = item.Remarks,
                        carAbnormal_id = item.CarAbnormal_ID,
                        isnystatement = item.ISNYStatement,
                        khautograph = item.KHAutograph,
                        sharemess = item.ShareMess,
                        thismaintainmess = item.ThisMaintainMess,
                        maintainlevel = item.Maintainlevel,
                        takesharemess = item.TakeShareMess,
                        reason = item.Reason,
                        technicalproposal = item.TechnicalProposal,
                        maintaindate = item.MaintainDate,
                        thiscontact = item.ThisContact,
                        thisdrivertel = item.thisDriverTel,
                        costomerlevel = item.CostomerLevel,
                        communicateexperience = item.CommunicateExperience,
                        gpsaddress = item.GPSAddress,
                        partsinfo = item.PartsInfo,
                        photographurl = item.PhotographURL,
                        ynartificialdestruction = item.YNArtificialDestruction,
                        ynreplacementparts = item.YNReplacementParts,
                        sblx = item.SBLX,
                        sbtmodel = item.SBTmodel,
                        sbtype = item.SBType,
                        simnumber = item.SimNumber,
                        simother = item.SimOther,
                        recorder = item.Recorder,
                        recordertime = item.RecorderTime
                    };
                    maintainApiList.Add(maintainApiEntity);
                }

                pagedResult.rows = maintainApiList;
                pagedResult.records = query.Count();
                pagedResult.page = pageIndex;
                pagedResult.pagesize = pageSize;
            }
            return Json(pagedResult);
        }

        /// <summary>
        /// 获取当前小组超半月未完成维护的任务列表  董晓凤20210301添加
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<IActionResult> PostOverMaintainTaskListAsync(string groupmembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<MaintainDataApiEntity> pagedResult = new PagedResult<MaintainDataApiEntity>();
            List<MaintainDataApiEntity> maintainApiList = new List<MaintainDataApiEntity>();

            string[] businessArray = groupmembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var query = await _context.MaintainData.Where(x => !x.IsDeleted && x.IsOver == "未完成").ToListAsync();
                query = query.Where(x => businessArray.Contains(x.Bussiness) && Convert.ToDateTime(x.AbnormalTime).AddDays(15) < DateTime.Now).ToList();
               
                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerName.Contains(key) || x.MotorCadeName.Contains(key) || x.MotorCadeTel.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var maintainList = pagedQuery.ToList();
                foreach (var item in maintainList)
                {
                    MaintainDataApiEntity maintainApiEntity = new MaintainDataApiEntity
                    {
                        id = item.Id,
                        createdatetime = item.CreateDateTime,
                        creator = item.Creator,
                        updater = item.Updater,
                        updatetime = item.UpdateTime,
                        isdeleted = item.IsDeleted,
                        bussiness = item.Bussiness,
                        costomername = item.CostomerName,
                        motorcadetel = item.MotorCadeTel,
                        motorcadename = item.MotorCadeName,
                        area = item.Area,
                        costomertype = item.CostomerType,
                        ismaintain = item.IsMaintain,
                        isover = item.IsOver,
                        bosstel = item.BossTel,
                        processmess = item.ProcessMess,
                        dutyman = item.DutyMan,
                        workman = item.WorkMan,
                        workman1 = item.WorkMan1,
                        carnum = item.CarNum,
                        carnumber = item.CarNumber,
                        drivertel = item.DriverTel,
                        abnormaltype = item.AbnormalType,
                        abnormaltime = item.AbnormalTime,
                        abnormaldate = item.AbnormalDate,
                        maintainmatter = item.MaintainMatter,
                        q5maintainmess = item.Q5maintainMess,
                        remarks = item.Remarks,
                        carAbnormal_id = item.CarAbnormal_ID,
                        isnystatement = item.ISNYStatement,
                        khautograph = item.KHAutograph,
                        sharemess = item.ShareMess,
                        thismaintainmess = item.ThisMaintainMess,
                        maintainlevel = item.Maintainlevel,
                        takesharemess = item.TakeShareMess,
                        reason = item.Reason,
                        technicalproposal = item.TechnicalProposal,
                        maintaindate = item.MaintainDate,
                        thiscontact = item.ThisContact,
                        thisdrivertel = item.thisDriverTel,
                        costomerlevel = item.CostomerLevel,
                        communicateexperience = item.CommunicateExperience,
                        gpsaddress = item.GPSAddress,
                        partsinfo = item.PartsInfo,
                        photographurl = item.PhotographURL,
                        ynartificialdestruction = item.YNArtificialDestruction,
                        ynreplacementparts = item.YNReplacementParts,
                        sblx = item.SBLX,
                        sbtmodel = item.SBTmodel,
                        sbtype = item.SBType,
                        simnumber = item.SimNumber,
                        simother = item.SimOther,
                        recorder = item.Recorder,
                        recordertime = item.RecorderTime
                    };
                    maintainApiList.Add(maintainApiEntity);
                }

                pagedResult.rows = maintainApiList;
                pagedResult.records = query.Count();
                pagedResult.page = pageIndex;
                pagedResult.pagesize = pageSize;
            }
            return Json(pagedResult);
        }

        /// <summary>
        /// 获取字典中的数据
        /// </summary>
        /// <param name="typeGroupCode">参数</param>
        /// <returns></returns>
        public async Task<List<TypeExt>> GetPartsInfo(string typeGroupCode)
        {
            //字典单独维护配件信息，方便后期技服人员需要自己添加所需配件信息
            var typeList = await (from tg in _context.TypeGroup
                                  join t in _context.Type on tg.Id equals t.TypeGroupId
                                  where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == typeGroupCode
                                  select new TypeExt
                                  {
                                      Id = t.Id,
                                      TypeCode = t.TypeCode,
                                      TypeName = t.TypeName,
                                      TypeGroupId = t.TypeGroupId
                                  }).ToListAsync();

            return typeList;
        }
    }
}
