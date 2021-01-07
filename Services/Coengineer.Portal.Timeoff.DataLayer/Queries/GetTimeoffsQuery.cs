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
        private readonly ApprovalPathSummaryListDto _approvalSummaries;

        public GetTimeoffsQuery(
            TimeoffDbContext context,
            DbRequest<TimeoffsCriteria> request,
            ApprovalPathSummaryListDto approvalSummaries = null)
        {
            _context = context;
            _request = request ?? new DbRequest<TimeoffsCriteria>();
            _approvalSummaries = approvalSummaries;
        }

        protected override async Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            var timeoffs = _context.Timeoffs
                .ConditionalInclude(() => _request.Criteria.IncludeHistory,
                    timeoff => timeoff.TimeoffApprovalHistories)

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
                .ConditionalWhere(() => _request.Criteria.MinimumDate.HasValue
                        && _request.Criteria.MaximumDate.HasValue
                        && _request.Criteria.NotId.HasValue,
                    timeoff => !timeoff.Id.Equals(_request.Criteria.NotId.Value)
                        && ((timeoff.DateFrom >= _request.Criteria.MinimumDate.Value
                            && timeoff.DateFrom <= _request.Criteria.MaximumDate.Value)
                        || (timeoff.DateTo >= _request.Criteria.MinimumDate.Value
                            && timeoff.DateTo <= _request.Criteria.MaximumDate.Value)))
                .ConditionalWhere(() => _request.Criteria.ApproverId.HasValue && _request.Criteria.IncludeHistory,
                    timeoff => timeoff.TimeoffApprovalHistories
                        .Any(history => history.ApproverId.Equals(_request.Criteria.ApproverId.Value)));

            if (_request.Criteria.SortTimeoff)
            {
                timeoffs = timeoffs
                    .OrderBy(timeoff => timeoff.DateFrom)
                    .ApplyPaging(_request.Paging);
            }

            if (_request.Criteria.SortHistory)
            {
                timeoffs = timeoffs
                    .IncludeOrderByCollection(
                        new OrderByCollection<Timeoff, TimeoffApprovalHistory>(
                            SortOrder.Ascending,
                            entity => entity.TimeoffApprovalHistories,
                            property => property.ApprovedOn));
            }

            if (_approvalSummaries != null)
            {
                var summaryTimeoffs = _context.Timeoffs.Where(timesheet => false).AsNoTracking();
                foreach (var summary in _approvalSummaries.ApprovalPathSummaries)
                {
                    var subQuery = timeoffs
                        .Where(timesheet => timesheet.Status == ApprovalStatus.WaitingForApproval
                            && timesheet.ApprovalSequenceNumber == summary.ApprovalOrderNumber
                            && summary.UserIds.Contains(timesheet.UserId))
                        .AsNoTracking();

                    summaryTimeoffs = summaryTimeoffs.Union(subQuery);
                }
                timeoffs = summaryTimeoffs;
            }

            return await FilterEntitiesAsync(timeoffs, _request);
        }
    }
}
