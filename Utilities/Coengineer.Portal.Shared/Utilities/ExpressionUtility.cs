using System;
using System.Linq;
using System.Linq.Expressions;

namespace Coengineer.Portal.Shared
{
    public class ExpressionUtility
    {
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
