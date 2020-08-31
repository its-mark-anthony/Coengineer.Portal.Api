using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class NoneOperator<TEntity> : IColumnOperator<TEntity>
    {
        private readonly IEnumerable<TEntity> _entities;

        public NoneOperator(IEnumerable<TEntity> entities)
        {
            _entities = entities;
        }

        public dynamic GetValue(string columnName)
        {
            return _entities.Select(entity => entity.GetType().GetProperty(columnName).GetValue(entity)).FirstOrDefault();
        }
    }
}
