using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Coengineer.Portal.Core
{
    public static class ExpressionExtensions
    {
        /// <summary>
        /// Appends an OrElse to the expression
        /// </summary>
        /// <param name="expression">Expression instance</param>
        /// <param name="expressionOr">Expression to be appended on the OrElse</param>
        public static Expression<Func<TEntity, bool>> OrElse<TEntity>(
            this Expression<Func<TEntity, bool>> expression, 
            Expression<Func<TEntity, bool>> expressionOr)
        {
            if (expression == null) return expressionOr;

            return Expression.Lambda<Func<TEntity, bool>>(
                Expression.OrElse(new ExpressionSwapper(expression.Parameters[0], expressionOr.Parameters[0]).Visit(expression.Body), expressionOr.Body), 
                expressionOr.Parameters);
        }

        /// <summary>
        /// Appends an AndAlso to the expression
        /// </summary>
        /// <param name="expression">Expression instance</param>
        /// <param name="expressionOr">Expression to be appended on the AndAlso</param>
        public static Expression<Func<TEntity, bool>> AndAlso<TEntity>(
            this Expression<Func<TEntity, bool>> expression, 
            Expression<Func<TEntity, bool>> expressionAnd)
        {
            if (expression == null) return expressionAnd;

            return Expression.Lambda<Func<TEntity, bool>>(
                Expression.AndAlso(new ExpressionSwapper(expression.Parameters[0], expressionAnd.Parameters[0]).Visit(expression.Body), expressionAnd.Body),
                expressionAnd.Parameters);
        }

        /// <summary>
        /// Builds a nested query expression based on list of dictionaries
        /// </summary>
        /// <param name="expression">Expression instance</param>
        /// <param name="queryItems">Query items to be built</param>
        public static Expression<Func<TEntity, bool>> BuildNestedQuery<TEntity>(
            this Expression<Func<TEntity, bool>> expression,
            Dictionary<string, Dictionary<string, object>[]> queryItems)
        {
            foreach (var queryItem in queryItems)
            {
                var mainOperator = queryItem.Key;
                var queryItemValues = queryItem.Value;
                var deserializedObjects = new List<KeyValuePair<string, object>>();

                Array.ForEach(queryItemValues, queryItem =>
                {
                    foreach (var item in queryItem)
                    {
                        var subOperator = item.Key;
                        var queryItemValue = item.Value;

                        // Check if query item value is array type for recursive purposes
                        var valueType = queryItemValue.GetType();
                        if (valueType.IsArray || valueType.IsAssignableFrom(typeof(List<KeyValuePair<string, object>>)))
                        {
                            var convertedDictionary = new Dictionary<string, Dictionary<string, object>[]>();
                            var convertedItems = new List<Dictionary<string, object>>();

                            var enumerableItems = queryItemValue as IEnumerable<KeyValuePair<string, object>>;
                            foreach (var enumerableItem in enumerableItems)
                            {
                                convertedItems.Add(new Dictionary<string, object>()
                                {
                                    { enumerableItem.Key, enumerableItem.Value }
                                });
                            }
                            convertedDictionary.Add(subOperator, convertedItems.ToArray());
                            expression = expression.BuildNestedQuery(convertedDictionary);
                            continue;
                        }
                        deserializedObjects.Add(new KeyValuePair<string, dynamic>(item.Key, item.Value));
                    }
                });

                // Build the expression
                var builtExpression = ExpressionManager<TEntity>
                    .InitializeFactories()
                    .GetExpressionOperator(mainOperator, deserializedObjects)
                    .BuildExpression();
                expression = Equals(expression, null) ? builtExpression : expression.AndAlso(builtExpression);
            }
            return expression;
        }
    }
}
