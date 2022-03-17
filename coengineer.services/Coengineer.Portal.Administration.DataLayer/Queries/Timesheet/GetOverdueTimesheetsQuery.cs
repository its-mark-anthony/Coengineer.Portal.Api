using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetOverdueTimesheetsQuery : DbQueryBase<Timesheet, TimesheetOverduesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetOverdueTimesheetsQuery(
            AdministrationDbContext context,
            Request<TimesheetOverduesCriteria> request)
            : base(context.UserContext, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            var overdueOffset = DateTimeOffset.UtcNow.AddDays(Criteria.OverdueOffset * -1);
            var dateToday = Instant.FromDateTimeOffset(overdueOffset);
            var timesheets = _context.Timesheets
                .AsNoTracking()
                .Where(timesheet => timesheet.DateTo < dateToday || (timesheet.DateFrom <= dateToday && dateToday <= timesheet.DateTo))
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    timesheet => timesheet.Id == Criteria.Id)
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    timesheet => Criteria.Ids.Contains(timesheet.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    timesheet => timesheet.UserId == Criteria.UserId)
                .ConditionalWhere(() => Criteria.DateFrom.HasValue,
                    timesheet => timesheet.DateFrom <= Criteria.DateFrom.Value)
                .ConditionalWhere(() => Criteria.DateTo.HasValue,
                    timesheet => timesheet.DateTo >= Criteria.DateTo.Value);

            return await Task.Run(() => timesheets);
        }
    }
}
