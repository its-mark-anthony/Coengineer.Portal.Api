using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class MinimumOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public MinimumOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Min(entity => entity.GetType().GetProperty(columnName).GetValue(entity));
        }
    }
}
