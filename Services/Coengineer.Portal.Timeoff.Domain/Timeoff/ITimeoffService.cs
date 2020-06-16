using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffService : IEntityService
    {
        Task<ServiceCollectionResponse<TimeoffDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> CreateTimeoffAsync(TimeoffCreateDto createEntity);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto updateEntity);
        
        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync(ApprovalPathSummaryDto approverInfo);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);
    }
}
