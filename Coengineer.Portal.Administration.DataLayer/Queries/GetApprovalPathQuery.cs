using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathQuery : DbQueryBase<ApprovalPath>
    {
        private readonly Guid _payloadId;
        private readonly AdministrationDbContext _context;

        public GetApprovalPathQuery(AdministrationDbContext context, Guid payloadId)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<ApprovalPath> PerformQueryAsync()
        {
            return await _context.ApprovalPaths
                    .AsNoTracking()
                    .FirstOrDefaultAsync(approvalPath => approvalPath.Id == _payloadId);
        }
    }
}
