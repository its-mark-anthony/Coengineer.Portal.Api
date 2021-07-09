using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimeoffReportsQuery : DbQueryBase<Timeoff, TimeoffReportCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimeoffReportsQuery(
            TimesheetDbContext context,
            Request<TimeoffReportCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            var timeoffRange = _context.TimeoffRanges
                .Include(entry => entry.Timeoffs)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entry => entry.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.StartDate.HasValue && Criteria.EndDate.HasValue,
                    entry => (entry.StartDate >= Criteria.StartDate.Value && entry.EndDate <= Criteria.EndDate.Value))
                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .WherePropertyExists(Criteria.UserIds,
                    (source => source.UserId, targetId => targetId));

            var timeoffs = timeoffRange.SelectMany(range => range.Timeoffs)
                .ConditionalWhere(() => !Criteria.Types.IsNullOrEmpty(),
                    timeoff => Criteria.Types.Contains(timeoff.Type))
                .ConditionalWhere(() => !Criteria.Ranges.IsNullOrEmpty(),
                    timeoff => Criteria.Ranges.Contains(timeoff.Range))
                .IncludeOrderByCollection(
                        new OrderByCollection<Timeoff>(
                            SortOrder.Descending,
                            entity => entity.DateEntry,
                            entity => entity.CreatedOn,
                            entity => entity.UpdatedOn));

            return await Task.Run(() => timeoffs);
        }
    }
}
