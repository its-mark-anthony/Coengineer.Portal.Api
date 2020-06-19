using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class ExpressionQueryBuilder
    {
        private string _mainActiveOperator;
        private string _subActiveOperator;
        private readonly IDictionary<string, List<IDictionary<string, object>>> _queryOperatorsValue;

        public ExpressionQueryBuilder()
        {
            _queryOperatorsValue = new Dictionary<string, List<IDictionary<string, object>>>();
        }

        /// <summary>
        /// Adds the expression on the query builder
        /// </summary>
        /// <param name="queryExpression">Query expression to be added</param>
        public ExpressionQueryBuilder AddExpression(string queryExpression)
        {
            if (string.IsNullOrWhiteSpace(queryExpression)) throw new ArgumentNullException();
            var sucessfullyDeserialized = queryExpression.TryDeserializeEntity<Dictionary<string, Dictionary<string, object>[]>>(out var deserializedQuery);

            if (!sucessfullyDeserialized)
            {
                throw new ArgumentException($"Unable to deserialized JSON query {queryExpression}");
            }

            foreach (var queryItem in deserializedQuery)
            {
                _queryOperatorsValue.Add(queryItem.Key, new List<IDictionary<string, object>>(queryItem.Value));
            }
            return this;
        }

        /// <summary>
        /// Add operator to the query
        /// </summary>
        /// <param name="queryOperator">Query operator to be added</param>
        public ExpressionQueryBuilder AddOperator(string queryOperator)
        {
            var operatorFound = _queryOperatorsValue.TryGetValue(queryOperator, out _);
            if (operatorFound)
            {
                throw new ArgumentException($"Duplicate {queryOperator} operator has been found. " +
                    $"Put all the needed fields in the previous operator instead.");
            }

            _queryOperatorsValue.Add(queryOperator, new List<IDictionary<string, object>>());
            _mainActiveOperator = queryOperator;
            _subActiveOperator = null;
            return this;
        }

        /// <summary>
        /// Add sub query operator. Make sure that the main operator was added first before calling this method
        /// </summary>
        /// <param name="queryOperator">Query operator to be added</param>
        public ExpressionQueryBuilder AddSubOperator(string queryOperator)
        {
            if (string.IsNullOrWhiteSpace(_mainActiveOperator))
            {
                throw new ArgumentException($"Main operator was not set. Create Main operator first before sub.");
            }

            _queryOperatorsValue.TryGetValue(_mainActiveOperator, out var mainItems);
            mainItems.Add(new Dictionary<string, object>() { { queryOperator, new List<Dictionary<string, object>>() } });
            _subActiveOperator = queryOperator;
            return this;
        }

        /// <summary>
        /// Sets the property of the operator
        /// </summary>
        /// <param name="propertyName">Property name of the entity</param>
        /// <param name="propertyValue">Property alue to be compare</param>
        public ExpressionQueryBuilder SetProperty(string propertyName, object propertyValue)
        {
            var operatorFound = _queryOperatorsValue.TryGetValue(_mainActiveOperator, out var listOfOperators);
            if (!operatorFound)
            {
                throw new ArgumentException($"Invalid {_mainActiveOperator} operator. The Operator should be added first.");
            }

            if (!string.IsNullOrWhiteSpace(_subActiveOperator))
            {
                var subDictionaryFound = listOfOperators.Find(item => item.ContainsKey(_subActiveOperator));
                if (Equals(subDictionaryFound, null))
                {
                    throw new ArgumentException($"Could not find {_subActiveOperator} sub-operator.");
                }
                subDictionaryFound.TryGetValue(_subActiveOperator, out var subOperatorsRaw);

                var subOperators = subOperatorsRaw as IList<Dictionary<string, object>>;
                subOperators.Add(new Dictionary<string, object>() { { propertyName, propertyValue } });
                return this;
            }

            listOfOperators.Add(new Dictionary<string, object>() { { propertyName, propertyValue } });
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
