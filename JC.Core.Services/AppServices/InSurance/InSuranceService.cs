using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OneStop;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.InSurance;
using JC.Core.Models.Filters.OneStop;
using JC.Core.Models.OneStop;
using Jcts.Core.Infrastructure.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.InSurance
{
    /// <summary>
    /// 保险实现
    /// </summary>
    public class InSuranceService : IInSuranceService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public InSuranceService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 保险分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<OneStopDto>> SearchAsync(OneStopFilters filters)
        {
            var abnormalEntryCount = 0;

            if (filters.EntryPersonId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.EntryPersonId);
                if (user != null)
                {
                    filters.UserName = user.RealName;
                }
            }

            var queryOneStopInSuranceList = QueryFilterData(filters);

            var oneStopInSurance = queryOneStopInSuranceList.Select(x => new OneStopDto
            {
                Id = x.Id,
                EntryType = x.EntryType,
                CustomerUnit = x.CustomerUnit,
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.InSuranceExpireDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                Remarks = x.Remarks,
                FinanceSpendingRemarks = x.FinanceSpendingRemarks,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            });

            if (filters.CarNum.IsNotBlank())
            {
                var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.CarNum.Contains(filters.CarNum)).ToListAsync();
                var ids = queryOneStopinSurancePurchaseTypesList.Select(x => x.OneStopinSuranceId).ToArray();

                oneStopInSurance = oneStopInSurance.Where(x => ids.Contains(x.Id));
            }

            if (oneStopInSurance.Count() > 0)
            {
                abnormalEntryCount = oneStopInSurance.Where(x => x.RecordedState == "退回").Count();
            }

            if (filters.IsOnAbnormalEntryCount == "true")
            {
                oneStopInSurance = oneStopInSurance.Where(x => x.RecordedState == "退回");
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var querySkipList = oneStopInSurance.OrderByDescending(x=>x.PurchaseDate).Skip(skip).Take(filters.rows).ToList();

            var queryIdArray = oneStopInSurance.Select(x => x.Id).ToArray();
            var oneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && queryIdArray.Contains(x.OneStopinSuranceId)).ToListAsync();

            foreach (var item in querySkipList)
            {
                item.TotalMoney = oneStopinSurancePurchaseTypesList.Sum(x => x.CommissionOneMoney);
                item.TotalSpendingMoney = oneStopinSurancePurchaseTypesList.Sum(x => x.CommissionTwoMoney);
                item.TotalProfit = item.TotalMoney - item.TotalSpendingMoney;
                item.AbnormalEntryCount = abnormalEntryCount;

                var oneStopinSurancePurchaseTypes = oneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.Id).ToList();
                var oneStopinSurancePurchaseTypesGroupBy = oneStopinSurancePurchaseTypes.GroupBy(x => new { x.CarNum, x.TerminalID }).Select(x => x.FirstOrDefault()).ToList();
                item.CarNum = oneStopinSurancePurchaseTypesGroupBy.Select(x => x.CarNum).ToArray().Join(",");
                item.EntryMoney = oneStopinSurancePurchaseTypes.Sum(x => x.CommissionOneMoney);
                item.SpendingMoney = oneStopinSurancePurchaseTypes.Sum(x => x.CommissionTwoMoney);
                item.Profit = item.EntryMoney - item.SpendingMoney;
                item.Money = oneStopinSurancePurchaseTypes.Sum(x => x.InSuranceFees);
                item.EntryCarSum = oneStopinSurancePurchaseTypesGroupBy.Count;
            }

            return new PagedResult<OneStopDto>
            {
                rows = querySkipList.ToList(),
                records = oneStopInSurance.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<string> ExportExcel(OneStopFilters filters)
        {
            if (filters.EntryPersonId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.EntryPersonId);
                if (user != null)
                {
                    filters.UserName = user.RealName;
                }
            }

            var queryOneStopInSurance = QueryFilterData(filters);

            var oneStopInSurance = queryOneStopInSurance.Select(x => new OneStopDto
            {
                Id = x.Id,
                EntryType = x.EntryType,
                CustomerUnit = x.CustomerUnit,
                PurchaseDate = x.PurchaseDate,
                ExpireDate = x.InSuranceExpireDate,
                BelongsPersonId = x.BelongsPersonId,
                BelongsPerson = x.BelongsPerson,
                RecordedState = x.RecordedState,
                IsNeedRemind = x.IsNeedRemind,
                RemindDeadline = x.RemindDeadline,
                Remarks = x.Remarks,
                FinanceSpendingRemarks = x.FinanceSpendingRemarks,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                EntryPerson = x.Creator,
                RealityCollectionPeople = x.RealityCollectionPeople,
                RealityCollectionPeopleId = x.RealityCollectionPeopleId
            });

            if (filters.CarNum.IsNotBlank())
            {
                var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes
                    .Where(x => !x.IsDeleted && x.CarNum.Contains(filters.CarNum)).ToListAsync();
                var ids = queryOneStopinSurancePurchaseTypesList.Select(x => x.OneStopinSuranceId).ToArray();

                oneStopInSurance = oneStopInSurance.Where(x => ids.Contains(x.Id));
            }

            var queryList = await oneStopInSurance.OrderBy(x=>x.PurchaseDate).ToListAsync();

            var queryIdArray = queryList.Select(x => x.Id).ToArray();
            var oneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes
                .Where(x => !x.IsDeleted && queryIdArray.Contains(x.OneStopinSuranceId)).ToListAsync();

            foreach (var item in queryList)
            {
                var purchaseTypesForItem = oneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.Id).ToList();
                var groupedPurchaseTypes = purchaseTypesForItem
                    .GroupBy(x => new { x.CarNum, x.TerminalID })
                    .Select(x => x.FirstOrDefault())
                    .ToList();

                item.CarNum = string.Join(",", groupedPurchaseTypes.Select(x => x.CarNum).Take(2));
                item.EntryMoney = purchaseTypesForItem.Sum(x => x.CommissionOneMoney);
                item.SpendingMoney = purchaseTypesForItem.Sum(x => x.CommissionTwoMoney);
                item.Profit = item.EntryMoney - item.SpendingMoney;
                item.Money = purchaseTypesForItem.Sum(x => x.InSuranceFees);
                item.EntryCarSum = groupedPurchaseTypes.Count;
            }
            try
            {
                if (queryList.Count > 0)
                {

                    DataTable dt = new();
                    dt.Columns.Add("入账状态", typeof(string));
                    dt.Columns.Add("客户全称", typeof(string));
                    dt.Columns.Add("车牌号", typeof(string));
                    dt.Columns.Add("保单金额", typeof(decimal));
                    dt.Columns.Add("入账金额", typeof(decimal));
                    dt.Columns.Add("支出金额", typeof(decimal));
                    dt.Columns.Add("利润", typeof(decimal));
                    dt.Columns.Add("入账车辆数", typeof(decimal));
                    dt.Columns.Add("所属人", typeof(string));
                    dt.Columns.Add("入账方式", typeof(string));
                    dt.Columns.Add("下单人", typeof(string));
                    dt.Columns.Add("实际收款人", typeof(string));
                    dt.Columns.Add("购买时间", typeof(string));
                    dt.Columns.Add("到期时间", typeof(string));
                    dt.Columns.Add("备注", typeof(string));
                    dt.Columns.Add("财务支出备注", typeof(string));

                    foreach (OneStopDto ve in queryList)
                    {
                        DataRow row = dt.NewRow();
                        row["入账状态"] = ve.RecordedState;
                        row["客户全称"] = ve.CustomerUnit;
                        row["车牌号"] = ve.CarNum;
                        row["保单金额"] = ve.Money;
                        row["入账金额"] = ve.EntryMoney;
                        row["支出金额"] = ve.SpendingMoney;
                        row["利润"] = ve.Profit;
                        row["入账车辆数"] = ve.EntryCarSum;
                        row["所属人"] = ve.BelongsPerson;
                        row["入账方式"] = ve.EntryType;
                        row["下单人"] = ve.EntryPerson;
                        row["实际收款人"] = ve.RealityCollectionPeople;
                        row["购买时间"] = Convert.ToDateTime(ve.PurchaseDate).ToString("yyyy-MM-dd");
                        row["到期时间"] = ve.ExpireDate == null ? "" : Convert.ToDateTime(ve.ExpireDate).ToString("yyyy-MM-dd");
                        row["备注"] = ve.Remarks;
                        row["财务支出备注"] = ve.FinanceSpendingRemarks;
                        dt.Rows.Add(row);
                    }
                    var fileName = "保险服务";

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
        /// 查询即将到期的数量
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<int> GetWillExpireSum(OneStopFilters filters)
        {
            var query = _context.OneStopInSurance.Where(x=>!x.IsDeleted);

            //查询当前小组的数据
            if (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId));
            }

            var queryList =await query.Where(x => x.IsNeedRemind == true && x.InSuranceExpireDate.AddDays(-x.RemindDeadline) <= DateTime.Now).ToListAsync();

            return queryList.Count;

        }

        /// <summary>
        /// 添加财务支出备注操作说明
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="financeSpendingRemarks">财务支出备注</param>
        /// <param name="updater">修改人</param>
        /// <returns></returns>
        public async Task<bool> AddFinanceSpendingRemarksExplainAsync(string id, string financeSpendingRemarks, string updater)
        {
            var updateTime = DateTime.Now;
            var oneStopInSurance = await _context.OneStopInSurance.FirstOrDefaultAsync(x => !x.IsDeleted && id.Equals(x.Id));
            oneStopInSurance.UpdateTime = DateTime.Now;
            oneStopInSurance.Updater = updater;
            oneStopInSurance.FinanceSpendingRemarks += "\n" + financeSpendingRemarks;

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
            string column = "车牌号(必填),车载号,保险种类(必填),保单金额(必填),返点比例(只填数字),返点金额(必填),支出比例(只填数字),支出金额(必填)";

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

                            isCheckString = GetCheckFieldResult(sum, "保单金额", rows["保单金额(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "支出比例", rows["支出比例(只填数字)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "支出金额", rows["支出金额(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "返点比例", rows["返点比例(只填数字)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            isCheckString = GetCheckFieldResult(sum, "返点金额", rows["返点金额(必填)"].ToString(), null, true);
                            if (isCheckString != "校验成功")
                            {
                                return isCheckString;
                            }

                            dtoList.Add(dto);
                        }
                    }

                    //判断导入的数据是否存在重复数据(车牌加保险种类)
                    if (dtoList.GroupBy(i => new { i.CarNum, i.InSuranceTypes }).Any(g => g.Count() > 1))
                    {
                        var query = dtoList.GroupBy(i => new { i.CarNum, i.InSuranceTypes }).Where(g => g.Count() > 1).Select(x => x.First()).ToList();
                        foreach (var item in query)
                        {
                            isCheckString += item.CarNum + "存在多条险种为" + item.InSuranceTypes + "的数据\n";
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
                    return "第" + sum + "条数据 -" + "系统不存在：" + field + "的" + fieldName + "\r\n" + "请和系统管理员了解相关信息";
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

                    if (result.Length > 2)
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
                    dto.InSuranceFees = decimal.Parse(rows["保单金额(必填)"].ToString());
                    dto.CommissionOneRatio = decimal.Parse(rows["返点比例(只填数字)"].ToString());
                    dto.CommissionOneMoney = decimal.Parse(rows["返点金额(必填)"].ToString());
                    dto.CommissionTwoRatio = decimal.Parse(rows["支出比例(只填数字)"].ToString());
                    dto.CommissionTwoMoney = decimal.Parse(rows["支出金额(必填)"].ToString());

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

                if (sum > 1)
                {
                    OneStopinSurancePurchaseTypesEntity entity = new();
                    entity.Init();
                    entity.Creator = userName;
                    entity.OneStopinSuranceId = oneStopinSuranceId;
                    entity.CarNum = rows["车牌号(必填)"].ToString();
                    entity.TerminalID = rows["车载号"].ToString();
                    entity.InSuranceTypes = rows["保险种类(必填)"].ToString();
                    entity.InSuranceFees = decimal.Parse(rows["保单金额(必填)"].ToString());
                    entity.CommissionOneRatio = decimal.Parse(rows["返点比例(只填数字)"].ToString());
                    entity.CommissionOneMoney = decimal.Parse(rows["返点金额(必填)"].ToString());
                    entity.CommissionTwoRatio = decimal.Parse(rows["支出比例(只填数字)"].ToString());
                    entity.CommissionTwoMoney = decimal.Parse(rows["支出金额(必填)"].ToString());

                    oneStopinSurancePurchaseTypesEntityList.Add(entity);
                }
            }

            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == oneStopinSuranceId).ToListAsync();

            foreach (var item in oneStopinSurancePurchaseTypesEntityList)
            {
                var queryOneStopinSurancePurchaseTypes = queryOneStopinSurancePurchaseTypesList.FirstOrDefault(x => x.CarNum == item.CarNum && x.InSuranceTypes == item.InSuranceTypes);
                if (queryOneStopinSurancePurchaseTypes != null)
                {
                    return "该笔保险单中'" + item.CarNum + "'已经存在险种为'" + item.InSuranceTypes + "'的保险数据，请不要重复导入";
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
                foreach (var item in filters.OneStopinSurancePurchaseTypesDtoList)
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
                query.RealityCollectionPeopleId = filters.RealityCollectionPeopleId;
                query.RecordedState = "已入账,未审核";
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
            var queryOneStopInSurance = await _context.OneStopInSurance.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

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
                oneStopInSuranceDto.HistoryFinanceSpendingRemarks = queryOneStopInSurance.FinanceSpendingRemarks;
                oneStopInSuranceDto.FinanceSpendingRemarks = queryOneStopInSurance.FinanceSpendingRemarks;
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

            var queryGroupByList = queryOneStopinSurancePurchaseTypesList.GroupBy(x => new { x.CarNum, x.TerminalID }).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroupByList.OrderByDescending(x => x.CarNum).Select(x => new OneStopinSurancePurchaseTypesDto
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
                item.InSuranceTotalFees = oneStopinSurancePurchaseTypesList.Sum(x => x.InSuranceFees);
                item.CommissionOneMoney = oneStopinSurancePurchaseTypesList.Sum(x => x.CommissionOneMoney);
                item.CommissionTwoMoney = oneStopinSurancePurchaseTypesList.Sum(x => x.CommissionTwoMoney);
                item.Profit = item.CommissionOneMoney - item.CommissionTwoMoney;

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

            var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == oneStopinSuranceId && x.CarNum == carNum && x.TerminalID == terminalID).ToListAsync();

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
                Profit = x.CommissionOneMoney - x.CommissionTwoMoney,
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
        /// <param name="id">保险表id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> InSuranceDeleteAsync(string id, string userName)
        {
            var queryOneStopInSurance = await _context.OneStopInSurance.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id && x.RecordedState != "已审核");
            var boolDelete = false;
            if (queryOneStopInSurance != null)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    queryOneStopInSurance.Updater = userName;
                    queryOneStopInSurance.UpdateTime = DateTime.Now;
                    queryOneStopInSurance.IsDeleted = true;

                    var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.OneStopinSuranceId == queryOneStopInSurance.Id).ToListAsync();
                    foreach (var item in queryOneStopinSurancePurchaseTypesList)
                    {
                        item.Updater = userName;
                        item.UpdateTime = DateTime.Now;
                        item.IsDeleted = true;
                    }
                    boolDelete = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                }
            }

            return boolDelete;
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

            if (query != null)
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
            if (query != null)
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
                var queryOneStopinSurancePurchaseTypesList = await _context.OneStopinSurancePurchaseTypes.Where(x => !x.IsDeleted && x.CarNum == query.CarNum && x.OneStopinSuranceId == query.OneStopinSuranceId).ToListAsync();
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
            if (query != null)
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
        /// 查询过滤
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private IQueryable<OneStopInSuranceEntity> QueryFilterData(OneStopFilters filters)
        {
            var query = _context.OneStopInSurance.Where(x => !x.IsDeleted);

            //查询当前小组的数据
            if (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0)
            {
                //屏蔽掉王慧英的数据
                query = query.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongsPersonId));
            }
            if (filters.EntryType.IsNotBlank())
            {
                query = query.Where(x => x.EntryType.Contains(filters.EntryType));
            }
            if (filters.CustomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnit.Contains(filters.CustomerUnit   ));
            }
            if (filters.BelongsPersonId.IsNotBlank())
            {
                query = query.Where(x => x.BelongsPersonId == filters.BelongsPersonId);
            }
            if (filters.UserName.IsNotBlank())
            {
                query = query.Where(x => x.Creator == filters.UserName);
            }
            if (filters.StartPurchaseDate != null)
            {
                query = query.Where(x => x.PurchaseDate >= filters.StartPurchaseDate);
            }
            if (filters.EndPurchaseDate != null)
            {
                query = query.Where(x => x.PurchaseDate <= filters.EndPurchaseDate);
            }
            if (filters.StartExpireDate != null)
            {
                query = query.Where(x => x.InSuranceExpireDate >= filters.StartExpireDate);
            }
            if (filters.EndExpireDate != null)
            {
                query = query.Where(x => x.InSuranceExpireDate <= filters.EndExpireDate);
            }
            if (filters.RecordedState.IsNotBlank() && filters.RecordedState != "全部")
            {
                query = query.Where(x => x.RecordedState == filters.RecordedState);
            }
            if (filters.WillExpire == "true")
            {
                query = query.Where(x => x.IsNeedRemind == true &&  x.InSuranceExpireDate.AddDays(-x.RemindDeadline) <= DateTime.Now);
            }

            return query;
        }
    }
}
