using System;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public class AdminSecuritChain<TEntity> : SecurityChainBase<TEntity>
    {
        public AdminSecuritChain(SecurityChainBase<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override SecurityChainInfo<IQueryable<TEntity>> ProcessRequest(
            SecurityChainInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            // Skip security when the query has bypass security attribute
            var hasAdminAuthority = AuthorizeTrimming(requestInfo);
            if (hasAdminAuthority) return requestInfo;

            // Process parent chain request
            return ProcessSuccessorRequest(requestInfo);
        }

        public bool AuthorizeTrimming(SecurityChainInfo<IQueryable<TEntity>> requestInfo)
        {
            if (requestInfo.UserContext == null) return true;
            // Return immediate when bypass security query is true
            // since its coming from gateway
            // TODO(apascual): Check on how to remove this and implement the standard for
            // trimming security in the query instead
            var userContext = requestInfo.UserContext;
            return userContext.BypassSecurity || !requestInfo.SecurityBit.HasFlag(SecurityChainBit.Admin);
        }
    }
}
