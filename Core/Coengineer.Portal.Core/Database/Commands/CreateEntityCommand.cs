using System.Threading.Tasks;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Core
{
    public class CreateEntityCommand<TEntity> : DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        private readonly TEntity _payload;
        private readonly DbContextBase _context;

        public CreateEntityCommand(DbContextBase context, TEntity payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<DbResult<TEntity>> PerformCommandAsync()
        {
            var entityTable = _context.Set<TEntity>();

            var creationResult = await entityTable.AddAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
            {
                // TODO(apascual): Change the error message here and define for common implementation
                var errorMessage = Resource.GetString(AdministrationResource.UserCreationError);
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
