using System;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public abstract class DbQueryBase<TEntity>
        where TEntity : class, new()
    {
        public virtual async Task<DbResult<TEntity>> ExecuteQueryAsync()
        {
            try
            {
                var resultQuery = await PerformQueryAsync();
                var authorizeUserQuery = PerformUserAuthorization(resultQuery);
                var authorizeCompanyQuery = PerformCompanyAuthorization(authorizeUserQuery);

                return DbResult<TEntity>.Success(authorizeCompanyQuery);
            }
            catch (DatabaseAccessException exception)
            {
                return DbResult<TEntity>.Error(exception.Message);
            }
            catch (Exception exception)
            {
                return DbResult<TEntity>.Error(exception.Message, CommandStatus.Critical);
            }
        }

        protected abstract Task<TEntity> PerformQueryAsync();

        /// <summary>
        /// Performs User Authorization and filtering
        /// </summary>
        /// <param name="queryEntity">Entity to be checked</param>
        /// <returns>Returns the entity data if it is by current user logged in</returns>
        private TEntity PerformUserAuthorization(TEntity queryEntity)
        {
            if (Equals(queryEntity, null)) return queryEntity;

            var authorizeUserType = queryEntity.GetType().GetInterface(nameof(IDbEntityAuthorizeUser));
            if (Equals(authorizeUserType, null)) return queryEntity;

            // Filter the entity by user information
            var userContext = UserContext.GetInstance();
            var isAuthorized = (queryEntity as IDbEntityAuthorizeUser).AuthorizeUserId == userContext.AuthorizeUserId;

            return isAuthorized ? queryEntity : null;
        }

        /// <summary>
        /// Performs Company Authorization and filtering
        /// </summary>
        /// <param name="queryEntity">Entity to be checked</param>
        /// <returns>Returns the entity data if it is by current company logged in</returns>
        private TEntity PerformCompanyAuthorization(TEntity queryEntity)
        {
            if (Equals(queryEntity, null)) return queryEntity;

            var authorizeCompanyType = queryEntity.GetType().GetInterface(nameof(IDbEntityAuthorizeCompany));
            if (Equals(authorizeCompanyType, null)) return queryEntity;

            // Filter the entity by company information
            var userContext = UserContext.GetInstance();
            var isAuthorized = (queryEntity as IDbEntityAuthorizeCompany).AuthorizeCompanyId == userContext.AuthorizeCompanyId;

            return isAuthorized ? queryEntity : null;
        }
    }
}
