using System;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.Core
{
    public class HttpUserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public HttpUserContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            UpdateUserIdContext(context);
            UpdateCompanyIdContext(context);
            UpdateBypassSecurityContext(context);

            await _next.Invoke(context);
        }

        /// <summary>
        /// Updates the UserContext UserId information based on provided request header
        /// </summary>
        /// <param name="context">HTTP Context to be updated</param>
        private void UpdateUserIdContext(HttpContext context)
        {
            var userContextInstance = UserContext.GetInstance();
            bool userIdPresent = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderUserId);
            if (userIdPresent)
            {
                context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderUserId, out var userId);
                if (Equals(userId, null) || userId == Guid.Empty) return;
                userContextInstance.UpdateUserId(new Guid(userId));
            }
        }

        /// <summary>
        /// Updates the UserContext CompanyId information based on provided request header
        /// </summary>
        /// <param name="context">HTTP Context to be updated</param>
        private void UpdateCompanyIdContext(HttpContext context)
        {
            var userContextInstance = UserContext.GetInstance();
            bool companyIdPresent = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderCompanyId);
            if (companyIdPresent)
            {
                context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderCompanyId, out var companyId);
                var companyGuid = new Guid(companyId);
                if (Equals(companyId, null) || companyGuid.Equals(Guid.Empty)) return;
                userContextInstance.UpdateCompanyId(companyGuid);
            }
        }

        /// <summary>
        /// Updates the bypass securit query chain context
        /// </summary>
        /// <param name="context">HTTP Context to be updated</param>
        private void UpdateBypassSecurityContext(HttpContext context)
        {
            var userContextInstance = UserContext.GetInstance();
            bool bypassSecurityIsPresent = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderBypassSecurity);
            userContextInstance.UpdateBypassSecurityFlag(bypassSecurityIsPresent);
        }
    }
}
