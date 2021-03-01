using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use DbQueryBase2 instead.")]
    public abstract class DbQueryCollectionBase<TEntity>
        where TEntity : class, new()
    {
        protected int TotalCount { get; set; } = 0;

        public virtual async Task<DbResult<IEnumerable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                return DbResult<IEnumerable<TEntity>>.Success(resultQuery, TotalCount);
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
        protected async Task<IQueryable<TEntity>> FilterEntitiesAsync<TCriteria>(
            DbContextBase databaseContext,
            DbRequest<TCriteria> dbRequest)
            where TCriteria : ISearchCriteria
        {
            var entityQuery = databaseContext.Set<TEntity>().AsQueryable();
            return await FilterEntitiesAsync(entityQuery, dbRequest);
        }

        /// <summary>
        /// Filters all the entities in asynchornous process using the exiting query to be extended
        /// </summary>
        /// <param name="existingQuery">Existing query where to filter</param>
        /// <param name="dbRequest">Database request for filtering results</param>
        /// <returns>Returns the filter result</returns>
        protected async Task<IQueryable<TEntity>> FilterEntitiesAsync<TCriteria>(
            IQueryable<TEntity> existingQuery, 
            DbRequest<TCriteria> dbRequest)
            where TCriteria : ISearchCriteria
        {
            var filteredQuery = RequestQueryChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(GetType(), existingQuery, TotalCount)).Data
                    .ApplyFiltering(dbRequest.Criteria.Keyword);

            TotalCount = filteredQuery.Count();
            var query = filteredQuery.ApplyPaging(dbRequest?.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }
    }
}
