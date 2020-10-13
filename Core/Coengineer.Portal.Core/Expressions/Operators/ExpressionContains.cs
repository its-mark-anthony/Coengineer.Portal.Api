using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public class ExpressionContains<TEntity> : IExpressionOperator<TEntity>
    {
        private readonly IList<ExpressionOperatorProperty> _expressionProperties;

        public ExpressionContains(IList<ExpressionOperatorProperty> propertyTable)
        {
            _expressionProperties = propertyTable;
        }

        public Expression<Func<TEntity, bool>> BuildExpression()
        {
            if (Equals(_expressionProperties, null)) return null;

            Expression<Func<TEntity, bool>> equalsExpression = default;

            foreach (var expressionProperty in _expressionProperties)
            {
                Expression expressionMethod = default;
                if (expressionProperty.PropertyInfo.PropertyType == typeof(string))
                {
                    var likeMethod = typeof(SqlServerDbFunctionsExtensions).GetMethod("ILike", 
                        new[] { typeof(DbFunctions), typeof(string), typeof(string) });

                    expressionMethod = Expression.Call(null,
                        likeMethod,
                        Expression.Constant(EF.Functions),
                        expressionProperty.ExpressionMember,
                        Expression.Constant($"%{expressionProperty.PropertyValue}"));
                }
                else
                {
                    // We need to use the Equal method once the type is not string
                    expressionMethod = Expression.Equal(expressionProperty.ExpressionMember,
                        Expression.Constant(expressionProperty.PropertyValue,
                        expressionProperty.PropertyInfo.PropertyType));
                }

                if (Equals(expressionMethod, null)) continue;
                var predicateExpression = Expression.Lambda<Func<TEntity, bool>>(expressionMethod, expressionProperty.ExpressionParameter);
                equalsExpression = Equals(equalsExpression, null) ? predicateExpression : equalsExpression.OrElse(predicateExpression);
            }
            return equalsExpression;
        }
    }
}
