using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalHistoriesQuery : DbQueryBase<ApprovalHistory, ApprovalHistoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalHistoriesQuery(
            AdministrationDbContext context,
            Request<ApprovalHistoriesCriteria> dbRequest)
                : base(context.UserContext, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    history => history.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => Criteria.TargetEntityType.HasValue,
                    history => history.TargetEntityType.Equals(Criteria.TargetEntityType.Value))
                .WherePropertyExists(Criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId))
                .WherePropertyExists(Criteria.UserIds,
                    (source => source.UserId, targetId => targetId))
                .WherePropertyExists(Criteria.EntityReferenceIds,
                    (source => source.EntityReferenceId, targetId => targetId));

            if (Criteria.LatestHistoryOnly)
            {
                var orderedQuery = query
                    .OrderByDescending(entity => entity.CreatedOn);

                query = orderedQuery
                    .Where(source => !orderedQuery.Any(target =>
                        source.EntityId == target.EntityId &&
                        source.BatchNumber <= target.BatchNumber &&
                        source.CreatedOn < target.CreatedOn))
                    .WherePropertyExists(Criteria.EntityStatuses,
                        (source => source.EntityStatus, targetStatus => targetStatus));
            }
            else
            {
                query = query
                    .OrderByDescending(entity => entity.CreatedOn);
            }

            return await Task.Run(() => query);
        }
    }
}
