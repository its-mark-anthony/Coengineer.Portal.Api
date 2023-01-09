using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientBase, IApiUserService
    {

        public ApiUserService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                  ApiConstants.ApiRouteUsers,
                  httpClient, 
                  serviceProvider)
        {
        }

        public async Task<Response<UserDetailsDto>> GetUserAsync(
            Guid id)
        {
            var apiUserEndpoint = $"/{ApiRoute}/{id}";
            var apiResponse = await ApiHttpClient().GetAsync(apiUserEndpoint);
            if (!apiResponse.IsSuccessStatusCode)
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);

            var userResponse = await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content);
            return userResponse;
        }

        public async Task<Response<List<UserProjectDto>>> GetAllUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects{criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    return MapApiErrorCollectionResponse<UserProjectDto>(apiResponse.ReasonPhrase);

                return await MapApiCollectionResponseAsync<UserProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/{projectId}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);
                if (!apiResponse.IsSuccessStatusCode)
                    return MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/{projectId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<bool>(apiResponse.Content) :
                    MapApiErrorEntityResponse<bool>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<List<UserModuleApprovalPathDto>>> GetAllUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<UserModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<UserModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/{approvalPathId}/modules/{targetEntityType}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            EntityType targetEntityType)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/{approvalPathId}/modules/{targetEntityType}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<bool>(apiResponse.Content) :
                    MapApiErrorEntityResponse<bool>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid userId,
            EntityType targetEntityType,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{userId}/modules/{targetEntityType}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"/approval-paths/users/{ userId }/modules/{targetEntityType}"));

                return await MapApiEntityResponseAsync<ApprovalPathDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> GetSettingsAsync()
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/settings";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<Response<List<SettingCategoryDto>>> UpdateSettingsAsync(
            Guid settingId,
            SettingUpdateDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/settings/{settingId}";
                var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> ActivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/activate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
        }

        public async Task<Response<IdResponseDto>> DeactivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/deactivate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
        }

        public async Task<Response<List<UserDto>>> SearchUsersAsync(
            UsersCriteriaDto criteria,
            ApiRequester requester)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/search";
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync(apiEndpoint, SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<UserDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<UserDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto payload)
        {
            return await UpdateEntityAsync<IdResponseDto, UserUpdateDto>(id, payload);
        }

        public async Task<Response<bool>> DeleteUserAsync(
            Guid id)
        {
            return await DeleteEntityAsync<bool>(id);
        }

        public async Task<Response<UserStatusDto>> GetUserStatusAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/status";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserStatusDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserStatusDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserStatusDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> CloseUserPendingApprovalAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/close-pending-approvals";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<bool>(apiResponse.Content) :
                    MapApiErrorEntityResponse<bool>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }
    }
}
