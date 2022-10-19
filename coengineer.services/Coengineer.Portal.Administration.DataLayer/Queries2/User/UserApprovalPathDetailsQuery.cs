using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserApprovalPathDetailsQuery :
        IDbQuery2<ApprovalPathDetailsDto, UserApprovalPathDetailsCriteria>
    { }

    public class UserApprovalPathDetailsQuery :
        DbQueryBase2<ApprovalPathDetailsDto, UserApprovalPathDetailsCriteria>,
        IUserApprovalPathDetailsQuery
    {
        private readonly IMapper _mapper;

        public UserApprovalPathDetailsQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<ApprovalPathDetailsDto> BuildQuery()
        {
            var context = DbContext as AdministrationDbContext;
            var userModuleApprovalPath = context.EntityModuleApprovalPaths
                .FirstOrDefault(userModulePath => userModulePath.EntityId == _criteria.UserId &&
                                                  userModulePath.EntityType == EntityType.User &&
                                                  userModulePath.TargetEntityType == _criteria.TargetEntityType);

            if (userModuleApprovalPath == null)
                return new List<ApprovalPathDetailsDto>().AsQueryable();

            var query = context.ApprovalPaths
                .Include(approvalPath => approvalPath.ApprovalPathItems)
                    .ThenInclude(item => item.Approver)
                        .ThenInclude(item => item.User)
                .Where(approvalPath => userModuleApprovalPath.ApprovalPathId == approvalPath.Id)
                .AsNoTracking();

            return query
                .AsEnumerable()
                .Select(path => new ApprovalPathDetailsDto
                {
                    Id = path.Id,
                    Name = path.Name,
                    Description = path.Description,
                    CreatedOn = path.CreatedOn,
                    CreatorId = path.CreatorId,
                    CreatedBy = path.CreatedBy,
                    ApprovalPathItems = _mapper.Map<List<ApprovalPathItemDto>>(
                        path.ApprovalPathItems
                        .Where(pathItem => pathItem.IsActive)
                        .OrderBy(pathItem => pathItem.ApprovalOrderNumber)
                        .ToHashSet())
                })
                .AsQueryable();
        }
    }

    public class UserApprovalPathDetailsCriteria : BaseFilterCriteria
    {
        public Guid UserId { get; set; }

        public EntityType TargetEntityType { get; set; }
    }
}
