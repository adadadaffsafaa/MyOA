using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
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

            foreach(var item in queyList)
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
        /// <param name="id"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> PrintGPSNetworkAccessProveAsync(string id, string userName)
        {
            var query = await _context.GpsNetworkAccessProve.FirstOrDefaultAsync(x => x.Id == id);
            if (query != null)
            {
                var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "GPSNetworkAccessProveTemplate.xlsx";
                string guid = Guid.NewGuid().ToString("N");
                var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "GPS-" + query.CarNum + "-" + id + ".xlsx";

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
                        worksheet.Cells["D5"].Value = query.ContactPhone;
                        worksheet.Cells["A6"].Value = query.CarNum;
                        worksheet.Cells["D6"].Value = query.CarType;
                        worksheet.Cells["A7"].Value = query.CarBrand;
                        worksheet.Cells["B7"].Value = query.CarModel;
                        worksheet.Cells["D7"].Value = query.FrameNumber;
                        worksheet.Cells["A8"].Value = query.QuasiTractionTotalMass;
                        worksheet.Cells["B8"].Value = query.ApprovedLoadCapacity;
                        worksheet.Cells["D8"].Value = query.ApprovedPassengerCapacity;
                        worksheet.Cells["A10"].Value = query.VehicleTerminalModel;
                        worksheet.Cells["C10"].Value = query.ProduceFactory;
                        worksheet.Cells["A11"].Value = query.AnnouncementBatch;
                        worksheet.Cells["D11"].Value = query.SimCardNumber;
                        worksheet.Cells["A12"].Value = query.NetworkAccessDate == null ? "" : query.NetworkAccessDate.Value.Year + "  " + query.NetworkAccessDate.Value.Month+ " " + query.NetworkAccessDate.Value.Day;
                        worksheet.Cells["C12"].Value = query.HandledBy;
                        worksheet.Cells["E12"].Value = query.HandledByPhone;

                        // 保存为新文件
                        package.SaveAs(new FileInfo(psiFileName));

                        // 打印模板文件
                        ProcessStartInfo psi = new()
                        {
                            FileName = psiFileName,
                            Verb = "print",
                            UseShellExecute = true
                        };

                        Process printProcess = Process.Start(psi);

                        // 等待打印进程完成
                        printProcess.WaitForExit();

                        // 检查退出代码
                        if (printProcess.ExitCode == 0)
                        {
                            query.Printed = userName;
                            query.PrintedTime = DateTime.Now;
                            query.HandleState = "已处理";
                            var updataBool = await _context.SaveChangesAsync() > 0;

                            if (updataBool)
                            {
                                return "打印成功";
                            }
                            else
                            {
                                return "打印失败";
                            }
                        }
                        else
                        {
                            return "打印失败";
                        }

                    }
                    catch (Exception ex)
                    {
                        log.Error("GPS入账证明打印异常信息：" + ex.Message);
                        return "打印失败";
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
        /// <param name="id"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<string> PrintIntelligentVideoNetworkAccessProveAsync(string id, string userName)
        {
            var query = await _context.IntelligentVideoNetworkAccessProve.FirstOrDefaultAsync(x => x.Id == id);
            if (query != null)
            {

                var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "IntelligentVideoNetworkAccessProveTemplate.xlsx";
                string guid = Guid.NewGuid().ToString("N");
                var psiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "NetworkAccessProve" + Path.DirectorySeparatorChar + "IntelligentVideo-" + query.CarNum + "-" + id + ".xlsx";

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
                        worksheet.Cells["D5"].Value = query.ContactPhone;
                        worksheet.Cells["A7"].Value = query.CarNum;
                        worksheet.Cells["I7"].Value = query.FrameNumber;
                        worksheet.Cells["I10"].Value = query.AnnouncementBatch;
                        worksheet.Cells["A12"].Value = query.MonitoringDeviceModel;
                        worksheet.Cells["D12"].Value = query.Manufacturer;
                        worksheet.Cells["I13"].Value = query.NetworkAccessDate == null ? "" : query.NetworkAccessDate.Value.Year + "/" + query.NetworkAccessDate.Value.Month + "/" + query.NetworkAccessDate.Value.Day;
                        worksheet.Cells["I16"].Value = query.CameraNum;

                        // 保存为新文件
                        package.SaveAs(new FileInfo(psiFileName));

                        // 打印模板文件
                        ProcessStartInfo psi = new()
                        {
                            FileName = psiFileName,
                            Verb = "print",
                            UseShellExecute = true
                        };

                        Process printProcess = Process.Start(psi);

                        // 等待打印进程完成
                        printProcess.WaitForExit();

                        // 检查退出代码
                        if (printProcess.ExitCode == 0)
                        {
                            query.Printed = userName;
                            query.PrintedTime = DateTime.Now;
                            query.HandleState = "已处理";
                            var updataBool = await _context.SaveChangesAsync() > 0;

                            if (updataBool)
                            {
                                return "打印成功";
                            }
                            else
                            {
                                return "保存数据失败";
                            }
                        }
                        else
                        {
                            return "打印失败";
                        }

                    }
                    catch (Exception ex)
                    {
                        log.Error("GPS入账证明打印异常信息：" + ex.Message);
                        return "打印模板错误,请联系管理员";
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
    }
}
