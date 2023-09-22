using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Idp.Shared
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
            var likeMethodInfo = typeof(DbFunctionsExtensions).GetMethod("Like",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(DbFunctions), typeof(string), typeof(string) },
                null);

            foreach (var property in properties)
            {
                var propertyInfo = property.propertyInfo;
                if (propertyInfo == null || propertyInfo.PropertyType != typeof(string))
                {
                    throw new Exception(propertyInfo.Name);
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
            return source.Where(mergedExpressions);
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
                .Select(property => (property.keyword, convertToProperty(property.nameSelector)))
                .ToArray();

            return source.WherePropertyLike(filteredProperties);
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
    }
}
