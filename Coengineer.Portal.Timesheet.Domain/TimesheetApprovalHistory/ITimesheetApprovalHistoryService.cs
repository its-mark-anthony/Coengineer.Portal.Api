using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetApprovalHistoryService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetApprovalHistoryDto>> GetAllTimesheetApprovalHistoriesAsync();

        Task<ServiceCollectionResponse<TimesheetApprovalHistoryDto>> SearchTimesheetApprovalHistoriesAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetApprovalHistoryDetailsDto>> GetTimesheetApprovalHistoryAsync(Guid id);

        Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> CreateTimesheetApprovalHistoryAsync(TimesheetApprovalHistoryCreateDto createEntity);

        Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> UpdateTimesheetApprovalHistoryAsync(Guid id, TimesheetApprovalHistoryUpdateDto updateEntity);

        Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> DeleteTimesheetApprovalHistoryAsync(Guid id);
    }
}
