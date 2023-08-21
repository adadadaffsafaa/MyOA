using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OneStop;
using JC.Core.Models;
using JC.Core.Models.Filters.Customer;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using Jcts.Core.Infrastructure.Utilities;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
                var query = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if(query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "保险")
            {
                var query = await _context.OneStopInSurance.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;

                    var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == id).ToListAsync();
                    foreach(var item in queryOneStopinSurancePurchaseTypesList)
                    {
                        item.IsDeleted = true;
                        item.UpdateTime = DateTime.Now;
                        item.Updater = userName;
                    }
                }
            }
            else if (serviceTypes == "年审")
            {
                var query = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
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
                var query = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "过户")
            {
                var query = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
                if (query != null)
                {
                    query.IsDeleted = true;
                    query.UpdateTime = DateTime.Now;
                    query.Updater = userName;
                }
            }
            else if (serviceTypes == "工商营业执照")
            {
                var query = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync();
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

            var oneStopInSuranceList = queryOneStopInSuranceList.Select(x => new OneStopDto
            {
                Id = x.Id,
                EntryType = x.EntryType,
                ServiceTypes = "保险",
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.InSuranceExpireDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            }).ToList();
            
            foreach (var item in oneStopInSuranceList)
            {
                var oneStopinSurancePurchaseTypes = oneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.Id).ToList();
                var oneStopinSurancePurchaseTypesGroupBy = oneStopinSurancePurchaseTypes.GroupBy(x => new { x.CarNum ,x.TerminalID}).Select(x => x.FirstOrDefault()).ToList();
                item.CarNum = oneStopinSurancePurchaseTypesGroupBy.Select(x => x.CarNum).ToArray().Join(",");
                item.EntryMoney = oneStopinSurancePurchaseTypes.Sum(x => x.CommissionOneMoney);
                item.Money = oneStopinSurancePurchaseTypes.Sum(x => x.InSuranceFees);
                item.EntryCarSum = oneStopinSurancePurchaseTypesGroupBy.Count;
            }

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
                if (query != null)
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
        /// 一站式保险导入excel校验格式
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        public async Task<string> UploadFilesCheck(IFormFile files)
        {
            //验证车辆信息表列表字段  间隔符用英文，
            string column = "车牌号(必填),车载号,保险种类(必填),保险费用(必填),提成1比列(只填数字),提成1金额(必填),提成2比列(只填数字),提成2金额(必填)";

            if (files.Length > 0)
            {
                //用于记录正在校验的列数
                int sum = 0; 

                DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "一站式保险资料表", true, files.OpenReadStream());
                //  验证列表字段
                bool flag = ExcelHelper.ContainAllColumns(data, column);
                //列表字段不符合直接返回
                if (!flag) return "列表字段不符合，请核对列表字段";

                //获取一站式保险种类的字典数据
                List<string> inSuranceTypesList = new();
                var queryTypeGroupCode = await _context.TypeGroup.FirstOrDefaultAsync(x => !x.IsDeleted && x.TypeGroupCode == "InSuranceTypes");
                if (queryTypeGroupCode != null)
                {
                    var queryType = await _context.Type.Where(x => !x.IsDeleted && x.TypeGroupId == queryTypeGroupCode.Id).ToListAsync();
                    inSuranceTypesList = queryType.Select(x => x.TypeName).ToList();
                }

                List<OneStopinSurancePurchaseTypesDto> dtoList = new();
                string isCheckString = ""; //验证错误信息字符串

                try
                {
                    foreach (DataRow rows in data.Rows)
                    {
                        sum++;
                        if (sum > 1)
                        {
                            OneStopinSurancePurchaseTypesDto dto = new();
                           isCheckString = GetCheckFieldResult(sum, "车牌号", rows["车牌号(必填)"].ToString(), null, false);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }
                            dto.CarNum = rows["车牌号(必填)"].ToString();

                            isCheckString = GetCheckFieldResult(sum, "保险种类", rows["保险种类(必填)"].ToString(), inSuranceTypesList, false);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }
                            dto.InSuranceTypes = rows["保险种类(必填)"].ToString();

                            isCheckString = GetCheckFieldResult(sum, "保险费用", rows["保险费用(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "提成1比列", rows["提成1比列(只填数字)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "提成1金额", rows["提成1金额(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "提成2比列", rows["提成2比列(只填数字)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "提成2金额", rows["提成2金额(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            dtoList.Add(dto);
                        }
                    }

                    //判断导入的数据是否存在重复数据(车牌加保险种类)
                    if(dtoList.GroupBy(i => new { i.CarNum, i.InSuranceTypes }).Any(g => g.Count() > 1))
                    {
                        var query = dtoList.GroupBy(i => new { i.CarNum, i.InSuranceTypes }).Where(g => g.Count() > 1).Select(x => x.First()).ToList();
                        foreach(var item in query)
                        {
                            isCheckString += item.CarNum + "存在多条险种为" + item.InSuranceTypes+"的数据\n";
                        }
                        isCheckString += "请检查好表格数据后再重新导入";

                        return isCheckString;
                    }

                    return "校验成功";
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                    return "第" + sum + "条数据 -" + ex.Message + "报错";
                }
            }
            else
            {
                return "文件为空，请选择文件";
            }
        }

        /// <summary>
        /// 返回校验字段结果
        /// </summary>
        /// <param name="sum">当前列数</param>
        /// <param name="fieldName">字段名称</param>
        /// <param name="field">字段值</param>
        /// <param name="dictionaryList">字典集合</param>
        /// <param name="isCheckDigit">是否校验数字</param>
        /// <returns></returns>
        private static string GetCheckFieldResult(int sum, string fieldName, string field, List<string> dictionaryList, bool isCheckDigit)
        {
            //校验字段是否为空
            if (!field.IsNotBlank())
            {
                return "第" + sum + "条数据 -" + fieldName + "必填";
            }

            //校验字段值是否存在字典里边
            if (dictionaryList != null && dictionaryList.Count > 0)
            {
                if (!dictionaryList.Contains(field))
                {
                    return "第" + sum + "条数据 -" + "系统不存在：" + field +"的" + fieldName + "\r\n" + "请和系统管理员了解相关信息";
                }
            }

            //校验字段是否是数字或者是小数，如果字段是小数则校验小数点后的数字是不是两位以内
            if (isCheckDigit)
            {
                if (!Regex.IsMatch(field, @"^[0-9]+$") && !Regex.IsMatch(field, @"^[0-9]+\.[0-9]+$"))
                {
                    return "第" + sum + "条数据 -" + fieldName + "不是数字，请输入数字";
                }

                if (field.IndexOf(".") != -1)
                {
                    var index = field.IndexOf(".") + 1;
                    var result = field[index..];

                    if(result.Length > 2)
                    {
                        return "第" + sum + "条数据 -" + fieldName + "小数点大于两位，请输入小数点两位以内的数字";
                    }
                }
            }

            return "校验成功";
        }

        /// <summary>
        /// 返回一站式保险导入excel数据
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        public List<OneStopinSurancePurchaseTypesDto> GteUploadFilesData(IFormFile files)
        {
            int sum = 0;
            List<OneStopinSurancePurchaseTypesDto> oneStopinSurancePurchaseTypesDtoList = new();

            DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "一站式保险资料表", true, files.OpenReadStream());

            foreach (DataRow rows in data.Rows)
            {
                sum++;
                if (sum > 1)
                {
                    OneStopinSurancePurchaseTypesDto dto = new();
                    dto.CarNum = rows["车牌号(必填)"].ToString();
                    dto.TerminalID = rows["车载号"].ToString();
                    dto.InSuranceTypes = rows["保险种类(必填)"].ToString();
                    dto.InSuranceFees = decimal.Parse(rows["保险费用(必填)"].ToString());
                    dto.CommissionOneRatio = decimal.Parse(rows["提成1比列(只填数字)"].ToString());
                    dto.CommissionOneMoney = decimal.Parse(rows["提成1金额(必填)"].ToString());
                    dto.CommissionTwoRatio = decimal.Parse(rows["提成2比列(只填数字)"].ToString());
                    dto.CommissionTwoMoney = decimal.Parse(rows["提成2金额(必填)"].ToString());

                    oneStopinSurancePurchaseTypesDtoList.Add(dto);
                }
            }

            return oneStopinSurancePurchaseTypesDtoList;
        }

        /// <summary>
        /// 保存一站式保险导入excel数据
        /// </summary>
        /// <param name="files"></param>
        /// <param name="oneStopinSuranceId">保险表id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> SaveUploadFilesData(IFormFile files, string oneStopinSuranceId, string userName)
        {
            int sum = 0;
            List<OneStopinSurancePurchaseTypesEntity> oneStopinSurancePurchaseTypesEntityList = new();

            DataTable data = ExcelHelper.ExcelToDataTable(files.FileName, "一站式保险资料表", true, files.OpenReadStream());

            foreach (DataRow rows in data.Rows)
            {
                sum++;

                if (sum > 1) {
                    OneStopinSurancePurchaseTypesEntity entity = new();
                    entity.Init();
                    entity.Creator = userName;
                    entity.OneStopinSuranceId = oneStopinSuranceId;
                    entity.CarNum = rows["车牌号(必填)"].ToString();
                    entity.TerminalID = rows["车载号"].ToString();
                    entity.InSuranceTypes = rows["保险种类(必填)"].ToString();
                    entity.InSuranceFees = decimal.Parse(rows["保险费用(必填)"].ToString());
                    entity.CommissionOneRatio = decimal.Parse(rows["提成1比列(只填数字)"].ToString());
                    entity.CommissionOneMoney = decimal.Parse(rows["提成1金额(必填)"].ToString());
                    entity.CommissionTwoRatio = decimal.Parse(rows["提成2比列(只填数字)"].ToString());
                    entity.CommissionTwoMoney = decimal.Parse(rows["提成2金额(必填)"].ToString());

                    oneStopinSurancePurchaseTypesEntityList.Add(entity);
                }
            }

            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == oneStopinSuranceId).ToListAsync();

            foreach(var item in oneStopinSurancePurchaseTypesEntityList)
            {
                var queryOneStopinSurancePurchaseTypes = queryOneStopinSurancePurchaseTypesList.FirstOrDefault(x => x.CarNum == item.CarNum && x.InSuranceTypes == item.InSuranceTypes);
                if(queryOneStopinSurancePurchaseTypes != null)
                {
                    return "该笔保险单中'"+ item.CarNum + "'已经存在险种为'" + item.InSuranceTypes+ "'的保险数据，请不要重复导入";
                }
            }

            await _context.OneStopinSurancePurchaseTypes.AddRangeAsync(oneStopinSurancePurchaseTypesEntityList);

            var isBool = await _context.SaveChangesAsync() > 0;

            if (isBool)
            {
                return "成功导入" + oneStopinSurancePurchaseTypesEntityList.Count + "条数据";
            }
            else
            {
                return "存储失败，请检查表格数据是否为空";
            }
        }

        /// <summary>
        /// 一站式保险入账操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceEntryAsync(OneStopFilters filters)
        {
            var isBool = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                OneStopInSuranceEntity oneStopInSuranceEntity = new();
                oneStopInSuranceEntity.Init();
                oneStopInSuranceEntity.Creator = filters.UserName;
                oneStopInSuranceEntity.DataSource = DataSourceType.PC;
                oneStopInSuranceEntity.CarType = filters.CarType;
                oneStopInSuranceEntity.CustomerUnit = filters.CustomerUnit;
                oneStopInSuranceEntity.BelongsPerson = filters.BelongsPersonExt;
                oneStopInSuranceEntity.BelongsPersonId = filters.BelongsPersonId;
                oneStopInSuranceEntity.PurchaseDate = filters.PurchaseDate.Value;
                oneStopInSuranceEntity.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
                oneStopInSuranceEntity.ContactPerson = filters.ContactPerson;
                oneStopInSuranceEntity.ContactNumber = filters.ContactNumber;
                oneStopInSuranceEntity.InSuranceCompanyName = filters.InSuranceCompanyName;
                oneStopInSuranceEntity.EntryType = filters.EntryTypeName;
                oneStopInSuranceEntity.CommissionOneState = filters.CommissionOneState;
                oneStopInSuranceEntity.CommissionTwoState = filters.CommissionTwoState;
                oneStopInSuranceEntity.IsNeedRemind = filters.IsNeedRemind == "是";
                oneStopInSuranceEntity.RemindDeadline = filters.RemindDeadline;
                oneStopInSuranceEntity.RecordedState = "已入账,未审核";
                oneStopInSuranceEntity.Remarks = filters.Remarks;
                oneStopInSuranceEntity.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                oneStopInSuranceEntity.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;


                await _context.OneStopInSurance.AddAsync(oneStopInSuranceEntity);

                List<OneStopinSurancePurchaseTypesEntity> oneStopinSurancePurchaseTypesEntityList = new();
                foreach(var item in filters.OneStopinSurancePurchaseTypesDtoList)
                {
                    OneStopinSurancePurchaseTypesEntity oneStopinSurancePurchaseTypesEntity = new();
                    oneStopinSurancePurchaseTypesEntity.Init();
                    oneStopinSurancePurchaseTypesEntity.Creator = filters.UserName;
                    oneStopinSurancePurchaseTypesEntity.DataSource = DataSourceType.PC;
                    oneStopinSurancePurchaseTypesEntity.CarNum = item.CarNum;
                    oneStopinSurancePurchaseTypesEntity.TerminalID = item.TerminalID;
                    oneStopinSurancePurchaseTypesEntity.InSuranceTypes = item.InSuranceTypes;
                    oneStopinSurancePurchaseTypesEntity.InSuranceFees = item.InSuranceFees;
                    oneStopinSurancePurchaseTypesEntity.CommissionOneRatio = item.CommissionOneRatio;
                    oneStopinSurancePurchaseTypesEntity.CommissionOneMoney = item.CommissionOneMoney;
                    oneStopinSurancePurchaseTypesEntity.CommissionTwoRatio = item.CommissionTwoRatio;
                    oneStopinSurancePurchaseTypesEntity.CommissionTwoMoney = item.CommissionTwoMoney;
                    oneStopinSurancePurchaseTypesEntity.OneStopinSuranceId = oneStopInSuranceEntity.Id;

                    oneStopinSurancePurchaseTypesEntityList.Add(oneStopinSurancePurchaseTypesEntity);
                }
                await _context.OneStopinSurancePurchaseTypes.AddRangeAsync(oneStopinSurancePurchaseTypesEntityList);

                isBool = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return isBool;
        }

        /// <summary>
        /// 一站式保险重新入账操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<bool> OneStopInSuranceEntryEditAsync(OneStopFilters filters)
        {
            var query = await _context.OneStopInSurance.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
            if (query != null)
            {
                query.Updater = filters.UserName;
                query.UpdateTime = DateTime.Now;
                query.CarType = filters.CarType;
                query.BelongsPerson = filters.BelongsPersonExt;
                query.BelongsPersonId = filters.BelongsPersonId;
                query.CustomerUnit = filters.CustomerUnit;
                query.PurchaseDate = filters.PurchaseDate.Value;
                query.InSuranceExpireDate = filters.InSuranceExpireDate.Value;
                query.ContactPerson = filters.ContactPerson;
                query.ContactNumber = filters.ContactNumber;
                query.InSuranceCompanyName = filters.InSuranceCompanyName;
                query.EntryType = filters.EntryTypeName;
                query.CommissionOneState = filters.CommissionOneState;
                query.CommissionTwoState = filters.CommissionTwoState;
                query.IsNeedRemind = filters.IsNeedRemind == "是";
                query.RemindDeadline = filters.RemindDeadline;
                query.Remarks = filters.Remarks;
                query.RealityCollectionPeople = filters.RealityCollectionPeopleExt;
                query.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式保险入账详情
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<OneStopInSuranceDto> SelectOneStopInSuranceEntryDetail(string id)
        {
            var queryOneStopInSurance = await _context.OneStopInSurance.FirstOrDefaultAsync(x=>!x.IsDeleted && x.Id == id);

            OneStopInSuranceDto oneStopInSuranceDto = new();

            if (queryOneStopInSurance != null)
            {
                oneStopInSuranceDto.Id = queryOneStopInSurance.Id;
                oneStopInSuranceDto.CarType = queryOneStopInSurance.CarType;
                oneStopInSuranceDto.BelongsPerson = queryOneStopInSurance.BelongsPerson;
                oneStopInSuranceDto.BelongsPersonId = queryOneStopInSurance.BelongsPersonId;
                oneStopInSuranceDto.CustomerUnit = queryOneStopInSurance.CustomerUnit;
                oneStopInSuranceDto.InSuranceCompanyName = queryOneStopInSurance.InSuranceCompanyName;
                oneStopInSuranceDto.PurchaseDate = queryOneStopInSurance.PurchaseDate;
                oneStopInSuranceDto.InSuranceExpireDate = queryOneStopInSurance.InSuranceExpireDate;
                oneStopInSuranceDto.PurchaseDateStr = queryOneStopInSurance.PurchaseDate.ToString("yyyy-MM-dd");
                oneStopInSuranceDto.InSuranceExpireDateStr = queryOneStopInSurance.InSuranceExpireDate.ToString("yyyy-MM-dd");
                oneStopInSuranceDto.CommissionOneState = queryOneStopInSurance.CommissionOneState;
                oneStopInSuranceDto.CommissionTwoState = queryOneStopInSurance.CommissionTwoState;
                oneStopInSuranceDto.ContactPerson = queryOneStopInSurance.ContactPerson;
                oneStopInSuranceDto.ContactNumber = queryOneStopInSurance.ContactNumber;
                oneStopInSuranceDto.EntryTypeName = queryOneStopInSurance.EntryType;
                oneStopInSuranceDto.RealityCollectionPeople = queryOneStopInSurance.RealityCollectionPeople;
                oneStopInSuranceDto.RealityCollectionPeopleId = queryOneStopInSurance.RealityCollectionPeopleId;
                oneStopInSuranceDto.IsNeedRemindStr = queryOneStopInSurance.IsNeedRemind ? "是" : "否";
                oneStopInSuranceDto.RemindDeadline = queryOneStopInSurance.RemindDeadline;
                oneStopInSuranceDto.Remarks = queryOneStopInSurance.Remarks;
            }

            return oneStopInSuranceDto;
        }

        /// <summary>
        /// 返回一站式保险车辆数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<OneStopinSurancePurchaseTypesDto>> GteOneStopinSuranceCarDataAsync(OneStopFilters filters)
        {
            var query = _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == filters.Id);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }

            var queryOneStopinSurancePurchaseTypesList = await query.ToListAsync();

            var queryGroupByList = queryOneStopinSurancePurchaseTypesList.GroupBy(x =>new { x.CarNum ,x.TerminalID}).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroupByList.OrderByDescending(x=>x.CarNum).Select(x => new OneStopinSurancePurchaseTypesDto
            {
                TerminalID = x.TerminalID,
                CarNum = x.CarNum,
                OneStopinSuranceId = x.OneStopinSuranceId,
                Id = x.Id,

            }).Skip(skip).Take(filters.rows).ToList();

            foreach (var item in queryList)
            {
                var oneStopinSurancePurchaseTypesList = queryOneStopinSurancePurchaseTypesList.Where(x => x.CarNum == item.CarNum && x.TerminalID == item.TerminalID).ToList();

                item.PurchaseSuranceNum = oneStopinSurancePurchaseTypesList.Count;
                item.EntryMoney = oneStopinSurancePurchaseTypesList.Sum(x=>x.CommissionOneMoney);
                item.InSuranceTotalFees = oneStopinSurancePurchaseTypesList.Sum(x=>x.InSuranceFees);

            }

            return new PagedResult<OneStopinSurancePurchaseTypesDto>
            {
                rows = queryList,
                records = queryGroupByList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 返回一站式保险类型数据
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<OneStopinSurancePurchaseTypesDto>> GteOneStopinSuranceTypeDataAsync(OneStopFilters filters)
        {
            var queryOneStopinSurancePurchaseTypes = await _context.OneStopinSurancePurchaseTypes.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);

            var oneStopinSuranceId = queryOneStopinSurancePurchaseTypes.OneStopinSuranceId;
            var carNum = queryOneStopinSurancePurchaseTypes.CarNum;
            var terminalID = queryOneStopinSurancePurchaseTypes.TerminalID;

            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x =>!x.IsDeleted && x.OneStopinSuranceId == oneStopinSuranceId && x.CarNum == carNum && x.TerminalID == terminalID).ToListAsync();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryOneStopinSurancePurchaseTypesList.Select(x => new OneStopinSurancePurchaseTypesDto
            {
                CarNum = x.CarNum,
                InSuranceTypes = x.InSuranceTypes,
                InSuranceFees = x.InSuranceFees,
                CommissionOneRatio = x.CommissionOneRatio,
                CommissionOneMoney = x.CommissionOneMoney,
                CommissionTwoRatio = x.CommissionTwoRatio,
                CommissionTwoMoney = x.CommissionTwoMoney,
                Id = x.Id,

            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<OneStopinSurancePurchaseTypesDto>
            {
                rows = queryList,
                records = queryOneStopinSurancePurchaseTypesList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 删除一站式服务保险车辆操作
        /// </summary>
        /// <param name="oneStopinSuranceId">保险表id</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DelOneStopinSuranceCarDataAsync(string oneStopinSuranceId, string carNum, string userName)
        {
            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.CarNum == carNum && x.OneStopinSuranceId == oneStopinSuranceId).ToListAsync();

            foreach (var item in queryOneStopinSurancePurchaseTypesList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除一站式服务保险类型操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DelOneStopinSuranceTypeDataAsync(string id, string userName)
        {
            var query = await _context.OneStopinSurancePurchaseTypes.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回一站式保险类型数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<OneStopinSurancePurchaseTypesDto> GetOneStopinSuranceTypeDataEditAsync(string id)
        {
            OneStopinSurancePurchaseTypesDto oneStopinSurancePurchaseTypesDto = new();

            var query = await _context.OneStopinSurancePurchaseTypes.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(query != null)
            {
                oneStopinSurancePurchaseTypesDto.Id = query.Id;
                oneStopinSurancePurchaseTypesDto.InSuranceTypes = query.InSuranceTypes;
                oneStopinSurancePurchaseTypesDto.InSuranceFees = query.InSuranceFees;
                oneStopinSurancePurchaseTypesDto.CommissionOneRatio = query.CommissionOneRatio;
                oneStopinSurancePurchaseTypesDto.CommissionOneMoney = query.CommissionOneMoney;
                oneStopinSurancePurchaseTypesDto.CommissionTwoRatio = query.CommissionTwoRatio;
                oneStopinSurancePurchaseTypesDto.CommissionTwoMoney = query.CommissionTwoMoney;
            }

            return oneStopinSurancePurchaseTypesDto;
        }

        /// <summary>
        /// 一站式服务保险车牌号编辑操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<bool> OneStopinSuranceCarNumEditAsync(OneStopFilters filters)
        {
            var query = await _context.OneStopinSurancePurchaseTypes.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
            if (query != null)
            {
                var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x =>!x.IsDeleted && x.CarNum == query.CarNum && x.OneStopinSuranceId == query.OneStopinSuranceId).ToListAsync();
                foreach (var item in queryOneStopinSurancePurchaseTypesList)
                {
                    item.Updater = filters.UserName;
                    item.UpdateTime = DateTime.Now;
                    item.CarNum = filters.CarNum;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 一站式服务保险类型编辑操作
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<bool> OneStopinSuranceTypeDataEditAsync(OneStopFilters filters)
        {
            var query = await _context.OneStopinSurancePurchaseTypes.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);
            if(query != null)
            {
                query.Updater = filters.UserName;
                query.UpdateTime = DateTime.Now;
                query.InSuranceTypes = filters.InSuranceTypesName;
                query.InSuranceFees = filters.InSuranceFees;
                query.CommissionOneRatio = filters.CommissionOneRatio;
                query.CommissionOneMoney = filters.CommissionOneMoney;
                query.CommissionTwoRatio = filters.CommissionTwoRatio;
                query.CommissionTwoMoney = filters.CommissionTwoMoney;
            }

            return await _context.SaveChangesAsync() > 0;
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
    }
}
