using System;
using System.Linq;
using System.Reflection;

namespace Coengineer.Portal.Core
{
    public class BypassRequestQuery<TEntity> : RequestQuery<TEntity>
    {
        public BypassRequestQuery(RequestQuery<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override RequestQueryInfo<TEntity> ProcessEntityRequest(RequestQueryInfo<TEntity> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasBypassSecurity = HasAuthorization(requestInfo.QueryType);
            if (hasBypassSecurity) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorEntityRequest(requestInfo);
        }

        public override RequestQueryInfo<IQueryable<TEntity>> ProcessCollectionRequest(RequestQueryInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasBypassSecurity = HasAuthorization(requestInfo.QueryType);
            if (hasBypassSecurity) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorCollectionRequest(requestInfo);
        }

        public override bool HasAuthorization(Type queryType = null)
        {
            var bypassAttribute = queryType.GetCustomAttribute(typeof(BypassSecurityChainAttribute));
            return !Equals(bypassAttribute, null);
        }
    }
}
