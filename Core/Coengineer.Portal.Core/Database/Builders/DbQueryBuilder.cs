using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class DbQueryBuilder
    {
        private string _query;

        private string _activeOperator;
        private readonly IDictionary<string, IList<IDictionary<string, object>>> _queryOperators;

        public DbQueryBuilder()
        {
            _query = string.Empty;
            _queryOperators = new Dictionary<string, IList<IDictionary<string, object>>>();
        }

        public DbQueryBuilder AddOperator(string queryOperator)
        {
            var operatorFound = _queryOperators.TryGetValue(queryOperator, out _);
            if (operatorFound)
            {
                throw new ArgumentException($"Duplicate {queryOperator} operator has been found. " +
                    $"Put all the needed fields in the previous operator instead.");
            }

            _queryOperators.Add(queryOperator, new List<IDictionary<string, object>>());
            _activeOperator = queryOperator;
            return this;
        }

        public DbQueryBuilder SetProperty(string propertyName, object propertyValue)
        {
            var operatorFound = _queryOperators.TryGetValue(_activeOperator, out var listOfOperators);
            if (!operatorFound)
            {
                throw new ArgumentException($"Invalid {_activeOperator} operator. The Operator should be added first.");
            }

            listOfOperators.Add(new Dictionary<string, object>() { { propertyName, propertyValue } });
            return this;
        }

        public string BuildQuery()
        {
            var serializedRecord = _queryOperators.SerializeEntity();
            return serializedRecord;
        }
    }
}
