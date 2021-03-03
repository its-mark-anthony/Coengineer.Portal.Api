using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class GetEntitiesQuery<TEntity, TCriteria> : DbQueryBase<TEntity, TCriteria>
        where TEntity : DbEntityBase, new()
        where TCriteria : class, ISearchCriteria
    {
        private readonly DbContextBase _context;

        public GetEntitiesQuery(
            DbContextBase context,
            DbRequest<TCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<TEntity>> PerformQueryAsync()
        {
            var entityTable = _context.Set<TEntity>().AsQueryable();
            return await Task.Run(() => entityTable);
        }
    }
}
