using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public class GetEntityQuery<TEntity> : DbQueryBase<TEntity>
        where TEntity : DbEntityBase, new()
    {
        private readonly Guid _entityId;
        private readonly DbContextBase _context;

        public GetEntityQuery(DbContextBase context, Guid entityId)
        {
            _context = context;
            _entityId = entityId;
        }

        protected async override Task<TEntity> PerformQueryAsync()
        {
            var entityTable = _context.Set<TEntity>();

            return await entityTable
                    .AsNoTracking()
                    .FirstOrDefaultAsync(entity => entity.Id == _entityId);
        }
    }
}
