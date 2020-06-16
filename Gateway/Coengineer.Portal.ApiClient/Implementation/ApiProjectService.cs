using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectService : ApiClientBase, IApiProjectService
    {
        private readonly ILogger<ApiProjectService> _logger;

        public ApiProjectService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiProjectService> logger) :
          base(httpClient, httpClientOptions, apiConfig.ProjectUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString("/projects"));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "projects"));
                }
                return await MapApiCollectionResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDetailsDto>> GetProjectAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/projects/{id}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "project", id));

                return await MapApiEntityResponseAsync<ProjectDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/projects", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, "projects"));

                return await MapApiEntityResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PutAsync($"/projects/{ id }", SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "projects", id));

                return await MapApiEntityResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ProjectDto>> DeleteProjectAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().DeleteAsync($"/projects/{ id }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, "projects", id));

                return await MapApiEntityResponseAsync<ProjectDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdsAsync(IdListDto ids)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/tasks/get-by-ids", SerializeRequestPayload(ids));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdsError, "tasks", ids));

                return await MapApiCollectionResponseAsync<ProjectTaskDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }
    }
}
