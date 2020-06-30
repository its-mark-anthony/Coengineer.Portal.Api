using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly DbRequest _request;
        private readonly TimesheetsDbContext _context;

        public GetTimesheetsQuery(DbRequest request, TimesheetsDbContext context)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var timesheets = _context.Timesheets
                    .AsNoTracking()
                    .ApplyFiltering(_request.FilterQuery);
                TotalCount = timesheets.Count();

                timesheets = timesheets
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .OrderBy(timesheet => timesheet.DateFrom)
                    .ThenBy(timesheet => timesheet.CreatedOn)
                    .ApplyPaging(_request.Paging);

                timesheets = timesheets.AsEnumerable()
                    .Select(timesheet => {
                        timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                            .OrderBy(a => a.ApprovedOn)
                            .ToHashSet();
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .Select(a => {
                                a.TimesheetEntries = a.TimesheetEntries.OrderBy(b => b.TimeIn).ToHashSet();
                                return a;
                            })
                            .OrderBy(a => a.DateEntry)
                            .ToHashSet();
                        return timesheet;
                    })
                    .AsQueryable();

                return timesheets;
            });
        }
    }
}
