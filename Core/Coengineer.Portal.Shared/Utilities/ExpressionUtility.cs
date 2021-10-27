using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Coengineer.Portal.Shared
{
    public class ExpressionUtility
    {
        /// <summary>
        /// Dynamically build group by expression based from entity report dto and report columns
        /// </summary>
        /// <param name="columnFieldNames">Column field names to display in report</param>
        public static Expression<Func<TEntity, object>> BuildGroupByExpression<TEntity>(IEnumerable<string> columnFieldNames)
        {
            var groupKeyProperties = typeof(TEntity).GetProperties()
                .Where(prop => prop.GetCustomAttribute(typeof(ReportGroupKeyAttribute), false) != null
                        && columnFieldNames.Any(displayProperty => displayProperty.Equals(prop.Name, StringComparison.OrdinalIgnoreCase)))
                .ToArray();
            if (Equals(groupKeyProperties, null) || !groupKeyProperties.Any()) return null;

            var propertyTypes = groupKeyProperties.Select(p => p.PropertyType).ToArray();
            var tupleTypeDefinition = Type.GetType("System.Tuple`" + groupKeyProperties.Length);
            var tupleType = tupleTypeDefinition.MakeGenericType(propertyTypes);
            var constructor = tupleType.GetConstructor(propertyTypes);

            var expressionEntity = Expression.Parameter(typeof(TEntity), "entity");
            var expressionBody = Expression.New(constructor, groupKeyProperties.Select(prop => Expression.Property(expressionEntity, prop)));
            var groupExpression = Expression.Lambda<Func<TEntity, object>>(expressionBody, expressionEntity);
            return groupExpression;
        }

        public static Expression<Func<TEntity, object>> BuildGroupByExpression<TEntity>(string columnFieldName)
        {
            var parameter = Expression.Parameter(typeof(TEntity), "gb");
            var property = Expression.Property(parameter, columnFieldName);
            var convertedProperty = Expression.Convert(property, typeof(object));
            var expression = Expression.Lambda<Func<TEntity, object>>(
                convertedProperty,
                new ParameterExpression[] { parameter });

            return expression;
        }

        /// <summary>
        /// Group By Expression using Tuple
        /// </summary>
        /// <param name="propertyNames">Property Names</param>
        /// <returns>Expression to use on Group By</returns>
        public static Expression<Func<TEntity, object>> GroupByExpression<TEntity>(string[] propertyNames)
        {
            var properties = propertyNames.Select(name => typeof(TEntity).GetProperty(name)).ToArray();
            var propertyTypes = properties.Select(p => p.PropertyType).ToArray();
            var tupleTypeDefinition = typeof(Tuple).Assembly.GetType("System.Tuple`" + properties.Length);
            var tupleType = tupleTypeDefinition.MakeGenericType(propertyTypes);
            var constructor = tupleType.GetConstructor(propertyTypes);
            var param = Expression.Parameter(typeof(TEntity), "item");
            var body = Expression.New(constructor, properties.Select(p => Expression.Property(param, p)));
            var expr = Expression.Lambda<Func<TEntity, object>>(body, param);
            return expr;
        }
    }
}
