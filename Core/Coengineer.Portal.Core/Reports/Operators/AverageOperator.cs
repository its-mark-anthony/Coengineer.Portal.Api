using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class AverageOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public AverageOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Average(entity => (decimal)entity.GetType().GetProperty(columnName).GetValue(entity));
        }
    }
}
