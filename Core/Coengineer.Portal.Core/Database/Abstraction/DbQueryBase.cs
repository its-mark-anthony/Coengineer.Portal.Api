using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public abstract class DbQueryBase<TEntity> : DbQueryBase<TEntity, CustomCriteria>
        where TEntity : class, new()
    {
        public DbQueryBase(RequestFilterBit? filterBit = null)
            : base(new Request<CustomCriteria>(), filterBit)
        {
        }
    }

    public abstract class DbQueryBase<TEntity, TCriteria>
            where TEntity : class, new()
            where TCriteria : class, ISearchCriteria
    {
        protected int TotalCount { get; set; } = 0;
        protected IDbRequest<TCriteria> Request { get; }
        protected TCriteria Criteria { get; }
        protected RequestSecurityBit SecurityBit { get; private set; }
        protected RequestFilterBit FilterBit { get; private set; }

        public DbQueryBase(IDbRequest<TCriteria> _request, RequestFilterBit? filterBit = null)
        {
            Request = _request ?? Activator.CreateInstance<IDbRequest<TCriteria>>();
            Criteria = _request?.Criteria ?? Activator.CreateInstance<TCriteria>();
            SecurityBit = RequestSecurityBit.Admin | RequestSecurityBit.Company | RequestSecurityBit.User;
            FilterBit = filterBit ?? RequestFilterBit.Paging | RequestFilterBit.Sorting;
        }

        public virtual async Task<Result<IEnumerable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                var filteredQuery = await FilterEntitiesAsync(resultQuery);

                return Result<IEnumerable<TEntity>>.Success(filteredQuery?.AsEnumerable(), TotalCount);
            }
            catch (DatabaseAccessException exception)
            {
                return Result<IEnumerable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return Result<IEnumerable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        public DbQueryBase<TEntity, TCriteria> TrimSecurity(RequestSecurityBit trimmedBitFlags)
        {
            SecurityBit &= ~trimmedBitFlags;
            return this;
        }

        protected abstract Task<IQueryable<TEntity>> PerformQueryAsync();

        [Obsolete("This function will be removed in the future, pagination will be done on the ExecuteQueryAsync.")]
        private async Task<IQueryable<TEntity>> FilterEntitiesAsync(
            IQueryable<TEntity> existingQuery)
        {
            if (FilterBit == RequestFilterBit.None) return existingQuery;

            var filteredQuery = RequestQueryChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(
                        GetType(), existingQuery, SecurityBit, TotalCount)).Data
                    .ApplyFiltering(Criteria.Keyword);

            if (FilterBit.HasFlag(RequestFilterBit.Paging))
            {
                TotalCount = filteredQuery.Count();
                var query = filteredQuery.ApplyPaging(Criteria?.Paging);
                return await Task.Run(() => query.AsNoTracking());
            }

            return await Task.Run(() => filteredQuery.AsNoTracking());
        }
    }
}
