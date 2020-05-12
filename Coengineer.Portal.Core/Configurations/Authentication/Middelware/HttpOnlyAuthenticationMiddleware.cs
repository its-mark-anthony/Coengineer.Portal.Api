using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.Core
{
    public class HttpOnlyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly HttpOnlyAuthenticationOptions _options;

        public HttpOnlyAuthenticationMiddleware(
            RequestDelegate next, 
            HttpOnlyAuthenticationOptions options)
        {
            _next = next;
            _options = options;
        }

        public async Task Invoke(HttpContext context)
        {
            var jwtCookie = context.Request.Cookies[_options.JwtCookieName];
            bool jwtHeaderIsNotPresent = !context.Request.Headers.ContainsKey(ApiConstants.HttpHeaderAuthorization);
            bool jwtCookieIsExisting = !string.IsNullOrEmpty(jwtCookie);

            if (jwtHeaderIsNotPresent && jwtCookieIsExisting)
            {
                // Use the JWT Cookie
                context.Request.Headers.Append(ApiConstants.HttpHeaderAuthorization, $"Bearer {jwtCookie}");
            }

            await _next.Invoke(context);
        }
    }
}
