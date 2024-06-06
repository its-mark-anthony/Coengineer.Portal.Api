using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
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
        /// <param name="keyword">Filter query</param>
        /// <returns>Filtered data records</returns>
        public static IQueryable<TEntity> ApplyFiltering<TEntity>(this IQueryable<TEntity> query, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return query;

            // TODO(apascual): Uncomment this if you want to enable the filtering based on Expression Builder
            //var queryItems = filterQuery.DeserializeEntity<List<KeyValuePair<string, object>>>();
            //if (Equals(queryItems, null)) return query.AsQueryable();

            //Expression<System.Func<TEntity, bool>> whereClause = default;
            //whereClause = whereClause.BuildNestedQuery(queryItems.ToList());

            // TODO(apascual): As of now it covers only the main fields of the entity
            // if you want to cover everything including the navigation property
            // you need to create an attribute that states if the element
            // is searchable, and extract the property of the object for comparison
            var entityType = typeof(TEntity);
            var filteredProperties = entityType.GetProperties()
                .Where(property => property.PropertyType == typeof(string))
                .Select(item => (keyword, item))
                .ToArray();

            return query
                .WherePropertyLike(filteredProperties)
                .AsQueryable();
        }

        /// <summary>
        /// Includes the orderby collection to sort the items in ascending or descending order by its property
        /// </summary>
        /// <param name="query">Query to be extended</param>
        /// <param name="orderByCollection">Orderby collection details</param>
        public static IQueryable<TEntity> IncludeOrderByCollection<TEntity, TPreviousProperty, TProperty>(
            this IQueryable<TEntity> query,
            OrderByCollection<TEntity, TPreviousProperty, TProperty> orderByCollection)
            where TEntity : class
        {
            if (Equals(orderByCollection, null)) { return query; }

            var sortOrder = orderByCollection.SortOrder;
            query = query.AsEnumerable().Select(entity =>
            {
                // Get the previous property information
                var expressionBody = orderByCollection.PreviousProperty.Body as MemberExpression;
                var previousPropertyName = expressionBody.Member?.Name;
                var previousProperty = entity.GetType().GetProperty(previousPropertyName);

                if (!Equals(previousProperty, null))
                {
                    var previousEntities = previousProperty.GetValue(entity) as IEnumerable<TPreviousProperty>;
                    if (previousEntities.IsNullOrEmpty())
                    {
                        previousEntities = previousProperty.GetValue(entity) as ICollection<TPreviousProperty>;
                    }

                    // Iterate through the previous property list
                    previousEntities = previousEntities.AsEnumerable().Select(previousEntity =>
                    {
                        // Get the target property information and sort them based on order
                        IOrderedQueryable<TProperty> targetOrderedQuery = null;
                        var expressionBody = orderByCollection.TargetProperty.Body as MemberExpression;
                        var targetPropertyName = expressionBody.Member?.Name;
                        var targetProperty = previousEntity.GetType().GetProperty(targetPropertyName);

                        var targetEntities = targetProperty.GetValue(previousEntity) as IEnumerable<TProperty>;
                        if (targetEntities.IsNullOrEmpty())
                        {
                            targetEntities = targetProperty.GetValue(previousEntity) as ICollection<TProperty>;
                        }
                        var targetPropertyQuery = targetEntities.AsQueryable();

                        if (!Equals(previousProperty, null))
                        {
                            foreach (var includeProp in orderByCollection)
                            {
                                if (includeProp == orderByCollection.First())
                                {
                                    targetOrderedQuery = sortOrder == SortOrder.Ascending ?
                                        targetPropertyQuery.OrderBy(includeProp) :
                                        targetPropertyQuery.OrderByDescending(includeProp);
                                }
                                else
                                {
                                    targetOrderedQuery = sortOrder == SortOrder.Ascending ?
                                        targetOrderedQuery.ThenBy(includeProp) :
                                        targetOrderedQuery.ThenByDescending(includeProp);
                                }
                            }
                            targetProperty.SetValue(previousEntity, targetOrderedQuery?.ToList());
                        }
                        return previousEntity;
                    });
                    previousProperty.SetValue(entity, previousEntities?.ToList());
                }
                return entity;
            }).AsQueryable();

            return query;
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
                    var targetPropertyValues = targetProperty.GetValue(entity) as IEnumerable<TProperty>;
                    if (targetPropertyValues.IsNullOrEmpty())
                    {
                        targetPropertyValues = targetProperty.GetValue(entity) as ICollection<TProperty>;
                    }

                    var childQuery = targetPropertyValues.AsQueryable();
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
        /// Compares the keyword against the property using LIKE operator in SQL command
        /// </summary>
        /// <param name="source">Queryable source items</param>
        /// <param name="properties">Properties to add on expression builder</param>
        public static IQueryable<TEntity> WherePropertyLike<TEntity>(
            this IQueryable<TEntity> source,
            params (string keyword, PropertyInfo propertyInfo)[] properties)
        {
            if (source == null) { return source; }

            Expression<Func<TEntity, bool>> mergedExpressions = default;
            var parameterExpression = Expression.Parameter(typeof(TEntity), "entity");
            var likeMethodInfo = typeof(NpgsqlDbFunctionsExtensions).GetMethod("ILike",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(DbFunctions), typeof(string), typeof(string) },
                null);

            foreach (var property in properties)
            {
                if (string.IsNullOrWhiteSpace(property.keyword)) continue;

                var propertyInfo = property.propertyInfo;
                if (propertyInfo == null || propertyInfo.PropertyType != typeof(string))
                {
                    throw new InvalidPropertyException(propertyInfo.Name);
                }
                var propertyExpression = Expression.Property(parameterExpression, propertyInfo.Name);
                var constantExpression = Expression.Constant($"%{property.keyword ?? string.Empty}%", typeof(string));

                var likeExpression = Expression.Call(
                    likeMethodInfo,
                    Expression.Property(null, typeof(EF), nameof(EF.Functions)),
                    propertyExpression,
                    constantExpression);

                var lambdaExpression = Expression.Lambda<Func<TEntity, bool>>(likeExpression, parameterExpression);

                mergedExpressions = Equals(mergedExpressions, null) ?
                    lambdaExpression : mergedExpressions.OrElse(lambdaExpression);
            }

            return Equals(mergedExpressions, null) ?
                source :
                source.Where(mergedExpressions);
        }

        /// <summary>
        /// Compares the keyword against the property using LIKE operator in SQL command when condition meets
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="source">Queryable source items</param>
        /// <param name="predicateCondition">Predicate condition to be checked</param>
        /// <param name="properties">Properties to add on expression builder</param>
        /// <returns></returns>
        public static IQueryable<TEntity> ConditionalWhereContains<TEntity>(
            this IQueryable<TEntity> source,
            Func<bool> predicateCondition,
            params (string keyword, Expression<Func<TEntity, string>> nameSelector)[] properties)
        {
            if (!predicateCondition()) { return source; }
            return source.WherePropertyContains(properties);
        }

        /// <summary>
        /// Compares the keyword against the property using LIKE operator in SQL command when condition meets
        /// with keyword being split by Space
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="source">Queryable source items</param>
        /// <param name="properties">Properties to add on expression builder</param>
        /// <returns></returns>
        public static IQueryable<TEntity> ConditionalWhereContains<TEntity>(
            this IQueryable<TEntity> source,
            params (Func<bool> predicateCondition, string wordToSplitBySpace,
                Expression<Func<TEntity, string>> nameSelector)[] properties)
        {
            var splittedProperty = new List<(string keyword, Expression<Func<TEntity, string>> nameSelector)>();

            var activeProperties = properties.Where(item => !string.IsNullOrEmpty(item.wordToSplitBySpace) && item.predicateCondition());
            foreach (var (predicateCondition, wordToSplitBySpace, nameSelector) in activeProperties)
            {
                wordToSplitBySpace.Split(" ", StringSplitOptions.RemoveEmptyEntries)
                    .ToList()
                    .ForEach(splitKeyword =>
                        splittedProperty.Add(new(splitKeyword, nameSelector)));
            }
            return source.WherePropertyContains(splittedProperty.ToArray());
        }

        /// <summary>
        /// Compares the keyword against the property using LIKE operator in SQL command
        /// </summary>
        /// <param name="source">Queryable source items</param>
        /// <param name="properties">Properties to add on expression builder</param>
        public static IQueryable<TEntity> WherePropertyContains<TEntity>(
            this IQueryable<TEntity> source,
            params (string keyword, Expression<Func<TEntity, string>> nameSelector)[] properties)
        {
            if (source == null) { return source; }

            Func<Expression<Func<TEntity, string>>, PropertyInfo> convertToProperty =
                delegate (Expression<Func<TEntity, string>> selector)
                {
                    var propertyBody = ((LambdaExpression)selector).Body;
                    return (PropertyInfo)((MemberExpression)propertyBody).Member;
                };

            var filteredProperties = properties
                .Where(keyword => !keyword.keyword.IsNullOrEmpty())
                .Select(property => (property.keyword, convertToProperty(property.nameSelector)))
                .ToArray();

            return source.WherePropertyLike(filteredProperties);
        }

        public static PropertyInfo ConvertExpressionToPropertyInfo<TEntity>(
            Expression<Func<TEntity, object>> expression)
        {
            if (expression.Body is MemberExpression)
            {
                return (PropertyInfo)((MemberExpression)expression.Body).Member;
            }
            else
            {
                var op = ((UnaryExpression)expression.Body).Operand;
                return (PropertyInfo)((MemberExpression)op).Member;
            }
        }

        public static IQueryable<TSource> WherePropertyExists<TSource, TTarget>(
            this IQueryable<TSource> source,
            IEnumerable<TTarget> target,
            params (Expression<Func<TSource, object>> sourceSelector,
                Expression<Func<TTarget, object>> targetSelector)[] properties)
        {
            if (source == null || target.IsNullOrEmpty()) { return source; }

            var filteredProperties = properties
                .Select(property => (ConvertExpressionToPropertyInfo(property.sourceSelector), property.targetSelector))
                .ToArray();

            Expression<Func<TSource, bool>> existsExpression = default;
            target.ToList().ForEach(targetElement =>
            {
                var expressionRawObjects = new List<KeyValuePair<string, object>>();
                foreach (var property in filteredProperties)
                {
                    expressionRawObjects.Add(KeyValuePair.Create(
                        property.Item1.Name, property.targetSelector.Compile()(targetElement)));
                }
                var andExpression = ExpressionManager<TSource>
                    .InitializeFactories()
                    .GetExpressionOperator(ExpressionConstants.AndOperator, expressionRawObjects)
                    .BuildExpression();

                existsExpression = Equals(existsExpression, null) ?
                    andExpression : existsExpression.OrElse(andExpression);
            });

            return source.Where(existsExpression);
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

        public static IQueryable<TEntity> ConditionalInclude<
            TEntity,
            TIncludeProperty,
            TThenIncludeProperty1,
            TThenIncludeProperty2,
            TThenIncludeProperty3>(
                    this IQueryable<TEntity> query,
                    Func<bool> predicateCondition,
                    Expression<Func<TEntity, TIncludeProperty>> includeClause,
                    Expression<Func<TIncludeProperty, IEnumerable<TThenIncludeProperty1>>> thenClause1,
                    Expression<Func<TThenIncludeProperty1, TThenIncludeProperty2>> thenClause2,
                    Expression<Func<TThenIncludeProperty2, TThenIncludeProperty3>> thenClause3)
                    where TEntity : class
        {
            if (!predicateCondition()) { return query; }
            return query.Include(includeClause)
                .ThenInclude(thenClause1)
                .ThenInclude(thenClause2)
                .ThenInclude(thenClause3);
        }

        /// <summary>
        /// Sorts the queryable records in ascending order.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="query">The queryable item to be sorted.</param>
        /// <param name="propertyName">The property name to be used.</param>
        /// <param name="comparer">The comparare function.</param>
        /// <returns>Sorted queryable records.</returns>
        public static IOrderedQueryable<TEntity> OrderBy<TEntity>(this IQueryable<TEntity> query,
            string propertyName, IComparer<object> comparer = null)
        {
            return ExpressionConvert.ToOrderedQueryable(query, "OrderBy", propertyName, comparer);
        }

        /// <summary>
        /// Sorts the queryable records in descending order.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="query">The queryable item to be sorted.</param>
        /// <param name="propertyName">The property name to be used.</param>
        /// <param name="comparer">The comparare function.</param>
        /// <returns>Sorted queryable records.</returns>
        public static IOrderedQueryable<TEntity> OrderByDescending<TEntity>(this IQueryable<TEntity> query,
            string propertyName, IComparer<object> comparer = null)
        {
            return ExpressionConvert.ToOrderedQueryable(query, "OrderByDescending", propertyName, comparer);
        }

        /// <summary>
        /// Applies the sorting for the query
        /// </summary>
        /// <typeparam name="TEntity">Entity type</typeparam>
        /// <param name="query">Existing Query Parameters</param>
        /// <param name="sorting">Sorting reference to be applied</param>
        /// <returns>Sorted data records</returns>
        public static IQueryable<TEntity> ApplySorting<TEntity>(this IQueryable<TEntity> query, ISorting sorting)
        {
            if (Equals(sorting, null)) return query;

            var propertyInfo = TypeDescriptor.GetProperties(typeof(TEntity)).Find(sorting.SortBy.ToPascalCase(), true);
            if (propertyInfo == null)
            {
                return query;
            }

            var sortDirection = string.IsNullOrWhiteSpace(sorting.Direction) ?
                "asc" : sorting.Direction.ToString().ToLowerInvariant();
            if (sortDirection == "asc" || sortDirection == "ascending")
            {
                return query.OrderBy(propertyInfo.Name);
            }
            else if (sortDirection == "desc" || sortDirection == "descending")
            {
                return query.OrderByDescending(propertyInfo.Name);
            }
            return query;
        }
    }
}
