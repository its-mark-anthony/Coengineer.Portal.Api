using Coengineer.Portal.Shared;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbQueryBase<TEntity>
        where TEntity : class, new()
    {
        public virtual async Task<DbResult<TEntity>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                return DbResult<TEntity>.Success(resultQuery, 1);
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

        protected abstract Task<TEntity> PerformQueryAsync();
    }
}
