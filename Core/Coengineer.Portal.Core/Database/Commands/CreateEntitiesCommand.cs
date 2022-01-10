using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.Core
{
    public class CreateEntitiesCommand<TEntity> : DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        private readonly IEnumerable<TEntity> _payload;
        private readonly DbContextBase _context;

        public CreateEntitiesCommand(
            DbContextBase context,
            params TEntity[] payload)
        {
            _payload = payload;
            _context = context;
        }

        protected async override Task<Result<IQueryable<TEntity>>> PerformCommandAsync()
        {
            var entityTable = _context.Set<TEntity>();

            await entityTable.AddRangeAsync(_payload);
            var saveStatus = await _context.SaveChangesAsync();
            if (saveStatus < 0)
            {
                var errorMessage = Resource.GetString(CoreResource.CreateEntityError);
                return Result<IQueryable<TEntity>>.Error(errorMessage);
            }
            _context.DetachEntitiesFromContext();

            return Result<IQueryable<TEntity>>.Success(_payload.AsQueryable(), _payload.Count());
        }
    }
}
