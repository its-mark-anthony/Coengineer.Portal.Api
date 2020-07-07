using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    [BypassSecurityChain]
    public class GetTimeoffAdminQuery : DbQueryBase<Timeoff>
    {
        private readonly Guid _id;
        private readonly TimeoffDbContext _context;

        public GetTimeoffAdminQuery(
            TimeoffDbContext context,
            Guid id)
        {
            _context = context;
            _id = id;
        }

        protected override async Task<Timeoff> PerformQueryAsync()
        {
            var timeoff = await _context.Timeoffs
                .Include(timeoff => timeoff.TimeoffApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timeoff => timeoff.Id.Equals(_id));
            if (timeoff == null) return timeoff;

            timeoff.TimeoffApprovalHistories = timeoff.TimeoffApprovalHistories
                .AsQueryable()
                .ToOrderedHashset(history => history.ApprovedOn);

            return timeoff;
        }
    }
}
