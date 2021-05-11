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

        public override RequestQueryInfo<IQueryable<TEntity>> ProcessRequest(
            RequestQueryInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasAdminAuthority = AuthorizeTrimming(requestInfo.SecurityBit, requestInfo.QueryType);
            if (hasAdminAuthority) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorRequest(requestInfo);
        }

        public override bool AuthorizeTrimming(RequestSecurityBit securityBit, Type queryType = null)
        {
            // Return immediate when bypass security query is true
            // since its coming from gateway
            // TODO(apascual): Check on how to remove this and implement the standard for
            // trimming security in the query instead
            var userContext = UserContext.GetInstance();
            return userContext.BypassSecurityQuery || !securityBit.HasFlag(RequestSecurityBit.Admin);
        }
    }
}
