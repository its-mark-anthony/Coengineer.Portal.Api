using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbCommandCollectionBase<TEntity>
        where TEntity : class, new()
    {
        public async virtual Task<Result<IEnumerable<TEntity>>> ExecuteAsync()
        {
            try
            {
                return await PerformCommandAsync();
            }
            catch (DatabaseAccessException exception)
            {
                return Result<IEnumerable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return Result<IEnumerable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract Task<Result<IEnumerable<TEntity>>> PerformCommandAsync();
    }
}
