using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalHistoryListQuery :
        IDbQuery2<ApprovalHistoryDto, ApprovalHistoryListCriteria>
    { }

    public class ApprovalHistoryListQuery :
        DbQueryBase2<ApprovalHistoryDto, ApprovalHistoryListCriteria>,
        IApprovalHistoryListQuery
    {

        public ApprovalHistoryListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ApprovalHistoryDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ApprovalHistories.AsNoTracking()
                .Include(history => history.ApprovalStatuses)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    history => history.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => _criteria.TargetEntityType.HasValue,
                    history => history.TargetEntityType.Equals(_criteria.TargetEntityType.Value))
                .WherePropertyExists(_criteria.EntityIds,
                    (source => source.EntityId, targetId => targetId))
                .WherePropertyExists(_criteria.UserIds,
                    (source => source.UserId, targetId => targetId))
                .WherePropertyExists(_criteria.EntityReferenceIds,
                    (source => source.EntityReferenceId, targetId => targetId));

            if (_criteria.LatestHistoryOnly)
            {
                var orderedQuery = query
                    .OrderByDescending(entity => entity.CreatedOn);

                query = orderedQuery
                    .Where(source => !orderedQuery.Any(target =>
                        source.EntityId == target.EntityId &&
                        source.BatchNumber <= target.BatchNumber &&
                        source.CreatedOn < target.CreatedOn))
                    .WherePropertyExists(_criteria.EntityStatuses,
                        (source => source.EntityStatus, targetStatus => targetStatus));
            }
            else
            {
                query = query
                    .OrderByDescending(entity => entity.CreatedOn);
            }

            return query
                .Select(entity => ApprovalHistoryMapping.MapToApproverHistoryDto(entity));
        }
    }

    public class ApprovalHistoryListCriteria : BaseFilterCriteria
    {
        public Guid? EntityId { get; set; }
        public EntityType? TargetEntityType { get; set; }
        public bool LatestHistoryOnly { get; set; }
        public IEnumerable<Guid> EntityIds { get; set; }
        public IEnumerable<Guid> UserIds { get; set; }
        public IEnumerable<Guid> EntityReferenceIds { get; set; }
        public IEnumerable<ApprovalStatus> EntityStatuses { get; set; }
    }
}
