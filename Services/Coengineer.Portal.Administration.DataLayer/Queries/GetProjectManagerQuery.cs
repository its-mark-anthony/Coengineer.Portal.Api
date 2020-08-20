using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetProjectManagerQuery : DbQueryBase<ProjectManager>
    {
        private readonly ProjectManagerCriteria _criteria;
        private readonly AdministrationDbContext _context;

        public GetProjectManagerQuery(
            AdministrationDbContext context,
            ProjectManagerCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected async override Task<ProjectManager> PerformQueryAsync()
        {
            var query = await _context.ProjectManagers
                .Include(projectManager => projectManager.User)
                .Include(projectManager => projectManager.UserProjectManagers)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    projectManager => projectManager.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    projectManager => projectManager.UserId.Equals(_criteria.UserId.Value))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return query;
        }
    }
}
