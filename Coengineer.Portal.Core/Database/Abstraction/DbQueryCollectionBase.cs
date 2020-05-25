using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Core
{
    public abstract class DbQueryCollectionBase<TEntity>
        where TEntity : class, new()
    {
        protected int TotalCount { get; set; } = 0;

        public virtual async Task<DbResult<IEnumerable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                return DbResult<IEnumerable<TEntity>>.Success(resultQuery.ToList(), TotalCount);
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

        protected abstract Task<IQueryable<TEntity>> PerformQueryAsync();
    }
}
