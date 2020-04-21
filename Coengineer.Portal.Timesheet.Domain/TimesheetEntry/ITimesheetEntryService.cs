using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetEntryService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetEntryDto>> GetTimesheetEntriesAsync();

        Task<ServiceEntityResponse<TimesheetEntryDetailsDto>> GetTimesheetEntryAsync(Guid id);

        Task<ServiceCollectionResponse<TimesheetEntryDto>> SearchTimesheetEntriesAsync(DbRequest request);

        Task<ServiceEntityResponse<TimesheetEntryDto>> CreateTimesheetEntryAsync(TimesheetEntryCreateDto timesheetEntry);

        Task<ServiceEntityResponse<TimesheetEntryDto>> UpdateTimesheetEntryAsync(Guid id, TimesheetEntryUpdateDto timesheetEntry);

        Task<ServiceEntityResponse<TimesheetEntryDto>> DeleteTimesheetEntryAsync(Guid id);
    }
}
