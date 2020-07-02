using System;
using System.Linq;

namespace Coengineer.Portal.Core
{
    public abstract class RequestQuery<TEntity>
    {
        protected readonly RequestQuery<TEntity> successorRequestQuery;

        public RequestQuery(RequestQuery<TEntity> requestQuery)
        {
            successorRequestQuery = requestQuery;
        }

        public abstract RequestQueryInfo<TEntity> ProcessEntityRequest(RequestQueryInfo<TEntity> query);

        public abstract RequestQueryInfo<IQueryable<TEntity>> ProcessCollectionRequest(RequestQueryInfo<IQueryable<TEntity>> queryEntities);

        public abstract bool HasAuthorization(Type queryType = null);

        /// <summary>
        /// Process successor entity request
        /// </summary>
        /// <param name="queryEntity">Entity query to be processed</param>
        protected RequestQueryInfo<TEntity> ProcessSuccessorEntityRequest(RequestQueryInfo<TEntity> queryEntity)
        {
            if (!ValidateRequestInfo(queryEntity) || Equals(successorRequestQuery, null)) return queryEntity;
            return successorRequestQuery.ProcessEntityRequest(queryEntity);
        }

        /// <summary>
        /// Process successor collection request
        /// </summary>
        /// <param name="queryEntities">Entities query to be processed</param>
        protected RequestQueryInfo<IQueryable<TEntity>> ProcessSuccessorCollectionRequest(RequestQueryInfo<IQueryable<TEntity>> queryEntities)
        {
            if (!ValidateRequestInfo(queryEntities) || Equals(successorRequestQuery, null)) return queryEntities;
            return successorRequestQuery.ProcessCollectionRequest(queryEntities);
        }

        /// <summary>
        /// Validates request information
        /// </summary>
        /// <typeparam name="TRequest">Request info type</typeparam>
        /// <param name="requestInfo">Request info to be validated</param>
        protected bool ValidateRequestInfo<TRequest>(RequestQueryInfo<TRequest> requestInfo)
        {
            return !Equals(requestInfo, null) && !Equals(requestInfo.Data, null);
        }
    }
}
