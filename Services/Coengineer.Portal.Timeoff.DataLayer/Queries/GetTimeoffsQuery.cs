using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffsQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly DbRequest<TimeoffsCriteria> _request;
        private readonly TimeoffDbContext _context;

        public GetTimeoffsQuery(
            TimeoffDbContext context,
            DbRequest<TimeoffsCriteria> request)
        {
            _context = context;
            _request = request ?? new DbRequest<TimeoffsCriteria>();
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var timeoffs = _context.Timeoffs
                    .AsNoTracking()
                    .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                        timeoff => timeoff.Id.Equals(_request.Criteria.Id.Value))
                    .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_request.Criteria.Comment),
                        timeoff => timeoff.Comment.Contains(_request.Criteria.Comment))
                    .ConditionalInclude(() => _request.Criteria.DateFrom.HasValue && _request.Criteria.DateTo.HasValue,
                        timeoff => ((timeoff.DateFrom >= _request.Criteria.DateFrom.Value
                            && timeoff.DateFrom <= _request.Criteria.DateTo.Value)
                                || (timeoff.DateTo >= _request.Criteria.DateFrom.Value
                                    && timeoff.DateTo <= _request.Criteria.DateTo.Value)))
                    .ConditionalWhere(() => !_request.Criteria.Types.IsNullOrEmpty(),
                        timeoff => _request.Criteria.Types.Contains(timeoff.Type))
                    .ConditionalWhere(() => !_request.Criteria.Ranges.IsNullOrEmpty(),
                        timeoff => _request.Criteria.Ranges.Contains(timeoff.Range))
                    .ConditionalWhere(() => !_request.Criteria.UserIds.IsNullOrEmpty(),
                        timeoff => _request.Criteria.UserIds.Contains(timeoff.UserId))
                    .ConditionalWhere(() => !_request.Criteria.Statuses.IsNullOrEmpty(),
                        timeoff => _request.Criteria.Statuses.Contains(timeoff.Status))
                    ;

                TotalCount = timeoffs.Count();

                timeoffs = timeoffs
                    .ConditionalInclude(() => _request.Criteria.IncludeHistory,
                        timeoff => timeoff.TimeoffApprovalHistories)
                    .OrderBy(timeoff => timeoff.DateFrom)
                    .ApplyPaging(_request.Paging);

                if (_request.Criteria.IncludeHistory)
                {
                    timeoffs = timeoffs
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timeoff, TimeoffApprovalHistory>(
                            SortOrder.Ascending,
                            entity => entity.TimeoffApprovalHistories,
                            property => property.ApprovedOn));
                }

                return timeoffs;
            });
        }
    }
}
