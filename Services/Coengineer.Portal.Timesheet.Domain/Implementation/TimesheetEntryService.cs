using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetEntryService
        : EntityServiceBase<TimesheetDbContext,
            TimesheetEntry,
            TimesheetEntryDto,
            TimesheetEntryDetailsDto,
            TimesheetSaveEntryDto,
            TimesheetSaveEntryDto>, ITimesheetEntryService

    {
        public TimesheetEntryService(TimesheetDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
