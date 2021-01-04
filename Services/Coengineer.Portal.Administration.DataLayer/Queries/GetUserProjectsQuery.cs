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
        private readonly UserProjectsCriteria _criteria;

        public GetUserProjectsQuery(
            AdministrationDbContext context, 
            DbRequest<UserProjectsCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria;
        }

        protected async override Task<IQueryable<UserProject>> PerformQueryAsync()
        {
            var query = _context.UserProjects
                .ConditionalWhere(() => _criteria.UserId.HasValue,
                    entity => entity.UserId.Equals(_criteria.UserId))
                .Include(userProject => userProject.User);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
