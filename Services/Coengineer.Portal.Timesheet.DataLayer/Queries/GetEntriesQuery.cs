using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetEntriesQuery : DbQueryCollectionBase<TimesheetEntry>
    {
        private readonly TimesheetDbContext _context;
        private readonly DbRequest<TimesheetEntriesCriteria> _request;

        public GetEntriesQuery(
            TimesheetDbContext context,
            DbRequest<TimesheetEntriesCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<TimesheetEntry>> PerformQueryAsync()
        {
            var entries = _context.TimesheetEntries

                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    entry => entry.Id.Equals(_request.Criteria.Id.Value))
                .ConditionalWhere(() => !_request.Criteria.TaskIds.IsNullOrEmpty(),
                    entry => _request.Criteria.TaskIds.Contains(entry.TaskId))

                .AsNoTracking();

            if (_request.Criteria.SortEntries)
            {
                entries = entries
                    .OrderBy(entry => entry.TimeIn);
            }

            return await FilterEntitiesAsync(entries, _request);
        }
    }
}
