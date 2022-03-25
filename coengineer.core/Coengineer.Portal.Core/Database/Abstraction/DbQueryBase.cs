using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    [Obsolete("Use DbQueryBase2 and DbQueryBaseFilter instead.")]
    public abstract class DbQueryBase<TEntity> : DbQueryBase<TEntity, CustomCriteria>
        where TEntity : class, new()
    {
        public DbQueryBase(
            IUserContext userContext,
            RequestFilterBit? filterBit = null)
            : base(userContext, new Request<CustomCriteria>(), filterBit)
        {
        }
    }

    [Obsolete("Use DbQueryBase2 and DbQueryBaseFilter instead.")]
    public abstract class DbQueryBase<TEntity, TCriteria>
            where TEntity : class, new()
            where TCriteria : class, ISearchCriteria
    {
        protected int TotalCount { get; set; } = 0;
        protected IDbRequest<TCriteria> Request { get; }
        protected TCriteria Criteria { get; }
        protected SecurityChainBit SecurityBit { get; private set; }
        protected RequestFilterBit FilterBit { get; private set; }
        protected IUserContext UserContext { get; private set; }

        public DbQueryBase(
            IUserContext userContext,
            IDbRequest<TCriteria> _request, 
            RequestFilterBit? filterBit = null)
        {
            Request = _request ?? Activator.CreateInstance<IDbRequest<TCriteria>>();
            Criteria = _request?.Criteria ?? Activator.CreateInstance<TCriteria>();
            SecurityBit = SecurityChainBit.Admin | SecurityChainBit.Company | SecurityChainBit.User;
            FilterBit = filterBit ?? RequestFilterBit.Paging | RequestFilterBit.Sorting;
            UserContext = userContext;
        }

        public virtual async Task<Result<IEnumerable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                var filteredQuery = await PerformPaginationAsync(resultQuery);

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

        public DbQueryBase<TEntity, TCriteria> TrimSecurity(SecurityChainBit trimmedBitFlags)
        {
            SecurityBit &= ~trimmedBitFlags;
            return this;
        }

        protected abstract Task<IQueryable<TEntity>> PerformQueryAsync();

        private async Task<IQueryable<TEntity>> PerformPaginationAsync(
            IQueryable<TEntity> existingQuery)
        {
            if (FilterBit == RequestFilterBit.None) return existingQuery;

            var filteredQuery = QuerySecurityChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new SecurityChainInfo<IQueryable<TEntity>>(
                        GetType(), existingQuery, SecurityBit, UserContext, TotalCount)).Data;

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
