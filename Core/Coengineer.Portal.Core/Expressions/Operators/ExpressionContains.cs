using System;
using System.Collections.Generic;
using System.Linq.Expressions;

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
                var expressionMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                if (Equals(expressionMethod, null)) continue;

                var expressionBody = Expression.Call(expressionProperty.ExpressionMember, expressionMethod,
                    Expression.Constant(expressionProperty.PropertyValue, expressionProperty.PropertyInfo.PropertyType));

                equalsExpression = Equals(equalsExpression, null) ?
                    Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter) :
                    equalsExpression.OrElse(Expression.Lambda<Func<TEntity, bool>>(expressionBody, expressionProperty.ExpressionParameter));
            }
            return equalsExpression;
        }
    }
}
