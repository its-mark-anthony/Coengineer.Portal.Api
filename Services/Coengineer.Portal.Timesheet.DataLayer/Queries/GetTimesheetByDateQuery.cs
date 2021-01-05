using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetByDateQuery : DbQueryBase<Timesheet>
    {
        private readonly Instant _date;
        private readonly TimesheetDbContext _context;

        public GetTimesheetByDateQuery(Instant date, TimesheetDbContext context)
        {
            _date = date;
            _context = context;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            var loggedUserId = UserContext.GetInstance().UserId;
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .AsNoTracking()
                .FirstOrDefaultAsync(entity => entity.UserId == loggedUserId
                    && _date >= entity.DateFrom && _date <= entity.DateTo);
            if (timesheet == null) return timesheet;

            timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetApprovalHistory>(
                        SortOrder.Ascending,
                        property => property.ApprovedOn));

            var x = timesheet.TimesheetDailies
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetDaily, TimesheetEntry>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetEntries,
                        property => property.TimeIn));
            var y = timesheet.TimesheetDailies
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetDaily>(
                        SortOrder.Ascending,
                        property => property.DateEntry));

            timesheet.TimesheetDailies = timesheet.TimesheetDailies
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetDaily, TimesheetEntry>(
                        SortOrder.Ascending,
                        entity => entity.TimesheetEntries,
                        property => property.TimeIn))
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetDaily>(
                        SortOrder.Ascending,
                        property => property.DateEntry));

            return timesheet;
        }
    }
}
