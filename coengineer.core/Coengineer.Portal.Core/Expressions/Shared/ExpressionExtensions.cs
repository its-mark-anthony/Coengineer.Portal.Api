using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public static class ExpressionExtensions
    {
        /// <summary>
        /// Builds a nested query expression based on list of dictionaries
        /// </summary>
        /// <param name="expression">Expression instance</param>
        /// <param name="queryItems">Query items to be built</param>
        /// <param name="useOrElseOperand">Flag in which or else operand will be used</param>
        public static Expression<Func<TEntity, bool>> BuildNestedQuery<TEntity>(
            this Expression<Func<TEntity, bool>> expression,
            List<KeyValuePair<string, object>> queryItems)
        {
            var expressionGroup = new List<Expression<Func<TEntity, bool>>>();

            foreach (var queryItem in queryItems)
            {
                Expression<Func<TEntity, bool>> mainExpression = default;
                Expression<Func<TEntity, bool>> subQueryClause = default;

                var mainOperator = queryItem.Key;
                var queryItemValues = queryItem.Value as List<KeyValuePair<string, object>>;
                var deserializedObjects = new List<KeyValuePair<string, object>>();

                Array.ForEach(queryItemValues.ToArray(), queryItem =>
                {
                    var subOperator = queryItem.Key;
                    var queryItemValue = queryItem.Value;

                    // Check if query item value is array type for recursive purposes
                    var valueType = queryItemValue.GetType();
                    if (valueType.IsArray || valueType.IsAssignableFrom(typeof(List<KeyValuePair<string, object>>)))
                    {
                        var subQueryItems = queryItemValue as List<KeyValuePair<string, object>>;
                        var subQueryData = new List<KeyValuePair<string, object>>()
                        {
                            new KeyValuePair<string, object>(subOperator, subQueryItems)
                        };
                        subQueryClause = subQueryClause.BuildNestedQuery(subQueryData);
                        return;
                    }
                    deserializedObjects.Add(new KeyValuePair<string, object>(queryItem.Key, queryItem.Value));
                });

                // Build the main expression and attach if theres any sub expression
                mainExpression = ExpressionManager<TEntity>
                    .InitializeFactories()
                    .GetExpressionOperator(mainOperator, deserializedObjects)
                    .BuildExpression();

                if (!Equals(subQueryClause, null)) mainExpression = mainExpression.AndAlso(subQueryClause);
                expressionGroup.Add(mainExpression);
            }

            // Build the actual expression from the list
            expressionGroup.ForEach(expressionItem =>
            {
                expression = Equals(expression, null) ? expressionItem : expression.OrElse(expressionItem);
            });
            return expression;
        }
    }
}
