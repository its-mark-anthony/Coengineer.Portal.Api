using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetModulesQuery : DbQueryCollectionBase<Module>
    {
        private readonly ModulesCriteria _criteria;
        private readonly DbRequest<ModulesCriteria> _request;
        private readonly AdministrationDbContext _context;

        public GetModulesQuery(AdministrationDbContext context, DbRequest<ModulesCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = request?.Criteria ?? new ModulesCriteria();
        }

        protected override async Task<IQueryable<Module>> PerformQueryAsync()
        {
            var query = _context.Modules
                .ConditionalWhere(() => _criteria.Code.HasValue,
                    module => module.Code == _criteria.Code.Value);

            return await FilterEntitiesAsync(query, _request);
        }
    }
}
