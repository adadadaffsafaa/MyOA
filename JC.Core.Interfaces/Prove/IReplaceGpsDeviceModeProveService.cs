using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
	/// <summary>
	/// 更换卫星定位装置模式证明接口
	/// </summary>
	public interface IReplaceGpsDeviceModeProveService
	{
		Task<PagedResult<ReplaceGpsDeviceModeProveDto>> SearchAsync(ReplaceGpsDeviceModeProveFiters filters);
		Task<StatusDto> AddDateAsync(ReplaceGpsDeviceModeProveDto dto);
		Task<ReplaceGpsDeviceModeProveDto> GetDataByIdAsync(string id);
		Task<StatusDto> EditDateAsync(ReplaceGpsDeviceModeProveDto dto);
		Task<StatusDto> DeleteAsync(string id, string userName);
		Task<StatusDto> SavePrintFilesAsync(string id, string userName);
		Task<StatusDto> InvalidatedAsync(string id, string invalidatedRemarks, string userName);
		Task<StatusDto> AuditAsync(string id, string userName);
		Task<StatusDto> CancelAuditAsync(string id, string userName);
		Task<StatusDto> ReturnProveAsync(string id, string auditRemarks, string userName);
		Task<(byte[] fileBytes, string fileName)> DownloadSelectedFilesAsync(string id, string fileFields);
	}
}


