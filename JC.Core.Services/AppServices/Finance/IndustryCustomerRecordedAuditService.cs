using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Finance;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Customer;
using Jcts.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
                    ent.EntryAuditState = "已审核";
                    ent.DetailAuditState = "未审核";
                    ent.EntryAuditStateRemarks = "该客户于" + string.Format("{0:g}", DateTime.Now) + "由" + updater + "已审核";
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
            var queryIndustryCustomerMessage =await _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted && x.EntryAuditState== "已审核").ToListAsync();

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
                    ent.EntryAuditState = "已入账,未审核";
                    ent.DetailAuditState = "金额未审核";
                    ent.EntryAuditStateRemarks = " ";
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
        /// <param name="entryAuditStateRemarks">退回说明</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> BouncedExplainAsync(string entryAuditStateRemarks, string industryCustomerAccountId, string updater)
        {

            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) && !x.IsDeleted).ToList();
                //修改行业客户信息表的车辆审核状态
                foreach (var ent in queryIndustryCustomerMessage)
                {
                    ent.Updater = updater;
                    ent.UpdateTime = DateTime.Now;
                    ent.EntryAuditState = "退回";
                    ent.EntryAuditStateRemarks = updater + "在" + string.Format("{0:g}", DateTime.Now) + "退回该数据，理由：" + entryAuditStateRemarks;
                }
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                transaction.Commit();
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<bool> ImportExcel(IndustryCustomerRecordedFilters filters)
        {
            int count = 0;

            var queryIndustryCustomerMessage = QueryFilterData(filters);

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var queryCarCount = from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                    EntryMoney = grp.Sum(x => x.Money),
                                    grp.Key.IndustryCustomerAccountId,
                                    CarCount = grp.Count(),
                                };
            var query = await (from m in queryIndustryCustomerMessage.OrderBy(x => x.FirstSigningTime)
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
                             m.EntryAuditState,
                             m.EntryAuditStateRemarks,
                             m.CostomerType,
                             m.IndustryCustomerAccountId,
                             m.CreateDateTime,
                             m.DetailAuditState,
                             c.CarCount,
                         }).ToListAsync();

            var queryGroup = query.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First());

            var queryData = queryGroup.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                FeeType = x.FeeType,
                CostomerType = x.CostomerType,
                EntryMoney = x.EntryMoney,
                EntryType = x.EntryType,
                EntryTime = x.EntryTime,
                EntryBusiness = x.EntryBusiness,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                CarCount = x.CarCount,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                CreateDateTime = x.CreateDateTime,
                DetailAuditState = x.DetailAuditState,
            }).ToList();

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("客户单位", typeof(string));
            dt.Columns.Add("审核状态", typeof(string));
            dt.Columns.Add("客户类型", typeof(string));
            dt.Columns.Add("回款类型", typeof(string));
            dt.Columns.Add("入账车辆总数", typeof(string));
            dt.Columns.Add("入账总金额", typeof(string));
            dt.Columns.Add("入账业务员", typeof(string));
            dt.Columns.Add("入账时间", typeof(string));
            dt.Columns.Add("入账方式", typeof(string));
            dt.Columns.Add("审核状态备注", typeof(string));

            foreach (IndustryCustomerMessageDto ve in queryData)
            {
                //添加Excel值
                DataRow row = dt.NewRow();
                row["客户单位"] = ve.CostomerUnit;
                row["审核状态"] = ve.DetailAuditState;
                row["客户类型"] = ve.CostomerType;
                row["回款类型"] = ve.FeeType;
                row["入账车辆总数"] = ve.CarCount;
                row["入账总金额"] = ve.EntryMoney;
                row["入账业务员"] = ve.EntryBusiness;
                row["入账时间"] = ve.EntryTime == null ? "" : Convert.ToDateTime(ve.EntryTime).ToString("yyyy-MM-dd");
                row["入账方式"] = ve.EntryType;
                row["审核状态备注"] = ve.EntryAuditStateRemarks;

                dt.Rows.Add(row);
            }
            //IO文件流
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "财务基础资料.xls";
            //引用样式
            ExcelHelper eh = new(path);
            var sheetname = "行业客户入账审核表";//title
            count = eh.DataTableToExcel(dt, sheetname, true, "A2:L2");

            if (count == 0 || count == -1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 行业客户入账分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async  Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters)
        {
            var queryIndustryCustomerMessage = QueryFilterData(filters);

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var queryCarCount = from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                     EntryMoney=grp.Sum(x => x.Money),
                                     grp.Key.IndustryCustomerAccountId,
                                     CarCount = grp.Count(),
                                 };
            var query = await (from m in queryIndustryCustomerMessage.OrderBy(x => x.FirstSigningTime)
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
                                   m.EntryAuditState,
                                   m.EntryAuditStateRemarks,
                                   m.DetailAuditState,
                                   m.CostomerType,
                                   m.IndustryCustomerAccountId,
                                   c.CarCount,
                               }).ToListAsync();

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
                EntryAuditState=x.EntryAuditState,
                DetailAuditState = x.DetailAuditState,
                EntryAuditStateRemarks =x.EntryAuditStateRemarks,
                CarCount=x.CarCount,
                IndustryCustomerAccountId=x.IndustryCustomerAccountId,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = queryList.ToList(),
                records = queryGroup.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<IndustryCustomerMessageEntity> QueryFilterData(IndustryCustomerRecordedFilters filters)
        {
            var query = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && (x.EntryAuditState == "已审核" || x.EntryAuditState == "已入账,未审核"));

            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }

            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType.Equals(filters.CostomerType));
            }

            if (filters.DetailAuditState.IsNotBlank() && filters.DetailAuditState != "全部")
            {
                query = query.Where(x => x.DetailAuditState == filters.DetailAuditState);
            }
            else
            {
                query = query.Where(x => x.DetailAuditState != "已审核");
            }

            return query;
        }
    }
}
