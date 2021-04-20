using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientFactoryBase<
        UserDto,
        UserDetailsDto,
        UserCreateDto,
        UserUpdateDto,
        UsersCriteria>, IApiUserService
    {
        private readonly IApiProjectService _apiProjectService;

        public ApiUserService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiUserService> logger,
            IApiProjectService apiProjectService) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteUsers)
        {
            _apiProjectService = apiProjectService;
        }

        public override async Task<ServiceEntityResponse<UserDetailsDto>> GetEntityAsync(
            Guid id, 
            ApiRequester requester = ApiRequester.Secured)
        {
            var userResponse = await base.GetEntityAsync(id, requester);
            if (userResponse.Data == null) return userResponse;

            var apiEndpoint = $"/{ ApiRoute }/{ userResponse.Data.Id }/projects";
            var userProjectResponse = await ApiHttpClient()
                .GetAsync((new DbRequest<UserProjectsCriteria>(string.Empty, pageSize: ApiConstants.MaximumDescendantsCount))
                .ToParameterQueryString(apiEndpoint));
            if (!userProjectResponse.IsSuccessStatusCode) return userResponse;

            var apiProjectQuery = string.Empty;
            var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(userProjectResponse.Content);
            if (!apiResponseResult.Data.IsNullOrEmpty())
            {
                // Obtain the projects based on the query from microservice
                var projectCriteria = new ProjectsCriteria()
                {
                    Ids = apiResponseResult.Data
                        .Select(userProject => userProject.ProjectId)
                        .Distinct()
                };
                var projectResults = await _apiProjectService.SearchEntitiesAsync(
                    projectCriteria,
                    new Paging(),
                    ApiRequester.Admin);
                if (!projectResults.IsSuccessful) return userResponse;

                userResponse.Data.Projects = projectResults.Data;
            }

            return userResponse;
        }

        public async Task<ServiceCollectionResponse<UserRoleDto>> SearchUserRolesAsync(
            Guid userId,
            UserRolesCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/roles/search";
                var apiResponse = await ApiHttpClient().PostAsync(
                    paging.ToParameterString(apiEndpoint), SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<UserRoleDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<UserRoleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> AssignUserRoleAsync(Guid userId, Guid roleId)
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserRoleDto>> DeleteUserRoleAsync(Guid userId, Guid roleId)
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserRoleDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<UserProjectDto>> SearchUserProjectsAsync(
            Guid userId,
            UserProjectsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/search";
                var apiResponse = await ApiHttpClient().PostAsync(
                    paging.ToParameterString(apiEndpoint), SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorCollectionResponse<UserProjectDto>(apiResponse.ReasonPhrase);
                }

                // Create the query to get all projects from microservice
                var projectCriteria = new ProjectsCriteria();
                var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(apiResponse.Content);
                if (!apiResponseResult.Data.IsNullOrEmpty())
                {
                    projectCriteria = new ProjectsCriteria()
                    {
                        Ids = apiResponseResult.Data
                            .Select(userProject => userProject.ProjectId)
                            .Distinct()
                    };
                }

                // Obtain the projects based on the query from microservice
                var projectResults = await _apiProjectService.SearchEntitiesAsync(
                    projectCriteria,
                    new Paging(),
                    ApiRequester.Admin);
                if (!projectResults.IsSuccessful)
                {
                    return MapApiErrorCollectionResponse<UserProjectDto>(projectResults.Errors.ToArray());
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
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> AssignUserProjectAsync(Guid userId, Guid projectId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects/{projectId}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, null);
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorEntityResponse<UserProjectDto>(apiResponse.ReasonPhrase);
                }

                var project = await _apiProjectService.GetEntityAsync(projectId, ApiRequester.Admin);
                if (!project.IsSuccessful)
                {
                    return MapApiErrorEntityResponse<UserProjectDto>(project.Errors.ToArray());
                }

                var responseData = await MapApiEntityResponseAsync<UserProjectDto>(apiResponse.Content);
                responseData.Data.Project = project.Data;
                return responseData;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserProjectDto>> DeleteUserProjectAsync(Guid userId, Guid projectId)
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<UserModuleApprovalPathDto>> SearchUserModuleApprovalPathsAsync(
            Guid userId,
            UserModuleApprovalPathsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/approval-paths/search";
                var apiResponse = await ApiHttpClient().PostAsync(
                    paging.ToParameterString(apiEndpoint), SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<UserModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<UserModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> AssignUserModuleApprovalPathAsync(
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserModuleApprovalPathDto>> DeleteUserModuleApprovalPathAsync(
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserModuleApprovalPathAsync(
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
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> SearchSettingsAsync(
            Guid id,
            UserSettingsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/settings/search";
                var apiResponse = await ApiHttpClient().PostAsync(
                    paging.ToParameterString(apiEndpoint), SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<SettingCategoryDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<SettingCategoryDto>> UpdateSettingsAsync(
            Guid id,
            SettingCategoriesUpdateDto payload)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/settings";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, SerializeRequestPayload(payload));

            return apiResponse.IsSuccessStatusCode ?
                await MapApiCollectionResponseAsync<SettingCategoryDto>(apiResponse.Content) :
                MapApiErrorCollectionResponse<SettingCategoryDto>(apiResponse.ReasonPhrase);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> ActivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/activate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);
        }

        public async Task<ServiceEntityResponse<UserDetailsDto>> DeactivateUserAsync(
            Guid id)
        {
            var apiEndpoint = $"/{ApiRoute}/{id}/deactivate";
            var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, null);

            return apiResponse.IsSuccessStatusCode ?
                await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content) :
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);
        }
    }
}
