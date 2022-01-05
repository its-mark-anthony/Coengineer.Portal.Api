using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class GetEntitiesQuery<TEntity, TCriteria> : DbQueryBase<TEntity, TCriteria>
        where TEntity : DbEntityIdBase, new()
        where TCriteria : class, ISearchCriteria
    {
        private readonly DbContextBase _context;

        public GetEntitiesQuery(
            DbContextBase context,
            Request<TCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<TEntity>> PerformQueryAsync()
        {
            var entityTable = _context.Set<TEntity>()
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .AsQueryable();
            return await Task.Run(() => entityTable);
        }
    }
}
