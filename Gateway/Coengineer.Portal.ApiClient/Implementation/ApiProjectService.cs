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

        /// <summary>
        /// Gets tasks based on ids provided
        /// </summary>
        /// <param name="ids">Tasks ids to be obtained</param>
        public async Task<ServiceCollectionResponse<ProjectTaskDto>> GetTasksByIdsAsync(IdListDto ids)
        {
            try
            {
                // TODO(jesigua): get-by-ids? any prefix on endpoints. Use get tasks using DBRequest instead.
                var apiResponse = await ApiHttpClient().PostAsync($"/tasks/get-by-ids", SerializeRequestPayload(ids));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdsError, "tasks", ids));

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
