using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimeoffService : IEntityServiceBase
    {
        Task<Response<TimeoffDetailsDto>> GetTimeOffAsync(Guid id);

        Task<Response<List<TimeoffDto>>> GetTimeOffsAsync(
            Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffDetailsDto>>> CreateTimeOffRangeAsync(
            TimeoffCreateDetailsDto createEntity);

        Task<Response<TimeoffDetailsDto>> UpdateTimeOffAsync(
            Guid id,
            TimeoffUpdateDto updateEntity);

        Task<Response<TimeoffDetailsDto>> DeleteTimeOffAsync(Guid id);

        Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id, JobReferenceDto jobReference);

        Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<Response<List<TimeoffDetailsDto>>> ApproveBulkTimeoffAsync(TimeoffBulkApproveDto bulkApproveDetails);

        Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<Response<List<TimeoffDetailsDto>>> RejectBulkTimeoffAsync(TimeoffBulkRejectDto bulkRejectDetails);

        Task<Response<List<TimeoffApprovalQueueDto>>> SearchApprovalQueueAsync(
            Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffReportResponseDto>>> GetTimeoffReportsAsync(
            Request<TimeoffsCriteria> request);
    }
}
