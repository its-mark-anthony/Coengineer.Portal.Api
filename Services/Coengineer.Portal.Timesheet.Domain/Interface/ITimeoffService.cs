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
        Task<Response<TimeoffDetailsDto>> GetEntityAsync(Guid id);

        Task<Response<List<TimeoffDto>>> GetEntitiesAsync(
            Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffDetailsDto>>> CreateTimeOffRangeAsync(
            TimeoffCreateDetailsDto createEntity);

        Task<Response<TimeoffDetailsDto>> UpdateEntityAsync(
            Guid id,
            TimeoffUpdateDto updateEntity);

        Task<Response<TimeoffDetailsDto>> DeleteEntityAsync(Guid id);

        Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<Response<List<TimeoffApprovalQueueDto>>> SearchApprovalQueueAsync(
            Request<TimeoffsCriteria> request);

        Task<Response<List<TimeoffReportResponseDto>>> GetTimeoffReportsAsync(
            Request<TimeoffsCriteria> request);
    }
}
