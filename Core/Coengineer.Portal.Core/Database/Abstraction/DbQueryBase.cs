using System;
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
        public DbQueryBase()
            : base(new Request<CustomCriteria>())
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

        public DbQueryBase(IDbRequest<TCriteria> _request)
        {
            Request = _request ?? Activator.CreateInstance<IDbRequest<TCriteria>>();
            Criteria = _request?.Criteria ?? Activator.CreateInstance<TCriteria>();
            SecurityBit = RequestSecurityBit.Admin | RequestSecurityBit.Company | RequestSecurityBit.User;
        }

        public virtual async Task<Result<IQueryable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                var filteredQuery = await FilterEntitiesAsync(resultQuery);

                return Result<IQueryable<TEntity>>.Success(filteredQuery, TotalCount);
            }
            catch (DatabaseAccessException exception)
            {
                return Result<IQueryable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return Result<IQueryable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        public DbQueryBase<TEntity, TCriteria> TrimSecurity(RequestSecurityBit trimmedBitFlags)
        {
            SecurityBit &= ~trimmedBitFlags;
            return this;
        }

        protected abstract Task<IQueryable<TEntity>> PerformQueryAsync();

        private async Task<IQueryable<TEntity>> FilterEntitiesAsync(
            IQueryable<TEntity> existingQuery)
        {
            var filteredQuery = RequestQueryChain<TEntity>.CreateInstance()
                    .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(
                        GetType(), existingQuery, SecurityBit, TotalCount)).Data
                    .ApplyFiltering(Criteria.Keyword);

            TotalCount = filteredQuery.Count();
            var query = filteredQuery.ApplyPaging(Criteria?.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }
    }
}
