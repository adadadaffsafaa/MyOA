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
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;

namespace JC.Core.Services.AppServices.Prove
{
    /// <summary>
    /// 退网证明逻辑层
    /// </summary>
    public class ExitWebProveService : IExitWebProveService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        StatusDto Fail(string msg) => new() { Success = false, Message = msg };


        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public ExitWebProveService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 退网证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebProveDto>> SearchAsync(ExitWebProveFiters filters)
        {
            var queryExitWebProve = _context.ExitWebProve.Where(x => !x.IsDeleted);

            if (filters.CarOwner.IsNotBlank())
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.CarOwner.Contains(filters.CarOwner));
            }
            if (filters.StartCreateDateTime != null)
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();
                queryExitWebProve = queryExitWebProve.Where(x => x.Creator == userName);
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.CarNumArray != null && filters.CarNumArray.Length > 0)
            {
                queryExitWebProve = queryExitWebProve.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }
            if (filters.ProveNumber.IsNotBlank())
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
            }
            if (filters.AuditState.IsNotBlank() && filters.AuditState != "全部")
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.AuditState == filters.AuditState);
            }
            if (filters.PrintedHandleState.IsNotBlank() && filters.PrintedHandleState != "全部")
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.PrintedHandleState == filters.PrintedHandleState);
            }
            if (filters.Remarks.IsNotBlank())
            {
                queryExitWebProve = queryExitWebProve.Where(x => x.Remarks.Contains(filters.Remarks));
            }
            if (filters.IsInvalidatedStr.IsNotBlank() && filters.IsInvalidatedStr != "全部")
            {
                var isInvalidated = filters.IsInvalidatedStr == "是";
                queryExitWebProve = queryExitWebProve.Where(x => x.IsInvalidated == isInvalidated);
            }

            var querySelect = queryExitWebProve.Select(x => new ExitWebProveDto
            {
                Id = x.Id,
                CarOwner = x.CarOwner,
                Creator = x.Creator,
                CreateDateTime = x.CreateDateTime,
                CarNum = x.CarNum,
                ElectronicSealUse = x.ElectronicSealUse,
                ProveNumber = x.ProveNumber,
                LicensePlateColor = x.LicensePlateColor,
                NetworkAccessDate = x.NetworkAccessDate,
                LastOnlineDate = x.LastOnlineDate,
                FillingName = x.FillingName,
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
                CarrierAllyImageUrlAddress = x.CarrierAllyImageUrlAddress,
                CarrierManageAllyProveUrlAddress = x.CarrierManageAllyProveUrlAddress,
                CarrierManageAllyImageUrlAddress = x.CarrierManageAllyImageUrlAddress
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await querySelect.OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<ExitWebProveDto>
            {
                rows = queryList,
                records = await querySelect.CountAsync(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        public async Task<ExitWebProveDto> GetDataByIdAsync(string id)
        {
            var exitWebProve = await _context.ExitWebProve.FirstOrDefaultAsync(x => x.Id == id);
            var dto = _mapper.Map<ExitWebProveEntity, ExitWebProveDto>(exitWebProve);
            dto.IsInvalidatedStr = dto.IsInvalidated ? "是" : "否";
            return dto;
        }

        public async Task<StatusDto> AddDateAsync(ExitWebProveDto dto)
        {
            StatusDto statusDto = new();

            var entity = _mapper.Map<ExitWebProveDto, ExitWebProveEntity>(dto);
            entity.Init();
            entity.IsInvalidated = false;
            entity.PrintedHandleState = "未打印";
            entity.AuditState = "待审核";

            _context.ExitWebProve.Add(entity);
            statusDto.Success = await _context.SaveChangesAsync() > 0;

            return statusDto;
        }


        public async Task<StatusDto> EditDateAsync(ExitWebProveDto dto)
        {
            StatusDto statusDto = new();

            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
            if (prove == null)
            {
                statusDto.Success = false;
                statusDto.Message = "未找到该证明，编辑失败。";
                return statusDto;
            }

            if (prove.IsInvalidated)
            {
                statusDto.Success = false;
                statusDto.Message = "该证明已作废，编辑失败";
                return statusDto;
            }

            if (prove.AuditState == "已审核")
            {
                statusDto.Success = false;
                statusDto.Message = "该证明已审核，编辑失败";
                return statusDto;
            }

            prove.ElectronicSealUse = dto.ElectronicSealUse;
            prove.CarOwner = dto.CarOwner;
            prove.CarNum = dto.CarNum;
            prove.NetworkAccessDate = dto.NetworkAccessDate;
            prove.LastOnlineDate = dto.LastOnlineDate;
            prove.FillingName = dto.FillingName;
            prove.LicensePlateColor = dto.LicensePlateColor;
            prove.Remarks = dto.Remarks;
            prove.ProveRemarks = dto.ProveRemarks;
            prove.AuditState = "待审核";
            prove.UpdateTime = DateTime.Now;
            prove.AuditRemarks = null;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            statusDto.Message = statusDto.Success ? "编辑成功" : "编辑失败";
            return statusDto;
        }

        public async Task<StatusDto> DeleteAsync(string id, string userName)
        {
            StatusDto statusDto = new();

            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(prove == null)
            {
                statusDto.Success = false;
                statusDto.Message = "未找到该证明，删除失败。";
                return statusDto;
            }

            if (prove.IsInvalidated)
            {
                statusDto.Success = false;
                statusDto.Message = "该证明已作废，不能进行删除";
                return statusDto;
            }

            if (prove.AuditState == "已审核")
            {
                statusDto.Success = false;
                statusDto.Message = "该证明已审核，不能删除，请进行作废操作";
                return statusDto;
            }

            prove.Updater = userName;
            prove.UpdateTime = DateTime.Now;
            prove.IsDeleted = true;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            return statusDto;
        }

        public async Task<StatusDto> SavePrintFilesAsync(string id, string userName)
        {
            StatusDto statusDto = new();

            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            prove.PrintedHandleState = "已打印";
            prove.Printed = userName;
            prove.PrintedTime = DateTime.Now;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            return statusDto;
        }

        public async Task<StatusDto> InvalidatedAsync(string id, string invalidatedRemarks, string userName)
        {
            StatusDto statusDto = new();

            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
            {
                statusDto.Success = false;
                statusDto.Message = "未找到该证明，作废失败。";
                return statusDto;
            }

            if (prove.IsInvalidated)
            {
                statusDto.Success = false;
                statusDto.Message = "该证明已作废，不能重复作废";
                return statusDto;
            }

            prove.IsInvalidated = true;
            prove.InvalidatedRemarks = invalidatedRemarks;
            prove.InvalidatedTime = DateTime.Now;
            prove.InvalidatedName = userName;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            return statusDto;
        }

        public async Task<StatusDto> AuditAsync(string id, string userName)
        {
            StatusDto statusDto = new();
            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，审核失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能进行审核");

            prove.AuditState = "已审核";
            prove.AuditTime = DateTime.Now;
            prove.AuditName = userName;

            //最大的证明编号
            var exitWebProve = _context.ExitWebProve.OrderByDescending(x => x.ProveNumber).FirstOrDefault();
            long proveNumber = (exitWebProve != null && exitWebProve.ProveNumber != null) ? long.Parse(exitWebProve.ProveNumber) : 50435000000;
            prove.ProveNumber = (proveNumber + 1).ToString();

            var generateResult = GenerateExitWebProveFiles(prove);
            if (!generateResult.Success)
                return generateResult;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            return statusDto;
        }

        public async Task<StatusDto> ReturnProveAsync(string id, string auditRemarks, string userName)
        {
            StatusDto statusDto = new();
            var prove = await _context.ExitWebProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if (prove == null)
                return Fail("未找到该证明，退回失败。");

            if (prove.IsInvalidated)
                return Fail("该证明已作废，不能进行退回");

            prove.AuditState = "退回";
            prove.AuditTime = DateTime.Now;
            prove.AuditName = userName;
            prove.AuditRemarks = auditRemarks;

            _context.ExitWebProve.Update(prove);
            statusDto.Success = await _context.SaveChangesAsync() > 0;
            return statusDto;
        }

        private StatusDto GenerateExitWebProveFiles(ExitWebProveEntity prove)
        {
            var status = new StatusDto();
            status.Success = true;
            string[] allyArray = new string[3] { "①联: 业户（车主）", "②联：运营商", "③联：运管机构" };

            var template = prove.ElectronicSealUse == "使用" ? "ExitWebProveTemplate.pdf" : "ExitWebProveNoSealTemplate.pdf";
            var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + template;
            string guid = Guid.NewGuid().ToString("N");

            prove.CarOwnerAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".pdf";
            prove.CarOwnerAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".Jpeg";
            prove.CarrierAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".pdf";
            prove.CarrierAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".Jpeg";
            prove.CarrierManageAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarrierManage" + ".pdf";
            prove.CarrierManageAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ExitWebProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarrierManage" + ".Jpeg";

            var carOwnerPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyProveUrlAddress;
            var carOwnerImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyImageUrlAddress;

            var carrierPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyProveUrlAddress;
            var carrierImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyImageUrlAddress;

            var carrierManagePsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierManageAllyProveUrlAddress;
            var carrierManageImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierManageAllyImageUrlAddress;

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
                                    ("InstallDateYear",  prove.NetworkAccessDate?.Year.ToString()),
                                    ("InstallDateMonth", prove.NetworkAccessDate?.Month.ToString()),
                                    ("InstallDateDay", prove.NetworkAccessDate?.Day.ToString()),
                                    ("LastUplineDateYear",  prove.LastOnlineDate?.Year.ToString()),
                                    ("LastUplineDateMonth", prove.LastOnlineDate?.Month.ToString()),
                                    ("LastUplineDateDay", prove.LastOnlineDate?.Day.ToString()),
                                    ("ProveRemarks", prove.ProveRemarks),
                                    ("FillingName", prove.FillingName),
                                    ("FillingDateYear",  prove.CreateDateTime.Year.ToString()),
                                    ("FillingDateMonth", prove.CreateDateTime.Month.ToString()),
                                    ("FillingDateDay", prove.CreateDateTime.Day.ToString()),
                                    ("PlatformName", "佳创天狮GPS智能管理平台"),
                                    ("CarrierName", "海南佳创天狮科技有限公司"),
                                    ("ContactNumber", "0898-66669549"),
                                };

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
                            case "③联：运管机构":
                                psiFileName = carrierManagePsiFileName;
                                imageFilePath = carrierManageImageFilePath;
                                break;
                        }
                        // 创建一个 PdfDocument 对象表示 PDF 文档,PdfReader为打开现有的 PDF 文件，PdfWriter为创建一个新的 PDF 写入器
                        using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(psiFileName));
                        // 获取 PDF 表单对象
                        var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

                        var linkName = ("LinkName", ally);

                        fieldsToUpdate.Add(linkName);

                        //String fontPath = "C:" + Path.DirectorySeparatorChar + "Windows" + Path.DirectorySeparatorChar + "Fonts" + Path.DirectorySeparatorChar + "simhei.ttf";
                        String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();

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
                        log.Error("退网证明生成电子档输入/输出 (I/O) 操作异常详情信息：" + ex.ToString());
                        log.Error("退网证明生成电子档输入/输出 (I/O) 操作异常信息：" + ex.Message);
                        return Fail("生成电子档输入/输出 (I/O) 操作错误（" + ex.Message + "）,请联系管理员");
                    }
                    catch (Exception ex)
                    {
                        log.Error("退网证明生成电子档其他异常详情信息：" + ex.ToString());
                        log.Error("退网证明生成电子档其他异常信息：" + ex.Message);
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

        public async Task<PagedResult<ExitWebTaskDto>> GetExitWebCarNumAsync(ExitWebProveFiters filters)
        {
            if (filters == null)
                return new PagedResult<ExitWebTaskDto>(1, 0);

            int page = Math.Max(filters.page, 1);
            int pageSize = Math.Max(filters.rows, 1);

            var query = _context.ExitWebTask
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.HandleState == "已处理" && x.TaskType == "退网");

            if (!string.IsNullOrWhiteSpace(filters.CarNum))
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));

            var pagedData = await query
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ExitWebTaskDto
                {
                    Id = x.Id,
                    BasicInformationId = x.BasicInformationId,
                    CarNum = x.CarNum,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync();

            var distinctData = pagedData
                .GroupBy(x => x.CarNum)
                .Select(g => g.OrderByDescending(x => x.CreateDateTime).First())
                .OrderByDescending(x => x.CreateDateTime)
                .ToList();

            return new PagedResult<ExitWebTaskDto>
            {
                rows = distinctData,
                records = distinctData.Count,
                page = page,
                pagesize = pageSize
            };
        }

        public async Task<ExitWebProveDto> GetExitWebCarNumDateAsync(string id)
        {
            ExitWebProveDto dto = new();
            var exitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => x.Id == id);
            if (exitWebTask == null) return dto;

            dto.LastOnlineDate = exitWebTask.HandleTime;

            var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == exitWebTask.BasicInformationId);
            if(basicInformation != null)
            {
                dto.NetworkAccessDate = basicInformation.InstallDate;
                dto.CarOwner = basicInformation.CostomerUnit;
            }

            return dto;
        }

        /// <summary>
        /// 下载选中的文件
        /// </summary>
        /// <param name="id">证明ID</param>
        /// <param name="fileFields">选中的文件字段，逗号分隔</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> DownloadSelectedFilesAsync(string id, string fileFields)
        {
            try
            {
                // 获取证明信息
                var dto = await GetDataByIdAsync(id);
                if (dto == null)
                {
                    throw new Exception("证明不存在");
                }

                var selectedFields = fileFields.Split(',');
                var filesToDownload = new List<(string fileName, string filePath)>();

                // 根据选中的字段收集文件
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
                {
                    throw new Exception("没有文件可下载");
                }

                if (filesToDownload.Count == 1)
                {
                    // 单个文件直接返回
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filesToDownload[0].filePath.TrimStart('/'));
                    log.Info($"单文件下载路径: {filePath}");
                    
                    if (!System.IO.File.Exists(filePath))
                    {
                        throw new Exception($"文件不存在: {filePath}");
                    }
                    
                    var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                    return (fileBytes, filesToDownload[0].fileName);
                }
                else
                {
                    // 创建临时压缩包
                    var tempZipPath = Path.Combine(Path.GetTempPath(), $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip");
                    var filesAdded = 0;

                    using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                    {
                        foreach (var attachment in filesToDownload)
                        {
                            var filePath = Path.Combine(
                                               Directory.GetCurrentDirectory(),
                                               "wwwroot",
                                               attachment.filePath.TrimStart('/', '\\')
                                           );

                            if (System.IO.File.Exists(filePath))
                            {
                                var entry = zipFile.CreateEntry(attachment.fileName);
                                using (var entryStream = entry.Open())
                                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                                filesAdded++;
                            }
                        }
                    }

                    // 读取文件字节
                    var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                    var fileName = $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip";

                    // 清理临时文件
                    System.IO.File.Delete(tempZipPath);

                    if (filesAdded == 0)
                    {
                        throw new Exception("没有文件被添加到压缩包中");
                    }
                    
                    return (fileBytes, fileName);
                }
            }
            catch (Exception ex)
            {
                log.Error($"下载证明文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据字段名获取文件URL
        /// </summary>
        private string GetFileUrlByField(ExitWebProveDto dto, string field)
        {
            var url = field switch
            {
                "CarOwnerAllyProveUrlAddress" => dto.CarOwnerAllyProveUrlAddress,
                "CarrierAllyProveUrlAddress" => dto.CarrierAllyProveUrlAddress,
                "CarrierManageAllyProveUrlAddress" => dto.CarrierManageAllyProveUrlAddress,
                "CarOwnerAllyImageUrlAddress" => dto.CarOwnerAllyImageUrlAddress,
                "CarrierAllyImageUrlAddress" => dto.CarrierAllyImageUrlAddress,
                "CarrierManageAllyImageUrlAddress" => dto.CarrierManageAllyImageUrlAddress,
                _ => string.Empty
            };
            
            log.Info($"字段 {field} 对应的URL: {url}");
            return url;
        }

        /// <summary>
        /// 根据字段名和URL生成文件名
        /// </summary>
        private string GetFileNameByField(string field, string fileUrl)
        {
            var fileExtension = Path.GetExtension(fileUrl);
            var fieldName = field switch
            {
                "CarOwnerAllyProveUrlAddress" => "车主联PDF证明",
                "CarrierAllyProveUrlAddress" => "运营商联PDF证明",
                "CarrierManageAllyProveUrlAddress" => "运管机构联PDF证明",
                "CarOwnerAllyImageUrlAddress" => "车主联图片",
                "CarrierAllyImageUrlAddress" => "运营商联图片",
                "CarrierManageAllyImageUrlAddress" => "运管机构联图片",
                _ => "文件"
            };
            
            var fileName = $"{fieldName}{fileExtension}";
            log.Info($"生成文件名: {fileName}");
            return fileName;
        }
    }
}
