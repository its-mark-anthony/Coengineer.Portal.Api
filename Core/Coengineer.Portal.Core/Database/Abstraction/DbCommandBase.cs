using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbCommandBase<TEntity>
        where TEntity : class, new()
    {
        public async virtual Task<DbResult<TEntity>> ExecuteAsync()
        {
            try
            {
                if (!ValidatePayload())
                    return DbResult<TEntity>.Error(string.Empty, CommandStatus.ValidationFailed);

                return await PerformCommandAsync();
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<TEntity>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<TEntity>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract bool ValidatePayload();
        protected abstract Task<DbResult<TEntity>> PerformCommandAsync();
    }
}
