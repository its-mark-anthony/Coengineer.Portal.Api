using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathItemsQuery : DbQueryBase<ApprovalPathItem, ApprovalPathItemsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalPathItemsQuery(
            AdministrationDbContext context,
            DbRequest<ApprovalPathItemsCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPathItem>> PerformQueryAsync()
        {
            var query = _context.ApprovalPathItems
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => Criteria.ApproverId.HasValue,
                    entity => entity.ApproverId.Equals(Criteria.ApproverId))
                .ConditionalWhere(() => Criteria.ApprovalPathId.HasValue,
                    entity => entity.ApprovalPathId.Equals(Criteria.ApprovalPathId))

                .ConditionalInclude(() => Criteria.IncludeApprover && !Criteria.IncludeUser,
                    entity => entity.Approver)
                .ConditionalInclude(() => Criteria.IncludeApprover && Criteria.IncludeUser,
                    entity => entity.Approver, data => data.User);

            if (Criteria.SortByOrderNo)
            {
                query = query.IncludeOrderByCollection(
                    new OrderByCollection<ApprovalPathItem>(
                        SortOrder.Ascending, 
                        entity => entity.ApprovalOrderNumber));
            }

            return await Task.Run(() => query);
        }
    }
}
