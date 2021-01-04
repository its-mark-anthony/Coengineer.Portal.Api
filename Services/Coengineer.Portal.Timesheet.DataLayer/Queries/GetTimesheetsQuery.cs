using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimesheetsQuery : DbQueryCollectionBase<Timesheet>
    {
        private readonly TimesheetsCriteria _criteria;
        private readonly TimesheetDbContext _context;
        private readonly DbRequest<TimesheetsCriteria> _request;

        public GetTimesheetsQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetsCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria ?? new TimesheetsCriteria();
        }

        protected override async Task<IQueryable<Timesheet>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var timesheets = _context.Timesheets
                    .AsNoTracking()
                    .ApplyFiltering(_request.QueryCriteria);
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
                if (!_criteria.TaskIds.IsNullOrEmpty())
                {
                    timesheets = timesheets.Where(timesheet => timesheet.TimesheetDailies
                        .Any(timesheetDaily => timesheetDaily.TimesheetEntries
                            .Any(timesheetEntry => 
                                _criteria.TaskIds.Contains(timesheetEntry.TaskId)
                            )
                        ));
                }

                return timesheets;
            });
        }
    }
}
