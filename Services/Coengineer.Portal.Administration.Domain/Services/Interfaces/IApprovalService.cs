using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IApprovalService
    {
        // GetApprovers: Get all the users with Manage Permission
        Task<Response<List<ApproverDto>>> GetApproversAsync(Request<ApproversCriteria> request);

        // GetApprovalHistories: Gets the approval histories of the entity provided (ApprovalRequestDto),
        Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(Request<ApprovalHistoriesCriteria> request);

        // GetApprovalStatus: Get approval status of the entity provided (ApprovalRequestDto),
        Task<Response<ApprovalStatusDto>> GetApprovalStatusAsync(ApprovalStatusRequestDto request);

        // DispatchApprovalActionAsync: Will dispatch the corresponding action based on factory method provided
        Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request);

        // With these 2 endpoint, we need to use the factory method since each data should populate resourceobject
        // GetApprovalQueueAsync: Get approvals queue of that is currently pending to me
        Task<Response<List<ApprovalQueueDto>>> GetApprovalQueueAsync();

        // GetOthersApprovalQueueAsync: Get approvals queue of others that is being part of my approval path
        Task<Response<List<ApprovalQueueDto>>> GetOthersApprovalQueueAsync();
    }
}
