using System.Linq;

namespace Coengineer.Portal.Core
{
    public class RequestQueryChain<TEntity>
    {
        private readonly RequestQuery<TEntity> _mainRequestQueryChain;

        public RequestQueryChain()
        {
            _mainRequestQueryChain = new BypassRequestQuery<TEntity>(
                new UserRequestQuery<TEntity>(new CompanyRequestQuery<TEntity>(null)));
        }

        public static RequestQueryChain<TEntity> CreateInstance() => new RequestQueryChain<TEntity>();

        /// <summary>
        /// Process request entity query in the chain
        /// </summary>
        /// <param name="entityQuery">Entity query to be processed</param>
        /// <returns></returns>
        public RequestQueryInfo<TEntity> ProcessRequestQuery(RequestQueryInfo<TEntity> entityQuery)
        {
            if (Equals(_mainRequestQueryChain, null)) return default;
            return _mainRequestQueryChain.ProcessEntityRequest(entityQuery);
        }

        /// <summary>
        /// Process request collection query in the chain
        /// </summary>
        /// <param name="entitiesQuery">Query entities to be processed</param>
        /// <returns></returns>
        public RequestQueryInfo<IQueryable<TEntity>> ProcessRequestQuery(RequestQueryInfo<IQueryable<TEntity>> entitiesQuery)
        {
            if (Equals(_mainRequestQueryChain, null)) return default;
            return _mainRequestQueryChain.ProcessCollectionRequest(entitiesQuery);
        }
    }
}
