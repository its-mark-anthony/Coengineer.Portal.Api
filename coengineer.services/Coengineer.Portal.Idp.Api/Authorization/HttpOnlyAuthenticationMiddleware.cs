using System.Threading.Tasks;
using Coengineer.Portal.Idp.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.Idp.Api
{
    public class HttpOnlyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _jwtCookieName;

        public HttpOnlyAuthenticationMiddleware(RequestDelegate next, string jwtCookieName)
        {
            _next = next;
            _jwtCookieName = jwtCookieName;
        }

        public async Task Invoke(HttpContext context)
        {
            UpdateAuthenticationContext(context);

            await _next.Invoke(context);
        }

        /// <summary>
        /// Updates the authentication context on the Request Header
        /// </summary>
        /// <param name="context">HTTP Context to be updated</param>
        private void UpdateAuthenticationContext(HttpContext context)
        {
            var jwtCookie = context.Request.Cookies[_jwtCookieName];
            bool jwtHeaderIsNotPresent = !context.Request.Headers.ContainsKey(AuthConstants.HttpHeaderAuthorization);
            bool jwtCookieIsExisting = !string.IsNullOrEmpty(jwtCookie);

            if (jwtHeaderIsNotPresent && jwtCookieIsExisting)
            {
                // This would pass the bearer from cookie to gateway, 
                // and pass through the header of ApiClientBase to go through microservices authentication.
                context.Request.Headers.Append(AuthConstants.HttpHeaderAuthorization, $"Bearer {jwtCookie}");
            }
        }
    }
}
