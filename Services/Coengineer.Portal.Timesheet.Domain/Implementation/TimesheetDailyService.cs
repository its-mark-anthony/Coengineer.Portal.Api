using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetDailyService
        : EntityServiceBase<TimesheetDbContext,
            TimesheetDaily,
            TimesheetDailyDto,
            TimesheetDailyDto,
            TimesheetSaveDailyDto,
            TimesheetSaveDailyDto,
            TimesheetsCriteria>, ITimesheetDailyService
    {
        public TimesheetDailyService(TimesheetDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
