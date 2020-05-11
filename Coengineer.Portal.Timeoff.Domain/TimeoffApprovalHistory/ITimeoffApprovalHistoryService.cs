using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timeoff.Service
{
    public interface ITimeoffApprovalHistoryService : IEntityService
    {
        Task<ServiceCollectionResponse<TimeoffApprovalHistoryDto>> GetTimeoffApprovalHistoriesAsync(DbRequest request);

        Task<ServiceEntityResponse<TimeoffApprovalHistoryDetailsDto>> GetTimeoffApprovalHistoryAsync(Guid id);

        Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> CreateTimeoffApprovalHistoryAsync(TimeoffApprovalHistoryCreateDto createEntity);

        Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> UpdateTimeoffApprovalHistoryAsync(Guid id, TimeoffApprovalHistoryUpdateDto updateEntity);

        Task<ServiceEntityResponse<TimeoffApprovalHistoryDto>> DeleteTimeoffApprovalHistoryAsync(Guid id);
    }
}
