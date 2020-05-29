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
                var authorizeUserQuery = PerformUserAuthorization(resultQuery);
                var authorizeCompanyQuery = PerformCompanyAuthorization(authorizeUserQuery);

                return DbResult<IEnumerable<TEntity>>.Success(authorizeUserQuery.ToList(), TotalCount);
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

        /// <summary>
        /// Performs User Authorization and filtering
        /// </summary>
        /// <param name="queryEntities">Entity Queries to be dispatched</param>
        /// <returns>Returns the filtered by user entities</returns>
        private IQueryable<TEntity> PerformUserAuthorization(IQueryable<TEntity> queryEntities)
        {
            if (Equals(queryEntities, null)) return queryEntities;

            var authorizeUserType = typeof(TEntity).GetInterface(nameof(IDbEntityAuthorizeUser));
            if (Equals(authorizeUserType, null)) return queryEntities;

            // Populate the expression objects to be queried
            var userContext = UserContext.GetInstance();
            var expressionRawObjects = new List<KeyValuePair<string, object>>
            {
                KeyValuePair.Create<string, object>(nameof(userContext.AuthorizeUserId), userContext.AuthorizeUserId)
            };
            return PerformQueryByExpression(queryEntities, expressionRawObjects);
        }

        /// <summary>
        /// Performs Company Authorization and filtering
        /// </summary>
        /// <param name="queryEntities">Entity Queries to be dispatched</param>
        /// <returns>Returns the filtered by company entities</returns>
        private IQueryable<TEntity> PerformCompanyAuthorization(IQueryable<TEntity> queryEntities)
        {
            if (Equals(queryEntities, null)) return queryEntities;

            var authorizeCompanyType = typeof(TEntity).GetInterface(nameof(IDbEntityAuthorizeCompany));
            if (Equals(authorizeCompanyType, null)) return queryEntities;

            // Populate the expression objects to be queried
            var userContext = UserContext.GetInstance();
            var expressionRawObjects = new List<KeyValuePair<string, object>>
            {
                KeyValuePair.Create<string, object>(nameof(userContext.AuthorizeCompanyId), userContext.AuthorizeCompanyId)
            };
            return PerformQueryByExpression(queryEntities, expressionRawObjects);
        }

        /// <summary>
        /// Creates an expression based on its raw objects and Performs the query
        /// </summary>
        /// <param name="queryEntities">Entity Queries to be dispatched</param>
        /// <param name="rawObjects">Rawobject to compare on the expression</param>
        /// <returns>Returns the expression query objects</returns>
        private IQueryable<TEntity> PerformQueryByExpression(
            IQueryable<TEntity> queryEntities, 
            List<KeyValuePair<string, object>> rawObjects)
        {
            if (Equals(queryEntities, null)) return queryEntities;

            // Query items to be removed from the query
            var notEqualExpression = ExpressionManager<TEntity>
                .InitializeFactories()
                .GetExpressionOperator(ExpressionConstants.NotEqualsOperator, rawObjects)
                .BuildExpression();
            var removedEntitiesCount = queryEntities.Where(notEqualExpression).Count();
            TotalCount -= removedEntitiesCount;

            // Apply filtering by user
            var equalExpression = ExpressionManager<TEntity>
                .InitializeFactories()
                .GetExpressionOperator(ExpressionConstants.EqualsOperator, rawObjects)
                .BuildExpression();
            return queryEntities.Where(equalExpression);
        }
    }
}
