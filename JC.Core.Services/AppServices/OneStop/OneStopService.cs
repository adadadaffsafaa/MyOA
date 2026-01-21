using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OneStop;
using JC.Core.Interfaces.ExceptionHandling;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.DingTalk;
using Microsoft.Extensions.Options;

namespace JC.Core.Services.AppServices.OneStop
{
    public class OneStopService : IOneStopService
    {
        private readonly MySQLContext _context;
        private readonly IExceptionHandlerService _exceptionHandlerService;
        private readonly IDingTalkService _dingTalkService;
        private readonly DingTalkSetting _dingTalkSetting;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="exceptionHandlerService"></param>
        public OneStopService(MySQLContext context, IExceptionHandlerService exceptionHandlerService, IDingTalkService dingTalkService, IOptionsSnapshot<DingTalkSetting> opt)
        {
            _context = context;
            _exceptionHandlerService = exceptionHandlerService;
            _dingTalkService = dingTalkService;
            _dingTalkSetting = opt.Value;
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
                totalMoney = queryOneStopDto.Sum(x => x.EntryMoney);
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

            //查询当前小组的数据
            if (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId)).ToList();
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

            OneStopQualificationEntity oneStopQualificationEntity = new();

            oneStopQualificationEntity.Creator = filters.UserName;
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

            var oneStopQualificationEntity = await _context.OneStopQualification.Where(x=>!x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();
            if (oneStopQualificationEntity != null)
            {
                oneStopQualificationEntity.Updater = filters.UserName;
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
        /// 一站式服务年检入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> OneStopAnnualDetectionEntry(OneStopFilters filters)
        {
            OneStopAnnualDetectionEntity oneStopAnnualDetectionEntity = new();
            oneStopAnnualDetectionEntity.Creator = filters.UserName;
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
            var oneStopAnnualDetectionEntity = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopAnnualDetectionEntity != null)
            {
                oneStopAnnualDetectionEntity.Updater = filters.UserName;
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
            OneStopBusinessLicenseEntity oneStopBusinessLicenseEntity = new();
            oneStopBusinessLicenseEntity.Creator = filters.UserName;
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
            var oneStopBusinessLicenseEntity = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopBusinessLicenseEntity != null)
            {
                oneStopBusinessLicenseEntity.Updater = filters.UserName;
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

            OneStopTransferEntity oneStopTransferEntity = new();
            oneStopTransferEntity.Creator = filters.UserName;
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
            var oneStopTransferEntity = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == filters.Id).FirstOrDefaultAsync();

            if (oneStopTransferEntity != null)
            {
                oneStopTransferEntity.Updater = filters.UserName;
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

            OneStopAnnualAuditEntity oneStopAnnualAuditEntity = new();
            oneStopAnnualAuditEntity.Creator = filters.UserName;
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
            oneStopAnnualAuditEntity.BatchRecordedId = Guid.NewGuid().ToString("N");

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
                var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.BatchRecordedId == oneStopAnnualAudit.BatchRecordedId).ToArrayAsync();
                var queryOneStopAnnualAudit = queryOneStopAnnualAuditList.GroupBy(x => x.BatchRecordedId).Select(x => x.FirstOrDefault()).FirstOrDefault();

                oneStopAnnualAuditDto.Id = queryOneStopAnnualAudit.Id;
                oneStopAnnualAuditDto.OneStopCarType = queryOneStopAnnualAudit.OneStopCarType;
                oneStopAnnualAuditDto.BelongsPerson = queryOneStopAnnualAudit.BelongsPerson;
                oneStopAnnualAuditDto.BelongsPersonId = queryOneStopAnnualAudit.BelongsPersonId;
                oneStopAnnualAuditDto.CarNum = queryOneStopAnnualAuditList.Select(x=>x.CarNum).Join(",");
                oneStopAnnualAuditDto.TerminalID = queryOneStopAnnualAuditList.Select(x => x.TerminalID).Join(",");
                oneStopAnnualAuditDto.BusinessTypes = queryOneStopAnnualAudit.BusinessTypes;
                oneStopAnnualAuditDto.AnnualAuditFees = queryOneStopAnnualAuditList.Sum(x=>x.AnnualAuditFees);
                oneStopAnnualAuditDto.PurchaseDateStr = queryOneStopAnnualAudit.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopAnnualAuditDto.AnnualAuditDateStr = queryOneStopAnnualAudit.AnnualAuditDate.ToString("yyyy-MM-dd");
                oneStopAnnualAuditDto.ContactPerson = queryOneStopAnnualAudit.ContactPerson;
                oneStopAnnualAuditDto.ContactNumber = queryOneStopAnnualAudit.ContactNumber;
                oneStopAnnualAuditDto.EntryTypeName = queryOneStopAnnualAudit.EntryType;
                oneStopAnnualAuditDto.IsNeedRemindStr = queryOneStopAnnualAudit.IsNeedRemind == true ? "是" : "否";
                oneStopAnnualAuditDto.RemindDeadline = queryOneStopAnnualAudit.RemindDeadline;
                oneStopAnnualAuditDto.Remarks = queryOneStopAnnualAudit.Remarks;
                oneStopAnnualAuditDto.RecordedState = queryOneStopAnnualAudit.RecordedState;
                oneStopAnnualAuditDto.OaOperator = queryOneStopAnnualAudit.Creator;
                oneStopAnnualAuditDto.RealityCollectionPeople = queryOneStopAnnualAudit.RealityCollectionPeople;
                oneStopAnnualAuditDto.RealityCollectionPeopleId = queryOneStopAnnualAudit.RealityCollectionPeopleId;
                oneStopAnnualAuditDto.BatchRecordedId = queryOneStopAnnualAudit.BatchRecordedId;
            }

            return oneStopAnnualAuditDto;
        }

