using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathOfUserQuery : DbQueryBase<ApprovalPath>
    {
        private readonly Guid _userId;
        private readonly Guid _moduleId;
        private readonly AdministrationDbContext _context;

        public GetApprovalPathOfUserQuery(
            AdministrationDbContext context,
            Guid userId,
            Guid moduleId)
        {
            _userId = userId;
            _moduleId = moduleId;
            _context = context;
        }

        protected override async Task<ApprovalPath> PerformQueryAsync()
        {
            var userApprovalPath = await _context.UserModuleApprovalPaths
                .FirstOrDefaultAsync(approvalPath =>
                    approvalPath.UserId == _userId
                    && approvalPath.ModuleId == _moduleId);
            if (userApprovalPath == null)
                return null;

            var query = await _context.ApprovalPaths
                .Include(approvalPath => approvalPath.ApprovalPathItems)
                .ThenInclude(approvalpathItem => approvalpathItem.Approver)
                .ThenInclude(approver => approver.User)
                .FirstOrDefaultAsync(approvalPath => approvalPath.Id == userApprovalPath.ApprovalPathId);

            query.ApprovalPathItems = query.ApprovalPathItems
                .AsQueryable()
                .ToOrderedHashset(pathItem => pathItem.ApprovalOrderNumber);

            return query;
        }
    }
}
