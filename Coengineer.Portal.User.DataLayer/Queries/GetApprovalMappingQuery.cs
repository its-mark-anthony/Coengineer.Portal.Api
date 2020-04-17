using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApprovalMappingQuery : DbQueryBase<ApprovalMapping>
    {
        private readonly Guid _payloadId;
        private readonly UsersDbContext _context;

        public GetApprovalMappingQuery(Guid payloadId, UsersDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<ApprovalMapping> PerformQueryAsync()
        {
            return await _context.ApprovalMappings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(approvalMapping => !approvalMapping.IsDeleted && approvalMapping.Id == _payloadId);
        }
    }
}
