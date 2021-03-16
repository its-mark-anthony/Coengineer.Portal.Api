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
        TimeoffUpdateDto,
        TimeoffsCriteria>
    {
        Task<ServiceCollectionResponse<TimeoffDetailsDto>> CreateTimeOffRangeAsync(TimeoffCreateDto payload);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync();

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueSummaryAsync(
            DbRequest<TimeoffsCriteria> request);

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo);

        Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync();

        Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request);
    }
}
