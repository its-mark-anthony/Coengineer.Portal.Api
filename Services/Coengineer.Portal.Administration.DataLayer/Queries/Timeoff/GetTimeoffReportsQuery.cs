using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetTimeoffReportsQuery : DbQueryBase<TimeoffRange, TimeoffReportCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetTimeoffReportsQuery(
            AdministrationDbContext context,
            Request<TimeoffReportCriteria> request)
                : base(context.UserContext, request, RequestFilterBit.None)
        {
            _context = context;
        }

        protected override async Task<IQueryable<TimeoffRange>> PerformQueryAsync()
        {
            var timeoffRanges = _context.TimeoffRanges
                .Include(entry => entry.Timeoffs)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entry => entry.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.StartDate.HasValue && Criteria.EndDate.HasValue,
                    entry => (entry.StartDate >= Criteria.StartDate.Value && entry.EndDate <= Criteria.EndDate.Value))
                .WherePropertyExists(Criteria.Ids,
                    (source => source.Id, targetId => targetId))
                .WherePropertyExists(Criteria.UserIds,
                    (source => source.UserId, targetId => targetId));

            timeoffRanges = timeoffRanges
                .AsEnumerable()
                .Select(timeoffRange =>
                {
                    timeoffRange.Timeoffs = timeoffRange.Timeoffs
                        .AsQueryable()
                        .ConditionalWhere(() => !Criteria.Types.IsNullOrEmpty(),
                            timeoff => Criteria.Types.Contains(timeoff.Type))
                        .ConditionalWhere(() => !Criteria.Ranges.IsNullOrEmpty(),
                            timeoff => Criteria.Ranges.Contains(timeoff.Range))
                        .ConditionalWhere(() => Criteria.StartDate.HasValue,
                            timeoff => timeoff.DateEntry >= Criteria.StartDate)
                        .ConditionalWhere(() => Criteria.EndDate.HasValue,
                            timeoff => timeoff.DateEntry <= Criteria.EndDate)
                        .IncludeOrderByCollection(
                                new OrderByCollection<Timeoff>(
                                    SortOrder.Descending,
                                    entity => entity.DateEntry,
                                    entity => entity.CreatedOn,
                                    entity => entity.UpdatedOn))
                        .ToHashSet();
                    return timeoffRange;
                })
                .AsQueryable();

            timeoffRanges = timeoffRanges
                .IncludeOrderByCollection(
                    new OrderByCollection<TimeoffRange>(
                        SortOrder.Descending,
                        entity => entity.StartDate));

            return await Task.Run(() => timeoffRanges);
        }
    }
}
