using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathItemsQuery : DbQueryBase<ApprovalPathItem, ApprovalPathItemsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalPathItemsQuery(
            AdministrationDbContext context,
            Request<ApprovalPathItemsCriteria> dbRequest = null)
                : base(context.UserContextService, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPathItem>> PerformQueryAsync()
        {
            var query = _context.ApprovalPathItems
                .Include(entity => entity.Approver)
                    .ThenInclude(entity => entity.User)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => Criteria.ApproverId.HasValue,
                    entity => entity.ApproverId.Equals(Criteria.ApproverId))
                .ConditionalWhere(() => Criteria.ApprovalPathId.HasValue,
                    entity => entity.ApprovalPathId.Equals(Criteria.ApprovalPathId))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    entity => entity.Approver.UserId == Criteria.UserId)
                .Where(entity => entity.IsActive);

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
