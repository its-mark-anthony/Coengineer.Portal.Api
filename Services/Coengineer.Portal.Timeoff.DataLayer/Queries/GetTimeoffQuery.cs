using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffQuery : DbQueryBase<Timeoff>
    {
        private readonly Guid _id;
        private readonly TimeoffDbContext _context;

        public GetTimeoffQuery(Guid id, TimeoffDbContext context)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<Timeoff> PerformQueryAsync()
        {
            var data = await _context.Timeoffs
                .Include(timeoff => timeoff.TimeoffApprovalHistories)
                .AsNoTracking()
                .FirstOrDefaultAsync(timeoff => timeoff.Id.Equals(_id));

            data.TimeoffApprovalHistories = data.TimeoffApprovalHistories
                .OrderBy(history => history.ApprovedOn)
                .ToHashSet();

            return data;
        }
    }
}
