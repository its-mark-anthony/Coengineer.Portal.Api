using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiRoleService : ApiClientFactoryBase<
        RoleDto,
        RoleDto,
        RoleCreateDto,
        RoleUpdateDto,
        RolesCriteria>, IApiRoleService
    {
        public ApiRoleService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiRoleService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteRoles)
        {
        }

        public async Task<ServiceCollectionResponse<RolePermissionDto>> SearchRolePermissionsAsync(
            Guid roleId,
            RolePermissionsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{roleId}/permissions/search";
                var apiResponse = await ApiHttpClient().PostAsync(
                    paging.ToParameterString(apiEndpoint), SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<RolePermissionDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<RolePermissionDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<RolePermissionDto>(exception.Message);
            }
        }
    }
}
