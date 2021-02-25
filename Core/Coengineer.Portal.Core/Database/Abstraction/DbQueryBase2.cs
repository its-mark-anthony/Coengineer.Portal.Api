using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public abstract class DbQueryBase2<TEntity, TCriteria>
            where TEntity : class, new()
            where TCriteria : class, ISearchCriteria
    {
        protected int TotalCount { get; set; } = 0;
        protected IDbRequest<TCriteria> Request { get; }
        protected TCriteria Criteria { get; }

        public DbQueryBase2(IDbRequest<TCriteria> _request)
        {
            Request = _request ?? Activator.CreateInstance<IDbRequest<TCriteria>>();
            Criteria = _request?.Criteria ?? Activator.CreateInstance<TCriteria>();
        }

        public virtual async Task<DbResult<IQueryable<TEntity>>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                var filteredQuery = await FilterEntitiesAsync(resultQuery);

                return DbResult<IQueryable<TEntity>>.Success(filteredQuery, TotalCount);
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<IQueryable<TEntity>>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<IQueryable<TEntity>>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        public DbQueryBase2<TEntity, TCriteria> TrimSecurity()
        {
            // TODO(apascual): Add trimming of security here based on user permission
            return this;
        }

        protected abstract Task<IQueryable<TEntity>> PerformQueryAsync();

        private async Task<IQueryable<TEntity>> FilterEntitiesAsync(
            IQueryable<TEntity> existingQuery)
        {
            //var filteredQuery = RequestQueryChain<TEntity>.CreateInstance()
            //        .ProcessRequestQuery(new RequestQueryInfo<IQueryable<TEntity>>(GetType(), existingQuery, TotalCount)).Data
            //        .ApplyFiltering(dbRequest.Criteria.Keyword);
            var filteredQuery = existingQuery.ApplyFiltering(Criteria.Keyword);

            TotalCount = filteredQuery.Count();
            var query = filteredQuery.ApplyPaging(Request?.Paging);
            return await Task.Run(() => query.AsNoTracking());
        }

        //protected async Task<IQueryable<TEntity>> FilterEntitiesAsync<TCriteria>(
        //    SquarehubDbContext databaseContext,
        //    Request<TCriteria> dbRequest)
        //    where TCriteria : IFilterCriteria
        //{
        //    var entityQuery = databaseContext.Set<TEntity>().AsQueryable();
        //    return await FilterEntitiesAsync(entityQuery, dbRequest);
        //}
    }
}
