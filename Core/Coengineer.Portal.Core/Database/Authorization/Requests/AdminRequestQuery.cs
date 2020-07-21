using System;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class AdminRequestQuery<TEntity> : RequestQuery<TEntity>
    {
        public AdminRequestQuery(RequestQuery<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override RequestQueryInfo<TEntity> ProcessEntityRequest(RequestQueryInfo<TEntity> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasAdminAuthority = HasAuthorization(requestInfo.QueryType);
            if (hasAdminAuthority) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorEntityRequest(requestInfo);
        }

        public override RequestQueryInfo<IQueryable<TEntity>> ProcessCollectionRequest(RequestQueryInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasAdminAuthority = HasAuthorization(requestInfo.QueryType);
            if (hasAdminAuthority) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorCollectionRequest(requestInfo);
        }

        public override bool HasAuthorization(Type queryType = null)
        {
            var userContext = UserContext.GetInstance();
            return userContext.BypassSecurityQuery;
        }
    }
}
