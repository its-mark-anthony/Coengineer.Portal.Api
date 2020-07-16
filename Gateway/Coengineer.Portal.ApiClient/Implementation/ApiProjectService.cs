using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectService : ApiClientFactoryBase<
        ProjectDto,
        ProjectDetailsDto,
        ProjectCreateDto,
        ProjectUpdateDto>, IApiProjectService
    {
        public ApiProjectService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiProjectService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.ProjectUrl, ApiConstants.ApiRouteProjects)
        {
        }

        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasks(DbRequest request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(request.ToParameterQueryString("/tasks"));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError));

                return await MapApiCollectionResponseAsync<ProjectTaskDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectTaskDto>(exception.Message);
            }
        }
    }
}
