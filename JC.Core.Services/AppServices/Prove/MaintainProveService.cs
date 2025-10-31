using Aspose.Pdf.Devices;
using AutoMapper;
using iText.Forms;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Prove;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;

namespace JC.Core.Services.AppServices.Prove
{
    /// <summary>
    /// 维修证明逻辑层
    /// </summary>
    public class MaintainProveService : IMaintainProveService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        StatusDto Fail(string msg) => new() { Success = false, Message = msg };

        public MaintainProveService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<MaintainProveDto>> SearchAsync(MaintainProveFiters filters)
        {
            var queryMaintainProve = _context.MaintainProve.Where(x => !x.IsDeleted);

            if (filters.CarOwner.IsNotBlank())
                queryMaintainProve = queryMaintainProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
            if (filters.StartCreateDateTime != null)
                queryMaintainProve = queryMaintainProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            if (filters.EndCreateDateTime != null)
                queryMaintainProve = queryMaintainProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();
                queryMaintainProve = queryMaintainProve.Where(x => x.Creator == userName);
            }
            if (filters.CarNum.IsNotBlank())
                queryMaintainProve = queryMaintainProve.Where(x => x.CarNum.Contains(filters.CarNum));
            if (filters.ProveNumber.IsNotBlank())
                queryMaintainProve = queryMaintainProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            if (filters.AuditState.IsNotBlank() && filters.AuditState != "全部")
                queryMaintainProve = queryMaintainProve.Where(x => x.AuditState == filters.AuditState);
            if (filters.PrintedHandleState.IsNotBlank() && filters.PrintedHandleState != "全部")
                queryMaintainProve = queryMaintainProve.Where(x => x.PrintedHandleState == filters.PrintedHandleState);
            if (filters.Remarks.IsNotBlank())
                queryMaintainProve = queryMaintainProve.Where(x => x.Remarks.Contains(filters.Remarks));
            if (filters.IsInvalidatedStr.IsNotBlank() && filters.IsInvalidatedStr != "全部")
            {
                var isInvalidated = filters.IsInvalidatedStr == "是";
                queryMaintainProve = queryMaintainProve.Where(x => x.IsInvalidated == isInvalidated);
            }

