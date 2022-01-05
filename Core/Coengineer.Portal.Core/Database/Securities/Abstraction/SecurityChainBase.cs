using System;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public abstract class SecurityChainBase<TEntity>
    {
        protected readonly SecurityChainBase<TEntity> successorRequestQuery;

        public SecurityChainBase(SecurityChainBase<TEntity> requestQuery)
        {
            successorRequestQuery = requestQuery;
        }

        public abstract SecurityChainInfo<IQueryable<TEntity>> ProcessRequest(
            SecurityChainInfo<IQueryable<TEntity>> queryEntities);

        protected SecurityChainInfo<IQueryable<TEntity>> ProcessSuccessorRequest(
            SecurityChainInfo<IQueryable<TEntity>> queryEntities)
        {
            if (!ValidateRequestInfo(queryEntities) || Equals(successorRequestQuery, null)) return queryEntities;
            return successorRequestQuery.ProcessRequest(queryEntities);
        }

        protected bool ValidateRequestInfo<TRequest>(
            SecurityChainInfo<TRequest> requestInfo)
        {
            return !Equals(requestInfo, null) && !Equals(requestInfo.Data, null);
        }
    }
}
