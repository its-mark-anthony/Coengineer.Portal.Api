using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class QueryableExtensions
    {

        /// <summary>
        /// Applies the paging on the query
        /// </summary>
        /// <typeparam name="TEntity">Entity type</typeparam>
        /// <param name="query">Existing Query Parameters</param>
        /// <param name="paging">Paging to be applied</param>
        /// <returns>Paged data records</returns>
        public static IQueryable<TEntity> ApplyPaging<TEntity>(this IQueryable<TEntity> query, IPaging paging)
        {
            if (Equals(paging, null)) return query;

            return paging.Page < 1 ?
                query.AsQueryable() :
                query.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize);
        }

        /// <summary>
        /// Applies the dynamic filtering on the query
        /// </summary>
        /// <typeparam name="TEntity">Entity type</typeparam>
        /// <param name="query">Existing Query Parameters</param>
        /// <param name="filterQuery">Filter query</param>
        /// <returns>Filtered data records</returns>
        public static IQueryable<TEntity> ApplyFiltering<TEntity>(this IQueryable<TEntity> query, string filterQuery)
        {
            if (string.IsNullOrWhiteSpace(filterQuery)) return query;

            var entityType = typeof(TEntity);
            var queryItems = filterQuery.DeserializeEntity<Dictionary<string, Dictionary<string, dynamic>[]>>();
            if (Equals(queryItems, null)) return query.AsQueryable();

            Expression<Func<TEntity, bool>> whereClause = default;
            foreach (var queryItem in queryItems)
            {
                var queryItemKey = queryItem.Key;
                var queryItemValues = queryItem.Value;

                var deserializedObjects = new List<KeyValuePair<string, dynamic>>();
                Array.ForEach(queryItemValues, queryItem =>
                {
                    foreach (var item in queryItem)
                    {
                        deserializedObjects.Add(new KeyValuePair<string, dynamic>(item.Key, item.Value));
                    }
                });

                var builtExpression = ExpressionManager<TEntity>
                        .InitializeFactories()
                        .GetExpressionOperator(queryItemKey, deserializedObjects)
                        .BuildExpression();

                whereClause = Equals(whereClause, null) ?
                    builtExpression :
                    whereClause.AndAlso(builtExpression);
            }

            return Equals(whereClause, null) ?
                query.AsQueryable() :
                query.Where(whereClause).AsQueryable();
        }
    }
}
