using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProjectManagersQuery : DbQueryCollectionBase<ProjectManager>
    {
        private readonly DbRequest<ProjectManagersCriteria> _request;
        private readonly AdministrationDbContext _context;

        public GetProjectManagersQuery(
            AdministrationDbContext context,
            DbRequest<ProjectManagersCriteria> request)
        {
            _request = request;
            _context = context;
        }

        protected async override Task<IQueryable<ProjectManager>> PerformQueryAsync()
        {
            var query = _context.ProjectManagers
                .ConditionalInclude(() => _request.Criteria.IncludeUser,
                    projectManager => projectManager.User)
                .ConditionalInclude(() => _request.Criteria.IncludeUserProjectManagers,
                    projectManager => projectManager.UserProjectManagers)

                .ConditionalWhere(() => _request.Criteria.Id.HasValue,
                    projectManager => projectManager.Id == _request.Criteria.Id.Value)
                .ConditionalWhere(() => _request.Criteria.UserId.HasValue,
                    projectManager => projectManager.UserId == _request.Criteria.UserId.Value);
            
            query = await FilterEntitiesAsync(query, _request);

            return query;
        }
    }
}
