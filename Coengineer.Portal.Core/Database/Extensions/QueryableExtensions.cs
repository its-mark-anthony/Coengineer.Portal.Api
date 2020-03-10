using Coengineer.Portal.Shared;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public static class QueryableExtensions
    {
        public static IQueryable<TEntity> SelectPage<TEntity>(this IQueryable<TEntity> query, IPaging paging)
        {
            if (paging.Equals(null))
                return query;

            return paging.Page > 0 ?
                query.Skip(paging.Page * paging.PageSize).Take(paging.PageSize) :
                query.AsQueryable();
        }
    }
}
