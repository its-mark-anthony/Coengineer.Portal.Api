using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetDepartmentsQuery : DbQueryBase<Department, DepartmentsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetDepartmentsQuery(
            AdministrationDbContext context, 
            Request<DepartmentsCriteria> request)
            : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Department>> PerformQueryAsync()
        {
            var query = _context.Departments
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    module => module.Id == Criteria.Id.Value);

            return await Task.Run(() => query);
        }
    }
}
