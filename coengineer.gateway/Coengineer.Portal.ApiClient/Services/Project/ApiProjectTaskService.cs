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
    public class ApiProjectTaskService : ApiClientBase, IApiProjectTaskService
    {
        public ApiProjectTaskService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteProjects,
                httpClient,
                serviceProvider)
        {
        }

        public async Task<Response<List<ProjectTaskDto>>> GetProjectTasksAsync(
            Guid projectId,
            ProjectTasksCriteria criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{projectId}/tasks/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ProjectTaskDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectTaskDto>>(exception.Message);
            }
        }

        public async Task<Response<EntitySummaryResponseDto>> SearchTaskIdsAsync(ProjectTaskIdRequestDto request)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/search/task-ids";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(request));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<EntitySummaryResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EntitySummaryResponseDto>(exception.Message);
            }
        }
    }
}
