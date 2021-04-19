using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProjectManagersQuery : DbQueryBase<ProjectManager, ProjectManagersCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetProjectManagersQuery(
            AdministrationDbContext context,
            DbRequest<ProjectManagersCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ProjectManager>> PerformQueryAsync()
        {
            var query = _context.ProjectManagers
                .ConditionalInclude(() => Criteria.IncludeUser,
                    projectManager => projectManager.User)
                .ConditionalInclude(() => Criteria.IncludeUserProjectManagers,
                    projectManager => projectManager.UserProjectManagers)

                .ConditionalWhere(() => Criteria.Id.HasValue,
                    projectManager => projectManager.Id == Criteria.Id.Value)
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    projectManager => Criteria.Ids.Contains(projectManager.Id))
                .ConditionalWhere(() => Criteria.UserId.HasValue,
                    projectManager => projectManager.UserId == Criteria.UserId.Value);

            return await Task.Run(() => query);
        }
    }
}
