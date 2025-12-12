using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Prove
{
    public class NetworkAccessProveHandleServiece : INetworkAccessProveHandleService
    {
        private readonly MySQLContext _context;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public NetworkAccessProveHandleServiece(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 入网证明分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<NetworkAccessProveDto>> SearchAsync(NetworkAccessProveFiters filters)
        {
            var queryGpsNetworkAccessProve = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted && x.IsPrinted && x.HandleState != "作废"); //GPS入网数据
            var queryIntelligentVideoNetworkAccessProve = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted && x.IsPrinted && x.HandleState != "作废"); //智能视频入网数据

            if (filters.CarOwner.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
            }
            if (filters.HandleState.IsNotBlank() && filters.HandleState != "全部")
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.HandleState == filters.HandleState);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.HandleState == filters.HandleState);
            }
            if (filters.NetworkAccessProveType.IsNotBlank() && filters.NetworkAccessProveType != "全部")
            {
                if (filters.NetworkAccessProveType == "GPS入网证明")
                {
                    queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Id == "0");
                }
                else if (filters.NetworkAccessProveType == "智能视频入网证明")
                {
                    queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.Id == "0");
                }
            }
            if (filters.StartCreateDateTime != null)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();

                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.Creator == userName);
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.Creator == userName);
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.CarNum.Contains(filters.CarNum));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                queryGpsNetworkAccessProve = queryGpsNetworkAccessProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
                queryIntelligentVideoNetworkAccessProve = queryIntelligentVideoNetworkAccessProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }

            var queryGpsNetworkAccessProveList = await (from g in queryGpsNetworkAccessProve
                                                        select new NetworkAccessProveDto
                                                        {
                                                            Id = g.Id,
                                                            CarOwner = g.CarOwner,
                                                            HandleState = g.HandleState,
                                                            Creator = g.Creator,
                                                            CreateDateTime = g.CreateDateTime,
                                                            NetworkAccessProveType = "GPS入网证明",
                                                            BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                            Printed = g.Printed,
                                                            PrintedTime = g.PrintedTime,
                                                            BelongingBusiness = g.BelongingBusiness,
                                                        }).ToListAsync();

            var queryIntelligentVideoNetworkAccessProveList = await (from g in queryIntelligentVideoNetworkAccessProve
                                                                     select new NetworkAccessProveDto
                                                                     {
                                                                         Id = g.Id,
                                                                         CarOwner = g.CarOwner,
                                                                         HandleState = g.HandleState,
                                                                         Creator = g.Creator,
                                                                         CreateDateTime = g.CreateDateTime,
                                                                         NetworkAccessProveType = "智能视频入网证明",
                                                                         BatchPlaceAnOrderId = g.BatchPlaceAnOrderId,
                                                                         Printed = g.Printed,
                                                                         PrintedTime = g.PrintedTime,
                                                                         BelongingBusiness = g.BelongingBusiness,
                                                                     }).ToListAsync();

            var queryNetworkAccessProveList = queryGpsNetworkAccessProveList.Concat(queryIntelligentVideoNetworkAccessProveList);

            var queryGroupByList = queryNetworkAccessProveList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BatchPlaceAnOrderId).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryGroupByList.Skip(skip).Take(filters.rows).ToList();

            var queryBatchPlaceAnOrderIdArray = queryList.Select(x => x.BatchPlaceAnOrderId).ToArray();
            var networkAccessProveList = queryNetworkAccessProveList.Where(x => queryBatchPlaceAnOrderIdArray.Contains(x.BatchPlaceAnOrderId)).ToList();

            foreach (var item in queryList)
            {
                item.CarSum = networkAccessProveList.Where(x => x.BatchPlaceAnOrderId == item.BatchPlaceAnOrderId).Count();
                item.HandleState = networkAccessProveList.FirstOrDefault(x => x.BatchPlaceAnOrderId == item.BatchPlaceAnOrderId && x.HandleState == "已下单,未处理") != null ? "已下单,未处理" : item.HandleState;
            }

            return new PagedResult<NetworkAccessProveDto>
            {
                rows = queryList.ToList(),
                records = queryGroupByList.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 解锁GPS入网证明
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="ids">主键id数组</param>
        /// <param name="batchPlaceAnOrderId">批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> UnlockGPSNetworkAccessProveAsync(string id, string[] ids, string batchPlaceAnOrderId, string userName)
        {
            var query = _context.GpsNetworkAccessProve.Where(x => !x.IsDeleted && x.HandleState == "已处理");
            if (id.IsNotBlank())
            {
                query = query.Where(x => x.Id == id);
            }
            if (ids != null && ids.Length > 0)
            {
                query = query.Where(x => ids.Contains(x.Id));
            }
            if (batchPlaceAnOrderId.IsNotBlank())
            {
                query = query.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }

            var queyList = await query.ToListAsync();

            foreach (var item in queyList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.HandleState = "已下单,未处理";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 解锁智能视频入网证明
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="ids">主键id数组</param>
        /// <param name="batchPlaceAnOrderId">批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> UnlockIntelligentVideoNetworkAccessProveAsync(string id, string[] ids, string batchPlaceAnOrderId, string userName)
        {
            var query = _context.IntelligentVideoNetworkAccessProve.Where(x => !x.IsDeleted && x.HandleState == "已处理");
            if (id.IsNotBlank())
            {
                query = query.Where(x => x.Id == id);
            }
            if (ids != null && ids.Length > 0)
            {
                query = query.Where(x => ids.Contains(x.Id));
            }
            if (batchPlaceAnOrderId.IsNotBlank())
            {
                query = query.Where(x => x.BatchPlaceAnOrderId == batchPlaceAnOrderId);
            }

            var queyList = await query.ToListAsync();

            foreach (var item in queyList)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.HandleState = "已下单,未处理";
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 打印GPS入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumbe">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> PrintGPSNetworkAccessProveAsync(string id, string proveNumber, string userName)
        {
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => x.Id == id);
            if (query != null)
            {
                if (query.ProveNumber.IsBlank())
                {
                    //最大的证明编号
                    var gpsRenewalProve = _context.GpsNetworkAccessProve
                                        .AsEnumerable()
                                        .Where(x => long.TryParse(x.ProveNumber, out _))
                                        .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                        .FirstOrDefault();
                    long maxProveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? long.Parse(gpsRenewalProve.ProveNumber) : 50435051000;
                    proveNumber = (maxProveNumber + 1).ToString();
                }
                else
                {
                    proveNumber = query.ProveNumber;
                }

                var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSNetworkAccessProveTemplate.xlsx";
                string guid = Guid.NewGuid().ToString("N");
                var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "GPS-" + query.CarNum + "-" + guid + ".xlsx";
                var getPsiFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "GPS-" + query.CarNum + "-" + guid + ".xlsx";

                // 检查文件是否存在
                if (File.Exists(filePath))
                {
                    // 打开模板文件
                    using var package = new ExcelPackage(new FileInfo(filePath));
                    try
                    {
                        // 获取工作表
                        var worksheet = package.Workbook.Worksheets[0];

                        // 将数据填充到指定单元格中
                        worksheet.Cells["D2"].Value = proveNumber;
                        worksheet.Cells["A4"].Value = query.CarOwner;
                        worksheet.Cells["A5"].Value = query.Contacts;
                        worksheet.Cells["D5"].Value = query.ContactPhone;
                        worksheet.Cells["A6"].Value = query.CarNum;
                        worksheet.Cells["D6"].Value = query.CarType;
                        worksheet.Cells["A7"].Value = query.CarBrand;
                        worksheet.Cells["B7"].Value = query.CarModel;
                        worksheet.Cells["D7"].Value = query.FrameNumber;
                        worksheet.Cells["A8"].Value = query.QuasiTractionTotalMass;
                        worksheet.Cells["B8"].Value = query.ApprovedLoadCapacity;
                        worksheet.Cells["D8"].Value = query.ApprovedPassengerCapacity;
                        worksheet.Cells["A10"].Value = query.ProduceFactory;
                        worksheet.Cells["C10"].Value = query.VehicleTerminalModel;
                        worksheet.Cells["E10"].Value = query.GpsDeviceType;
                        worksheet.Cells["E11"].Value = query.SimCardNumber;
                        worksheet.Cells["A12"].Value = query.NetworkAccessDate == null ? "" : query.NetworkAccessDate.Value.Year + "  " + query.NetworkAccessDate.Value.Month +  "  " + query.NetworkAccessDate.Value.Day;
                        worksheet.Cells["C12"].Value = query.HandledBy;
                        worksheet.Cells["E12"].Value = query.HandledByPhone;
                        worksheet.Cells["A15"].Value = query.Remarks;

                        // 保存为新文件
                        package.SaveAs(new FileInfo(psiFileName));

                        query.Printed = userName;
                        query.PrintedTime = DateTime.Now;
                        query.HandleState = "已处理";
                        query.ProveNumber = proveNumber;
                        var updataBool = await _context.SaveChangesAsync() > 0;

                        if (updataBool)
                        {
                            return "存储成功" + getPsiFileName;
                        }
                        else
                        {
                            return "存储数据失败,请联系管理人员";
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("GPS打印异常信息：" + ex.Message);
                        return "打印模板错误（" + ex.Message + "）,请联系管理员";
                    }
                }
                else
                {
                    return "不存在打印模板,请联系管理员";
                }
            }
            else
            {
                return "不存在要打印的数据,请联系管理员";
            }
        }

        /// <summary>
        /// 打印智能视频入网证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> PrintIntelligentVideoNetworkAccessProveAsync(string id, string proveNumber, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => x.Id == id);
            if (query != null)
            {
                /*if (query.ProveNumber.IsBlank())
                {
                    //最大的证明编号
                    var gpsRenewalProve = _context.IntelligentVideoNetworkAccessProve
                                        .AsEnumerable()
                                        .Where(x => long.TryParse(x.ProveNumber, out _))
                                        .OrderByDescending(x => Convert.ToInt64(x.ProveNumber))
                                        .FirstOrDefault();
                    long maxProveNumber = (gpsRenewalProve != null && gpsRenewalProve.ProveNumber != null) ? long.Parse(gpsRenewalProve.ProveNumber) : 50435051000;
                    proveNumber = (maxProveNumber + 1).ToString();
                }
                else
                {
                    proveNumber = query.ProveNumber;
                }*/

                var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "IntelligentVideoNetworkAccessProveTemplate.xlsx";
                string guid = Guid.NewGuid().ToString("N");
                var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "IntelligentVideo-" + query.CarNum + "-" + guid + ".xlsx";
                var getPsiFileName = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "IntelligentVideo-" + query.CarNum + "-" + guid + ".xlsx";

                // 检查文件是否存在
                if (File.Exists(filePath))
                {   
                    // 打开模板文件
                    using var package = new ExcelPackage(new FileInfo(filePath));
                    try
                    {
                        // 获取工作表
                        var worksheet = package.Workbook.Worksheets[0];

                        // 将数据填充到指定单元格中
                        worksheet.Cells["A4"].Value = query.CarOwner;
                        worksheet.Cells["A5"].Value = query.Contacts;
                        worksheet.Cells["F5"].Value = query.ContactPhone;
                        worksheet.Cells["A7"].Value = query.CarNum;
                        worksheet.Cells["I7"].Value = query.FrameNumber;
                        worksheet.Cells["A12"].Value = query.MonitoringDeviceModel;
                        worksheet.Cells["D12"].Value = query.Manufacturer;
                        worksheet.Cells["I13"].Value = query.NetworkAccessDate == null ? "" : query.NetworkAccessDate.Value.Year + "/" + query.NetworkAccessDate.Value.Month + "/" + query.NetworkAccessDate.Value.Day;
                        worksheet.Cells["I16"].Value = query.CameraNum != 0 ? query.CameraNum + "个" : "";

                        // 保存为新文件
                        package.SaveAs(new FileInfo(psiFileName));

                        query.PrintedTime = DateTime.Now;
                        query.Printed = userName;
                        query.HandleState = "已处理";
                        query.ProveNumber = proveNumber;
                        var updataBool = await _context.SaveChangesAsync() > 0;

                        if (updataBool)
                        {
                            return "存储成功" + getPsiFileName;
                        }
                        else
                        {
                            return "存储数据失败,请联系管理人员";
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("智能视频打印异常信息：" + ex.Message);
                        return "打印模板错误（" + ex.Message + "）,请联系管理员";
                    }
                }
                else
                {
                    return "不存在打印模板,请联系管理员";
                }
            }
            else
            {
                return "不存在要打印的数据,请联系管理员";
            }
        }

        /// <summary>
        /// 编辑GPS证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> EditGPSProveNumberModelAsync(string id, string proveNumber, string userName)
        {
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var updataBool = false;

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.ProveNumber = proveNumber;

                updataBool = await _context.SaveChangesAsync() > 0;
               
            }

            if (updataBool)
            {
                return "编辑成功";
            }
            else
            {
                return "编辑失败";
            }
        }

        /// <summary>
        /// 编辑智能视频证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<string> EditIntelligentVideoProveNumberModelAsync(string id, string proveNumber, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            var updataBool = false;

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.ProveNumber = proveNumber;

                updataBool = await _context.SaveChangesAsync() > 0;

            }

            if (updataBool)
            {
                return "编辑成功";
            }
            else
            {
                return "编辑失败";
            }
        }
    }
}
