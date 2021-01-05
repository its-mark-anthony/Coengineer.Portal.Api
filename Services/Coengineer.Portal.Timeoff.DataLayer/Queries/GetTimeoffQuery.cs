using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffQuery : DbQueryBase<Timeoff>
    {
        private readonly TimeoffDbContext _context;
        private readonly DbRequest<TimeoffsCriteria> _request;

        public GetTimeoffQuery(TimeoffDbContext context, DbRequest<TimeoffsCriteria> request)
        {
            _request = request;
            _context = context;
        }

        protected override async Task<Timeoff> PerformQueryAsync()
        {
            var timeoff = await _context.Timeoffs
                .Include(timeoff => timeoff.TimeoffApprovalHistories)
                .AsNoTracking()
                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    timeoff => timeoff.Id.Equals(_request.Criteria.Id.Value))
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    timeoff => timeoff.UserId.Equals(_request.Criteria.UserId.Value))
                .ConditionalWhere(() => _request.Criteria.DateFrom.HasValue
                        && _request.Criteria.DateTo.HasValue,
                    timeoff => timeoff.DateFrom >= _request.Criteria.DateFrom.Value
                        && timeoff.DateTo <= _request.Criteria.DateTo.Value)
                .ConditionalWhere(() => _request.Criteria.MinimumDate.HasValue
                        && _request.Criteria.MaximumDate.HasValue
                        && _request.Criteria.NotId.HasValue,
                    timeoff => !timeoff.Id.Equals(_request.Criteria.NotId.Value)
                        && ((timeoff.DateFrom >= _request.Criteria.MinimumDate.Value
                            && timeoff.DateFrom <= _request.Criteria.MaximumDate.Value)
                        || (timeoff.DateTo >= _request.Criteria.MinimumDate.Value
                            && timeoff.DateTo <= _request.Criteria.MaximumDate.Value)))
                .FirstOrDefaultAsync();
            if (timeoff == null) return timeoff;

            timeoff.TimeoffApprovalHistories = timeoff.TimeoffApprovalHistories
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TimeoffApprovalHistory>(
                        SortOrder.Ascending,
                        property => property.ApprovedOn));

            return timeoff;
        }
    }
}
