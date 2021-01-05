using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public static class QueryableExtension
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

            var queryItems = filterQuery.DeserializeEntity<List<KeyValuePair<string, object>>>();
            if (Equals(queryItems, null)) return query.AsQueryable();

            Expression<System.Func<TEntity, bool>> whereClause = default;
            whereClause = whereClause.BuildNestedQuery(queryItems.ToList());

            return Equals(whereClause, null) ?
                query.AsQueryable() :
                query.Where(whereClause).AsQueryable();
        }

        /// <summary>
        /// Includes the orderby collection to sort the items in ascending or descending order by its property
        /// </summary>
        /// <param name="query">Query to be extended</param>
        /// <param name="orderByCollection">Orderby collection details</param>
        public static IQueryable<TEntity> IncludeOrderByCollection<TEntity, TProperty>(
            this IQueryable<TEntity> query,
            OrderByCollection<TEntity, TProperty> orderByCollection)
            where TEntity : class
        {
            if (Equals(orderByCollection, null)) { return query; }

            var sortOrder = orderByCollection.SortOrder;
            query = query.AsEnumerable().Select(entity =>
            {
                var expressionBody = orderByCollection.ChildProperty.Body as MemberExpression;
                var propertyName = expressionBody.Member?.Name;
                var targetProperty = entity.GetType().GetProperty(propertyName);

                if (!Equals(targetProperty, null))
                {
                    IOrderedQueryable<TProperty> orderedQuery = null;
                    var childList = targetProperty.GetValue(entity) as IEnumerable<TProperty>;
                    if (childList.IsNullOrEmpty())
                        childList = targetProperty.GetValue(entity) as ICollection<TProperty>;

                    var childQuery = childList.AsQueryable();
                    foreach (var includeProp in orderByCollection)
                    {
                        if (includeProp == orderByCollection.First())
                        {
                            orderedQuery = sortOrder == SortOrder.Ascending ?
                                childQuery.OrderBy(includeProp) :
                                childQuery.OrderByDescending(includeProp);
                        }
                        else
                        {
                            orderedQuery = sortOrder == SortOrder.Ascending ?
                                orderedQuery.ThenBy(includeProp) :
                                orderedQuery.ThenByDescending(includeProp);
                        }
                    }
                    targetProperty.SetValue(entity, orderedQuery.ToList());
                }

                return entity;
            }).AsQueryable();

            return query;
        }

        /// <summary>
        /// Includes the orderby collection to sort the items in ascending or descending order with its own instance
        /// </summary>
        /// <param name="query">Query to be extended</param>
        /// <param name="orderByCollection">Orderby collection details</param>
        public static IQueryable<TEntity> IncludeOrderByCollection<TEntity>(
            this IQueryable<TEntity> query,
            OrderByCollection<TEntity> orderByCollection)
            where TEntity : class
        {
            if (Equals(orderByCollection, null)) { return query; }

            IOrderedQueryable<TEntity> orderedQuery = null;
            var sortOrder = orderByCollection.SortOrder;

            foreach (var includeProp in orderByCollection)
            {
                if (includeProp == orderByCollection.First())
                {
                    orderedQuery = sortOrder == SortOrder.Ascending ?
                        query.OrderBy(includeProp) :
                        query.OrderByDescending(includeProp);
                }
                else
                {
                    orderedQuery = sortOrder == SortOrder.Ascending ?
                        orderedQuery.ThenBy(includeProp) :
                        orderedQuery.ThenByDescending(includeProp);
                }
            }
            return orderedQuery.AsQueryable();
        }

        /// <summary>
        /// Orders the collection by provided properties in ascending and convert it to Hashset
        /// </summary>
        /// <param name="query">Query to be sorted and converted</param>
        /// <param name="orderProperties">Properties to be ordered by</param>
        [Obsolete("Use the IncludeOrderByCollection instead. and If not possible do the sorting in Domain Level")]
        public static HashSet<TEntity> ToOrderedHashset<TEntity, TKey>(
            this IQueryable<TEntity> query,
            params Expression<System.Func<TEntity, TKey>>[] orderProperties)
        {
            if (Equals(orderProperties, null)) { return query.ToHashSet(); }

            IOrderedQueryable<TEntity> orderedQuery = null;
            foreach (var orderProperty in orderProperties)
            {
                orderedQuery = orderProperty == orderProperties.First() ?
                    query.OrderBy(orderProperty)
                    : orderedQuery.ThenBy(orderProperty);
            }

            return orderedQuery.ToHashSet();
        }

        /// <summary>
        /// Adds the provided clause when the predicate condition is true
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="clause">Where Clause to be appended</param>
        public static IQueryable<TEntity> ConditionalWhere<TEntity>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, bool>> clause)
        {
            return predicateCondition() ? query.Where(clause) : query;
        }

        /// <summary>
        /// Adds the provided include clause when the predicate condition is true
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Include Clause to be appended</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, TProperty>> includeClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause);
        }

        /// <summary>
        /// Adds the provided single include clause when the predicate condition is true 
        /// together with its thenInclude clause
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Include Clause to be appended</param>
        /// <param name="thenClause">Then Include Clause to be appended</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TPreviousProperty, TProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, TPreviousProperty>> includeClause,
            Expression<Func<TPreviousProperty, TProperty>> thenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause).ThenInclude(thenClause);
        }

        /// <summary>
        /// Adds the provided single include clause when the predicate condition is true
        /// together with its thenInclude clauses
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Enumerable Include Clause to be appended</param>
        /// <param name="firstThenClause">First then include clause to be added</param>
        /// <param name="secondThenClause">Second then include clause to be added</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TPreviousProperty, TProperty, TNextProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, TPreviousProperty>> includeClause,
            Expression<Func<TPreviousProperty, TProperty>> firstThenClause,
            Expression<Func<TProperty, TNextProperty>> secondThenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause)
                .ThenInclude(firstThenClause)
                .ThenInclude(secondThenClause);
        }

        /// <summary>
        /// Adds the provided enumerable include clause when the predicate condition is true together with its thenInclude clause
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Enumerable Include Clause to be appended</param>
        /// <param name="thenClause">Then Include Clause to be appended</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TPreviousProperty, TProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, IEnumerable<TPreviousProperty>>> includeClause,
            Expression<Func<TPreviousProperty, TProperty>> thenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause).ThenInclude(thenClause);
        }

        /// <summary>
        /// Adds the provided enumerable include clause when the predicate condition is true
        /// together with its thenInclude clauses
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Enumerable Include Clause to be appended</param>
        /// <param name="firstThenClause">First then include clause to be added</param>
        /// <param name="secondThenClause">Second then include clause to be added</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TPreviousProperty, TProperty, TNextProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, IEnumerable<TPreviousProperty>>> includeClause,
            Expression<Func<TPreviousProperty, TProperty>> firstThenClause,
            Expression<Func<TProperty, TNextProperty>> secondThenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause)
                .ThenInclude(firstThenClause)
                .ThenInclude(secondThenClause);
        }

        /// <summary>
        /// Adds the provided enumerable include clause when the predicate condition is true
        /// together with its thenInclude clauses
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Enumerable Include Clause to be appended</param>
        /// <param name="firstThenClause">First then include clause to be added</param>
        /// <param name="secondThenClause">Second then include clause to be added</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity, TPreviousProperty, TProperty, TNextProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, IEnumerable<TPreviousProperty>>> includeClause,
            Expression<Func<TPreviousProperty, IEnumerable<TProperty>>> firstThenClause,
            Expression<Func<TProperty, TNextProperty>> secondThenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause)
                .ThenInclude(firstThenClause)
                .ThenInclude(secondThenClause);
        }

        /// <summary>
        /// Adds the provided enumerable include clause when the predicate condition is true
        /// together with its thenInclude clauses
        /// </summary>
        /// <param name="query">Query where to append the where clause</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="includeClause">Enumerable Include Clause to be appended</param>
        /// <param name="firstThenClause">First then include clause to be added</param>
        /// <param name="secondThenClause">Second then include clause to be added</param>
        public static IQueryable<TEntity> ConditionalInclude<TEntity,
                TIncludeProperty,
                TFirstThenIncludeProperty,
                TSecondThenIncludeProperty,
                TThirdThenIncludeProperty>(
            this IQueryable<TEntity> query,
            Func<bool> predicateCondition,
            Expression<Func<TEntity, IEnumerable<TIncludeProperty>>> includeClause,
            Expression<Func<TIncludeProperty, TFirstThenIncludeProperty>> firstThenClause,
            Expression<Func<TFirstThenIncludeProperty, IEnumerable<TSecondThenIncludeProperty>>> secondThenClause,
            Expression<Func<TSecondThenIncludeProperty, TThirdThenIncludeProperty>> thirdThenClause)
            where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause)
                .ThenInclude(firstThenClause)
                .ThenInclude(secondThenClause)
                .ThenInclude(thirdThenClause);
        }
    }
}
