using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModulesQuery : DbQueryCollectionBase<Module>
    {
        private readonly ModulesCriteria _criteria;
        private readonly AdministrationDbContext _context;

        public GetModulesQuery(AdministrationDbContext context, ModulesCriteria criteria)
        {
            _criteria = criteria;
            _context = context;
        }

        protected override async Task<IQueryable<Module>> PerformQueryAsync()
        {
            return await Task.Run(() => {
                var query = _context.Modules
                    .ConditionalWhere(() => _criteria.Code.HasValue,
                        module => module.Code == _criteria.Code.Value);

                return query;
            });
        }
    }
}
