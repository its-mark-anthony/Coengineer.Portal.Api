using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetEntriesQuery : DbQueryBase<TimesheetEntry, TimesheetEntriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetEntriesQuery(
            AdministrationDbContext context,
            Request<TimesheetEntriesCriteria> request)
                : base(context.UserContext, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<TimesheetEntry>> PerformQueryAsync()
        {
            var entries = _context.TimesheetEntries

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entry => entry.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !Criteria.TaskIds.IsNullOrEmpty(),
                    entry => Criteria.TaskIds.Contains(entry.TaskId))

                .AsNoTracking();

            if (Criteria.SortEntries)
            {
                entries = entries
                    .OrderBy(entry => entry.TimeIn);
            }

            return await Task.Run(() => entries);
        }
    }
}
