using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class EntityUtility
    {
        public static IEnumerable<TEntity> SortTree<TEntity>(
            IEnumerable<TEntity> entities,
            string treePropertName,
            SortOrder sortOrder,
            params string[] propertyNames)
                where TEntity : class
        {
            if (entities.IsNullOrEmpty())
                return entities;

            var properties = new List<Expression<Func<TEntity, object>>>();
            foreach (var propertyName in propertyNames)
            {
                var parameter = Expression.Parameter(typeof(TEntity), "entity");
                var parameterExpression = Expression.Property(parameter, propertyName);
                var parameterLambda = Expression.Lambda<Func<TEntity, object>>(parameterExpression, parameter);
                properties.Add(parameterLambda);
            }

            var sortedEntities = entities
                .AsQueryable()
                .IncludeOrderByCollection(
                    new OrderByCollection<TEntity>(
                        sortOrder,
                        properties.ToArray()));
            foreach (var entity in sortedEntities)
            {
                var childProperty = typeof(TEntity).GetProperty(treePropertName);
                var childEntities = (IEnumerable<TEntity>)childProperty.GetValue(entity);
                if (!childEntities.IsNullOrEmpty())
                {
                    var sortedChildEntities = SortTree(childEntities, treePropertName, sortOrder, propertyNames);
                    childProperty.SetValue(entity, sortedChildEntities);
                }
            }

            return sortedEntities;
        }
    }
}
