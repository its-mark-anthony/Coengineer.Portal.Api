using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

                //TODO: Revert this back when admin role is done
                //var chainQueryResult = RequestQueryChain<TEntity>.CreateInstance()
                //    .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(resultQuery, TotalCount));
                //return DbResult<IEnumerable<TEntity>>.Success(chainQueryResult.Data.ToList(), chainQueryResult.TotalCount);
                return DbResult<IEnumerable<TEntity>>.Success(resultQuery, TotalCount);
                //TODO: END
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

        /// <summary>
        /// Filters all the entities in asynchornous process
        /// </summary>
        /// <param name="dbRequest">Database request for filtering results</param>
        /// <returns>Returns the filter result</returns>
        protected async Task<IQueryable<TEntity>> FilterEntitiesAsync(DbContextBase databaseContext, DbRequest dbRequest)
        {
            var query = databaseContext.Set<TEntity>()
                .AsQueryable()
                .ApplyFiltering(dbRequest.FilterQuery);

            // Set the total count before pagination
            TotalCount = query.Count();

            query = query.ApplyPaging(dbRequest.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }
    }
}
