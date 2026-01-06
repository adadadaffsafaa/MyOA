using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models.Approval;
using JC.Core.Models.Enum;
using JC.Core.Models.Workflow;

namespace JC.Core.Interfaces.Approval
{
    public interface IWriteOffApprovalService
    {
        Task<StatusDto> SubmitInstallWriteOffAsync(WriteOffApprovalAddDto dto, string[] businessIdArray);

        Task<StatusDto> SubmitGpsRenewalProveWriteOffAsync(WriteOffApprovalAddDto dto, string[] businessIdArray);

        Task<StatusDto> SubmitGpsRenewalProveUpdateMoneyAsync(WriteOffApprovalAddDto dto, string[] businessIdArray);

        Task<PagedResult<WriteOffApprovalDto>> SearchAsync(WriteOffApprovalFilters filters, string userId);

        Task<List<WriteOffApprovalCarOptionDto>> GetAvailableInstallAccountsAsync(string keyword, string[] businessIdArray);

        Task<List<WriteOffApprovalCarOptionDto>> GetInstallAccountsByIdsAsync(List<string> ids);

        Task<StatusDto> VerifyInstallAccountsDataAsync(string id, string value, string[] businessIdArray);

        Task<List<WriteOffApprovalCarOptionDto>> GetGpsRenewalProveByIdsAsync(List<string> ids);

        Task<List<WriteOffApprovalCarOptionDto>> GetGpsRenewalProveByNumbersAsync(List<string> numbers);

        Task<List<WriteOffApprovalCarOptionDto>> GetAvailableGpsRenewalProveAsync(string keyword, string[] businessIdArray);

        Task<StatusDto> VerifyGpsRenewalProveDataAsync(string id, string value, string[] businessIdArray);

        Task<List<WorkflowTimelineItemDto>> GetTimelineAsync(string processInstanceId);

        Task<StatusDto> InstallWriteCallbackAsync(WorkflowCallbackDto dto);

        Task<StatusDto> RenewalProveWriteCallbackAsync(WorkflowCallbackDto dto);

        Task<StatusDto> RenewalProveUpdateMoneyCallbackAsync(WorkflowCallbackDto dto);

        Task<StatusDto> DeleteAsync(string processInstanceId);

        Task<WriteOffApprovalAddDto> QueryApprovalDataById(string processInstanceId);
    }
}
