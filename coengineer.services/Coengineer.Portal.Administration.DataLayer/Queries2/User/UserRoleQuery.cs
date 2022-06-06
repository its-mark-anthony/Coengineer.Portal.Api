using System;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserRoleQuery :
        IDbQuery2<UserRoleDto, UserRoleCriteria>
    { }

    public class UserRoleQuery :
        DbQueryBase2<UserRoleDto, UserRoleCriteria>,
        IUserRoleQuery
    {

        private readonly IMapper _mapper;

        public UserRoleQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<UserRoleDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.UserRoles
                .Include(userRole => userRole.Role)
                .Include(userRole => userRole.User)
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .ConditionalWhere(() => _criteria.RoleId.HasValue,
                    entity => entity.RoleId.Equals(_criteria.RoleId))
                .AsNoTracking();


            return query.Select(userRole => new UserRoleDto
            {
                Id = userRole.Id,
                CreatedOn = userRole.CreatedOn,
                CreatorId = userRole.CreatorId,
                CreatedBy = userRole.CreatedBy,
                User = _mapper.Map<UserDto>(userRole.User),
                Role = _mapper.Map<RoleDto>(userRole.Role),
            });
        }
    }

    public class UserRoleCriteria : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? RoleId { get; set; }
    }
}
