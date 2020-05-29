using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApproverQuery : DbQueryBase<Approver>
    {
        private readonly bool _includeRelated;
        private readonly Guid _payloadId;
        private readonly AdministrationDbContext _context;

        public GetApproverQuery(AdministrationDbContext context, Guid payloadId, bool includeRelated = true)
        {
            _payloadId = payloadId;
            _context = context;
            _includeRelated = includeRelated;
        }

        protected async override Task<Approver> PerformQueryAsync()
        {
            if (_includeRelated)
                return await _context.Approvers
                        .Include(approver => approver.User)
                        .Include(approver => approver.ApprovalPath)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(approver => approver.Id == _payloadId);
            else
                return await _context.Approvers
                        .AsNoTracking()
                        .FirstOrDefaultAsync(approver => approver.Id == _payloadId);
        }
    }
}
