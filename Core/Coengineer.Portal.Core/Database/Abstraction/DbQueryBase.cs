using System;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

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

                //TODO: Revert this back when admin role is done
                //var chainQueryResult = RequestQueryChain<TEntity>.CreateInstance()
                //    .ProcessRequestQuery(new RequestQueryInfo<TEntity>(resultQuery, 1));
                //return DbResult<TEntity>.Success(chainQueryResult.Data, chainQueryResult.TotalCount);
                return DbResult<TEntity>.Success(resultQuery, resultQuery == null ? 0 : 1);
                //TODO: END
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