            var querySelect = queryMaintainProve.Select(x => new MaintainProveDto
            {
                Id = x.Id,
                CarOwner = x.CarOwner,
                Creator = x.Creator,
                CreateDateTime = x.CreateDateTime,
                CarNum = x.CarNum,
                ElectronicSealUse = x.ElectronicSealUse,
                ProveNumber = x.ProveNumber,
                LicensePlateColor = x.LicensePlateColor,
                RepairDate = x.RepairDate,
                MaintainDate = x.MaintainDate,
                IsMaintainVehicleTerminal = x.IsMaintainVehicleTerminal,
                IsReplaceSim = x.IsReplaceSim,
                OldSImCardNumber = x.OldSImCardNumber,
                NewSImCardNumber = x.NewSImCardNumber,
                IsReplaceVehicleTerminal = x.IsReplaceVehicleTerminal,
                OldVehicleTerminalType = x.OldVehicleTerminalType,
                NewVehicleTerminalType = x.NewVehicleTerminalType,
                GpsDeviceType = x.GpsDeviceType,
                ProduceFactory = x.ProduceFactory,
                GpsDeviceModel = x.GpsDeviceModel,
                HandleName = x.HandleName,
                HandleDriverTel = x.HandleDriverTel,
                HandleDate = x.HandleDate,
                WorkMan = x.WorkMan,
                WorkManDriverTel = x.WorkManDriverTel,
                WorkDate = x.WorkDate,
                AuditTime = x.AuditTime,
                AuditName = x.AuditName,
                AuditState = x.AuditState,
                PrintedTime = x.PrintedTime,
                Printed = x.Printed,
                PrintedHandleState = x.PrintedHandleState,
                IsInvalidated = x.IsInvalidated,
                IsInvalidatedStr = x.IsInvalidated ? "是" : "否",
                ProveRemarks = x.ProveRemarks,
                Remarks = x.Remarks,
                InvalidatedRemarks = x.InvalidatedRemarks,
                AuditRemarks = x.AuditRemarks,
                CarOwnerAllyProveUrlAddress = x.CarOwnerAllyProveUrlAddress,
                CarOwnerAllyImageUrlAddress = x.CarOwnerAllyImageUrlAddress,
                CarrierAllyProveUrlAddress = x.CarrierAllyProveUrlAddress,
                CarrierAllyImageUrlAddress = x.CarrierAllyImageUrlAddress
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryList = await querySelect.OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<MaintainProveDto>
            {
                rows = queryList,
                records = await querySelect.CountAsync(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        public async Task<MaintainProveDto> GetDataByIdAsync(string id)
        {
            var maintainProve = await _context.MaintainProve.FirstOrDefaultAsync(x => x.Id == id);
            var dto = _mapper.Map<MaintainProveEntity, MaintainProveDto>(maintainProve);
            if (dto != null)
            {
                dto.IsInvalidatedStr = dto.IsInvalidated ? "是" : "否";
                List<String> businessTypeList = new();
                if (dto.IsMaintainVehicleTerminal)
                {
                    businessTypeList.Add("维修终端");
                }
                if (dto.IsReplaceSim)
                {
                    businessTypeList.Add("更换sim卡号");
                }
                if (dto.IsReplaceVehicleTerminal)
                {
                    businessTypeList.Add("更换车载终端");
                }
                dto.BusinessTypeStr = businessTypeList.Join(",");
            }

                return dto;
        }

        public async Task<StatusDto> AddDateAsync(MaintainProveDto dto)
        {
            var entity = _mapper.Map<MaintainProveDto, MaintainProveEntity>(dto);
            entity.Init();
            entity.IsInvalidated = false;
            entity.PrintedHandleState = "未打印";
            entity.AuditState = "待审核";

            _context.MaintainProve.Add(entity);
            var result = new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
            return result;
        }

        public async Task<StatusDto> EditDateAsync(MaintainProveDto dto)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            if (prove == null)
                return Fail("未找到该证明，编辑失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，编辑失败");

            if (prove.AuditState == "已审核")
                return Fail("该证明已审核，编辑失败");

            prove.ElectronicSealUse = dto.ElectronicSealUse;
            prove.CarOwner = dto.CarOwner;
            prove.CarNum = dto.CarNum;
            prove.LicensePlateColor = dto.LicensePlateColor;
            prove.RepairDate = dto.RepairDate;
            prove.MaintainDate = dto.MaintainDate;
            prove.IsMaintainVehicleTerminal = dto.IsMaintainVehicleTerminal;
            prove.IsReplaceSim = dto.IsReplaceSim;
            prove.OldSImCardNumber = dto.OldSImCardNumber;
            prove.NewSImCardNumber = dto.NewSImCardNumber;
            prove.IsReplaceVehicleTerminal = dto.IsReplaceVehicleTerminal;
            prove.OldVehicleTerminalType = dto.OldVehicleTerminalType;
            prove.NewVehicleTerminalType = dto.NewVehicleTerminalType;
            prove.GpsDeviceType = dto.GpsDeviceType;
            prove.ProduceFactory = dto.ProduceFactory;
            prove.GpsDeviceModel = dto.GpsDeviceModel;
            prove.HandleName = dto.HandleName;
            prove.HandleDriverTel = dto.HandleDriverTel;
            prove.HandleDate = dto.HandleDate;
            prove.WorkMan = dto.WorkMan;
            prove.WorkManDriverTel = dto.WorkManDriverTel;
            prove.WorkDate = dto.WorkDate;
            prove.Remarks = dto.Remarks;
            prove.ProveRemarks = dto.ProveRemarks;
            prove.AuditState = "待审核";
            prove.UpdateTime = DateTime.Now;
            prove.AuditRemarks = null;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0, Message = "编辑成功" };
        }

        public async Task<StatusDto> DeleteAsync(string id, string userName)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，删除失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能进行删除");

            if (prove.AuditState == "已审核")
                return Fail("该证明已审核，不能删除，请进行作废操作");

            prove.Updater = userName;
            prove.UpdateTime = DateTime.Now;
            prove.IsDeleted = true;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }

        public async Task<StatusDto> SavePrintFilesAsync(string id, string userName)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            prove.PrintedHandleState = "已打印";
            prove.Printed = userName;
            prove.PrintedTime = DateTime.Now;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }

