using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public class GetEntitiesQuery<TEntity> : DbQueryCollectionBase<TEntity>
        where TEntity : DbEntityBase, new()
    {
        private readonly DbRequest _request;
        private readonly DbContextBase _context;

        public GetEntitiesQuery(DbContextBase context, DbRequest request)
        {
            _context = context;
            _request = request ?? new DbRequest();
        }

        protected async override Task<IQueryable<TEntity>> PerformQueryAsync()
        {
            return await FilterEntitiesAsync(_context, _request);
        }
    }
}
