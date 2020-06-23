using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Coengineer.Portal.Shared
{
    public class OrderByCollection<TEntity> : IEnumerable<Expression<Func<TEntity, object>>>
    {
        public SortOrder SortOrder { get; }

        private readonly List<Expression<Func<TEntity, object>>> _includeProperties = new List<Expression<Func<TEntity, object>>>();

        public OrderByCollection(SortOrder sortOrder, params Expression<Func<TEntity, object>>[] properties)
        {
            SortOrder = sortOrder;
            _includeProperties.AddRange(properties);
        }

        public IEnumerator<Expression<Func<TEntity, object>>> GetEnumerator()
        {
            return _includeProperties.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
