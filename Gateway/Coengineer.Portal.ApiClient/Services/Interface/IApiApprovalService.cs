using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiApprovalService : IApiClientBase
    {
        Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(
            ApprovalActionRequestDto request);

        Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(
            ApprovalActionRequestsDto request);

        Task<Response<ApprovalStatusDto>> SearchApprovalStatusAsync(
            ApprovalStatusRequestDto request);

        Task<Response<List<ApprovalStatusDto>>> SearchApprovalStatusesAsync(
            ApprovalStatusesRequestDto request);

        Task<Response<List<ApprovalQueueDto>>> SearchApprovalQueuesAsync(
            ApprovalQueueCriteria request);

        Task<Response<ApprovalStatisticsDto>> SearchApprovalStatisticsAsync(
            ApprovalStatisticsRequestDto request);

        Task<Response<List<ApprovalHistoryDto>>> SearchApprovalHistoriesAsync(
            ApprovalHistoriesCriteria request);
    }
}
