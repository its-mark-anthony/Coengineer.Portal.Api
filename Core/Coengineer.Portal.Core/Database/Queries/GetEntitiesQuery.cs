using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Core
{
    public class GetEntitiesQuery<TEntity> : DbQueryCollectionBase<TEntity>
        where TEntity : DbEntityBase, new()
    {
        private readonly DbRequest _request;
        private readonly DbContextBase _context;
        private readonly Expression<Func<TEntity, object>>[] _includeExpressions;

        public GetEntitiesQuery(
            DbContextBase context,
            DbRequest request,
            params Expression<Func<TEntity, object>>[] includeExpressions)
        {
            _context = context;
            _request = request ?? new DbRequest();
            _includeExpressions = includeExpressions;
        }

        protected async override Task<IQueryable<TEntity>> PerformQueryAsync()
        {
            var entitiesResult = await FilterEntitiesAsync(_context, _request);

            if (!_includeExpressions.IsNullOrEmpty())
            {
                Array.ForEach(_includeExpressions,
                    expression => entitiesResult = entitiesResult.Include(expression));
            }
            return entitiesResult;
        }
    }
}
