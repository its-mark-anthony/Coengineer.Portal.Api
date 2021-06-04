using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    [Obsolete("Use GetApprovalHistoriesQuery2 instead, and the associated service is ApprovalService")]
    public class GetApprovalHistoriesQuery : DbQueryBase<ApprovalHistory, ApprovalHistoriesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalHistoriesQuery(
            AdministrationDbContext context,
            Request<ApprovalHistoriesCriteria> dbRequest = null)
                : base(dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalHistory>> PerformQueryAsync()
        {
            var query = _context.ApprovalHistories
                .ConditionalWhere(() => Criteria.ModuleCode.HasValue,
                    history => history.ModuleCode.Equals(Criteria.ModuleCode.Value))
                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    history => history.EntityId.Equals(Criteria.EntityId.Value))
                .ConditionalWhere(() => Criteria.ApproverId.HasValue,
                    history => history.ApproverId.Equals(Criteria.ApproverId.Value))
                .ConditionalWhere(() => !Criteria.EntityIds.IsNullOrEmpty(),
                    history => Criteria.EntityIds.Contains(history.EntityId))
                .ConditionalWhere(() => !Criteria.ApproverIds.IsNullOrEmpty(),
                    history => history.ApproverId.HasValue && Criteria.ApproverIds.Contains(history.ApproverId.Value))
                .ConditionalWhere(() => !Criteria.UserIds.IsNullOrEmpty(),
                    history => Criteria.UserIds.Contains(history.UserId));

            query = query.
                IncludeOrderByCollection(
                    new OrderByCollection<ApprovalHistory>(
                        SortOrder.Descending,
                        property => property.ApprovedOn));

            if (Criteria.LatestBatchOnly)
            {
                var maxBatchItems = query
                    .GroupBy(history => history.EntityId)
                    .Select(groupedHistory => new
                    {
                        EntityId = groupedHistory.Key,
                        LatestBatch = groupedHistory.Max(history => history.BatchNumber)
                    });

                Expression<Func<ApprovalHistory, bool>> mergedExpression = default;
                foreach (var entityBatch in maxBatchItems)
                {
                    var parameter = Expression.Parameter(typeof(ApprovalHistory), "history");
                    var entityIdExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(ApprovalHistory.EntityId)),
                        Expression.Constant(entityBatch.EntityId, typeof(Guid)));
                    var barchNumberExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(ApprovalHistory.BatchNumber)),
                        Expression.Constant(entityBatch.LatestBatch, typeof(int)));

                    var lambdaExpression = Expression.Lambda<Func<ApprovalHistory, bool>>(entityIdExpression, parameter)
                        .AndAlso(Expression.Lambda<Func<ApprovalHistory, bool>>(barchNumberExpression, parameter));

                    mergedExpression = Equals(mergedExpression, null) ?
                        lambdaExpression : mergedExpression.OrElse(lambdaExpression);
                }
                query = mergedExpression != null ? query.Where(mergedExpression) : query;
            }
            else if (Criteria.LatestHistoryOnly)
            {
                var lastestHistory = query
                    .OrderBy(history => history.ApprovedOn)
                    .GroupBy(history => history.EntityId)
                    .Select(groupedHistory => new
                    {
                        EntityId = groupedHistory.Key,
                        ApprovedOn = groupedHistory.Max(history => history.ApprovedOn)
                    });

                Expression<Func<ApprovalHistory, bool>> mergedExpression = default;
                foreach (var entityBatch in lastestHistory)
                {
                    var parameter = Expression.Parameter(typeof(ApprovalHistory), "history");
                    var entityIdExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(ApprovalHistory.EntityId)),
                        Expression.Constant(entityBatch.EntityId, typeof(Guid)));
                    var barchNumberExpression = Expression.Equal(
                        Expression.Property(parameter, nameof(ApprovalHistory.ApprovedOn)),
                        Expression.Constant(entityBatch.ApprovedOn, typeof(NodaTime.Instant)));

                    var lambdaExpression = Expression.Lambda<Func<ApprovalHistory, bool>>(entityIdExpression, parameter)
                        .AndAlso(Expression.Lambda<Func<ApprovalHistory, bool>>(barchNumberExpression, parameter));

                    mergedExpression = Equals(mergedExpression, null) ?
                        lambdaExpression : mergedExpression.OrElse(lambdaExpression);
                }

                query = mergedExpression != null ? query.Where(mergedExpression) : query;
            }

            query = query
                .ConditionalWhere(() => Criteria.EntityStatus.HasValue,
                    history => history.EntityStatus.Equals(Criteria.EntityStatus.Value))
                .ConditionalWhere(() => !Criteria.EntityStatuses.IsNullOrEmpty(),
                    history => Criteria.EntityStatuses.Contains(history.EntityStatus))
                .ConditionalWhere(() => !Criteria.ActionStatuses.IsNullOrEmpty(),
                    history => Criteria.ActionStatuses.Contains(history.ActionStatus));

            return await Task.Run(() => query);
         }
    }

    public class LatestHistoryEntity
    {
        public Guid EntityId { get; set; }

        public int BatchNumber { get; set; }
    }
}
