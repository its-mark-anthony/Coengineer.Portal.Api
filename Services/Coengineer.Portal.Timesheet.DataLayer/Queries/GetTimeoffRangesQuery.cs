using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimeoffRangesQuery : DbQueryBase<TimeoffRange, TimeoffRangesCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimeoffRangesQuery(
            TimesheetDbContext context,
            Request<TimeoffRangesCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override Task<IQueryable<TimeoffRange>> PerformQueryAsync()
        {
            var entries = _context.TimeoffRanges
                .Include(entry => entry.Timeoffs)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entry => entry.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    timeoff => timeoff.UserId.Equals(Criteria.UserId.Value))
                .ConditionalWhere(() => !Criteria.TimeoffIds.IsNullOrEmpty(),
                    entry => entry.Timeoffs.Any(timeoff => Criteria.TimeoffIds.Contains(timeoff.Id)))
                .ConditionalWhere(() => Criteria.StartDate.HasValue && Criteria.EndDate.HasValue,
                    entry => (entry.StartDate >= Criteria.StartDate.Value && entry.EndDate <= Criteria.EndDate.Value))

                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .WherePropertyExists(Criteria.UserIds,
                    (source => source.UserId, targetId => targetId));

            entries = entries
                .IncludeOrderByCollection(
                    new OrderByCollection<TimeoffRange>(
                        SortOrder.Descending,
                        entity => entity.StartDate));

            return Task.Run(() => entries);
        }
    }
}
