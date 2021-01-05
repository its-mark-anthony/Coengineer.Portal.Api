using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserProjectsQuery : DbQueryCollectionBase<UserProject>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<UserProjectsCriteria> _request;

        public GetUserProjectsQuery(
            AdministrationDbContext context, 
            DbRequest<UserProjectsCriteria> request)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<UserProject>> PerformQueryAsync()
        {
            var query = _context.UserProjects
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_request.Criteria.UserId))
                .ConditionalWhere(() => _request.Criteria.ProjectId.HasValue,
                    entity => entity.ProjectId.Equals(_request.Criteria.ProjectId))

                .ConditionalInclude(() => _request.Criteria.IncludeUser,
                    userProject => userProject.User)

                .AsNoTracking();

            query = await FilterEntitiesAsync(query, _request);

            // Project dependency of this one
            // should be obtained from API gateway 
            // because it is a separate microservice
            return query;
        }
    }
}
