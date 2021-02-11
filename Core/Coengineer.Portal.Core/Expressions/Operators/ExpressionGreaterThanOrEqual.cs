using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ExpressionGreaterThanOrEqual<TEntity> : IExpressionOperator<TEntity>
    {
        private readonly IList<ExpressionOperatorProperty> _expressionProperties;

        public ExpressionGreaterThanOrEqual(IList<ExpressionOperatorProperty> propertyTable)
        {
            _expressionProperties = propertyTable;
        }

        public Expression<Func<TEntity, bool>> BuildExpression()
        {
            if (Equals(_expressionProperties, null)) return null;

            Expression<Func<TEntity, bool>> equalsExpression = default;

            foreach (var expressionProperty in _expressionProperties)
            {
                var expressionBody = Expression.GreaterThanOrEqual(expressionProperty.ExpressionMember,
                    Expression.Constant(expressionProperty.PropertyValue, expressionProperty.PropertyInfo.PropertyType));

                equalsExpression = Equals(equalsExpression, null) ?
                    Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter) :
                    equalsExpression.AndAlso(Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter));
            }
            return equalsExpression;
        }
    }
}
