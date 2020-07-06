using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.ApiClient
{
    public class ApiClientMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientOptions _httpClientOptions;
        private readonly IApiIdentityService _apiAdministrationService;

        public ApiClientMiddleware(
            RequestDelegate next, 
            IHttpClientOptions httpClientOptions,
            IApiIdentityService apiAdministrationService)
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
                    UpdateUserContext(identityResult.Data);
                }
            }

            await _next.Invoke(context);
        }

        /// <summary>
        /// Updates user context information
        /// </summary>
        /// <param name="userIdentity">User identity to be the basis of the update</param>
        private void UpdateUserContext(UserIdentityDto userIdentity)
        {
            // Need to update the user context manually here because
            // it is part of Portal API Gateway. We cannot get the 
            // UserId and CompanyId on Request Headers due to microservices purpose only
            var userContext = UserContext.GetInstance();
            userContext.UpdateUserId(userIdentity.UserId);
            userContext.UpdateCompanyId(userIdentity.CompanyId);
            userContext.UpdatePermissions(userIdentity.Permissions);
        }
    }
}