        /// <summary>
        /// 一站式服务年审入账重新入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<string> OneStopAnnualAuditEntryEdit(OneStopFilters filters)
        {
            var isbool = true;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.BatchRecordedId == filters.BatchRecordedId).ToListAsync();

                //将前端传过来的车牌号字符串处理，在每个中文前面加一个逗号
                var carNumStr = filters.CarNum;
                var j = 0;//用于在给车牌号字符串添加逗号时将坐标往后移动一位
                for (var i = 1; i < filters.CarNum.Length; i++)
                {
                    var str = filters.CarNum.Substring(i, 1);
                    if (System.Text.RegularExpressions.Regex.IsMatch(str, @"[\u4e00-\u9fbb]") && str != "挂")
                    {
                        carNumStr = carNumStr.Insert(i + j, ",");
                        j++;
                    }
                }

                var carNumArray = carNumStr.Split(",");
                //判断是否存在重复车牌号数据
                if (carNumArray.GroupBy(i => i).Any(g => g.Count() > 1))
                {
                    string isCheckString = "";
                    var query = carNumArray.GroupBy(i => i).Where(g => g.Count() > 1).Select(x => x.First()).ToList();
                    foreach (var item in query)
                    {
                        isCheckString += item + "车牌号存在多个\n";
                    }
                    isCheckString += "请检查好车牌号再重新入账";

                    return isCheckString;
                }

                var annualAuditFees = filters.AnnualAuditFees / carNumArray.Length;

                List<OneStopAnnualAuditEntity> addList = new();//用于存储要新增的数据
                var queryOneStopAnnualAudit = queryOneStopAnnualAuditList.FirstOrDefault();

                foreach (var carNum in carNumArray)
                {
                    var oneStopAnnualAuditEntity = queryOneStopAnnualAuditList.FirstOrDefault(x => x.CarNum == carNum);
                    if (oneStopAnnualAuditEntity != null)
                    {
                        oneStopAnnualAuditEntity.Updater = filters.UserName;
                        oneStopAnnualAuditEntity.UpdateTime = DateTime.Now;
                        oneStopAnnualAuditEntity.OneStopCarType = filters.OneStopCarType;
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
                    }
                    else
                    {
                        addList.Add(GetAddOneStopAnnualAuditEntity(filters, carNum, annualAuditFees, queryOneStopAnnualAudit));
                    }
                }

