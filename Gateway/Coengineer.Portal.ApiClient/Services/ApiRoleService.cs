using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiRoleService : ApiClientBase, IApiRoleService
    {
        public ApiRoleService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiRoleService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteRoles, mapper, logger)
        {
        }

        public async Task<Response<List<RolePermissionDto>>> SearchRolePermissionsAsync(
            Guid roleId,
            RolePermissionsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<RolePermissionsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/{roleId}/permissions/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(apiCriteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<RolePermissionDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<RolePermissionDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<RolePermissionDto>(exception.Message);
            }
        }

        public async Task<Response<List<RoleDto>>> SearchRolesAsync(
            RolesCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ApprovalPathsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(apiCriteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<RoleDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<RoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<RoleDto>(exception.Message);
            }
        }

        public async Task<Response<RoleDto>> GetRoleAsync(
            Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<RoleDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<RoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<RoleDto>(exception.Message);
            }
        }

        public async Task<Response<RoleDto>> CreateRoleAsync(
            RoleCreateDto payload)
        {
            return await CreateEntityAsync<RoleDto, RoleCreateDto>(payload);
        }

        public async Task<Response<RoleDto>> UpdateRoleAsync(
            Guid id,
            RoleUpdateDto payload)
        {
            return await UpdateEntityAsync<RoleDto, RoleUpdateDto>(id, payload);
        }

        public async Task<Response<RoleDto>> DeleteRoleAsync(
            Guid id)
        {
            return await DeleteEntityAsync<RoleDto>(id);
        }
    }
}
