using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientFactoryBase<
        UserDto,
        UserDetailsDto,
        UserCreateDto,
        UserUpdateDto>, IApiUserService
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

        public override async Task<ServiceEntityResponse<UserDetailsDto>> GetEntityAsync(Guid id, ApiRequester requester = ApiRequester.Secured)
        {
            var userResponse = await base.GetEntityAsync(id, requester);
            if (userResponse.Data == null) return userResponse;

            var apiEndpoint = $"/{ ApiRoute }/{ userResponse.Data.Id }/projects";
            var userProjectResponse = await ApiHttpClient()
                .GetAsync((new DbRequest(string.Empty, pageSize: ApiConstants.MaximumDescendantsCount))
                .ToParameterQueryString(apiEndpoint));
            if (!userProjectResponse.IsSuccessStatusCode) return userResponse;

            var apiProjectQuery = string.Empty;
            var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(userProjectResponse.Content);
            if (!apiResponseResult.Data.IsNullOrEmpty())
            {
                var projectQueryBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);

                apiResponseResult.Data.ForEach(userProject =>
                    projectQueryBuilder.SetProperty(nameof(ProjectDto.Id), userProject.ProjectId));
                apiProjectQuery = projectQueryBuilder.BuildExpressionQuery();

                // Obtain the projects based on the query from microservice
                var projectDbRequest = new DbRequest(apiProjectQuery);
                var projectResults = await _apiProjectService.GetEntitiesAsync(projectDbRequest, ApiRequester.Admin);
                if (!projectResults.IsSuccessful) return userResponse;

                userResponse.Data.Projects = projectResults.Data;
            }

            return userResponse;
        }

        /// <summary>
        /// Gets all the user roles from the given userid
        /// </summary>
        /// <param name="userId">User id of the user where to get the roles</param>
        /// <param name="request">Request details for querying the data</param>
        public async Task<ServiceCollectionResponse<UserRoleDto>> GetUserRolesAsync(Guid userId, DbRequest request)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/roles";
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString(apiEndpoint));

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

        /// <summary>
        /// Assign user to the role
        /// </summary>
        /// <param name="userId">User id of the user to be assigend on the role</param>
        /// <param name="roleId">Role id to be assigned</param>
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

        /// <summary>
        /// Delets the role from the user
        /// </summary>
        /// <param name="userId">User id where to remove the role</param>
        /// <param name="roleId">Role id to be reassigned</param>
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

        /// <summary>
        /// Gets all the user projects from the given userid
        /// </summary>
        /// <param name="userId">User id of the user where to get the projects</param>
        /// <param name="request">Request details for querying the data</param>
        public async Task<ServiceCollectionResponse<UserProjectDto>> GetUserProjectsAsync(Guid userId, DbRequest request)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{userId}/projects";
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString(apiEndpoint));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorCollectionResponse<UserProjectDto>(apiResponse.ReasonPhrase);
                }

                // Create the query to get all projects from microservice
                var apiProjectQuery = string.Empty;
                var apiResponseResult = await MapApiCollectionResponseAsync<UserProjectDto>(apiResponse.Content);
                if (!apiResponseResult.Data.IsNullOrEmpty())
                {
                    var projectQueryBuilder = new ExpressionQueryBuilder()
                        .AddOperator(ExpressionConstants.OrOperator);

                    apiResponseResult.Data.ForEach(userProject =>
                        projectQueryBuilder.SetProperty(nameof(ProjectDto.Id), userProject.ProjectId));
                    apiProjectQuery = projectQueryBuilder.BuildExpressionQuery();
                }

                // Obtain the projects based on the query from microservice
                var projectDbRequest = new DbRequest(apiProjectQuery);
                var projectResults = await _apiProjectService.GetEntitiesAsync(projectDbRequest, ApiRequester.Admin);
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

        /// <summary>
        /// Assign user to the project
        /// </summary>
        /// <param name="userId">User id of the user to be assigend on the project</param>
        /// <param name="projectId">Poject id to be assigned</param>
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

        /// <summary>
        /// Deletes the user to project
        /// </summary>
        /// <param name="userId">User id where to delete the project</param>
        /// <param name="projectId">Project to be assigned to the user</param>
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
    }
}
