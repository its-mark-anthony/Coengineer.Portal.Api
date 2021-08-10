using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientBase, IApiUserService
    {
        private readonly IApiProjectService _apiProjectService;

        public ApiUserService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiUserService> logger,
            IApiProjectService apiProjectService) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteUsers, mapper, logger)
        {
            _apiProjectService = apiProjectService;
        }

        public async Task<Response<UserDetailsDto>> GetUserAsync(
            Guid id)
        {
            var apiUserEndpoint = $"/{ApiRoute}/{id}";
            var apiResponse = await ApiHttpClient().GetAsync(apiUserEndpoint);
            if (!apiResponse.IsSuccessStatusCode)
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);

            var userResponse = await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content);
            var apiEndpoint = $"/{ ApiRoute }/{ userResponse.Data.Id }/projects/search";
            var userProjectCriteria = new UserProjectsCriteria() {
                Paging = new Paging(ApiConstants.DefaultPageIndex, ApiConstants.MaximumDescendantsCount)
            };
            var userProjectResponse = await ApiHttpClient()
                .PostAsync(apiEndpoint, SerializeRequestPayload(userProjectCriteria));
            if (!userProjectResponse.IsSuccessStatusCode) return userResponse;

            var apiProjectQuery = string.Empty;
            var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(userProjectResponse.Content);
            if (!apiResponseResult.Data.IsNullOrEmpty())
            {
                // Obtain the projects based on the query from microservice
                var projectCriteria = new ProjectsCriteriaDto()
                {
                    Ids = apiResponseResult.Data
                        .Select(userProject => userProject.ProjectId)
                        .Distinct()
                };
                var projectResults = await _apiProjectService.SearchProjectsAsync(projectCriteria, ApiRequester.Admin);
                if (!projectResults.Succeeded) return userResponse;

                userResponse.Data.Projects = projectResults.Data;
            }

            return userResponse;
        }

        public async Task<Response<List<UserRoleDto>>> SearchUserRolesAsync(
            Guid userId,
            UserRolesCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<UserRolesCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/{userId}/roles/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(apiCriteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<UserRoleDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<UserRoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<Response<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/roles/{roleId}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserRoleDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserRoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<Response<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/roles/{roleId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserRoleDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserRoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<Response<List<UserProjectDto>>> SearchUserProjectsAsync(
            Guid userId,
            UserProjectsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<UserProjectsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(apiCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorCollectionResponse<UserProjectDto>(apiResponse.ReasonPhrase);
                }

                // Create the query to get all projects from microservice
                var projectCriteria = new ProjectsCriteriaDto();
                var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(apiResponse.Content);
                if (!apiResponseResult.Data.IsNullOrEmpty())
                {
                    projectCriteria = new ProjectsCriteriaDto()
                    {
                        Ids = apiResponseResult.Data
                            .Select(userProject => userProject.ProjectId)
                            .Distinct()
                    };
                }

                // Obtain the projects based on the query from microservice
                var projectResults = await _apiProjectService.SearchProjectsAsync(
                    projectCriteria,
                    ApiRequester.Admin);
                if (!projectResults.Succeeded)
                {
                    return Response<List<UserProjectDto>>.InternalServerError(projectResults.Errors.ToArray());
                }

                var responseData = await MapApiCollectionResponseAsync<UserProjectDto>(apiResponse.Content);
                responseData.Data.ForEach(userProject =>
                {
                    // Update the reference of the project data from the response content
                    userProject.Project = projectResults.Data
                        .Where(project => project.Id.Equals(userProject.ProjectId))
                        .FirstOrDefault();
                });

                return responseData;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<Response<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/{projectId}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorEntityResponse<UserProjectDto>(apiResponse.ReasonPhrase);
                }

                var project = await _apiProjectService.GetProjectAsync(projectId, ApiRequester.Admin);
                if (!project.Succeeded)
                {
                    return Response<UserProjectDto>.InternalServerError(project.Errors.ToArray());
                }

                var responseData = await MapApiEntityResponseAsync<UserProjectDto>(apiResponse.Content);
                responseData.Data.Project = project.Data;
                return responseData;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<Response<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/{projectId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserProjectDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserProjectDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<Response<List<UserModuleApprovalPathDto>>> SearchUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteria criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(criteria));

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

        public async Task<Response<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/{approvalPathId}/modules/{moduleId}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
            Guid userId,
            Guid approvalPathId,
            Guid moduleId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/{approvalPathId}/modules/{moduleId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
            Guid userId,
            Guid moduleId,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{userId}/modules/{moduleId}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"/approval-paths/users/{ userId }/modules/{ moduleId }"));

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

        public async Task<Response<UserDetailsDto>> ActivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/activate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);
        }

        public async Task<Response<UserDetailsDto>> DeactivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/deactivate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);
        }

        public async Task<Response<List<UserDto>>> SearchUsersAsync(
            UsersCriteriaDto criteria,
            ApiRequester requester)
        {
            try
            {
                var apiCriteria = Mapper.Map<UsersCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/search";
                var apiResponse = await ApiHttpClient(requester)
                    .PostAsync(apiEndpoint, SerializeRequestPayload(apiCriteria));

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

        public async Task<Response<UserDetailsDto>> UpdateUserAsync(
            Guid id,
            UserUpdateDto payload)
        {
            return await UpdateEntityAsync<UserDetailsDto, UserUpdateDto>(id, payload);
        }

        public async Task<Response<UserDetailsDto>> DeleteUserAsync(
            Guid id)
        {
            return await DeleteEntityAsync<UserDetailsDto>(id);
        }
    }
}
