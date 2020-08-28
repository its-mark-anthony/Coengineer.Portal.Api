using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class MaximumOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public MaximumOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Max(entity => entity.GetType().GetProperty(columnName).GetValue(entity));
        }
    }
}
