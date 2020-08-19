using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUserProjectByCriteriaQuery : DbQueryBase<UserProject>
    {
        private readonly AdministrationDbContext _context;
        private readonly UserProjectCriteria _criteria;

        public GetUserProjectByCriteriaQuery(AdministrationDbContext context, UserProjectCriteria criteria)
        {
            _context = context;
            _criteria = criteria;
        }

        protected async override Task<UserProject> PerformQueryAsync()
        {
            var query = await _context.UserProjects
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .ConditionalWhere(() => _criteria.ProjectId.HasValue,
                    entity => entity.ProjectId.Equals(_criteria.ProjectId))
                .Include(userProject => userProject.User)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            // Project dependency of this one
            // should be obtained from API gateway 
            // because it is a separate microservice
            return query;
        }
    }
}
