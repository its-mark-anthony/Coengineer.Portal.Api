using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathItemsQuery : DbQueryCollectionBase<ApprovalPathItem>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<ApprovalPathItemsCriteria> _dbRequest;
        private readonly ApprovalPathItemsCriteria _criteria;

        public GetApprovalPathItemsQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalPathItemsCriteria> dbRequest = null)
        {
            _context = context;
            _dbRequest = dbRequest;
            _criteria = _dbRequest?.Criteria ?? new ApprovalPathItemsCriteria();
        }

        protected async override Task<IQueryable<ApprovalPathItem>> PerformQueryAsync()
        {
            var query = _context.ApprovalPathItems
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.ApproverId.HasValue,
                    entity => entity.ApproverId.Equals(_criteria.ApproverId))
                .ConditionalWhere(() => _criteria.ApprovalPathId.HasValue,
                    entity => entity.ApprovalPathId.Equals(_criteria.ApprovalPathId))

                .ConditionalInclude(() => _criteria.IncludeApprover && !_criteria.IncludeUser,
                    entity => entity.Approver)
                .ConditionalInclude(() => _criteria.IncludeApprover && _criteria.IncludeUser,
                    entity => entity.Approver, data => data.User);

            if (_criteria.SortByOrderNo)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<ApprovalPathItem>(
                        SortOrder.Ascending, 
                        entity => entity.ApprovalOrderNumber));
            }

            return await FilterEntitiesAsync(query, _dbRequest);
        }
    }
}
