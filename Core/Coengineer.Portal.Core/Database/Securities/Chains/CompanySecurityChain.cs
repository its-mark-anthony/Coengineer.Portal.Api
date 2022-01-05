using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class CompanySecurityChain<TEntity> : SecurityChainBase<TEntity>
    {
        public CompanySecurityChain(SecurityChainBase<TEntity> requestQuery)
            : base(requestQuery)
        {
        }

        public override SecurityChainInfo<IQueryable<TEntity>> ProcessRequest(
            SecurityChainInfo<IQueryable<TEntity>> requestInfo)
        {
            if (!ValidateRequestInfo(requestInfo)) return requestInfo;

            var isCompanyAuthorize = AuthorizeTrimming(requestInfo);
            if (isCompanyAuthorize)
            {
                // Populate the expression objects to be queried
                var userIdentity = requestInfo.UserContextService.Identity;
                var expressionRawObjects = new List<KeyValuePair<string, object>>
                {
                    KeyValuePair.Create<string, object>(
                        nameof(userIdentity.CompanyId), 
                        userIdentity?.CompanyId ?? Guid.Empty)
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

        public bool AuthorizeTrimming(SecurityChainInfo<IQueryable<TEntity>> requestInfo)
        {
            var entityType = typeof(TEntity);
            if (Equals(entityType, null)) return false;

            var authorizeCompany = entityType.GetInterface(nameof(IEntityCompanyAuthorized));
            return !Equals(authorizeCompany, null) && requestInfo.SecurityBit.HasFlag(SecurityChainBit.Company);
        }
    }
}
