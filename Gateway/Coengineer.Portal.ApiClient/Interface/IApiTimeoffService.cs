using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiTimeoffService : IApiClientFactoryBase<
        TimeoffDto,
        TimeoffDetailsDto,
        TimeoffCreateDto,
        TimeoffUpdateDto,
        TimeoffsCriteria>
    {
        Task<Response<List<TimeoffDetailsDto>>> CreateTimeOffRangeAsync(TimeoffCreateDto payload);

        Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<Response<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync();

        Task<Response<List<TimeoffApprovalQueueDto>>> SearchTimeoffApprovalQueueAsync(
            TimeoffApprovalsCriteria criteria);

        Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo);

        Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo);

        Task<Response<TimeoffStatisticsDto>> GetApprovalStatisticsAsync();

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria);
    }
}
