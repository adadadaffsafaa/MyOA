using JC.Core.Interfaces.Sys;
using JC.Core.Models.CBLModel;
using JC.Core.Models.Sys;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using JC.CoreInterfaces;
using JC.Core.Models.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using JC.Core.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Linq;
using JC.Core.Infrastructure;
using JC.Core.Models.XJData;
using log4net;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity.CBLAPI;
using JC.Core.Infrastructure.CBLApiModels;
using JC.Core.Infrastructure.Extentions;
using System.Text;
using JC.Core.Data.Entity.XJData;

namespace JC.Core.Services.AppServices.Sys
{
    public class SysService :ISysService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ITypeService _typeService;
        static readonly HttpClient Client = new HttpClient();
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(SysService).Name);

        public SysService(IMemoryCache memoryCache, ITypeService typeService, MySQLContext context)
        {
            _memoryCache = memoryCache;
            _typeService = typeService;
            _context = context;
        }

        /// <summary>
        /// 获取Token
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetCBLTokenAsync()
        {
            var token = "";
            var exitstsToken = _memoryCache.TryGetValue("CBLtoken", out var caceToken);
            if (!exitstsToken)
            {
                try
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "CBLAPI"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();

                    var tokenUrl = typeList.Where(a => a.TypeName == "tokenUrl").FirstOrDefault().TypeCode;
                    var username = typeList.Where(a => a.TypeName == "username").FirstOrDefault().TypeCode;
                    var password = typeList.Where(a => a.TypeName == "password").FirstOrDefault().TypeCode;

                    var tokenApiUrl = tokenUrl + "api/Login/JWTToken3.0?name=" + username + "&pass=" + password;
                    var response = await Client.GetAsync(tokenApiUrl).ConfigureAwait(false);
                    string rs = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        CBLTokenDto cBLTokenDto = JsonConvert.DeserializeObject<CBLTokenDto>(rs);
                        token = cBLTokenDto.response?.token;
                        int expires_in = Convert.ToInt32(cBLTokenDto.response?.expires_in);

                        MemoryCacheEntryOptions options = new MemoryCacheEntryOptions();
                        options.AbsoluteExpiration = DateTime.Now.AddSeconds(expires_in - 50);
                        _memoryCache.Set("CBLtoken", token, options);
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response != null)
                    {
                        string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                        throw new Exception($"response :{responseContent}", ex);
                    }
                    throw;
                }
            }
            else
            {
                token = caceToken.ToString();
            }

            return token;
        }

        /// <summary>
        /// 获取ApiUrl
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetApiUrlAsync()
        {
            var apiurl = "";
            var exitstsapiurl = _memoryCache.TryGetValue("ApiUrl", out var cacheapiurl);
            if (!exitstsapiurl)
            {
                try
                {
                    var typeList = await (from tg in _context.TypeGroup
                                          join t in _context.Type on tg.Id equals t.TypeGroupId
                                          where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "CBLAPI" && t.TypeName == "tokenUrl"
                                          select new
                                          {
                                              t.TypeName,
                                              t.TypeCode
                                          }).ToListAsync();
                    var tokenUrl = typeList.Where(a => a.TypeName == "tokenUrl").FirstOrDefault().TypeCode;
                    if (!string.IsNullOrEmpty(tokenUrl))
                    {
                        apiurl = tokenUrl;
                        _memoryCache.Set("ApiUrl", tokenUrl); //不设置过期时间，即永不过期
                    }
                }
                catch (WebException ex)
                {
                    if (ex.Response != null)
                    {
                        string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                        throw new Exception($"response :{responseContent}", ex);
                    }
                    throw;
                }
            }
            else
            {
                apiurl = cacheapiurl.ToString();
            }
            return apiurl;
        }

        /// <summary>
        /// 获取车百路用户列表
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> GetCBLUsers(string userName)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/User/GetPageList";

            FilterRules filterRules = new FilterRules
            {
                field = "USER_NAME",
                op = "contains",
                value = userName
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
                log.Info("接口不能用时候返回值：" + rs);
                Console.WriteLine("接口不能用时候返回值：" + rs);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }


        /// <summary>
        /// 获取车百路用户列表
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> GetCustomer(string id)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Customer/GetPageList";
            
            FilterRules filterRules = new FilterRules
            {
                field = "CUSTOMER_ID",
                op = "contains",
                value = id
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetUserInfo(string userId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/User/GetPageList";
            
            FilterRules filterRules = new FilterRules
            {
                field = "USER_ID",
                op = "equal",
                value = userId
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetUserInfoList(IEnumerable<string> userId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/User/GetUserInfoList";
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(userId)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsInUserAllList(IEnumerable<string> userId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetTerminalsInUserAllList";
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(userId)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsAllList(IEnumerable<string> motorCadeLId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetTerminalsAllList";
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(motorCadeLId)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 根据用户id以及车队集批量获取终端信息
        /// </summary>
        /// <param name="motorCadeLId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsForMotorListByUserId(string userId, IEnumerable<string> motorCadeLId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetTerminalsForMotorListByUserId";
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(motorCadeLId),
                keyValue = userId
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 批量获取终端信息
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsInfoList(IEnumerable<int> terminalsId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Location/GetTerminalsInfoList";
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(terminalsId)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 模糊查询获取车辆列表
        /// </summary>
        /// <param name="cxcarfilters"></param>
        /// <returns></returns>
        public async Task<PagedResult<CarAbnormalDto>> GetCarInfo(CXCarFilter cxcarfilters)
        {
            string rs = "";
            string token = await GetCBLTokenAsync();
            string apiUrl = await GetApiUrlAsync() + "api/Terminals/GetPageList";
            int dataCount = 0; 
            IList <FilterRules> filterRulesList = new List<FilterRules>();
            if (cxcarfilters.CarNum != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "DISPLAY_NAME",
                    op = "contains",
                    value = cxcarfilters.CarNum
                };
                filterRulesList.Add(filterRules);
            }
            if (cxcarfilters.CarNumArray != null && !cxcarfilters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                string batchCarNumString = cxcarfilters.CarNumArray.Join(",");
                FilterRules filterRules = new FilterRules
                {
                    field = "DISPLAY_NAME",
                    op = "in",
                    value = batchCarNumString
                };
                filterRulesList.Add(filterRules);
            }
            if (cxcarfilters.TerminalIDArray != null && !cxcarfilters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                string batchTerminalIDString = cxcarfilters.TerminalIDArray.Join(",");
                FilterRules filterRules = new FilterRules
                {
                    field = "SIM_ID",
                    op = "in",
                    value = batchTerminalIDString
                };
                filterRulesList.Add(filterRules);
            }
            if (cxcarfilters.SelfNumber != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "SELF_MADE_NUMBER",
                    op = "contains",
                    value = cxcarfilters.SelfNumber
                };
                filterRulesList.Add(filterRules);
            }

            if (cxcarfilters.SimId != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "MOBILE_ID",
                    op = "contains",
                    value = cxcarfilters.SimId
                };
                filterRulesList.Add(filterRules);
            }

            if (cxcarfilters.TerminalId != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "SIM_ID",
                    op = "contains",
                    value = cxcarfilters.TerminalId
                };
                filterRulesList.Add(filterRules);
            }

            if (cxcarfilters.MotorCadeName != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "MOTORCADE_NAME",
                    op = "equal",
                    value = cxcarfilters.MotorCadeName
                };
                filterRulesList.Add(filterRules);
            }

            if (cxcarfilters.UserId != null)
            {
                FilterRules filterRules = new FilterRules
                {
                    field = "USER_NAME",
                    op = "equal",
                    value = cxcarfilters.UserId
                };
                filterRulesList.Add(filterRules);
            }

            List<CarAbnormalDto> returnlist = new List<CarAbnormalDto>();

            if ((cxcarfilters.TerminalIDArray != null && !cxcarfilters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x))) || (cxcarfilters.CarNumArray != null && !cxcarfilters.CarNumArray.Any(x => string.IsNullOrEmpty(x))) ||cxcarfilters.CarNum != null || cxcarfilters.UserId != null || cxcarfilters.TerminalId != null || cxcarfilters.SimId != null || cxcarfilters.MotorCadeName != null || cxcarfilters.SelfNumber != null)
            {
                UserSubmit userSubmit = new UserSubmit
                {
                    page = cxcarfilters.page,
                    pageSize = cxcarfilters.rows,
                    filterRules = JsonConvert.SerializeObject(filterRulesList)
                };
                try
                {
                    rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
                }
                catch (WebException ex)
                {
                    log.Error("取车百路API:" + ex.ToString());
                    string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                    throw new Exception($"response :{responseContent}", ex);
                }

                JObject jObject = (JObject)JsonConvert.DeserializeObject(rs);
                dataCount = Convert.ToInt32(jObject["dataCount"]);
                List<TerminalsModels> terminalsModels = null;
                if (dataCount > 0)
                {
                    terminalsModels = JsonConvert.DeserializeObject<List<TerminalsModels>>(jObject["data"].ToString());
                    var CarXJAbnormalTime_Data = await _context.CarXJAbnormalTime.FirstOrDefaultAsync(item_Time => !item_Time.IsDeleted);
                    var JGSJ = CarXJAbnormalTime_Data.CarXJAbnormalTime;//异常时间
                    var DW = CarXJAbnormalTime_Data.Company;//单位

                    var terminalsidArr = terminalsModels.Select(b => b.TERMINALS_ID).ToArray();
                    var terminalsidStr = string.Join(",", terminalsidArr);//数组转成字符串
                    var rs_TerminalsInfo = await GetTerminalsInfo(terminalsidStr); //根据TERMINALS_ID获取最后终端数据
                    JObject jObject_TerminalsInfo = (JObject)JsonConvert.DeserializeObject(rs_TerminalsInfo);
                    List<TerminalsInfoAPI> rs_ZDList = JsonConvert.DeserializeObject<List<TerminalsInfoAPI>>(jObject_TerminalsInfo["response"]["data"].ToString());

                    string rs_ZDXX = await GetTerminalInfoByTerminalsIds(terminalsidStr);  //根据终端ID集获取终端数据
                    JObject jObject_ZDXX = (JObject)JsonConvert.DeserializeObject(rs_ZDXX);
                    List<TerminalsModels> rs_ZDXXList = JsonConvert.DeserializeObject<List<TerminalsModels>>(jObject_ZDXX["data"].ToString());

                    var displayNameArr = terminalsModels.Select(b => b.DISPLAY_NAME).ToArray();
                    var abnormalList = await _context.CarAbnormal.Where(x => !x.IsDeleted && displayNameArr.Contains(x.CarNum)).ToListAsync();

                    foreach (var terminalsModel in terminalsModels)
                    {
                        var terminalsInfo = rs_ZDList.Where(a => a.TERMINALS_ID == terminalsModel.TERMINALS_ID).FirstOrDefault();
                        var terminals = rs_ZDXXList.Where(a => a.TERMINALS_ID == terminalsModel.TERMINALS_ID).FirstOrDefault();
                        if (null == terminalsInfo) //rs_ZDList.Count == 0
                        {
                            CarAbnormalDto CarAbnormal = new CarAbnormalDto()
                            {
                                Id = terminalsModel.TERMINALS_ID.ToString(),
                                //TerminalID = terminals == null ? "" : terminals.TERMINALS_ID.ToString(),//终端ID
                                TerminalID = terminals == null ? "" : terminals.SIM_ID.ToString(),//终端ID
                                SimID = terminals.MOBILE_ID == null ? "" : terminals.MOBILE_ID.ToString(),//Sim卡号
                                CarNum = terminals == null ? "" : terminals.DISPLAY_NAME.ToString(),//车牌号
                                CarNumber = terminals == null ? "" : (terminals.SELF_MADE_NUMBER ?? ""),
                                CUSTOMER_ID = terminalsModel.CUSTOMER_ID.ToString(),
                                CUSTOMER_NAME = terminalsModel.CUSTOMER_NAME,
                                MotorCadeName = terminalsModel.MOTORCADE_NAME,
                                CBLId = "",//车百路平台车辆ID                                     
                                YNAbnormal = "是",//是否异常
                                AbnormalType = "离线",//异常类型
                                AbnormalDate = Convert.ToDateTime("1900-01-01 00:00:00"),//异常时间
                                AbnormalDateString = "1900-01-01 00:00:00",
                                AbnormalDuration = 0,//异常时长
                                AbnormalDurationString = "0" + DW,
                                TimeUnit = DW,
                                FollowUp = "",//本次跟进情况
                                QThreemaintain = "",//前三次维护情况                           
                                Remarks = ""//备注
                            };

                            var abnormalentity = abnormalList.Where(a => a.CarNum == terminalsModel.DISPLAY_NAME).FirstOrDefault();
                            if (abnormalentity != null) { CarAbnormal.FollowUp = abnormalentity.FollowUp; }
                            returnlist.Add(CarAbnormal);
                        }
                        else
                        {
                            var DISPLAY_NAME = terminalsInfo.DISPLAY_NAME;//车牌号
                            var LOCATION_TIME = terminalsInfo.LOCATION_TIME;//位置
                            var IO_STATE = terminalsInfo.IO_STATE;//正反转，if ((item.IO_STATE & 0x800) == 0x800) {sZhengFanZhuan = "反转";} else if ((item.IO_STATE & 0x1000) == 0x1000) {sZhengFanZhuan = "正转";}
                            var SPEED_SATELLITE = terminalsInfo.SPEED_SATELLITE;//卫星速度
                            var SPEED_SENSOR = terminalsInfo.SPEED_SENSOR;//传感器速度
                            var ACC_CHANGE_TIME = terminalsInfo.ACC_CHANGE_TIME;//ACC开时，点火续时：当前时间
                            var ACCON_STATIC_FLAG = terminalsInfo.ACCON_STATIC_FLAG;
                            var ACCON_STATIC_TIME = terminalsInfo.ACCON_STATIC_TIME;//静止续时：当前时间
                            var VOLTAGE = terminalsInfo.VOLTAGE;//电压
                            var STATE = terminalsInfo.STATE;//不定位：STATE & 0x02 != 0x02 ，离线： STATE & 0x01 != 0x01
                            var LONGITUDE = terminalsInfo.LONGITUDE;//经度
                            var LATITUDE = terminalsInfo.LATITUDE;//纬度      
                            //车百路终端最后一次传回的位置时间
                            var ssss = terminalsInfo.LOCATION_TIME.ToString();//位置
                            var CBLLasTime = Convert.ToDateTime(ssss);
                            //当前时间
                            DateTime GetNowTime = DateTime.Now;
                            //目前已经离线的时长
                            TimeSpan T3 = GetNowTime - CBLLasTime;

                            //用车百路的TERMINALS_ID去查询OA,车队中有没有此车
                            string AbnormalType = "";  //异常类型
                            string YNAbnormal = "";    //是否异常
                            DateTime? AbnormalDate = null;//异常时间
                            double getMinute = 0;
                            if (DW == "分钟")
                            {
                                getMinute = T3.TotalMinutes; //将这个天数转换成分钟, 返回值是double类型的
                                getMinute = Convert.ToInt32(getMinute);

                                //判断终端离线时间是否大于设置的异常间隔时间
                                if (getMinute > Convert.ToInt32(JGSJ))
                                {
                                    //当为异常时，将异常车辆加入车辆异常表
                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                }
                                else
                                {
                                    //在不离线的基础之上，判断是否不定位                          
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                                    {
                                        AbnormalType = "不定位";
                                        YNAbnormal = "是";
                                        AbnormalDate = CBLLasTime;
                                    }
                                    else    //车辆正常时
                                    {
                                        AbnormalType = "";//当为大于设定时间时，为离线
                                        YNAbnormal = "否";
                                        AbnormalDate = null;
                                        getMinute = 0;
                                    }
                                }
                            }
                            else if (DW == "小时")
                            {
                                getMinute = T3.TotalHours; //将这个天数转换成小时, 返回值是double类型的
                                getMinute = Convert.ToInt32(getMinute);

                                //判断终端离线时间是否大于设置的异常间隔时间
                                if (getMinute > Convert.ToInt32(JGSJ))
                                {
                                    //当为异常时，将异常车辆加入车辆异常表
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线                                
                                }
                                else
                                {
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                                    {

                                        AbnormalType = "不定位";
                                        YNAbnormal = "是";
                                        AbnormalDate = CBLLasTime;
                                    }
                                    else    //车辆正常时
                                    {
                                        AbnormalType = "";//当为大于设定时间时，为离线
                                        YNAbnormal = "否";
                                        AbnormalDate = null;
                                        getMinute = 0;
                                    }
                                }
                            }
                            else if (DW == "天")
                            {
                                getMinute = T3.TotalDays; //将这个天数转换成天数, 返回值是double类型的（其实不必转换，因为t3默认就是天数） 得到：
                                getMinute = Convert.ToInt32(getMinute);

                                //判断终端离线时间是否大于设置的异常间隔时间
                                if (getMinute > Convert.ToInt32(JGSJ))
                                {
                                    //当为异常时，将异常车辆加入车辆异常表
                                    AbnormalType = "离线";//当间隔大于设定时间时，为离线
                                    YNAbnormal = "是";
                                    AbnormalDate = CBLLasTime;
                                }
                                else
                                {
                                    //在不离线的基础之上，判断是否不定位                            
                                    if ((Convert.ToInt32(STATE) & 0x02) != 0x02)
                                    {
                                        AbnormalType = "不定位";
                                        YNAbnormal = "是";
                                        AbnormalDate = CBLLasTime;
                                    }
                                    else  //车辆正常时
                                    {
                                        AbnormalType = "";//当为大于设定时间时，为离线
                                        YNAbnormal = "否";
                                        AbnormalDate = null;
                                        getMinute = 0;
                                    }
                                }
                            }
                            CarAbnormalDto CarAbnormal = new CarAbnormalDto()
                            {
                                Id = terminalsModel.TERMINALS_ID.ToString(),
                                //TerminalID = terminalsInfo.TERMINALS_ID.ToString(),//终端ID 
                                TerminalID = terminalsInfo.SIM_ID,//终端ID
                                SimID = terminals.MOBILE_ID,//Sim卡号
                                CarNum = terminalsInfo.DISPLAY_NAME,//车牌号
                                CarNumber = terminalsModel.SELF_MADE_NUMBER == null ? "" : terminalsModel.SELF_MADE_NUMBER,
                                CBLId = "",//车百路平台车辆ID                                     
                                YNAbnormal = YNAbnormal,//是否异常
                                AbnormalType = AbnormalType,//异常类型
                                AbnormalDate = CBLLasTime,//异常时间
                                AbnormalDateString = CBLLasTime.ToString("yyyy-MM-dd HH:mm"),
                                AbnormalDuration = Convert.ToInt32(getMinute),//异常时长
                                AbnormalDurationString = Convert.ToInt32(getMinute).ToString() + DW,
                                CUSTOMER_ID = terminalsModel.CUSTOMER_ID.ToString(),
                                CUSTOMER_NAME = terminalsModel.CUSTOMER_NAME,
                                MotorCadeName = terminalsModel.MOTORCADE_NAME,
                                TimeUnit = DW,
                                FollowUp = "",//本次跟进情况
                                QThreemaintain = "",//前三次维护情况                           
                                Remarks = ""//备注
                            };

                            var abnormalentity =  abnormalList.FirstOrDefault(x => !x.IsDeleted && x.CarNum == terminalsModel.DISPLAY_NAME.ToString());
                            if (abnormalentity != null) { CarAbnormal.FollowUp = abnormalentity.FollowUp; }
                            returnlist.Add(CarAbnormal);
                        }
                    }
                }
            }

            PagedResult<CarAbnormalDto> pList = new PagedResult<CarAbnormalDto>
            {
                rows = returnlist,
                pagesize = cxcarfilters.rows,
                page = cxcarfilters.page,
                records = dataCount
            };
            return pList;
        }

        /// <summary>
        /// 获取车队信息
        /// </summary>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        public async Task<string> GetMotorCade(string motorCadeId)
        {
            string token = "";
            string rs = "";
            token = await GetCBLTokenAsync().ConfigureAwait(true);

            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/MotorCade/GetFormData?MOTORCADE_ID=" + motorCadeId;
            
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 批量获取车队信息
        /// </summary>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        public async Task<string> GetMotorCadeList(IEnumerable<string> motorCadeId)
        {
            string token = "";
            string rs = "";
            token = await GetCBLTokenAsync().ConfigureAwait(true);

            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/MotorCade/GetFormDataList";

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000,
                filterRules = JsonConvert.SerializeObject(motorCadeId)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 获取用户关联车辆
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetRelationByUserID(string userId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetRelationByUserIDExt?UserID=" + userId;
            

            FilterRules filterRules = new FilterRules
            {
                field = "UserID",
                op = "equal",
                value = userId
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000000000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }



        /// <summary>
        /// 根据用户与车队获取终端
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        public async Task<string> GetDataByTerminalsForMotor(string userId, string motorCadeId)
        {
            string token = "";
            string rs = "";
            token = await GetCBLTokenAsync().ConfigureAwait(true);
            IList<FilterRules> filterRules1 = new List<FilterRules>();
            FilterRules filterRules = new FilterRules
            {
                field = "UserID",
                op = "contains",
                value = userId
            };
            filterRules1.Add(filterRules);
            FilterRules filterRulesa = new FilterRules
            {
                field = "MOTORCADE_ID",
                op = "equal",
                value = motorCadeId
            };
            filterRules1.Add(filterRulesa);
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 5000,
                filterRules = JsonConvert.SerializeObject(filterRules1)
            };
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetDataByTerminalsForMotor?UserID=" + userId + "&MOTORCADE_ID=" + motorCadeId;
            
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        

        /// <summary>
        /// 根据simId获取终端信息
        /// 新接口未完成
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        public async Task<string> GetSingleTerminalInfo(string simId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetSingleTerminalInfo";
            
            FilterRules filterRules = new FilterRules
            {
                field = "SIM_ID",
                op = "contains",
                value = simId
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };

            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }

            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }


        /// <summary>
        /// 根据simId获取终端信息
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        public async Task<string> GetPageList(string carnum)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetPageList";
            

            FilterRules filterRules = new FilterRules
            {
                field = "DISPLAY_NAME",
                op = "contains",
                value = carnum
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 根据车队ID获取车辆总数
        /// </summary>
        /// <param name="motorCadeId"></param>
        /// <returns></returns>
        public async Task<int> GetMotorCadeCarSum(string userId, string motorCadeId)
        {
            string rs =await GetDataByTerminalsForMotor(userId, motorCadeId);
            JObject json1 = (JObject)JsonConvert.DeserializeObject(rs);
            JArray relationArr = (JArray)JsonConvert.DeserializeObject(json1["response"]["data"].ToString());
            //List<CarItem> carItems = JsonConvert.DeserializeObject<List<CarItem>>(rs);

            return relationArr.Count;
        }

        /// <summary>
        /// 根据终端ID获取终端信息
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        public async Task<string> GetDataFrom(string terminalsId)
        {
            string rs = "";
            string token = await GetCBLTokenAsync();

            string apiUrl = await GetApiUrlAsync() + "api/Terminals/GetDataFrom?TERMINALS_ID=" + terminalsId;
            
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;

        }

        /// <summary>
        /// 根据终端ID集获取终端信息
        /// </summary>
        /// <param name="terminalsIds"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalInfoByTerminalsIds(string terminalsIds)
        {
            string rs;
            string token = await GetCBLTokenAsync();

            string apiUrl = await GetApiUrlAsync() + "api/Terminals/GetTerminalInfoByTerminalsIds?keyValue=" + terminalsIds;

            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 根据TERMINALS_ID获取最后终端数据
        /// </summary>
        /// <param name="TERMINALS_ID"></param>
        /// <returns></returns>
        //参数必须为json格式
        public async Task<string> GetTerminalsInfo(string TERMINALS_ID)
        {
            string rs;
            string token = await GetCBLTokenAsync();
            string apiUrl = await GetApiUrlAsync() + "api/Location/GetTerminalsInfo?keyValue=" + TERMINALS_ID;
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        //入库数据
        public async Task<string> GetWarehouseBySimID(string vids, string btime, string etime)
        {
            string rs;
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Location/GetWarehouseBySimID?page=1&pageSize=5000000&keyValue=" + vids + "&starttime=" + btime + "&endtime=" + etime;
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;

        }

        //历史轨迹
        public async Task<string> GetHistoryDataBySimID(string vids, string btime, string etime)
        {
            string rs;
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "/api/Location/GetHistoryDataBySimID?page=1&pageSize=5000000&SimID=" + vids + "&starttime=" + btime + "&endtime=" + etime;
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;

        }

        /// <summary>
        /// 根据终端ID获取油量线性表数据
        /// </summary>
        /// <param name="terminalsId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsOilLinearAnalysis(string vids, string btime, string etime)
        {
            string rs;
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Report/GetTerminalsOilLinearAnalysis?SIM_ID=" + vids + "&starttime=" + btime + "&endtime=" + etime;
            try
            {
                rs = await SendGetRequestAsync(apiUrl, token).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 获取客户列表接口
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<string> GetXJUserList()
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Customer/GetPageList";
            
            FilterRules filterRules = new FilterRules
            {
                field = "CUSTOMER_ID",
                op = "equal",
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;

        }

        

        /// <summary>
        /// 获取车队列表接口
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<string> GetMotorcadeInfoList()
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/MotorCade/GetPageList";
            

            FilterRules filterRules = new FilterRules
            {
                field = "USER_ID",
                op = "equal",
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 3000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        

        /// <summary>
        /// 获取车辆列表接口
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task<string> GetCarList()
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetPageList";
            
            FilterRules filterRules = new FilterRules
            {
                field = "USER_ID",
                op = "equal",
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;

        }


        

        //获取客户下的车队【目前正在测试使用】
        public async Task<string> GetIDMotorcadeInfoList(string CUSTOMER_ID)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/MotorCade/GetPageList";
            
            FilterRules filterRules = new FilterRules
            {
                field = "CUSTOMER_ID",
                op = "equal",
                value = CUSTOMER_ID,
            };

            IList<FilterRules> filterRulesList = new List<FilterRules>
            {
                filterRules
            };

            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 1000,
                filterRules = JsonConvert.SerializeObject(filterRulesList)
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 异步发送Get请求
        /// </summary>
        /// <param name="apiUrl">apiUrl</param>
        /// <param name="token">token</param>
        /// <returns></returns>
        private async Task<string> SendGetRequestAsync(string apiUrl, string token)
        {
            var rs = "";
            try
            {
                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var res = await Client.GetAsync(apiUrl);
                rs = await res.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 异步发送Post请求
        /// </summary>
        /// <param name="apiUrl">apiUrl</param>
        /// <param name="token">token</param>
        /// <param name="userSubmit">需要提交的参数</param>
        /// <returns></returns>
        private async Task<string> SendPostRequestAsync(string apiUrl, string token, object userSubmit)
        {
            var rs = "";
            try
            {
                var str = JsonConvert.SerializeObject(userSubmit);
                HttpContent contents = new StringContent(str);
                contents.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await Client.PostAsync(apiUrl, contents).ConfigureAwait(false);
                rs = await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }


        /// <summary>
        /// 获取终端上月报警统计信息
        /// </summary>
        /// <param name="simId"></param>
        /// <returns></returns>
        public async Task<string> GetTerminalsAlarmTypeCount(string simId)
        {
            string token = await GetCBLTokenAsync().ConfigureAwait(true);
            string rs = "";
            string apiUrl = await GetApiUrlAsync().ConfigureAwait(true) + "api/Terminals/GetTerminalsAlarmTypeCount?simId="+simId;
            UserSubmit userSubmit = new UserSubmit
            {
                page = 1,
                pageSize = 100000
            };
            try
            {
                rs = await SendPostRequestAsync(apiUrl, token, userSubmit).ConfigureAwait(false);
            }
            catch (WebException ex)
            {
                log.Error("取车百路API:" + ex.ToString());
                string responseContent = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                throw new System.Exception($"response :{responseContent}", ex);
            }
            return rs;
        }

        /// <summary>
        /// 同步超速、疲劳驾驶报警（批量处理，收集错误统一打印）
        /// </summary>
        /// <returns></returns>
        public async Task GetTerminalsAlarmTypeCountAsync()
        {
            const int batchSize = 100; // 每批处理100辆车辆
            var totalCars = await _context.CarAbnormal.CountAsync();
            var processed = 0;

            string token = await GetCBLTokenAsync().ConfigureAwait(true);

            // 用于收集所有处理失败的车辆信息
            var errorList = new List<string>();

            while (processed < totalCars)
            {
                // 分批查询车辆信息（使用AsNoTracking避免跟踪）
                var cars = await _context.CarAbnormal
                    .AsNoTracking()
                    .OrderBy(c => c.Id)
                    .Skip(processed)
                    .Take(batchSize)
                    .ToListAsync();

                var updates = new List<(string Id, int CsNum, int PlNum)>();

                foreach (var car in cars)
                {
                    try
                    {
                        // 调用API获取报警数据
                        var (csNum, plNum) = await GetAlarmDataForCar(token, car.SimID);
                        updates.Add((car.Id, csNum, plNum));
                    }
                    catch (Exception ex)
                    {
                        // 收集错误信息，不立即打印
                        errorList.Add($"车辆 {car.SimID} 获取报警失败: {ex.Message}");

                        // 保留原始值作为默认
                        updates.Add((car.Id, car.csNum, car.plNum));
                    }
                }

                // 批量更新数据库（仅修改csNum和plNum字段）
                foreach (var update in updates)
                {
                    var entity = new CarAbnormalEntity { Id = update.Id };
                    _context.Attach(entity);
                    entity.csNum = update.CsNum;
                    entity.plNum = update.PlNum;
                    _context.Entry(entity).Property(x => x.csNum).IsModified = true;
                    _context.Entry(entity).Property(x => x.plNum).IsModified = true;
                }

                await _context.SaveChangesAsync();
                processed += batchSize;
            }

            // 批量打印所有错误
            if (errorList.Any())
            {
                var allErrors = string.Join("; ", errorList);
                log.Error($"以下车辆报警数据获取失败: {allErrors}");
            }
        }

        /// <summary>
        /// 通过车百路API获取车辆报警
        /// </summary>
        /// <param name="token"></param>
        /// <param name="simId"></param>
        /// <returns></returns>
        private async Task<(int csNum, int plNum)> GetAlarmDataForCar(string token, string simId)
        {
            if (string.IsNullOrEmpty(simId)) return (0, 0);

            string apiUrl = $"{await GetApiUrlAsync().ConfigureAwait(true)}api/Terminals/GetTerminalsAlarmTypeCount?simId={simId}";

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await httpClient.PostAsync(apiUrl,
                new StringContent(JsonConvert.SerializeObject(new UserSubmit()),
                Encoding.UTF8,
                "application/json"));

            response.EnsureSuccessStatusCode();

            var rs = await response.Content.ReadAsStringAsync();
            var alarmData = JsonConvert.DeserializeObject<AlarmResponse>(rs);

            var csNum = 0;
            var plNum = 0;

            foreach (var alarm in alarmData?.response?.data ?? Enumerable.Empty<AlarmItem>())
            {
                switch (alarm.ALARM)
                {
                    case "2": csNum = alarm.Total; break;
                    case "15": plNum = alarm.Total; break;
                }
            }

            return (csNum, plNum);
        }

        /// <summary>
        /// 报警响应数据结构
        /// </summary>
        public class AlarmResponse
        {
            public ResponseData response { get; set; }
        }

        public class ResponseData
        {
            public List<AlarmItem> data { get; set; }
        }

        public class AlarmItem
        {
            public string ALARM { get; set; }
            public int Total { get; set; }
        }

    }
}
