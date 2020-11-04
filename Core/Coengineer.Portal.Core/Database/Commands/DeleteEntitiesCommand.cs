using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Core
{
    public class DeleteEntitiesCommand<TEntity> : DbCommandCollectionBase<TEntity>
        where TEntity : class, new()
    {
        private readonly IEnumerable<TEntity> _payload;
        private readonly DbContextBase _context;

        public DeleteEntitiesCommand(DbContextBase context, params TEntity[] payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<IEnumerable<TEntity>>> PerformCommandAsync()
        {
            var entityTable = _context.Set<TEntity>();

            entityTable.RemoveRange(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
            {
                // TODO(apascual): Change the error message here and define for common implementation
                var errorMessage = Resource.GetString(AdministrationResource.UserDeletionError);
                return DbResult<IEnumerable<TEntity>>.Error(errorMessage);
            }

            return DbResult<IEnumerable<TEntity>>.Success(_payload, _payload.Count());
        }
    }
}
