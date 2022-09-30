using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Finance;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    public class IndustryCustomerRecordedAuditService : IIndustryCustomerRecordedAuditService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>   
        public IndustryCustomerRecordedAuditService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 行业客户入账审核-审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> AuditAsync(string id ,string updater)
        {
            var boolFlag = false;

            //查出当前入账id
            var industryCustomerAccountId = _context.IndustryCustomerMessage.Where(x=>x.Id==id).Select(x=>x.IndustryCustomerAccountId).FirstOrDefault();

            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted);
            var queryBasicInformation = _context.BasicInformation.Where(x=>!x.IsDeleted);
            var query = await(from m in queryIndustryCustomerMessage
                        join b in queryBasicInformation on m.BasicinformationId equals b.Id
                        select new
                        {
                            m.BasicinformationId,
                            m.CostomerUnit,
                            m.MotorCade,
                            m.CarNum,
                            m.SelfMadeNumber,
                            m.TerminalID,
                            m.BusinessContacts,
                            m.EntryBusiness,
                            m.FirstSigner,
                            m.FirstSigningTime,
                            m.ReceivablesMoney,
                            m.Money,
                            m.EntryMoney,
                            m.EntryTime,
                            m.EntryType,
                            m.FeeType,
                            m.ServiceEndTime,
                            m.ServiceBeginTime,
                            m.Remarks,
                            m.CreateDateTime,
                            m.Creator,
                            m.Updater,
                            m.UpdateTime,
                            m.IsDeleted,
                            m.InstallAccountId,
                            b.EquipmentName,
                            b.InstallDate,
                            b.DepartmentId,
                            b.DepartmentName,
                            b.BusinessId,
                            b.Business,
                            b.EntryBusinessId,
                            b.FirstSignerId,
                            b.MarketFee,
                            b.InstallId,
                            m.IndustryCustomerAccountId,
                            m.InstallFee,
                            m.ServiceFee,
                        }).ToListAsync();

            ServiceFeeRecordsEntity sfre = new();

            //查询当前客户是服务费回款还是安装费回款
            var feeType = query.Select(x => x.FeeType).FirstOrDefault();
            using (var transaction = _context.Database.BeginTransaction())
            {
                if (feeType == "服务费")
                {
                    //将审核的客户数据传进服务费收款记录表
                    var queryServiceFeeRecords = query.Select(x => new ServiceFeeRecordsEntity
                    {
                        BasicInformationId = x.BasicinformationId,
                        CostomerUnit = x.CostomerUnit,
                        MotorCade = x.MotorCade,
                        CarNum = x.CarNum,
                        SelfMadeNumber = x.SelfMadeNumber,
                        TerminalID = x.TerminalID,
                        EntryBusiness = x.EntryBusiness,
                        FirstSigner = x.FirstSigner,
                        FirstSigningTime = x.FirstSigningTime,
                        ReceivableAmount = x.ReceivablesMoney,
                        EntryAmount = x.Money,
                        EntryDate = x.EntryTime,
                        EntryType = x.EntryType,
                        CostType = x.FeeType,
                        NextTimePayDate = x.ServiceEndTime,
                        ThisTimePayDate = x.ServiceBeginTime,
                        PreferentialAmount = sfre.PreferentialAmount,
                        PreferentialMonths = sfre.PreferentialMonths,
                        IsAbnormal = sfre.IsAbnormal,
                        Remarks = x.Remarks,
                        CheckStatus = sfre.CheckStatus,
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = x.Creator,
                        EquipmentName = x.EquipmentName,
                        InstallDate = x.InstallDate,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.DepartmentName,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        FirstSignerId = x.FirstSignerId,
                        MarketFee = x.MarketFee,
                        InstallId = x.InstallId,
                        IndustryCustomerAccountId = x.IndustryCustomerAccountId
                    });

                    _context.ServiceFeeRecords.AddRange(queryServiceFeeRecords);

                }
                else if (feeType == "安装费")
                {

                    //将审核的客户数据传进新装回款记录表
                    var queryInstallPayment = query.Select(x => new InstallPaymentEntity
                    {
                        BasicInformationId = x.BasicinformationId,
                        CostomerUnit = x.CostomerUnit,
                        MotorCade = x.MotorCade,
                        CarNum = x.CarNum,
                        SelfMadeNumber = x.SelfMadeNumber,
                        TerminalID = x.TerminalID,
                        EntryBusiness = x.EntryBusiness,
                        FirstSigner = x.FirstSigner,
                        FirstSigningTime = x.FirstSigningTime,
                        EntryAmount = x.Money,
                        EntryDate = x.EntryTime,
                        EntryType = x.EntryType,
                        CostType = x.FeeType,
                        NextTimePayDate = x.ServiceEndTime,
                        PreferentialAmount = sfre.PreferentialAmount,
                        IsAbnormal = sfre.IsAbnormal,
                        Remarks = x.Remarks,
                        CheckStatus = sfre.CheckStatus,
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = x.Creator,
                        EquipmentName = x.EquipmentName,
                        InstallDate = x.InstallDate,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.DepartmentName,
                        InstallFee = x.InstallFee,
                        BusinessId = x.BusinessId,
                        Business = x.Business,
                        EntryBusinessId = x.EntryBusinessId,
                        FirstSignerId = x.FirstSignerId,
                        MarketFee = x.MarketFee,
                        InstallAccountId = x.InstallAccountId,
                        IndustryCustomerAccountId = x.IndustryCustomerAccountId
                    });
                    _context.InstallPayment.AddRange(queryInstallPayment);
                }

                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = DateTime.Now;
                    ent.AuditState = "已审核";
                    ent.AuditStateRemarks = "该客户于" + string.Format("{0:g}", DateTime.Now) + "由" + updater + "已审核";
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                boolFlag=await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 行业客户入账审核-取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> CancelAuditAsync(string id, string updater)
        {

            var industryCustomerAccountId = _context.IndustryCustomerMessage.Where(s => s.Id == id).Select(x=>x.IndustryCustomerAccountId).FirstOrDefault();

            //将行业信息表中该入帐单的车辆数据查出来
            var queryIndustryCustomerMessage =await _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted && x.AuditState== "已审核").ToListAsync();

            var boolFlag = false;
            
            using (var transaction = _context.Database.BeginTransaction())
            {
                var feeType = queryIndustryCustomerMessage.Select(x => x.FeeType).FirstOrDefault();
                if (feeType == "服务费")
                {
                    //将服务费收款记录表中该入帐单的车辆数据查出来
                    var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();

                    //当前客户在服务费收款表中存在已经被审核的车辆时不能取消审核
                    if (queryServiceFeeRecords.Any(x => x.CheckStatus == "已审核"))
                    {
                        return false;
                    }
                    _context.ServiceFeeRecords.RemoveRange(queryServiceFeeRecords); 
                    
                }
                else if (feeType == "安装费")
                {
                    //将新装回款表中该入帐单的车辆数据查出来
                    var queryInstallPayment =await _context.InstallPayment.Where(x => industryCustomerAccountId.Equals(x.IndustryCustomerAccountId) && !x.IsDeleted).ToListAsync();
                   
                    //当前客户在新装回款里存在已经被审核的车辆时不能取消审核
                    if (queryInstallPayment.Any(x => x.CheckStatus == "已审核"))
                    {
                        return false;
                    }

                    //删除新装回款表里的数据
                    _context.InstallPayment.RemoveRange(queryInstallPayment);
                }

                //将行业信息表的状态进行更改
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = DateTime.Now;
                    ent.AuditState = "已入账,未审核";
                    ent.AuditStateRemarks = " ";
                }
                //修改行业客户信息表的数据
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                boolFlag=await _context.SaveChangesAsync() > 0;
                transaction.Commit();
             }
            return boolFlag;
        }

        /// <summary>
        /// 行业客户入账审核-查找需要退回的客户名称
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public IndustryCustomerMessageDto BouncedAsync(string id)
        {
            //查出当前入账id
            var industryCustomerAccountId = _context.IndustryCustomerMessage.Where(x => x.Id == id).Select(x => x.IndustryCustomerAccountId).FirstOrDefault();

            IndustryCustomerMessageDto icmd = new();
            icmd.IndustryCustomerAccountId = industryCustomerAccountId;
            return icmd;
        }

        /// <summary>
        /// 行业客户入账审核-退回操作说明
        /// </summary>
        /// <param name="auditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> BouncedExplainAsync(string auditStateRemarks, string industryCustomerAccountId, string updater)
        {

            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted).ToList();
                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = DateTime.Now;
                    ent.AuditState = "退回";
                    ent.AuditStateRemarks = updater + "在" + string.Format("{0:g}", DateTime.Now) + "退回该数据，理由：" + auditStateRemarks;
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                transaction.Commit();
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 行业客户入账分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async  Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters)
        {
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && (x.AuditState == "已审核" || x.AuditState == "已入账,未审核"));

            //对行业客户信息数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            //对行业客户信息数据进行过滤
            if (filters.CostomerType.IsNotBlank())
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerType.Equals(filters.CostomerType));
            }

            var queryServiceFeeRecords = await _context.ServiceFeeRecords.Where(x => x.IndustryCustomerAccountId != null && !x.IsDeleted).ToListAsync();

            var queryInstallPayment = await _context.InstallPayment.Where(x => x.IndustryCustomerAccountId != null && !x.IsDeleted).ToListAsync();

            var queriesList = queryIndustryCustomerMessage.ToList();

            foreach (var item in queriesList)
            {
                if (item.FeeType == "服务费")
                {
                    if (queryServiceFeeRecords.Any(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId))
                    {
                        if (queryServiceFeeRecords.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CheckStatus == "已审核").Count() == 0)
                        {
                            item.AuditState = "未审核";
                        }
                        else if (queryServiceFeeRecords.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CheckStatus != "已审核").Count() == 0)
                        {
                            item.AuditState = "已审核";
                        }
                        else
                        {
                            item.AuditState = "部分未审核";
                        }
                    }
                    else
                    {
                        item.AuditState = "金额未审核";
                    }
                }
                else
                {
                    if (queryInstallPayment.Any(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId))
                    {
                        if (queryInstallPayment.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CheckStatus == "已审核").Count() == 0)
                        {
                            item.AuditState = "未审核";
                        }
                        else if (queryInstallPayment.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CheckStatus != "已审核").Count() == 0)
                        {
                            item.AuditState = "已审核";
                        }
                        else
                        {
                            item.AuditState = "部分未审核";
                        }
                    }
                    else
                    {
                        item.AuditState = "金额未审核";
                    }
                }
            }

            queryIndustryCustomerMessage = queriesList.AsQueryable();

            //对行业客户信息数据进行过滤
            if (filters.AuditState.IsNotBlank() && filters.AuditState != "全部")
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.AuditState.Equals(filters.AuditState));
            }
            else
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.AuditState != "已审核");
            }

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var queryCarCount = from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                     EntryMoney=grp.Sum(x => x.Money),
                                     grp.Key.IndustryCustomerAccountId,
                                     CarCount = grp.Count(),
                                 };
            var query = (from m in queryIndustryCustomerMessage.OrderBy(x => x.FirstSigningTime)
                               join c in queryCarCount on m.IndustryCustomerAccountId equals c.IndustryCustomerAccountId
                               select new
                               {
                                   m.Id,
                                   m.CostomerUnit,
                                   m.FeeType,
                                   c.EntryMoney,
                                   m.EntryType,
                                   m.EntryTime,
                                   m.EntryBusiness,
                                   m.AuditState,
                                   m.AuditStateRemarks,
                                   m.CostomerType,
                                   m.IndustryCustomerAccountId,
                                   c.CarCount,
                               }).ToList();

            var queryGroup = query.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First());
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroup.Select(x => new IndustryCustomerMessageDto
            {
                Id=x.Id,
                CostomerUnit=x.CostomerUnit,
                FeeType=x.FeeType,
                CostomerType=x.CostomerType,
                EntryMoney=x.EntryMoney,
                EntryType=x.EntryType,
                EntryTime=x.EntryTime,
                EntryBusiness=x.EntryBusiness,
                AuditState=x.AuditState,
                AuditStateRemarks=x.AuditStateRemarks,
                CarCount=x.CarCount,
                IndustryCustomerAccountId=x.IndustryCustomerAccountId,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = queryList.ToList(),
                records = queryGroup.Count(),
                page = filters.page,
                pagesize = filters.rows
            }; ;
        }
    }
}
