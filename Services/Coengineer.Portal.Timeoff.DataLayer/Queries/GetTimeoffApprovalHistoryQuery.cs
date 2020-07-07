using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffApprovalHistoryQuery : DbQueryBase<TimeoffApprovalHistory>
    {
        private readonly Guid _id;
        private readonly TimeoffDbContext _context;

        public GetTimeoffApprovalHistoryQuery(
            TimeoffDbContext context,
            Guid id)
        {
            _id = id;
            _context = context;
        }

        protected override async Task<TimeoffApprovalHistory> PerformQueryAsync()
        {
            return await _context.TimeoffApprovalHistories
                .AsNoTracking()
                .FirstOrDefaultAsync(history => history.Id.Equals(_id));
        }
    }
}
