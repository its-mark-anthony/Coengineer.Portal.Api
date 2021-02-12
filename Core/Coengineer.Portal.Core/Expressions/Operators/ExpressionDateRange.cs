using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ExpressionDateRange<TEntity> : IExpressionOperator<TEntity>
    {
        private readonly IList<ExpressionOperatorProperty> _expressionProperties;

        public ExpressionDateRange(IList<ExpressionOperatorProperty> propertyTable)
        {
            _expressionProperties = propertyTable;
        }

        public Expression<Func<TEntity, bool>> BuildExpression()
        {
            if (Equals(_expressionProperties, null)) return null;

            Expression<Func<TEntity, bool>> equalsExpression = default;

            foreach (var expressionProperty in _expressionProperties)
            {
                if (Equals(equalsExpression, null))
                {
                    var expressionBody = Expression.GreaterThanOrEqual(expressionProperty.ExpressionMember,
                        Expression.Constant(expressionProperty.PropertyValue, expressionProperty.PropertyInfo.PropertyType));

                    equalsExpression = Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter);
                }
                else
                {
                    var expressionBody = Expression.LessThanOrEqual(expressionProperty.ExpressionMember,
                        Expression.Constant(expressionProperty.PropertyValue, expressionProperty.PropertyInfo.PropertyType));

                    equalsExpression = equalsExpression.AndAlso(Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter));
                }
            }
            return equalsExpression;
        }
    }
}
