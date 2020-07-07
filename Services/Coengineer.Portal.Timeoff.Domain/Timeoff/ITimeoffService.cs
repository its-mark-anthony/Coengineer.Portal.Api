using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffService : IEntityService
    {
        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffsAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> GetTimeoffAdminAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> CreateTimeoffAsync(TimeoffCreateDto createEntity);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateTimeoffAsync(Guid id, TimeoffUpdateDto updateEntity);
        
        Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDto>> DeleteTimeoffAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffApproveDto approveDetails);

        Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffRejectDto rejectDetails);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueSummaryAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetApprovalQueueAsync(DbRequest request, ApprovalPathSummaryListDto payload);

        Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRangeAsync(Guid userId, string dateFrom, string dateTo);
    }
}
