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

        public OrderByCollection(
            SortOrder sortOrder,
            params Expression<Func<TEntity, object>>[] properties)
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

    public class OrderByCollection<TEntity, TProperty> : IEnumerable<Expression<Func<TProperty, object>>>
        where TEntity : class
    {
        public SortOrder SortOrder { get; }
        public Expression<Func<TEntity, IEnumerable<TProperty>>> ChildProperty { get; }

        private readonly List<Expression<Func<TProperty, object>>> _includeProperties = new List<Expression<Func<TProperty, object>>>();

        public OrderByCollection(
            SortOrder sortOrder,
            Expression<Func<TEntity, IEnumerable<TProperty>>> collectionProperty,
            params Expression<Func<TProperty, object>>[] properties)
        {
            SortOrder = sortOrder;
            ChildProperty = collectionProperty;
            _includeProperties.AddRange(properties);
        }

        public IEnumerator<Expression<Func<TProperty, object>>> GetEnumerator()
        {
            return _includeProperties.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class OrderByCollection<TEntity, TPreviousProperty, TProperty> : IEnumerable<Expression<Func<TProperty, object>>>
        where TEntity : class
    {
        public SortOrder SortOrder { get; }
        public Expression<Func<TEntity, IEnumerable<TPreviousProperty>>> PreviousProperty { get; }
        public Expression<Func<TPreviousProperty, IEnumerable<TProperty>>> TargetProperty { get; }

        private readonly List<Expression<Func<TProperty, object>>> _includeProperties = new List<Expression<Func<TProperty, object>>>();

        public OrderByCollection(
            SortOrder sortOrder,
            Expression<Func<TEntity, IEnumerable<TPreviousProperty>>> previousProperty,
            Expression<Func<TPreviousProperty, IEnumerable<TProperty>>> targetProperty,
            params Expression<Func<TProperty, object>>[] properties)
        {
            SortOrder = sortOrder;
            PreviousProperty = previousProperty;
            TargetProperty = targetProperty;
            _includeProperties.AddRange(properties);
        }

        public IEnumerator<Expression<Func<TProperty, object>>> GetEnumerator()
        {
            return _includeProperties.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
