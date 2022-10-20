using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserModuleApprovalPathQuery :
        IDbQuery2<UserModuleApprovalPathDto, UserModuleApprovalPathCriteria>
    { }

    public class UserModuleApprovalPathQuery :
        DbQueryBase2<UserModuleApprovalPathDto, UserModuleApprovalPathCriteria>,
        IUserModuleApprovalPathQuery
    {

        public UserModuleApprovalPathQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<UserModuleApprovalPathDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.EntityModuleApprovalPaths
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User)
                .Where(entity => entity.EntityType == EntityType.User)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    userApprovalPath => userApprovalPath.Id.Equals(_criteria.Id))

                .ConditionalWhere(() => _criteria.TargetEntityType.HasValue,
                    userApprovalPath => userApprovalPath.TargetEntityType == _criteria.TargetEntityType)

                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    userApprovalPath => userApprovalPath.EntityId.Equals(_criteria.UserId))

                .ConditionalWhere(() => !_criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => _criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))
                .AsNoTracking();

            return query.Select(path => new UserModuleApprovalPathDto
            {
                Id = path.Id,
                ApprovalPath = ApprovalPathMapping.MapToApprovalPathDetailsDto(path.ApprovalPath),
                User = UserMapping.MapToUserDto(context.Users.FirstOrDefault(user => user.Id == path.EntityId)),
                TargetEntityType = path.TargetEntityType,
                CreatedOn = path.CreatedOn,
                CreatorId = path.CreatorId,
                CreatedBy = path.CreatedBy,
            });
        }
    }

    public class UserModuleApprovalPathCriteria : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ModuleId { get; set; }

        public EntityType? TargetEntityType { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}
