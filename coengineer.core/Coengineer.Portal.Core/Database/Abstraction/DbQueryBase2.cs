using System;
using System.Linq;
using System.Linq.Expressions;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IDbQuery2 { }

    public interface IDbQuery2<TEntity, TCriteria>: IDbQuery2
    {
        IQueryable<TEntity> GetQuery(TCriteria criteria);

        IQueryable<TEntity> GetQuery(
            TCriteria criteria,
            Expression<Func<TEntity, TEntity>> selector);

        IQueryable<TSingleProperty> GetQuery<TSingleProperty>(
            TCriteria criteria,
            Expression<Func<TEntity, TSingleProperty>> selector);

        IDbQuery2<TEntity, TCriteria> SkipPagination();

        IDbQuery2<TEntity, TCriteria> SkipCount();

        int GetTotalCount();
    }

    public abstract class DbQueryBase2<TEntity, TCriteria> : IDbQuery2<TEntity, TCriteria>
        where TEntity : class, new()
    {
        protected DbContextBase DbContext { get; }
        protected IUserContext UserContext { get; }

        protected Expression<Func<TEntity, object>> _orderBy = null;
        protected Expression<Func<TEntity, object>> _orderByDecending = null;
        protected TCriteria _criteria;

        private int _total;
        private bool _skipPagination;
        private bool _skipCount;

        public DbQueryBase2(DbContextBase dbContext)
        {
            DbContext = dbContext;
            UserContext = dbContext.UserContext;
        }

        protected abstract IQueryable<TEntity> BuildQuery();

        protected IDbQuery2<TEntity, TCriteria> SetTotalCount(int count)
        {
            _total = count;
            return this;
        }

        public virtual DbQueryBase2<TEntity, TCriteria> OrderBy(
            Expression<Func<TEntity, object>> orderBy)
        {
            _orderBy = orderBy;
            return this;
        }

        public virtual DbQueryBase2<TEntity, TCriteria> OrderByDecending(
            Expression<Func<TEntity, object>> orderByDecending)
        {
            _orderByDecending = orderByDecending;
            return this;
        }

        public virtual IQueryable<TEntity> GetQuery(TCriteria criteria)
        {
            _criteria = criteria;
            var query = BuildQuery();

            var hasFilteringCriteria = criteria.GetType()
                .IsAssignableTo(typeof(BaseFilterCriteria));
            if (hasFilteringCriteria && !_skipPagination)
            {
                _total = query.Count();
                return query.ApplyPaging((criteria as BaseFilterCriteria).Paging);
            }

            if (!_skipCount)
                _total = query.Count();

            return query;
        }

        public virtual IQueryable<TEntity> GetQuery(
            TCriteria criteria,
            Expression<Func<TEntity, TEntity>> selector)
        {
            var query = GetQuery(criteria);
            return query.Select(selector);
        }

        public virtual IQueryable<TSingleProperty> GetQuery<TSingleProperty>(
            TCriteria criteria,
            Expression<Func<TEntity, TSingleProperty>> selector)
        {
            var query = GetQuery(criteria);
            return query.Select(selector);
        }

        public IDbQuery2<TEntity, TCriteria> SkipPagination()
        {
            _skipPagination = true;
            return this;
        }

        public IDbQuery2<TEntity, TCriteria> SkipCount()
        {
            _skipCount = true;
            return this;
        }

        public int GetTotalCount()
        {
            return _total;
        }
    }
}
