using System.Threading.Tasks;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Core
{
    public class DeleteEntityCommand<TEntity> : DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        private readonly TEntity _payload;
        private readonly DbContextBase _context;

        public DeleteEntityCommand(DbContextBase context, TEntity payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<TEntity>> PerformCommandAsync()
        {
            var entityTable = _context.Set<TEntity>();

            var creationResult = entityTable.Remove(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
            {
                // TODO(apascual): Change the error message here and define for common implementation
                var errorMessage = Resource.GetString(AdministrationResource.UserDeletionError);
                return DbResult<TEntity>.Error(errorMessage);
            }

            return DbResult<TEntity>.Success(creationResult.Entity, 1);
        }

        /// <summary>
        /// deprecated
        /// </summary>
        /// <returns></returns>
        protected override bool ValidatePayload()
        {
            return true;
        }
    }
}
