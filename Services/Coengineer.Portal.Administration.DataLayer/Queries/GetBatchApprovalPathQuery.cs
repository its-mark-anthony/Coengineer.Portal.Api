using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetBatchApprovalPathQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly IEnumerable<Guid> _approvalPathIds;
        private readonly AdministrationDbContext _context;

        public GetBatchApprovalPathQuery(
            AdministrationDbContext context,
            IEnumerable<Guid> approvalPathIds)
        {
            _approvalPathIds = approvalPathIds;
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.ApprovalPaths
                    .Where(approvalPath => _approvalPathIds.Contains(approvalPath.Id))
                    .AsNoTracking();

                TotalCount = query.Count();

                return query;
            });
        }
    }
}
