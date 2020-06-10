using System.Threading.Tasks;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.ApiClient
{
    public class ApiClientMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientOptions _httpClientOptions;
        private readonly IApiAdministrationService _apiAdministrationService;

        public ApiClientMiddleware(
            RequestDelegate next, 
            IHttpClientOptions httpClientOptions,
            IApiAdministrationService apiAdministrationService)
        {
            _next = next;
            _httpClientOptions = httpClientOptions;
            _apiAdministrationService = apiAdministrationService;
        }

        public async Task Invoke(HttpContext context)
        {
            // Set the JWT Token to HTTP Client Options
            var jwtHeaderIsPresent = context.Request.Headers.TryGetValue(ApiConstants.HttpHeaderAuthorization, out var jwtToken);
            if (jwtHeaderIsPresent) {
                jwtToken = jwtToken.ToString().Replace(ApiConstants.HttpSchemeBearer, string.Empty).Trim();
                _httpClientOptions.SetJwtToken(jwtToken); 
            }

            // Call to /Identity of Administration Microservice to get the User Information
            if (!_httpClientOptions.HasUserInformation)
            {
                var identityResult = await _apiAdministrationService.GetUserIdentityAsync();
                if (identityResult.IsSuccessful && !Equals(identityResult.Data, null))
                {
                    _httpClientOptions.SetUserInformation(identityResult.Data.UserId, identityResult.Data.CompanyId);
                }
            }

            await _next.Invoke(context);
        }
    }
}
