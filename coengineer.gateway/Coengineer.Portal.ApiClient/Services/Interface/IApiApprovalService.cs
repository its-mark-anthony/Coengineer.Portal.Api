using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalService : IApiClientBase
    {
        Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request);

        Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(ApprovalActionRequestsDto request);

        Task<Response<JobSummaryDto>> DispatchApprovalActionsSelectAllAsync(ApprovalActionSelectAllRequestsDto request);

        Task<Response<IdResponseDto>> PatchApprovalStatusAsync(Guid id, ApprovalStatusPatchDto request);

        Task<Response<ApprovalStatusDto>> GetAllApprovalStatusAsync(ApprovalStatusRequestDto request);

        Task<Response<List<ApprovalStatusDto>>> SearchApprovalStatusesAsync(ApprovalStatusesRequestDto request);

        Task<Response<List<ApprovalQueueDto>>> GetAllApprovalQueuesAsync(ApprovalQueueCriteria request);

        Task<Response<ApprovalStatisticsDto>> GetAllApprovalStatisticsAsync(ApprovalStatisticsRequestDto request);

        Task<Response<List<ApprovalHistoryDto>>> GetAllApprovalHistoriesAsync(ApprovalHistoriesCriteria request);

        Task ValidateUserApprovalPath(Guid? userId, EntityType entityType);

        Task<Response<List<ApproverSubStatusesDto>>> GetApproversStatusesAsync(Guid id, ApprovalStatusFilterDto filter);
    }
}
