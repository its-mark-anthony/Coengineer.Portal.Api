using System;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserProjectQuery :
        IDbQuery2<UserProjectDto, UserProjectCriteria>
    { }

    public class UserProjectQuery :
        DbQueryBase2<UserProjectDto, UserProjectCriteria>,
        IUserProjectQuery
    {
        private readonly IMapper _mapper;

        public UserProjectQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<UserProjectDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.UserProjects
                .Include(userProject => userProject.User)
                .Include(userProject => userProject.Project)
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    entity => entity.ProjectId.Equals(_criteria.ProjectId))
                .AsNoTracking();

            return query.Select(user => new UserProjectDto
            {
                Id = user.Id,
                User = _mapper.Map<UserDto>(user.User),
                ProjectId = user.ProjectId,
                Project = ProjectMapping.MapToProjectDto(user.Project),
            });
        }
    }

    public class UserProjectCriteria : BaseFilterCriteria
    {
        public Guid? UserId { get; set; }

        public Guid? ProjectId { get; set; }
    }
}
