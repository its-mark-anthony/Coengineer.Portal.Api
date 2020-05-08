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
            IApiClientConfig apiConfig,
            ILogger<ApiProjectService> logger) :
          base(httpClient, apiConfig.ProjectUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<ProjectDto>> GetProjectsAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync("/projects");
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

        public async Task<ServiceCollectionResponse<ProjectDto>> SearchProjectsAsync(DbRequest request)
        {
            try
            {
                // TODO(apascual): is it post? or Get? because we need to provide the body on search mode
                var apiResponse = await ApiHttpClient.GetAsync("/projects");
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, "projects"));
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
                var apiResponse = await ApiHttpClient.GetAsync($"/projects/{id}");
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

        public async Task<ServiceEntityResponse<ProjectDto>> CreateProjectAsync(ProjectCreateDto dto)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PostAsync($"/projects", MapHttpContent(dto));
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

        public async Task<ServiceEntityResponse<ProjectDto>> UpdateProjectAsync(Guid id, ProjectUpdateDto dto)
        {
            try
            {
                var apiResponse = await ApiHttpClient.PutAsync($"/projects/{ id }", MapHttpContent(dto));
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
                var apiResponse = await ApiHttpClient.DeleteAsync($"/projects/{ id }");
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
    }
}
