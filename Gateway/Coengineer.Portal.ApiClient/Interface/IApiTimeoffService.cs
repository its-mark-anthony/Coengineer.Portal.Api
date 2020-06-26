using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService
    {
        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> CreateTimeoffAsync(TimeoffCreateDto payload);

        Task<ServiceEntityResponse<TimeoffDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto payload);

        Task<ServiceEntityResponse<TimeoffDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetTimeoffApprovalPathAsync();

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueSummaryAsync(DbRequest request);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo);

        Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRange(Guid userId, string dateFrom, string dateTo);
    }
}
