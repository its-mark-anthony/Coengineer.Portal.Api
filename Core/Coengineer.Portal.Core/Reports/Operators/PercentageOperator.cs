using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class PercentageOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public PercentageOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            var sum = _entities.Sum(entity => (decimal)entity.GetType().GetProperty(columnName).GetValue(entity));
            return (sum / _entities.Count()) * 100;
        }
    }
}
