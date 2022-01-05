using System.Linq;

namespace Coengineer.Portal.Core
{
    public class QuerySecurityChain<TEntity>
    {
        private readonly SecurityChainBase<TEntity> _mainRequestQueryChain;

        public QuerySecurityChain()
        {
            _mainRequestQueryChain = new AdminSecuritChain<TEntity>(
                new UserSecurityChain<TEntity>(
                    new CompanySecurityChain<TEntity>(null)));
        }

        public static QuerySecurityChain<TEntity> CreateInstance() => new QuerySecurityChain<TEntity>();

        /// <summary>
        /// Process request collection query in the chain
        /// </summary>
        /// <param name="entitiesQuery">Query entities to be processed</param>
        /// <returns></returns>
        public SecurityChainInfo<IQueryable<TEntity>> ProcessRequestQuery(
            SecurityChainInfo<IQueryable<TEntity>> entitiesQuery)
        {
            if (Equals(_mainRequestQueryChain, null)) return default;
            return _mainRequestQueryChain.ProcessRequest(entitiesQuery);
        }
    }
}
