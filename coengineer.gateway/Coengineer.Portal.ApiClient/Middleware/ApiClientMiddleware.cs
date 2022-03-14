using System;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.ApiClient
{
    public class ApiClientMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientOptions _httpClientOptions;

        public ApiClientMiddleware(
            RequestDelegate next, 
            IHttpClientOptions httpClientOptions)
        {
            _next = next;
            _httpClientOptions = httpClientOptions;
        }

        public async Task Invoke(HttpContext context)
        {
            // Set the JWT Token to HTTP Client Options
            var jwtHeaderIsPresent = context.Request.Headers.TryGetValue(
                ApiConstants.HttpHeaderAuthorization, out var jwtToken);
            if (jwtHeaderIsPresent) {
                jwtToken = jwtToken.ToString().Replace(ApiConstants.HttpSchemeBearer, string.Empty).Trim();
                _httpClientOptions.SetJwtToken(jwtToken); 
            }

            // Set the user information to pass on the request header
            var userIdPresent = context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderUserId, out var userId);
            var companyIdPresent = context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderCompanyId, out var companyId);
            _httpClientOptions.SetUserInformation(
                userIdPresent ? new Guid(userId) : Guid.Empty,
                companyIdPresent ? new Guid(companyId) : Guid.Empty);

            await _next.Invoke(context);
        }
    }
}
