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
    public interface IUserModuleApprovalPathQuery :
        IDbQuery2<UserModuleApprovalPathDto, UserModuleApprovalPathCriteria>
    { }

    public class UserModuleApprovalPathQuery :
        DbQueryBase2<UserModuleApprovalPathDto, UserModuleApprovalPathCriteria>,
        IUserModuleApprovalPathQuery
    {
        private readonly IMapper _mapper;

        public UserModuleApprovalPathQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<UserModuleApprovalPathDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.UserModuleApprovalPaths
                .Include(entity => entity.User)
                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    userApprovalPath => userApprovalPath.Id.Equals(_criteria.Id))

                .ConditionalWhere(() => _criteria.ModuleId.HasValue,
                    userApprovalPath => userApprovalPath.ModuleId.Equals(_criteria.ModuleId))
                .ConditionalWhere(() => _criteria.EntityType.HasValue,
                    userApprovalPath => userApprovalPath.Module.Code == _criteria.EntityType)

                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    userApprovalPath => userApprovalPath.UserId.Equals(_criteria.UserId))

                .ConditionalWhere(() => !_criteria.ApprovalPathIds.IsNullOrEmpty(),
                    userApprovalPath => _criteria.ApprovalPathIds.Contains(userApprovalPath.ApprovalPathId))
                .AsNoTracking();

            return query.Select(path => new UserModuleApprovalPathDto
            {
                Id = path.Id,
                ApprovalPath = _mapper.Map<ApprovalPathDetailsDto>(path.ApprovalPath),
                Module = ModuleMapping.MapToModuleDto(path.Module),
                User = _mapper.Map<UserDto>(path.User),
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

        public EntityType? EntityType { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}
