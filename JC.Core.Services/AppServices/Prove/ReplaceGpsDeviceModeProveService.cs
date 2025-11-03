using Aspose.Pdf.Devices;
using AutoMapper;
using iText.Forms;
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
using System.Threading.Tasks;
using static iText.Kernel.Font.PdfFontFactory;

namespace JC.Core.Services.AppServices.Prove
{
	/// <summary>
	/// 更换卫星定位装置模式证明逻辑层
	/// </summary>
	public class ReplaceGpsDeviceModeProveService : IReplaceGpsDeviceModeProveService
	{
		private readonly MySQLContext _context;
		private readonly IMapper _mapper;
		private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
		StatusDto Fail(string msg) => new() { Success = false, Message = msg };

		public ReplaceGpsDeviceModeProveService(MySQLContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<PagedResult<ReplaceGpsDeviceModeProveDto>> SearchAsync(ReplaceGpsDeviceModeProveFiters filters)
		{
			var query = _context.ReplaceGpsDeviceModeProve.Where(x => !x.IsDeleted);

			if (filters.CarOwner.IsNotBlank())
				query = query.Where(x => x.CarOwner.Contains(filters.CarOwner));
			if (filters.StartCreateDateTime != null)
				query = query.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
			if (filters.EndCreateDateTime != null)
				query = query.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
			if (filters.CreatorId.IsNotBlank())
			{
				var userName = await _context.Users.Where(x => x.Id == filters.CreatorId).Select(x => x.RealName).FirstOrDefaultAsync();
				query = query.Where(x => x.Creator == userName);
			}
			if (filters.CarNum.IsNotBlank())
				query = query.Where(x => x.CarNum.Contains(filters.CarNum));
			if (filters.ProveNumber.IsNotBlank())
				query = query.Where(x => x.ProveNumber.Contains(filters.ProveNumber));
			if (filters.AuditState.IsNotBlank() && filters.AuditState != "全部")
				query = query.Where(x => x.AuditState == filters.AuditState);
			if (filters.PrintedHandleState.IsNotBlank() && filters.PrintedHandleState != "全部")
				query = query.Where(x => x.PrintedHandleState == filters.PrintedHandleState);
			if (filters.Remarks.IsNotBlank())
				query = query.Where(x => x.Remarks.Contains(filters.Remarks));
			if (filters.IsInvalidatedStr.IsNotBlank() && filters.IsInvalidatedStr != "全部")
			{
				var isInvalidated = filters.IsInvalidatedStr == "是";
				query = query.Where(x => x.IsInvalidated == isInvalidated);
			}

			var querySelect = query.Select(x => new ReplaceGpsDeviceModeProveDto
			{
				Id = x.Id,
				CarOwner = x.CarOwner,
				Creator = x.Creator,
				CreateDateTime = x.CreateDateTime,
				ContactName = x.ContactName,
				ContactTel = x.ContactTel,
				CarNum = x.CarNum,
				ElectronicSealUse = x.ElectronicSealUse,
				ProveNumber = x.ProveNumber,
				LicensePlateColor = x.LicensePlateColor,
				ReplaceDate = x.ReplaceDate,
				OldVehicleTerminalType = x.OldVehicleTerminalType,
				NewVehicleTerminalType = x.NewVehicleTerminalType,
				GpsDeviceType = x.GpsDeviceType,
				ProduceFactory = x.ProduceFactory,
				GpsDeviceModel = x.GpsDeviceModel,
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
				RegulatoryAuthorityAllyProveUrlAddress = x.RegulatoryAuthorityAllyProveUrlAddress,
				RegulatoryAuthorityAllyImageUrlAddress = x.RegulatoryAuthorityAllyImageUrlAddress
			});

			var skip = Math.Max((filters.page - 1) * filters.rows, 0);
			var queryList = await querySelect.OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

			return new PagedResult<ReplaceGpsDeviceModeProveDto>
			{
				rows = queryList,
				records = await querySelect.CountAsync(),
				page = filters.page,
				pagesize = filters.rows,
			};
		}

		public async Task<ReplaceGpsDeviceModeProveDto> GetDataByIdAsync(string id)
		{
			var entity = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => x.Id == id);
			var dto = _mapper.Map<ReplaceGpsDeviceModeProveEntity, ReplaceGpsDeviceModeProveDto>(entity);
			if (dto != null)
				dto.IsInvalidatedStr = (dto.IsInvalidated) ? "是" : "否";
			return dto;
		}

