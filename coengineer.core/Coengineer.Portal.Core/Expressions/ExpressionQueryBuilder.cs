using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ExpressionQueryBuilder
    {
        private KeyValuePair<string, object> _mainActiveOperator;
        private KeyValuePair<string, object> _subActiveOperator;
        private readonly List<KeyValuePair<string, object>> _queryOperatorsValue;

        public ExpressionQueryBuilder()
        {
            _queryOperatorsValue = new List<KeyValuePair<string, object>>();
        }

        /// <summary>
        /// Adds the expression on the query builder
        /// </summary>
        /// <param name="queryExpression">Query expression to be added</param>
        public ExpressionQueryBuilder AddExpression(string queryExpression)
        {
            if (string.IsNullOrWhiteSpace(queryExpression)) throw new ArgumentNullException();
            var sucessfullyDeserialized = queryExpression.TryDeserializeEntity<List<KeyValuePair<string, object>>>(out var deserializedQuery);
            if (!sucessfullyDeserialized)
            {
                throw new ArgumentException($"Unable to deserialized JSON query {queryExpression}");
            }

            _queryOperatorsValue.AddRange(deserializedQuery);
            return this;
        }

        /// <summary>
        /// Add operator to the query
        /// </summary>
        /// <param name="queryOperator">Query operator to be added</param>
        public ExpressionQueryBuilder AddOperator(string queryOperator)
        {
            _mainActiveOperator = new KeyValuePair<string, object>(queryOperator, new List<KeyValuePair<string, object>>());
            _subActiveOperator = default;   // Reset sub active operator
            _queryOperatorsValue.Add(_mainActiveOperator);
            return this;
        }

        /// <summary>
        /// Add sub query operator. Make sure that the main operator was added first before calling this method
        /// </summary>
        /// <param name="queryOperator">Query operator to be added</param>
        public ExpressionQueryBuilder AddSubOperator(string queryOperator)
        {
            if (Equals(_mainActiveOperator.Key, null))
            {
                throw new ArgumentException($"Main operator was not set. Create Main operator first before sub.");
            }

            _subActiveOperator = new KeyValuePair<string, object>(queryOperator, new List<KeyValuePair<string, object>>());
            var mainOperatorValues = _mainActiveOperator.Value as List<KeyValuePair<string, object>>;
            mainOperatorValues.Add(_subActiveOperator);
            return this;
        }

        /// <summary>
        /// Sets the property of the operator when the condition was met
        /// </summary>
        /// <param name="predicateCondition">Condition before setting property</param>
        /// <param name="propertyName">Property name of the entity</param>
        /// <param name="propertyValue">Property value of to be compared</param>
        public ExpressionQueryBuilder SetProperty(
            Func<bool> predicateCondition,
            string propertyName,
            object propertyValue)
        {
            return predicateCondition() ? SetProperty(propertyName, propertyValue) : this;
        }

        /// <summary>
        /// Sets the property of the operator
        /// </summary>
        /// <param name="propertyName">Property name of the entity</param>
        /// <param name="propertyValue">Property value to be compare</param>
        public ExpressionQueryBuilder SetProperty(string propertyName, object propertyValue)
        {
            if (Equals(_mainActiveOperator.Key, null))
            {
                throw new ArgumentException($"Main operator not found. The Operator should be added first.");
            }

            if (!Equals(_subActiveOperator.Key, null))
            {
                var subOperatorValues = _subActiveOperator.Value as List<KeyValuePair<string, object>>;
                subOperatorValues.Add(new KeyValuePair<string, object>(propertyName, propertyValue));
                return this;
            }

            var mainOperatorValues = _mainActiveOperator.Value as List<KeyValuePair<string, object>>;
            mainOperatorValues.Add(new KeyValuePair<string, object>(propertyName, propertyValue));
            return this;
        }

        /// <summary>
        /// Build the query operator in a string format
        /// </summary>
        public string BuildExpressionQuery()
        {
            var serializedRecord = _queryOperatorsValue.SerializeEntity();
            return serializedRecord;
        }
    }
}