                await _context.OneStopAnnualAudit.AddRangeAsync(addList);

                //查询出数据库里不存在前端车牌数组的数据（既为删除的）
                var queryDelOneStopAnnualAuditList = queryOneStopAnnualAuditList.Where(x => !carNumArray.Contains(x.CarNum)).ToList();
                foreach (var item in queryDelOneStopAnnualAuditList)
                {
                    item.Updater = filters.UserName;
                    item.UpdateTime = DateTime.Now;
                    item.IsDeleted = true;
                }
                isbool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            if (isbool)
            {
                return "编辑成功";
            }
            else
            {
                return "编辑失败";
            }
        }

        /// <summary>
        /// 返回要添加的年审数据
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="carNum">车牌号</param>
        /// <param name="annualAuditFees">年审费</param>
        /// <param name="batchRecordedId">批量入账id</param>
        /// <returns></returns>
        private static OneStopAnnualAuditEntity GetAddOneStopAnnualAuditEntity(OneStopFilters filters, string carNum, decimal annualAuditFees, OneStopAnnualAuditEntity queryOneStopAnnualAudit)
        {
            OneStopAnnualAuditEntity oneStopAnnualAuditEntity = new();
            oneStopAnnualAuditEntity.Creator = filters.UserName;
            oneStopAnnualAuditEntity.Init();
            oneStopAnnualAuditEntity.OneStopCarType = filters.OneStopCarType;
            oneStopAnnualAuditEntity.BelongsPerson = queryOneStopAnnualAudit.BelongsPerson;
            oneStopAnnualAuditEntity.BelongsPersonId = queryOneStopAnnualAudit.BelongsPersonId;
            oneStopAnnualAuditEntity.CarNum = carNum;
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
            oneStopAnnualAuditEntity.BatchRecordedId = queryOneStopAnnualAudit.BatchRecordedId;

            return oneStopAnnualAuditEntity;
        }

