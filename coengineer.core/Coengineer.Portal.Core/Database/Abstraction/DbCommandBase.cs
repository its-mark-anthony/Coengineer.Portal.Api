using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use DbCommandBase2 instead.")]
    public abstract class DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        public async virtual Task<Result<IQueryable<TEntity>>> ExecuteAsync()
        {
            try
            {
                return await PerformCommandAsync();
            }
            catch (DatabaseAccessException exception)
            {
                return Result<IQueryable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return Result<IQueryable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract Task<Result<IQueryable<TEntity>>> PerformCommandAsync();
    }
}
