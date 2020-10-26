using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffQuery : DbQueryBase<Timeoff>
    {
        private readonly TimeoffCriteria _criteria;
        private readonly TimeoffDbContext _context;

        public GetTimeoffQuery(TimeoffDbContext context, TimeoffCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected override async Task<Timeoff> PerformQueryAsync()
        {
            var timeoff = await _context.Timeoffs
                .Include(timeoff => timeoff.TimeoffApprovalHistories)
                .AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    timeoff => timeoff.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    timeoff => timeoff.UserId.Equals(_criteria.UserId.Value))
                .ConditionalWhere(() => _criteria.DateFrom.HasValue && _criteria.DateTo.HasValue,
                    timeoff => timeoff.DateFrom >= _criteria.DateFrom.Value && timeoff.DateTo <= _criteria.DateTo.Value)
                .ConditionalWhere(() => _criteria.MinimumDate.HasValue && _criteria.MaximumDate.HasValue && _criteria.NotId.HasValue,
                    timeoff => !timeoff.Id.Equals(_criteria.NotId.Value)
                        && ((timeoff.DateFrom >= _criteria.MinimumDate.Value && timeoff.DateFrom <= _criteria.MaximumDate.Value)
                        || (timeoff.DateTo >= _criteria.MinimumDate.Value && timeoff.DateTo <= _criteria.MaximumDate.Value)))
                .FirstOrDefaultAsync();
            if (timeoff == null) return timeoff;

            timeoff.TimeoffApprovalHistories = timeoff.TimeoffApprovalHistories
                .AsQueryable()
                .ToOrderedHashset(history => history.ApprovedOn);

            return timeoff;
        }
    }
}
