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

                var chainQueryResult = RequestQueryChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(GetType(),resultQuery, TotalCount));
                return DbResult<IEnumerable<TEntity>>.Success(chainQueryResult.Data.ToList(), chainQueryResult.TotalCount);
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
        /// Filters all the entities in asynchornous process using the actual context from DB
        /// </summary>
        /// <param name="databaseContext">Database context where to query the data from</param>
        /// <param name="dbRequest">Database request for filtering results</param>
        /// <returns>Returns the filter result</returns>
        protected async Task<IQueryable<TEntity>> FilterEntitiesAsync(DbContextBase databaseContext, DbRequest dbRequest)
        {
            var query = databaseContext.Set<TEntity>()
                .AsQueryable()
                .ApplyFiltering(dbRequest?.FilterQuery);

            // Set the total count before pagination
            TotalCount = query.Count();

            query = query.ApplyPaging(dbRequest?.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }

        /// <summary>
        /// Filters all the entities in asynchornous process using the exiting query to be extended
        /// </summary>
        /// <param name="existingQuery">Existing query where to filter</param>
        /// <param name="dbRequest">Database request for filtering results</param>
        /// <returns>Returns the filter result</returns>
        protected async Task<IQueryable<TEntity>> FilterEntitiesAsync(IQueryable<TEntity> existingQuery, DbRequest dbRequest)
        {
            var query = existingQuery.ApplyFiltering(dbRequest?.FilterQuery);

            // Set the total count before pagination
            TotalCount = query.Count();

            query = query.ApplyPaging(dbRequest?.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }
    }
}