		public async Task<StatusDto> AddDateAsync(ReplaceGpsDeviceModeProveDto dto)
		{
			var entity = _mapper.Map<ReplaceGpsDeviceModeProveDto, ReplaceGpsDeviceModeProveEntity>(dto);
			entity.Init();
			entity.IsInvalidated = false;
			entity.PrintedHandleState = "未打印";
			entity.AuditState = "待审核";

			_context.ReplaceGpsDeviceModeProve.Add(entity);
			var result = new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
			return result;
		}

		public async Task<StatusDto> EditDateAsync(ReplaceGpsDeviceModeProveDto dto)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);
			if (prove == null)
				return Fail("未找到该证明，编辑失败。");

			if (prove.IsInvalidated == true)
				return Fail("该证明已作废，编辑失败");

			if (prove.AuditState == "已审核")
				return Fail("该证明已审核，编辑失败");

			prove.ElectronicSealUse = dto.ElectronicSealUse;
			prove.CarOwner = dto.CarOwner;
			prove.ContactName = dto.ContactName;
			prove.ContactTel = dto.ContactTel;
			prove.CarNum = dto.CarNum;
			prove.LicensePlateColor = dto.LicensePlateColor;
			prove.ReplaceDate = dto.ReplaceDate;
			prove.OldVehicleTerminalType = dto.OldVehicleTerminalType;
			prove.NewVehicleTerminalType = dto.NewVehicleTerminalType;
			prove.GpsDeviceType = dto.GpsDeviceType;
			prove.ProduceFactory = dto.ProduceFactory;
			prove.GpsDeviceModel = dto.GpsDeviceModel;
			prove.FillingName = dto.FillingName;
			prove.Remarks = dto.Remarks;
			prove.ProveRemarks = dto.ProveRemarks;
			prove.AuditState = "待审核";
			prove.UpdateTime = DateTime.Now;
			prove.AuditRemarks = null;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0, Message = "编辑成功" };
		}

		public async Task<StatusDto> DeleteAsync(string id, string userName)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
			if (prove == null)
				return Fail("未找到该证明，删除失败。");

			if (prove.IsInvalidated == true)
				return Fail("该证明已作废，不能进行删除");

			if (prove.AuditState == "已审核")
				return Fail("该证明已审核，不能删除，请进行作废操作");

			prove.Updater = userName;
			prove.UpdateTime = DateTime.Now;
			prove.IsDeleted = true;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
		}

		public async Task<StatusDto> SavePrintFilesAsync(string id, string userName)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

			prove.PrintedHandleState = "已打印";
			prove.Printed = userName;
			prove.PrintedTime = DateTime.Now;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
		}

		public async Task<StatusDto> InvalidatedAsync(string id, string invalidatedRemarks, string userName)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
			if (prove == null)
				return Fail("未找到该证明，作废失败。");

			if (prove.IsInvalidated == true)
				return Fail("该证明已作废，不能重复作废");

			prove.IsInvalidated = true;
			prove.InvalidatedRemarks = invalidatedRemarks;
			prove.InvalidatedTime = DateTime.Now;
			prove.InvalidatedName = userName;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
		}

		public async Task<StatusDto> AuditAsync(string id, string userName)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
			if (prove == null)
				return Fail("未找到该证明，审核失败。");

			if (prove.IsInvalidated == true)
				return Fail("该证明已作废，不能进行审核");

			prove.AuditState = "已审核";
			prove.AuditTime = DateTime.Now;
			prove.AuditName = userName;

			//生成证明编号（单独序列）
			var maxProve = _context.ReplaceGpsDeviceModeProve.OrderByDescending(x => x.ProveNumber).FirstOrDefault();
			long proveNumber = (maxProve != null && maxProve.ProveNumber != null) ? long.Parse(maxProve.ProveNumber) : 60435000000; // 新段起始
			prove.ProveNumber = (proveNumber + 1).ToString();

			var generateResult = GenerateProveFiles(prove);
			if (!generateResult.Success)
				return generateResult;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
		}

		public async Task<StatusDto> ReturnProveAsync(string id, string auditRemarks, string userName)
		{
			var prove = await _context.ReplaceGpsDeviceModeProve.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
			if (prove == null)
				return Fail("未找到该证明，退回失败。");

			if (prove.IsInvalidated == true)
				return Fail("该证明已作废，不能进行退回");

			prove.AuditState = "退回";
			prove.AuditTime = DateTime.Now;
			prove.AuditName = userName;
			prove.AuditRemarks = auditRemarks;

			_context.ReplaceGpsDeviceModeProve.Update(prove);
			return new StatusDto { Success = await _context.SaveChangesAsync() > 0 };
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

		private StatusDto GenerateProveFiles(ReplaceGpsDeviceModeProveEntity prove)
		{
			var status = new StatusDto();
			status.Success = true;
			string[] allyArray = new string[3] { "①联: 业户（车主）", "②联：运营商", "③联：主管部门" };

			var template = prove.ElectronicSealUse == "使用" ? "ReplaceGpsDeviceModeProveTemplate.pdf" : "ReplaceGpsDeviceModeProveNoSealTemplate.pdf";
			var filePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + template;
			string guid = Guid.NewGuid().ToString("N");

			prove.CarOwnerAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".pdf";
			prove.CarOwnerAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "CarOwner" + ".Jpeg";
			prove.CarrierAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".pdf";
			prove.CarrierAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Carrier" + ".Jpeg";
			prove.RegulatoryAuthorityAllyProveUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Regulatory" + ".pdf";
			prove.RegulatoryAuthorityAllyImageUrlAddress = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + "ReplaceGpsDeviceModeProve" + Path.DirectorySeparatorChar + "GPS-" + prove.CarNum + "-" + guid + "Regulatory" + ".Jpeg";

			var carOwnerPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyProveUrlAddress;
			var carOwnerImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarOwnerAllyImageUrlAddress;

			var carrierPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyProveUrlAddress;
			var carrierImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.CarrierAllyImageUrlAddress;

			var regulatoryPsiFileName = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.RegulatoryAuthorityAllyProveUrlAddress;
			var regulatoryImageFilePath = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + prove.RegulatoryAuthorityAllyImageUrlAddress;

			var colorsExportValueMap = new Dictionary<string, string>
													 {
														 { "黄色", "Yellow" },
														 { "蓝色", "Blue" },
														 { "黄绿", "YellowGreen" },
														 { "渐变绿", "GradientGreen" },
														 { "黑色", "Black" },
														 { "其他", "OtherColors" }
													};

			var modesExportValueMap = new Dictionary<string, string>
													 {
														 { "北斗", "BeiDou" },
														 { "GPS", "GPS" },
														 { "GPS/北斗双模", "BeiDouAndGps" },
														 { "其他", "OtherModes" },
													 };

			//表单域集合
			var fieldsToUpdate = new List<(string fieldName, string propertyValue)>{
				("ProveNumber",prove.ProveNumber),
				("CarOwner", prove.CarOwner),
				("Contact", prove.ContactName),
				("CarContactNumber", prove.ContactTel),
				("CarNum", prove.CarNum),
				("Colors", !string.IsNullOrEmpty(prove.LicensePlateColor) && colorsExportValueMap.ContainsKey(prove.LicensePlateColor)
									? colorsExportValueMap[prove.LicensePlateColor]
									: ""),
				("ReplaceYear",  prove.ReplaceDate?.Year.ToString()),
				("ReplaceMonth", prove.ReplaceDate?.Month.ToString()),
				("ReplaceDay", prove.ReplaceDate?.Day.ToString()),
				("OldVehicleTerminalType", prove.OldVehicleTerminalType),
				("NewVehicleTerminalType", prove.NewVehicleTerminalType),
				("GpsDeviceType", prove.GpsDeviceType),
				("ProduceFactory", prove.ProduceFactory),
				("Modes", modesExportValueMap.ContainsKey(prove.GpsDeviceModel) ? modesExportValueMap[prove.GpsDeviceModel] : ""),
				("FillingName", prove.FillingName),
				("PlatformName", "佳创天狮GPS智能管理平台"),
				("CarrierName", "海南佳创天狮科技有限公司"),
				("ContactNumber", "0898-66669549"),
				("ProveRemarks", prove.ProveRemarks),
				("FillingDateYear",  prove.CreateDateTime.Year.ToString()),
				("FillingDateMonth", prove.CreateDateTime.Month.ToString()),
				("FillingDateDay", prove.CreateDateTime.Day.ToString()),
			};

			if (File.Exists(filePath))
			{
				foreach (var ally in allyArray)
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
							case "③联：主管部门":
								psiFileName = regulatoryPsiFileName;
								imageFilePath = regulatoryImageFilePath;
								break;
						}

						using iText.Kernel.Pdf.PdfDocument pdfDocument = new(new PdfReader(filePath), new PdfWriter(psiFileName));
						var form = PdfAcroForm.GetAcroForm(pdfDocument, true);

						var linkName = ("LinkName", ally);

						fieldsToUpdate.Add(linkName);

						//String fontPath = "C:" + Path.DirectorySeparatorChar + "Windows" + Path.DirectorySeparatorChar + "Fonts" + Path.DirectorySeparatorChar + "simhei.ttf";
						String fontPath = Appsettings.app(new string[] { "FontPath", "Address" }).ObjToString();

						System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
						iText.Kernel.Font.PdfFont systemfont = CreateFont(fontPath, "Identity-H", EmbeddingStrategy.PREFER_NOT_EMBEDDED);

						foreach (var (fieldName, propertyValue) in fieldsToUpdate)
						{
							if (propertyValue.IsNotBlank())
							{
								form.GetField(fieldName).SetValue(propertyValue).SetFont(systemfont);
							}
						}

						pdfDocument.Close();

						PdfToImage(psiFileName, imageFilePath);
					}
					catch (IOException ex)
					{
						log.Error("更换证明生成电子档I/O异常详情：" + ex.ToString());
						log.Error("更换证明生成电子档I/O异常信息：" + ex.Message);
						return Fail("生成电子档输入/输出错误（" + ex.Message + "）,请联系管理员");
					}
					catch (Exception ex)
					{
						log.Error("更换证明生成电子档其他异常详情：" + ex.ToString());
						log.Error("更换证明生成电子档其他异常信息：" + ex.Message);
						return Fail("生成电子档其他错误（" + ex.Message + "）,请联系管理员");
					}
				}
			}
			else
			{
				return Fail("不存在打印模板,请联系管理员");
			}

			return status;
		}

		/// <summary>
		/// pdf转图片
		/// </summary>
		public static void PdfToImage(string pdfPath, string imagePath)
		{
			new Aspose.Pdf.License().SetLicense(new MemoryStream(Convert.FromBase64String("PExpY2Vuc2U+CiAgPERhdGE+CiAgICA8TGljZW5zZWRUbz5TdXpob3UgQXVuYm94IFNvZnR3YXJlIENvLiwgTHRkLjwvTGljZW5zZWRUbz4KICAgIDxFbWFpbFRvPnNhbGVzQGF1bnRlYy5jb208L0VtYWlsVG8+CiAgICA8TGljZW5zZVR5cGU+RGV2ZWxvcGVyIE9FTTwvTGljZW5zZVR5cGU+CiAgICA8TGljZW5zZU5vdGU+TGltaXRlZCB0byAxIGRldmVsb3BlciwgdW5saW1pdGVkIHBoeXNpY2FsIGxvY2F0aW9uczwvTGljZW5zZU5vdGU+CiAgICA8T3JkZXJJRD4yMDA2MDIwMTI2MzM8L09yZGVySUQ+CiAgICA8VXNlcklEPjEzNDk3NjAwNjwvVXNlcklEPgogICAgPE9FTT5UaGlzIGlzIGEgcmVkaXN0cmlidXRhYmxlIGxpY2Vuc2U8L09FTT4KICAgIDxQcm9kdWN0cz4KICAgICAgPFByb2R1Y3Q+QXNwb3NlLlRvdGFsIGZvciAuTkVUPC9Qcm9kdWN0PgogICAgPC9Qcm9kdWN0cz4KICAgIDxFZGl0aW9uVHlwZT5FbnRlcnByaXNlPC9FZGl0aW9uVHlwZT4KICAgIDxTZXJpYWxOdW1iZXI+OTM2ZTVmZDEtODY2Mi00YWJmLTk1YmQtYzhkYzBmNTNhZmE2PC9TZXJpYWxOdW1iZXI+CiAgICA8U3Vic2NyaXB0aW9uRXhwaXJ5PjIwMjEwODI3PC9TdWJzY3JpcHRpb25FeHBpcnk+CiAgICA8TGljZW5zZVZlcnNpb24+My4wPC9MaWNlbnNlVmVyc2lvbj4KICAgIDxMaWNlbnNlSW5zdHJ1Y3Rpb25zPmh0dHBzOi8vcHVyY2hhc2UuYXNwb3NlLmNvbS9wb2xpY2llcy91c2UtbGljZW5zZTwvTGljZW5zZUluc3RydWN0aW9ucz4KICA8L0RhdGE+CiAgPFNpZ25hdHVyZT5wSkpjQndRdnYxV1NxZ1kyOHFJYUFKSysvTFFVWWRrQ2x5THE2RUNLU0xDQ3dMNkEwMkJFTnh5L3JzQ1V3UExXbjV2bTl0TDRQRXE1aFAzY2s0WnhEejFiK1JIWTBuQkh1SEhBY01TL1BSeEJES0NGbWg1QVFZRTlrT0FxSzM5NVBSWmJRSGowOUNGTElVUzBMdnRmVkp5cUhjblJvU3dPQnVqT1oyeDc4WFE9PC9TaWduYXR1cmU+CjwvTGljZW5zZT4=")));

			Aspose.Pdf.Document pdfDocument = new(pdfPath);
			int pageNumber = 1;
			using FileStream imageStream = new(string.Format(imagePath, pageNumber), FileMode.Create);
			Resolution resolution = new(300);
			JpegDevice JpgDevice = new(990, 1400, resolution);
			JpgDevice.Process(pdfDocument.Pages[pageNumber], imageStream);
			imageStream.Close();
		}

		private string GetFileUrlByField(ReplaceGpsDeviceModeProveDto dto, string field)
		{
			return field switch
			{
				"CarOwnerAllyProveUrlAddress" => dto.CarOwnerAllyProveUrlAddress,
				"CarrierAllyProveUrlAddress" => dto.CarrierAllyProveUrlAddress,
				"RegulatoryAuthorityAllyProveUrlAddress" => dto.RegulatoryAuthorityAllyProveUrlAddress,
				"CarOwnerAllyImageUrlAddress" => dto.CarOwnerAllyImageUrlAddress,
				"CarrierAllyImageUrlAddress" => dto.CarrierAllyImageUrlAddress,
				"RegulatoryAuthorityAllyImageUrlAddress" => dto.RegulatoryAuthorityAllyImageUrlAddress,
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
				"RegulatoryAuthorityAllyProveUrlAddress" => "主管部门联PDF证明",
				"CarOwnerAllyImageUrlAddress" => "车主联图片",
				"CarrierAllyImageUrlAddress" => "运营商联图片",
				"RegulatoryAuthorityAllyImageUrlAddress" => "主管部门联图片",
				_ => "文件"
			};
			return $"{fieldName}{fileExtension}";
		}
	}
}


