using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class GetTimeoffsQuery : DbQueryBase<Timeoff, TimeoffsCriteria>
    {
        private readonly TimesheetDbContext _context;

        public GetTimeoffsQuery(
            TimesheetDbContext context,
            DbRequest<TimeoffsCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            var timeoffs = _context.Timeoffs
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    timeoff => timeoff.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Comment),
                    timeoff => timeoff.Comment.Contains(Criteria.Comment))
                .ConditionalWhere(() => Criteria.DateFrom.HasValue,
                    timeoff => timeoff.DateEntry >= Criteria.DateFrom)
                .ConditionalWhere(() => Criteria.DateTo.HasValue,
                    timeoff => timeoff.DateEntry <= Criteria.DateTo)
                .ConditionalWhere(() => !Criteria.Types.IsNullOrEmpty(),
                    timeoff => Criteria.Types.Contains(timeoff.Type))
                .ConditionalWhere(() => !Criteria.Ranges.IsNullOrEmpty(),
                    timeoff => Criteria.Ranges.Contains(timeoff.Range))
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    timeoff => Criteria.UserIds.Contains(timeoff.UserId))
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    timeoff => Criteria.Statuses.Contains(timeoff.Status))
                .ConditionalWhere(() => Criteria.MinimumDate.HasValue
                        && Criteria.MaximumDate.HasValue
                        && Criteria.NotId.HasValue,
                    timeoff => !timeoff.Id.Equals(Criteria.NotId.Value)
                        && ((timeoff.DateEntry >= Criteria.MinimumDate.Value
                            && timeoff.DateEntry <= Criteria.MaximumDate.Value)
                        || (timeoff.DateEntry >= Criteria.MinimumDate.Value
                            && timeoff.DateEntry <= Criteria.MaximumDate.Value)));

            if (Criteria.SortTimeoff)
            {
                timeoffs = timeoffs
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timeoff>(
                            SortOrder.Descending,
                            entity => entity.DateEntry,
                            entity => entity.CreatedOn,
                            entity => entity.UpdatedOn));
            }

            return await Task.Run(() => timeoffs);
        }
    }
}
