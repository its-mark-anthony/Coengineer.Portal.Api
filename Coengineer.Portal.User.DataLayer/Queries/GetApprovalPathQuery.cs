using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApprovalPathQuery : DbQueryBase<ApprovalPath>
    {
        private readonly Guid _payloadId;
        private readonly UsersDbContext _context;

        public GetApprovalPathQuery(Guid payloadId, UsersDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<ApprovalPath> PerformQueryAsync()
        {
            return await _context.ApprovalPaths
                    .AsNoTracking()
                    .FirstOrDefaultAsync(approvalPath => !approvalPath.IsDeleted && approvalPath.Id == _payloadId);
        }
    }
}
