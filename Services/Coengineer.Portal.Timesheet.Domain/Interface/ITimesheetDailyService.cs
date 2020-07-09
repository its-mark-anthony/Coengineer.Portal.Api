using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public interface ITimesheetDailyService
        : IEntityServiceBase<TimesheetsDbContext,
            TimesheetDaily,
            TimesheetDailyDto,
            TimesheetDailyDetailsDto,
            TimesheetSaveDailyDto,
            TimesheetSaveDailyDto>
    {
    }
}
