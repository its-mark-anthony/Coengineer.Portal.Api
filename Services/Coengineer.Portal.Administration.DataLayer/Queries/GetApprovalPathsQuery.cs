using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryCollectionBase<ApprovalPath>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ApprovalPathsCriteria> _dbRequest;
        private readonly ApprovalPathsCriteria _criteria;

        public GetApprovalPathsQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalPathsCriteria> dbRequest = null)
        {
            _context = context;
            _dbRequest = dbRequest;
            _criteria = _dbRequest?.Criteria ?? new ApprovalPathsCriteria();
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            var query = _context.ApprovalPaths
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    approvalPath => approvalPath.Id.Equals(_criteria.Id))

                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems && !_criteria.IncludeApprovalPathItems,
                    approvalPath => approvalPath.ApprovalPathItems)
                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems && _criteria.IncludeUser,
                    approvalPath => approvalPath.ApprovalPathItems, item => item.Approver, item => item.User);

            if (_criteria.SortApprovalItems && _criteria.IncludeApprovalPathItems)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<ApprovalPath, ApprovalPathItem>(
                        SortOrder.Ascending,
                        entity => entity.ApprovalPathItems,
                        item => item.ApprovalOrderNumber));
            }

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
