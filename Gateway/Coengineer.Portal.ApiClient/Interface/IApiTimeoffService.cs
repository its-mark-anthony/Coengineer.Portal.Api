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

        Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id, JobReferenceDto jobReference);

        Task<Response<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync();

        Task<Response<List<TimeoffApprovalQueueDto>>> SearchTimeoffApprovalQueueAsync(
            TimeoffsCriteria criteria,
            bool summaryOnly = false);

        Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdateDto approveInfo);

        Task<Response<List<TimeoffDetailsDto>>> ApproveBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkApproveInfo);

        Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdateDto rejectInfo);

        Task<Response<List<TimeoffDetailsDto>>> RejectBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkRejectInfo);

        Task<Response<TimeoffStatisticsDto>> GetApprovalStatisticsAsync();

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria);
    }
}
