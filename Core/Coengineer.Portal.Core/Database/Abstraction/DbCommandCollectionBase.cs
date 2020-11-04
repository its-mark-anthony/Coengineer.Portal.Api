using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbCommandCollectionBase<TEntity>
        where TEntity : class, new()
    {
        public async virtual Task<DbResult<IEnumerable<TEntity>>> ExecuteAsync()
        {
            try
            {
                return await PerformCommandAsync();
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<IEnumerable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<IEnumerable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract Task<DbResult<IEnumerable<TEntity>>> PerformCommandAsync();
    }
}
