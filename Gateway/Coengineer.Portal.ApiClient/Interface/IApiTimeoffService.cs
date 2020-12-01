using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientFactoryBase<
        TimeoffDto,
        TimeoffDetailsDto,
        TimeoffCreateDto,
        TimeoffUpdateDto>
    {
        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync();

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueSummaryAsync(DbRequest request);

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo);

        Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(string query);

        Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(DbRequest request);
    }
}
