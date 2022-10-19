using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IEntityModuleApprovalPathListQuery :
        IDbQuery2<EntityModuleApprovalPathDto, EntityModuleApprovalPathListCriteria>
    { }

    public class EntityModuleApprovalPathListQuery :
        DbQueryBase2<EntityModuleApprovalPathDto, EntityModuleApprovalPathListCriteria>,
        IEntityModuleApprovalPathListQuery
    {

        public EntityModuleApprovalPathListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<EntityModuleApprovalPathDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.EntityModuleApprovalPaths
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                   approvalPath => approvalPath.Id.Equals(_criteria.Id))

                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    approvalPath => approvalPath.EntityType == _criteria.EntityType)

                .ConditionalWhere(() => _criteria.TargetEntityType.HasValue,
                    approvalPath => approvalPath.TargetEntityType == _criteria.TargetEntityType)

                .ConditionalWhere(() => _criteria.EntityId.HasValue,
                    approvalPath => approvalPath.EntityId.Equals(_criteria.EntityId))

                .ConditionalWhere(() => !_criteria.ApprovalPathIds.IsNullOrEmpty(),
                    approvalPath => _criteria.ApprovalPathIds.Contains(approvalPath.ApprovalPathId))
                .AsNoTracking();


            return query
                .Select(entity => EntityModuleApprovalPathMapping.MapToEntityModuleApprovalPathDto(entity));
        }
    }

    public class EntityModuleApprovalPathListCriteria : BaseFilterCriteria
    {
        public IEnumerable<Guid> ApprovalPathIds { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public EntityType? TargetEntityType { get; set; }
    }
}
