using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetDailyService
        : EntityServiceBase<TimesheetsDbContext,
            TimesheetDaily,
            TimesheetDailyDto,
            TimesheetDailyDetailsDto,
            TimesheetSaveDailyDto,
            TimesheetSaveDailyDto>, ITimesheetDailyService
    {
        public TimesheetDailyService(TimesheetsDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
