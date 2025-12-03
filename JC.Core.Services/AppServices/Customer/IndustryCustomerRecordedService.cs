using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Customer;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Customer;
using JctsSafe.Core.Infrastructure.Utilities;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static log4net.Appender.RollingFileAppender;

namespace JC.Core.Services.AppServices.Customer
{
    public class IndustryCustomerRecordedService : IIndustryCustomerRecordedService
    {
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>   
        public IndustryCustomerRecordedService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 行业客户入账分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> SearchAsync(IndustryCustomerRecordedFilters filters)
        {
            if (filters == null)
                return new PagedResult<IndustryCustomerMessageDto>(1, 0);

            //查询行业客户信息数据
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(item => !item.IsDeleted);

            var abnormalEntryCount = (queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "退回").ToList()).GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).Count();

            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            if (filters.BelongingBusinessIdArray != null && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var userList = await _context.Users.Where(x => filters.BelongingBusinessIdArray.Contains(x.Id)).Select(x => x.RealName).ToListAsync();
                //拥有查看个人车辆所有的角色时放出所有个人车辆的数据
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(item => (filters.IsPrivateCarFlag && item.CarType == "个人车辆") || userList.Contains(item.Creator) || (filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId) || filters.BelongingBusinessIdArray.Contains(item.EntryBusinessId)));
            }

            if (filters.IsOnAbnormalEntryCount == "true")
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "退回");
            }
            else
            {
                //对行业客户信息数据进行过滤
                if (filters.CostomerUnit.IsNotBlank())
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                }
                //对个人客户信息数据进行过滤
                if (filters.PersonalCostomerUnit.IsNotBlank())
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(filters.PersonalCostomerUnit));
                }
                //对入账方式进行过滤
                if (filters.EntryType.IsNotBlank())
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryType == filters.EntryType);
                }
                if (filters.EntryAuditState.IsNotBlank() && filters.EntryAuditState != "全部")
                {
                    queryIndustryCustomerMessage = filters.EntryAuditState switch
                    {
                        "明细未审核" => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "已审核"),
                        "已审核" => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "已审核" && x.DetailAuditState == "已审核"),
                        _ => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == filters.EntryAuditState)
                    };
                }
                else if (filters.EntryAuditState != "全部")
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "未入账");
                }
                if (filters.EntryBusinessId.IsNotBlank())
                {
                    var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.EntryBusinessId);
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryBusiness == users.RealName || x.Creator == users.RealName);
                }
                if (filters.RealityCollectionPeopleId.IsNotBlank())
                {
                    var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.RealityCollectionPeopleId);
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.RealityCollectionPeople == users.RealName);
                }
                if (filters.StartEntryTime != null)
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryTime.Value >= filters.StartEntryTime);
                }
                if (filters.EndEntryTime != null)
                {
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryTime.Value <= filters.EndEntryTime);
                }
                //对数据来源进行过滤
                if (filters.DataSourceStr.IsNotBlank() && filters.DataSourceStr != "全部")
                {
                    DataSourceType dataSource;
                    if (filters.DataSourceStr == "PC")
                    {
                        dataSource = DataSourceType.PC;
                    }
                    else
                    {
                        dataSource = DataSourceType.DingTalk;
                    }
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.DataSource == dataSource);
                }
            }

            var queryIndustryCustomerMessageList = await queryIndustryCustomerMessage.ToListAsync();

            List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = queryIndustryCustomerMessageList;

            if (filters.CarNum != null)
            {
                industryCustomerMessageEntityList = queryIndustryCustomerMessageList.Where(x => x.CarNum.Contains(filters.CarNum)).ToList();
            }

            //按照入账id分组只取第一条达到去重的效果
            var queryGroup = industryCustomerMessageEntityList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();

            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryGroup = queryGroup.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                }
                else
                {
                    queryGroup = queryGroup.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..])).ToList();
                }
            }
            else
            {
                queryGroup = queryGroup.OrderByDescending(x => x.CreateDateTime).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroup.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                CostomerUnit = x.CostomerUnit,
                FeeType = x.FeeType,
                EntryType = x.EntryType,
                EntryBusiness = x.EntryBusiness.IsNotBlank() ? x.EntryBusiness : x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                CarType = x.CarType,
                EntryTime = x.EntryTime,
                MemberShipGroup = x.MemberShipGroup,
                CostomerType = x.CostomerType,
                FirstSigningTime = x.FirstSigningTime,
                FirstSigner = x.FirstSigner,
                BelongingBusiness = x.BelongingBusiness,
                EntryAuditState = x.EntryAuditState == "已审核" ? (x.DetailAuditState == "已审核" ? "已审核" : "明细未审核" ): x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                DataSourceStr = x.DataSource == DataSourceType.PC ? "PC" : "钉钉",
            }).Skip(skip).Take(filters.rows).ToList();

            var industryCustomerAccountIdArray = queryGroup.Select(x => x.IndustryCustomerAccountId).ToArray();

            var totalMoney = queryIndustryCustomerMessageList.Where(x=>industryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId)).Sum(x => x.Money);
            var totalCar= queryIndustryCustomerMessageList.Where(x => industryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId)).ToList().Count;

            foreach (var item in queryList)
            {
                var query = queryIndustryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId).ToList();
                item.CarCount = query.Count;
                item.ReceivablesMoney = query.Sum(x => x.Money);
                item.TotalMoney = totalMoney;
                item.TotalCar = totalCar;
                item.AbnormalEntryCount = abnormalEntryCount;
            }

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = queryList.ToList(),
                records = queryGroup.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        public async Task<string> ExportExcel(IndustryCustomerRecordedFilters filters)
        {
            if (filters == null)
                return "查询条件为空";

            //查询行业客户信息数据
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(item => !item.IsDeleted);

            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            if (filters.BelongingBusinessIdArray != null && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                //拥有查看个人车辆所有的角色时放出所有个人车辆的数据
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(item => (filters.IsPrivateCarFlag && item.CarType == "个人车辆") || (filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId) || filters.BelongingBusinessIdArray.Contains(item.EntryBusinessId)));
            }

            //对行业客户信息数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            //对个人客户信息数据进行过滤
            if (filters.PersonalCostomerUnit.IsNotBlank())
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(filters.PersonalCostomerUnit));
            }
            //对入账方式进行过滤
            if (filters.EntryType.IsNotBlank())
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryType == filters.EntryType);
            }
            if (filters.EntryAuditState.IsNotBlank() && filters.EntryAuditState != "全部")
            {
                queryIndustryCustomerMessage = filters.EntryAuditState switch
                {
                    "明细未审核" => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "已审核"),
                    "已审核" => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "已审核" && x.DetailAuditState == "已审核"),
                    _ => queryIndustryCustomerMessage.Where(x => x.EntryAuditState == filters.EntryAuditState)
                };
            }
            else if (filters.EntryAuditState != "全部")
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryAuditState == "未入账");
            }
            if (filters.EntryBusinessId.IsNotBlank())
            {
                var users = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.EntryBusinessId);
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryBusiness == users.RealName || x.Creator == users.RealName);
            }
            if (filters.StartEntryTime != null)
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryTime.Value >= filters.StartEntryTime);
            }
            if (filters.EndEntryTime != null)
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.EntryTime.Value <= filters.EndEntryTime);
            }
            //对数据来源进行过滤
            if (filters.DataSourceStr.IsNotBlank() && filters.DataSourceStr != "全部")
            {
                DataSourceType dataSource;
                if (filters.DataSourceStr == "PC")
                {
                    dataSource = DataSourceType.PC;
                }
                else
                {
                    dataSource = DataSourceType.DingTalk;
                }
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.DataSource == dataSource);
            }
            if (filters.CarNum != null)
            {
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CarNum.Contains(filters.CarNum));
            }

            var queryList = await queryIndustryCustomerMessage.OrderBy(x => x.IndustryCustomerAccountId).OrderBy(x=>x.EntryTime).ToListAsync();

            try
            {
                if (queryList.Count > 0)
                {

                    DataTable dt = new();
                    dt.Columns.Add("账单id(相同id为同一个入账单)", typeof(string));
                    dt.Columns.Add("入账状态", typeof(string));
                    dt.Columns.Add("数据来源", typeof(string));
                    dt.Columns.Add("客户名称", typeof(string));
                    dt.Columns.Add("客户类型", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("车载号", typeof(string));
                    dt.Columns.Add("车类型", typeof(string));
                    dt.Columns.Add("费用类型", typeof(string));
                    dt.Columns.Add("安装费", typeof(string));
                    dt.Columns.Add("服务费", typeof(string));
                    dt.Columns.Add("服务起始时间", typeof(string));
                    dt.Columns.Add("服务截至时间", typeof(string));
                    dt.Columns.Add("月份", typeof(string));
                    dt.Columns.Add("优惠金额", typeof(string));
                    dt.Columns.Add("优惠月数", typeof(string));
                    dt.Columns.Add("创建人", typeof(string));
                    dt.Columns.Add("备注", typeof(string));
                    dt.Columns.Add("账单总金额", typeof(string));
                    dt.Columns.Add("入账金额", typeof(string));
                    dt.Columns.Add("入账人", typeof(string));
                    dt.Columns.Add("入账时间", typeof(string));
                    dt.Columns.Add("入账方式", typeof(string));
                    dt.Columns.Add("实际收款人", typeof(string));
                    dt.Columns.Add("入账备注", typeof(string));

                    foreach (IndustryCustomerMessageEntity ve in queryList)
                    {
                        DataRow row = dt.NewRow();
                        row["账单id(相同id为同一个入账单)"] = ve.IndustryCustomerAccountId;
                        row["入账状态"] = ve.EntryAuditState;
                        row["数据来源"] = ve.DataSource == DataSourceType.PC ? "PC" : "钉钉";
                        row["客户名称"] = ve.CostomerUnit;
                        row["客户类型"] = ve.CostomerType;
                        row["车牌号"] = ve.CarNum;
                        row["车载号"] = ve.TerminalID;
                        row["车类型"] = ve.CarType;
                        row["费用类型"] = ve.FeeType;
                        row["安装费"] = ve.InstallFee;
                        row["服务费"] = ve.ServiceFee;
                        row["服务起始时间"] = ve.ServiceBeginTime == null ? "" : Convert.ToDateTime(ve.ServiceBeginTime).ToString("yyyy-MM-dd");
                        row["服务截至时间"] = ve.ServiceEndTime == null ? "" : Convert.ToDateTime(ve.ServiceEndTime).ToString("yyyy-MM-dd");
                        row["月份"] = ve.Month;
                        row["优惠金额"] = ve.PreferentialAmount;
                        row["优惠月数"] = ve.PreferentialMonths;
                        row["创建人"] = ve.Creator;
                        row["备注"] = ve.Remarks;
                        row["账单总金额"] = ve.ReceivablesMoney;
                        row["入账金额"] = ve.EntryMoney;
                        row["入账人"] = ve.EntryBusiness;
                        row["入账时间"] = ve.EntryTime == null ? "" : Convert.ToDateTime(ve.EntryTime).ToString("yyyy-MM-dd");
                        row["入账方式"] = ve.EntryType;
                        row["实际收款人"] = ve.RealityCollectionPeople;
                        row["入账备注"] = ve.EntryRemarks;
                        dt.Rows.Add(row);
                    }
                    var fileName = "车辆入账单";

                    var guid = Guid.NewGuid().ToString("N");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
                    var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

                    if (flag)
                    {
                        return "导出成功" + getpath;
                    }
                    else
                    {
                        return "导出失败";
                    }

                }
                else
                {
                    return "要导的数据为空";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("UploadFiles Exception: " + ex.Message);
                return "导出失败" + ex.ToString();
            }
        }


        /// <summary>
        /// 行业客户入账查看付款申请
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public IndustryCustomerRecordedSelectDto SearchPaymentFiled(string id)
        {
            //查询行业客户信息表里面对应母表传过来的Id的客户名称
            var queryCostomerUnit = (from s in _context.IndustryCustomerMessage
                                     where s.Id == id && !s.IsDeleted
                                     select new { 
                                         s.CostomerUnit,
                                         s.FeeType,
                                         s.BusinessContacts,
                                         s.ReceivablesMoney,
                                         s.IndustryCustomerAccountId,
                                         s.EntryMoney,
                                     }).ToList();

            var queryCarCount = from b in _context.IndustryCustomerMessage
                                where b.IndustryCustomerAccountId == queryCostomerUnit.Select(x=>x.IndustryCustomerAccountId).FirstOrDefault()
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                    grp.Key.IndustryCustomerAccountId,
                                };
            var money= queryCostomerUnit.Select(x => x.ReceivablesMoney).FirstOrDefault();
            var entryMoney = queryCostomerUnit.Select(x => x.EntryMoney).FirstOrDefault();
            var industryCustomerAccountId = queryCarCount.Select(x => x.IndustryCustomerAccountId).FirstOrDefault();

            IndustryCustomerRecordedSelectDto icrs = new();

            icrs.CostomerUnit = queryCostomerUnit.Select(x => x.CostomerUnit).FirstOrDefault();
            icrs.FeeType = queryCostomerUnit.Select(x => x.FeeType).FirstOrDefault();
            icrs.BusinessContacts = queryCostomerUnit.Select(x=>x.BusinessContacts).FirstOrDefault();
            icrs.NowTime = DateTime.Now.ToString("yyyy年MM月dd日");
            icrs.NowTimeYear = DateTime.Now.Year.ToString();
            icrs.AllMoney = money == 0 ? entryMoney.Value : money;
            icrs.AllMoneyChinese = ConvertToChinese(money);
            icrs.IndustryCustomerAccountId = industryCustomerAccountId;
            return icrs;
        }


        /// <summary>
        /// 行业客户入账查看付款申请车辆信息
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        public List<IndustryCustomerMessageDto> GetPaymentFiledList(string industryCustomerAccountId)
        {
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId.Equals(industryCustomerAccountId) ).OrderByDescending(x=>x.CarNum);

            var queryList = queryIndustryCustomerMessage.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                MotorCade=x.MotorCade,
                CarNum=x.CarNum,
                TerminalID=x.TerminalID,
                ServiceBeginTime=x.ServiceBeginTime,
                ServiceEndTime=x.ServiceEndTime,
                Month=x.Month,
                InstallFee=x.InstallFee,
                ServiceFee=x.ServiceFee,
                Money=x.Money,
                PreferentialAmount=x.PreferentialAmount,
                PreferentialMonths=x.PreferentialMonths,
                Remarks =x.Remarks,
            }).ToList();

            return queryList;
        }

        /// <summary>
        /// 返回添加页面参数
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public IndustryCustomerMessageEditFilters GetAdd(IndustryCustomerMessageEditFilters dto)
        {
            dto.CarType = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == dto.IndustryCustomerAccountId).Select(x => x.CarType).FirstOrDefault();
            return dto;
        }

        /// <summary>
        /// 行业客户入账查看入账
        /// <param name="id">id</param>
        /// </summary>
        public IndustryCustomerRecordedEntryDto SearchRecorded(string id)
        {
            //查出当前的入账id
            var queryIndustryCustomerAccountId = _context.IndustryCustomerMessage.Where(x => x.Id == id).Select(x => x.IndustryCustomerAccountId).FirstOrDefault();

            //根据入账id查询入账明细信息
            var quereyIndustryRecordedDetails = _context.IndustryRecordedDetails.Where(d => d.IndustryCustomerAccountId == queryIndustryCustomerAccountId && !d.IsDeleted).Select(d => new IndustryRecordedDetailsEntity { EntryMoney = d.EntryMoney}).ToList();

            //求出已入账的总金额
            decimal entryMoneySum = quereyIndustryRecordedDetails.Sum(x => x.EntryMoney);
            
            //根据入账id查询客户车辆的信息
            var queryIndustryCustomerMessage = (from s in _context.IndustryCustomerMessage
                                                where s.IndustryCustomerAccountId == queryIndustryCustomerAccountId && !s.IsDeleted && s.DataSource == DataSourceType.PC
                                                select new
                                                {
                                                    s.CostomerUnit,
                                                    s.FeeType,
                                                    s.MemberShipGroup,
                                                    s.Money,
                                                    s.FirstSigningTime,
                                                    s.Id,
                                                    s.ReceivablesMoney,
                                                    s.IndustryCustomerAccountId,
                                                    s.PreferentialMonths,
                                                    s.PreferentialAmount,
                                                    s.EntryRemarks
                                                }).ToList();

            //统计车辆数
            var queryCarCount = (from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                    grp.Key.IndustryCustomerAccountId,
                                    CarCount = grp.Count(),
                                }).ToList();

            var query =(from m in queryIndustryCustomerMessage.OrderBy(x => x.FirstSigningTime)
                        join c in queryCarCount on m.IndustryCustomerAccountId equals c.IndustryCustomerAccountId
                        select new
                              {
                                  m.Id,
                                  m.CostomerUnit,
                                  m.ReceivablesMoney,
                                  m.MemberShipGroup,
                                  m.FeeType,
                                  c.CarCount,
                                  m.IndustryCustomerAccountId,
                                  m.PreferentialAmount,
                                  m.PreferentialMonths,
                                  m.EntryRemarks,
                              }).ToList();

            //根据入账id分组只取第一条达到去重的效果
            var queryGroup = query.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First());

            IndustryCustomerRecordedEntryDto icre = new()
            {
                CostomerUnit = queryGroup.Select(x => x.CostomerUnit).FirstOrDefault(),
                FeeType = queryGroup.Select(x => x.FeeType).FirstOrDefault(),
                ReceivablesMoney = queryGroup.Select(x => x.ReceivablesMoney).FirstOrDefault(),
                MemberShipGroup = queryGroup.Select(x => x.MemberShipGroup).FirstOrDefault(),
                EntryRemarks = queryGroup.Select(x => x.EntryRemarks).FirstOrDefault()
            };
            icre.FeeType = queryGroup.Select(x => x.FeeType).FirstOrDefault();
            icre.IndustryCustomerAccountId = queryGroup.Select(x => x.IndustryCustomerAccountId).FirstOrDefault();
            icre.CarCount = queryGroup.Select(x => x.CarCount).FirstOrDefault();
            icre.PreferentialAmount = query.Sum(x=>x.PreferentialAmount);
            icre.PreferentialMonths = query.Sum(x => x.PreferentialMonths); 
            icre.NotReceivedMoney = icre.ReceivablesMoney - entryMoneySum;
            icre.ReceivedMoney = entryMoneySum;
            return icre;
        }

        /// <summary>
        /// 行业客户入账编辑付款申请
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public IndustryCustomerRecordedEditFiledDto SearchEditFiled(string id)
        {
            //查出当前的入账id
            var queryIndustryCustomerAccountId = (from s in _context.IndustryCustomerMessage
                                                  where s.Id == id
                                                  select new { s.IndustryCustomerAccountId }).ToList();

            var IndustryCustomerAccountId = queryIndustryCustomerAccountId[0].IndustryCustomerAccountId.ToString();

            //根据入账id查询客户车辆的信息
            var queryIndustryCustomerMessage = (from s in _context.IndustryCustomerMessage
                                                where s.IndustryCustomerAccountId == IndustryCustomerAccountId && !s.IsDeleted && s.DataSource == DataSourceType.PC
                                                select new
                                                {
                                                    s.IndustryCustomerAccountId,
                                                    s.CostomerUnit,
                                                    s.MemberShipGroup,
                                                    s.CostomerType,
                                                    s.CarNum,
                                                    s.Id,
                                                    s.ReceivablesMoney,
                                                    s.FeeType,
                                                }).ToList();

            var queryCarCount = from b in queryIndustryCustomerMessage
                                group b by new { b.IndustryCustomerAccountId } into grp
                                select new
                                {
                                    grp.Key.IndustryCustomerAccountId,
                                    CarCount = grp.Count(),
                                };

            var query = (from b in queryIndustryCustomerMessage
                         join c in queryCarCount on b.IndustryCustomerAccountId equals c.IndustryCustomerAccountId
                         select new
                         {
                             b.ReceivablesMoney,
                             b.IndustryCustomerAccountId,
                             b.Id,
                             b.CostomerUnit,
                             b.MemberShipGroup,
                             b.CostomerType,
                             b.CarNum,
                             b.FeeType,
                             c.CarCount,
                         }).ToList();

            //给车牌号信息字符串赋值
            var CarNum = "";
            foreach (var item in queryIndustryCustomerMessage)
            {
                CarNum = item.CarNum + "," + CarNum;
            }
            var queryGroup = query.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First());

            IndustryCustomerRecordedEditFiledDto icrefd = new()
            {
                Id = queryGroup.Select(x => x.Id).FirstOrDefault(),
                CostomerUnit = queryGroup.Select(x => x.CostomerUnit).FirstOrDefault(),
                MemberShipGroup = queryGroup.Select(x => x.MemberShipGroup).FirstOrDefault(),
                CostomerType = queryGroup.Select(x => x.CostomerType).FirstOrDefault(),
                IndustryCustomerAccountId = queryGroup.Select(x => x.IndustryCustomerAccountId).FirstOrDefault(),
                SelectedCarMessage = CarNum,
                CarCount = queryGroup.Select(x => x.CarCount).FirstOrDefault(),
                Money = queryGroup.Select(x => x.ReceivablesMoney).FirstOrDefault(),
                FeeType = queryGroup.Select(x => x.FeeType).FirstOrDefault()
            };
            return icrefd;
        }

        /// <summary>
        /// 查看付款申请车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public List<IndustryCustomerMessageDto> FindFiledCar(IndustryCustomerMessageEditFilters filters)
        {
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId.Equals(filters.IndustryCustomerAccountId) ).OrderByDescending(x=>x.CarNum);
            var querySum = from i in queryIndustryCustomerMessage
                           group i by new { i.IndustryCustomerAccountId } into grp
                           select new
                           {
                               ReceivablesMoney = grp.Sum(x => x.Money),
                               grp.Key.IndustryCustomerAccountId,
                           };
            var averageMoeny = 0.00m;
            //初始化安装费跟服务费
            decimal? serviceFee = 0.00m;
            decimal? installFee = 0.00m;
            var moner = querySum.Select(x => x.ReceivablesMoney).FirstOrDefault();
            //判断输入的金额跟数据库里的金额总和是否相等
            if (filters.Money != moner)
            {
                if (filters.Money != 0 && filters.CarCount != 0)
                {
                    //应收金额除于总车辆得到平均每辆车的金额
                    averageMoeny = filters.Money / Convert.ToDecimal(filters.CarCount);
                }

                //当应收金额是车辆数的刚好倍数时，没有小数点，就给平均金额加上小数点
                if (!averageMoeny.ToString().Contains("."))
                {
                    averageMoeny = Convert.ToDecimal(averageMoeny + ".0");
                }
                averageMoeny = averageMoeny < 0 ? 0 : averageMoeny;

                //再将字符串转为为Decimal类型并除于100得到我们最终想要的保留两位小数
                averageMoeny = Math.Floor(averageMoeny);

                //判断当前客户下的车辆是安装费还是服务费
                if (filters.FeeType == "服务费")
                {
                    serviceFee = averageMoeny;
                }
                else
                {
                    installFee = averageMoeny;
                }
            }

            var queryList = queryIndustryCustomerMessage.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                State = x.State,
                CostomerType = x.CostomerType,
                MemberShipGroup = x.MemberShipGroup,
                FirstSigningTime = x.FirstSigningTime,
                FirstSigner = x.FirstSigner,
                BelongingBusiness = x.BelongingBusiness,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                UseState = x.UseState,
                MotorCade = x.MotorCade,
                ServiceBeginTime = x.ServiceBeginTime,
                ServiceEndTime = x.ServiceEndTime,
                Month = x.Month,
                InstallFee = x.InstallFee,
                ServiceFee = x.ServiceFee,
                Money = x.Money,
                PreferentialAmount = x.PreferentialAmount,
                PreferentialMonths = x.PreferentialMonths,
                Remarks = x.Remarks,
                FeeType = x.FeeType,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                BelongingBusinessId = x.BelongingBusinessId,
                Creator = x.Creator,
                CreateDateTime = x.CreateDateTime,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                IsDeleted = x.IsDeleted,
                BasicinformationId = x.BasicinformationId,
                EntryBusiness = x.EntryBusiness,
                EntryMoney = x.EntryMoney,
                EntryTime = x.EntryTime,
                EntryType = x.EntryType,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                InstallAccountId = x.InstallAccountId,
                EntryBusinessId = x.EntryBusinessId,
                FirstSignerId = x.FirstSignerId,
            }).ToList();

            //统计数量，用来判断当前是否为最后一个集合
            int num = 0;
            //求出平均每辆车的金额后剩下的余数
            var balanceMoeny = Convert.ToDecimal(filters.Money) - ((queryIndustryCustomerMessage.Count()) * averageMoeny);

            //循环给金额赋值
            foreach (var item in queryList)
            {
                num++;
                //当余数不为零并且是最后一个集合是将余数加到金额上
                if (num == queryList.Count && balanceMoeny > 0)
                {
                    item.Money = averageMoeny == 0 ? item.Money : averageMoeny + balanceMoeny;
                    item.ServiceFee = serviceFee == 0 ? item.ServiceFee : serviceFee + balanceMoeny;
                    item.InstallFee = installFee == 0 ? item.InstallFee : installFee + balanceMoeny;
                }
                else
                {
                    item.Money = averageMoeny == 0 ? item.Money : averageMoeny;
                    item.ServiceFee = serviceFee == 0 ? item.ServiceFee : serviceFee;
                    item.InstallFee = installFee == 0 ? item.InstallFee : installFee;
                }
            }

            return queryList;
        }

        /// <summary>
        /// 向数据库存储客户信息数组
        /// </summary>
        /// <param name="customerArray">前端数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        public async Task<bool> StorageCustomerArray(List<IndustryCustomerMessageEntity> customerArray, string industryCustomerAccountId)
        {
            //前端数组的id数组
            string[] idArray = new string[customerArray.Count];
            //行业客户信息表的id数组
            int i = 0;
            decimal receivablesMoney = 0;
            var currentTime = DateTime.Now;
            foreach (var item in customerArray)
            {
                receivablesMoney += item.Money;
                item.CreateDateTime = currentTime;
                idArray[i] = item.Id;
                i += 1;
            }
          
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId.Equals( industryCustomerAccountId )).ToList();

            foreach (var ent in queryIndustryCustomerMessage)
            {
                if (idArray.Contains(ent.Id)) {

                    var item = customerArray.Where(x => x.Id == ent.Id).FirstOrDefault();
                    //将数据库里已经存在的车辆信息进行更改
                    if (item.Id.Equals(ent.Id))
                    {
                        ent.Id = item.Id;
                        ent.CostomerUnit = item.CostomerUnit;
                        ent.State = item.State;
                        ent.MemberShipGroup = item.MemberShipGroup;
                        ent.CostomerType = item.CostomerType;
                        ent.FirstSigner = item.FirstSigner;
                        ent.FirstSigningTime = item.FirstSigningTime;
                        ent.BelongingBusiness = item.BelongingBusiness;
                        ent.CarNum = item.CarNum;
                        ent.SelfMadeNumber = item.SelfMadeNumber;
                        ent.TerminalID = item.TerminalID;
                        ent.UseState = item.UseState;
                        ent.MotorCade = item.MotorCade;
                        ent.ServiceBeginTime = item.ServiceBeginTime;
                        ent.ServiceEndTime = item.ServiceEndTime;
                        ent.Month = item.Month;
                        ent.PreferentialMonths = item.PreferentialMonths;
                        ent.PreferentialAmount = item.PreferentialAmount;
                        ent.InstallFee = item.InstallFee;
                        ent.ServiceFee = item.ServiceFee;
                        ent.Money = item.Money;
                        ent.Remarks = item.Remarks;
                        ent.FeeType = item.FeeType;
                        ent.ServiceBeginTime = item.ServiceBeginTime;
                        ent.ReceivablesMoney = receivablesMoney;
                        ent.BusinessContacts = item.BusinessContacts;
                        ent.BelongingBusinessId = item.BelongingBusinessId;
                        ent.BasicinformationId = item.BasicinformationId;
                        ent.EntryType = item.EntryType;
                        ent.EntryTime = item.EntryTime;
                        ent.EntryMoney = item.EntryMoney;
                        ent.EntryBusiness = item.EntryBusiness;
                        //ent.EntryAuditStateRemarks = item.EntryAuditStateRemarks;
                        ent.IndustryCustomerAccountId = industryCustomerAccountId;
                        ent.InstallAccountId = item.InstallAccountId;
                        ent.EntryBusinessId = item.EntryBusinessId;
                        //当前修改人跟创建人为同一个
                        ent.Updater = item.Creator;
                        ent.UpdateTime = item.CreateDateTime;
                    }
                    
                }
                else
                {
                    //将前端操作删除的对数据库的数据进行逻辑删除
                    ent.IsDeleted = true;
                    ent.Updater = customerArray[0].Creator.ToString();
                    ent.UpdateTime = customerArray[0].CreateDateTime;
                }
            }
            var queryIndustryCustomerMessageIdArray = queryIndustryCustomerMessage.Select(x => x.Id).ToArray();//查出存在数据库数据的ID

            idArray = idArray.Where(x => !queryIndustryCustomerMessageIdArray.Contains(x)).ToArray();//查出前端返回的数组id里不存在数据库数据的ID（既新增的数据id）
            var industryCustomerMessageEntityList = customerArray.Where(x => !queryIndustryCustomerMessageIdArray.Contains(x.Id)).ToList();//查出前端返回的数组id里不存在数据库里的数据（既新增的数据id）
            foreach(var item in industryCustomerMessageEntityList)
            {
                item.CreateDateTime = DateTime.Now;
                item.Id = Guid.NewGuid().ToString("N");
                item.EntryAuditState = "未入账";
                item.DataSource = DataSourceType.PC;
                item.IndustryCustomerAccountId = industryCustomerAccountId;
            }

            //对新增的数据进行添加到库
            _context.IndustryCustomerMessage.AddRange(industryCustomerMessageEntityList);
             

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查询点击修改的车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<IndustryCustomerRecordedEditFiledDto> FindReviseCar(IndustryCustomerMessageEditFilters filters)
        {
            var industryCustomerMessage = await _context.IndustryCustomerMessage.FirstOrDefaultAsync(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.Id == filters.Id);

            IndustryCustomerRecordedEditFiledDto icmed = new()
            {
                Id = industryCustomerMessage?.Id,
                CarNum = industryCustomerMessage?.CarNum,
                TerminalID = industryCustomerMessage?.TerminalID,
                MotorCade = filters.MotorCade,
                Month = filters.Month,
                ServiceBeginTime = filters.ServiceBeginTime,
                ServiceEndTime = filters.ServiceEndTime,
                ServiceFee = filters.ServiceFee,
                InstallFee = filters.InstallFee,
                Money = filters.Money,
                PreferentialAmount = filters.PreferentialAmount,
                PreferentialMonths = filters.PreferentialMonths,
                Remarks = filters.Remarks
            };
            return icmed;
        }

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="customerArray">前端数组</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="fileName">导出表格名称</param>
        /// <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        public bool DownloadApplicationForm(List<IndustryCustomerMessageEntity> customerArray, string industryCustomerAccountId, string fileName, bool isDownloadSelfMadeNumber)
        {
            bool flag = false;
            try
            {
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId.Equals(industryCustomerAccountId));

                if (customerArray != null)
                {
                    //前端数组的id数组
                    string[] idArray = new string[customerArray.Count];
                    int i = 0;
                    foreach (var item in customerArray)
                    {
                        item.CreateDateTime = DateTime.Now;
                        idArray[i] = item.Id;
                        i += 1;
                    }
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => idArray.Contains(x.Id));
                }

                var query = queryIndustryCustomerMessage.Select(x => new IndustryCustomerMessageDto
                {
                    CostomerUnit = x.CostomerUnit,
                    FeeType = x.FeeType,
                    Id = x.Id,
                    MotorCade = x.MotorCade=="null"?"":x.MotorCade,
                    CarNum = x.CarNum,
                    TerminalID = x.TerminalID == "null" ? "" : x.TerminalID,
                    ServiceBeginTime = x.ServiceBeginTime,
                    ServiceEndTime = x.ServiceEndTime,
                    Month = x.Month,
                    ServiceFee = x.ServiceFee,
                    InstallFee = x.InstallFee,
                    Money = x.Money,
                    PreferentialAmount = x.PreferentialAmount,
                    PreferentialMonths = x.PreferentialMonths,
                    Remarks = x.Remarks == "null" ? "" : x.Remarks,
                    ReceivablesMoney = x.ReceivablesMoney == 0 ? x.EntryMoney.Value : x.ReceivablesMoney,
                    BusinessContacts = x.BusinessContacts == "null" ? "" : x.BusinessContacts,
                    SelfMadeNumber = x.SelfMadeNumber,
                });

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("序号", typeof(int));
                dt.Columns.Add("车队", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                if (isDownloadSelfMadeNumber)
                {
                    dt.Columns.Add("自编号", typeof(string));
                }
                dt.Columns.Add("终端Id", typeof(string));
                dt.Columns.Add("服务起始时间", typeof(string));
                dt.Columns.Add("服务截止时间", typeof(string));
                dt.Columns.Add("月份", typeof(string));
                dt.Columns.Add("服务费/年", typeof(string));
                dt.Columns.Add("设备费/年", typeof(string));
                dt.Columns.Add("金额", typeof(string));
                dt.Columns.Add("优惠金额", typeof(string));
                dt.Columns.Add("优惠月份", typeof(string));
                dt.Columns.Add("备注", typeof(string));

                int num = 1;
                //给表单依次赋值
                foreach (IndustryCustomerMessageDto ve in query)
                {
                    DataRow row = dt.NewRow();
                    row["序号"] = num;
                    row["车队"] = ve.MotorCade;
                    row["车牌号"] = ve.CarNum;
                    if (isDownloadSelfMadeNumber)
                    {
                        row["自编号"] = ve.SelfMadeNumber;
                    }
                    row["终端Id"] = ve.TerminalID;
                    row["服务起始时间"] = ve.ServiceBeginTime == null ? "" : Convert.ToDateTime(ve.ServiceBeginTime).ToString("yyyy-MM-dd");
                    row["服务截止时间"] = ve.ServiceEndTime == null ? "" : Convert.ToDateTime(ve.ServiceEndTime).ToString("yyyy-MM-dd");
                    row["月份"] = ve.Month;
                    row["服务费/年"] = String.Format("{0:N2}", ve.ServiceFee); ;
                    row["设备费/年"] = String.Format("{0:N2}", ve.InstallFee); ;
                    row["金额"] = String.Format("{0:N2}", ve.Money); ;
                    row["优惠金额"] = String.Format("{0:N2}", ve.PreferentialAmount); ;
                    row["优惠月份"] = String.Format("{0:N2}", ve.PreferentialMonths); ;
                    row["备注"] = ve.Remarks;
                    dt.Rows.Add(row);
                    num += 1;
                }
                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;

                var CostomerUnit = query.Select(x=>x.CostomerUnit).FirstOrDefault();
                var FeeType = query.Select(x => x.FeeType).FirstOrDefault();
                var smallMoney = query.Select(x => x.ReceivablesMoney).FirstOrDefault();
                var bigMoney = ConvertToChinese(smallMoney);
                var BusinessContacts = query.Select(x => x.BusinessContacts).FirstOrDefault();


                var sheetName = "";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportPaymentExcel(dt, file, CostomerUnit, FeeType, smallMoney, bigMoney, BusinessContacts, "", sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【付款申请单导出】" + ex.ToString());
            }
            return flag;
        }

        /// <summary>
        /// 存储客户入账信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<StatusDto> StorageCustomerEntryMessage(IndustryCustomerRecordedFilters filters)
        {
            StatusDto dto = new();
            using (var transaction = _context.Database.BeginTransaction())
            {
                var currentTime = DateTime.Now;
                var industryRecordedDetailsEntity = new IndustryRecordedDetailsEntity()
                {
                    EntryType = filters.EntryType,
                    EntryTime = filters.EntryTime,
                    EntryMoney = filters.EntryMoney ?? 0,
                    EntryBusinessId = filters.EntryBusinessId,
                    EntryBusiness = filters.EntryBusiness,
                    IndustryCustomerAccountId = filters.IndustryCustomerAccountId,
                    Creator = filters.Creator,
                };
                industryRecordedDetailsEntity.Init();
                _context.IndustryRecordedDetails.Add(industryRecordedDetailsEntity);

                var isBool = (filters.EntryMoney + filters.ReceivedMoney) == filters.ReceivablesMoney;
                if (isBool)
                {
                    var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId.Equals(filters.IndustryCustomerAccountId) ).ToList();

                    //检查有没有费用为空的数据
                    var installFeeCarNumArray = queryIndustryCustomerMessage.Where(x => x.FeeType == "安装费" && x.InstallFee == null).Select(x => x.CarNum).ToList();
                    var serviceFeeCarNumArray = queryIndustryCustomerMessage.Where(x => x.FeeType == "服务费" && x.ServiceFee == null).Select(x => x.CarNum).ToList();
                    if (installFeeCarNumArray.Any())
                    {
                        dto.Success = false;
                        dto.Message = installFeeCarNumArray.Join(",") + "入账安装费为空，请检查数据";
                        return dto;
                    }
                    if (serviceFeeCarNumArray.Any())
                    {
                        dto.Success = false;
                        dto.Message = serviceFeeCarNumArray.Join(",") + "入账服务费为空，请检查数据";
                        return dto;
                    }

                    foreach (var ent in queryIndustryCustomerMessage)
                    {
                        ent.CostomerUnit = filters.CostomerUnit;
                        ent.EntryBusiness = filters.EntryBusiness;
                        ent.EntryMoney = filters.EntryMoney;
                        ent.EntryTime = filters.EntryTime;
                        ent.EntryType = filters.EntryType;
                        ent.EntryAuditState = "已入账,未审核";
                        ent.DetailAuditState = "金额未审核";
                        //当前修改人跟创建人为同一个
                        ent.Updater = filters.Updater;
                        ent.UpdateTime = currentTime;
                        ent.EntryBusinessId = filters.EntryBusinessId;
                        ent.EntryRemarks = filters.EntryRemarks;
                        ent.RealityCollectionPeople = filters.RealityCollectionPeople;
                        ent.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                    }
                    _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                }
                transaction.Commit();
            }

            dto.Success = await _context.SaveChangesAsync() > 0;
            return dto;
        }

        /// <summary>
        /// 行业信息入账-删除
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> DeleteEntry(string id, string updater)
        {
            var boolFlag = false;
            var updateTime = DateTime.Now;
            var IndustryCustomerAccountId = _context.IndustryCustomerMessage.FirstOrDefault(x => id == x.Id).IndustryCustomerAccountId;

            var entity = _context.IndustryCustomerMessage.Where(item => !item.IsDeleted && item.DataSource == DataSourceType.PC && IndustryCustomerAccountId == item.IndustryCustomerAccountId  ).ToList();
            foreach (var a in entity)
            {
                a.IsDeleted = true;
                a.Updater = updater;
                a.UpdateTime = updateTime;
            }
            boolFlag = await _context.SaveChangesAsync() > 0;

            return boolFlag;
        }

        /// <summary>
        /// 查询行业客户入账明细集合
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<List<IndustryRecordedDetailsEntity>> GetRecordedDetailsList(IndustryCustomerRecordedFilters filters)
        {
            var queryIndustryRecordedDetailsList = await _context.IndustryRecordedDetails.Where(x => x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId && !x.IsDeleted).OrderByDescending(x=>x.CreateDateTime).ToListAsync();
            return queryIndustryRecordedDetailsList;
        }

        /// <summary>
        /// 取消入账操作
        /// </summary>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="updater"> 修改人名称</param>
        /// <returns></returns>
        public async Task<bool> CancelEntry(string industryCustomerAccountId, string updater)
        {
            var boolDelete = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x =>!x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId == industryCustomerAccountId && x.EntryAuditState != "已审核").ToList();
                if (queryIndustryCustomerMessage.Count > 0)
                {
                    var queryIndustryRecordedDetails = _context.IndustryRecordedDetails.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == industryCustomerAccountId).ToList();
                    var updateTime = DateTime.Now;
                    //修改数据库数据状态
                    foreach (var ent in queryIndustryCustomerMessage)
                    {
                        ent.EntryAuditState = "未入账";
                        //当前修改人跟创建人为同一个
                        ent.Updater = updater;
                        ent.UpdateTime = updateTime;
                    }
                    foreach (var industryRecordedDetails in queryIndustryRecordedDetails)
                    {
                        industryRecordedDetails.IsDeleted = true;
                        //当前修改人跟创建人为同一个
                        industryRecordedDetails.Updater = updater;
                        industryRecordedDetails.UpdateTime = updateTime;
                    }
                    _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessage);
                    _context.IndustryRecordedDetails.UpdateRange(queryIndustryRecordedDetails);

                    boolDelete = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                }
            }
            return boolDelete;
        }

        /// <summary>
        /// 将金额转化为大写
        /// </summary>
        /// <param name="s">金额小写</param>
        /// <returns></returns>
        public string ConvertToChinese(decimal s)
        {
            s = Math.Round(s, 2);//四舍五入到两位小数，即分
            string[] n = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖" };
            //数字转大写
            string[] d = { "", "分", "角", "元", "拾", "佰", "仟", "万", "拾", "佰", "仟", "亿" };
            //不同位置的数字要加单位
            List<string> needReplace = new List<string> { "零拾", "零佰", "零仟", "零万", "零亿", "亿万", "零元", "零零", "零角", "零分" };
            List<string> afterReplace = new List<string> { "零", "零", "零", "万", "亿", "亿", "元", "零", "", "" };//特殊情况用replace剔除
            string e = s % 1 == 0 ? "整" : "";//金额是整数要加一个“整”结尾
            string re = "";
            Int64 a = (Int64)(s * 100);
            int k = 1;
            while (a != 0)
            {//初步转换为大写+单位
                re = n[a % 10] + d[k] + re;
                a = a / 10;
                k = k < 11 ? k + 1 : 4;
            }
            string need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            while (need != null)
            {
                int i = needReplace.IndexOf(need);
                re = re.Replace(needReplace[i], afterReplace[i]);
                need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            }//循环排除特殊情况
            re = re == "" ? "" : re + e;
            return re;
        }
    }
}
