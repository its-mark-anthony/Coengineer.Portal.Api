using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class SumOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public SumOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Sum(entity => (decimal)entity.GetType().GetProperty(columnName).GetValue(entity));
        }
    }
}
