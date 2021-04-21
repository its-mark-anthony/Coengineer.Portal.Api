using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        public async virtual Task<Result<TEntity>> ExecuteAsync()
        {
            try
            {
                return await PerformCommandAsync();
            }
            catch (DatabaseAccessException exception)
            {
                return Result<TEntity>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return Result<TEntity>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract Task<Result<TEntity>> PerformCommandAsync();
    }
}
