using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IApprovalService : IEntityServiceBase
    {
        Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(
            ApprovalActionRequestDto request, 
            ApprovalActionOptionDto options = null);

        Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(ApprovalActionRequestsDto request);

        Task<Response<List<ApproverDto>>> GetApproversAsync(Request<ApproversCriteria> request);

        Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(Request<ApprovalHistoriesCriteria> request);

        Task<Response<List<ApprovalStatusDto>>> GetApprovalStatusesAsync(ApprovalStatusesRequestDto request);

        Task<Response<ApprovalStatusDto>> GetApprovalStatusAsync(ApprovalStatusRequestDto request);

        Task<Response<List<ApprovalQueueDto>>> GetApprovalQueueAsync(Request<ApprovalQueueCriteria> request);

        Task<Response<ApprovalStatisticsDto>> GetApprovalStatistics(ApprovalStatisticsRequestDto request);

        Task<Response<List<ApprovalHistoryDto>>> ClosePendingApprovalHistories
            (Guid userId, EntityType targetEntityType);

    }
}
