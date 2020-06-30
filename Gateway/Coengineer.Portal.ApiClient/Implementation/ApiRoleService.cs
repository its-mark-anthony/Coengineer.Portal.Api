using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiRoleService : ApiClientFactoryBase<
        RoleDto,
        RoleDto,
        ReportCreateDto,
        ReportUpdateDto>, IApiRoleService
    {
        public ApiRoleService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiRoleService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteRoles)
        {
        }
    }
}
