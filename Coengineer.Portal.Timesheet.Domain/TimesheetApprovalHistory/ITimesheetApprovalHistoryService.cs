using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetApprovalHistoryService : IEntityService
    {
        Task<ServiceEntityResponse<TimesheetApprovalHistoryDto>> CreateTimesheetApprovalHistoryAsync(TimesheetApprovalHistoryCreateDto createEntity);
    }
}
