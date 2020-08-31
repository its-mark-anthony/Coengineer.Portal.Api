using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ReportsManager<TEntity>
    {
        private readonly Dictionary<DataOperator, IColumnOperator<TEntity>> _operatorFactories;

        public ReportsManager(IEnumerable<TEntity> entities)
        {
            _operatorFactories = new Dictionary<DataOperator, IColumnOperator<TEntity>>()
            {
                { DataOperator.None, new NoneOperator<TEntity>(entities) },
                { DataOperator.Count, new CountOperator<TEntity>(entities) },
                { DataOperator.Sum, new SumOperator<TEntity>(entities) },
                { DataOperator.Average, new AverageOperator<TEntity>(entities) },
                { DataOperator.Percentage, new PercentageOperator<TEntity>(entities) },
                { DataOperator.Minimum, new MinimumOperator<TEntity>(entities) },
                { DataOperator.Maximum, new MaximumOperator<TEntity>(entities) },
            };
        }

        public IColumnOperator<TEntity> GetFactory(DataOperator dataOperator)
        {
            var isObtained = _operatorFactories.TryGetValue(dataOperator, out var operatorInfo);
            if (!isObtained) throw new KeyNotFoundException();
            return operatorInfo;
        }
    }
}
