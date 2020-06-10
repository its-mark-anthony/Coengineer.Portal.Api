using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathItemByApproverIdQuery : DbQueryBase<ApprovalPathItem>
    {
        private readonly Guid _approverId;
        private readonly AdministrationDbContext _context;

        public GetApprovalPathItemByApproverIdQuery(AdministrationDbContext context, Guid approverId)
        {
            _approverId = approverId;
            _context = context;
        }

        protected async override Task<ApprovalPathItem> PerformQueryAsync()
        {
            return await _context.ApprovalPathItems
                    .FirstOrDefaultAsync(approvalPathItem =>
                        approvalPathItem.ApproverId == _approverId);
        }
    }
}
