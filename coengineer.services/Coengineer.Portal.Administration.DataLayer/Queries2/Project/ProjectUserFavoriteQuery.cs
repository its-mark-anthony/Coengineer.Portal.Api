using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IProjectUserFavoriteQuery :
        IDbQuery2<ProjectUserFavoriteDto, ProjectUserFavoriteQueryFilter>
    { }

    public class ProjectUserFavoriteQuery :
        DbQueryBase2<ProjectUserFavoriteDto, ProjectUserFavoriteQueryFilter>,
        IProjectUserFavoriteQuery
    {

        public ProjectUserFavoriteQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<ProjectUserFavoriteDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.ProjectUserFavorites.AsNoTracking()
                .Include(entity => entity.Project)
                .Include(entity => entity.User)
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId == _criteria.UserId);

            return query
                .Select(entity => new ProjectUserFavoriteDto
                {
                    Id = entity.Id,
                    UserId = entity.UserId,
                    ProjectId = entity.ProjectId,
                });
        }
    }

    public class ProjectUserFavoriteQueryFilter
    {
        public Guid? UserId { get; set; }
    }
}
