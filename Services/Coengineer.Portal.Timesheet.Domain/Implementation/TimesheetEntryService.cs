using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetEntryService
        : EntityServiceBase<TimesheetsDbContext,
            TimesheetEntry,
            TimesheetEntryDto,
            TimesheetEntryDetailsDto,
            TimesheetSaveEntryDto,
            TimesheetSaveEntryDto>, ITimesheetEntryService

    {
        public TimesheetEntryService(TimesheetsDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
