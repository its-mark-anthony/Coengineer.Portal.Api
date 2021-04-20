using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimeoffService : IEntityServiceBase
    {
        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(Guid id);

        Task<ServiceCollectionResponse<TimeoffDto>> GetEntitiesAsync(
            DbRequest<TimeoffsCriteria> request);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> CreateTimeOffRangeAsync(
            TimeoffCreateDetailsDto createEntity);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateEntityAsync(
            Guid id,
            TimeoffUpdateDto updateEntity);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> DeleteEntityAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> SearchApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request);

        Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request);
    }
}