        /// <summary>
        /// 一站式服务年审批量入账操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<string> OneStopAnnualAuditBatchEntry(OneStopFilters filters)
        {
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
            //判断是否存在重复车牌号数据
            if (carNumArray.GroupBy(i => i).Any(g => g.Count() > 1))
            {
                string isCheckString = "";
                var query = carNumArray.GroupBy(i => i).Where(g => g.Count() > 1).Select(x => x.First()).ToList();
                foreach (var item in query)
                {
                    isCheckString += item + "车牌号存在多个\n";
                }
                isCheckString += "请检查好车牌号再重新入账";

                return isCheckString;
            }

            var batchRecordedId = Guid.NewGuid().ToString("N");
            var annualAuditFees = filters.AnnualAuditFees/ carNumArray.Length;

            List<OneStopAnnualAuditEntity> oneStopAnnualAuditEntityList = new();

            foreach (var item in carNumArray)
            {
                OneStopAnnualAuditEntity oneStopAnnualAuditEntity = new();
                oneStopAnnualAuditEntity.Creator = filters.UserName;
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

            var isBool = await _context.SaveChangesAsync() > 0;

            if (isBool)
            {
                return "添加成功!";
            }
            else
            {
                return "添加失败!";
            }
            
        }


        /// <summary>
        /// 一站式删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="serviceTypes">服务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> OneStopDelete(string id, string serviceTypes, string userName)
        {
            if (serviceTypes == "从业资格证")
            {
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核").FirstOrDefaultAsync();
                if(query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核").FirstOrDefaultAsync();
                if (query != null)
                {
                    var queryList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.BatchRecordedId == query.BatchRecordedId).ToListAsync();
                    foreach(var item in queryList)
                    {
                       item.IsDeleted = true;
                       item.UpdateTime = DateTime.Now;
                       item.Updater = userName;
                    }
                }
            }
            else if (serviceTypes == "年检")
            {
                var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核").FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核").FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核").FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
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

            //查询当前小组的数据
            if (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                //屏蔽掉王慧英的数据
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId)).ToList();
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
            var oneStopInSuranceIdArray = queryOneStopInSuranceList.Select(x => x.Id).ToArray();
            var oneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && oneStopInSuranceIdArray.Contains(x.OneStopinSuranceId)).ToListAsync();
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted).ToListAsync();
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted).ToListAsync();

            var queryOneStopAnnualAuditGroupByList = queryOneStopAnnualAuditList.GroupBy(x => x.BatchRecordedId).Select(x => x.FirstOrDefault()).ToList();
            var oneStopAnnualAuditList = queryOneStopAnnualAuditGroupByList.Select(x => new OneStopDto
            {
                Id = x.Id,
                EntryType = x.EntryType,
                ServiceTypes = "年审",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.AnnualAuditDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryAuditStateRemarks =x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId,
                BatchRecordedId = x.BatchRecordedId,
            }).ToList();
            foreach (var item in oneStopAnnualAuditList)
            {
                var list = queryOneStopAnnualAuditList.Where(x => x.BatchRecordedId == item.BatchRecordedId).ToList();
                item.CarNum = list.Select(x => x.CarNum).ToArray().Join(",");
                item.EntryMoney = list.Sum(x => x.AnnualAuditFees);
                item.Money = list.Sum(x => x.AnnualAuditFees);
                item.EntryCarSum = list.Count;
            }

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
                EntryCarSum = 1,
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
                EntryCarSum = 1,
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
                EntryCarSum = 1,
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
                EntryCarSum = 1,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();

            //将一站式服务的表合并起来
            var query = oneStopAnnualDetectionList.Concat(oneStopAnnualAuditList).ToList();
            query = query.Concat(oneStopBusinessLicenseList).ToList();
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
            var userId = string.Empty;
            var message = string.Empty;
            var entryTime = string.Empty;
            decimal entryMoney = 0;

            if (feeType == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    var queryList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.BatchRecordedId == query.BatchRecordedId).ToListAsync();
                    if (queryList.Any())
                    {
                        var first = queryList.First();
                        userId = first.BelongsPersonId;
                        entryTime = first.PurchaseDate.ToString("yyyy-MM-dd");
                        entryMoney = queryList.Sum(x => x.AnnualAuditFees);
                        message = string.Join(",", queryList.Select(x => x.CarNum));
                    }
                    foreach (var item in queryList)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.AuditName = updater;
                        item.AuditTime = updateTime;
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
                    userId = query.BelongsPersonId;
                    entryTime = query.PurchaseDate.ToString("yyyy-MM-dd");
                    entryMoney = query.DetectionFees;
                    message = query.CarNum;

                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.AuditName = updater;
                    query.AuditTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "保险")
            {
                var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "从业资格证")
            {
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    userId = query.BelongsPersonId;
                    entryTime = query.PurchaseDate.ToString("yyyy-MM-dd");
                    entryMoney = query.Amount;
                    message = query.Name;

                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.AuditName = updater;
                    query.AuditTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    userId = query.BelongsPersonId;
                    entryTime = query.PurchaseDate.ToString("yyyy-MM-dd");
                    entryMoney = query.TransferFees;
                    message = query.CarNum;

                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.AuditName = updater;
                    query.AuditTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }
            else if (feeType == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    userId = query.BelongsPersonId;
                    entryTime = query.PurchaseDate.ToString("yyyy-MM-dd");
                    entryMoney = query.BusinessLicenseFees;
                    message = query.CarNum;

                    query.Updater = updater;
                    query.UpdateTime = updateTime;
                    query.AuditName = updater;
                    query.AuditTime = updateTime;
                    query.RecordedState = recordedState;
                    query.EntryAuditStateRemarks = entryAuditStateRemarks;
                }
            }

            var result = await _context.SaveChangesAsync() > 0;

            if (result && recordedState == "退回" && userId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (user != null && user.DUserId.IsNotBlank())
                {
                    var token = _dingTalkService.GetDingTalkAccessToken();
                    string agentId = _dingTalkSetting.AgentId;
                    string content =
                                    $"**{message}入账退回提醒！**\n\n" +
                                    $"入账类型：{feeType}\n\n" +
                                    $"入账金额：{entryMoney}\n\n" +
                                    $"入账时间：{entryTime}\n\n" +
                                    $"{entryAuditStateRemarks}。";
                    await _dingTalkService.SendWorkNoticeAsync(token, agentId, user.RealName, userId, user.DUserId, id, 6, content, "入账退回提醒", true);
                }
            }

            return result;
        }
        
        /// <summary>
        /// 一站式-批量审核操作
        /// </summary>
        /// <param name="oneStopDataList">要审核的一站式数据</param>
        /// <param name="updater">操作人</param>
        /// <returns></returns>
        public async Task<bool> BatchAuditArray(List<IndustryCustomerRecordedFilters> oneStopDataList, string updater)
        {
            var boolFlag = false;

            var queryFeeTypeList = oneStopDataList.GroupBy(x => x.FeeType).Select(x => x.First()).ToList().Select(x=>x.FeeType).ToArray();

            var updateTime = DateTime.Now;
            var recordedState = "已审核";
            var entryAuditStateRemarks = "该笔单于" + string.Format("{0:g}", updateTime) + "由" + updater + "已审核";

            using (var transaction = _context.Database.BeginTransaction())
            {
                if (queryFeeTypeList.Contains("年审"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "年审").Select(x => x.Id).ToArray();
                    var queryBatchRecordedIdArray = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).Select(x => x.BatchRecordedId).ToArrayAsync();
                    var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && queryBatchRecordedIdArray.Contains(x.BatchRecordedId)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                if (queryFeeTypeList.Contains("年检"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "年检").Select(x => x.Id).ToArray();
                    var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                if (queryFeeTypeList.Contains("保险"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "保险").Select(x => x.Id).ToArray();
                    var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                if (queryFeeTypeList.Contains("从业资格证"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "从业资格证").Select(x => x.Id).ToArray();
                    var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                if (queryFeeTypeList.Contains("过户"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "过户").Select(x => x.Id).ToArray();
                    var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                if (queryFeeTypeList.Contains("工商营业执照"))
                {
                    var queryIds = oneStopDataList.Where(x => x.FeeType == "工商营业执照").Select(x => x.Id).ToArray();
                    var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && queryIds.Contains(x.Id)).ToListAsync();

                    foreach (var item in query)
                    {
                        item.Updater = updater;
                        item.UpdateTime = updateTime;
                        item.RecordedState = recordedState;
                        item.EntryAuditStateRemarks = entryAuditStateRemarks;
                    }
                }
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        public async Task<StatusDto> OneStopApiEntryAsync(OneStopApiDto dto)
        {
            switch (dto.OneStopType)
            {
                case 1:
                    return await SafeExecuteAsync(() => HandleTransferAsync(dto), "过户单");
                case 2:
                    return await SafeExecuteAsync(() => HandleQualificationAsync(dto), "从业资格证");
                case 3:
                    return await SafeExecuteAsync(() => HandleBusinessLicenseAsync(dto), "工商营业执照");
                case 4:
                    return await SafeExecuteAsync(() => HandleAnnualDetectionAsync(dto), "年检");
                case 5:
                    return await SafeExecuteAsync(() => HandleAnnualAuditAsync(dto), "年审");
                default:
                    return new StatusDto
                    {
                        Success = false,
                        Message = $"不支持的一站式类型: {dto.OneStopType}"
                    };
            }
        }

        /// <summary>
        /// 统一异常处理器
        /// </summary>
        private async Task<StatusDto> SafeExecuteAsync(Func<Task<StatusDto>> action, string actionName)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                return new StatusDto
                {
                    Success = false,
                    Message = $"{actionName} 处理异常: {ex.Message}"
                };
            }
        }

        // 过户单
        private async Task<StatusDto> HandleTransferAsync(OneStopApiDto dto)
        {
            var exists = await _context.OneStopTransfer
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.InsurancePlatformId == dto.InsurancePlatformId);

            if (exists != null)
            {
                return new StatusDto { Success = false, Message = "该过户单已入账，请不要重复入账" };
            }

            var entity = new OneStopTransferEntity();
            entity.Init();
            InitCommonFields(entity, dto);
            entity.AnnualAuditDate = dto.EntryTime;
            entity.CarNum = dto.CarNum;
            entity.TransferFees = dto.EntryMoney;

            await _context.OneStopTransfer.AddAsync(entity);
            var saveResult = await SafeSaveChangesAsync("过户单入账");
            if (saveResult.Success)
            {
                saveResult.Data = entity.Id;
            }
            return saveResult;
        }

        // 从业资格证
        private async Task<StatusDto> HandleQualificationAsync(OneStopApiDto dto)
        {
            var exists = await _context.OneStopQualification
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.InsurancePlatformId == dto.InsurancePlatformId);

            if (exists != null)
            {
                return new StatusDto { Success = false, Message = "该从业资格证单已入账，请不要重复入账" };
            }

            var entity = new OneStopQualificationEntity();
            entity.Init();
            InitCommonFields(entity, dto);
            entity.Name = dto.Name;
            entity.Amount = dto.EntryMoney;

            await _context.OneStopQualification.AddAsync(entity);
            var saveResult = await SafeSaveChangesAsync("从业资格证入账");
            if (saveResult.Success)
            {
                saveResult.Data = entity.Id;
            }
            return saveResult;
        }

        // 工商营业执照
        private async Task<StatusDto> HandleBusinessLicenseAsync(OneStopApiDto dto)
        {
            var exists = await _context.OneStopBusinessLicense
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.InsurancePlatformId == dto.InsurancePlatformId);

            if (exists != null)
            {
                return new StatusDto { Success = false, Message = "该工商职业执照已入账，请不要重复入账" };
            }

            var entity = new OneStopBusinessLicenseEntity();
            entity.Init();
            InitCommonFields(entity, dto);
            entity.CarNum = dto.CarNum;
            entity.BusinessLicenseFees = dto.EntryMoney;

            await _context.OneStopBusinessLicense.AddAsync(entity);
            var saveResult = await SafeSaveChangesAsync("工商营业执照入账");
            if (saveResult.Success)
            {
                saveResult.Data = entity.Id;
            }
            return saveResult;
        }

        // 年检
        private async Task<StatusDto> HandleAnnualDetectionAsync(OneStopApiDto dto)
        {
            var exists = await _context.OneStopAnnualDetection
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.InsurancePlatformId == dto.InsurancePlatformId);

            if (exists != null)
            {
                return new StatusDto { Success = false, Message = "该年检已入账，请不要重复入账" };
            }

            var entity = new OneStopAnnualDetectionEntity();
            entity.Init();
            InitCommonFields(entity, dto);
            entity.AnnualDetectionDate = dto.EntryTime;
            entity.CarNum = dto.CarNum;
            entity.DetectionFees = dto.EntryMoney;

            await _context.OneStopAnnualDetection.AddAsync(entity);
            var saveResult = await SafeSaveChangesAsync("年检入账");
            if (saveResult.Success)
            {
                saveResult.Data = entity.Id;
            }
            return saveResult;
        }

        // 年审
        private async Task<StatusDto> HandleAnnualAuditAsync(OneStopApiDto dto)
        {
            var exists = await _context.OneStopAnnualAudit
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.InsurancePlatformId == dto.InsurancePlatformId);

            if (exists != null)
            {
                return new StatusDto { Success = false, Message = "该年审已入账，请不要重复入账" };
            }

            var entity = new OneStopAnnualAuditEntity();
            entity.Init();
            InitCommonFields(entity, dto);
            entity.AnnualAuditDate = dto.EntryTime;
            entity.CarNum = dto.CarNum;
            entity.AnnualAuditFees = dto.EntryMoney;

            await _context.OneStopAnnualAudit.AddAsync(entity);
            var saveResult = await SafeSaveChangesAsync("年审入账");
            if (saveResult.Success)
            {
                saveResult.Data = entity.Id;
            }
            return saveResult;
        }

        /// <summary>
        /// 初始化公共字段
        /// </summary>
        private void InitCommonFields(dynamic entity, OneStopApiDto dto)
        {
            entity.DataSource = DataSourceType.InsurancePlatform;
            entity.Creator = dto.Creator;
            entity.BelongsPerson = dto.BelongingBusiness;

            var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && dto.BelongingBusiness.Equals(x.RealName));
            if (user != null)
            {
                entity.BelongsPersonId = user.Id;
            }

            entity.PurchaseDate = dto.EntryTime;
            entity.EntryType = dto.EntryType;
            entity.RecordedState = "已入账,未审核";
            entity.InsurancePlatformId = dto.InsurancePlatformId;
            entity.Remarks = dto.Remarks;
            entity.RealityCollectionPeople = dto.RealityCollectionPeople;

            var peopleUser = _context.Users.FirstOrDefault(x => !x.IsDeleted && dto.RealityCollectionPeople.Equals(x.RealName));
            if (peopleUser != null)
            {
                entity.RealityCollectionPeopleId = peopleUser.Id;
            }
        }

        /// <summary>
        /// 安全的数据库保存方法
        /// </summary>
        private async Task<StatusDto> SafeSaveChangesAsync(string operationName)
        {
            try
            {
                var result = await _context.SaveChangesAsync();
                return new StatusDto 
                { 
                    Success = result > 0, 
                    Message = result > 0 ? $"{operationName}成功" : $"{operationName}失败：没有数据被操作"
                };
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                // 使用异常处理服务获取友好的异常信息
                var friendlyMessage = _exceptionHandlerService.GetFriendlyExceptionMessage(dbEx, operationName);
                
                return new StatusDto
                {
                    Success = false,
                    Message = friendlyMessage
                };
            }
            catch (Exception ex)
            {
                // 使用异常处理服务获取友好的异常信息
                var friendlyMessage = _exceptionHandlerService.GetFriendlyExceptionMessage(ex, operationName);
                
                return new StatusDto
                {
                    Success = false,
                    Message = friendlyMessage
                };
            }
        }

        public async Task<StatusDto> OneStopApiDeleteEntryAsync(OneStopApiDto dto)
        {
            // 校验：至少需要提供一个 Id 或 IdList
            if (dto.Id.IsBlank() && (dto.IdList == null || dto.IdList.Count == 0))
            {
                return new StatusDto { Success = false, Message = "请传入要删除的id或者id集" };
            }

            switch (dto.OneStopType)
            {
                case 1:
                    return await SafeExecuteAsync(() => HandleDeleteTransferAsync(dto), "过户单删除");
                case 2:
                    return await SafeExecuteAsync(() => HandleDeleteQualificationAsync(dto), "从业资格证删除");
                case 3:
                    return await SafeExecuteAsync(() => HandleDeleteBusinessLicenseAsync(dto), "工商营业执照删除");
                case 4:
                    return await SafeExecuteAsync(() => HandleDeleteAnnualDetectionAsync(dto), "年检删除");
                case 5:
                    return await SafeExecuteAsync(() => HandleDeleteAnnualAuditAsync(dto), "年审删除");
                default:
                    return new StatusDto { Success = false, Message = $"不支持的一站式类型: {dto.OneStopType}" };
            }
        }

        // 删除-过户单
        private async Task<StatusDto> HandleDeleteTransferAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopTransfer.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            if (list.Any(x => x.RecordedState == "已审核"))
            {
                return new StatusDto { Success = false, Message = "存在已审核的数据，删除失败" };
            }
            foreach (var item in list)
            {
                item.Updater = dto.LoginName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            _context.OneStopTransfer.UpdateRange(list);
            return await SafeSaveChangesAsync("过户单删除");
        }

        // 删除-从业资格证
        private async Task<StatusDto> HandleDeleteQualificationAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopQualification.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            if (list.Any(x => x.RecordedState == "已审核"))
            {
                return new StatusDto { Success = false, Message = "存在已审核的数据，删除失败" };
            }
            foreach (var item in list)
            {
                item.Updater = dto.LoginName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            _context.OneStopQualification.UpdateRange(list);
            return await SafeSaveChangesAsync("从业资格证删除");
        }

        // 删除-工商营业执照
        private async Task<StatusDto> HandleDeleteBusinessLicenseAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopBusinessLicense.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            if (list.Any(x => x.RecordedState == "已审核"))
            {
                return new StatusDto { Success = false, Message = "存在已审核的数据，删除失败" };
            }
            foreach (var item in list)
            {
                item.Updater = dto.LoginName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            _context.OneStopBusinessLicense.UpdateRange(list);
            return await SafeSaveChangesAsync("工商营业执照删除");
        }

        // 删除-年检
        private async Task<StatusDto> HandleDeleteAnnualDetectionAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopAnnualDetection.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            if (list.Any(x => x.RecordedState == "已审核"))
            {
                return new StatusDto { Success = false, Message = "存在已审核的数据，删除失败" };
            }
            foreach (var item in list)
            {
                item.Updater = dto.LoginName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            _context.OneStopAnnualDetection.UpdateRange(list);
            return await SafeSaveChangesAsync("年检删除");
        }

        // 删除-年审
        private async Task<StatusDto> HandleDeleteAnnualAuditAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopAnnualAudit.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            if (list.Any(x => x.RecordedState == "已审核"))
            {
                return new StatusDto { Success = false, Message = "存在已审核的数据，删除失败" };
            }
            foreach (var item in list)
            {
                item.Updater = dto.LoginName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            _context.OneStopAnnualAudit.UpdateRange(list);
            return await SafeSaveChangesAsync("年审删除");
        }

        public async Task<StatusDto> GetOneStopEntryListAsync(OneStopApiDto dto)
        {
            if (dto.Id.IsBlank() && (dto.IdList == null || dto.IdList.Count == 0))
            {
                return new StatusDto { Success = false, Message = "请传入要查询的id或者id集" };
            }

            switch (dto.OneStopType)
            {
                case 1:
                    return await SafeExecuteAsync(() => GetTransferListAsync(dto), "过户单查询");
                case 2:
                    return await SafeExecuteAsync(() => GetQualificationListAsync(dto), "从业资格证查询");
                case 3:
                    return await SafeExecuteAsync(() => GetBusinessLicenseListAsync(dto), "工商营业执照查询");
                case 4:
                    return await SafeExecuteAsync(() => GetAnnualDetectionListAsync(dto), "年检查询");
                case 5:
                    return await SafeExecuteAsync(() => GetAnnualAuditListAsync(dto), "年审查询");
                default:
                    return new StatusDto { Success = false, Message = $"不支持的一站式类型: {dto.OneStopType}" };
            }
        }

        // 查询-过户
        private async Task<StatusDto> GetTransferListAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopTransfer.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();

            return new StatusDto { Success = true, DataList = list };
        }

        // 查询-从业资格证
        private async Task<StatusDto> GetQualificationListAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopQualification.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();

            return new StatusDto { Success = true, DataList = list };
        }

        // 查询-工商营业执照
        private async Task<StatusDto> GetBusinessLicenseListAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopBusinessLicense.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            return new StatusDto { Success = true, DataList = list };
        }

        // 查询-年检
        private async Task<StatusDto> GetAnnualDetectionListAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopAnnualDetection.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            return new StatusDto { Success = true, DataList = list };
        }

        // 查询-年审
        private async Task<StatusDto> GetAnnualAuditListAsync(OneStopApiDto dto)
        {
            var query = _context.OneStopAnnualAudit.Where(x => !x.IsDeleted);
            if (dto.Id.IsNotBlank())
            {
                query = query.Where(x => dto.Id.Equals(x.Id));
            }
            if (dto.IdList != null && dto.IdList.Count > 0)
            {
                query = query.Where(x => dto.IdList.Contains(x.Id));
            }
            var list = await query.ToListAsync();
            return new StatusDto { Success = true, DataList = list };
        }
    }
}
