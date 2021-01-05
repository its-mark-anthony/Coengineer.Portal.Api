using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetQuery : DbQueryBase<Timesheet>
    {
        private readonly TimesheetDbContext _context;
        private readonly Guid _id;

        public GetTimesheetQuery(TimesheetDbContext context, Guid id)
        {
            _context = context;
            _id = id;
        }

        protected override async Task<Timesheet> PerformQueryAsync()
        {
            var timesheet = await _context.Timesheets
                .Include(timesheet => timesheet.TimesheetDailies)
                    .ThenInclude(daily => daily.TimesheetEntries)
                .Include(timesheet => timesheet.TimesheetApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timesheet => timesheet.Id.Equals(_id));
            if (timesheet == null) return timesheet;

            timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimesheetApprovalHistory>(
                        SortOrder.Ascending,
                        property => property.ApprovedOn));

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
