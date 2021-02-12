using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Coengineer.Portal.Shared;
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
                    expressionMethod = Expression.Call(
                            expressionProperty.ExpressionMember,
                            "Contains",
                            Type.EmptyTypes,
                            Expression.Constant(expressionProperty.PropertyValue, expressionProperty.PropertyInfo.PropertyType));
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
