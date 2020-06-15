using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class GetTimeoffApprovalQueueQuery : DbQueryCollectionBase<Timeoff>
    {
        private readonly ApprovalPathSummaryDto _payload;
        private readonly TimeoffDbContext _context;

        public GetTimeoffApprovalQueueQuery(TimeoffDbContext context, ApprovalPathSummaryDto payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<IQueryable<Timeoff>> PerformQueryAsync()
        {
            return await Task.Run(()
                => _context.Timeoffs
                    .Where(a => _payload.UserIds.Contains(a.UserId) && a.ApprovalSequenceNumber == _payload.ApprovalOrderNumber)
                    .AsNoTracking());
        }
    }
}
