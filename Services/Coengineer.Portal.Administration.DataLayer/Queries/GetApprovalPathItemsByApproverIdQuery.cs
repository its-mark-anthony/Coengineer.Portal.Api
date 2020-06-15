using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathItemsByApproverIdQuery : DbQueryCollectionBase<ApprovalPathItem>
    {
        private readonly Guid _approverId;
        private readonly AdministrationDbContext _context;

        public GetApprovalPathItemsByApproverIdQuery(AdministrationDbContext context, Guid approverId)
        {
            _approverId = approverId;
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPathItem>> PerformQueryAsync()
        {
            return await Task.Run(() =>
            {
                var query = _context.ApprovalPathItems
                    .Where(approvalPathItem => approvalPathItem.ApproverId == _approverId)
                    .AsNoTracking();

                TotalCount = query.Count();

                return query;
            });
        }
    }
}
