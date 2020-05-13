using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.ApiClient
{
    public class ApiClientMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientOptions _httpClientOptions;

        public ApiClientMiddleware(RequestDelegate next, IHttpClientOptions httpClientOptions)
        {
            _next = next;
            _httpClientOptions = httpClientOptions;
        }

        public async Task Invoke(HttpContext context)
        {
            var jwtHeaderIsPresent = context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderAuthorization, out var jwtToken);
            if (jwtHeaderIsPresent) {
                jwtToken = jwtToken.ToString().Replace(ApiConstants.HttpSchemeBearer, string.Empty).Trim();
                _httpClientOptions.SetJwtToken(jwtToken); 
            }

            await _next.Invoke(context);
        }
    }
}
