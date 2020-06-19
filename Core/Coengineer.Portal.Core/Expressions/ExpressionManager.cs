using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ExpressionManager<TEntity>
    {
        private readonly IDictionary<string, ExpressionOperatorFactory<TEntity>> _expressionFactories;

        public ExpressionManager()
        {
            _expressionFactories = new Dictionary<string, ExpressionOperatorFactory<TEntity>>()
            {
                { ExpressionConstants.OrOperator, new ExpressionOrFactory<TEntity>() },
                { ExpressionConstants.AndOperator, new ExpressionEqualsFactory<TEntity>() },
                { ExpressionConstants.EqualsOperator, new ExpressionEqualsFactory<TEntity>() },
                { ExpressionConstants.NotEqualsOperator, new ExpressionNotEqualsFactory<TEntity>() },
                { ExpressionConstants.ContainsOperator, new ExpressionContainsFactory<TEntity>() },
                { ExpressionConstants.DateRangeOperator, new ExpressionDateRangeFactory<TEntity>() },
                { ExpressionConstants.LessThanOperator, new ExpressionLessThanFactory<TEntity>() },
                { ExpressionConstants.LessThanOrEqualOperator, new ExpressionLessThanOrEqualFactory<TEntity>() },
                { ExpressionConstants.GreaterThanOperator, new ExpressionGreaterThanFactory<TEntity>() },
                { ExpressionConstants.GreaterThanOrEqualOperator, new ExpressionGreaterThanOrEqualFactory<TEntity>() }
            };
        }

        /// <summary>
        /// Initializes all the required operator factories
        /// </summary>
        /// <returns>Instance of the Expression Manager</returns>
        public static ExpressionManager<TEntity> InitializeFactories() => new ExpressionManager<TEntity>();

        /// <summary>
        /// Gets the expression operator for building your expression
        /// </summary>
        /// <param name="expressionOperator">Expression operator key or name</param>
        /// <param name="rawObjects">Objects to be put in the Expression</param>
        /// <returns></returns>
        public IExpressionOperator<TEntity> GetExpressionOperator(string expressionOperator, IList<KeyValuePair<string, object>> rawObjects)
        {
            var isObtained = _expressionFactories.TryGetValue(expressionOperator, out var expressionInfo);
            if (!isObtained) throw new KeyNotFoundException();
            return expressionInfo.CreateFactoryInstance(rawObjects);
        }
    }
}