        public async Task<StatusDto> InvalidatedAsync(string id, string invalidatedRemarks, string userName)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，作废失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能重复作废");

            prove.IsInvalidated = true;
            prove.InvalidatedRemarks = invalidatedRemarks;
            prove.InvalidatedTime = DateTime.Now;
            prove.InvalidatedName = userName;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }

        public async Task<StatusDto> AuditAsync(string id, string userName)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，审核失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能进行审核");

            prove.AuditState = "已审核";
            prove.AuditTime = DateTime.Now;
            prove.AuditName = userName;

            //生成证明编号
            var maxProve = _context.MaintainProve.OrderByDescending(x => x.ProveNumber).FirstOrDefault();
            long proveNumber = (maxProve != null && maxProve.ProveNumber != null) ? long.Parse(maxProve.ProveNumber) : 50435000000;
            prove.ProveNumber = (proveNumber + 1).ToString();

            //TODO: 生成证明文件
            var generateResult = GenerateMaintainProveFiles(prove);
            if (!generateResult.Success)
                return generateResult;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }

        public async Task<StatusDto> ReturnProveAsync(string id, string auditRemarks, string userName)
        {
            var prove = await _context.MaintainProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，退回失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能进行退回");

            prove.AuditState = "退回";
            prove.AuditTime = DateTime.Now;
            prove.AuditName = userName;
            prove.AuditRemarks = auditRemarks;

            _context.MaintainProve.Update(prove);
            return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
        }

        public async Task<PagedResult<MaintainDataDto>> GetMaintainCarNumAsync(MaintainProveFiters filters)
        {
            if (filters == null)
                return new PagedResult<MaintainDataDto>(1, 0);

            int page = Math.Max(filters.page, 1);
            int pageSize = Math.Max(filters.rows, 1);

            var queryMaintainData = _context.MaintainData
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.IsOver == "已完成");

            var queryHistoryMaintainData = _context.HistoryMaintainData
                        .AsNoTracking()
                        .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filters.CarNum))
            {
                queryMaintainData = queryMaintainData.Where(x => x.CarNum.Contains(filters.CarNum));
                queryHistoryMaintainData = queryHistoryMaintainData.Where(x => x.CarNum.Contains(filters.CarNum));
            }

            var maintainData = await queryMaintainData
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new MaintainDataDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CreateTime = x.CreateDateTime
                })
                .ToListAsync();

            var historyMaintainData = await queryHistoryMaintainData
               .OrderByDescending(x => x.CreateDateTime)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .Select(x => new MaintainDataDto
               {
                   Id = x.Id,
                   CarNum = x.CarNum,
                   CreateTime = x.CreateDateTime
               })
               .ToListAsync();

            var allData = maintainData.Concat(historyMaintainData);

            var distinctData = allData
                .GroupBy(x => x.CarNum)
                .Select(g => g.OrderByDescending(x => x.CreateTime).First())
                .OrderByDescending(x => x.CreateTime)
                .ToList();

            var pagedData = distinctData
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<MaintainDataDto>
            {
                rows = pagedData,
                records = distinctData.Count,
                page = page,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取维护车辆数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<MaintainProveDto> GetMaintainCarNumDateAsync(string id)
        {
            MaintainProveDto dto = new();
            dto.HandleDate = DateTime.Now;

            var maintainData = await _context.MaintainData.FirstOrDefaultAsync(x => x.Id == id);
            var historyMaintainData = await _context.HistoryMaintainData.FirstOrDefaultAsync(x => x.Id == id);

            if (maintainData == null && historyMaintainData == null) return dto;

            if(maintainData != null)
            {
                dto.RepairDate = maintainData.AbnormalTime?.Date;
                dto.MaintainDate = maintainData.MaintainDate?.Date;
                if (maintainData.DutyMan.IsNotBlank())
                {
                    dto.WorkMan = maintainData.DutyMan;
                }
                else if (maintainData.DutyMan.IsNotBlank())
                {
                    dto.WorkMan = maintainData.WorkMan;
                }
                else if (maintainData.WorkMan1.IsNotBlank())
                {
                    dto.WorkMan = maintainData.WorkMan1;
                }
                dto.WorkDate = maintainData.MaintainDate?.Date;
                string text = maintainData.MotorCadeTel;

                // 检查空值或空字符串
                if (string.IsNullOrEmpty(text))
                {
                    dto.HandleName = "";
                    dto.HandleDriverTel = "";
                }
                else
                {
                    // 正则匹配中文和数字部分
                    Regex regex = new Regex(@"([\u4e00-\u9fa5]+)(\d+)?");

                    Match match = regex.Match(text);

                    if (match.Success)
                    {
                        // 如果匹配到中文和数字
                        dto.HandleName = match.Groups[1].Value; // 中文部分
                        dto.HandleDriverTel = match.Groups[2].Value; // 数字部分
                    }
                    else
                    {
                        // 如果没有数字部分，说明是纯中文
                        if (Regex.IsMatch(text, @"^[\u4e00-\u9fa5]+$"))
                        {
                            dto.HandleName = text;
                            dto.HandleDriverTel = "";
                        }
                        // 如果是纯数字
                        else if (Regex.IsMatch(text, @"^\d+$"))
                        {
                            dto.HandleName = "";
                            dto.HandleDriverTel = text;
                        }
                        else
                        {
                            // 处理其他情况，如包含特殊字符等
                            dto.HandleName = text;
                            dto.HandleDriverTel = "";
                        }
                    }
                }
            }

            if (historyMaintainData != null)
            {
                dto.RepairDate = historyMaintainData.AbnormalTime?.Date;
                dto.MaintainDate = historyMaintainData.MaintainDate?.Date;
                if (historyMaintainData.DutyMan.IsNotBlank())
                {
                    dto.WorkMan = historyMaintainData.DutyMan;
                }
                else if (historyMaintainData.DutyMan.IsNotBlank())
                {
                    dto.WorkMan = historyMaintainData.WorkMan;
                }
                else if (historyMaintainData.WorkMan1.IsNotBlank())
                {
                    dto.WorkMan = historyMaintainData.WorkMan1;
                }
                dto.WorkDate = historyMaintainData.MaintainDate?.Date;
                string text = historyMaintainData.MotorCadeTel;

                // 检查空值或空字符串
                if (string.IsNullOrEmpty(text))
                {
                    dto.HandleName = "";
                    dto.HandleDriverTel = "";
                }
                else
                {
                    // 正则匹配中文和数字部分
                    Regex regex = new Regex(@"([\u4e00-\u9fa5]+)(\d+)?");

                    Match match = regex.Match(text);

                    if (match.Success)
                    {
                        // 如果匹配到中文和数字
                        dto.HandleName = match.Groups[1].Value; // 中文部分
                        dto.HandleDriverTel = match.Groups[2].Value; // 数字部分
                    }
                    else
                    {
                        // 如果没有数字部分，说明是纯中文
                        if (Regex.IsMatch(text, @"^[\u4e00-\u9fa5]+$"))
                        {
                            dto.HandleName = text;
                            dto.HandleDriverTel = "";
                        }
                        // 如果是纯数字
                        else if (Regex.IsMatch(text, @"^\d+$"))
                        {
                            dto.HandleName = "";
                            dto.HandleDriverTel = text;
                        }
                        else
                        {
                            // 处理其他情况，如包含特殊字符等
                            dto.HandleName = text;
                            dto.HandleDriverTel = "";
                        }
                    }
                }
            }

            return dto;
        }

        public async Task<(byte[] fileBytes, string fileName)> DownloadSelectedFilesAsync(string id, string fileFields)
        {
            try
            {
                var dto = await GetDataByIdAsync(id);
                if (dto == null)
                    throw new Exception("证明不存在");

                var selectedFields = fileFields.Split(',');
                var filesToDownload = new List<(string fileName, string filePath)>();

                foreach (var field in selectedFields)
                {
                    var fileUrl = GetFileUrlByField(dto, field);
                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        var fileName = GetFileNameByField(field, fileUrl);
                        filesToDownload.Add((fileName, fileUrl));
                    }
                }

                if (filesToDownload.Count == 0)
                    throw new Exception("没有文件可下载");

                if (filesToDownload.Count == 1)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filesToDownload[0].filePath.TrimStart('/'));
                    if (!System.IO.File.Exists(filePath))
                        throw new Exception($"文件不存在: {filePath}");

                    var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                    return (fileBytes, filesToDownload[0].fileName);
                }
                else
                {
                    var tempZipPath = Path.Combine(Path.GetTempPath(), $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip");
                    using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                    {
                        foreach (var attachment in filesToDownload)
                        {
                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.filePath.TrimStart('/', '\\'));

                            if (System.IO.File.Exists(filePath))
                            {
                                var entry = zipFile.CreateEntry(attachment.fileName);
                                using (var entryStream = entry.Open())
                                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                        }
                    }

                    var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                    var fileName = $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip";
                    System.IO.File.Delete(tempZipPath);
                    return (fileBytes, fileName);
                }
            }
            catch (Exception ex)
            {
                log.Error($"下载证明文件失败：{ex.Message}", ex);
                throw;
            }
        }

        private StatusDto GenerateMaintainProveFiles(MaintainProveEntity prove)
        {
            var status = new StatusDto();
            status.Success = true;
            string[] allyArray = new string[2] { "①联: 业户（车主）", "②联：运营商" };

            var template = prove.ElectronicSealUse == "使用" ? "MaintainProveTemplate.pdf" : "MaintainProveNoSealTemplate.pdf";
            var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + template;
            string guid = Guid.NewGuid().ToString("N");

            prove.CarOwnerAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "MaintainProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".pdf";
            prove.CarOwnerAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "MaintainProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".Jpeg";
            prove.CarrierAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "MaintainProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".pdf";
            prove.CarrierAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "MaintainProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".Jpeg";

            var carOwnerPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyProveUrlAddress;
            var carOwnerImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyImageUrlAddress;

            var carrierPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyProveUrlAddress;
            var carrierImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyImageUrlAddress;

            var colorsExportValueMap = new Dictionary<string, string>
                                                     {
                                                         { "黄色", "Yellow" },
                                                         { "蓝色", "Blue" },
                                                         { "黄绿", "YellowGreen" },
                                                         { "渐变绿", "GradientGreen" },
                                                         { "黑色", "Black" },
                                                         { "其他", "OtherColors" }
                                                     };

            //表单域集合，左边为表单域名称，右边为填充的内容
            var fieldsToUpdate = new List<(string fieldName, string propertyValue)>{
                                    ("ProveNumber",prove.ProveNumber),
                                    ("CarOwner", prove.CarOwner),
                                    ("CarNum", prove.CarNum),
                                    ("Colors", !string.IsNullOrEmpty(prove.LicensePlateColor) && colorsExportValueMap.ContainsKey(prove.LicensePlateColor)
                                    ? colorsExportValueMap[prove.LicensePlateColor]
                                    : ""),
                                    ("CreateDateYear",  prove.RepairDate?.Year.ToString()),
                                    ("CreateDateMonth", prove.RepairDate?.Month.ToString()),
                                    ("CreateDateDay", prove.RepairDate?.Day.ToString()),
                                    ("MaintainDateYear",  prove.MaintainDate?.Year.ToString()),
                                    ("MaintainDateMonth", prove.MaintainDate?.Month.ToString()),
                                    ("MaintainDateDay", prove.MaintainDate?.Day.ToString()),
                                    ("OldSImCardNumber", prove.OldSImCardNumber),
                                    ("NewSImCardNumber", prove.NewSImCardNumber),
                                    ("OldVehicleTerminalType", prove.OldVehicleTerminalType),
                                    ("NewVehicleTerminalType", prove.NewVehicleTerminalType),
                                    ("GpsDeviceType", prove.GpsDeviceType),
                                    ("ProduceFactory", prove.ProduceFactory),
                                    ("GpsDeviceModel", prove.GpsDeviceModel),
                                    ("PlatformName", "佳创天狮GPS智能管理平台"),
                                    ("CarrierName", "海南佳创天狮科技有限公司"),
                                    ("ProveRemarks", prove.ProveRemarks),
                                    ("HandleName", prove.HandleName),
                                    ("HandleDriverTel", prove.HandleDriverTel),
                                    ("HandleDateYear",  prove.HandleDate?.Year.ToString()),
                                    ("HandleDateMonth", prove.HandleDate?.Month.ToString()),
                                    ("HandleDateDay", prove.HandleDate?.Day.ToString()),
                                    ("WorkMan", prove.WorkMan),
                                    ("WorkManDriverTel", prove.WorkManDriverTel),
                                    ("WorkDateYear",  prove.WorkDate?.Year.ToString()),
                                    ("WorkDateMonth", prove.WorkDate?.Month.ToString()),
                                    ("WorkDateDay", prove.WorkDate?.Day.ToString()),
                                };

            if (prove.IsMaintainVehicleTerminal)
            {
                var linkName = ("BusinessTypeMaintainVehicleTerminal", "Yes");
                fieldsToUpdate.Add(linkName);
            }
            if (prove.IsReplaceSim)
            {
                var linkName = ("BusinessTypeReplaceSIM", "Yes");
                fieldsToUpdate.Add(linkName);
            }
            if (prove.IsReplaceVehicleTerminal)
            {
                var linkName = ("BusinessTypeReplaceVehicleTerminal", "Yes");
                fieldsToUpdate.Add(linkName);
            }

            foreach (var ally in allyArray)
            {
                // 检查文件是否存在
                if (File.Exists(filePath))
                {
                    try
                    {
                        var psiFileName = "";
                        var imageFilePath = "";
                        switch (ally)
                        {
                            case "①联: 业户（车主）":
                                psiFileName = carOwnerPsiFileName;
                                imageFilePath = carOwnerImageFilePath;
                                break;
                            case "②联：运营商":
                                psiFileName = carrierPsiFileName;
                                imageFilePath = carrierImageFilePath;
                                break;
                        }
                        // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                        using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(psiFileName));
                        // 获取 PDF 表单对象
                        var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

                        var linkName = ("LinkName", ally);

                        fieldsToUpdate.Add(linkName);

                        String fontPath = "C:" + Path.DirectorySeparatorChar + "Windows" + Path.DirectorySeparatorChar + "Fonts" + Path.DirectorySeparatorChar + "simhei.ttf";
                        //String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();

                        //使用系统字体
                        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                        iText.Kernel.Font.PdfFont systemfont = PdfFontFactory.CreateFont(fontPath, "Identity-H", EmbeddingStrategy.PREFER_NOT_EMBEDDED);

                        foreach (var (fieldName, propertyValue) in fieldsToUpdate)
                        {
                            if (propertyValue.IsNotBlank())
                            {
                                // 填充表单域，字体
                                form.GetField(fieldName).SetValue(propertyValue).SetFont(systemfont);
                            }
                        }

                        // 关闭 PDF 文档
                        pdfDocument.Close();

                        PdfToImage(psiFileName, imageFilePath);
                    }
                    catch (IOException ex)
                    {
                        // 记录详细的异常信息
                        log.Error("维修证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                        log.Error("维修证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                        return Fail("生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员");
                    }
                    catch (Exception ex)
                    {
                        log.Error("维修证明生成电子档其他异常详情信息：" + ex.ToString());
                        log.Error("维修证明生成电子档其他异常信息：" + ex.Message);
                        return Fail("生成电子档其他错误（" + ex.Message + "）,请联系管理员");
                    }
                }
                else
                {
                    return Fail("不存在打印模板,请联系管理员");
                }
            }

            return status;
        }

        /// <summary>
        /// pdf转图片
        /// </summary>
        /// <param name="pdfPath">pdf路径</param>
        /// <param name="imagePath">输出图片路径</param>
        public static void PdfToImage(string pdfPath, string imagePath)
        {
            //去除水印许可证
            new Aspose.Pdf.License().SetLicense(new MemoryStream(Convert.FromBase64String("PExpY2Vuc2U+CiAgPERhdGE+CiAgICA8TGljZW5zZWRUbz5TdXpob3UgQXVuYm94IFNvZnR3YXJlIENvLiwgTHRkLjwvTGljZW5zZWRUbz4KICAgIDxFbWFpbFRvPnNhbGVzQGF1bnRlYy5jb208L0VtYWlsVG8+CiAgICA8TGljZW5zZVR5cGU+RGV2ZWxvcGVyIE9FTTwvTGljZW5zZVR5cGU+CiAgICA8TGljZW5zZU5vdGU+TGltaXRlZCB0byAxIGRldmVsb3BlciwgdW5saW1pdGVkIHBoeXNpY2FsIGxvY2F0aW9uczwvTGljZW5zZU5vdGU+CiAgICA8T3JkZXJJRD4yMDA2MDIwMTI2MzM8L09yZGVySUQ+CiAgICA8VXNlcklEPjEzNDk3NjAwNjwvVXNlcklEPgogICAgPE9FTT5UaGlzIGlzIGEgcmVkaXN0cmlidXRhYmxlIGxpY2Vuc2U8L09FTT4KICAgIDxQcm9kdWN0cz4KICAgICAgPFByb2R1Y3Q+QXNwb3NlLlRvdGFsIGZvciAuTkVUPC9Qcm9kdWN0PgogICAgPC9Qcm9kdWN0cz4KICAgIDxFZGl0aW9uVHlwZT5FbnRlcnByaXNlPC9FZGl0aW9uVHlwZT4KICAgIDxTZXJpYWxOdW1iZXI+OTM2ZTVmZDEtODY2Mi00YWJmLTk1YmQtYzhkYzBmNTNhZmE2PC9TZXJpYWxOdW1iZXI+CiAgICA8U3Vic2NyaXB0aW9uRXhwaXJ5PjIwMjEwODI3PC9TdWJzY3JpcHRpb25FeHBpcnk+CiAgICA8TGljZW5zZVZlcnNpb24+My4wPC9MaWNlbnNlVmVyc2lvbj4KICAgIDxMaWNlbnNlSW5zdHJ1Y3Rpb25zPmh0dHBzOi8vcHVyY2hhc2UuYXNwb3NlLmNvbS9wb2xpY2llcy91c2UtbGljZW5zZTwvTGljZW5zZUluc3RydWN0aW9ucz4KICA8L0RhdGE+CiAgPFNpZ25hdHVyZT5wSkpjQndRdnYxV1NxZ1kyOHFJYUFKSysvTFFVWWRrQ2x5THE2RUNLU0xDQ3dMNkEwMkJFTnh5L3JzQ1V3UExXbjV2bTl0TDRQRXE1aFAzY2s0WnhEejFiK1JIWTBuQkh1SEhBY01TL1BSeEJES0NGbWg1QVFZRTlrT0FxSzM5NVBSWmJRSGowOUNGTElVUzBMdnRmVkp5cUhjblJvU3dPQnVqT1oyeDc4WFE9PC9TaWduYXR1cmU+CjwvTGljZW5zZT4=")));

            // 打开 PDF 文档
            Aspose.Pdf.Document pdfDocument = new(pdfPath);

            // 设置页码
            int pageNumber = 1;

            // 为输出图像创建 FileStream
            using FileStream imageStream = new(string.Format(imagePath, pageNumber), FileMode.Create);

            // 创建分辨率对象
            Resolution resolution = new(300);

            // 创建具有指定属性的 Jpeg 设备
            // 宽度、高度、分辨率
            JpegDevice JpgDevice = new(990, 1400, resolution);

            // 转换特定页面并将图像保存到流
            JpgDevice.Process(pdfDocument.Pages[pageNumber], imageStream);

            // 关闭流
            imageStream.Close();
        }

        private string GetFileUrlByField(MaintainProveDto dto, string field)
        {
            return field switch
            {
                "CarOwnerAllyProveUrlAddress" => dto.CarOwnerAllyProveUrlAddress,
                "CarrierAllyProveUrlAddress" => dto.CarrierAllyProveUrlAddress,
                "CarOwnerAllyImageUrlAddress" => dto.CarOwnerAllyImageUrlAddress,
                "CarrierAllyImageUrlAddress" => dto.CarrierAllyImageUrlAddress,
                _ => string.Empty
            };
        }

        private string GetFileNameByField(string field, string fileUrl)
        {
            var fileExtension = Path.GetExtension(fileUrl);
            var fieldName = field switch
            {
                "CarOwnerAllyProveUrlAddress" => "车主联PDF证明",
                "CarrierAllyProveUrlAddress" => "运营商联PDF证明",
                "CarOwnerAllyImageUrlAddress" => "车主联图片",
                "CarrierAllyImageUrlAddress" => "运营商联图片",
                _ => "文件"
            };
            return $"{fieldName}{fileExtension}";
        }
    }
}

