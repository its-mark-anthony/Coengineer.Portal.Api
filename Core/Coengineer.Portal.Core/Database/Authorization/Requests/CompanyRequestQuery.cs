using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class CompanyRequestQuery<TEntity> : RequestQuery<TEntity>
    {
        public CompanyRequestQuery(RequestQuery<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override RequestQueryInfo<TEntity> ProcessEntityRequest(RequestQueryInfo<TEntity> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            var isCompanyAuthorize = HasAuthorization();
            if (isCompanyAuthorize)
            {
                // Filter company item
                var userContext = UserContext.GetInstance();
                var isAuthorized = (requestInfo.Data as IDbEntityAuthorizeCompany).CompanyId == userContext.CompanyId;
                if (!isAuthorized)
                {
                    requestInfo.Data = default;
                    requestInfo.TotalCount = 0;
                }
                return requestInfo;
            }

            // Process parent chain request
            return ProcessSuccessorEntityRequest(requestInfo);
        }

        public override RequestQueryInfo<IQueryable<TEntity>> ProcessCollectionRequest(RequestQueryInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            var isCompanyAuthorize = HasAuthorization();
            if (isCompanyAuthorize)
            {
                // Populate the expression objects to be queried
                var userContext = UserContext.GetInstance();
                var expressionRawObjects = new List<KeyValuePair<string, object>>
                {
                    KeyValuePair.Create<string, object>(
                        nameof(userContext.CompanyId), 
                        userContext.CompanyId ?? Guid.Empty)
                };

                // Query items to be removed from the query
                var notEqualExpression = ExpressionManager<TEntity>
                    .InitializeFactories()
                    .GetExpressionOperator(ExpressionConstants.NotEqualsOperator, expressionRawObjects)
                    .BuildExpression();
                requestInfo.TotalCount -= requestInfo.Data.Where(notEqualExpression).Count();

                // Apply filtering by user
                var equalExpression = ExpressionManager<TEntity>
                    .InitializeFactories()
                    .GetExpressionOperator(ExpressionConstants.EqualsOperator, expressionRawObjects)
                    .BuildExpression();
                requestInfo.Data = requestInfo.Data.Where(equalExpression);
            }

            // Process parent chain request
            return ProcessSuccessorCollectionRequest(requestInfo);
        }

        public override bool HasAuthorization(Type queryType = null)
        {
            var entityType = typeof(TEntity);
            if (Equals(entityType, null)) return false;

            var authorizeCompany = entityType.GetInterface(nameof(IDbEntityAuthorizeCompany));
            return !Equals(authorizeCompany, null);
        }
    }
}
