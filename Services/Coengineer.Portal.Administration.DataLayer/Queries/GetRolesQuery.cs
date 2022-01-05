using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetRolesQuery : DbQueryBase<Role, RolesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetRolesQuery(
            AdministrationDbContext context, 
            Request<RolesCriteria> request)
            : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Role>> PerformQueryAsync()
        {
            var query = _context.Roles
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    role => role.Id.Equals(Criteria.Id))
                .ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Name) ||
                    !string.IsNullOrWhiteSpace(Criteria.Description),
                    (Criteria.Name, role => role.Name),
                    (Criteria.Description, role => role.Description));
                //.ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Name),
                //    (Criteria.Name, role => role.Name))
                //.ConditionalWhereContains(() => !string.IsNullOrWhiteSpace(Criteria.Description),
                //    (Criteria.Description, role => role.Description))
                //.WherePropertyContains(
                //    (Criteria.Description, role => role.Description));

            return await Task.Run(() => query);
        }
    }
}
