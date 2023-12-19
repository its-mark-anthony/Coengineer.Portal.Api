using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserApprovalPathDetailsQuery :
        IDbQuery2<ApprovalPathDetailsDto, UserApprovalPathDetailsCriteria>
    { }

    public class UserApprovalPathDetailsQuery :
        DbQueryBase2<ApprovalPathDetailsDto, UserApprovalPathDetailsCriteria>,
        IUserApprovalPathDetailsQuery
    {
        public UserApprovalPathDetailsQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { }

        protected override IQueryable<ApprovalPathDetailsDto> BuildQuery()
        {
            var context = DbContext as AdministrationDbContext;
            var userModuleApprovalPath = context.EntityModuleApprovalPaths
                .Where(userModulePath => userModulePath.EntityId == _criteria.UserId &&
                                                  userModulePath.EntityType == EntityType.User &&
                                                  userModulePath.TargetEntityType == _criteria.TargetEntityType)
                .AsNoTracking();

            var approvalPathIds = userModuleApprovalPath
                .Select(userModulePath => userModulePath.ApprovalPathId)
                .Distinct();

            var query = context.ApprovalPaths
                .Include(approvalPath => approvalPath.ApprovalPathItems)
                    .ThenInclude(item => item.Approver)
                        .ThenInclude(item => item.User)
                .Where(approvalPath => approvalPathIds.Contains(approvalPath.Id))
                .AsNoTracking();

            return query
                .Select(path => new ApprovalPathDetailsDto
                {
                    Id = path.Id,
                    Name = path.Name,
                    Description = path.Description,
                    CreatedOn = path.CreatedOn,
                    CreatorId = path.CreatorId,
                    CreatedBy = path.CreatedBy,
                    ApprovalPathItems = path.ApprovalPathItems
                        .OrderBy(item => item.ApprovalOrderNumber)
                        .Select(item => new ApprovalPathItemDto
                        {
                            Id = item.Id,
                            ApprovalPathId = item.ApprovalPathId,
                            ApproverId = item.ApproverId,
                            ApprovalOrderNumber = item.ApprovalOrderNumber,
                            IsActive = item.IsActive,
                            SubStatuses = item.ApprovalPathItemStatuses
                                .OrderBy(option => option.CreatedOn)
                                .Select(option => option.SubStatus),
                        })
                });
        }
    }

    public class UserApprovalPathDetailsCriteria : BaseFilterCriteria
    {
        public Guid UserId { get; set; }

        public EntityType TargetEntityType { get; set; }
    }
}
