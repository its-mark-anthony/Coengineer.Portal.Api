using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryBase<ApprovalPath, ApprovalPathsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalPathsQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalPathsCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            var query = _context.ApprovalPaths
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    approvalPath => approvalPath.Id.Equals(Criteria.Id))

                .ConditionalInclude(() => Criteria.IncludeApprovalPathItems && !Criteria.IncludeApprovalPathItems,
                    approvalPath => approvalPath.ApprovalPathItems)
                .ConditionalInclude(() => Criteria.IncludeApprovalPathItems && Criteria.IncludeUser,
                    approvalPath => approvalPath.ApprovalPathItems, item => item.Approver, item => item.User);

            if (Criteria.SortApprovalItems && Criteria.IncludeApprovalPathItems)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<ApprovalPath, ApprovalPathItem>(
                        SortOrder.Ascending,
                        entity => entity.ApprovalPathItems,
                        item => item.ApprovalOrderNumber));
            }

            return await Task.Run(() => query);
        }
    }
}
