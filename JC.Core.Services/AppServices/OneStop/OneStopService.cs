using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OneStop;
using JC.Core.Models;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.OneStop
{
    public class OneStopService : IOneStopService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public OneStopService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 一站式服务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OneStopDto>> SearchAsync(OneStopFilters filters)
        {
            var totalMoney = 0.00M;
            var abnormalEntryCount = 0;

            var queryOneStopDto = await QueryFilterData(filters);
            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryOneStopDto = queryOneStopDto.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryOneStopDto = queryOneStopDto.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            else
            {
                queryOneStopDto = queryOneStopDto.OrderByDescending(x =>x.PurchaseDate).ThenByDescending(x=>x.ServiceTypes).ThenByDescending(x => x.EntryPerson).ToList();
            }

            if (queryOneStopDto.Count > 0)
            {
                totalMoney = queryOneStopDto.Sum(x => x.Money);
                abnormalEntryCount = queryOneStopDto.Where(x => x.RecordedState == "退回").ToList().Count;
            }

            if(filters.IsOnAbnormalEntryCount == "true")
            {
                queryOneStopDto = queryOneStopDto.Where(x => x.RecordedState == "退回").ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryOneStopDto.Skip(skip).Take(filters.rows).ToList();

            foreach(var item in queryList)
            {
                item.TotalMoney = totalMoney;
                item.AbnormalEntryCount = abnormalEntryCount;
            }

            return new PagedResult<OneStopDto>
            {
                rows = queryList.ToList(),
                records = queryOneStopDto.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 查询即将到期的数量
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<int> GetWillExpireSum(OneStopFilters filters)
        {
            var query = await GetOneStopDto();

            var isWhyuUsers = false;//是否王慧英账号
            var isZlmUsers = false;//是否周兰妹账号

            //判断当前登录的用户是否是王慧英，是的话可以查看所有数据
            var whyuUsers = await _context.Users.Where(x => x.RealName == "王慧英").FirstOrDefaultAsync();
            if (whyuUsers != null && whyuUsers.Id == filters.UserId)
            {
                isWhyuUsers = true;
            }

            //判断当前登录的用户是否是王慧英，是的话可以查看所有数据
            var zlmUsers = await _context.Users.Where(x => x.RealName == "周兰妹").FirstOrDefaultAsync();
            if (zlmUsers != null && zlmUsers.Id == filters.UserId)
            {
                isZlmUsers = true;
            }

            //查询当前小组的数据
            if (!isWhyuUsers && filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId)).ToList();

                if (!isZlmUsers)
                { //如果不是周兰妹账号则屏蔽掉周兰妹数据(但王慧英账号可以看到全部)
                    query = query.Where(item => item.BelongsPersonId != zlmUsers.Id).ToList();
                }
            }

            var queryGroupBy = query.OrderByDescending(x => x.PurchaseDate).GroupBy(x => new { x.CarNum, x.ServiceTypes }).Select(x => x.FirstOrDefault()).ToList();

            queryGroupBy = queryGroupBy.Where(x => x.IsNeedRemind == true && x.ExpireDate != null && x.ExpireDate?.AddDays(-x.RemindDeadline) <= DateTime.Now).ToList();

            return queryGroupBy.Count;

        }

        /// <summary>
        /// 一站式服务从业资格证入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopQualificationEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x =>!x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopQualificationEntity oneStopQualificationEntity = new();

            if(users != null)
            {
                oneStopQualificationEntity.Creator = users.RealName;
            }
            oneStopQualificationEntity.Init();
            oneStopQualificationEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopQualificationEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopQualificationEntity.Name = filters.Name;
            oneStopQualificationEntity.Amount = filters.Amount;
            oneStopQualificationEntity.BusinessTypes = filters.BusinessTypes;
            oneStopQualificationEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopQualificationEntity.EntryType = filters.EntryTypeName;
            oneStopQualificationEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopQualificationEntity.RemindDeadline = filters.RemindDeadline;
            oneStopQualificationEntity.Remarks = filters.Remarks;
            oneStopQualificationEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopQualificationEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopQualificationEntity.RecordedState = "已入账,未审核";
            oneStopQualificationEntity.DataSource = DataSourceType.PC;

            _context.OneStopQualification.Add(oneStopQualificationEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务从业资格证入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopQualificationEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            var oneStopQualificationEntity = await _context.OneStopQualification.Where(x=>!x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();
            if (oneStopQualificationEntity != null)
            {
                if (users != null)
                {
                    oneStopQualificationEntity.Updater = users.RealName;
                }
                oneStopQualificationEntity.UpdateTime = DateTime.Now;
                oneStopQualificationEntity.Name = filters.Name;
                oneStopQualificationEntity.Amount = filters.Amount;
                oneStopQualificationEntity.BusinessTypes = filters.BusinessTypes;
                oneStopQualificationEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopQualificationEntity.EntryType = filters.EntryTypeName;
                oneStopQualificationEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopQualificationEntity.RemindDeadline = filters.RemindDeadline;
                oneStopQualificationEntity.Remarks = filters.Remarks;
                oneStopQualificationEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopQualificationEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopQualificationEntity.RecordedState = "已入账,未审核";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查看一站式服务从业资格证入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopQualificationDto> SelectOneStopQualificationEntryDetail(string id)
        {
            OneStopQualificationDto oneStopQualificationDto = new();

            var oneStopQualification = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (oneStopQualification != null)
            {
                oneStopQualificationDto.Id = oneStopQualification.Id;
                oneStopQualificationDto.BelongsPerson = oneStopQualification.BelongsPerson;
                oneStopQualificationDto.BelongsPersonId = oneStopQualification.BelongsPersonId;
                oneStopQualificationDto.Name = oneStopQualification.Name;
                oneStopQualificationDto.Amount = oneStopQualification.Amount;
                oneStopQualificationDto.BusinessTypes = oneStopQualification.BusinessTypes;
                oneStopQualificationDto.PurchaseDateStr = oneStopQualification.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopQualificationDto.EntryTypeName = oneStopQualification.EntryType;
                oneStopQualificationDto.IsNeedRemindStr = oneStopQualification.IsNeedRemind == true ? "是" : "否";
                oneStopQualificationDto.RemindDeadline = oneStopQualification.RemindDeadline;
                oneStopQualificationDto.Remarks = oneStopQualification.Remarks;
                oneStopQualificationDto.RecordedState = oneStopQualification.RecordedState;
                oneStopQualificationDto.OaOperator = oneStopQualification.Creator;
                oneStopQualificationDto.RealityCollectionPeople = oneStopQualification.RealityCollectionPeople;
                oneStopQualificationDto.RealityCollectionPeopleId = oneStopQualificationDto.RealityCollectionPeopleId;
            }
            return oneStopQualificationDto;
        }

        /// <summary>
        /// 一站式服务保险入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopInSuranceEntity oneStopInSuranceEntity = new();
            if (users != null)
            {
                oneStopInSuranceEntity.Creator = users.RealName;
            }
            oneStopInSuranceEntity.Init();
            oneStopInSuranceEntity.CarType = filters.CarType;
            oneStopInSuranceEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopInSuranceEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopInSuranceEntity.CustomerUnit = filters.CustomerUnit;
            oneStopInSuranceEntity.InSuranceCompanyName = filters.InSuranceCompanyName;
            oneStopInSuranceEntity.CarNum = filters.CarNum;
            oneStopInSuranceEntity.TerminalID = filters.TerminalID;
            oneStopInSuranceEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopInSuranceEntity.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
            oneStopInSuranceEntity.InSuranceTypes = filters.InSuranceTypes;
            oneStopInSuranceEntity.InSuranceFees = filters.InSuranceFees;
            oneStopInSuranceEntity.CommissionOneState = filters.CommissionOneState;
            oneStopInSuranceEntity.CommissionOne = filters.CommissionOne;
            oneStopInSuranceEntity.CommissionOneRatio = filters.CommissionOneRatio;
            oneStopInSuranceEntity.CommissionTwoState = filters.CommissionTwoState;
            oneStopInSuranceEntity.CommissionTwo = filters.CommissionTwo;
            oneStopInSuranceEntity.CommissionTwoRatio = filters.CommissionTwoRatio;
            oneStopInSuranceEntity.ContactPerson = filters.ContactPerson;
            oneStopInSuranceEntity.ContactNumber = filters.ContactNumber;
            oneStopInSuranceEntity.EntryType = filters.EntryTypeName;
            oneStopInSuranceEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopInSuranceEntity.RemindDeadline = filters.RemindDeadline;
            oneStopInSuranceEntity.Remarks = filters.Remarks;
            oneStopInSuranceEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopInSuranceEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopInSuranceEntity.RecordedState = "已入账,未审核";
            oneStopInSuranceEntity.DataSource = DataSourceType.PC;

            _context.OneStopInSurance.Add(oneStopInSuranceEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查看一站式服务保险入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopInSuranceDto> SelectOneStopInSuranceEntryDetail(string id)
        {
            OneStopInSuranceDto oneStopInSuranceDto = new();

            var OneStopInSurance = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (OneStopInSurance != null)
            {
                oneStopInSuranceDto.Id = OneStopInSurance.Id;
                oneStopInSuranceDto.CarType = OneStopInSurance.CarType;
                oneStopInSuranceDto.BelongsPerson = OneStopInSurance.BelongsPerson;
                oneStopInSuranceDto.BelongsPersonId = OneStopInSurance.BelongsPersonId;
                oneStopInSuranceDto.CustomerUnit = OneStopInSurance.CustomerUnit;
                oneStopInSuranceDto.InSuranceCompanyName = OneStopInSurance.InSuranceCompanyName;
                oneStopInSuranceDto.CarNum = OneStopInSurance.CarNum;
                oneStopInSuranceDto.TerminalID = OneStopInSurance.TerminalID;
                oneStopInSuranceDto.PurchaseDateStr = OneStopInSurance.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopInSuranceDto.InSuranceExpireDateStr = OneStopInSurance.InSuranceExpireDate.ToString("yyyy-MM-dd");
                oneStopInSuranceDto.InSuranceTypes = OneStopInSurance.InSuranceTypes;
                oneStopInSuranceDto.InSuranceFees = OneStopInSurance.InSuranceFees;
                oneStopInSuranceDto.CommissionOneState = OneStopInSurance.CommissionOneState;
                oneStopInSuranceDto.CommissionOne = OneStopInSurance.CommissionOne;
                oneStopInSuranceDto.CommissionOneRatio = OneStopInSurance.CommissionOneRatio;
                oneStopInSuranceDto.CommissionTwoState = OneStopInSurance.CommissionTwoState;
                oneStopInSuranceDto.CommissionTwo = OneStopInSurance.CommissionTwo;
                oneStopInSuranceDto.CommissionTwoRatio = OneStopInSurance.CommissionTwoRatio;
                oneStopInSuranceDto.ContactPerson = OneStopInSurance.ContactPerson;
                oneStopInSuranceDto.ContactNumber = OneStopInSurance.ContactNumber;
                oneStopInSuranceDto.EntryTypeName = OneStopInSurance.EntryType;
                oneStopInSuranceDto.IsNeedRemindStr = OneStopInSurance.IsNeedRemind == true ? "是" : "否";
                oneStopInSuranceDto.RemindDeadline = OneStopInSurance.RemindDeadline;
                oneStopInSuranceDto.Remarks = OneStopInSurance.Remarks;
                oneStopInSuranceDto.RecordedState = OneStopInSurance.RecordedState;
                oneStopInSuranceDto.OaOperator = OneStopInSurance.Creator;
                oneStopInSuranceDto.RealityCollectionPeople = OneStopInSurance.RealityCollectionPeople;
                oneStopInSuranceDto.RealityCollectionPeopleId = OneStopInSurance.RealityCollectionPeopleId;
            }
            return oneStopInSuranceDto;
        }

        /// <summary>
        /// 一站式服务保险入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();
            var oneStopInSuranceEntity = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopInSuranceEntity != null)
            {
                if (users != null)
                {
                    oneStopInSuranceEntity.Updater = users.RealName;
                }
                oneStopInSuranceEntity.UpdateTime = DateTime.Now;
                oneStopInSuranceEntity.CarType = filters.CarType;
                oneStopInSuranceEntity.CustomerUnit = filters.CustomerUnit;
                oneStopInSuranceEntity.InSuranceCompanyName = filters.InSuranceCompanyName;
                oneStopInSuranceEntity.CarNum = filters.CarNum;
                oneStopInSuranceEntity.TerminalID = filters.TerminalID;
                oneStopInSuranceEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopInSuranceEntity.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
                oneStopInSuranceEntity.InSuranceFees = filters.InSuranceFees;
                oneStopInSuranceEntity.CommissionOneState = filters.CommissionOneState;
                oneStopInSuranceEntity.CommissionOne = filters.CommissionOne;
                oneStopInSuranceEntity.CommissionOneRatio = filters.CommissionOneRatio;
                oneStopInSuranceEntity.CommissionTwoState = filters.CommissionTwoState;
                oneStopInSuranceEntity.CommissionTwo = filters.CommissionTwo;
                oneStopInSuranceEntity.CommissionTwoRatio = filters.CommissionTwoRatio;
                oneStopInSuranceEntity.ContactPerson = filters.ContactPerson;
                oneStopInSuranceEntity.ContactNumber = filters.ContactNumber;
                oneStopInSuranceEntity.EntryType = filters.EntryTypeName;
                oneStopInSuranceEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopInSuranceEntity.RemindDeadline = filters.RemindDeadline;
                oneStopInSuranceEntity.Remarks = filters.Remarks;
                oneStopInSuranceEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopInSuranceEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopInSuranceEntity.RecordedState = "已入账,未审核";

            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务年检入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualDetectionEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopAnnualDetectionEntity oneStopAnnualDetectionEntity = new();
            if (users != null)
            {
                oneStopAnnualDetectionEntity.Creator = users.RealName;
            }
            oneStopAnnualDetectionEntity.Init();
            oneStopAnnualDetectionEntity.OneStopCarType = filters.OneStopCarType;
            oneStopAnnualDetectionEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopAnnualDetectionEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopAnnualDetectionEntity.CarNum = filters.CarNum;
            oneStopAnnualDetectionEntity.TerminalID = filters.TerminalID;
            oneStopAnnualDetectionEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopAnnualDetectionEntity.AnnualDetectionDate = filters.AnnualDetectionDate;
            oneStopAnnualDetectionEntity.ContactPerson = filters.ContactPerson;
            oneStopAnnualDetectionEntity.ContactNumber = filters.ContactNumber;
            oneStopAnnualDetectionEntity.DetectionStand = filters.DetectionStand;
            oneStopAnnualDetectionEntity.DetectionFees = filters.DetectionFees;
            oneStopAnnualDetectionEntity.EntryType = filters.EntryTypeName;
            oneStopAnnualDetectionEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopAnnualDetectionEntity.RemindDeadline = filters.RemindDeadline;
            oneStopAnnualDetectionEntity.Remarks = filters.Remarks;
            oneStopAnnualDetectionEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopAnnualDetectionEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopAnnualDetectionEntity.RecordedState = "已入账,未审核";
            oneStopAnnualDetectionEntity.DataSource = DataSourceType.PC;

            _context.OneStopAnnualDetection.Add(oneStopAnnualDetectionEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查看一站式服务年检入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopAnnualDetectionDto> SelectOneStopAnnualDetectionEntryDetail(string id)
        {
            OneStopAnnualDetectionDto oneStopAnnualDetectionDto = new();

            var oneStopAnnualDetection = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (oneStopAnnualDetection != null)
            {
                oneStopAnnualDetectionDto.Id = oneStopAnnualDetection.Id;
                oneStopAnnualDetectionDto.OneStopCarType = oneStopAnnualDetection.OneStopCarType;
                oneStopAnnualDetectionDto.BelongsPerson = oneStopAnnualDetection.BelongsPerson;
                oneStopAnnualDetectionDto.BelongsPersonId = oneStopAnnualDetection.BelongsPersonId;
                oneStopAnnualDetectionDto.CarNum = oneStopAnnualDetection.CarNum;
                oneStopAnnualDetectionDto.TerminalID = oneStopAnnualDetection.TerminalID;
                oneStopAnnualDetectionDto.PurchaseDateStr = oneStopAnnualDetection.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopAnnualDetectionDto.AnnualDetectionDateStr = oneStopAnnualDetection.AnnualDetectionDate.ToString("yyyy-MM-dd");
                oneStopAnnualDetectionDto.ContactPerson = oneStopAnnualDetection.ContactPerson;
                oneStopAnnualDetectionDto.ContactNumber = oneStopAnnualDetection.ContactNumber;
                oneStopAnnualDetectionDto.DetectionStand = oneStopAnnualDetection.DetectionStand;
                oneStopAnnualDetectionDto.DetectionFees = oneStopAnnualDetection.DetectionFees;
                oneStopAnnualDetectionDto.EntryTypeName = oneStopAnnualDetection.EntryType;
                oneStopAnnualDetectionDto.IsNeedRemindStr = oneStopAnnualDetection.IsNeedRemind == true ? "是" :"否";
                oneStopAnnualDetectionDto.RemindDeadline = oneStopAnnualDetection.RemindDeadline;
                oneStopAnnualDetectionDto.Remarks = oneStopAnnualDetection.Remarks;
                oneStopAnnualDetectionDto.RecordedState = oneStopAnnualDetection.RecordedState;
                oneStopAnnualDetectionDto.OaOperator = oneStopAnnualDetection.Creator;
                oneStopAnnualDetectionDto.RealityCollectionPeople = oneStopAnnualDetection.RealityCollectionPeople;
                oneStopAnnualDetectionDto.RealityCollectionPeopleId = oneStopAnnualDetection.RealityCollectionPeopleId;
            }
            return oneStopAnnualDetectionDto;
        }

        /// <summary>
        /// 一站式服务年检入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualDetectionEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();
            var oneStopAnnualDetectionEntity = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopAnnualDetectionEntity != null)
            {
                if (users != null)
                {
                    oneStopAnnualDetectionEntity.Updater = users.RealName;
                }
                oneStopAnnualDetectionEntity.UpdateTime = DateTime.Now;
                oneStopAnnualDetectionEntity.OneStopCarType = filters.OneStopCarType;
                oneStopAnnualDetectionEntity.CarNum = filters.CarNum;
                oneStopAnnualDetectionEntity.TerminalID = filters.TerminalID;
                oneStopAnnualDetectionEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopAnnualDetectionEntity.AnnualDetectionDate = filters.AnnualDetectionDate;
                oneStopAnnualDetectionEntity.ContactPerson = filters.ContactPerson;
                oneStopAnnualDetectionEntity.ContactNumber = filters.ContactNumber;
                oneStopAnnualDetectionEntity.DetectionStand = filters.DetectionStand;
                oneStopAnnualDetectionEntity.DetectionFees = filters.DetectionFees;
                oneStopAnnualDetectionEntity.EntryType = filters.EntryTypeName;
                oneStopAnnualDetectionEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopAnnualDetectionEntity.RemindDeadline = filters.RemindDeadline;
                oneStopAnnualDetectionEntity.Remarks = filters.Remarks;
                oneStopAnnualDetectionEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopAnnualDetectionEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopAnnualDetectionEntity.RecordedState = "已入账,未审核";

            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务工商营业执照入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopBusinessLicenseEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopBusinessLicenseEntity oneStopBusinessLicenseEntity = new();
            if (users != null)
            {
                oneStopBusinessLicenseEntity.Creator = users.RealName;
            }
            oneStopBusinessLicenseEntity.Init();
            oneStopBusinessLicenseEntity.CompanyName = filters.CompanyName;
            oneStopBusinessLicenseEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopBusinessLicenseEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopBusinessLicenseEntity.CarNum = filters.CarNum;
            oneStopBusinessLicenseEntity.TerminalID = filters.TerminalID;
            oneStopBusinessLicenseEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopBusinessLicenseEntity.Area = filters.Area;
            oneStopBusinessLicenseEntity.BusinessLicenseFees = filters.BusinessLicenseFees;
            oneStopBusinessLicenseEntity.EntryType = filters.EntryTypeName;
            oneStopBusinessLicenseEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopBusinessLicenseEntity.RemindDeadline = filters.RemindDeadline;
            oneStopBusinessLicenseEntity.Remarks = filters.Remarks;
            oneStopBusinessLicenseEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopBusinessLicenseEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopBusinessLicenseEntity.RecordedState = "已入账,未审核";
            oneStopBusinessLicenseEntity.DataSource = DataSourceType.PC;

            _context.OneStopBusinessLicense.Add(oneStopBusinessLicenseEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查看一站式服务工商营业执照入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopBusinessLicenseDto> SelectOneStopBusinessLicenseEntryDetail(string id)
        {
            OneStopBusinessLicenseDto oneStopBusinessLicenseDto = new();

            var oneStopBusinessLicense = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (oneStopBusinessLicense != null)
            {
                oneStopBusinessLicenseDto.Id = oneStopBusinessLicense.Id;
                oneStopBusinessLicenseDto.CompanyName = oneStopBusinessLicense.CompanyName;
                oneStopBusinessLicenseDto.BelongsPerson = oneStopBusinessLicense.BelongsPerson;
                oneStopBusinessLicenseDto.BelongsPersonId = oneStopBusinessLicense.BelongsPersonId;
                oneStopBusinessLicenseDto.CarNum = oneStopBusinessLicense.CarNum;
                oneStopBusinessLicenseDto.TerminalID = oneStopBusinessLicense.TerminalID;
                oneStopBusinessLicenseDto.PurchaseDateStr = oneStopBusinessLicense.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopBusinessLicenseDto.Area = oneStopBusinessLicense.Area;
                oneStopBusinessLicenseDto.BusinessLicenseFees = oneStopBusinessLicense.BusinessLicenseFees;
                oneStopBusinessLicenseDto.EntryTypeName = oneStopBusinessLicense.EntryType;
                oneStopBusinessLicenseDto.IsNeedRemindStr = oneStopBusinessLicense.IsNeedRemind == true ? "是" : "否";
                oneStopBusinessLicenseDto.RemindDeadline = oneStopBusinessLicense.RemindDeadline;
                oneStopBusinessLicenseDto.Remarks = oneStopBusinessLicense.Remarks;
                oneStopBusinessLicenseDto.RecordedState = oneStopBusinessLicense.RecordedState;
                oneStopBusinessLicenseDto.OaOperator = oneStopBusinessLicense.Creator;
                oneStopBusinessLicenseDto.RealityCollectionPeople = oneStopBusinessLicense.RealityCollectionPeople;
                oneStopBusinessLicenseDto.RealityCollectionPeopleId = oneStopBusinessLicense.RealityCollectionPeopleId;
            }

            return oneStopBusinessLicenseDto;
        }

        /// <summary>
        /// 一站式服务工商营业执照入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopBusinessLicenseEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();
            var oneStopBusinessLicenseEntity = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopBusinessLicenseEntity != null)
            {
                if (users != null)
                {
                    oneStopBusinessLicenseEntity.Updater = users.RealName;
                }
                oneStopBusinessLicenseEntity.UpdateTime = DateTime.Now;
                oneStopBusinessLicenseEntity.CompanyName = filters.CompanyName;
                oneStopBusinessLicenseEntity.CarNum = filters.CarNum;
                oneStopBusinessLicenseEntity.TerminalID = filters.TerminalID;
                oneStopBusinessLicenseEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopBusinessLicenseEntity.Area = filters.Area;
                oneStopBusinessLicenseEntity.BusinessLicenseFees = filters.BusinessLicenseFees;
                oneStopBusinessLicenseEntity.EntryType = filters.EntryTypeName;
                oneStopBusinessLicenseEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopBusinessLicenseEntity.RemindDeadline = filters.RemindDeadline;
                oneStopBusinessLicenseEntity.Remarks = filters.Remarks;
                oneStopBusinessLicenseEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopBusinessLicenseEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopBusinessLicenseEntity.RecordedState = "已入账,未审核";

            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务过户入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopTransferEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopTransferEntity oneStopTransferEntity = new();
            if (users != null)
            {
                oneStopTransferEntity.Creator = users.RealName;
            }
            oneStopTransferEntity.Init();
            oneStopTransferEntity.OneStopCarType = filters.OneStopCarType;
            oneStopTransferEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopTransferEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopTransferEntity.CarNum = filters.CarNum;
            oneStopTransferEntity.OldCarNum = filters.OldCarNum;
            oneStopTransferEntity.TerminalID = filters.TerminalID;
            oneStopTransferEntity.TransferTypes = filters.TransferTypes;
            oneStopTransferEntity.IngoingArea = filters.IngoingArea;
            oneStopTransferEntity.MoveOutArea = filters.MoveOutArea;
            oneStopTransferEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopTransferEntity.AnnualAuditDate = filters.AnnualAuditDate.Value;
            oneStopTransferEntity.ContactPerson = filters.ContactPerson;
            oneStopTransferEntity.ContactNumber = filters.ContactNumber;
            oneStopTransferEntity.TransferFees = filters.TransferFees;
            oneStopTransferEntity.EntryType = filters.EntryTypeName;
            oneStopTransferEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopTransferEntity.RemindDeadline = filters.RemindDeadline;
            oneStopTransferEntity.Remarks = filters.Remarks;
            oneStopTransferEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopTransferEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopTransferEntity.RecordedState = "已入账,未审核";
            oneStopTransferEntity.DataSource = DataSourceType.PC;

            _context.OneStopTransfer.Add(oneStopTransferEntity);

            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 查看一站式服务过户入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopTransferDto> SelectOneStopTransferEntryDetail(string id)
        {
            OneStopTransferDto oneStopTransferDto = new();

            var oneStopTransfer = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (oneStopTransfer != null)
            {
                oneStopTransferDto.Id = oneStopTransfer.Id;
                oneStopTransferDto.OneStopCarType = oneStopTransfer.OneStopCarType;
                oneStopTransferDto.BelongsPerson = oneStopTransfer.BelongsPerson;
                oneStopTransferDto.BelongsPersonId = oneStopTransfer.BelongsPersonId;
                oneStopTransferDto.CarNum = oneStopTransfer.CarNum;
                oneStopTransferDto.OldCarNum = oneStopTransfer.OldCarNum;
                oneStopTransferDto.TerminalID = oneStopTransfer.TerminalID;
                oneStopTransferDto.TransferTypes = oneStopTransfer.TransferTypes;
                oneStopTransferDto.IngoingArea = oneStopTransfer.IngoingArea;
                oneStopTransferDto.MoveOutArea = oneStopTransfer.MoveOutArea;
                oneStopTransferDto.PurchaseDateStr = oneStopTransfer.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopTransferDto.AnnualAuditDateStr = oneStopTransfer.AnnualAuditDate.ToString("yyyy-MM-dd");
                oneStopTransferDto.ContactPerson = oneStopTransfer.ContactPerson;
                oneStopTransferDto.ContactNumber = oneStopTransfer.ContactNumber;
                oneStopTransferDto.TransferFees = oneStopTransfer.TransferFees;
                oneStopTransferDto.EntryTypeName = oneStopTransfer.EntryType;
                oneStopTransferDto.IsNeedRemindStr = oneStopTransfer.IsNeedRemind == true ? "是" : "否";
                oneStopTransferDto.RemindDeadline = oneStopTransfer.RemindDeadline;
                oneStopTransferDto.Remarks = oneStopTransfer.Remarks;
                oneStopTransferDto.RecordedState = oneStopTransfer.RecordedState;
                oneStopTransferDto.OaOperator = oneStopTransfer.Creator;
                oneStopTransferDto.RealityCollectionPeople = oneStopTransfer.RealityCollectionPeople;
                oneStopTransferDto.RealityCollectionPeopleId = oneStopTransfer.RealityCollectionPeopleId;
            }

            return oneStopTransferDto;

        }

        /// <summary>
        /// 一站式服务过户入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopTransferEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();
            var oneStopTransferEntity = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopTransferEntity != null)
            {
                if (users != null)
                {
                    oneStopTransferEntity.Updater = users.RealName;
                }
                oneStopTransferEntity.UpdateTime = DateTime.Now;
                oneStopTransferEntity.OneStopCarType = filters.OneStopCarType;
                oneStopTransferEntity.CarNum = filters.CarNum;
                oneStopTransferEntity.OldCarNum = filters.OldCarNum;
                oneStopTransferEntity.TerminalID = filters.TerminalID;
                oneStopTransferEntity.TransferTypes = filters.TransferTypes;
                oneStopTransferEntity.IngoingArea = filters.IngoingArea;
                oneStopTransferEntity.MoveOutArea = filters.MoveOutArea;
                oneStopTransferEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopTransferEntity.AnnualAuditDate = filters.AnnualAuditDate.Value;
                oneStopTransferEntity.ContactPerson = filters.ContactPerson;
                oneStopTransferEntity.ContactNumber = filters.ContactNumber;
                oneStopTransferEntity.TransferFees = filters.TransferFees;
                oneStopTransferEntity.EntryType = filters.EntryTypeName;
                oneStopTransferEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopTransferEntity.RemindDeadline = filters.RemindDeadline;
                oneStopTransferEntity.Remarks = filters.Remarks;
                oneStopTransferEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopTransferEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopTransferEntity.RecordedState = "已入账,未审核";

            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务年审入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualAuditEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            OneStopAnnualAuditEntity oneStopAnnualAuditEntity = new();
            if (users != null)
            {
                oneStopAnnualAuditEntity.Creator = users.RealName;
            }
            oneStopAnnualAuditEntity.Init();
            oneStopAnnualAuditEntity.OneStopCarType = filters.OneStopCarType;
            oneStopAnnualAuditEntity.BelongsPerson = filters.BelongsPersonExt;
            oneStopAnnualAuditEntity.BelongsPersonId = filters.BelongsPersonId;
            oneStopAnnualAuditEntity.CarNum = filters.CarNum;
            oneStopAnnualAuditEntity.TerminalID = filters.TerminalID;
            oneStopAnnualAuditEntity.BusinessTypes = filters.BusinessTypes;
            oneStopAnnualAuditEntity.AnnualAuditFees = filters.AnnualAuditFees;
            oneStopAnnualAuditEntity.PurchaseDate = filters.PurchaseDate.Value;
            oneStopAnnualAuditEntity.AnnualAuditDate = filters.AnnualAuditDate.Value;
            oneStopAnnualAuditEntity.ContactPerson = filters.ContactPerson;
            oneStopAnnualAuditEntity.ContactNumber = filters.ContactNumber;
            oneStopAnnualAuditEntity.EntryType = filters.EntryTypeName;
            oneStopAnnualAuditEntity.IsNeedRemind = filters.IsNeedRemind == "是";
            oneStopAnnualAuditEntity.RemindDeadline = filters.RemindDeadline;
            oneStopAnnualAuditEntity.Remarks = filters.Remarks;
            oneStopAnnualAuditEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
            oneStopAnnualAuditEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            oneStopAnnualAuditEntity.RecordedState = "已入账,未审核";
            oneStopAnnualAuditEntity.DataSource = DataSourceType.PC;

            _context.OneStopAnnualAudit.Add(oneStopAnnualAuditEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查看一站式服务年审入账详情页面
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<OneStopAnnualAuditDto> SelectOneStopAnnualAuditEntryDetail(string id)
        {
            OneStopAnnualAuditDto oneStopAnnualAuditDto = new();
            var oneStopAnnualAudit = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();

            if (oneStopAnnualAudit != null)
            {
                oneStopAnnualAuditDto.Id = oneStopAnnualAudit.Id;
                oneStopAnnualAuditDto.OneStopCarType = oneStopAnnualAudit.OneStopCarType;
                oneStopAnnualAuditDto.BelongsPerson = oneStopAnnualAudit.BelongsPerson;
                oneStopAnnualAuditDto.BelongsPersonId = oneStopAnnualAudit.BelongsPersonId;
                oneStopAnnualAuditDto.CarNum = oneStopAnnualAudit.CarNum;
                oneStopAnnualAuditDto.TerminalID = oneStopAnnualAudit.TerminalID;
                oneStopAnnualAuditDto.BusinessTypes = oneStopAnnualAudit.BusinessTypes;
                oneStopAnnualAuditDto.AnnualAuditFees = oneStopAnnualAudit.AnnualAuditFees;
                oneStopAnnualAuditDto.PurchaseDateStr = oneStopAnnualAudit.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopAnnualAuditDto.AnnualAuditDateStr = oneStopAnnualAudit.AnnualAuditDate.ToString("yyyy-MM-dd");
                oneStopAnnualAuditDto.ContactPerson = oneStopAnnualAudit.ContactPerson;
                oneStopAnnualAuditDto.ContactNumber = oneStopAnnualAudit.ContactNumber;
                oneStopAnnualAuditDto.EntryTypeName = oneStopAnnualAudit.EntryType;
                oneStopAnnualAuditDto.IsNeedRemindStr = oneStopAnnualAudit.IsNeedRemind == true ? "是" : "否";
                oneStopAnnualAuditDto.RemindDeadline = oneStopAnnualAudit.RemindDeadline;
                oneStopAnnualAuditDto.Remarks = oneStopAnnualAudit.Remarks;
                oneStopAnnualAuditDto.RecordedState = oneStopAnnualAudit.RecordedState;
                oneStopAnnualAuditDto.OaOperator = oneStopAnnualAudit.Creator;
                oneStopAnnualAuditDto.RealityCollectionPeople = oneStopAnnualAudit.RealityCollectionPeople;
                oneStopAnnualAuditDto.RealityCollectionPeopleId = oneStopAnnualAudit.RealityCollectionPeopleId;
            }

            return oneStopAnnualAuditDto;
        }

        /// <summary>
        /// 一站式服务年审入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualAuditEntryEdit(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();
            var oneStopAnnualAuditEntity = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopAnnualAuditEntity != null)
            {
                if (users != null)
                {
                    oneStopAnnualAuditEntity.Updater = users.RealName;
                }
                oneStopAnnualAuditEntity.UpdateTime = DateTime.Now;
                oneStopAnnualAuditEntity.OneStopCarType = filters.OneStopCarType;
                oneStopAnnualAuditEntity.CarNum = filters.CarNum;
                oneStopAnnualAuditEntity.TerminalID = filters.TerminalID;
                oneStopAnnualAuditEntity.BusinessTypes = filters.BusinessTypes;
                oneStopAnnualAuditEntity.AnnualAuditFees = filters.AnnualAuditFees;
                oneStopAnnualAuditEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopAnnualAuditEntity.AnnualAuditDate = filters.AnnualAuditDate.Value;
                oneStopAnnualAuditEntity.ContactPerson = filters.ContactPerson;
                oneStopAnnualAuditEntity.ContactNumber = filters.ContactNumber;
                oneStopAnnualAuditEntity.EntryType = filters.EntryTypeName;
                oneStopAnnualAuditEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopAnnualAuditEntity.RemindDeadline = filters.RemindDeadline;
                oneStopAnnualAuditEntity.Remarks = filters.Remarks;
                oneStopAnnualAuditEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopAnnualAuditEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopAnnualAuditEntity.RecordedState = "已入账,未审核";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务保险批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceBatchEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            List<OneStopInSuranceEntity> oneStopInSuranceEntityList = new();

            var batchRecordedId = Guid.NewGuid().ToString("N");

            foreach (var item in filters.CarMessageArray)
            {
                OneStopInSuranceEntity oneStopInSuranceEntity = new();

                oneStopInSuranceEntity.Init();
                if (users != null)
                {
                    oneStopInSuranceEntity.Creator = users.RealName;
                }
                oneStopInSuranceEntity.CarType = filters.CarType;
                oneStopInSuranceEntity.BelongsPerson = filters.BelongsPersonExt;
                oneStopInSuranceEntity.BelongsPersonId = filters.BelongsPersonId;
                oneStopInSuranceEntity.CustomerUnit = filters.CustomerUnit;
                oneStopInSuranceEntity.InSuranceCompanyName = filters.InSuranceCompanyName;
                oneStopInSuranceEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopInSuranceEntity.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
                oneStopInSuranceEntity.InSuranceTypes = filters.InSuranceTypes;
                oneStopInSuranceEntity.CommissionOneState = filters.CommissionOneState;
                oneStopInSuranceEntity.CommissionOneRatio = filters.CommissionOneRatio;
                oneStopInSuranceEntity.CommissionTwoState = filters.CommissionTwoState;
                oneStopInSuranceEntity.CommissionTwoRatio = filters.CommissionTwoRatio;
                oneStopInSuranceEntity.ContactPerson = filters.ContactPerson;
                oneStopInSuranceEntity.ContactNumber = filters.ContactNumber;
                oneStopInSuranceEntity.EntryType = filters.EntryTypeName;
                oneStopInSuranceEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopInSuranceEntity.RemindDeadline = filters.RemindDeadline;
                oneStopInSuranceEntity.Remarks = filters.Remarks;
                oneStopInSuranceEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopInSuranceEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopInSuranceEntity.RecordedState = "已入账,未审核";
                oneStopInSuranceEntity.DataSource = DataSourceType.PC;
                oneStopInSuranceEntity.BatchRecordedId = batchRecordedId;

                var carMessageArray = item.Split(",");
                oneStopInSuranceEntity.CarNum = carMessageArray[0];
                oneStopInSuranceEntity.TerminalID = carMessageArray[1];
                oneStopInSuranceEntity.InSuranceFees = decimal.Parse(carMessageArray[2]);
                oneStopInSuranceEntity.CommissionOne = decimal.Parse(carMessageArray[3]);
                oneStopInSuranceEntity.CommissionTwo = decimal.Parse(carMessageArray[4]);

                oneStopInSuranceEntityList.Add(oneStopInSuranceEntity);
            }

            _context.OneStopInSurance.AddRange(oneStopInSuranceEntityList);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务年审批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualAuditBatchEntry(OneStopFilters filters)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == filters.UserId).FirstOrDefaultAsync();

            //将前端传过来的车牌号字符串处理，在每个中文前面加一个逗号
            var carNumStr = filters.CarNum;
            var j = 0;//用于在给车牌号字符串添加逗号时将坐标往后移动一位
            for (var i = 1; i < filters.CarNum.Length; i++)
            {
                var str = filters.CarNum.Substring(i,1);
                if (System.Text.RegularExpressions.Regex.IsMatch(str, @"[\u4e00-\u9fbb]") &&  str != "挂")
                {
                    carNumStr = carNumStr.Insert(i+j, ",");
                    j++;
                }
            }

            var carNumArray = carNumStr.Split(",");
            var batchRecordedId = Guid.NewGuid().ToString("N");
            var annualAuditFees = filters.AnnualAuditFees/ carNumArray.Length;

            List<OneStopAnnualAuditEntity> oneStopAnnualAuditEntityList = new();


            foreach (var item in carNumArray)
            {
                OneStopAnnualAuditEntity oneStopAnnualAuditEntity = new();
                if (users != null)
                {
                    oneStopAnnualAuditEntity.Creator = users.RealName;
                }
                oneStopAnnualAuditEntity.Init();
                oneStopAnnualAuditEntity.OneStopCarType = filters.OneStopCarType;
                oneStopAnnualAuditEntity.BelongsPerson = filters.BelongsPersonExt;
                oneStopAnnualAuditEntity.BelongsPersonId = filters.BelongsPersonId;
                oneStopAnnualAuditEntity.CarNum = item;
                oneStopAnnualAuditEntity.BusinessTypes = filters.BusinessTypes;
                oneStopAnnualAuditEntity.AnnualAuditFees = annualAuditFees;
                oneStopAnnualAuditEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopAnnualAuditEntity.AnnualAuditDate = filters.AnnualAuditDate.Value;
                oneStopAnnualAuditEntity.ContactPerson = filters.ContactPerson;
                oneStopAnnualAuditEntity.ContactNumber = filters.ContactNumber;
                oneStopAnnualAuditEntity.EntryType = filters.EntryTypeName;
                oneStopAnnualAuditEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopAnnualAuditEntity.RemindDeadline = filters.RemindDeadline;
                oneStopAnnualAuditEntity.Remarks = filters.Remarks;
                oneStopAnnualAuditEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopAnnualAuditEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                oneStopAnnualAuditEntity.RecordedState = "已入账,未审核";
                oneStopAnnualAuditEntity.DataSource = DataSourceType.PC;
                oneStopAnnualAuditEntity.BatchRecordedId = batchRecordedId;

                oneStopAnnualAuditEntityList.Add(oneStopAnnualAuditEntity);
            }

            _context.OneStopAnnualAudit.AddRange(oneStopAnnualAuditEntityList);

            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 一站式删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="serviceTypes">服务类型</param>
        /// <param name="userId">操作人id</param>
        /// <returns></returns>
        public async Task<bool> OneStopDelete(string id, string serviceTypes, string userId)
        {
            var users = await _context.Users.Where(x => !x.IsDeleted && x.Id == userId).FirstOrDefaultAsync();

            if (serviceTypes == "从业资格证")
            {
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if(query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            else if (serviceTypes == "保险")
            {
                var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            else if (serviceTypes == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            else if (serviceTypes == "年检")
            {
                var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            else if (serviceTypes == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            else if (serviceTypes == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    if (users != null)
                    {
                        query.Updater = users.RealName;
                    }
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private async Task<List<OneStopDto>> QueryFilterData(OneStopFilters filters)
        {
            var query = await GetOneStopDto();

            var isWhyuUsers = false;//是否王慧英账号
            var isZlmUsers = false;//是否周兰妹账号

            //判断当前登录的用户是否是王慧英，是的话可以查看所有数据
            var whyuUsers = await _context.Users.Where(x => x.RealName == "王慧英").FirstOrDefaultAsync();
            if (whyuUsers != null && whyuUsers.Id == filters.UserId)
            {
                isWhyuUsers = true;
            }

            //判断当前登录的用户是否是王慧英，是的话可以查看所有数据
            var zlmUsers = await _context.Users.Where(x => x.RealName == "周兰妹").FirstOrDefaultAsync();
            if (zlmUsers != null && zlmUsers.Id == filters.UserId)
            {
                isZlmUsers = true;
            }

            //查询当前小组的数据
            if (!isWhyuUsers && filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                //屏蔽掉王慧英的数据
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId) && item.BelongsPersonId != whyuUsers.Id).ToList();

                if (!isZlmUsers) { //如果不是周兰妹账号则屏蔽掉周兰妹数据(但王慧英账号可以看到全部)
                    query = query.Where(item => item.BelongsPersonId != zlmUsers.Id).ToList();
                }
            }

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum)).ToList();
            }
            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType.Contains(filters.EntryType)).ToList();
            }
            if (filters.BelongsPersonId.IsNotBlank())
            {
                query = query.Where(x => x.BelongsPersonId == filters.BelongsPersonId).ToList();
            }
            if (filters.EntryPersonId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.EntryPersonId);
                if (user != null)
                {
                    query = query.Where(x => x.EntryPerson == user.RealName).ToList();
                }
            }
            if (filters.StartPurchaseDate != null)
            {
                query = query.Where(x => x.PurchaseDate >= filters.StartPurchaseDate).ToList();
            }
            if (filters.EndPurchaseDate != null)
            {
                query = query.Where(x => x.PurchaseDate <= filters.EndPurchaseDate).ToList();
            }
            if (filters.StartExpireDate != null)
            {
                query = query.Where(x => x.ExpireDate >= filters.StartExpireDate).ToList();
            }
            if (filters.EndExpireDate != null)
            {
                query = query.Where(x => x.ExpireDate <= filters.EndExpireDate).ToList();
            }
            if (filters.ServiceTypes.IsNotBlank() && filters.ServiceTypes != "全部")
            {
                query = query.Where(x => x.ServiceTypes == filters.ServiceTypes).ToList();
            }
            if (filters.RecordedState.IsNotBlank() && filters.RecordedState != "全部")
            {
                query = query.Where(x => x.RecordedState == filters.RecordedState).ToList();
            }
            if (filters.WillExpire == "true")
            {
                query = query.OrderByDescending(x => x.PurchaseDate).GroupBy(x => new { x.CarNum, x.ServiceTypes }).Select(x => x.FirstOrDefault()).ToList();
                query = query.Where(x =>x.IsNeedRemind == true && x.ExpireDate !=null && x.ExpireDate?.AddDays(-x.RemindDeadline) <= DateTime.Now).ToList();
            }
            return query;
        }

        /// <summary>
        /// 查询一站式六个表的数据，并将数据进行合并
        /// </summary>
        /// <returns></returns>
        public async Task<List<OneStopDto>> GetOneStopDto()
        {
            var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopInSuranceList = await _context.OneStopInSurance.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted).ToListAsync();

            var oneStopAnnualAuditList = queryOneStopAnnualAuditList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                EntryType = x.EntryType,
                ServiceTypes = "年审",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.AnnualAuditDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.AnnualAuditFees,
                Money = x.AnnualAuditFees,
                EntryAuditStateRemarks =x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            var oneStopAnnualDetectionList = queryOneStopAnnualDetectionList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                EntryType = x.EntryType,
                ServiceTypes = "年检",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.AnnualDetectionDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.DetectionFees,
                Money = x.DetectionFees,
                EntryAuditStateRemarks =x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            var oneStopBusinessLicenseList = queryOneStopBusinessLicenseList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                EntryType = x.EntryType,
                ServiceTypes = "工商营业执照",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = null,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.BusinessLicenseFees,
                Money = x.BusinessLicenseFees,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            var oneStopInSuranceList = queryOneStopInSuranceList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                EntryType = x.EntryType,
                ServiceTypes = "保险",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.InSuranceExpireDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.CommissionOne - x.CommissionTwo,
                Money = x.InSuranceFees,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            var oneStopQualificationList = queryOneStopQualificationList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.Name,
                EntryType = x.EntryType,
                ServiceTypes = "从业资格证",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = null,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.Amount,
                Money = x.Amount,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            var oneStopTransferList = queryOneStopTransferList.Select(x => new OneStopDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                EntryType = x.EntryType,
                ServiceTypes = "过户",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.AnnualAuditDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryMoney = x.TransferFees,
                Money = x.TransferFees,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            //将一站式服务的表合并起来
            var query = oneStopAnnualDetectionList.Concat(oneStopAnnualAuditList).ToList();
            query = query.Concat(oneStopBusinessLicenseList).ToList();
            query = query.Concat(oneStopInSuranceList).ToList();
            query = query.Concat(oneStopQualificationList).ToList();
            query = query.Concat(oneStopTransferList).ToList();

            return query;
        }

        /// <summary>
        /// 根据类型获取数据列表(车牌号或者车载号)
        /// </summary>
        /// <param name="typeGroupCode">类型</param>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        public async Task<List<TypeDto>> GetTypeListWithTypeCode(string typeGroupCode, string typeGroupName)
        {
            var BasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted).Select(x=>new { x.CarNum,x.TerminalID}).ToListAsync();

            List<string> typeGroupCodeList = new();

            if (typeGroupCode == "CarNum")
            {
                typeGroupCodeList = BasicInformationList.Select(x => x.CarNum).ToList();
            }
            else if (typeGroupCode == "TerminalID")
            {
                typeGroupCodeList = BasicInformationList.Where(x=>x.TerminalID.IsNotBlank()).Select(x => x.TerminalID).ToList();
            }

            if (typeGroupName.IsNotBlank())
            {
                typeGroupCodeList = typeGroupCodeList.Where(x=>x.Contains(typeGroupName)).ToList();
            }

            List<TypeDto> typeDtoLsit = new();
            var i = 0;
            foreach(var item in typeGroupCodeList)
            {
                TypeDto typeDto = new();
                typeDto.TypeCode = i.ToString();
                typeDto.TypeName = item;

                typeDtoLsit.Add(typeDto);
                if (i > 18)
                {
                    break;
                }
           
                i++;
            }

            return typeDtoLsit;
        }

        /// <summary>
        /// 一站式审核
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        public async Task<bool> AuditAsync(string id, string feeType, string updater)
        {
            var updateTime = DateTime.Now;
            var recordedState = "已审核";
            var entryAuditStateRemarks = "该笔单于" + string.Format("{0:g}", updateTime) + "由" + updater + "已审核";

            return await AuditAndCancelAuditAndBouncedExplain(id, feeType, recordedState, entryAuditStateRemarks, updater, updateTime);
        }

        /// <summary>
        /// 一站式取消审核
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        public async Task<bool> CancelAuditAsync(string id, string feeType, string updater)
        {
            var updateTime = DateTime.Now;
            var recordedState = "已入账,未审核";
            var entryAuditStateRemarks = "该笔单于" + string.Format("{0:g}", updateTime) + "由" + updater + "取消审核";

            return await AuditAndCancelAuditAndBouncedExplain(id, feeType, recordedState, entryAuditStateRemarks, updater, updateTime);
        }

        /// <summary>
        /// 一站式退回
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        public async Task<bool> BouncedExplainAsync(string id, string feeType, string auditStateRemarks, string updater)
        {
            var updateTime = DateTime.Now;
            var recordedState = "退回";
            var entryAuditStateRemarks ="退回理由："+ auditStateRemarks+ "，该笔单于" + string.Format("{0:g}", updateTime) + "由" + updater + "退回";

            return await AuditAndCancelAuditAndBouncedExplain(id, feeType, recordedState, entryAuditStateRemarks, updater, updateTime);
        }

        /// <summary>
        /// 一站式审核，取消审核，退回操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="recordedState">审核状态</param>
        /// <param name="entryAuditStateRemarks">审核状态说明</param>
        /// <param name="updater">操作人</param>
        /// <param name="updater">操作时间</param>
        /// <returns></returns>
        public async Task<bool> AuditAndCancelAuditAndBouncedExplain(string id, string feeType,string recordedState, string entryAuditStateRemarks, string updater, DateTime updateTime)
        {
            if (feeType == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null && query.BatchRecordedId == null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
                else if (query != null && query.BatchRecordedId != null) //批量入账
                {
                    var queryList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.BatchRecordedId == query.BatchRecordedId).ToListAsync();
                    foreach (var item in queryList)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
            }
            else if (feeType == "年检")
            {
                var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "保险")
            {
                var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null  && query.BatchRecordedId == null) //单条入账数据
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
                else if(query != null && query.BatchRecordedId != null) //批量入账
                {
                    var queryList = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.BatchRecordedId == query.BatchRecordedId).ToListAsync();
                    foreach(var item in queryList)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
            }
            else if (feeType == "从业资格证")
            {
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查询批量重新入账选择数据是否相同
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="serviceTypes"></param>
        /// <returns></returns>
        public async Task<bool> GetSelectIsTypeEqualAsync(string[] ids, string serviceTypes)
        {
            var isBool = true;
            if(serviceTypes == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }
            else if (serviceTypes == "年检")
            {
                var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }
            else if (serviceTypes == "保险")
            {
                var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }
            else if (serviceTypes == "从业资格证")
            {
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }
            else if (serviceTypes == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }
            else if (serviceTypes == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();
                isBool = query.Count == ids.Length;
            }

            return isBool;
        }

        /// <summary>
        /// 保险批量重新入账页面
        /// </summary>
        /// <param name="ids">数组id字符串</param>
        /// <returns></returns>
        public async Task<OneStopInSuranceDto> OneStopInSuranceEntryBatchEditAsync(string ids)
        {
            var idArray = ids.Split(",");
            var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
            OneStopInSuranceDto oneStopInSuranceDto = new();
            oneStopInSuranceDto.Ids = idArray;
            oneStopInSuranceDto.CarNum = query.Select(x=>x.CarNum).ToArray().Join(",");

            return oneStopInSuranceDto;
        }

        /// <summary>
        /// 保险批量重新入账操作
        /// </summary>
        /// <param name="filters">前端修改参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceEntryBatchEditOperate(OneStopFilters filters)
        {
            var idArray = filters.Ids.Split(",");
            var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
            var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.UserId);
            foreach (var item in query)
            {
                if (filters.BelongsPersonExt.IsNotBlank())
                {
                    item.BelongsPerson = filters.BelongsPersonExt;
                    item.BelongsPersonId = filters.BelongsPersonId;
                }
                if (filters.CustomerUnit.IsNotBlank())
                {
                    item.CustomerUnit = filters.CustomerUnit;
                }
                if (filters.InSuranceCompanyName.IsNotBlank())
                {
                    item.InSuranceCompanyName = filters.InSuranceCompanyName;
                }
                if (filters.PurchaseDate != null)
                {
                    item.PurchaseDate = filters.PurchaseDate.Value;
                }
                if (filters.InSuranceExpireDate != null)
                {
                    item.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
                }
                if (filters.ContactPerson.IsNotBlank())
                {
                    item.ContactPerson = filters.ContactPerson;
                }
                if (filters.ContactNumber.IsNotBlank())
                {
                    item.ContactNumber = filters.ContactNumber;
                }
                if (filters.EntryTypeName.IsNotBlank())
                {
                    item.EntryType = filters.EntryTypeName;
                }
                if (filters.RealityCollectionPeopleExt.IsNotBlank())
                {
                    item.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                    item.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                }
                if (filters.Remarks.IsNotBlank())
                {
                    item.Remarks = item.Remarks.IsNotBlank() ? item.Remarks + "," + filters.Remarks : filters.Remarks;
                }
                if(queryUser != null)
                {
                    item.Updater = queryUser.RealName;
                }
                item.UpdateTime = DateTime.Now;
                item.RecordedState = "已入账,未审核";
            }
            return await _context.SaveChangesAsync() > 0;
        }

        ///<summary>
        /// 年审批量重新入账页面
        /// </summary>
        /// <param name="ids">数组id字符串</param>
        /// <returns></returns>
        public async Task<OneStopAnnualAuditDto> OneStopAnnualAuditEntryBatchEditAsync(string ids)
        {
            var idArray = ids.Split(",");
            var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
            OneStopAnnualAuditDto oneStopAnnualAuditDto = new();
            oneStopAnnualAuditDto.Ids = idArray;
            oneStopAnnualAuditDto.CarNum = query.Select(x => x.CarNum).ToArray().Join(",");

            return oneStopAnnualAuditDto;
        }

        /// <summary>
        /// 年审批量重新入账操作
        /// </summary>
        /// <param name="filters">前端修改参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualAuditEntryBatchEditOperate(OneStopFilters filters)
        {
            var idArray = filters.Ids.Split(",");
            var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
            var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.UserId);
            foreach (var item in query)
            {
                if (filters.BelongsPersonExt.IsNotBlank())
                {
                    item.BelongsPerson = filters.BelongsPersonExt;
                    item.BelongsPersonId = filters.BelongsPersonId;
                }
                if (filters.OneStopCarType.IsNotBlank())
                {
                    item.OneStopCarType = filters.OneStopCarType;
                }
                if (filters.ContactPerson.IsNotBlank())
                {
                    item.ContactPerson = filters.ContactPerson;
                }
                if (filters.ContactNumber.IsNotBlank())
                {
                    item.ContactNumber = filters.ContactNumber;
                }
                if (filters.AnnualAuditDate != null)
                {
                    item.AnnualAuditDate = filters.AnnualAuditDate.Value;
                }
                if (filters.PurchaseDate != null)
                {
                    item.PurchaseDate = filters.PurchaseDate.Value;
                }
                if (filters.EntryTypeName.IsNotBlank())
                {
                    item.EntryType = filters.EntryTypeName;
                }
                if (filters.RealityCollectionPeopleExt.IsNotBlank())
                {
                    item.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                    item.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                }
                if (filters.Remarks.IsNotBlank())
                {
                    item.Remarks = item.Remarks.IsNotBlank() ? item.Remarks + "," + filters.Remarks : filters.Remarks;
                }
                item.UpdateTime = DateTime.Now;
                item.RecordedState = "已入账,未审核";
            }
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
