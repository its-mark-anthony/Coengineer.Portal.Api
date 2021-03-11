using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModulesQuery : DbQueryBase<Module, ModulesCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetModulesQuery(AdministrationDbContext context, DbRequest<ModulesCriteria> request)
            : base(request)
        {
            _context = context;
        }

        protected override async Task<IQueryable<Module>> PerformQueryAsync()
        {
            var query = _context.Modules
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    module => module.Id == Criteria.Id.Value)
                .ConditionalWhere(() => Criteria.Code.HasValue,
                    module => module.Code == Criteria.Code.Value);

            return await Task.Run(() => query);
        }
    }
}
