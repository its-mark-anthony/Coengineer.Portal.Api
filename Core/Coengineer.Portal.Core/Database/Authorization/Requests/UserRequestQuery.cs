using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class UserRequestQuery<TEntity> : RequestQuery<TEntity>
    {
        public UserRequestQuery(RequestQuery<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override RequestQueryInfo<IQueryable<TEntity>> ProcessRequest(
            RequestQueryInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            var isUserAuthorizable = AuthorizeTrimming(requestInfo.SecurityBit);
            if (isUserAuthorizable)
            {
                // Populate the expression objects to be queried
                var userContext = UserContext.GetInstance();
                var expressionRawObjects = new List<KeyValuePair<string, object>>
                {
                    KeyValuePair.Create<string, object>(nameof(userContext.UserId), userContext.UserId)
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
            return ProcessSuccessorRequest(requestInfo);
        }

        public override bool AuthorizeTrimming(RequestSecurityBit securityBit, Type queryType = null)
        {
            var entityType = typeof(TEntity);
            if (Equals(entityType, null)) return false;

            var authorizeUserType = entityType.GetInterface(nameof(IDbEntityAuthorizeUser));
            return !Equals(authorizeUserType, null) && securityBit.HasFlag(RequestSecurityBit.User);
        }
    }
}
