using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiTaskHoursService : ApiClientBase, IApiTaskHoursService
    {
        private readonly ILogger<ApiTaskHoursService> _logger;

        public ApiTaskHoursService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiTaskHoursService> logger) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl, ApiConstants.ApiRouteTimesheets)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<TaskActualHoursDto>> GetTaskActualHoursAsync(
            DbRequest<TimesheetEntriesCriteria> request)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ ApiRoute }/task-durations"));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/task-durations"));

                return await MapApiCollectionResponseAsync<TaskActualHoursDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TaskActualHoursDto>(exception.Message);
            }
        }
    }
}
