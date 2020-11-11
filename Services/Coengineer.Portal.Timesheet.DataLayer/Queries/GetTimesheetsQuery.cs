using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly TimesheetCriteria _criteria;
        private readonly TimesheetDbContext _context;

        public GetTimesheetsQuery(TimesheetDbContext context, TimesheetCriteria criteria)
        {
            _context = context;
            _criteria = criteria ?? new TimesheetCriteria();
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var timesheets = _context.Timesheets
                    .AsNoTracking()
                    .ApplyFiltering(_criteria.Request.FilterQuery);
                TotalCount = timesheets.Count();

                timesheets = timesheets
                    .Include(timesheet => timesheet.TimesheetApprovalHistories)
                    .Include(timesheet => timesheet.TimesheetDailies)
                        .ThenInclude(daily => daily.TimesheetEntries)
                    .OrderBy(timesheet => timesheet.DateFrom)
                    .ThenBy(timesheet => timesheet.CreatedOn)
                    .ApplyPaging(_criteria.Request.Paging);

                timesheets = timesheets.AsEnumerable()
                    .Select(timesheet => {
                        timesheet.TimesheetApprovalHistories = timesheet.TimesheetApprovalHistories
                            .AsQueryable()
                            .ToOrderedHashset(approvalHistory => approvalHistory.ApprovedOn);
                        timesheet.TimesheetDailies = timesheet.TimesheetDailies
                            .Select(daily =>
                            {
                                daily.TimesheetEntries = daily.TimesheetEntries
                                    .AsQueryable()
                                    .ToOrderedHashset(entry => entry.TimeIn);
                                return daily;
                            })
                            .AsQueryable()
                            .ToOrderedHashset(daily => daily.DateEntry);
                        return timesheet;
                    })
                    .AsQueryable();

                // Post Filtering
                if (_criteria.TaskId != null && _criteria.TaskId.Count() > 0)
                {
                    timesheets = timesheets.Where(timesheet => timesheet.TimesheetDailies
                        .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                            .Any(timesheetEntry => 
                                _criteria.TaskId.Contains(timesheetEntry.TaskId)
                            )
                        ));
                }

                return timesheets;
            });
        }
    }
}
