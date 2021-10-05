using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalPathsQuery : DbQueryBase<ApprovalPath, ApprovalPathsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalPathsQuery(
            AdministrationDbContext context,
            Request<ApprovalPathsCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalPath>> PerformQueryAsync()
        {
            var query = _context.ApprovalPaths
                .ConditionalInclude(() => Criteria.IncludeApprovalPathItems,
                    approvalPath => approvalPath.ApprovalPathItems, item => item.Approver, item => item.User)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    approvalPath => approvalPath.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    approvalPath => Criteria.Ids.Contains(approvalPath.Id))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Name) ||
                    !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.Name, entity => entity.Name),
                    (Criteria.Description, entity => entity.Description));
                 //.ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Description),
                 //   (Criteria.Description, entity => entity.Description));

            if (Criteria.EntityType.HasValue)
            {
                var userModuleQuery = _context.UserModuleApprovalPaths
                    .Include(entity => entity.Module)
                    .Where(entity => entity.Module.Code == Criteria.EntityType.Value)
                    .ConditionalWhere(() => Criteria.UserId.HasValue,
                        entity => entity.UserId == Criteria.UserId.Value)
                    .AsEnumerable();

                if (!userModuleQuery.IsNullOrEmpty())
                {
                    query = query
                        .WherePropertyExists(userModuleQuery, 
                            (source => source.Id, target => target.ApprovalPathId));
                }
                else
                {
                    query = query.Where(approvalPath => false);
                }
            }

            if (Criteria.IncludeApprovalPathItems)
            {
                query = query
                    .AsEnumerable()
                    .Select(approvalPath => {
                        if (approvalPath.ApprovalPathItems.IsNullOrEmpty())
                            return approvalPath;

                        approvalPath.ApprovalPathItems = approvalPath.ApprovalPathItems
                            .Where(pathItem => pathItem.IsActive)
                            .ToHashSet();

                        return approvalPath;
                    })
                    .AsQueryable();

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
