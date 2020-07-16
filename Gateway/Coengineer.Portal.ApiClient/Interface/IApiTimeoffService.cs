using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientFactoryBase<
        TimeoffDto,
        TimeoffDetailsDto,
        TimeoffCreateDto,
        TimeoffUpdateDto>
    {
        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDto>> GetTimeoffApprovalPathAsync();

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueSummaryAsync(DbRequest request);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo);

        Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRange(Guid userId, string dateFrom, string dateTo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAdminAsync(Guid timeoffId);

        Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(string query);
    }
}
