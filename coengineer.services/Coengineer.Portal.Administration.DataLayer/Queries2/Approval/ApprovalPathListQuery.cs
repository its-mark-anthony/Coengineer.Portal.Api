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
                .ConditionalInclude(() => _criteria.IncludeApprovalPathItems,
                    approvalPath => approvalPath.ApprovalPathItems,
                    item => item.Approver,
                    item => item.User)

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
                var userModuleQuery = context.UserModuleApprovalPaths
                    .AsNoTracking()
                    .Include(entity => entity.Module)
                    .Where(entity => entity.Module.Code == _criteria.EntityType.Value)
                    .ConditionalWhere(() => _criteria.UserId.HasValue,
                        entity => entity.UserId == _criteria.UserId.Value)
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

            if (_criteria.IncludeApprovalPathItems)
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

            return query
                .Select(entity => ApprovalPathMapping.MapToApprovalPathDetailsDto(entity));
        }
    }

    public class ApprovalPathListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType? EntityType { get; set; }

        public Guid? UserId { get; set; }

        public bool IncludeApprovalPathItems { get; set; }
    }
}
