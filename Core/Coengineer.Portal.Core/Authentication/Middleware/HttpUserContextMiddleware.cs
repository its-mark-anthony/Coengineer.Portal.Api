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

        public async Task Invoke(
            HttpContext context,
            IUserContextService userContextService)
        {
            UpdateUserIdContext(context, userContextService);
            UpdateCompanyIdContext(context, userContextService);
            UpdateBypassSecurityContext(context, userContextService);

            await _next.Invoke(context);
        }

        private void UpdateUserIdContext(HttpContext context, IUserContextService userContextService)
        {
            bool userIdPresent = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderUserId);
            if (userIdPresent)
            {
                context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderUserId, out var userIdStr);
                if (Guid.TryParse(userIdStr, out var userId) && userId != Guid.Empty)
                    userContextService.AssignUserId(userId);
            }
        }

        private void UpdateCompanyIdContext(HttpContext context, IUserContextService userContextService)
        {
            bool companyIdPresent = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderCompanyId);
            if (companyIdPresent)
            {
                context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderCompanyId, out var companyIdStr);
                if (Guid.TryParse(companyIdStr, out var companyId) && companyId != Guid.Empty)
                    userContextService.AssignCompanyId(companyId);
            }
        }

        private void UpdateBypassSecurityContext(HttpContext context, IUserContextService userContextService)
        {
            bool bypassSecurity = context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderBypassSecurity);
            userContextService.AssignBypassSecurity(bypassSecurity);
        }
    }
}
