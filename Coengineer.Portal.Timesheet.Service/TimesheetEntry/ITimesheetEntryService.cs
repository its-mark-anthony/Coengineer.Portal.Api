using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Timesheet.Service
{
    public interface ITimesheetEntryService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetEntryDto>> GetTimesheetEntries(DbRequest request);

        Task<ServiceEntityResponse<TimesheetEntryDto>> GetTimesheetEntry(Guid id);

        Task<ServiceEntityResponse<TimesheetEntryDto>> CreateTimesheetEntry(TimesheetEntryCreateDto timesheetEntry);

        Task<ServiceEntityResponse<TimesheetEntryDto>> UpdateTimesheetEntry(Guid id, TimesheetEntryUpdateDto timesheetEntry);

        Task<ServiceEntityResponse<TimesheetEntryDto>> DeleteTimesheetEntry(Guid id);
    }
}
