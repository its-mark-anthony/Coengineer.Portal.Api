using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IApprovalPathListQuery :
        IDbQuery2<ApprovalPathDetailsDto, ApprovalPathListCriteria>
    { }

    public class ApprovalPathListQuery :
        DbQueryBase2<ApprovalPathDetailsDto, ApprovalPathListCriteria>,
        IApprovalPathListQuery
    {

        public ApprovalPathListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ApprovalPathDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ApprovalPaths
                .AsNoTracking()
                .Include(approvalPath => approvalPath.ApprovalPathItems
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.ApprovalOrderNumber))
                .ThenInclude(item => item.Approver)
                        .ThenInclude(item => item.User)
                .Include(approvalPath => approvalPath.ApprovalPathItems
                    .Where(item => item.IsActive)
                    .OrderBy(item => item.ApprovalOrderNumber))
                .ThenInclude(entity => entity.ApprovalPathItemStatuses)

                .ConditionalWhere(() => _criteria.Id.HasValue,
                    approvalPath => approvalPath.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    approvalPath => _criteria.Ids.Contains(approvalPath.Id))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(_criteria.Name) ||
                    !string.IsNullOrWhiteSpace(_criteria.Description),
                    (_criteria.Name, entity => entity.Name),
                    (_criteria.Description, entity => entity.Description));

            if (_criteria.EntityType.HasValue)
            {
                var approvalPathIds = context.EntityModuleApprovalPaths
                    .AsNoTracking()
                    .Where(entity => entity.TargetEntityType == _criteria.EntityType.Value)
                    .ConditionalWhere(() => _criteria.UserId.HasValue,
                        entity => entity.EntityId == _criteria.UserId.Value)
                    .Select(entity => entity.ApprovalPathId);

                query = query.Where(entity => approvalPathIds.Contains(entity.Id));
            }

            return query
                .OrderByDescending(entity => entity.CreatedOn)
                .Select(entity => ApprovalPathMapping.MapToApprovalPathDetailsDto(entity));
        }
    }

    public class ApprovalPathListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType? EntityType { get; set; }

        public Guid? UserId { get; set; }
    }
}
