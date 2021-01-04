using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetEntryService
        : IEntityServiceBase<TimesheetDbContext,
            TimesheetEntry,
            TimesheetEntryDto,
            TimesheetEntryDto,
            TimesheetSaveEntryDto,
            TimesheetSaveEntryDto,
            TimesheetsCriteria>
    {
    }
}
