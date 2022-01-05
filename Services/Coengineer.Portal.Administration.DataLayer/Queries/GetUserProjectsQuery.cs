using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserProjectsQuery : DbQueryBase<UserProject, UserProjectsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUserProjectsQuery(
            AdministrationDbContext context, 
            Request<UserProjectsCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<UserProject>> PerformQueryAsync()
        {
            var query = _context.UserProjects
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(Criteria.UserId))
                .ConditionalWhere(() => Criteria.ProjectId.HasValue,
                    entity => entity.ProjectId.Equals(Criteria.ProjectId))

                .ConditionalInclude(() => Criteria.IncludeUser,
                    userProject => userProject.User)

                .AsNoTracking();

            // Project dependency of this one
            // should be obtained from API gateway 
            // because it is a separate microservice
            return await Task.Run(() => query);
        }
    }
}
