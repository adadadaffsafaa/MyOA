using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.Rrcorded
{
    public class RecordedService : IRecordedService
    {
        private readonly MySQLContext _context;

        public RecordedService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetCustomerUnitListAsync()
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryBasicInformationList =( await _context.BasicInformation.Where(x => !x.IsDeleted  && x.CarType == "个人车辆").ToListAsync()).GroupBy(x => x.CostomerUnit).Select(x => x.First());
            foreach (var item in queryBasicInformationList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.CustomerUnit = item.CostomerUnit;
                addRecordedDtoList.Add(addRecordedDto);
            }

            return addRecordedDtoList;
        }

        /// <summary>
        /// 获取客户车牌号跟车载号列表（不需要修改下次缴费时间）
        /// </summary>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetCustomerUnitCarNumAndTerminalIDListAsync(string feeType)
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆");

            //判断当前客户下的车辆是安装费还是服务费
            if (feeType == "安装费")
            {
                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                            where !a.IsDeleted  && a.PaymentState != "已回款"
                                            select b;
            }
            else if (feeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            var queryBasicInformationList = await queryBasicInformation.ToListAsync();

            foreach (var item in queryBasicInformationList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.CarNum = item.CarNum;
                addRecordedDto.TerminalID = item.TerminalID;
                addRecordedDto.UseState = item.UseState;
                addRecordedDtoList.Add(addRecordedDto);
            }

            return addRecordedDtoList;
        }

        /// <summary>
        /// 获取客户车牌号跟车载号列表（需要修改下次缴费时间）
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetTrueCarNumListAsync(ApiFilters apiFilters)
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryBasicInformation =  _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆");

            //判断当前客户下的车辆是安装费还是服务费
            if (apiFilters.FeeType == "安装费")
            {

                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && a.PaymentState != "已回款"
                                        select b;
            }
            else if (apiFilters.FeeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            if (apiFilters.SearchValue.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(apiFilters.SearchValue));
            }

            var queryBasicInformationList = await queryBasicInformation.ToListAsync();

            foreach (var item in queryBasicInformationList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.Id = item.Id;
                addRecordedDto.CarNum = item.CarNum +"("+item.TerminalID+ item.UseState+")"; //拼接车载号跟状态是为了方便业务员识别入账的车辆
                addRecordedDto.TerminalID = item.TerminalID; //拼接车载号是为了方便业务员识别入账的车辆
                addRecordedDtoList.Add(addRecordedDto);
                if(addRecordedDtoList.Count >= 15)
                {
                    break;
                }
            }

            return addRecordedDtoList;
        }


        /// <summary>
        /// 获取车辆的起始跟截止时间
        /// </summary>
        /// <param name="id">基础资料id</param>
        /// <returns></returns>
        public async Task<AddRecordedDto> GetServiceBeginTimeAndserviceEndTimeAsync(string id)
        {
            AddRecordedDto addRecordedDto = new();
            var query = await _context.BasicInformation.FirstOrDefaultAsync(x =>!x.IsDeleted && x.Id == id);
            if(query != null)
            {
                addRecordedDto.ServiceBeginTime = query.NextTimePayDate?.ToString("yyyy-MM-dd"); ;
                addRecordedDto.ServiceEndTime = query.NextTimePayDate?.AddYears(1).ToString("yyyy-MM-dd");
            }
            return addRecordedDto;
        }

        /// <summary>
        /// 返回之前入账的车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetOldCarMessage(string customerUnit,string industryCustomerAccountId)
        {
            List<AddRecordedDto> addRecordedDtoList = new();

            var queryIndustryCustomerMessageList =await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.DingTalk && x.CostomerUnit == customerUnit && x.IndustryCustomerAccountId == industryCustomerAccountId).ToListAsync();

            foreach (var item in queryIndustryCustomerMessageList)
            {
                AddRecordedDto addRecordedDto = new();
                addRecordedDto.CarNum = item.CarNum;
                addRecordedDto.TerminalID = item.TerminalID;
                addRecordedDto.ServiceBeginTime = item.ServiceBeginTime?.ToString("yyyy-MM-dd");
                addRecordedDto.ServiceEndTime = item.ServiceEndTime?.ToString("yyyy-MM-dd");
                addRecordedDtoList.Add(addRecordedDto);
            }

            return addRecordedDtoList;
        }

        /// <summary>
        /// 返回之前客户入账的信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        public async Task<AddRecordedDto> GetOldCustomerUnitRecordedMessageAsync(string customerUnit, string industryCustomerAccountId)
        {
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.DingTalk && x.CostomerUnit == customerUnit && x.IndustryCustomerAccountId == industryCustomerAccountId).ToListAsync();
            var queryIndustryCustomerMessage = queryIndustryCustomerMessageList.FirstOrDefault();

            AddRecordedDto addRecordedDto = new();
            addRecordedDto.EntryDateStr = queryIndustryCustomerMessage.EntryTime.Value.ToString("yyyy-MM-dd");
            addRecordedDto.EntryMoney = queryIndustryCustomerMessage.EntryMoney.ToString();
            addRecordedDto.EntryType = queryIndustryCustomerMessage.EntryType;
            addRecordedDto.FeeType = queryIndustryCustomerMessage.FeeType;
            addRecordedDto.EntryBusiness = queryIndustryCustomerMessage.EntryBusiness;
            addRecordedDto.EntryBusinessId = queryIndustryCustomerMessage.EntryBusinessId;
            addRecordedDto.IsNotInvoice = queryIndustryCustomerMessage.IsNotInvoice == true ? "是" : "否";
            addRecordedDto.PreferentialAmount = queryIndustryCustomerMessage.PreferentialAmount > 0  ? queryIndustryCustomerMessage.PreferentialAmount : 0;
            addRecordedDto.PreferentialMonths = queryIndustryCustomerMessage.PreferentialMonths > 0 ? queryIndustryCustomerMessage.PreferentialMonths : 0;
            addRecordedDto.EntryRemarks = queryIndustryCustomerMessage.EntryRemarks;
            addRecordedDto.RealityCollectionPeople = queryIndustryCustomerMessage.RealityCollectionPeople;
            addRecordedDto.RealityCollectionPeopleId = queryIndustryCustomerMessage.RealityCollectionPeopleId;
            addRecordedDto.CarSum = queryIndustryCustomerMessageList.Count.ToString();

            var j = 1;
            foreach(var item in queryIndustryCustomerMessageList)
            {
                addRecordedDto.CarMessageShowStr += "\n序号:" + j + "\n车牌号:" + item.CarNum + "\n" +
                                   "车载号:" + item.TerminalID + "\n" +
                                   "服务起始时间:" + item.ServiceBeginTime?.ToString("yyyy-MM-dd") + "\n" +
                                   "服务截止时间:" + item.ServiceEndTime?.ToString("yyyy-MM-dd");
                addRecordedDto.CarNumArrayStr += "," + item.CarNum;
                addRecordedDto.TerminalIDArrayStr += "," + item.TerminalID;
                addRecordedDto.ServiceBeginTimeArrayStr += "," + item.ServiceBeginTime?.ToString("yyyy-MM-dd");
                addRecordedDto.ServiceEndTimeArrayStr += "," + item.ServiceEndTime?.ToString("yyyy-MM-dd");
                j++;
            };

            //去除首个逗号
            addRecordedDto.CarNumArrayStr = addRecordedDto.CarNumArrayStr[1..];
            addRecordedDto.TerminalIDArrayStr = addRecordedDto.TerminalIDArrayStr[1..];
            addRecordedDto.ServiceBeginTimeArrayStr = addRecordedDto.ServiceBeginTimeArrayStr[1..];
            addRecordedDto.ServiceEndTimeArrayStr = addRecordedDto.ServiceEndTimeArrayStr[1..];

            return addRecordedDto;
        }

        /// <summary>
        /// 获取入账业务员列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        public async Task<List<AddRecordedDto>> GetEntryBusinessListAsync(string[] belongingBusinessIdArray)
        {
            var queryUsers = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职");

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryUsers = queryUsers.Where(x => belongingBusinessIdArray.Contains(x.Id));
            }

            var queryUsersList = await queryUsers.ToListAsync();

            var addRecordedDtoList = (from u in queryUsersList
                                      select new AddRecordedDto
                                      {
                                          EntryBusiness = u.RealName,
                                          EntryBusinessId = u.Id,
                                      }).ToList();

            return addRecordedDtoList;
        }

        /// <summary>
        /// 新增入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> AddEntry(ApiFilters apiFilters)
        {
            var queryIndustryCustomerMessageList =await _context.IndustryCustomerMessage.Where(x =>!x.IsDeleted && x.IndustryCustomerAccountId == apiFilters.IndustryCustomerAccountId).ToListAsync();
            
            //防止在页面点击多次添加
            if (queryIndustryCustomerMessageList.Count == 0 ) {

                apiFilters.CarNumArray = apiFilters.CarNumArrayStr.Split(",");
                apiFilters.TerminalIDArray = apiFilters.TerminalIDArrayStr.Split(",");
                
                var industryCustomerMessageEntityList =await AddEntryData(apiFilters);

                _context.IndustryCustomerMessage.AddRange(industryCustomerMessageEntityList);
            }
            return await _context.SaveChangesAsync() > 0;

        }

        /// <summary>
        /// 新增入账数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        public async Task<List<IndustryCustomerMessageEntity>> AddEntryData(ApiFilters apiFilters)
        {
            var carNumArray = apiFilters.CarNumArray;
            var terminalIDArray = apiFilters.TerminalIDArray;
            if(apiFilters.IsUpdateNextTimePayDate == "是")
            {
               apiFilters.ServiceBeginTimeArray = apiFilters.ServiceBeginTimeArrayStr.Split(",");
               apiFilters.ServiceEndTimeArray = apiFilters.ServiceEndTimeArrayStr.Split(",");
            }

            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆" && carNumArray.Contains(x.CarNum) && terminalIDArray.Contains(x.TerminalID)).ToListAsync();
            List<string> basicInformationIdList = new();
            List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = new();
            List<InstallAccountEntity> queryInstallAccountList = new();

            var entryDate = DateTime.Parse(apiFilters.EntryDate);
            var industryCustomerAccountId = apiFilters.IndustryCustomerAccountId;
            var entryMoney = Convert.ToDecimal(apiFilters.EntryMoney);
            var carSum = Convert.ToDecimal(apiFilters.CarSum);

            //用于计算单辆车的服务费或者安装费
            decimal installFee = 0.00M,serviceFee = 0.00M, remainderMoney = 0.00M;

            if (apiFilters.FeeType == "安装费")
            {
                installFee = Math.Floor(entryMoney / carSum);
                remainderMoney = entryMoney - (carSum * installFee);//求出剩余的金额

                //入账为安装费时查出这些车辆的新装挂账ID集合
                foreach (var item in queryBasicInformationList)
                {
                    basicInformationIdList.Add(item.Id);
                }
                queryInstallAccountList = await _context.InstallAccount.Where(x => basicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
            }
            else
            {
                serviceFee = Math.Floor(entryMoney / carSum);
                remainderMoney = entryMoney - (carSum * serviceFee);//求出剩余的金额
            }

            ///查出当前登录的用户名称
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiFilters.UserId).FirstOrDefaultAsync();
            var usersName = "";
            if (queryUsers != null)
            {
                usersName = queryUsers.RealName;
            }

            for (var i = 0; i < carNumArray.Length; i++)
            {
                var queryBasicInformation = queryBasicInformationList.Where(x => x.CarNum == carNumArray[i] && x.TerminalID == terminalIDArray[i]).FirstOrDefault();
               InstallAccountEntity installAccount = new();

                IndustryCustomerMessageEntity industryCustomerMessageEntity = new();
                industryCustomerMessageEntity.Init();
                //去掉客户名称中的空格、回车、tab以及空行
                industryCustomerMessageEntity.CostomerUnit = apiFilters.CustomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
                industryCustomerMessageEntity.EntryBusiness = apiFilters.EntryBusiness;
                industryCustomerMessageEntity.EntryBusinessId = apiFilters.EntryBusinessId;
                industryCustomerMessageEntity.EntryType = apiFilters.EntryType;
                industryCustomerMessageEntity.FeeType = apiFilters.FeeType;
                industryCustomerMessageEntity.PreferentialAmount = Convert.ToDecimal(apiFilters.PreferentialAmount);
                industryCustomerMessageEntity.PreferentialMonths = Convert.ToInt32(apiFilters.PreferentialMonths);
                industryCustomerMessageEntity.EntryMoney = entryMoney;
                industryCustomerMessageEntity.ReceivablesMoney = Convert.ToDecimal(apiFilters.EntryMoney);
                industryCustomerMessageEntity.EntryTime = entryDate;
                industryCustomerMessageEntity.InstallFee = installFee;
                industryCustomerMessageEntity.ServiceFee = serviceFee;
                industryCustomerMessageEntity.Money = installFee > 0 ? installFee : serviceFee;
                industryCustomerMessageEntity.Month = "12";
                industryCustomerMessageEntity.TerminalID = terminalIDArray[i];
                industryCustomerMessageEntity.CarNum = carNumArray[i];
                industryCustomerMessageEntity.DetailAuditState = "金额未审核";
                industryCustomerMessageEntity.EntryAuditState = "已入账,未审核";
                industryCustomerMessageEntity.IndustryCustomerAccountId = industryCustomerAccountId;
                industryCustomerMessageEntity.DataSource = DataSourceType.DingTalk;
                industryCustomerMessageEntity.IsNotInvoice = apiFilters.IsNotInvoice == "是";
                industryCustomerMessageEntity.EntryRemarks = apiFilters.EntryRemarks;
                industryCustomerMessageEntity.RealityCollectionPeople = apiFilters.RealityCollectionPeople;
                industryCustomerMessageEntity.RealityCollectionPeopleId = apiFilters.RealityCollectionPeopleId;
                if (queryBasicInformation != null)
                {
                    industryCustomerMessageEntity.BasicinformationId = queryBasicInformation.Id;
                    industryCustomerMessageEntity.BelongingBusiness = queryBasicInformation.BelongingBusiness;
                    industryCustomerMessageEntity.BelongingBusinessId = queryBasicInformation.BelongingBusinessId;
                    industryCustomerMessageEntity.CostomerType = queryBasicInformation.CostomerType;
                    industryCustomerMessageEntity.FirstSigner = queryBasicInformation.FirstSigner;
                    industryCustomerMessageEntity.FirstSignerId = queryBasicInformation.FirstSignerId;
                    industryCustomerMessageEntity.FirstSigningTime = queryBasicInformation.FirstSigningTime;
                    industryCustomerMessageEntity.MotorCade = queryBasicInformation.MotorCade;
                    industryCustomerMessageEntity.SelfMadeNumber = queryBasicInformation.SelfMadeNumber;
                    if (apiFilters.IsUpdateNextTimePayDate == "否")
                    {
                        industryCustomerMessageEntity.ServiceBeginTime = queryBasicInformation.NextTimePayDate;
                        industryCustomerMessageEntity.ServiceEndTime = queryBasicInformation.NextTimePayDate?.AddYears(1);
                    }
                    else
                    {
                        industryCustomerMessageEntity.ServiceBeginTime = Convert.ToDateTime( apiFilters.ServiceBeginTimeArray[i]);
                        industryCustomerMessageEntity.ServiceEndTime = Convert.ToDateTime( apiFilters.ServiceEndTimeArray[i]);
                    }
                    industryCustomerMessageEntity.State = (queryBasicInformation.NextTimePayDate < DateTime.Now || queryBasicInformation.NextTimePayDate == null) ? "已过期" : queryBasicInformation.NextTimePayDate > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
                    industryCustomerMessageEntity.UseState = queryBasicInformation.UseState;
                    if (industryCustomerMessageEntity.FeeType == "安装费") //查出该车辆的新装挂账数据
                    {
                        installAccount = queryInstallAccountList.Where(x => x.BasicInformationId == queryBasicInformation.Id).FirstOrDefault();

                    }
                }
                if (installAccount !=null && industryCustomerMessageEntity.FeeType == "安装费")
                {
                    industryCustomerMessageEntity.InstallAccountId = installAccount.Id;
                }

                industryCustomerMessageEntity.Creator = usersName;
                industryCustomerMessageEntity.CarType = "个人车辆";

                //当金额有余数时将余数加到最后一辆车上
                if (i == carNumArray.Length - 1 && remainderMoney > 0)
                {
                    industryCustomerMessageEntity.Money += remainderMoney;

                    if (apiFilters.FeeType == "安装费")
                    {
                        industryCustomerMessageEntity.InstallFee += remainderMoney;
                    }
                    else
                    {
                        industryCustomerMessageEntity.ServiceFee += remainderMoney;
                    }
                }

                industryCustomerMessageEntityList.Add(industryCustomerMessageEntity);
            }

            return industryCustomerMessageEntityList;
        }

        /// <summary>
        /// 更新入账
        /// 逻辑：1.将之前入账的车牌号存在重新入账后所选的车牌号数组里边的数据进行更新
        ///       2.将之前入账的车牌号不存在重新入账后所选的车牌号数组里边的数据进行删除
        ///       3.将重新入账后所选的车牌号数组里不存在之前入账所选的车牌号的数据进行添加
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        public async Task<bool> EditEntry(ApiFilters apiFilters)
        {
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == apiFilters.IndustryCustomerAccountId).ToListAsync();
            
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == apiFilters.UserId).FirstOrDefaultAsync(); //用于查询当前登录的用户名
            var usersName = "";
            if (queryUsers != null)
            {
                usersName = queryUsers.RealName;
            }

            var entryDate = DateTime.Parse(apiFilters.EntryDate);
            var carNumArray = apiFilters.CarNumArrayStr.Split(",");
            var terminalIDArray = apiFilters.TerminalIDArrayStr.Split(",");
            var serviceBeginTimeArray = apiFilters.ServiceBeginTimeArrayStr.Split(",");
            var serviceEndTimeArray = apiFilters.ServiceEndTimeArrayStr.Split(",");
            var carSum = Convert.ToDecimal(apiFilters.CarSum);
            var entryMoney = Convert.ToDecimal(apiFilters.EntryMoney);

            //存储需要新增的车辆数据
            var addCarNumArrayStr = "";
            var addTerminalIDArrayStr = "";
            var addServiceBeginTimeArrayStr = "";
            var addServiceEndTimeArrayStr = "";

            var i = 0;
            //计算单辆车的服务费或者安装费
            decimal installFee = 0.00M;
            decimal serviceFee = 0.00M;
            decimal remainderMoney = 0.00M;

            //当车辆数跟入账金额不相等时才重新计算费用
            if (entryMoney != queryIndustryCustomerMessageList.FirstOrDefault().EntryMoney || carSum != queryIndustryCustomerMessageList.Count())
            {

                if (apiFilters.FeeType == "安装费")
                {
                    installFee = Math.Floor(entryMoney / carSum);
                    remainderMoney = entryMoney - (carSum * installFee);//求出剩余的金额
                }
                else
                {
                    serviceFee = Math.Floor(entryMoney / carSum);
                    remainderMoney = entryMoney - (carSum * serviceFee);//求出剩余的金额
                }
            }
            else
            {
                installFee = queryIndustryCustomerMessageList.FirstOrDefault().InstallFee.Value;
                serviceFee = queryIndustryCustomerMessageList.FirstOrDefault().ServiceFee.Value;
            }

            for(var j = 0; j< carNumArray.Length; j++)
            {
                var queryIndustryCustomerMessage = queryIndustryCustomerMessageList.FirstOrDefault(x => x.CarNum == carNumArray[j] && x.TerminalID == terminalIDArray[j]);
                if (queryIndustryCustomerMessage != null)
                {
                    //将存在库的数据更新
                    queryIndustryCustomerMessage.Updater = usersName;
                    queryIndustryCustomerMessage.UpdateTime = DateTime.Now;
                    queryIndustryCustomerMessage.EntryBusiness = apiFilters.EntryBusiness;
                    queryIndustryCustomerMessage.EntryBusinessId = apiFilters.EntryBusinessId;
                    queryIndustryCustomerMessage.RealityCollectionPeopleId = apiFilters.RealityCollectionPeopleId;
                    queryIndustryCustomerMessage.RealityCollectionPeople = apiFilters.RealityCollectionPeople;
                    queryIndustryCustomerMessage.EntryType = apiFilters.EntryType;
                    queryIndustryCustomerMessage.FeeType = apiFilters.FeeType;
                    queryIndustryCustomerMessage.EntryMoney = entryMoney;
                    queryIndustryCustomerMessage.EntryTime = entryDate;
                    queryIndustryCustomerMessage.InstallFee = installFee;
                    queryIndustryCustomerMessage.ServiceFee = serviceFee;
                    queryIndustryCustomerMessage.Money = installFee > 0 ? installFee : serviceFee;
                    queryIndustryCustomerMessage.DetailAuditState = "金额未审核";
                    queryIndustryCustomerMessage.EntryAuditState = "已入账,未审核";
                    queryIndustryCustomerMessage.EntryAuditStateRemarks = "";
                    queryIndustryCustomerMessage.IsNotInvoice = apiFilters.IsNotInvoice == "是";
                    queryIndustryCustomerMessage.EntryRemarks = apiFilters.EntryRemarks;
                    queryIndustryCustomerMessage.PreferentialAmount = Convert.ToDecimal(apiFilters.PreferentialAmount);
                    queryIndustryCustomerMessage.PreferentialMonths = Convert.ToInt32(apiFilters.PreferentialMonths);
                    queryIndustryCustomerMessage.ServiceBeginTime = Convert.ToDateTime(serviceBeginTimeArray[j]);
                    queryIndustryCustomerMessage.ServiceEndTime = Convert.ToDateTime(serviceEndTimeArray[j]);
                }
                else
                {
                    //将不存在数据库的数据做新增准备
                    addCarNumArrayStr = carNumArray[i] + "," + addCarNumArrayStr; 
                    addTerminalIDArrayStr = terminalIDArray[i] + "," + addTerminalIDArrayStr; 
                    addServiceBeginTimeArrayStr = serviceBeginTimeArray[i] + "," + addServiceBeginTimeArrayStr; 
                    addServiceEndTimeArrayStr = serviceEndTimeArray[i] + "," + addServiceEndTimeArrayStr;
                    i++;
                }
            }

            //将前端删除的车辆从库中删除
            var deleteIndustryCustomerMessage = queryIndustryCustomerMessageList.Where(x => !carNumArray.Contains(x.CarNum) && !terminalIDArray.Contains(x.TerminalID)).ToList();
            foreach(var item in deleteIndustryCustomerMessage)
            {
                item.Updater = usersName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            if (addCarNumArrayStr != "")
            {
                //去除最后一个逗号
                addCarNumArrayStr = addCarNumArrayStr[0..^1];
                addTerminalIDArrayStr = addTerminalIDArrayStr[0..^1];
                addServiceBeginTimeArrayStr = addServiceBeginTimeArrayStr[0..^1];
                addServiceEndTimeArrayStr = addServiceEndTimeArrayStr[0..^1];

                var carNumExceptArray = addCarNumArrayStr.Split(",");//重新入账新增加的车牌号数组
                var terminalIDExceptArray = addTerminalIDArrayStr.Split(",");//重新入账新增加的车载号数组
                var serviceBeginTimeExceptArray = addServiceBeginTimeArrayStr.Split(",");//重新入账新增加的车载号数组
                var serviceEndTimeExceptArray = addServiceEndTimeArrayStr.Split(",");//重新入账新增加的车载号数组

                #region 将前端重新入账的车牌号数组里边不存在之前入账的车牌号的数据进行添加数据
                if (carNumExceptArray.Length > 0)
                {
                    apiFilters.CarNumArray = carNumExceptArray;
                    apiFilters.TerminalIDArray = terminalIDExceptArray;
                    apiFilters.ServiceBeginTimeArray = serviceBeginTimeExceptArray;
                    apiFilters.ServiceEndTimeArray = serviceEndTimeExceptArray;

                    var addIndustryCustomerMessageEntityList = await AddEntryData(apiFilters);

                    _context.IndustryCustomerMessage.AddRange(addIndustryCustomerMessageEntityList);
                }
                #endregion
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 取消入账
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <returns></returns>
        public async Task<bool> CancelRecorded(string userId, string costomerUnit, string industryCustomerAccountId)
        {
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.DingTalk && x.CostomerUnit == costomerUnit && x.IndustryCustomerAccountId == industryCustomerAccountId && x.EntryAuditState != "已审核").ToListAsync();
            
            var queryUsers = await _context.Users.Where(x => !x.IsDeleted && x.Id == userId).FirstOrDefaultAsync();
            
            string usersName = "";
            
            if(queryUsers != null)
            {
                usersName = queryUsers.RealName;
            }
            
            foreach(var item in queryIndustryCustomerMessageList)
            {
                item.Updater = usersName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }
            
            if (queryIndustryCustomerMessageList.Count > 0)
            {
                _context.IndustryCustomerMessage.UpdateRange(queryIndustryCustomerMessageList);
            }
           
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取入账明细列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> GetRecordedDetailsListAsync(string[] belongingBusinessIdArray, string searchValue, string startDateStr, string endDateStr, int pageIndex, int pageSize)
        {
            List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = new();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                industryCustomerMessageEntityList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.DingTalk && belongingBusinessIdArray.Contains(x.EntryBusinessId)).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    industryCustomerMessageEntityList = industryCustomerMessageEntityList.Where(x => x.CostomerUnit.Contains(searchValue) || x.EntryAuditState.Contains(searchValue) || x.CarNum.Contains(searchValue) || x.EntryBusiness.Contains(searchValue)).ToList();
                }
            }

            if (startDateStr != "" && endDateStr != "")
            {
                var startDate = DateTime.Parse(startDateStr);
                var endDate = DateTime.Parse(endDateStr);
                industryCustomerMessageEntityList = industryCustomerMessageEntityList.Where(x => Convert.ToDateTime(x.EntryTime) >= startDate && Convert.ToDateTime(x.EntryTime) <= endDate).ToList();
            }

            var queryCustomerMessageEntityList = industryCustomerMessageEntityList.GroupBy(x => x.IndustryCustomerAccountId).Select(x=>x.First()).ToList();

            var entryMoneyTotal = queryCustomerMessageEntityList.Sum(x => x.EntryMoney);

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            queryCustomerMessageEntityList = queryCustomerMessageEntityList.OrderByDescending(x => x.EntryTime).ToList();

            var appCustomerFollowUpDtoSelect = queryCustomerMessageEntityList.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryMoney = x.EntryMoney,
                EntryTimeStr = x.EntryTime.Value.ToString("yyyy-MM-dd"),
                CarCount = industryCustomerMessageEntityList.Where(y => y.IndustryCustomerAccountId == x.IndustryCustomerAccountId).Count(),
                EntryBusiness = x.EntryBusiness,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                IndustryCustomerAccountId=x.IndustryCustomerAccountId,
                EntryMoneyTotal = entryMoneyTotal,
                CarNumString = string.Join(",", industryCustomerMessageEntityList.Where(u => u.IndustryCustomerAccountId == x.IndustryCustomerAccountId).Select(x => x.CarNum).ToArray())
            }).Skip(skip).Take(pageSize);

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = queryCustomerMessageEntityList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };

        }

        /// <summary>
        /// 获取个人入账明细列表
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="startDateStr">开始时间字符串</param>
        /// <param name="endDateStr">结束时间字符串</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> GetPersonalRecordedDetailsListAsync(string userId, string searchValue,string startDateStr,string endDateStr, int pageIndex, int pageSize)
        {
            List<IndustryCustomerMessageEntity> industryCustomerMessageEntityList = new();

            if (userId != null && userId.IsNotBlank())
            {
                industryCustomerMessageEntityList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.DingTalk && x.EntryBusinessId == userId).ToListAsync();
                if (!string.IsNullOrEmpty(searchValue))
                {
                    industryCustomerMessageEntityList = industryCustomerMessageEntityList.Where(x => x.CostomerUnit.Contains(searchValue) || x.EntryAuditState.Contains(searchValue) || x.CarNum.Contains(searchValue)).ToList();
                }
            }

            if (startDateStr != "" && endDateStr != "")
            {
                var startDate = DateTime.Parse(startDateStr);
                var endDate = DateTime.Parse(endDateStr);
                industryCustomerMessageEntityList = industryCustomerMessageEntityList.Where(x => Convert.ToDateTime(x.EntryTime) >= startDate && Convert.ToDateTime(x.EntryTime) <= endDate).ToList();
            }

            var queryCustomerMessageEntityList = industryCustomerMessageEntityList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var entryMoneyTotal = queryCustomerMessageEntityList.Sum(x => x.EntryMoney);

            queryCustomerMessageEntityList = queryCustomerMessageEntityList.OrderByDescending(x => x.EntryTime).ToList();

            var appCustomerFollowUpDtoSelect = queryCustomerMessageEntityList.Select(x => new IndustryCustomerMessageDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryMoney = x.EntryMoney,
                EntryTimeStr = x.EntryTime.Value.ToString("yyyy-MM-dd"),
                CarCount = industryCustomerMessageEntityList.Where(y => y.IndustryCustomerAccountId == x.IndustryCustomerAccountId).Count(),
                EntryBusiness = x.EntryBusiness,
                EntryAuditState = x.EntryAuditState,
                EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                EntryMoneyTotal = entryMoneyTotal,
                CarNumString = string.Join(",", industryCustomerMessageEntityList.Where(u => u.IndustryCustomerAccountId == x.IndustryCustomerAccountId).Select(x => x.CarNum).ToArray())
            }).Skip(skip).Take(pageSize);

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = appCustomerFollowUpDtoSelect.ToList(),
                records = queryCustomerMessageEntityList.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };

        }

        /// <summary>
        /// 返回车辆入账信息
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<RecordEntryIndustryDto>> GetCarRecordedMessageAsync(string carNum)
        {
            //查询入账记录查询基础数据
            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(it => it.CarNum == carNum).OrderByDescending(x=>x.EntryDate).ToListAsync();

            var queryList = queryRecordEntryFoundationList.Select(x => new RecordEntryIndustryDto
            {
                CostomerUnit = x.CostomerUnit,
                CarNum=x.CarNum,
                EntryAmounts = x.EntryAmount,
                EntryDateStr = x.EntryDate?.ToString("yyyy-MM-dd"),
                NextTimePayDateStr = x.NextTimePayDate?.ToString("yyyy-MM-dd"),
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                EntryBusiness = x.EntryBusiness,
                CostType = x.CostType,
            }).ToList();

            return queryList;
        }

        /// <summary>
        /// 返回业务员入账异常单量
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        public async Task<int> GetAbnormalEntryCountAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.EntryBusiness == user.RealName && x.EntryAuditState == "退回").ToListAsync();

            var query = queryIndustryCustomerMessageList.GroupBy(x => x.IndustryCustomerAccountId).ToList();

            return query.Count;
        }

        /// <summary>
        /// 获取退回的入帐单集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageDto>> GetAbnormalEntryListAsync(ApiFilters apiFilters)
        {
            var query = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.EntryAuditState == "退回");
            if (apiFilters.UserId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.UserId);
                query = query.Where(x => x.EntryBusiness == user.RealName);
            }
            var queryList = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();
            var groupList = queryList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.FirstOrDefault()).ToList();
            var carNumGroups = queryList
                                .GroupBy(x => x.IndustryCustomerAccountId)
                                .ToDictionary(
                                    g => g.Key,
                                    g => g.Select(x => x.CarNum).ToList()
                                );

            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var exitWebTaskDtoSelect = groupList
                                         .Select(x =>
                                         {
                                           // 从缓存的分组中获取当前项的 CarNum 列表
                                           var carNums = carNumGroups.TryGetValue(x.IndustryCustomerAccountId, out var list)
                                                 ? list
                                                 : new List<string>();

                                             return new IndustryCustomerMessageDto
                                             {
                                                 Id = x.Id,
                                                 BelongingBusiness = x.BelongingBusiness,
                                                 CostomerUnit = x.CostomerUnit,
                                                 EntryAuditState = x.EntryAuditState,
                                                 FeeType = x.FeeType,
                                                 EntryType = x.EntryType,
                                                 EntryTimeStr = x.EntryTime?.ToString("yyyy-MM-dd"),
                                                 EntryMoneyTotal = x.EntryMoney,
                                                 RealityCollectionPeople = x.RealityCollectionPeople,
                                                 EntryAuditStateRemarks = x.EntryAuditStateRemarks,
                                                 TotalCar = carNums.Count,
                                               CarNumString = string.Join(",", carNums)
                                           };
                                         })
                                         .Skip(skip)
                                         .Take(apiFilters.rows)
                                         .ToList();

            return new PagedResult<IndustryCustomerMessageDto>
            {
                rows = exitWebTaskDtoSelect,
                records = groupList.Count,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }
    }
}
