using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    [BypassSecurityChain]
    public class GetApproverByUserIdQuery : DbQueryBase<Approver>
    {
        private readonly Guid _userId;
        private readonly AdministrationDbContext _context;

        public GetApproverByUserIdQuery(AdministrationDbContext context, Guid userId)
        {
            _userId = userId;
            _context = context;
        }

        protected async override Task<Approver> PerformQueryAsync()
        {
            return await _context.Approvers
                .FirstOrDefaultAsync(approvers => approvers.UserId == _userId);
        }
    }
}
