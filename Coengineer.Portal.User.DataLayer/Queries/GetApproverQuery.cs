using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.User.DataLayer
{
    public class GetApproverQuery : DbQueryBase<Approver>
    {
        private readonly Guid _payloadId;
        private readonly UsersDbContext _context;

        public GetApproverQuery(Guid payloadId, UsersDbContext context)
        {
            _payloadId = payloadId;
            _context = context;
        }

        protected async override Task<Approver> PerformQueryAsync()
        {
            return await _context.Approvers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(approver => !approver.IsDeleted && approver.Id == _payloadId);
        }
    }
}
