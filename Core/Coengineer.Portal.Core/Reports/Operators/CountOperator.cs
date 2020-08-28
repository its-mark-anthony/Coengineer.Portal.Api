using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class CountOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public CountOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Count(entity => entity.GetType().GetProperty(columnName).GetValue(entity) != null);
        }
    }
}
