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

        [Obsolete("Use the ApprovalsController")]
        Task<Response<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync();

        [Obsolete("Use the ApprovalsController")]
        Task<Response<List<TimeoffApprovalQueueDto>>> SearchTimeoffApprovalQueueAsync(
            TimeoffsCriteria criteria,
            bool summaryOnly = false);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdateDto approveInfo);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<List<TimeoffDetailsDto>>> ApproveBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkApproveInfo);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdateDto rejectInfo);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<List<TimeoffDetailsDto>>> RejectBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkRejectInfo);

        [Obsolete("Use the ApprovalsController")]
        Task<Response<TimeoffStatisticsDto>> GetApprovalStatisticsAsync();

        Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria);
    }
}
